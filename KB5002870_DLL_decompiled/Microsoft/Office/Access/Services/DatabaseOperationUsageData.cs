using System;

namespace Microsoft.Office.Access.Services;

internal class DatabaseOperationUsageData
{
	public string DatabaseName { get; set; }

	public string Operation { get; set; }

	public string PackageType { get; set; }

	public string PackageSource { get; set; }

	public string Collation { get; set; }

	public string TimeZone { get; set; }

	public Guid AppInstanceId { get; set; }
}
