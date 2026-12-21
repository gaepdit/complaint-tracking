// ReSharper disable EntityFramework.ModelValidation.UnlimitedStringLength

using CsvHelper;

namespace Cts.Domain.DataViews.DataArchiveViews;

[CsvRecord]
public partial record ClosedComplaintAction
{
    public int ComplaintId { get; set; }
    public DateOnly ActionDate { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public DateTimeOffset? EnteredDate { get; set; }
    public string? EnteredBy { get; set; }
    public string Investigator { get; set; } = string.Empty;
}
