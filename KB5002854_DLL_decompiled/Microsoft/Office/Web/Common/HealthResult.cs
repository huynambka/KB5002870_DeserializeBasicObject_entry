namespace Microsoft.Office.Web.Common;

public class HealthResult
{
	public OfficeServiceType ServiceType { get; set; }

	public short Category { get; set; }

	public string CategoryName { get; set; }

	public HealthStatus Status { get; set; }

	public string Message { get; set; }

	public string ComponentOwner { get; set; }

	public int? Severity { get; set; }
}
