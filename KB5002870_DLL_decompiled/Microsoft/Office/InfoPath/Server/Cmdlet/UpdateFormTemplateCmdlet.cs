using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Update", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class UpdateFormTemplateCmdlet : SPCmdlet
{
	private int _percentComplete = -1;

	protected override void InternalProcessRecord()
	{
		try
		{
			FormsService local = FormsService.GetLocal();
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				local.FormTemplates.InternalReconvertAll(this);
			}
		}
		catch (InfoPathLocalizedException ex)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ex.Message), (ErrorCategory)7, (object)this);
		}
	}

	internal void ReportConvertProgress(int percent)
	{
		if (percent > _percentComplete)
		{
			((SPCmdlet)this).WriteProgress(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UpdateFormTemplateActivity), InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UpdateFormTemplateStatus), percent);
		}
	}
}
