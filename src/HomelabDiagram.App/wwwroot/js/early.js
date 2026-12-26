// Runs before the .NET runtime loads. A file of its own, not a script in index.html: the page's Content-Security-Policy
// allows scripts from this site only, so nothing written into the page can run.

// Plain http on another address than this computer's (http://nas:8080, a self-hosted container) is not a
// secure context: the browser leaves out crypto.subtle there. The .NET runtime's dotnet.js checks for it as
// soon as it loads, before any option is read, and stops ("This engine doesn't support crypto.subtle"),
// although it only uses it for the interpreter PGO cache, which is off. The editor doesn't use it either.
// An empty stand-in lets it start; HTTPS, localhost and 127.0.0.1 are unchanged.
if (!window.isSecureContext && window.crypto && !window.crypto.subtle)
  Object.defineProperty(window.crypto, 'subtle', { value: {}, configurable: true });

// Hosted under a sub-path (HOMELAB_BASE_PATH=/diagram) and opened outside of it (the container's own port, without
// the proxy): go there, because the editor only starts below its base address.
(function () {
  var base = new URL(document.baseURI).pathname;
  if (!location.pathname.startsWith(base)) location.replace(base);
})();
