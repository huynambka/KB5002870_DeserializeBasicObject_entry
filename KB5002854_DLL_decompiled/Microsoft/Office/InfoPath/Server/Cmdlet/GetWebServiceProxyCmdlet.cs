using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPInfoPathWebServiceProxy")]
internal sealed class GetWebServiceProxyCmdlet : SPGetCmdletBase<WebServiceProxyObject>
{
	private SPWebServiceProxyPipeBind _identity;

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

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override IEnumerable<WebServiceProxyObject> RetrieveDataObjects()
	{
		base.DataObject = ((SPCmdletPipeBind<WebServiceProxyObject>)Identity).Read();
		if (base.DataObject != null)
		{
			return new WebServiceProxyObject[1] { base.DataObject };
		}
		return null;
	}
}
