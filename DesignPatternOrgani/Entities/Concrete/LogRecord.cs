using DesignPatternOrgani.Entities.Common;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Entities.Concrete;

public class LogRecord : BaseEntity
{
    public AppLogLevel Level { get; set; }
    public string Message { get; set; } = null!;
    public string? Source { get; set; }
    public string? UserName { get; set; }
}