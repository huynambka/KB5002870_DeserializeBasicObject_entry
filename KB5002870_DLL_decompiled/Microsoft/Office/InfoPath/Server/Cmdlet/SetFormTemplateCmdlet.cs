using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Set", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class SetFormTemplateCmdlet : SPSetCmdletBase<FormTemplate>
{
	private SPFormTemplatePipeBind _identity;

	private string _category;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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

	[Parameter(Mandatory = false)]
	[ValidateLength(0, 255)]
	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			if (Category != null)
			{
				base.DataObject.Category = Category;
			}
			((SPPersistedObject)base.DataObject).Update();
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
	}
}
