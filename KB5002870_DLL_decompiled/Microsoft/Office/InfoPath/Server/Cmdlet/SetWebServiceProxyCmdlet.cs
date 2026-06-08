using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Set", "SPInfoPathWebServiceProxy", SupportsShouldProcess = true)]
internal sealed class SetWebServiceProxyCmdlet : SPSetCmdletBase<WebServiceProxyObject>
{
	private SPWebServiceProxyPipeBind _identity;

	private string _allowWebServiceProxy;

	private string _allowForUserForms;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPWebServiceProxyPipeBind Identity
	{
		get
		{
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowWebServiceProxy
	{
		get
		{
			return _allowWebServiceProxy;
		}
		set
		{
			_allowWebServiceProxy = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowForUserForms
	{
		get
		{
			return _allowForUserForms;
		}
		set
		{
			_allowForUserForms = value;
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<WebServiceProxyObject>)Identity).Read();
		if (base.DataObject == null)
		{
			return;
		}
		if (AllowWebServiceProxy != null)
		{
			base.DataObject.AllowWebServiceProxy = Convert.ToBoolean(AllowWebServiceProxy);
		}
		if (AllowForUserForms != null)
		{
			if (!base.DataObject.AllowWebServiceProxy)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AllowForUserFormsCannotBeSet));
			}
			base.DataObject.AllowForUserForms = Convert.ToBoolean(AllowForUserForms);
		}
	}
}
