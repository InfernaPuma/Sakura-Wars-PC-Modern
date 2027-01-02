# Community translation

Use your own local script. Share only English edits you have permission to contribute. Never commit the Japanese script, game data, unapproved gameplay screenshots or a full private draft. GitHub reviews do not automatically install edits on player PCs.

1. Copy your local English.tsv to before.tsv and after.tsv outside the repository. Edit only the English cells in after.tsv. Keep each translation on a single line. Preserve choice order and separate choices with two spaces, a slash and two spaces.
2. From a source checkout, use Python 3 to export up to 100 edits at once.

   ```sh
   python translations/contribute.py ../before.tsv ../after.tsv translations/scene-01.tsv
   python translations/contribute.py
   ```

3. Inspect the two-column output. Each key is SHA-256 of the exact UTF-8 Japanese cell including any double dollar signs. Identical lines share one key across scenes. For a previously contributed key, edit its existing file. Submit a pull request describing the scene, tone, choices and any ambiguity.
4. Refresh SHA256SUMS after staging files. See [contributing](../CONTRIBUTING.md). CI rejects duplicate keys, malformed records and overlapping changes.
5. Reviewers can load a proposed TSV in **Dialogue → Story language and translations → Import TSV** over their own full table. The launcher backs up the old TSV. Unknown keys and duplicates abort the import. Review in context and set the Source cell to Reviewed after checking it. Preserve the original backup until satisfied.
