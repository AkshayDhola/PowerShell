// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Reflection;

using LineTrace;

namespace Engine
{
    public class Compiler
    {
        private static readonly Dictionary<string, ScriptBlockAst> s_scriptBlocksDict;
        private static readonly List<string> s_functionNames;
        private static readonly Func<ScriptBlockAst, bool> s_compile;

        static Compiler()
        {
            string testFilePath = Path.Combine(AppContext.BaseDirectory, "assets", "compiler.test.ps1");

            var topScriptBlockAst = Parser.ParseFile(testFilePath, tokens: out _, errors: out _);
            var allFunctions = topScriptBlockAst.FindAll(ast => ast is FunctionDefinitionAst, searchNestedScriptBlocks: false);

            s_scriptBlocksDict = new Dictionary<string, ScriptBlockAst>(capacity: 16);
            s_functionNames = new List<string>(capacity: 16);

            foreach (FunctionDefinitionAst function in allFunctions)
            {
                s_functionNames.Add(function.Name);
                s_scriptBlocksDict.Add(function.Name, function.Body);
            }

            // ast => new CompiledScriptBlockData(ast, isFilter: false).Compile(true)
            Assembly sma = typeof(ScriptBlock).Assembly;
            Type dataType = sma.GetType("System.Management.Automation.CompiledScriptBlockData", throwOnError: true);
            Type metadataProvider = sma.GetType("System.Management.Automation.Language.IParameterMetadataProvider", throwOnError: true);
            ConstructorInfo ctor = dataType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, new[] { metadataProvider, typeof(bool) });
            MethodInfo compile = dataType.GetMethod("Compile", BindingFlags.Instance | BindingFlags.NonPublic, new[] { typeof(bool) });
            ParameterExpression astParameter = Expression.Parameter(typeof(ScriptBlockAst), "ast");
            s_compile = Expression.Lambda<Func<ScriptBlockAst, bool>>(
                Expression.Call(Expression.New(ctor, astParameter, Expression.Constant(false)), compile, Expression.Constant(true)),
                astParameter).Compile();
        }

        [LineTrace(Iterations = 20, Warmup = 5, IncludeProjectReferences = true)]
        public void CompileFunction() => CompileAll();

        private static void CompileAll()
        {
            foreach (string functionsToCompile in s_functionNames)
            {
                _ = s_compile(s_scriptBlocksDict[functionsToCompile]);
            }
        }
    }
}
