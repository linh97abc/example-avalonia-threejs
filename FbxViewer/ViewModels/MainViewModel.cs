using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FbxViewer.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _statusText = "Ready — open a .fbx file to begin";
    private string _modelName = "—";
    private string _triangles = "—";
    private string _meshCount = "—";
    private string _boneCount = "—";
    private bool _isLoading = false;
    private string _currentFilePath = "";

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public string ModelName
    {
        get => _modelName;
        set { _modelName = value; OnPropertyChanged(); }
    }

    public string Triangles
    {
        get => _triangles;
        set { _triangles = value; OnPropertyChanged(); }
    }

    public string MeshCount
    {
        get => _meshCount;
        set { _meshCount = value; OnPropertyChanged(); }
    }

    public string BoneCount
    {
        get => _boneCount;
        set { _boneCount = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public string CurrentFilePath
    {
        get => _currentFilePath;
        set { _currentFilePath = value; OnPropertyChanged(); }
    }

    /// <summary>
    /// Called when Three.js reports a model has loaded successfully.
    /// </summary>
    public void OnModelLoaded(string name, int tris, int meshes, int bones)
    {
        IsLoading = false;
        ModelName = name;
        Triangles = tris.ToString("N0");
        MeshCount = meshes.ToString();
        BoneCount = bones.ToString();
        StatusText = $"Loaded: {name}";
    }

    public void OnLoadStarted(string filePath)
    {
        IsLoading = true;
        StatusText = $"Loading {System.IO.Path.GetFileName(filePath)}...";
        ModelName = "Loading...";
        Triangles = "—";
        MeshCount = "—";
        BoneCount = "—";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
