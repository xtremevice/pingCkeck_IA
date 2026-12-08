using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PingMonitor.Models;
using PingMonitor.Services;

namespace PingMonitor.ViewModels;

public partial class PingSiteViewModel : ViewModelBase
{
    private readonly PingSiteModel _model;
    private readonly PingService _pingService;

    [ObservableProperty]
    private string _url;

    [ObservableProperty]
    private long _lastPingMs;

    [ObservableProperty]
    private long _maxPingMs;

    [ObservableProperty]
    private double _averagePing50;

    [ObservableProperty]
    private bool _isOnline;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FavoriteText))]
    private bool _isFavorite;

    public string FavoriteText => IsFavorite ? "★ Favorite" : "☆ Favorite";

    [ObservableProperty]
    private string _statusText;

    [ObservableProperty]
    private IReadOnlyList<double> _pingHistoryPoints;

    public PingSiteViewModel(string url, int pingIntervalMs)
    {
        _url = url;
        _model = new PingSiteModel { Url = url };
        _pingService = new PingService();
        _statusText = "Waiting...";
        _pingHistoryPoints = new List<double>();

        _pingService.PingResultReceived += OnPingResultReceived;
        _pingService.StartPinging(_model, pingIntervalMs);
    }

    private void OnPingResultReceived(PingSiteModel site)
    {
        // Snapshot on the ping thread to avoid enumerating while it is modified
        var history = site.PingHistory.Select(p => (double)p).ToList();
        var last = site.LastPingMs;
        var max = site.MaxPingMs;
        var avg = site.AveragePing50;
        var online = site.IsOnline;

        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            LastPingMs = last;
            MaxPingMs = max;
            AveragePing50 = avg;
            IsOnline = online;
            StatusText = online ? $"{last} ms" : "Offline";

            // A new list instance is needed so DataPoints changes and the graph re-renders
            PingHistoryPoints = history;
        });
    }

    public void UpdateInterval(int newIntervalMs)
    {
        _pingService.StartPinging(_model, newIntervalMs);
    }

    public void Stop()
    {
        _pingService.StopPinging();
    }

    public IEnumerable<PingResult> GetPingHistory100()
    {
        return _model.PingHistory100.ToList();
    }
}
