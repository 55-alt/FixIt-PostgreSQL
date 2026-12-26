# infra/analyse/Dockerfile
# Image d'analyse reproductible (M9, Youssef).
# Toutes les versions sont FIGEES (jamais :latest) pour que la re-mesure sur
# v1-final utilise exactement les memes outils qu'en v0 (regle 5.2 de l'enonce).
# Sources citees en commentaire pour chaque outil (CONTRIBUTING.md section 5).
#
# Outils installes :
# - .NET SDK 10.0.404 (base)    : https://mcr.microsoft.com/dotnet/sdk
# - Node 22.22.0                : https://nodejs.org/dist/v22.22.0/
# - Gitleaks 8.30.1             : https://github.com/gitleaks/gitleaks/releases
# - Trivy 0.77.0                : https://github.com/aquasecurity/trivy/releases
# - Semgrep 1.187.0             : https://pypi.org/project/semgrep/
# - Lizard 1.26.1               : https://pypi.org/project/lizard/
# - dotnet-sonarscanner 12.2.0  : https://www.nuget.org/packages/dotnet-sonarscanner
# - Java 17 JRE (openjdk-17-jre-headless, paquet Ubuntu) : requis par dotnet-sonarscanner
# - Google Chrome 159.0.8154.113 (paquet .deb officiel) : requis par Lighthouse
# - Lighthouse 13.7.0 + puppeteer-core (package-lock de scripts/mesure-lighthouse)
#
# Volontairement ABSENTS de l'image :
# - Docker (aucun Docker dans un conteneur : les scripts utilisent trivy et semgrep
#   en binaires locaux).
#
# Utilisateur non-root (SonarCloud docker:S6471) : les outils sont installes dans
# /opt/dotnet-tools (lisible par tous) au lieu de /root/.dotnet/tools (inaccessible
# apres le changement d'utilisateur). Le depot monte en volume est accessible en
# ecriture (Docker Desktop Windows ignore les permissions POSIX).

FROM mcr.microsoft.com/dotnet/sdk:10.0.404

# Outils systeme + Python (Semgrep, Lizard) + Java 17 JRE (dotnet-sonarscanner).
# --no-install-recommends : image plus petite ; rm -rf /var/lib/apt/lists/* : menage.
# xz-utils : necessaire pour tar -xJf (decompression du .tar.xz de Node).
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        git \
        curl \
        ca-certificates \
        tar \
        unzip \
        xz-utils \
        python3 \
        python3-pip \
        openjdk-17-jre-headless \
    && rm -rf /var/lib/apt/lists/*

# Node 22.22.0 (tarball officiel, identique a la CI).
# --strip-components=1 : installe node et npm dans /usr/local/bin, /usr/local/lib, etc.
RUN curl -fsSL -o /tmp/node.tar.xz https://nodejs.org/dist/v22.22.0/node-v22.22.0-linux-x64.tar.xz \
    && tar -xJf /tmp/node.tar.xz -C /usr/local --strip-components=1 \
    && rm /tmp/node.tar.xz \
    && node --version && npm --version

# Google Chrome 159.0.8154.112-1 (version Linux stable, publiée le 17/12/2026 ;
# identique à la version 159.0.8154.113 Windows/Mac pour Lighthouse).
# Installer en root AVANT le USER analyse.
# Source : https://dl.google.com/linux/chrome/deb/pool/main/g/google-chrome-stable/
RUN curl -fsSL -o /tmp/chrome.deb \
        https://dl.google.com/linux/chrome/deb/pool/main/g/google-chrome-stable/google-chrome-stable_159.0.8154.112-1_amd64.deb \
    && apt-get update \
    && apt-get install -y --no-install-recommends /tmp/chrome.deb fonts-liberation \
    && rm -rf /var/lib/apt/lists/* /tmp/chrome.deb \
    && google-chrome --version
ENV CHROME_PATH=/usr/bin/google-chrome

# Dependances Lighthouse (package.json + package-lock de scripts/mesure-lighthouse).
# Installees dans /opt/lighthouse (pas dans /repo qui est un volume monte, donc
# sans node_modules au depart). Symlink /node_modules pour que Node (ESM) resolve
# les imports depuis /repo/scripts/mesure-lighthouse/mesure-lighthouse.mjs.
COPY scripts/mesure-lighthouse/package.json scripts/mesure-lighthouse/package-lock.json /opt/lighthouse/
RUN npm ci --prefix /opt/lighthouse \
    && chmod -R a+rX /opt/lighthouse \
    && ln -s /opt/lighthouse/node_modules /node_modules
ENV PATH="$PATH:/opt/lighthouse/node_modules/.bin"

# Gitleaks 8.30.1 (tarball officiel, identique a security.yml et mesure-securite.sh).
RUN curl -fsSL -o /tmp/gitleaks.tar.gz https://github.com/gitleaks/gitleaks/releases/download/v8.30.1/gitleaks_8.30.1_linux_x64.tar.gz \
    && tar -xzf /tmp/gitleaks.tar.gz -C /usr/local/bin gitleaks \
    && rm /tmp/gitleaks.tar.gz \
    && gitleaks version

# Trivy 0.77.0 (binaire, PAS via Docker : dans ce conteneur il n'y a pas de Docker).
RUN curl -fsSL -o /tmp/trivy.tar.gz https://github.com/aquasecurity/trivy/releases/download/v0.77.0/trivy_0.77.0_Linux-64bit.tar.gz \
    && tar -xzf /tmp/trivy.tar.gz -C /usr/local/bin trivy \
    && rm /tmp/trivy.tar.gz \
    && trivy --version

# Semgrep 1.187.0 + Lizard 1.26.1 (pip, versions figees).
# --break-system-packages : necessaire sur Ubuntu recent (PEP 668) pour installer via pip.
RUN pip3 install --no-cache-dir --break-system-packages \
        semgrep==1.187.0 \
        lizard==1.26.1 \
    && semgrep --version \
    && lizard --version

# dotnet-sonarscanner dans /opt/dotnet-tools (lisible par tous les utilisateurs).
# --tool-path : installe dans un repertoire partage, pas dans /root/.dotnet/tools
# (que l'utilisateur "analyse" ne pourrait pas lire apres le USER plus bas).
# chmod a+rX : lisible et executable par tous (le dossier et les binaires).
RUN dotnet tool install --tool-path /opt/dotnet-tools dotnet-sonarscanner --version 12.2.0 \
    && chmod -R a+rX /opt/dotnet-tools
ENV PATH="$PATH:/opt/dotnet-tools"

# Git : le depot monte en volume a un proprietaire different du conteneur.
# Sans ceci, git refuse avec "fatal: detected dubious ownership".
# Ecrit dans /etc/gitconfig (lisible par tous).
RUN git config --system --add safe.directory /repo

# Utilisateur non-root (SonarCloud docker:S6471).
# useradd --create-home : cree /home/analyse (writable par analyse, pour les caches
# NuGet, npm, semgrep, trivy, sonar, chrome).
RUN useradd --create-home --uid 10001 --shell /bin/bash analyse
USER analyse

WORKDIR /repo