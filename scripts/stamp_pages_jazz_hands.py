#!/usr/bin/env python3
"""Stamp the shared Jazz Hands affordance onto complete DocFX HTML documents.

DocFX also emits toc.html as an HTML fragment used by the navigation system.
It is intentionally validated but not decorated as a standalone document.
"""
from __future__ import annotations

import argparse
from pathlib import Path

STYLE_ID = "singularity-jazz-hands-style"
MARK_ID = "singularity-jazz-hands"
STYLE = """<style id="singularity-jazz-hands-style">#singularity-jazz-hands{position:fixed;left:12px;bottom:12px;z-index:2147483000;display:flex;align-items:center;gap:8px;padding:7px 11px;border:1px solid #f4cf78;border-radius:999px;background:rgba(10,14,25,.94);color:#ffe6a3;text-decoration:none;box-shadow:0 0 22px #f4cf7833;font:800 10px/1.2 ui-monospace,Consolas,monospace;letter-spacing:.14em}#singularity-jazz-hands .hands{display:inline-block;font:normal 22px/1 system-ui,sans-serif;transform-origin:50% 70%;animation:singularity-jazz 1.8s ease-in-out infinite}@keyframes singularity-jazz{0%,100%{transform:rotate(-9deg) scale(1)}50%{transform:rotate(9deg) scale(1.12)}}@media(prefers-reduced-motion:reduce){#singularity-jazz-hands .hands{animation:none}}@media(max-width:520px){#singularity-jazz-hands{left:7px;bottom:7px}}</style>"""
MARK = '<a id="singularity-jazz-hands" href="https://github.com/TrentBest/StoryBuilder" aria-label="Jazz hands: explore the connected repository story"><span class="hands" aria-hidden="true">👐</span><span>JAZZ HANDS</span></a>'


def stamp_site(root: Path) -> tuple[int, int]:
    """Stamp complete documents and validate the known DocFX navigation fragment."""
    pages = sorted(root.rglob("*.html"))
    if not pages:
        raise ValueError(f"No HTML pages found under {root}")

    stamped = 0
    fragments = 0
    for page in pages:
        html = page.read_text(encoding="utf-8")
        has_head = "</head>" in html
        has_body = "</body>" in html

        if not has_head and not has_body and page.relative_to(root).as_posix() == "toc.html":
            if not html.strip():
                raise ValueError(f"DocFX navigation fragment is empty: {page}")
            fragments += 1
            continue

        if not has_head or not has_body:
            raise ValueError(f"Unexpected incomplete HTML document: {page}")

        if f'id="{STYLE_ID}"' not in html:
            html = html.replace("</head>", STYLE + "\n</head>", 1)
        if f'id="{MARK_ID}"' not in html:
            html = html.replace("</body>", MARK + "\n</body>", 1)
        page.write_text(html, encoding="utf-8")
        stamped += 1

    if stamped == 0:
        raise ValueError(f"No complete HTML documents found under {root}")
    return stamped, fragments


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path("_site"))
    args = parser.parse_args()
    stamped, fragments = stamp_site(args.root)
    print(
        f"Jazz Hands verified on {stamped} complete HTML document(s); "
        f"validated and preserved {fragments} DocFX navigation fragment(s)."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
