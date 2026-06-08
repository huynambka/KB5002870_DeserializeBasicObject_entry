using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal abstract class DeployDataSourceInfo
{
	public string ServerName;

	public string DatabaseName;

	public ProjectServerReportCenter.ContentTarget Target;

	public abstract string GetConnectionString(CultureInfo ci, string connectionTemplate);

	public abstract string GetSourceFile(CultureInfo ci, string connectionTemplate);

	protected DeployDataSourceInfo(string serverName, string databaseName, ProjectServerReportCenter.ContentTarget target)
	{
		ServerName = serverName;
		DatabaseName = databaseName;
		Target = target;
	}

	public static DeployDataSourceInfo GetInstance(string serverName, string databaseName, ProjectServerReportCenter.ContentTarget target)
	{
		return target switch
		{
			ProjectServerReportCenter.ContentTarget.ForOlapDb => new DeployDataSourceOlapInfo(serverName, databaseName, target), 
			ProjectServerReportCenter.ContentTarget.ForOData => new DeployDataSourceODataInfo(serverName, databaseName, target), 
			_ => throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no implementation for '{0}' target. You need to update DeployDBInfo.cs", new object[1] { target })), 
		};
	}
}
