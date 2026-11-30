using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using DirectPackageInstaller.Others;
using ReactiveUI;

namespace DirectPackageInstaller.ViewModels;

public class FilePickerModel : DialogModel
{
    public FilePickerModel()
    {
        CurrentDirEntries.CollectionChanged += (_, _) => this.RaisePropertyChanged(nameof(FilteredEntries));
    }

    private string _SearchQuery = string.Empty;
    public string SearchQuery
    {
        get => _SearchQuery;
        set
        {
            this.RaiseAndSetIfChanged(ref _SearchQuery, value);
            this.RaisePropertyChanged(nameof(FilteredEntries));
        }
    }

    private bool _Multiselect = false;
    public bool InMultiselect
    {
        get => _Multiselect;
        set => this.RaiseAndSetIfChanged(ref _Multiselect, value);
    }
    public ObservableCollection<FileEntry> CurrentDirEntries { get; } = new ObservableCollection<FileEntry>();

    public IEnumerable<FileEntry> FilteredEntries
    {
        get
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
                return CurrentDirEntries;

            return CurrentDirEntries.Where(entry => entry.Name.Contains(SearchQuery.Trim(), System.StringComparison.CurrentCultureIgnoreCase));
        }
    }

    public string[]? CurrentSubDirs
    {
        get => CurrentDirEntries?.Where(x => x.IsDirectory).Select(x => x.FullPath).ToArray();
        set => this.RaisePropertyChanged();
    }

    private string? _CurrentDir;
    public string? CurrentDir
    {
        get => _CurrentDir;
        set => this.RaiseAndSetIfChanged(ref _CurrentDir, value);
    }
}