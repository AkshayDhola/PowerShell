// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Management.Automation.Runspaces;
using LineTrace;

namespace Engine
{
    public class HotPath : IDisposable
    {
        private const string PipelineScript = @"
            $null = 1..1000 | ForEach-Object { $_ * 2 } | Where-Object { $_ % 3 -eq 0 }";

        private const string FunctionDefinition = @"
            function global:Test-Binding {
                [CmdletBinding()]
                param(
                    [Parameter(Mandatory)][int] $Number,
                    [string] $Name = 'default',
                    [switch] $Flag)
                $Number
            }";

        private const string FunctionCallScript = @"
            for ($i = 0; $i -lt 1000; $i++) { $null = Test-Binding -Number $i -Name 'abc' -Flag }";

        private const string LoopScript = @"
            $total = 0
            foreach ($i in 1..1000) {
                $s = ""item $i of {0}"" -f 1000
                $total += $s.Length * 2 + $i % 7
            }
            $total";

        private const string ObjectScript = @"
            $sum = 0
            foreach ($i in 1..1000) {
                $o = [pscustomobject]@{ Id = $i; Name = ""n$i""; Tags = @('a', 'b') }
                $sum += $o.Id + $o.Name.Length + $o.Tags.Count
            }
            $sum";

        private const string RegexScript = @"
            $n = 0
            foreach ($i in 1..1000) {
                $s = ""user$i@example.com""
                if ($s -match '^(\w+)@(.+)$') { $n += $Matches[1].Length }
                $s = $s -replace '\d', '#'
                switch -regex ($s) {
                    'example' { $n++ }
                    default { }
                }
            }
            $n";

        private readonly ScriptBlock _pipeline;
        private readonly ScriptBlock _functionCall;
        private readonly ScriptBlock _loop;
        private readonly ScriptBlock _objects;
        private readonly ScriptBlock _regex;

        private readonly Runspace runspace;
        private readonly string largeScript = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "assets", "compiler.test.ps1"));

        public HotPath()
        {
            // Unless you want to run commands from any built-in modules, using 'CreateDefault2' is enough.
            runspace = RunspaceFactory.CreateRunspace(InitialSessionState.CreateDefault2());
            runspace.Open();
            Runspace.DefaultRunspace = runspace;

            ScriptBlock.Create(FunctionDefinition).Invoke();
            _pipeline = ScriptBlock.Create(PipelineScript);
            _functionCall = ScriptBlock.Create(FunctionCallScript);
            _loop = ScriptBlock.Create(LoopScript);
            _objects = ScriptBlock.Create(ObjectScript);
            _regex = ScriptBlock.Create(RegexScript);        }

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void Pipeline() => _ = _pipeline.Invoke();

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void FunctionCallBinding() => _ = _functionCall.Invoke();

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void LoopStringArithmetic() => _ = _loop.Invoke();

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void ObjectCreation() => _ = _objects.Invoke();

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void RegexAndSwitch() => _ = _regex.Invoke();

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void ParseLargeScript() => _ = Parser.ParseInput(largeScript, out _, out _);

        public void Dispose()
        {
            runspace.Dispose();
            Runspace.DefaultRunspace = null;
            GC.SuppressFinalize(this);
        }
    }
}
