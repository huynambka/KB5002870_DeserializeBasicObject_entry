namespace Microsoft.Office.Access.Services.Host;

public interface IResponseTimeUsageProvider
{
	void WriteUsageData(ResponseTimeUsageData usageData);
}
