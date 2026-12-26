// Mesure Lighthouse reproductible de FixIt (famille « Applications web »).
// Profil mobile (profil par defaut de Lighthouse), N executions par page, valeur retenue = mediane.
//
// Usage (voir README.md) :
//   node mesure-lighthouse.mjs --label v0 --base http://localhost:4200 --out ../../docs/mesures/v0 --detail-id 1
//
// Variables d'environnement :
//   FIXIT_PASSWORD  (obligatoire) mot de passe du compte de demonstration (public dans le README de FixIt)
//   FIXIT_EMAIL     (optionnel)   defaut : user@fixit.com
//   CHROME_PATH     (optionnel)   chemin de Chrome/Chromium
//
// Sources : API programmatique de Lighthouse (https://github.com/GoogleChrome/lighthouse/blob/main/docs/readme.md)
//           et pilotage du navigateur avec puppeteer-core pour se connecter avant de mesurer les pages protegees.

import fs from 'node:fs';
import path from 'node:path';
import os from 'node:os';
import { execSync } from 'node:child_process';
import puppeteer from 'puppeteer-core';
import lighthouse from 'lighthouse';

const arg = (name, def) => {
  const i = process.argv.indexOf('--' + name);
  return i > -1 && process.argv[i + 1] ? process.argv[i + 1] : def;
};
const ENFORCER_SEUILS = process.argv.includes('--enforce');

const SEUILS = {
  performance: 80,
  accessibilite: 90,
  bonnesPratiques: 90,
  lcp: 2.5,
  tbt: 900
};
const LABEL = arg('label', 'v0');
const BASE = arg('base', 'http://localhost:4200').replace(/\/$/, '');
const OUT = path.resolve(arg('out', './resultats'));
const RUNS = Number(arg('runs', '3'));
const DETAIL_ID = arg('detail-id', '1');
const SAVE_FULL = process.argv.includes('--full');
const EMAIL = process.env.FIXIT_EMAIL ?? 'user@fixit.com';
const PASSWORD = process.env.FIXIT_PASSWORD;
let lhVersion = 'inconnue';
const CATEGORIES = ['performance', 'accessibility', 'best-practices', 'seo'];

if (!PASSWORD) {
  console.error('Definir FIXIT_PASSWORD (mot de passe du compte de demonstration), par exemple :');
  console.error('  $env:FIXIT_PASSWORD = "<mot de passe du README>"');
  process.exit(1);
}

function trouverChrome() {
  if (process.env.CHROME_PATH) return process.env.CHROME_PATH;
  const candidats = [
    'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
    'C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe',
    '/usr/bin/google-chrome',
    '/usr/bin/chromium',
    '/usr/bin/chromium-browser',
  ];
  const trouve = candidats.find((c) => fs.existsSync(c));
  if (!trouve) throw new Error('Chrome introuvable : definir CHROME_PATH');
  return trouve;
}

const mediane = (valeurs) => {
  const v = [...valeurs].sort((a, b) => a - b);
  const m = Math.floor(v.length / 2);
  return v.length % 2 ? v[m] : (v[m - 1] + v[m]) / 2;
};

// Pages publiques (mesurees avant connexion) puis pages protegees (apres connexion).
const PAGES_PUBLIQUES = [
  ['accueil', '/accueil'],
  ['login', '/login'],
  ['register', '/register'],
];
const PAGES_PROTEGEES = [
  ['dashboard', '/dashboard'],
  ['nouveau-signalement', '/nouveau-signalement'],
  ['detail-signalement', `/signalements/${DETAIL_ID}`],
];

async function seConnecter(page) {
  await page.goto(`${BASE}/login`, { waitUntil: 'networkidle0' });
  await page.type('#email', EMAIL);
  await page.type('#password', PASSWORD);
  await Promise.all([
    page.waitForFunction(() => !location.pathname.startsWith('/login'), { timeout: 20000 }),
    page.click('.submit-button'),
  ]);
  const jeton = await page.evaluate(() => localStorage.getItem('fixit_jwt_token'));
  if (!jeton) throw new Error('Connexion echouee : aucun jeton enregistre');
}

