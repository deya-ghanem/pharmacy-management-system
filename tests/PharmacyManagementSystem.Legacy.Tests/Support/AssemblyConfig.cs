using Xunit;

// Database.cs keeps its file path in static state, so tests must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
