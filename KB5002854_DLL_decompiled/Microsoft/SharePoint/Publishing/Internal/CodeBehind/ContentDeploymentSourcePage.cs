using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ContentDeploymentSourcePage : BasePublishingPage
{
	private const string ReturnUrl = "Settings.aspx";

	private const string ManageFeatureWebScopeUrl = "ManageFeatures.aspx";

	private const string ManageFeatureSiteScopeUrl = "ManageFeatures.aspx?scope=Site";

	private const string MetadataNavSettingsUrl = "Areanavigationsettings.aspx";

	private const string ManageAppsUrl = "viewlsts.aspx";

	private const int MaxErrors = 50;

	private const int MaxNoSubWebs = 10000;

	private const string UrlTemplate = "<a href={0}>{1}</a>";

	protected Label statusCheckMessage;

	protected Repeater sourceErrorList;

	protected override bool RequireSiteAdministrator => true;

	public static string CurrentWebContext => SPContext.GetContext(HttpContext.Current).Web.ServerRelativeUrl;

	internal static SPSite CurrentSite => SPContext.GetContext(HttpContext.Current).Site;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			BindData();
		}
	}

	private void BindData()
	{
		if (((SPBaseCollection)CurrentSite.AllWebs).Count > 10000)
		{
			if (statusCheckMessage != null)
			{
				statusCheckMessage.Text = Resources.GetString("ContentDeploymentSourceTooManyWebs");
			}
		}
		else
		{
			ContentDeploymentSourceError[] errors = ContentDeploymentSourceStatus.CheckSourceStatus(CurrentSite, 50);
			BindData(errors);
		}
	}

	private void BindData(ContentDeploymentSourceError[] errors)
	{
		string empty = string.Empty;
		if (errors != null && errors.Length != 0)
		{
			if (errors.Length > 50)
			{
				string text = 50.ToString(CultureInfo.CurrentCulture);
				empty = string.Format(CultureInfo.InvariantCulture, Resources.GetString("ContentDeploymentSourceStatusCheckMessageTooManyErrors"), new object[1] { text });
			}
			else
			{
				empty = Resources.GetString("ContentDeploymentSourcePageStatusCheckMessageErrors");
			}
			sourceErrorList.DataSource = errors;
			sourceErrorList.DataBind();
		}
		else
		{
			empty = Resources.GetString("ContentDeploymentSourcePageStatusCheckMessageNoErrors");
		}
		statusCheckMessage.Text = empty;
	}

	protected void cdSourceErrorList_ItemDataBound(object sender, RepeaterItemEventArgs e)
	{
		string empty = string.Empty;
		ContentDeploymentSourceErrorType contentDeploymentSourceErrorType = ContentDeploymentSourceErrorType.UnknownError;
		string empty2 = string.Empty;
		bool flag = false;
		bool flag2 = false;
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string empty3 = string.Empty;
		string text4 = string.Empty;
		string empty4 = string.Empty;
		if (e.Item != null && e.Item.DataItem != null)
		{
			empty = (string)DataBinder.Eval(e.Item.DataItem, "Url");
			contentDeploymentSourceErrorType = (ContentDeploymentSourceErrorType)DataBinder.Eval(e.Item.DataItem, "Error");
			empty2 = (string)DataBinder.Eval(e.Item.DataItem, "FeatureDisplayName");
			flag = (bool)DataBinder.Eval(e.Item.DataItem, "IsWebScope");
			flag2 = (bool)DataBinder.Eval(e.Item.DataItem, "IsFeatureHidden");
			empty3 = (string)DataBinder.Eval(e.Item.DataItem, "Title");
			text4 = string.Format(CultureInfo.InvariantCulture, "<a href={0}>{1}</a>", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(empty),
				SPHttpUtility.HtmlEncode(empty3)
			});
			empty4 = Resources.GetString(flag ? "ContentDeploymentSourceErrorScopeWeb" : "ContentDeploymentSourceErrorScopeSite");
			switch (contentDeploymentSourceErrorType)
			{
			case ContentDeploymentSourceErrorType.Feature:
				text3 = string.Format(CultureInfo.InvariantCulture, Resources.GetString("ContentDeploymentSourceErrorDetailFeatureNotSupported"), new object[2] { empty2, empty4 });
				if (flag2)
				{
					text2 = Resources.GetString("ContentDeploymentSourceErrorDetailDeactivateHiddenFeature");
					break;
				}
				text2 = Resources.GetString("ContentDeploymentSourceErrorDetailDeactivateFeatureLink");
				text = GetUrl(empty, flag ? "ManageFeatures.aspx" : "ManageFeatures.aspx?scope=Site");
				break;
			case ContentDeploymentSourceErrorType.MetadataNavigation:
				text3 = Resources.GetString("ContentDeploymentSourceErrorDetailMetadataNavNotSupported");
				text = GetUrl(empty, "Areanavigationsettings.aspx");
				text2 = Resources.GetString("ContentDeploymentSourceErrorDetailDeactivateMetadataNav");
				break;
			case ContentDeploymentSourceErrorType.UnknownError:
				text3 = Resources.GetString("ContentDeploymentSourceErrorDetailUnknownError");
				break;
			case ContentDeploymentSourceErrorType.App:
				text3 = string.Format(CultureInfo.InvariantCulture, Resources.GetString("ContentDeploymentSourceErrorDetailAppNotSupported"), new object[1] { empty2 });
				text2 = Resources.GetString("ContentDeploymentSourceErrorDetailRemoveAppLink");
				text = GetUrl(empty, "viewlsts.aspx");
				break;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[1] { SPHttpUtility.HtmlUrlAttributeEncode(text) });
			}
		}
		Literal literal = (Literal)e.Item.FindControl("cdSourceUrl");
		if (literal != null)
		{
			literal.Text = text4;
		}
		Label label = (Label)e.Item.FindControl("cdErrorInfo");
		if (label != null)
		{
			label.Text = SPHttpUtility.HtmlEncode(text3);
		}
		Literal literal2 = (Literal)e.Item.FindControl("cdErrorAction");
		if (literal2 != null)
		{
			literal2.Text = text2;
		}
	}

	private static string GetUrl(string webUrl, string actionUrl)
	{
		return CommonUtilities.ConcatUrls(webUrl, SPUtility.ContextLayoutsFolder, actionUrl);
	}
}
