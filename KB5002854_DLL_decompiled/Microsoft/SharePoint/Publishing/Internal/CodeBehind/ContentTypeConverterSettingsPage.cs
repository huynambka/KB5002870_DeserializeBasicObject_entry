using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ContentTypeConverterSettingsPage : BasePublishingPage
{
	private const string ControlCssClass = "class=\"ms-authoringcontrols\"";

	private const string DisabledLink = "disabledConfig";

	private const string EnabledLink = "enabledConfig";

	private const string ListOfEnabledConverters = "g_enabledConverters";

	private const char SeparatorCharacter = '|';

	private const string ConverterIDSuffix = "ConverterId";

	private const string NameMarkupField = "converterGuid";

	private const string OnClickMarkupField = "onClick";

	private const string CheckBoxOnClickFunctionName = "CheckBoxOnClick()";

	private const string OnOKOrApplyButtonClickFunctionName = "OnOKOrApplyButtonClick()";

	private SPContentType currentContentType;

	private string enabledConvertersList = string.Empty;

	protected HtmlGenericControl individualConverters;

	protected HtmlInputHidden enabledConverters;

	protected Button buttonOKSettings;

	protected Button buttonApplySettings;

	protected Button buttonCancel;

	protected PlaceHolder converterListPlaceholder;

	protected string contentTypeName;

	protected PageError pageErrorControl;

	public static readonly SPBasePermissions RequiredRightsMask;

	protected SPContentType CurrentContentType
	{
		get
		{
			if (currentContentType == null)
			{
				string text = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString.Get("ctype"));
				if (text != null && text.Length != 0)
				{
					currentContentType = RcaUtilities.FindContentTypeFromWeb(SPContext.Current.Web, text);
				}
			}
			return currentContentType;
		}
	}

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	protected void ButtonOKSettingsClick(object sender, EventArgs e)
	{
		ApplyChanges();
		RedirectToManageContentTypePage();
	}

	protected void ButtonCancelClick(object sender, EventArgs e)
	{
		RedirectToManageContentTypePage();
	}

	protected void ButtonApplySettingsClick(object sender, EventArgs e)
	{
		ApplyChanges();
	}

	protected void ButtonBrowseLocationsClick(object sender, EventArgs e)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb).CheckPermissions((SPBasePermissions)264192);
		base.OnLoad(e);
		converterListPlaceholder.Controls.Clear();
		converterListPlaceholder.Controls.Add(new LiteralControl("<table id=\"availableConvertersTable\">"));
		SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
		SPDocumentConverterCollection documentConverters = webApplication.DocumentConverters;
		foreach (SPDocumentConverter item in (SPPersistedObjectCollection<SPDocumentConverter>)(object)documentConverters)
		{
			AddConverterConfigRow(item);
		}
		contentTypeName = CurrentContentType.Name;
		converterListPlaceholder.Controls.Add(new LiteralControl("</table>"));
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
		}
		SPPageContentManager.RegisterHiddenField((Page)(object)this, "g_enabledConverters", enabledConvertersList);
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, typeof(Page), "enabledConfig", "g_EnabledLink = 'enabledConfig';");
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, typeof(Page), "disabledConfig", "g_DisabledLink = 'disabledConfig';");
		buttonOKSettings.OnClientClick = "OnOKOrApplyButtonClick()";
		buttonApplySettings.OnClientClick = "OnOKOrApplyButtonClick()";
		if (!webApplication.DocumentConversionsEnabled)
		{
			pageErrorControl.ErrorText = Resources.GetString("ContentTypeConvSettingsDocConversionDisabled");
			HidePageContents();
			return;
		}
		SPContentTypeId id = CurrentContentType.Id;
		if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			pageErrorControl.ErrorText = Resources.GetString("ContentTypeConvSettingsFolderContentType");
			HidePageContents();
			return;
		}
		SPContentTypeId id2 = CurrentContentType.Id;
		if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.Document))
		{
			pageErrorControl.ErrorText = Resources.GetString("ContentTypeConvSettingsNoDocumentContentType");
			HidePageContents();
		}
	}

	internal void LoadValues()
	{
		_ = CurrentContentType;
	}

	private void RedirectToManageContentTypePage()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		string text = "ManageContentType.aspx?" + SPHttpUtility.UrlKeyValueEncode("ctype", ((object)CurrentContentType.Id/*cast due to .constrained prefix*/).ToString());
		SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void HidePageContents()
	{
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(Page), "ShowOnlyErrorPage", "var element = document.getElementById('HideOnErrorSpan'); element.style.display = 'none';");
	}

	private void ApplyChanges()
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string[] enabledIds = SPHttpUtility.HtmlDecode(enabledConverters.Value).Split('|');
		SPDocumentConverterCollection documentConverters = SPContext.Current.Site.WebApplication.DocumentConverters;
		foreach (SPDocumentConverter item in (SPPersistedObjectCollection<SPDocumentConverter>)(object)documentConverters)
		{
			RcaContentTypeConvertersEnableState rcaContentTypeConvertersEnableState = new RcaContentTypeConvertersEnableState(CurrentContentType);
			if (IsEnabledId(((SPPersistedObject)item).Id.ToString(), enabledIds))
			{
				rcaContentTypeConvertersEnableState.EnableTransformer(item.ConverterId);
			}
			else
			{
				rcaContentTypeConvertersEnableState.DisableTransformer(item.ConverterId);
			}
			rcaContentTypeConvertersEnableState.Update();
		}
	}

	private static bool IsEnabledId(string id, string[] enabledIds)
	{
		foreach (string text in enabledIds)
		{
			if (text == id)
			{
				return true;
			}
		}
		return false;
	}

	private void AddConverterConfigRow(SPDocumentConverter transformer)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		transformer.LanguageCulture = CultureInfo.CurrentUICulture;
		RcaContentTypeConvertersEnableState rcaContentTypeConvertersEnableState = new RcaContentTypeConvertersEnableState(CurrentContentType);
		string text = ((SPPersistedObject)transformer).Id.ToString();
		string text2 = SPHttpUtility.NoEncode(transformer.ConverterSettingsForContentType) + "?";
		text2 += SPHttpUtility.UrlKeyValueEncode("ctype");
		text2 += "=";
		string text3 = SPHttpUtility.UrlKeyValueEncode(((object)CurrentContentType.Id/*cast due to .constrained prefix*/).ToString());
		text2 += text3;
		text2 += "&";
		text2 += SPHttpUtility.NoEncode("Converter");
		text2 += "=";
		text3 = SPHttpUtility.UrlKeyValueEncode(transformer.ConverterId.ToString());
		text2 += text3;
		text2 += "&";
		text2 += SPHttpUtility.NoEncode("OriginalSource");
		text2 += "=";
		text2 += SPHttpUtility.UrlKeyValueEncode(FinishUrl);
		CheckBox checkBox = new CheckBox();
		checkBox.Text = SPHttpUtility.HtmlEncode(((SPPersistedObject)transformer).DisplayName);
		checkBox.Checked = rcaContentTypeConvertersEnableState.IsTransformerEnabled(transformer.ConverterId);
		checkBox.ID = text + "ConverterId";
		checkBox.Attributes.Add("converterGuid", text);
		checkBox.Attributes.Add("onClick", "CheckBoxOnClick()");
		converterListPlaceholder.Controls.Add(new LiteralControl("<tr><td class=\"ms-authoringcontrols\" nowrap>"));
		converterListPlaceholder.Controls.Add(checkBox);
		converterListPlaceholder.Controls.Add(new LiteralControl("</td><td style=\"width:10px\"></td><td class=\"ms-authoringcontrols\" nowrap>"));
		if (transformer.ConverterSettingsForContentType != null && transformer.ConverterSettingsForContentType.Length != 0)
		{
			converterListPlaceholder.Controls.Add(new LiteralControl("<a id=\"" + checkBox.ClientID + "disabledConfig\" disabled=true >" + Resources.GetFormattedString("ConfigureDocumentTransformerLink") + "</a>"));
			converterListPlaceholder.Controls.Add(new LiteralControl("<a style=\"display:none\" id=\"" + checkBox.ClientID + "enabledConfig\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text2) + SPHttpUtility.UrlKeyValueEncode("Source", CommonUtilities.CurrentUri.PathAndQuery) + "\" title=\"" + Resources.GetFormattedString("ConfigureDocumentTransformerLinkTitle") + "\">" + Resources.GetFormattedString("ConfigureDocumentTransformerLink") + "</a>"));
		}
		converterListPlaceholder.Controls.Add(new LiteralControl("</td></tr>"));
	}
}
