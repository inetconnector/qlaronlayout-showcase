<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# VrelonLayout (`v1.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/vrelonlayout/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/vrelonlayout/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/vrelonlayout-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust Automatic Graph Layout, Constraint Solver, A* Obstacle Router & VAL-001..012 Validator SDK**
>
> 🌐 **Product Page:** https://renderlabels.com/vrelonlayout/ · 📖 **Manual:** https://renderlabels.com/vrelonlayout/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/vrelonlayout/#playground

![VrelonLayout Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- Hybrid 7-algorithm portfolio: Port-Aware Sugiyama Layered, Ordered Tree, Radial Tree, Stress Majorization, Timeline, Disconnected Component Packing & RoutingOnly
- Obstacle-free orthogonal & rounded-orthogonal A* router with exact port anchors, outward-normal escape stubs, self-loops, feedback channels & collision-free edge labels
- Incremental Session API with transactional GraphPatch, mental-map preservation, stale-revision rejection, atomic rollback & deterministic Undo
- Independent release-blocking validator (VAL-001 .. VAL-012) verifying identity, zero forbidden overlaps, exact port anchors, zero obstacle collisions & container containment
- Zero external Rust crates (Cargo.lock external = 0), #![forbid(unsafe_code)] core, GraphML 1.0 XXE-safe import/export & air-gapped SVG output

- **Supported Platforms:** `win-x64, linux-x64, wasm32`
- **Language Bindings:** `Rust, C, C++, C#/.NET, Python, Node.js/WASM, Go, Java, PHP, CLI`
- **Offline Licensing:** RFC 8032 Ed25519 (`VRELONLAYOUT1.0-1....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **Visual Node & Workflow Editors** | Port-aware Sugiyama layered layout with fixed ports, feedback loops & incremental Undo |
| **Enterprise Architecture & BPMN** | Hierarchical containers, swimlanes, cross-hierarchy edges & GraphML 1.0 roundtrips |
| **Network & Dependency Graphs** | Ordered Tree, Radial Tree, Stress Majorization & Timeline layouts with 0 overlaps |
| **Deterministic Publication Export** | Obstacle-free rounded-orthogonal A* routing + independent VAL-001..VAL-012 gate |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/renderlabels/vrelonlayout-showcase.git
cd vrelonlayout-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/vrelonlayout/vrelonlayout-sdk-1.0.0.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/multiport_workflow.json"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>VrelonLayout v1.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| 50 Nodes / 80 Edges (Balanced + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 4036.9 µs | 5256.5 µs | **247.7 ops/s** |
| 100 Nodes / 200 Edges (Balanced + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 21160.9 µs | 31011.9 µs | **47.3 ops/s** |
| 500 Nodes / 1,000 Edges (Interactive + VAL-001..012) | `vrelonlayout.exe (release, Win x64)` | 301064.8 µs | 360546.0 µs | **3.3 ops/s** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `RFC 8259 JSON & JSON Schema Draft 2020-12` | Implemented / Profile Verified |
| `GraphML 1.0 (XXE-safe clean-room profile)` | Implemented / Profile Verified |
| `W3C SVG 1.1/2.0 Air-Gapped Safe Subset` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6 & SPDX 3.0.1` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Deterministic geometry, constraint solving & routing core; domain-specific BPMN/UML/P&ID semantic validation remains the responsibility of host domain adapters.
- 500-node Interactive p50/p95 includes full independent VAL-001..VAL-012 validation; no macOS .dylib binary shipped.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/vrelonlayout-1.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/renderlabels/renderlabels-suite-showcase
