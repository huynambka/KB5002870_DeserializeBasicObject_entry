using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class DeployDataSourceOlapInfo : DeployDataSourceInfo
{
	public override string GetConnectionString(CultureInfo ci, string connectionTemplate)
	{
		return string.Format(CultureInfo.InvariantCulture, "Provider=MSOLAP.3;Integrated Security=SSPI;Persist Security Info=True;Data Source={0};Initial Catalog={1}", new object[2] { ServerName, DatabaseName });
	}

	public override string GetSourceFile(CultureInfo ci, string connectionTemplate)
	{
		return string.Empty;
	}

	public DeployDataSourceOlapInfo(string serverName, string databaseName, ProjectServerReportCenter.ContentTarget target)
		: base(serverName, databaseName, target)
	{
	}
}
