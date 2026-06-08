using System.Collections.Generic;
using System.Management.Automation;
using System.Security;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Server.PowerShell;

[Cmdlet("Get", "SPAccessServiceApplication")]
internal sealed class GetSPAccessServiceApplication : SPGetCmdletBase<AccessServerWebServiceApplication>
{
	private SPAccessServiceApplicationPipeBind m_pipeBind;

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPAccessServiceApplicationPipeBind Identity
	{
		get
		{
			return m_pipeBind;
		}
		set
		{
			m_pipeBind = value;
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
	}

	protected override IEnumerable<AccessServerWebServiceApplication> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<AccessServerWebServiceApplication>)Identity).Read();
		}
		List<AccessServerWebServiceApplication> list = new List<AccessServerWebServiceApplication>();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651126372u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "GetSPAccessServiceApplication.RetrieveDataObjects: Identity not specified. Returning all application");
			foreach (AccessServerWebServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)AccessServerWebService.Local).Applications)
			{
				try
				{
					item.DemandAdministrationReadAccess();
					list.Add(item);
				}
				catch (SecurityException)
				{
					ULS.SendTraceTag(1651126373u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "GetSPAccessServiceApplication.RetrieveDataObjects: User does not have access to Access Service Application {0}", ((SPPersistedObject)item).Name);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1651126374u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "GetSPAccessServiceApplication.RetrieveDataObjects: Returning the object specified by Identity");
			list.Add(base.DataObject);
		}
		return list;
	}
}
