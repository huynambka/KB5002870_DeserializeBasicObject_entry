using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Get", "SPVisioServiceApplication")]
internal sealed class GetSPVisioServiceApplication : SPGetCmdletBase<VisioGraphicsServiceApplication>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public SPVisioServiceApplicationPipeBind Identity { get; set; }

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)Identity);
			}
		}
	}

	protected override IEnumerable<VisioGraphicsServiceApplication> RetrieveDataObjects()
	{
		List<VisioGraphicsServiceApplication> list = new List<VisioGraphicsServiceApplication>();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			list.Add(base.DataObject);
		}
		else
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsService>();
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
				{
					foreach (VisioGraphicsServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}
}
