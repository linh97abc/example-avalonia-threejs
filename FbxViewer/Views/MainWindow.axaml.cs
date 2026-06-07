using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using FbxViewer.ViewModels;
using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace FbxViewer.Views;

public partial class MainWindow : Window
{
    private bool _webViewReady = false;
    private string? _pendingFile = null;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnWindowLoaded;
        KeyDown += OnKeyDown;
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext!;

    // ─── Window loaded: Initialize WebView ──────────────────────────────────
    private async void OnWindowLoaded(object? sender, RoutedEventArgs e)
    {
        await InitializeWebView();
    }

    private async Task InitializeWebView()
    {
        // Load the HTML from embedded resource
        string htmlContent = LoadEmbeddedHtml();

        // Write to a temp file so relative script URLs work correctly
        // string tempPath = Path.Combine(Path.GetTempPath(), "fbx_viewer.html");
        // await File.WriteAllTextAsync(tempPath, htmlContent);

        WebViewControl.NavigationCompleted += (s, args) =>
        {
            _webViewReady = true;
            if (_pendingFile != null)
            {
                LoadFbxInWebView(_pendingFile);
                _pendingFile = null;
            }
        };

        WebViewControl.WebMessageReceived += WebView_WebMessageReceived;

        // WebViewControl.Navigated += (s, args) =>
        // {
        //     _webViewReady = true;
        //     if (_pendingFile != null)
        //     {
        //         LoadFbxInWebView(_pendingFile);
        //         _pendingFile = null;
        //     }
        // };

        // WebViewControl.Navigate(new Uri($"file:///{tempPath.Replace('\\', '/')}"));


        var htmlPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "viewer.html");

        WebViewControl.Source = new Uri(htmlPath);

    }

    private static string LoadEmbeddedHtml()
    {
        var assembly = Assembly.GetExecutingAssembly();
        // Try embedded resource first
        using var stream = assembly.GetManifestResourceStream("FbxViewer.Assets.viewer.html");
        if (stream != null)
        {
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        // Fallback: load from disk relative to assembly
        string? dir = Path.GetDirectoryName(assembly.Location);
        string filePath = Path.Combine(dir ?? ".", "Assets", "viewer.html");
        if (File.Exists(filePath))
            return File.ReadAllText(filePath);

        throw new FileNotFoundException("viewer.html not found as embedded resource or on disk.");
    }

    // ─── WebView message from Three.js ──────────────────────────────────────
    private void WebView_WebMessageReceived(object? sender, WebMessageReceivedEventArgs e)
    {
        
        try
        {
            var doc = JsonDocument.Parse(e.Body);
            string type = doc.RootElement.GetProperty("type").GetString() ?? "";

            if (type == "modelLoaded")
            {
                string name = doc.RootElement.GetProperty("name").GetString() ?? "model.fbx";
                int tris    = doc.RootElement.GetProperty("tris").GetInt32();
                int meshes  = doc.RootElement.GetProperty("meshes").GetInt32();
                int bones   = doc.RootElement.GetProperty("bones").GetInt32();

                // Dispatch to UI thread
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    ViewModel.OnModelLoaded(name, tris, meshes, bones));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebMessage parse error: {ex.Message}");
        }
    }

    // ─── Send JS command to Three.js ────────────────────────────────────────
    private void ExecuteJavaScript(string script)
    {
        if (!_webViewReady) return;
        WebViewControl.InvokeScript(script);
    }

    private void LoadFbxInWebView(string filePath)
    {
        byte[] bytes = File.ReadAllBytes(filePath);

        string base64 = Convert.ToBase64String(bytes);

        string fileName = Path.GetFileName(filePath);

        ExecuteJavaScript(
            $"loadModelFromBase64('{base64}', '{fileName.Replace("'", "\\'")}');");

        ViewModel.CurrentFilePath = filePath;
    }

    // private void LoadFbxInWebView(string filePath)
    // {
    //     // Convert path to file:// URL
    //     string url = "file:///" + filePath.Replace('\\', '/');
    //     // Escape for JS string
    //     string escaped = url.Replace("'", "\\'");
    //     ExecuteJavaScript($"loadModel('{escaped}');");
    //     ViewModel.CurrentFilePath = filePath;
    // }

    // ─── Toolbar button handlers ─────────────────────────────────────────────
    private async void OpenFile_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open FBX Model",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("FBX 3D Models") { Patterns = new[] { "*.fbx" } },
                FilePickerFileTypes.All
            }
        });

        if (files.Count == 0) return;

        string path = files[0].TryGetLocalPath() ?? files[0].Path.LocalPath;
        ViewModel.OnLoadStarted(path);

        // _webViewReady = true;
        if (_webViewReady)
            LoadFbxInWebView(path);
        else
            _pendingFile = path;
    }

    private void FitCamera_Click(object? sender, RoutedEventArgs e)
        => ExecuteJavaScript("fitCamera();");

    private void ToggleGrid_Click(object? sender, RoutedEventArgs e)
        => ExecuteJavaScript("toggleGrid();");

    private void ToggleWireframe_Click(object? sender, RoutedEventArgs e)
        => ExecuteJavaScript("toggleWireframe();");

    private void ReloadModel_Click(object? sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(ViewModel.CurrentFilePath))
        {
            ViewModel.OnLoadStarted(ViewModel.CurrentFilePath);
            LoadFbxInWebView(ViewModel.CurrentFilePath);
        }
    }

    // ─── Keyboard shortcuts ──────────────────────────────────────────────────
    private async void OnKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.O &&
            e.KeyModifiers == Avalonia.Input.KeyModifiers.Control)
        {
            OpenFile_Click(null, new RoutedEventArgs());
        }
    }
}
