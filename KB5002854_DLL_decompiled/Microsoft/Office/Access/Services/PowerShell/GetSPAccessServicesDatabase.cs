using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Get", "SPAccessServicesDatabase")]
internal sealed class GetSPAccessServicesDatabase : SPGetCmdletBase<AccessServicesDatabase>
{
	private bool m_accessAppsOnly = true;

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public AccessServicesDatabasePipeBind Identity { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 1)]
	public SPContentDatabasePipeBind ContentDb { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 2)]
	public bool AccessAppsOnly
	{
		get
		{
			return m_accessAppsOnly;
		}
		set
		{
			m_accessAppsOnly = value;
		}
	}

	private bool Include(SafeSPWeb web)
	{
		if (AccessAppsOnly)
		{
			return web.IsAccessWeb;
		}
		return web.AppDatabaseServerReferenceId != Guid.Empty && web.AppDatabaseName != null;
	}

	protected override IEnumerable<AccessServicesDatabase> RetrieveDataObjects()
	{
		try
		{
			List<AccessServicesDatabase> databases = new List<AccessServicesDatabase>();
			if (Identity != null)
			{
				databases.Add(((SPCmdletPipeBind<AccessServicesDatabase>)Identity).Read());
			}
			else
			{
				SharePointHelperMethods.AppOperation operation = delegate(SafeSPWeb web, RequestApplication requestApplication)
				{
					if (Include(web))
					{
						AccessServicesDatabase accessServicesDatabase = new AccessServicesDatabase(requestApplication);
						databases.Add(accessServicesDatabase);
						if (accessServicesDatabase.DatabaseServer == null)
						{
							ULS.SendTraceTag(2410466u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "No server information for Access Services Database at '{0}' with ServerReferenceId: {1}.", requestApplication.Url, requestApplication.ServerReferenceId);
							((Cmdlet)this).WriteWarning(string.Format(CultureInfo.InvariantCulture, "No server information for Access Services Database at '{0}' with ServerReferenceId: {1}.", new object[2] { requestApplication.Url, requestApplication.ServerReferenceId }));
						}
					}
				};
				SharePointHelperMethods.ErrorHandler errorHandler = delegate(Exception exception, string errorObject)
				{
					((SPCmdlet)this).WriteError(exception, (ErrorCategory)7, (object)errorObject);
				};
				if (ContentDb != null)
				{
					SharePointHelperMethods.ExecuteForAllApps(operation, ContentDb.Read().WebApplication, errorHandler);
				}
				else
				{
					SharePointHelperMethods.ExecuteForAllApps(operation, errorHandler);
				}
			}
			return databases;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1640140u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}
}
