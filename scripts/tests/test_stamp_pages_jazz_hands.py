from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from stamp_pages_jazz_hands import MARK_ID, STYLE_ID, stamp_site


class StampPagesJazzHandsTests(unittest.TestCase):
    def test_stamps_complete_documents_and_preserves_docfx_toc_fragment(self) -> None:
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            (root / "index.html").write_text(
                "<html><head><title>Home</title></head><body>Home</body></html>",
                encoding="utf-8",
            )
            toc = "<ul><li>Navigation</li></ul>"
            (root / "toc.html").write_text(toc, encoding="utf-8")

            self.assertEqual((1, 1), stamp_site(root))
            document = (root / "index.html").read_text(encoding="utf-8")
            self.assertIn(f'id="{STYLE_ID}"', document)
            self.assertIn(f'id="{MARK_ID}"', document)
            self.assertIn('href="https://trentbest.github.io/StoryBuilder/"', document)
            self.assertEqual(toc, (root / "toc.html").read_text(encoding="utf-8"))

    def test_stamping_is_idempotent(self) -> None:
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            page = root / "index.html"
            page.write_text(
                "<html><head></head><body>Home</body></html>",
                encoding="utf-8",
            )

            self.assertEqual((1, 0), stamp_site(root))
            self.assertEqual((1, 0), stamp_site(root))
            document = page.read_text(encoding="utf-8")
            self.assertEqual(1, document.count(f'id="{STYLE_ID}"'))
            self.assertEqual(1, document.count(f'id="{MARK_ID}"'))

    def test_rejects_unrecognized_incomplete_html(self) -> None:
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            (root / "unexpected.html").write_text("<div>fragment</div>", encoding="utf-8")

            with self.assertRaisesRegex(ValueError, "Unexpected incomplete HTML document"):
                stamp_site(root)


if __name__ == "__main__":
    unittest.main()
