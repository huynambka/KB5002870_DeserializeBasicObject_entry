using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Get", "SPVisioServiceApplicationProxy")]
internal sealed class GetSPVisioServiceApplicationProxy : SPGetCmdletBase<VisioGraphicsServiceApplicationProxy>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public SPVisioServiceApplicationProxyPipeBind Identity { get; set; }

	private static Exception VisioServiceApplicationProxyNotFound => new ArgumentException(StringResourceManager.GetString("VisioServiceProxySettings_ProxyNotFound"));

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<VisioGraphicsServiceApplicationProxy>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationProxyNotFound, (ErrorCategory)5, (object)this);
			}
		}
	}

	protected override IEnumerable<VisioGraphicsServiceApplicationProxy> RetrieveDataObjects()
	{
		List<VisioGraphicsServiceApplicationProxy> list = new List<VisioGraphicsServiceApplicationProxy>();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			list.Add(base.DataObject);
		}
		else
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				VisioGraphicsServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsServiceProxy>();
				if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
				{
					foreach (VisioGraphicsServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}
}
