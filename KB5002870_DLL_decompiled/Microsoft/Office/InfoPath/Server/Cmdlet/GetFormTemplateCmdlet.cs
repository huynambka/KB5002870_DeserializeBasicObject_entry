using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPInfoPathFormTemplate")]
internal sealed class GetFormTemplateCmdlet : SPGetCmdletBase<FormTemplate>
{
	private SPFormTemplatePipeBind _identity;

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPFormTemplatePipeBind Identity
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

	protected override IEnumerable<FormTemplate> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new FormTemplate[1] { base.DataObject };
			}
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
			return null;
		}
		return (IEnumerable<FormTemplate>)(object)FormsService.GetLocal().FormTemplates;
	}
}
