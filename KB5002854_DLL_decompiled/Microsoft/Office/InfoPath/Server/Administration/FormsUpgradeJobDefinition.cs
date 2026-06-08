using System;
using System.Runtime.InteropServices;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("543DD7B9-6E48-438d-86D8-400000000000")]
internal sealed class FormsUpgradeJobDefinition : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "FormsUpgradeJobDefinition:";

	[Persisted]
	private Guid _templateId;

	public override string Description => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsUpgradeJobDescription);

	public override string DisplayName => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsUpgradeJobName);

	public FormsUpgradeJobDefinition()
	{
	}

	private FormsUpgradeJobDefinition(FormTemplate template)
		: base(GetJobName(template), (SPService)(object)((SPPersistedObject)template).Farm.TimerService)
	{
		_templateId = ((SPPersistedObject)template).Id;
	}

	private static string GetJobName(FormTemplate template)
	{
		return FormTemplate.NormalizeTemplateName("FormsUpgradeJobDefinition:" + ((SPPersistedObject)template).Name);
	}

	internal static void EnsureOneTimeJob(FormTemplate template)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		FormsUpgradeJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)((SPPersistedObject)template).Farm.TimerService).JobDefinitions).GetValue<FormsUpgradeJobDefinition>(GetJobName(template));
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1832005752u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsUpgradeJobDefinition.EnsureOneTimeJob - deleting old job \"{0}\"", ((SPPersistedObject)value).Name);
			((SPPersistedObject)value).Delete();
		}
		value = new FormsUpgradeJobDefinition(template);
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = 1;
		((SPJobDefinition)value).Schedule = (SPSchedule)(object)val;
		((SPPersistedObject)value).Update();
		ULS.SendTraceTag(1832005753u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsUpgradeJobDefinition.EnsureOneTimeJob New job\"{2}\"created for FormTemplate: {0} ({1})", template.FormId, template.OriginalFileName, ((SPPersistedObject)value).Name);
	}

	public override void Execute(SPJobState jobState)
	{
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplate formTemplate = formsService.FormTemplates.Item(_templateId);
		if (formTemplate.FormTemplateStatus != FormTemplate.FormTemplateState.Upgrading)
		{
			ULS.SendTraceTag(1832005754u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsUpgradeJobDefinition.Execute (JobName:\"{0}\") - FormTemplate deployment for upgrade done. Upgrading on all sites for FormTemplate:{1} ({2}).", ((SPPersistedObject)this).Name, formTemplate.FormId, formTemplate.OriginalFileName);
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
			UpgradeAllSites(formTemplate);
			ULS.SendTraceTag(1832005936u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormsUpgradeJobDefinition.Execute (JobName:\"{0}\") - Finished. Deleting job.", ((SPPersistedObject)this).Name);
			((SPPersistedObject)this).Delete();
		}
	}

	private static void UpgradeAllSites(FormTemplate template)
	{
		SPFeatureQueryResultCollection val = null;
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null)
		{
			val = contentService.QueryFeatures(template.FeatureId);
		}
		if (val == null)
		{
			return;
		}
		foreach (SPFeature item in val)
		{
			object parent = item.Parent;
			SPSite val2 = (SPSite)((parent is SPSite) ? parent : null);
			if (val2 != null)
			{
				ProcessSite(val2, template);
			}
		}
	}

	private static void ProcessSite(SPSite site, FormTemplate template)
	{
		try
		{
			XsnFeatureReceiver.UpgradeFormTemplate(site, template);
		}
		catch (Exception exception)
		{
			if (UserMessages.IsFatalException(exception))
			{
				throw;
			}
			ULS.SendTraceTag(1832005939u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Monitorable, "Upgrading XSN for form template {0} ({1}) failed on site collection \"{2}\"", template.FormId, template.OriginalFileName, site.Url);
		}
	}
}
