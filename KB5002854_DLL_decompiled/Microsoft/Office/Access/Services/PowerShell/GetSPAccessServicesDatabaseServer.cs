using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Get", "SPAccessServicesDatabaseServer", DefaultParameterSetName = "GetDatabaseServersParameterSet")]
internal sealed class GetSPAccessServicesDatabaseServer : SPGetCmdletBase<AccessServicesDatabaseServer>
{
	private const string GetDatabaseServersParameterSetName = "GetDatabaseServersParameterSet";

	private const string GetSingleDatabaseServerParamterSetName = "GetSingleDatabaseServerParamterSet";

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "GetDatabaseServersParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "GetSingleDatabaseServerParamterSet")]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "GetDatabaseServersParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "GetSingleDatabaseServerParamterSet")]
	public AccessServicesDatabaseServerGroupPipeBind DatabaseServerGroup { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "GetSingleDatabaseServerParamterSet")]
	public AccessServicesDatabaseServerPipeBind DatabaseServer { get; set; }

	protected override IEnumerable<AccessServicesDatabaseServer> RetrieveDataObjects()
	{
		SPServiceContext resolvedServiceContext = ServiceContext.Resolve();
		if (resolvedServiceContext == (SPServiceContext)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			yield return null;
		}
		SPServiceContextScope serviceContextScope = new SPServiceContextScope(resolvedServiceContext);
		try
		{
			AccessServicesWebServiceApplication serviceApplication = AccessServicesWebServiceApplication.Local;
			if (((PSCmdlet)this).ParameterSetName == "GetDatabaseServersParameterSet")
			{
				if (DatabaseServerGroup != null)
				{
					DatabaseServerGroup.ServiceContext = resolvedServiceContext;
					AccessServicesDatabaseServerGroup resolvedDatabaseServerGroup = ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
					{
						foreach (AccessServicesDatabaseServer databaseServer2 in resolvedDatabaseServerGroup.DatabaseServers)
						{
							yield return databaseServer2;
						}
						yield break;
					}
				}
				{
					foreach (Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup databaseServerGroup in (SPPersistedObjectCollection<Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup>)(object)serviceApplication.DatabaseServerGroups)
					{
						foreach (Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer databaseServer in (SPPersistedObjectCollection<Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer>)(object)databaseServerGroup.DatabaseServers)
						{
							yield return new AccessServicesDatabaseServer(resolvedServiceContext, databaseServerGroup, databaseServer);
						}
					}
					yield break;
				}
			}
			if (((PSCmdlet)this).ParameterSetName == "GetSingleDatabaseServerParamterSet")
			{
				AccessServicesDatabaseServer resolvedAccessServicesDatabaseServer = null;
				try
				{
					DatabaseServerGroup.ServiceContext = resolvedServiceContext;
					AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
					DatabaseServer.ServiceContext = resolvedServiceContext;
					DatabaseServer.DatabaseServerGroup = accessServicesDatabaseServerGroup.DatabaseServerGroup;
					resolvedAccessServicesDatabaseServer = ((SPCmdletPipeBind<AccessServicesDatabaseServer>)DatabaseServer).Read();
				}
				catch (InvalidOperationException)
				{
				}
				yield return resolvedAccessServicesDatabaseServer;
			}
		}
		finally
		{
			((IDisposable)serviceContextScope)?.Dispose();
		}
	}
}
