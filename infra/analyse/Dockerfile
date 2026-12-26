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
#
# Volontairement ABSENTS de l'image :
# - Docker (aucun Docker dans un conteneur : les scripts utilisent trivy et semgrep
#   en binaires locaux).
# - Chrome + Lighthouse : hors de cette image pour l'instant. Lighthouse a besoin
#   de l'application EN MARCHE (frontend + API + DB) et d'une version de Chrome
#   FIGEE. Takoua fournit la version utilisee pour v0 ; a ajouter dans une prochaine
#   PR (voir le bloc commente en bas du fichier et docs/IA.md).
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
# NuGet, npm, semgrep, trivy, sonar).
RUN useradd --create-home --uid 10001 --shell /bin/bash analyse
USER analyse

WORKDIR /repo

# ============================================================================
# Chrome + Lighthouse -- EN ATTENTE (a decommenter quand Takoua aura fourni
# la version exacte du Chrome utilise pour v0). Remplacer VERSION_CHROME.
# ============================================================================
# RUN curl -fsSL -o /tmp/chrome.deb "https://dl.google.com/linux/chrome/deb/pool/main/g/google-chrome-stable/google-chrome-stable_VERSION_CHROME_amd64.deb" \
#     && apt-get update \
#     && apt-get install -y --no-install-recommends /tmp/chrome.deb \
#     && rm -rf /var/lib/apt/lists/* /tmp/chrome.deb
#
# Note : Lighthouse reste hors de cette image tant que le compose n'a pas
# de service frontend (Lighthouse mesure une appli qui tourne).