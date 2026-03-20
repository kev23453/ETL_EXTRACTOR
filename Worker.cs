using Application.Interfaces;

public class Worker : BackgroundService
{
    private readonly IEnumerable<IExtractor> _extractors;

    public Worker(IEnumerable<IExtractor> extractors)
    {
        _extractors = extractors;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        foreach (var extractor in _extractors)
        {
            await extractor.ExtractAsync();
        }
    }
}