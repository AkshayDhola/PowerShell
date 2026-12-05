// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using LineTrace;

namespace Engine
{
    public class Scripting : IDisposable
    {
        private const string GetTypeScript = @"'String'.GetType()";
        private const string HasExtensionScript = @"[System.IO.Path]::HasExtension('')";

        private Runspace runspace;
        private readonly ScriptBlock getTypeScriptBlock;
        private readonly ScriptBlock hasExtensionScriptBlock;

        private void SetupRunspace()
        {
            // Unless you want to run commands from any built-in modules, using 'CreateDefault2' is enough.
            runspace = RunspaceFactory.CreateRunspace(InitialSessionState.CreateDefault2());
            runspace.Open();
            Runspace.DefaultRunspace = runspace;
        }

        #region Invoke-Method

        public Scripting()
        {
            SetupRunspace();
            getTypeScriptBlock = ScriptBlock.Create(GetTypeScript);
            hasExtensionScriptBlock = ScriptBlock.Create(HasExtensionScript);
        }

        [LineTrace(Iterations = 200, Warmup = 5, IncludeProjectReferences = true)]
        public void InvokeMethod_GetType()
        {
            _ = getTypeScriptBlock.Invoke();
        }

        [LineTrace(Iterations = 200, Warmup = 5, IncludeProjectReferences = true)]
        public void InvokeMethod_HasExtension()
        {
            _ = hasExtensionScriptBlock.Invoke();
        }

        #endregion

        public void Dispose()
        {
            runspace.Dispose();
            Runspace.DefaultRunspace = null;
            GC.SuppressFinalize(this);
        }
    }
}
