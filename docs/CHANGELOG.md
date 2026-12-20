# Cirreum.SecretsProvider Changelog

All notable changes to **Cirreum.SecretsProvider** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Breaking

- Targets `net11.0` only. `net10.0` applications stay on 1.x. See [MIGRATION-v2.md](MIGRATION-v2.md).

### Added

- `Enabled` on `SecretsProviderInstanceSettings`, `true` by default. An instance with `false` is skipped, so that an
  application can start without access to that vault.

### Changed

- References `Cirreum.Providers` 2.0.0-preview.1, and no longer references `Microsoft.Extensions.Hosting.Abstractions`
  directly.

## [1.1.6] - 2026-12-20

### Fixed

- The error for a missing endpoint names the instance.
- The documentation:
  - the sample provider in the README did not compile;
  - it now says which value wins when two instances, or a secret and another setting, have the same key;
  - `RegisterInstance` does not configure health checks.

## [1.1.5] - 2026-12-14

### Updated

- Updated NuGet packages (.NET 10.0.16 security servicing wave).

## [1.1.4] - 2026-11-29

### Updated

- Updated NuGet packages (.NET 10.0.15 servicing wave).

## [1.1.3] - 2026-10-25

### Updated

- Updated NuGet packages.

## [1.1.2] - 2026-08-23

### Updated

- Updated NuGet packages.

## [1.1.1] - 2026-08-16

### Updated

- Updated NuGet packages.

## [1.1.0] - 2026-07-29

### Added

- `Credential` on `SecretsProviderInstanceSettings` — optional identity-based credential
  configuration, surfaced as a nested `Credential` block (`Mode`: `Default` / `ManagedIdentity` /
  `Developer`, plus optional `IdentityId`) using the shared `CredentialSettings` taxonomy from
  `Cirreum.Providers` 1.3.0. Nullable by design: absent means the implementation's default
  credential behavior, and implementations can distinguish configured-from-not (e.g. to fail fast
  on contradictory settings). Identity-capable providers consume it; key-only providers ignore it.

### Updated

- Updated NuGet packages.

## [1.0.22] - 2026-07-20

### Fixed

- The registrar's duplicate-registration guards were process-global static state
  (instance keys and endpoint hashes): a second host composed in the same process
  (the integration-test norm) was rejected for re-using an instance key or endpoint
  its own composition had never seen. All guard state now lives in the service
  collection, so hosts are fully isolated (ADR-0028 principle; same defect class
  fixed in `Cirreum.AuthenticationProvider` 1.3.0 and `Cirreum.IdentityProvider`
  1.0.8). The public `ValidateEndpoint` extension gains an `IServiceCollection`
  parameter to carry the composition scope — source-breaking in the strict sense,
  shipped as a patch because the method's only caller is the registrar base itself
  and no external consumers exist (same precedent as the 1.1.3
  `AddCoordination` → `ConfigureCoordination` rename in
  `Cirreum.AuthenticationProvider`).
- First test suite (`tests/Cirreum.SecretsProvider.Tests.slnx`): the registration
  guards and cross-composition isolation.

## [1.0.21] - 2026-07-18

### Updated

- Updated NuGet packages.

## [1.0.20] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.19] - 2026-07-04

### Updated

- Updated NuGet packages.

## [1.0.18] - 2026-06-05

### Fixed

- Updated dependencies to their latest versions to pick up upstream fixes:
  - `Cirreum.Providers` `1.1.1` → `1.2.1`
  - `Microsoft.Extensions.Hosting.Abstractions` `10.0.7` → `10.0.8`

## [1.0.17]

Baseline entry. Prior history predates this changelog.
