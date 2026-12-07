using Cts.AppServices.Utilities;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Cts.AppServices.Complaints.QueryDto;

public record ComplaintPublicSearchDto : IBasicSearchDisplay
{
    // Sorting

    public SortBy Sort { get; init; } = SortBy.IdDesc;

    // Status

    [Display(Name = "Complaint Status")]
    public PublicSearchStatus? Status { get; init; }

    // Dates

    [Display(Name = "From")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = DateTimeFormats.DateOnlyInput, ApplyFormatInEditMode = true)]
    public DateOnly? DateFrom { get; init; }

    [Display(Name = "Through")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = DateTimeFormats.DateOnlyInput, ApplyFormatInEditMode = true)]
    public DateOnly? DateTo { get; init; }

    // Complaint

    [Display(Name = "Description of Complaint")]
    [StringLength(100)]
    public string? Description { get; set; }

    [Display(Name = "Type of Complaint")]
    public Guid? Concern { get; init; }

    // Source

    [Display(Name = "Source")]
    [StringLength(100)]
    public string? SourceName { get; set; }

    // Location

    [Display(Name = "County")]
    public string? County { get; set; }

    [Display(Name = "Street")]
    [StringLength(100)]
    public string? Street { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    [Display(Name = "State")]
    public string? State { get; init; }

    [Display(Name = "Postal Code")]
    [StringLength(10)]
    public string? PostalCode { get; set; }

    // UI Routing
    public IDictionary<string, string?> AsRouteValues() => new Dictionary<string, string?>
    {
        { nameof(Sort), Sort.ToString() },
        { nameof(Status), Status?.ToString() },
        { nameof(DateFrom), DateFrom?.ToString(DateTimeFormats.RouteValue, CultureInfo.InvariantCulture) },
        { nameof(DateTo), DateTo?.ToString(DateTimeFormats.RouteValue, CultureInfo.InvariantCulture) },
        { nameof(Description), Description },
        { nameof(Concern), Concern?.ToString() },
        { nameof(SourceName), SourceName },
        { nameof(County), County },
        { nameof(Street), Street },
        { nameof(City), City },
        { nameof(State), State },
        { nameof(PostalCode), PostalCode },
    };

    public ComplaintPublicSearchDto TrimAll() => this with
    {
        Description = Description?.Trim(),
        SourceName = SourceName?.Trim(),
        County = County?.Trim(),
        Street = Street?.Trim(),
        City = City?.Trim(),
        PostalCode = PostalCode?.Trim(),
    };
}
