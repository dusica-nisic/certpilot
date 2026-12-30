# CertPilot

![CI](https://github.com/dusica-nisic/certpilot/actions/workflows/ci.yml/badge.svg)

CertPilot is a PKI platform for issuing, automatically renewing and revoking X.509 certificates, with agents that manage certificates on servers and a module for signing PDF documents.

> 🚧 Work in progress — built step by step as a learning and portfolio project.

## Why

Public TLS certificate lifetimes are getting shorter (down to 47 days by 2029), so manual renewal no longer scales. CertPilot shows how a small organization can run its own certificate authority and automate the whole certificate lifecycle.

## Planned features

- **CA core** — two-level CA hierarchy (offline Root CA, Issuing CAs), certificate profiles, CRL and OCSP
- **RA portal** — React web portal for requesting, approving and revoking certificates; keys generated in the browser
- **Agents** — .NET agents that enroll with a one-time token, then request, install and renew certificates over mTLS
- **Document signing** — PAdES signatures for PDF files with RFC 3161 timestamps and a public verification page

## Tech stack

.NET 10 · ASP.NET Core · PostgreSQL · React · Docker · GitHub Actions

## Getting started

Requirements: .NET 10 SDK, Docker Desktop

```bash
git clone https://github.com/dusica-nisic/certpilot.git
cd certpilot
cp .env.example .env   # then set your own password in .env
docker compose up -d
dotnet build
```

## Project structure

```
src/
  CertPilot.Core/   cryptography and PKI logic (class library)
  CertPilot.Cli/    command-line tool for the Root CA ceremony
docker-compose.yml  local PostgreSQL database
```

## Roadmap

- [x] Phase 0 — project setup (solution, Docker, CI)
- [ ] Module 1 — CA core
- [ ] Module 2 — RA portal
- [ ] Module 3 — agents
- [ ] Module 4 — document signing