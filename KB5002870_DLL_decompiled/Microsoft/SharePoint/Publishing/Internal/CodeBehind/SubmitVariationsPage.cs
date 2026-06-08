using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SubmitVariationsPage : BasePublishingPage
{
	private const string QueryStringParamentNameReturnUrl = "ReturnUrl";

	private const string QueryStringParamentNameSubmitType = "SubmitType";

	private const string QueryStringParamentNameObjectUrl = "ObjectUrl";

	private const string NewLineHtmlTagString = "<br/>";

	protected Label pageDescription;

	protected Button buttonOkay;

	internal static string submitVariationsPageUrl = "SubmitVariations.aspx?SubmitType={1}&ObjectUrl={2}&ReturnUrl={0}";

	internal static string submitVariationTypeCreateHierarchy = "CreateHierarchy";

	internal static string submitVariationTypeCreateSite = "CreateSite";

	internal static string submitVariationTypeCreatePage = "CreatePage";

	internal static string submitVariationTypeUpdatePage = "UpdatePage";

	internal static string submitVariationTypePullPage = "PullPage";

	internal static string submitVariationTypeCreateList = "CreateList";

	private string ReturnUrl
	{
		get
		{
			return ((Control)(object)this).ViewState["ReturnUrl"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["ReturnUrl"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string submitType = string.Empty;
		string objectUrl = string.Empty;
		if (((Page)(object)this).Request.QueryString != null)
		{
			if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["ReturnUrl"]))
			{
				ReturnUrl = ((Page)(object)this).Request.QueryString["ReturnUrl"];
			}
			if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["SubmitType"]))
			{
				submitType = ((Page)(object)this).Request.QueryString["SubmitType"];
			}
			if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["ObjectUrl"]))
			{
				objectUrl = ((Page)(object)this).Request.QueryString["ObjectUrl"];
			}
		}
		SetPageMessage(submitType, objectUrl);
	}

	protected void ButtonAreaOkayClicked(object sender, EventArgs e)
	{
		string text = SPHttpUtility.UrlPathDecode(ReturnUrl, true);
		text = CommonUtilities.ConvertToAbsoluteUrl(ReturnUrl, ((UnsecuredLayoutsPageBase)this).Site);
		SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	private void SetPageMessage(string submitType, string objectUrl)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(submitType))
		{
			CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(((UnsecuredLayoutsPageBase)this).Site);
			if (submitVariationTypeCreateSite.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateSite"), new object[1] { objectUrl }), GetTimerJobSchedule<SpawnSitesJobDefinition>(SpawnSitesJobDefinition.DefaultTimerJobName));
				}
				else
				{
					text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateSite15"), new object[1] { objectUrl }));
					if (cachedVariationSettings.SendNotificationEmail)
					{
						text += string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateSiteEmailNotificationEnabled15"));
					}
				}
			}
			else if (submitVariationTypeCreatePage.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreatePage"), new object[1] { objectUrl }), GetTimerJobSchedule<PropogateVariationPageJobDefinition>(PropogateVariationPageJobDefinition.DefaultTimerJobName));
				}
				else
				{
					text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreatePage15"), new object[1] { objectUrl }));
					if (cachedVariationSettings.SendNotificationEmail)
					{
						text += string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreatePageEmailNotificationEnabled15"));
					}
				}
			}
			else if (submitVariationTypeUpdatePage.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsUpdatePage"), new object[1] { objectUrl }), GetTimerJobSchedule<PropogateVariationPageJobDefinition>(PropogateVariationPageJobDefinition.DefaultTimerJobName));
			}
			else if (submitVariationTypeUpdatePage.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsPullPage"), new object[1] { objectUrl }), GetTimerJobSchedule<PropogateVariationPageJobDefinition>(PropogateVariationPageJobDefinition.DefaultTimerJobName));
			}
			else if (submitVariationTypeCreateHierarchy.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateHierarchy")), GetTimerJobSchedule<CreateVariationHierarchiesJobDefinition>(CreateVariationHierarchiesJobDefinition.DefaultTimerJobName));
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateHierarchy15"));
					if (cachedVariationSettings.SendNotificationEmail)
					{
						text += string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateHierarchyEmailNotificationEnabled15"));
					}
				}
			}
			else if (submitVariationTypeCreateList.Equals(submitType, StringComparison.OrdinalIgnoreCase))
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text = ConcatPageMessage(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateList"), new object[1] { objectUrl }), GetTimerJobSchedule<SpawnSitesJobDefinition>(SpawnSitesJobDefinition.DefaultTimerJobName));
				}
				else
				{
					text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateList15"), new object[1] { objectUrl }));
					if (cachedVariationSettings.SendNotificationEmail)
					{
						text += string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsCreateListEmailNotificationEnabled15"));
					}
				}
			}
		}
		pageDescription.Text = text;
	}

	private static string ConcatPageMessage(string confirmMessage, string scheduleMessage)
	{
		return SPHttpUtility.HtmlEncode(confirmMessage) + "<br/>" + SPHttpUtility.HtmlEncode(scheduleMessage);
	}

	private string GetTimerJobSchedule<T>(string jobName) where T : SPJobDefinition
	{
		string result = string.Empty;
		if (((UnsecuredLayoutsPageBase)this).Site != null && (SPPersistedObject)(object)((UnsecuredLayoutsPageBase)this).Site.WebApplication != (SPPersistedObject)null)
		{
			SPJobDefinitionCollection jobDefinitions = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.JobDefinitions;
			if (jobDefinitions != null)
			{
				T value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)jobDefinitions).GetValue<T>(jobName);
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
				{
					result = ((!((SPJobDefinition)value).IsDisabled) ? string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsTimerJobSchedule"), new object[2]
					{
						((SPPersistedObject)value).DisplayName,
						((object)((SPJobDefinition)value).Schedule).ToString()
					}) : string.Format(CultureInfo.InvariantCulture, Resources.GetString("SubmitVariationsTimerJobIsDisabled"), new object[1] { ((SPPersistedObject)value).DisplayName }));
				}
			}
		}
		return result;
	}
}
