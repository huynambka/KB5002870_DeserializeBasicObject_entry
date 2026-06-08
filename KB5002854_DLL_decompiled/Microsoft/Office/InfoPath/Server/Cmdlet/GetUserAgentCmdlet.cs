using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPInfoPathUserAgent")]
internal sealed class GetUserAgentCmdlet : SPGetCmdletBase<ExemptUserAgent>
{
	private SPUserAgentPipeBind _identity;

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPUserAgentPipeBind Identity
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

	protected override IEnumerable<ExemptUserAgent> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<ExemptUserAgent>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new ExemptUserAgent[1] { base.DataObject };
			}
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
			return null;
		}
		return (IEnumerable<ExemptUserAgent>)(object)FormsService.GetLocal().ExemptUserAgents;
	}
}
