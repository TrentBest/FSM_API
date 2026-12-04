#!/usr/bin/env python3
"""Guard the FSM_API Pages workflow's human-authorized CiAi deployment boundary."""

from pathlib import Path
import re
import sys

workflow_path = Path(".github/workflows/pages.yml")
workflow = workflow_path.read_text(encoding="utf-8")

checks = {
    "push builds are scoped to development": re.search(
        r"(?m)^  push:\n    branches: \[development\]", workflow
    ),
    "pull requests validate against development": re.search(
        r"(?m)^  pull_request:\n    branches: \[development\]", workflow
    ),
    "manual deployment input defaults to false": re.search(
        r"(?ms)^  workflow_dispatch:\n    inputs:\n      deploy:\n"
        r".*?^        default: false\n        type: boolean$",
        workflow,
    ),
    "in-progress Pages runs are not cancelled": re.search(
        r"(?m)^  cancel-in-progress: false$", workflow
    ),
    "Pages artifact is uploaded from the DocFX output": re.search(
        r"(?ms)^      - name: Upload validated Pages artifact\n"
        r"        uses: actions/upload-pages-artifact@[0-9a-f]{40}\b"
        r".*?^          path: _site$",
        workflow,
    ),
    "deployment is gated to explicit manual dispatch on development": re.search(
        r"(?m)^    if: github\.event_name == 'workflow_dispatch' "
        r"&& github\.ref == 'refs/heads/development' "
        r"&& inputs\.deploy == true$",
        workflow,
    ),
    "deployment delegates to a SHA-pinned CiAi reusable workflow": re.search(
        r"(?m)^    uses: TrentBest/TheSingularityWorkshop\.CiAi/"
        r"\.github/workflows/deploy-pages\.yml@[0-9a-f]{40}$",
        workflow,
    ),
    "deployment permissions are limited to Pages and OIDC": re.search(
        r"(?ms)^  deploy:\n.*?^    permissions:\n"
        r"      pages: write\n      id-token: write$",
        workflow,
    ),
}

# A consumer must not bypass the shared CiAi deployment boundary.
if "uses: actions/deploy-pages@" in workflow:
    checks["no direct deployment action bypasses CiAi"] = None
else:
    checks["no direct deployment action bypasses CiAi"] = True

failed = [name for name, result in checks.items() if not result]
for name, result in checks.items():
    print(f'{"PASS" if result else "FAIL"}: {name}')

if failed:
    print(f"Pages workflow contract failed ({len(failed)} checks).", file=sys.stderr)
    raise SystemExit(1)

print("PASS: FSM_API Pages deployment contract is intact.")
