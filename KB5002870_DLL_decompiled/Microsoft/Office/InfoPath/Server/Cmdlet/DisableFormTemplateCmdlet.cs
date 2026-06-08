using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Disable", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class DisableFormTemplateCmdlet : SPSetCmdletBase<FormTemplate>
{
	private SPFormTemplatePipeBind _identity;

	private SPSitePipeBind _site;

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

	[Alias(new string[] { "Url" })]
	[Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
	public SPSitePipeBind Site
	{
		get
		{
			if (_site == null)
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.PowerShellObjectNotFound), new object[2]
				{
					"SPFormTemplate",
					((object)_site).ToString()
				})), (ErrorCategory)5, (object)this);
			}
			return _site;
		}
		set
		{
			_site = value;
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			SPSite val = ((SPCmdletPipeBind<SPSite>)(object)Site).Read();
			if (val != null)
			{
				base.DataObject.Deactivate(val);
			}
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
	}
}
