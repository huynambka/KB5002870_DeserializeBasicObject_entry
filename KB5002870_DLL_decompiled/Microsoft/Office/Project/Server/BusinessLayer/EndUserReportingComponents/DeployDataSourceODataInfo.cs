using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class DeployDataSourceODataInfo : DeployDataSourceInfo
{
	public override string GetConnectionString(CultureInfo ci, string connectionTemplate)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/ProjectData/[{1}]/", new object[2] { ServerName, ci.Name });
		return string.Format(ci, connectionTemplate, new object[2] { text, text });
	}

	public override string GetSourceFile(CultureInfo ci, string connectionTemplate)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/ProjectData/[{1}]/", new object[2] { ServerName, ci.Name });
		return string.Format(ci, connectionTemplate, new object[1] { text });
	}

	public DeployDataSourceODataInfo(string serverName, string databaseName, ProjectServerReportCenter.ContentTarget target)
		: base(serverName, databaseName, target)
	{
	}
}
