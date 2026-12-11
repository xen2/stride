// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Diagnostics;
using Stride.Shaders.Compilers.SDSL;
using Stride.Shaders.Spirv.Building;
using Stride.Shaders.Spirv.Core.Buffers;
using Stride.Shaders.Spirv.Tools;
using Spv = Stride.Shaders.Spirv.Tools.Spv;

namespace Stride.Shaders.Parsers.Tests;

/// <summary>
/// An override replaces the method of every base that declares it with the same name and signature, so a call through
/// a composition typed as any of those bases runs the override.
/// </summary>
public class OverrideOfTwoBasesTests : IDisposable
{
    private readonly DirectoryInfo sourceDir = Directory.CreateTempSubdirectory("stride-shader-override-two-bases");

    public void Dispose()
    {
        sourceDir.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }

    private static readonly Dictionary<string, string> Shaders = new()
    {
        ["HostBase"] = """
            shader HostBase
            {
                [numthreads(1, 1, 1)]
                void CSMain() { Compute(); }

                void Compute() { }
            }
            """,
        ["Host"] = """
            shader Host : HostBase
            {
                compose VoidBase Root;

                override void Compute() { Root.Compute(); }
            }
            """,
        ["VoidBase"] = "shader VoidBase { void Compute() { } }",
        ["OtherBase"] = "shader OtherBase { void Compute() { } }",
    };

    [Theory]
    // Control: one base
    [InlineData("VoidBase")]
    [InlineData("VoidBase, OtherBase")]
    [InlineData("OtherBase, VoidBase")]
    // The second base is one the host mixes too
    [InlineData("VoidBase, HostBase")]
    [InlineData("HostBase, VoidBase")]
    public void CompositionCallsTheOverrideOfEveryBase(string bases)
    {
        foreach (var (name, code) in Shaders)
            Write(name, code);
        Write("Writer", $$"""
            shader Writer : {{bases}}
            {
                RWBuffer<float> Output;

                override void Compute() { Output[0] = 1.0; }
            }
            """);

        var source = new ShaderMixinSource
        {
            Mixins = { new ShaderClassSource("Host") },
            Compositions = { ["Root"] = new ShaderClassSource("Writer") },
        };

        var log = new LoggerResult();
        var ok = new ShaderMixer(new ShaderLoader(sourceDir.FullName, "./assets/Stride/SDSL"))
            .MergeSDSL(source, new ShaderMixer.Options(true), log, out var bytecode, out var reflection, out _, out _);
        Assert.True(ok, string.Join(Environment.NewLine, log.Messages.Select(m => m.Text)));

        // The override ran, so its buffer is still live and reflected
        var disassembly = Spv.Dis(SpirvBytecode.CreateFromSpan(bytecode), DisassemblerFlags.Name, true);
        Assert.True(reflection.ResourceBindings.Any(b => b.RawName.EndsWith("Output")), disassembly);
        Assert.Contains("OpImageWrite", disassembly);
    }

    private void Write(string name, string code)
        => File.WriteAllText(Path.Combine(sourceDir.FullName, $"{name}.sdsl"), code);
}
