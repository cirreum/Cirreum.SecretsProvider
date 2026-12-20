# Cirreum.SecretsProvider v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. An instance can now be turned off.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |

## New Capabilities

| Capability | Use |
|---|---|
| `Enabled` on an instance | `false` skips the instance. `true` by default. |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Optionally, turn a vault off** where it cannot be reached, with `"Enabled": false` on the instance. Its secrets are
   then missing from the configuration, so supply the ones that the application needs another way.
3. **If your provider's settings class declares its own `Enabled`,** remove it. The compiler warns that it hides the
   new one, and the registrar does not read it.

## What Didn't Change

- The configuration: existing instances load as before, with the same sections, keys and defaults.
- `SecretsProviderRegistrar` and the checks for duplicate keys and endpoints.
- Which value wins when several sources have the same key.

## Downstream Package Impact

The secrets provider packages and the runtime packages that compose them need a version that targets `net11.0`. They
need no code for `Enabled`.

## See also

- [CHANGELOG.md](CHANGELOG.md)
