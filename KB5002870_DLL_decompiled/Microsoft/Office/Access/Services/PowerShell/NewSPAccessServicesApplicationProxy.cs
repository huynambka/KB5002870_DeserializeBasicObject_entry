using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("New", "SPAccessServicesApplicationProxy", SupportsShouldProcess = true)]
internal sealed class NewSPAccessServicesApplicationProxy : SPNewCmdletBase<AccessServicesWebServiceApplicationProxy>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceApplication application { get; set; }

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2184531u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplicationProxy.InternalValidate: Skipped because application is null");
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override AccessServicesWebServiceApplicationProxy CreateDataObject()
	{
		try
		{
			AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = null;
			string name = ((SPPersistedObject)application).Name;
			if (((Cmdlet)this).ShouldProcess(name))
			{
				accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)AccessServicesWebService.Local.CreateProxy(name, checkIfExist: false, application, null);
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update(true);
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Provision();
				ULS.SendTraceTag(2184532u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplicationProxy.CreateDataObject: Created new proxy {0} for application {1}", ((SPPersistedObject)accessServicesWebServiceApplicationProxy).Name, name);
			}
			else
			{
				ULS.SendTraceTag(2184533u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplicationProxy.CreateDataObject: Skipped {0}", name);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			return accessServicesWebServiceApplicationProxy;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2184534u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}
}
