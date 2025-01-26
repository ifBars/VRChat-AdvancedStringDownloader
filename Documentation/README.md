# Advanced String Downloader

## Features
- Multi-segment string downloading
- Automatic type conversion
- Custom delimiters
- Runtime reloading
- Editor preview tools

## Installation
1. Import the .unitypackage
2. Add `AdvancedStringLoader` component to any GameObject
3. Configure your data source URL and delimiter

## Usage
```csharp
// Get string value
string name = downloader.GetString(0);

// Get typed value
int score = downloader.Get<int>(1);

// Check status
if (downloader.IsLoaded) { ... }