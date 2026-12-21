// ReSharper disable EntityFramework.ModelValidation.UnlimitedStringLength

using CsvHelper;

namespace Cts.Domain.DataViews.DataArchiveViews;

[CsvRecord]
public partial record RecordsCount(string Table, int Count, int Order);
