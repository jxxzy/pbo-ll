# PBO II Learning Studio V2 — release gates

Stable is not claimed until the relevant evidence is green: build and run of 11 .NET projects, console output checks, actual MVC/API integration tests including SQLite migration and validation, browser WASM/SQLite end-to-end tests, mobile smoke, and Pages deployment. CI has jobs for these; consult Actions for observed results.

Current architecture: GitHub Pages is static. Console C# uses browser WASM. MVC/API browser labs use SQLite and JavaScript teaching logic, not the edited C# source. The native projects run in a private Codespace or local Docker with trusted code. An arbitrary-code public ASP.NET backend is intentionally not deployed. Do not publish the local runner.

Remaining release gates: PDF-to-content page-level verification, wider browser/platform and accessibility testing, Docker Windows runtime, full C# semantic editor and true multi-file browser compiler, public secure hosted backend (requires infrastructure), full automated course grading. CI smoke tests are not an exhaustive unit-test suite. The current release is a candidate, not a final stable declaration.

Private Codespaces IDE source is available via start-private-ide.sh. This mode needs private forwarded ports, a session code and a working nested Docker daemon. It does not turn GitHub Pages into a compiler host. Codespaces end-to-end launch still requires verification in a real Codespace.

WASM regression tracking: static binary URLs are normalized and hosting worker sidecar mode is set before .NET initialization (upstream runtime issue #114918). Runtime checks remain mandatory; do not interpret packaging success alone as a passing browser compiler.

Added a Docker integration job for all 11 chapters, same-origin checks, path traversal rejection, native web preview and live API CRUD, plus cleanup checks. It is a release requirement; actual GitHub Codespaces proxy/token flow and Docker Desktop Windows still require independent verification.

Bab 12: Windows cross-target compile in native CI; browser serial simulation E2E and Linux runner rejection. Actual Windows GUI and physical ESP32 remain manual gates. Original PDF upload pending; no claim of completed hardware validation.

2026-12-03: first PR CI native and Docker passed, static tests 3/3 passed, browser failed on hidden sidebar link (job 143941673164). Regression test now targets the actual practice link; simulator CSV/threshold/stop tests expanded. Added Windows-native no-hardware self-test gate. Physical serial and original PDF upload remain unverified.

Advanced Bab 12 gates: Windows WPF self-test, browser Web Serial mocked stream + demo/ML/CSV, Arduino compile matrix ESP32/ESP32-C3/ESP32-S3. No evidence of actual physical hardware or Windows 10/11 compatibility until manual UAT; PDF original remains pending if absent. See praktikum/bab-12/evidence/README.md.

2026-12-03: dependency PRs #1 (setup-dotnet v6) and #2 (SwaggerUI 11.0.1) integrated on the current main baseline with both original commit histories retained. Previous failures were stale browser smoke and case-sensitive Swagger assertion; current test checks swagger-ui and OpenAPI/CRUD. Full release gates remain mandatory. A narrowly scoped post-deploy cleanup job deletes only the explicitly approved merged branches after checking ancestry and using a ref lease. Dependabot remains enabled for security/dependency updates. Original Bab 12 PDF and physical hardware evidence remain pending.
