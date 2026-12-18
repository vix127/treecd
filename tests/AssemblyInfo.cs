using Xunit;

// Several tests change process-wide state (the working directory and the
// console), so the test cases must not run concurrently.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
