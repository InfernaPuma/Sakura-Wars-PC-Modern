# Security

The original 3.5 setup download triggered Chrome and Windows Defender warnings. The detection was never resolved by a vendor verdict. That installer remains withdrawn. Do not run it, create exclusions or disable protection.

For a suspicious file, stop using it and follow Windows Security guidance. Keep the filename, version, SHA-256 and exact detection name if available. Do not attach binaries, memory dumps, game data or saves to issues.

If GitHub offers **Security → Report a vulnerability**, use that private channel. Otherwise open a public issue asking for a private contact method without posting sensitive details. Do not include exploit instructions or personal paths.

The portable preview is unsigned. Compare hashes against a trusted release record. Matching hashes confirm identical bytes, not safety. The launcher contacts GitHub for requested updates and local build source, and python.org for the build runtime. A compatible stable ZIP needs a SHA-256 digest and the expected four files. The trust model depends on the publisher account and GitHub. WinGet can request installation of Microsoft tools after confirmation.
