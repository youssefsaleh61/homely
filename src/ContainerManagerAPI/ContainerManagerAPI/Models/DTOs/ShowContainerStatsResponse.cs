using Docker.DotNet.Models;

namespace ContainerManagerAPI.Models.DTOs
{
    public class ShowContainerStatsResponse
    {
        public double CpuPercentage { get; set; }
        public double MemoryUsageBytes { get; set; }
        public double MemoryLimitBytes { get; set; }
        public double MemoryPercentage { get; set; }
        public ShowContainerStatsResponse MapToBasicStats(ContainerStatsResponse stats)
        {
            var result = new ShowContainerStatsResponse();

            // 1. Calculate Memory
            if (stats.MemoryStats != null && stats.MemoryStats.Limit > 0)
            {
                result.MemoryUsageBytes = stats.MemoryStats.Usage;
                result.MemoryLimitBytes = stats.MemoryStats.Limit;
                result.MemoryPercentage = (result.MemoryUsageBytes / result.MemoryLimitBytes) * 100.0;
            }

            // 2. Calculate CPU Percentage (Standard Docker CLI Formula)
            // 1. Calculate Memory (Adjusted for Linux caching to match Docker CLI)
            if (stats.MemoryStats != null && stats.MemoryStats.Limit > 0)
            {
                double usage = stats.MemoryStats.Usage;

                // On Linux/cgroups v1, stats.MemoryStats.Stats often has a "total_inactive_file" value.
                // If it exists, we subtract it to get the "true" active memory usage.
                if (stats.MemoryStats.Stats != null && stats.MemoryStats.Stats.TryGetValue("total_inactive_file", out ulong inactiveFile))
                {
                    usage = usage - inactiveFile;
                }

                result.MemoryUsageBytes = usage;
                result.MemoryLimitBytes = stats.MemoryStats.Limit;
                result.MemoryPercentage = (result.MemoryUsageBytes / result.MemoryLimitBytes) * 100.0;
            }

            // 2. Calculate CPU Percentage (Fixed Typos & Casing)
            if (stats.CPUStats != null && stats.PreCPUStats != null)
            {
                // 1. Container's personal CPU tick delta
                double cpuDelta = (double)stats.CPUStats.CPUUsage.TotalUsage - (double)stats.PreCPUStats.CPUUsage.TotalUsage;

                // 2. Host system's total CPU tick delta
                double systemDelta = (double)stats.CPUStats.SystemUsage - (double)stats.PreCPUStats.SystemUsage;

                // 3. Get the number of CPU cores available
                uint coreCount = stats.CPUStats.OnlineCPUs;
                if (coreCount == 0)
                {
                    coreCount = (uint)(stats.CPUStats.CPUUsage.PercpuUsage?.Count ?? 1);
                }

                if (systemDelta > 0.0 && cpuDelta > 0.0)
                {
                    // (Container Work / Total Host Work) * Available Cores * 100
                    result.CpuPercentage = (cpuDelta / systemDelta) * coreCount * 100.0;
                }
            }

            return result;
        }
    }
}
