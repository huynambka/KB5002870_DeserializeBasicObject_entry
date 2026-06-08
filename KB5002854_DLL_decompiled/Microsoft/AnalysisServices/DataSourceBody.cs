using System;

namespace Microsoft.AnalysisServices;

internal class DataSourceBody : MajorObjectBody
{
	public string connectionString;

	public TimeSpan timeout = Defaults.DataSource_Timeout;

	public ConnectionStringSecurity connectionStringSecurity;

	public ImpersonationInfo impersonationInfo;

	public DataSourceIsolation isolation;

	public string managedProvider;

	public DataSourcePermissionCollection dataSourcePermissions;

	public int maxActiveConnections = 10;

	public ImpersonationInfo queryImpersonationInfo;

	public string queryHints;

	public DataSourceBody(DataSource parent)
		: base((MajorObject)(object)parent)
	{
		dataSourcePermissions = new DataSourcePermissionCollection(parent);
	}
}