function extraire(lhr) {
  const c = lhr.categories;
  const a = lhr.audits;
  const note = (cat) => Math.round(c[cat].score * 100);
  return {
    performance: note('performance'),
    accessibilite: note('accessibility'),
    bonnesPratiques: note('best-practices'),
    seo: note('seo'),
    lcp_s: a['largest-contentful-paint'].numericValue / 1000,
    tbt_ms: a['total-blocking-time'].numericValue,
    cls: a['cumulative-layout-shift'].numericValue,
  };
}

async function mesurerPage(page, nom, chemin, protegee) {
  const url = BASE + chemin;
  const runs = [];
  let redirigee = false;
  for (let i = 1; i <= RUNS; i++) {
    console.log(`  ${nom} : execution ${i}/${RUNS}`);
    const res = await lighthouse(
      url,
      { logLevel: 'error', output: 'json', onlyCategories: CATEGORIES, disableStorageReset: protegee },
      undefined,
      page,
    );
    const lhr = res.lhr;
    if (lhr.runtimeError) throw new Error(`${nom} : ${lhr.runtimeError.message}`);
    lhVersion = lhr.lighthouseVersion;
    if (!lhr.finalDisplayedUrl.includes(chemin)) redirigee = true;
    runs.push(extraire(lhr));
    if (SAVE_FULL) {
      const dossier = path.join(OUT, 'brut');
      fs.mkdirSync(dossier, { recursive: true });
      fs.writeFileSync(path.join(dossier, `${LABEL}-${nom}-run${i}.json`), res.report);
    }
  }
  const cles = Object.keys(runs[0]);
  const med = Object.fromEntries(cles.map((k) => [k, mediane(runs.map((r) => r[k]))]));
  const min = Object.fromEntries(cles.map((k) => [k, Math.min(...runs.map((r) => r[k]))]));
  const max = Object.fromEntries(cles.map((k) => [k, Math.max(...runs.map((r) => r[k]))]));
  return { page: nom, chemin, protegee, redirigee, runs, mediane: med, min, max };
}

function version(cmd) {
  try {
    return execSync(cmd, { stdio: ['ignore', 'pipe', 'ignore'] }).toString().trim();
  } catch {
    return 'non disponible';
  }
}

function ecrireMarkdown(meta, resultats) {
  const f = (x, d = 0) => (Number.isInteger(x) && d === 0 ? String(x) : x.toFixed(d));
  const ligne = (r) => {
    const m = r.mediane, lo = r.min, hi = r.max;
    return `| ${r.page}${r.redirigee ? ' (redirigee !)' : ''} | ${f(m.performance)} (${f(lo.performance)}-${f(hi.performance)}) | ${f(m.accessibilite)} | ${f(m.bonnesPratiques)} | ${f(m.seo)} | ${f(m.lcp_s, 1)} | ${f(m.tbt_ms)} (${f(lo.tbt_ms)}-${f(hi.tbt_ms)}) | ${f(m.cls, 3)} |`;
  };
  const pire = (cle) => Math.min(...resultats.map((r) => r.mediane[cle]));
  const pireMax = (cle) => Math.max(...resultats.map((r) => r.mediane[cle]));
  const lignes = resultats.map(ligne).join('\n');
  return `# Mesures Lighthouse ${meta.label} : FixIt

> Genere par \`scripts/mesure-lighthouse/mesure-lighthouse.mjs\`. Valeurs = **mediane de ${meta.runs} executions** par page, profil mobile (profil par defaut de Lighthouse), entre parentheses : minimum et maximum observes.

## Environnement

| Element | Valeur |
|---|---|
| Date | ${meta.date} |
| Commit du depot | ${meta.commit} |
| URL mesuree | ${meta.base} |
| Lighthouse | ${meta.lighthouse} |
| Chrome | ${meta.chrome} |
| Node | ${meta.node} |
| Systeme | ${meta.os} |

## Commande exacte

\`\`\`
node mesure-lighthouse.mjs --label ${meta.label} --base ${meta.base} --out <dossier> --detail-id ${DETAIL_ID} --runs ${meta.runs}
\`\`\`

## Resultats par page (medianes)

| Page | Performance | Accessibilite | Bonnes pratiques | SEO | LCP (s) | TBT (ms) | CLS |
|---|---|---|---|---|---|---|---|
${lignes}

## Valeurs retenues pour le contrat (page la moins bonne)

| Metrique | Valeur v${meta.label.replace(/^v/, '')} | Seuil vise |
|---|---|---|
| Performance (mobile) | ${f(pire('performance'))} | >= 80 |
| Accessibilite | ${f(pire('accessibilite'))} | >= 90 |
| Bonnes pratiques | ${f(pire('bonnesPratiques'))} | >= 90 |
| LCP | ${f(pireMax('lcp_s'), 1)} s | <= 2,5 s |
| TBT | ${f(pireMax('tbt_ms'))} ms | <= 900 ms (CI ; objectif projet : 400 ms) |

## Lecture

> A completer a la main : quelles pages sont sous les seuils, causes principales relevees dans les rapports (voir le dossier \`brut/\` avec l'option \`--full\`), lien avec les actions A2 et A3.
`;
}

