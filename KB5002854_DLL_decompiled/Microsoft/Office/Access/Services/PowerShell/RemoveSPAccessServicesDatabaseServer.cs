using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class RemoveSPAccessServicesDatabaseServer : SPRemoveCmdletBase<AccessServicesDatabaseServer>
{
	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public AccessServicesDatabaseServerPipeBind DatabaseServer { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public AccessServicesDatabaseServerGroupPipeBind DatabaseServerGroup { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter Force { get; set; }

	public static bool DatabaseServerInUse(AccessServicesDatabaseServer databaseServer, RequestApplication requestApplication)
	{
		if (requestApplication.ServerReferenceId == databaseServer.ServerReferenceId)
		{
			ULS.SendTraceTag(3011803u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Database server {0} is in use at {1}", databaseServer.ServerName, requestApplication.Url);
			return true;
		}
		return false;
	}

	protected override void DeleteDataObject()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		SPServiceContext val = ServiceContext.Resolve();
		if ((SPServiceContext)null == val)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			DatabaseServerGroup.ServiceContext = val;
			AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
			DatabaseServer.ServiceContext = val;
			DatabaseServer.DatabaseServerGroup = accessServicesDatabaseServerGroup.DatabaseServerGroup;
			AccessServicesDatabaseServer resolvedDatabaseServer = ((SPCmdletPipeBind<AccessServicesDatabaseServer>)DatabaseServer).Read();
			if (((Cmdlet)this).ShouldProcess(resolvedDatabaseServer.ServerName))
			{
				SwitchParameter force = Force;
				if (!((SwitchParameter)(ref force)).IsPresent)
				{
					bool availableForCreate = resolvedDatabaseServer.DatabaseServer.AvailableForCreate;
					resolvedDatabaseServer.DatabaseServer.AvailableForCreate = false;
					((SPPersistedObject)resolvedDatabaseServer.DatabaseServer).Update();
					bool flag = false;
					try
					{
						SharePointHelperMethods.AppOperation operation = delegate(SafeSPWeb web, RequestApplication requestApplication)
						{
							if (DatabaseServerInUse(resolvedDatabaseServer, requestApplication))
							{
								throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.CmdLet_AccessService_ServerInUse));
							}
						};
						SharePointHelperMethods.ErrorHandler errorHandler = delegate(Exception exception, string errorObject)
						{
							throw exception;
						};
						SharePointHelperMethods.ExecuteForAllApps(operation, errorHandler);
						((SPPersistedObject)resolvedDatabaseServer.DatabaseServer).Delete();
						flag = true;
						return;
					}
					catch (Exception ex)
					{
						((SPCmdlet)this).WriteError(ex, (ErrorCategory)7, (object)this);
						return;
					}
					finally
					{
						if (!flag)
						{
							resolvedDatabaseServer.DatabaseServer.AvailableForCreate = availableForCreate;
							((SPPersistedObject)resolvedDatabaseServer.DatabaseServer).Update();
						}
					}
				}
				((SPPersistedObject)resolvedDatabaseServer.DatabaseServer).Delete();
			}
			else
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
