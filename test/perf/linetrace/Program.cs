// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using LineTrace;

namespace Engine
{
    /// <summary>
    /// Runs the [LineTrace] cases of this assembly: <c>dotnet run -c Release -- [filter...]</c> writes the HTML report
    /// to <c>LineTrace.Artifacts</c>.
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args) => LineTraceRunner.Run(typeof(Program).Assembly, args);
    }
}