function verifierSeuils(resultats) {
  const echecs = [];

  for (const r of resultats) {
    const m = r.mediane;

    if (m.performance < SEUILS.performance)
      echecs.push(`${r.page}: Performance ${m.performance} < ${SEUILS.performance}`);

    if (m.accessibilite < SEUILS.accessibilite)
      echecs.push(`${r.page}: Accessibilité ${m.accessibilite} < ${SEUILS.accessibilite}`);

    if (m.bonnesPratiques < SEUILS.bonnesPratiques)
      echecs.push(`${r.page}: Bonnes pratiques ${m.bonnesPratiques} < ${SEUILS.bonnesPratiques}`);

    if (m.lcp_s > SEUILS.lcp)
      echecs.push(`${r.page}: LCP ${m.lcp_s}s > ${SEUILS.lcp}s`);

    if (m.tbt_ms > SEUILS.tbt)
      echecs.push(`${r.page}: TBT ${m.tbt_ms}ms > ${SEUILS.tbt}ms`);
  }

  if (echecs.length > 0) {
    console.error('\\n❌ ÉCHEC DU CONTRÔLE LIGHTHOUSE :');
    echecs.forEach((e) => console.error(`- ${e}`));
    process.exitCode = 1;
  } else {
    console.log('\\n✅ Tous les seuils Lighthouse sont respectés.');
  }
}

const chrome = trouverChrome();
const browser = await puppeteer.launch({ executablePath: chrome, headless: true, args: ['--no-sandbox'] });
const page = await browser.newPage();
const resultats = [];

try {
  console.log('Pages publiques');
  for (const [nom, chemin] of PAGES_PUBLIQUES) resultats.push(await mesurerPage(page, nom, chemin, false));
  console.log('Connexion');
  await seConnecter(page);
  console.log('Pages protegees');
  for (const [nom, chemin] of PAGES_PROTEGEES) resultats.push(await mesurerPage(page, nom, chemin, true));

  if (ENFORCER_SEUILS) verifierSeuils(resultats);
} finally {
  const chromeVersion = await browser.version();
  await browser.close();
  const meta = {
    label: LABEL,
    runs: RUNS,
    base: BASE,
    date: new Date().toISOString(),
    commit: version('git rev-parse --short HEAD'),
    lighthouse: lhVersion,
    chrome: chromeVersion,
    node: process.version,
    os: `${os.type()} ${os.release()}`,
  };
  fs.mkdirSync(OUT, { recursive: true });
  if (resultats.length) {
    fs.writeFileSync(path.join(OUT, `lighthouse-${LABEL}.json`), JSON.stringify({ meta, resultats }, null, 2));
    fs.writeFileSync(path.join(OUT, `lighthouse-${LABEL}.md`), ecrireMarkdown(meta, resultats));
    console.log(`Resultats ecrits dans ${OUT}`);
  }
}
