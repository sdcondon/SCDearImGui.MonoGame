using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using System.Reflection;

// Run this in "Release" and without a debugger attached.
// See https://benchmarkdotnet.org/articles/guides/console-args.html (or run app with --help)

BenchmarkSwitcher.FromAssembly(Assembly.GetExecutingAssembly()).Run(args, GetGlobalConfig());

static IConfig GetGlobalConfig()
{
    return DefaultConfig.Instance
        .WithOptions(ConfigOptions.DisableOptimizationsValidator)
#if (WINDOWSDX12 && DEBUG)
        .AddJob(Job.Default.WithCustomBuildConfiguration("Debug-WindowsDX12"));
#elif (WINDOWSDX12 && RELEASE)
        .AddJob(Job.Default.WithCustomBuildConfiguration("Release-WindowsDX12"));
#elif (DESKTOPVK && DEBUG)
        .AddJob(Job.Default.WithCustomBuildConfiguration("Debug-DesktopVK"));
#elif (DESKTOPVK && RELEASE)
        .AddJob(Job.Default.WithCustomBuildConfiguration("Release-DesktopVK"));
#endif
}