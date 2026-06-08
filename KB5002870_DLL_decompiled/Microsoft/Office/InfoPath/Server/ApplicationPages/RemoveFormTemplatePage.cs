using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RemoveFormTemplatePage : FormTemplatePropertyPageBase
{
	protected override bool RequireMachineAdminRights => true;

	protected override string HelpOverrideKey => "IFSRemoveFormTemplateHelp";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack && base.Template.WorkflowEnabled)
		{
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			SPPersistedObject obj = SPFarm.Local.GetObject(base.Template.FeatureId);
			SPFeatureDefinition val = (SPFeatureDefinition)(object)((obj is SPFeatureDefinition) ? obj : null);
			AdminPageBase.ReportError(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresDeployedTemplate), new object[1] { ((SPPersistedObject)val).DisplayName }));
		}
	}

	protected override InfoPathResourceManager.Ids PageTitleFormatId()
	{
		return InfoPathResourceManager.Ids.AdminPagesFormRemovePageTitle;
	}

	protected override void CommitData(object sender, EventArgs e)
	{
		FormsService formService = FormsService.GetLocal();
		Guid templateId = new Guid(base.TextTemplateId.Text);
		FormTemplate formTemplate = formService.FormTemplates.Item(templateId);
		try
		{
			formService.FormTemplates.PrepareUndeploy(formTemplate);
		}
		catch (InfoPathLocalizedException ex)
		{
			AdminPageBase.ReportError(ex.Message);
		}
		catch (InfoPathException)
		{
		}
		catch (UnsupportedFeatureException ex3)
		{
			AdminPageBase.ReportError(ex3.Message);
		}
		catch (SecurityException)
		{
			throw;
		}
		ULS.SendWatsonOnExceptionTag(1832018281u, ULSCat.msoulscat_formservices_runtime, "RemoveFormTemplate: CommitData failed with unhandled exception", fRethrowException: true, delegate
		{
			try
			{
				formService.FormTemplates.RemoveFormTemplate(formTemplate);
			}
			catch (InfoPathException)
			{
				AdminPageBase.ReportError(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRemoveGeneric), new object[1] { formTemplate.OriginalFileName }));
			}
		}, delegate(Exception exception)
		{
			Monitoring.LogExceptionTag(1832018282u, MonitoringEvent.IpfsRemovalFailed, formTemplate, exception);
		}, null);
		if (!FormTemplateCollection.UseLocalDeployment(FormTemplateCollection.DeploymentOperation.Remove) && !FormTemplateCollection.IsAdminServiceRunningOnLocalBox())
		{
			AdminPageBase.ReportError(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMWarningUpgradeNoAdminService));
		}
	}
}
