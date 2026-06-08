using System.Collections.Generic;
using System.Management.Automation;
using System.Security;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Get", "SPAccessServicesApplication")]
internal sealed class GetSPAccessServicesApplication : SPGetCmdletBase<AccessServicesWebServiceApplication>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPServiceApplicationPipeBind Identity { get; set; }

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
	}

	protected override IEnumerable<AccessServicesWebServiceApplication> RetrieveDataObjects()
	{
		List<AccessServicesWebServiceApplication> list = new List<AccessServicesWebServiceApplication>();
		if (Identity == null)
		{
			ULS.SendTraceTag(852640u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "GetSPAccessServiceApplication.RetrieveDataObjects: Identity not specified. Returning all application");
			foreach (AccessServicesWebServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)AccessServicesWebService.Local).Applications)
			{
				try
				{
					item.DemandAdministrationReadAccess();
					list.Add(item);
				}
				catch (SecurityException)
				{
					ULS.SendTraceTag(852641u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "GetSPAccessServiceApplication.RetrieveDataObjects: User does not have access to Access Service Application {0}", ((SPPersistedObject)item).Name);
				}
			}
		}
		else
		{
			base.DataObject = Identity.Resolve();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(852642u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "GetSPAccessServiceApplication.RetrieveDataObjects: Returning the object specified by Identity");
				list.Add(base.DataObject);
			}
		}
		return list;
	}
}
