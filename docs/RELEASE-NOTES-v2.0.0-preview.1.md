# Cirreum.SecretsProvider 2.0.0-preview.1 — secrets providers on .NET 11

The first preview of Cirreum.SecretsProvider 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**An instance can be turned off.** Set `"Enabled": false` on an instance to start without access to that vault, for
example on a developer's computer. Instances are enabled by default, so existing configurations load as before.

**On `Cirreum.Providers` 2.0.0-preview.1.** Everything in 1.1.6 is included.

## Compatibility

Breaking only in the target framework: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface
may still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
