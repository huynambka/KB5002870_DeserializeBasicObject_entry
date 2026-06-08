using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Get", "SPAccessServicesDatabaseServerGroup")]
internal sealed class GetSPAccessServicesDatabaseServerGroup : SPGetCmdletBase<AccessServicesDatabaseServerGroup>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 1)]
	public AccessServicesDatabaseServerGroupPipeBind DatabaseServerGroup { get; set; }

	protected override IEnumerable<AccessServicesDatabaseServerGroup> RetrieveDataObjects()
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
			if (DatabaseServerGroup == null)
			{
				foreach (Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup databaseServerGroup in (SPPersistedObjectCollection<Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup>)(object)serviceApplication.DatabaseServerGroups)
				{
					yield return new AccessServicesDatabaseServerGroup(resolvedServiceContext, databaseServerGroup);
				}
				yield break;
			}
			DatabaseServerGroup.ServiceContext = resolvedServiceContext;
			yield return ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
		}
		finally
		{
			((IDisposable)serviceContextScope)?.Dispose();
		}
	}
}
