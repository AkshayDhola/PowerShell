// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Management.Automation.Language;
using LineTrace;

namespace Engine
{
    public class Parsing
    {
        private const string Script = @"
                using module moduleA
                using Assembly assemblyA
                using namespace System.IO";

        [LineTrace(Iterations = 200, Warmup = 5, IncludeProjectReferences = true)]
        public void UsingStatement()
        {
            _ = Parser.ParseInput(Script, out _, out _);
        }
    }
}
