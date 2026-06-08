using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPInfoPathFormsService")]
internal sealed class GetFormsServiceCmdlet : SPGetCmdletBase<FormsService>
{
	private SPFormsServicePipeBind _identity;

	[Parameter(Mandatory = false)]
	public SPFormsServicePipeBind Identity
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

	protected override IEnumerable<FormsService> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<FormsService>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new FormsService[1] { base.DataObject };
			}
			return null;
		}
		return new FormsService[1] { FormsService.GetLocal() };
	}
}
