# FBX Viewer — Avalonia + Three.js

Ứng dụng desktop Avalonia UI load và render file `.fbx` 3D model thông qua Three.js chạy bên trong WebView.

## Kiến trúc

```
┌─────────────────────────────────────────────┐
│           Avalonia Desktop App               │
│                                              │
│  ┌──────────┐   ┌──────────────────────────┐ │
│  │ Toolbar  │   │        WebView           │ │
│  │ (C# UI)  │   │   ┌──────────────────┐   │ │
│  │          │   │   │   Three.js       │   │ │
│  │ Open FBX │──▶│   │   FBXLoader      │   │ │
│  │ Fit      │──▶│   │   OrbitControls  │   │ │
│  │ Grid     │──▶│   │   Lights/Shadow  │   │ │
│  │ Wireframe│──▶│   └──────────────────┘   │ │
│  └──────────┘   └──────────────────────────┘ │
│                          │ postMessage        │
│  ┌─────────────────────┐ │                   │
│  │   Status Bar / Stats│◀┘                   │
│  │  Triangles / Meshes │                     │
│  └─────────────────────┘                     │
└─────────────────────────────────────────────┘
```

## Cài đặt

### Yêu cầu
- .NET 8 SDK
- Windows 10/11 (WebView2 runtime — thường đã có sẵn)
- Hoặc Linux/macOS với WebKit

### Build & Run

```bash
dotnet restore
dotnet run
```

### Publish

```bash
# Windows self-contained
dotnet publish -c Release -r win-x64 --self-contained true -o publish/

# Linux
dotnet publish -c Release -r linux-x64 --self-contained true -o publish/
```

## Sử dụng

| Thao tác | Mô tả |
|----------|-------|
| **Open File** / Ctrl+O | Mở file .fbx qua dialog |
| **Drag & Drop** | Kéo file .fbx vào cửa sổ |
| **LMB drag** | Xoay model |
| **RMB drag** | Pan camera |
| **Scroll** | Zoom in/out |
| **F** | Fit camera vào model |
| **G** | Bật/tắt grid |
| **W** | Bật/tắt wireframe |
| **Reload** | Load lại file hiện tại |

## Luồng dữ liệu

1. User click **Open File** → Avalonia `StorageProvider` mở file picker
2. C# gọi `WebViewControl.ExecuteScriptAsync("loadModel('file:///...')")`
3. Three.js `FBXLoader` load model → render với OrbitControls
4. Three.js gọi `window.chrome.webview.postMessage(JSON)` khi load xong
5. C# nhận message → cập nhật stats (triangles, meshes, bones)

## Tùy chỉnh

Sửa `Assets/viewer.html` để thay đổi:
- Màu nền, ánh sáng
- Hiệu ứng hậu kỳ (post-processing)
- Animation playback
- Environment maps / HDR lighting

## Dependencies

| Package | Version | Mục đích |
|---------|---------|----------|
| Avalonia | 11.1.0 | UI framework |
| Avalonia.WebView | 0.13.7 | Embedded browser |
| Three.js | r128 (CDN) | 3D rendering |
| FBXLoader | r128 (CDN) | Parse .fbx files |
