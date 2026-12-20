#!/usr/bin/env python3
"""Guard the FSM_API Pages workflow's exact-source and Sith-gated CiAi deployment boundary."""

from pathlib import Path
import re
import sys

workflow_path = Path(".github/workflows/pages.yml")
workflow = workflow_path.read_text(encoding="utf-8")
stamper = Path("scripts/stamp_pages_jazz_hands.py").read_text(encoding="utf-8")

checks = {
    "every development push builds the Pages experience": re.search(
        r"(?m)^  push:\n    branches: \[development\]$",
        workflow,
    ),
    "pull requests retain development validation and allow stacked experience PRs": re.search(
        r"(?m)^  pull_request:\n(?:    #.*\n)?    branches: \[development, 'experience/\*\*'\]$",
        workflow,
    ),
    "manual redeployment input defaults to false": re.search(
        r"(?ms)^  workflow_dispatch:\n    inputs:\n      deploy:\n"
        r".*?^        default: false\n        type: boolean$",
        workflow,
    ),
    "in-progress Pages runs are not cancelled": re.search(
        r"(?m)^  cancel-in-progress: false$",
        workflow,
    ),
    "Pages artifact is uploaded from the DocFX output": re.search(
        r"(?ms)^      - name: Upload validated Pages artifact\n"
        r"        uses: actions/upload-pages-artifact@[0-9a-f]{40}\b"
        r".*?^          path: _site$",
        workflow,
    ),
    "Jazz Hands signature links to the canonical StoryBuilder Pages experience": 'href="https://trentbest.github.io/StoryBuilder/"' in stamper,
    "Jazz Hands stamping uses the tested artifact stamper": re.search(
        r"(?m)^      - name: Stamp Jazz Hands onto every published HTML page\n"
        r"        run: python3 scripts/stamp_pages_jazz_hands\.py --root _site$",
        workflow,
    ),
    "exact-source validation gate runs on development pushes or explicit manual redeploy": re.search(
        r"(?m)^  source-validation-gate:\n"
        r"    name: Require exact-source \.NET validation before deployment\n"
        r"    if: \$\{\{ github\.event_name == 'push' \|\| "
        r"\(github\.event_name == 'workflow_dispatch' && inputs\.deploy == true\) \}\}$",
        workflow,
    ),
    "exact-source gate waits for the matching .NET push workflow to succeed": all(
        token in workflow
        for token in (
            'repos/$GH_REPO/actions/runs?head_sha=$SOURCE_SHA&per_page=100',
            'select(.name == ".NET" and .event == "push")',
            'completed:success:*',
            'Exact-source .NET workflow did not pass',
        )
    ),
    "Sith publication gate runs on development pushes or explicit manual redeploy": re.search(
        r"(?m)^  sith-publication-gate:\n"
        r"    name: Evaluate Sith branch inventory before publication\n"
        r"    if: \$\{\{ github\.event_name == 'push' \|\| "
        r"\(github\.event_name == 'workflow_dispatch' && github\.ref == 'refs/heads/development' "
        r"&& inputs\.deploy == true\) \}\}$",
        workflow,
    ),
    "Sith publication gate queries the live branch inventory and emits an explicit hold decision": all(
        token in workflow
        for token in (
            'gh api --paginate "repos/$GH_REPO/branches?per_page=100"',
            "set -euo pipefail",
            "printf '%s\\n' development master",
            'diff -u "$expected_file" "$actual_file"',
            'publish_allowed=false',
            'publish_allowed=true',
            'Pages publication held by Sith policy',
            'needs.sith-publication-gate.outputs.publish_allowed == \'true\'',
        )
    ),
    "deployment requires Pages build, exact-source .NET, and Sith gates": re.search(
        r"(?m)^    needs: \[build, source-validation-gate, sith-publication-gate\]$",
        workflow,
    ),
    "deployment requires an affirmative Sith output as well as a development push or manual redeploy": re.search(
        r"(?m)^    if: github\.ref == 'refs/heads/development' && "
        r"\(github\.event_name == 'push' \|\| "
        r"\(github\.event_name == 'workflow_dispatch' && inputs\.deploy == true\)\) "
        r"&& needs\.sith-publication-gate\.outputs\.publish_allowed == 'true'$",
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
    "Pages artifact records exact head and base provenance": all(
        token in workflow
        for token in (
            'HEAD_REF: ' + '$' + '{{ github.head_ref || github.ref_name }}',
            'HEAD_SHA: ' + '$' + '{{ github.event.pull_request.head.sha || github.sha }}',
            'BASE_REF: ' + '$' + "{{ github.event.pull_request.base.ref || '' }}",
            'BASE_SHA: ' + '$' + "{{ github.event.pull_request.base.sha || '' }}",
            '"headRef": os.environ["HEAD_REF"]',
            '"headSha": os.environ["HEAD_SHA"]',
            '"baseRef": os.environ["BASE_REF"] or None',
            '"baseSha": os.environ["BASE_SHA"] or None',
        )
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
