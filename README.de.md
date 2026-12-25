<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# VrelonLayout (`v1.0.0`) — Offizielles Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/de/vrelonlayout/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/de/vrelonlayout/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/vrelonlayout-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust Automatisches Graph-Layout, Constraint-Solver, A*-Hindernis-Router & Validator-SDK**
>
> 🌐 **Produktseite (DE):** https://renderlabels.com/de/vrelonlayout/ · 📖 **Handbuch:** https://renderlabels.com/vrelonlayout/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/vrelonlayout/#playground

![VrelonLayout Preview](./samples/previews/preview.svg)

## Überblick & Kernfunktionen

- Hybrid 7-algorithm portfolio: Port-Aware Sugiyama Layered, Ordered Tree, Radial Tree, Stress Majorization, Timeline, Disconnected Component Packing & RoutingOnly
- Obstacle-free orthogonal & rounded-orthogonal A* router with exact port anchors, outward-normal escape stubs, self-loops, feedback channels & collision-free edge labels
- Incremental Session API with transactional GraphPatch, mental-map preservation, stale-revision rejection, atomic rollback & deterministic Undo
- Independent release-blocking validator (VAL-001 .. VAL-012) verifying identity, zero forbidden overlaps, exact port anchors, zero obstacle collisions & container containment
- Zero external Rust crates (Cargo.lock external = 0), #![forbid(unsafe_code)] core, GraphML 1.0 XXE-safe import/export & air-gapped SVG output

- **Unterstützte Plattformen:** `win-x64, linux-x64, wasm32`
- **Sprach-Bindings:** `Rust, C, C++, C#/.NET, Python, Node.js/WASM, Go, Java, PHP, CLI`
- **Offline-Lizenzierung:** RFC 8032 Ed25519 (`VRELONLAYOUT1.0-1....`) — kein Phone-Home, keine Telemetrie, 100 % Air-Gap-fähig.

## Branchen- & Einsatzszenarien

| Branche / Anwendungsfall | Typischer Produktions-Workflow |
|---|---|
| **Visuelle Node- & Workflow-Editoren** | Portbewusstes Sugiyama-Layout mit fixierten Ports, Feedback-Loops & inkrementellem Undo |
| **Enterprise-Architektur & BPMN** | Hierarchische Container, Swimlanes, Cross-Hierarchy-Kanten & GraphML-1.0-Roundtrips |
| **Netzwerk- & Abhängigkeitsgraphen** | Ordered Tree, Radial Tree, Stress Majorization & Timeline ohne Überlappungen |
| **Deterministischer Publikationsexport** | Hindernisfreies abgerundetes A*-Routing + unabhängiges VAL-001..VAL-012-Gate |

## 60-Sekunden-Schnellstart

```bash
# 1. Showcase-Repository klonen
git clone https://github.com/renderlabels/vrelonlayout-showcase.git
cd vrelonlayout-showcase

# 2. Offizielles Multi-Architektur-SDK von renderlabels.com laden
#    https://renderlabels.com/vrelonlayout/vrelonlayout-sdk-1.0.0.zip

# 3. Python-Schnellstart ausführen
python examples/python/quickstart.py

# 4. Branchen-Szenario ausführen
python examples/scenarios/enterprise_scenario.py
```

## Integrationsarchitektur

```mermaid
flowchart LR
  In["Synthetischer Input<br/>samples/inputs/multiport_workflow.json"] --> App["Host-App<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stabile C-ABI / WASM-ABI<br/>VrelonLayout v1.0.0"]
  ABI --> Out["Deterministischer Output<br/>SVG / PDF / JSON / Validierung"]
```

Siehe [docs/ARCHITECTURE.de.md](./docs/ARCHITECTURE.de.md) für Details.

## Verifizierte Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Schnittstelle | p50 | p95 | Durchsatz |
|---|---|---:|---:|---:|
| 50 Nodes / 80 Edges (Balanced + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 4036.9 µs | 5256.5 µs | **247.7 ops/s** |
| 100 Nodes / 200 Edges (Balanced + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 21160.9 µs | 31011.9 µs | **47.3 ops/s** |
| 500 Nodes / 1,000 Edges (Interactive + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 301064.8 µs | 360546.0 µs | **3.3 ops/s** |

## Standards, Konformität & Transparente Grenzen

| Standard / Spezifikation | Status |
|---|---|
| `RFC 8259 JSON & JSON Schema Draft 2020-12` | Implemented / Profile Verified |
| `GraphML 1.0 (XXE-safe clean-room profile)` | Implemented / Profile Verified |
| `W3C SVG 1.1/2.0 Air-Gapped Safe Subset` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6 & SPDX 3.0.1` | Implemented / Profile Verified |

**Transparente Leistungsgrenzen:**
- Deterministic geometry, constraint solving & routing core; domain-specific BPMN/UML/P&ID semantic validation remains the responsibility of host domain adapters.
- 500-node Interactive p50/p95 includes full independent VAL-001..VAL-012 validation; no macOS .dylib binary shipped.

## Lizenzierung, 14-Tage-Testkey & Offizielle Links

- **Showcase-Code in diesem Repo:** MIT-Lizenz ([LICENSE](./LICENSE))
- **Kommerzielle SDK-Binärdateien & 14-Tage-Testkey:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/vrelonlayout-1.0.0.cdx.json
- **Umbrella Suite Hub (alle 12 SDKs):** https://github.com/renderlabels/renderlabels-suite-showcase
