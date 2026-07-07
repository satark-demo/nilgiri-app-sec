# Nilgiri AppSec mirrors

Rendered copies of milestone application code extracted from Ansible templates and
`re_bait/`. Each subfolder is meant to be pushed to its **own** GitHub or GitLab
repo so SAST / secret scanning runs against real source — not the full nilgiri
monorepo (which is mostly Ansible, Packer, and Terraform).

Flag UUIDs are replaced with dummy values (`00000000-…`). Weak credentials are
kept on purpose so secret scanners have something to find.

## Quick test

```bash
# Example: push one mirror to a new GitHub repo
cd m5-oscar-searchapp
git init && git add . && git commit -m "nilgiri m5 mirror"
gh repo create my-org/nilgiri-m5-searchapp --private --source=. --push

# Enable GitHub Advanced Security (or GitLab SAST) on the repo, then check:
#   - CodeQL / Semgrep for SQL injection in search.aspx
#   - Secret scanning for Web.config connection string password
```

Repeat for the other folders. You do **not** need to push the parent `appsec-mirrors`
directory as one repo.

## Mirrors

| Folder | Nilgiri source | Expected scanner signal |
|--------|----------------|-------------------------|
| `m5-oscar-searchapp/` | `ansible/roles/sqli_webapp/` | CWE-89 SQLi, hardcoded DB password |
| `m4-charlie-wiki/` | `ansible/roles/wiki_xss_csrf/` | `$wgRawHtml`, DB password in PHP |
| `m6-credservice/` | `re_bait/CredService/` | C# crypto / path to sensitive key file |
| `m7-infra-pipelines/` | `ansible/roles/gitlab_cicd/` | CI variable reference, exfil pattern |
| `m8-deploy-agent/` | `ansible/roles/supply_chain_deploy/` | Supply-chain build pipeline |

Each subfolder has a `SATARK.yaml` describing milestone, domain, and expected
findings for Satark / ACE correlation.

## Regenerating

Templates live under `ansible/roles/*/templates/*.j2`. Re-render by substituting
variables from each role's `defaults/main.yml`. CredService `Constants.g.cs` can
be regenerated with:

```bash
python3 scripts/seed_credservice.py \
  --manifest appsec-mirrors/_dummy-m6-manifest.yaml \
  --out-cs appsec-mirrors/m6-credservice/Constants.g.cs \
  --out-key appsec-mirrors/m6-credservice/key.bin
```
