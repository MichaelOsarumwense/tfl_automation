// Feature files run in parallel. This is safe because every scenario builds its own
// state (no scenario depends on another having run first) and the shared HTTP client is thread-safe.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]
