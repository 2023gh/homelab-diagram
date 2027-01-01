# Security

## Reporting a problem

Please don't open a public issue for a security problem. Use the [private report form](https://github.com/Goblinmine/homelab-diagram/security/advisories/new) (**Security → Report a vulnerability**) and include:

- the version (at the bottom of the editor's **More** menu) and how you run it: online, download, Docker
- the steps to reproduce it, with a project file if it needs one
- what an attacker gets out of it

I maintain this in my spare time, so an answer can take a few days. When a fix is out, the release notes say so, with credit to you if you want it.

## Supported versions

Fixes go into the next release. Older versions don't get their own, so please update to the [latest release](https://github.com/Goblinmine/homelab-diagram/releases/latest) or the `latest` Docker image.

## Checking a download

Each release has a `SHA256SUMS.txt` next to its zips (`sha256sum -c SHA256SUMS.txt`), and the zips and the Docker image carry a signed build provenance: `gh attestation verify homelab-diagram-vX.Y.Z-linux-x64.zip --repo Goblinmine/homelab-diagram` shows that the release workflow built the file from this repository.

## Where diagrams are stored

In your browser, and in the files you save. The server stores no diagrams by default.

The [online version](https://goblinmine.github.io/homelab-diagram/) never does: it is a static site and runs only in your browser. Keeping a diagram on the server is for self-hosting only, and whoever runs that server has to turn it on (not released yet, see [#27](https://github.com/Goblinmine/homelab-diagram/pull/27)).

## What counts

For example:

- a project, template or device list file that runs code in the editor when someone opens it
- a website that reads or changes the diagram through the local server, or a way around the **Allow** question or the MCP token
- anything that sends a diagram to a third party without the user doing it
- private details that stay in an export with **Redact private details** on

These are by design:

- **A hosted server or the Docker image has no login.** Everyone who can reach it can use it. If that is too open, put a reverse proxy with a login in front.
- **The MCP token is shared.** Everyone who has it can use it, so give it only to people you trust.
- **Project files are not redacted.** A `.homelab.json` holds everything you typed in, only exports hide private details.
