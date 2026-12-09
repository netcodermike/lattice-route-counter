# Lattice Route Counter

Count monotone lattice routes around blocked coordinates using dynamic programming.

![Sample run from Lattice Route Counter](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

A route starts at (0,0), ends at (width,height), and takes steps right or up. Counts are decimal strings so large results retain precision.

Set the optional JSON field `includePath` to `true` for an example route with `R` and `U` steps. The app prefers right when an onward route exists and returns `null` if no route is possible.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and covers valid and invalid inputs and the optional report fields.
