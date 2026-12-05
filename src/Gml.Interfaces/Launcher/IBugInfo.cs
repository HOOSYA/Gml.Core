using System;
using System.Collections.Generic;
using GmlCore.Interfaces.Sentry;

namespace GmlCore.Interfaces.Launcher;

public interface IBugInfo
{
    string Id { get; set; }
    public string? PcName { get; set; }
    public string? Username { get; set; }
    public IMemoryInfo? MemoryInfo { get; set; }
    public IEnumerable<IExceptionReport> Exceptions { get; set; }
    public DateTime SendAt { get; set; }
    public string? IpAddress { get; set; }
    public string? OsVersion { get; set; }
    public string? OsIdentifier { get; set; }
    ProjectType ProjectType { get; set; }
    /// <summary>Sentry level of the event: fatal, error, warning, info.</summary>
    string? Level { get; set; }
    /// <summary>Version of the application which sent the report.</summary>
    string? Release { get; set; }
    /// <summary>Anything else about the device and the user which the sender attached.</summary>
    Dictionary<string, string>? Details { get; set; }
}
