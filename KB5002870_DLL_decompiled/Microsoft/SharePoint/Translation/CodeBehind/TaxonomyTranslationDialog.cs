using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

public class TaxonomyTranslationDialog : LayoutsPageBase
{
	private enum DialogOption
	{
		Machine,
		Export,
		Import,
		Message,
		Download,
		Undefined
	}

	internal enum TranslationResult
	{
		Success,
		SuccessWithRecordErrors,
		NoRecordSuccesses,
		ImportFileEmpty,
		ErrorLanguageNotSupported,
		ErrorProxyNotAvailable,
		ErrorServiceBusy,
		ErrorXliffNotSupported,
		ErrorCustom
	}

	internal const string paramOption = "option";

	internal const string paramTermSetId = "termSetId";

	internal const string paramTermStoreId = "termStoreId";

	internal const string paramMessage = "message";

	internal const string paramMessageText = "text";

	internal const string paramSource = "source";

	internal const string paramTarget = "target";

	internal const string paramChangesOnly = "changesOnly";

	internal const string paramIncludeLocalCustomProperties = "includeLCPs";

	private const string OnLoadJavascript = "\r\n        function TaxonomyTranslationDialog_init()\r\n        {\r\n            var translationDialog = new Microsoft.SharePoint.Translation.TaxonomyTranslationDialog();\r\n            translationDialog.onLoad();\r\n        }\r\n        function TaxonomyTranslationDialog_loadScript()\r\n        {\r\n            EnsureScript('TaxonomyTranslation.js', typeof(Translation), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_init, 'TaxonomyTranslation.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadTermStoreManagerScript()\r\n        {\r\n            EnsureScript('TermStoreManager.js', typeof(Microsoft.SharePoint.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadScript, 'TermStoreManager.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadTaxonomyScript()\r\n        {\r\n            EnsureScript('SP.Taxonomy.js', typeof(SP.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadTermStoreManagerScript, 'SP.Taxonomy.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadSPScript()\r\n        {\r\n            EnsureScript('SP.js', typeof(SP), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadTaxonomyScript, 'SP.js');\r\n        }\r\n        _spBodyOnLoadFunctionNames.push('TaxonomyTranslationDialog_loadSPScript');\r\n        ";

	private const string GetAspNetPrefixJavascript = "\r\n        function TaxonomyTranslationDialog_getAspNetPrefix() {{ return '{0}'; }}\r\n        ";

	protected HtmlGenericControl exportSection;

	protected HtmlGenericControl importSection;

	protected HtmlGenericControl messageSection;

	protected HtmlGenericControl radioButtonGroup;

	protected RadioButton allTermsRadioButton;

	protected RadioButton updatedTermsRadioButton;

	protected DropDownList sourceLanguageSelector;

	protected DropDownList targetLanguageSelector;

	protected CheckBox includeLocalCustomPropertiesCheckBox;

	protected HtmlInputFile uploadFileInput;

	protected System.Web.UI.WebControls.Label pageTitle;

	protected Button continueButton;

	protected Button cancelButton;

	protected HiddenField translationOptionHiddenField;

	protected HiddenField translationTermSetIdHiddenField;

	protected HiddenField translationTermStoreIdHiddenField;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).Request.QueryString["termSetId"] != null)
		{
			translationTermSetIdHiddenField.Value = ((Page)this).Request.QueryString["termSetId"];
		}
		if (((Page)this).Request.QueryString["termStoreId"] != null)
		{
			translationTermStoreIdHiddenField.Value = ((Page)this).Request.QueryString["termStoreId"];
		}
		if (((Page)this).Request.QueryString["option"] == null)
		{
			return;
		}
		DialogOption dialogOption = DialogOption.Undefined;
		if (int.TryParse(((Page)this).Request.QueryString["option"], out var result))
		{
			dialogOption = (DialogOption)result;
		}
		translationOptionHiddenField.Value = result.ToString(CultureInfo.InvariantCulture);
		switch (dialogOption)
		{
		case DialogOption.Download:
			ServeStreamForDownload();
			return;
		case DialogOption.Undefined:
			return;
		}
		if (!((Page)this).IsPostBack)
		{
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Taxonomy.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TreeControl.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TermStoreManager.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TaxonomyTranslation.js", false);
			PopulateView(dialogOption);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!SPAlternateUrl.ContextUri.AbsoluteUri.ToString().Contains("Postback.FormServer.aspx"))
		{
			string clientID = sourceLanguageSelector.ClientID;
			string text = "sourceLanguageSelector";
			string text2 = clientID.Substring(0, checked(clientID.Length - text.Length));
			string text3 = "TaxonomyTranslationDialog_getAspNetPrefix";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text3))
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "\r\n        function TaxonomyTranslationDialog_getAspNetPrefix() {{ return '{0}'; }}\r\n        ", new object[1] { text2 });
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text3, text4);
			}
			text3 = "loadTaxonomyTranslationScript";
			if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((object)this).GetType(), text3))
			{
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text3, "\r\n        function TaxonomyTranslationDialog_init()\r\n        {\r\n            var translationDialog = new Microsoft.SharePoint.Translation.TaxonomyTranslationDialog();\r\n            translationDialog.onLoad();\r\n        }\r\n        function TaxonomyTranslationDialog_loadScript()\r\n        {\r\n            EnsureScript('TaxonomyTranslation.js', typeof(Translation), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_init, 'TaxonomyTranslation.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadTermStoreManagerScript()\r\n        {\r\n            EnsureScript('TermStoreManager.js', typeof(Microsoft.SharePoint.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadScript, 'TermStoreManager.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadTaxonomyScript()\r\n        {\r\n            EnsureScript('SP.Taxonomy.js', typeof(SP.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadTermStoreManagerScript, 'SP.Taxonomy.js');\r\n        }\r\n        function TaxonomyTranslationDialog_loadSPScript()\r\n        {\r\n            EnsureScript('SP.js', typeof(SP), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationDialog_loadTaxonomyScript, 'SP.js');\r\n        }\r\n        _spBodyOnLoadFunctionNames.push('TaxonomyTranslationDialog_loadSPScript');\r\n        ");
			}
		}
	}

	protected void Continue_Click(object sender, EventArgs e)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		DialogOption dialogOption = RetrieveTranslationOption();
		TermSet taxonomyTermSet = RetrieveTermSet();
		CultureInfo selectedLanguage = GetSelectedLanguage(sourceLanguageSelector);
		CultureInfo selectedLanguage2 = GetSelectedLanguage(targetLanguageSelector);
		if (dialogOption == DialogOption.Import)
		{
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.LeadingHTML = TranslationResources.GetString("ImportPreprocessorDialogMessage");
				val.TrailingHTML = TranslationResources.GetString("ImportPreprocessorDialogMessage");
				val.Begin();
				HttpFileCollection files = ((Page)this).Request.Files;
				TranslationResult status = TranslationResult.Success;
				if (files.Count == 1)
				{
					HttpPostedFile httpPostedFile = files[0];
					try
					{
						if (httpPostedFile.InputStream != null && httpPostedFile.ContentLength > 0)
						{
							RecordCollection records = Commands.ImportTermSet(taxonomyTermSet, httpPostedFile.InputStream);
							status = GetResultFromRecords(records);
						}
						else
						{
							val.End(UrlForResult(TranslationResult.ImportFileEmpty));
						}
					}
					catch (Exception ex)
					{
						val.End(UrlForResult(TranslationResult.ErrorCustom, ex.Message));
						if (CommonUtilities.IsFatalException(ex))
						{
							throw;
						}
					}
				}
				val.End(UrlForResult(status));
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		CommonUtilities.ConfirmNotNull((object)selectedLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)selectedLanguage2, "targetLanguage");
		bool changesOnly = updatedTermsRadioButton.Checked;
		bool forceLocalCustomProperties = includeLocalCustomPropertiesCheckBox.Checked;
		switch (dialogOption)
		{
		case DialogOption.Machine:
		{
			SPLongOperation val2 = new SPLongOperation((Page)(object)this);
			try
			{
				val2.LeadingHTML = TranslationResources.GetString("TranslationPreprocessorDialogMessage");
				val2.TrailingHTML = TranslationResources.GetString("TranslationPreprocessorDialogMessage");
				val2.Begin();
				try
				{
					Commands.MachineTranslateTermSet(taxonomyTermSet, selectedLanguage, selectedLanguage2, changesOnly, forceLocalCustomProperties);
				}
				catch (Exception ex2)
				{
					throw new SPException(ex2.Message);
				}
				val2.End(UrlForResult(TranslationResult.Success));
				break;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		case DialogOption.Export:
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(UrlForDownload()) + "');window.frameElement.commitPopup();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
			break;
		}
	}

	protected void Cancel_Click(object sender, EventArgs e)
	{
		CloseDialog();
	}

	private void PopulateView(DialogOption option)
	{
		switch (option)
		{
		case DialogOption.Machine:
		case DialogOption.Export:
			importSection.Visible = false;
			messageSection.Visible = false;
			PopulateValuesAndDefaults(option);
			break;
		case DialogOption.Import:
			exportSection.Visible = false;
			messageSection.Visible = false;
			break;
		case DialogOption.Message:
			exportSection.Visible = false;
			importSection.Visible = false;
			break;
		}
		PopulateStrings(option);
	}

	private void PopulateStrings(DialogOption option)
	{
		switch (option)
		{
		case DialogOption.Machine:
			continueButton.Text = TranslationResources.GetString("TaxonomyTranslationContinueButton");
			cancelButton.Text = TranslationResources.GetString("TaxonomyTranslationCancelButton");
			break;
		case DialogOption.Export:
			continueButton.Text = TranslationResources.GetString("TaxonomyTranslationContinueButton");
			cancelButton.Text = TranslationResources.GetString("TaxonomyTranslationCancelButton");
			break;
		case DialogOption.Import:
			continueButton.Text = TranslationResources.GetString("TaxonomyTranslationOkButton");
			cancelButton.Text = TranslationResources.GetString("TaxonomyTranslationCancelButton");
			break;
		case DialogOption.Message:
			PopulateMessageTitle();
			continueButton.Style.Add(HtmlTextWriterStyle.Display, "none");
			cancelButton.Text = TranslationResources.GetString("TaxonomyTranslationOkButton");
			break;
		}
	}

	private void PopulateMessageTitle()
	{
		TranslationResult translationResult = TranslationResult.Success;
		if (int.TryParse(((Page)this).Request.QueryString["message"], out var result))
		{
			translationResult = (TranslationResult)result;
		}
		switch (translationResult)
		{
		case TranslationResult.Success:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationResultSuccess");
			break;
		case TranslationResult.SuccessWithRecordErrors:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationResultSuccessWithRecordErrors");
			break;
		case TranslationResult.NoRecordSuccesses:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationResultNoRecordSuccesses");
			break;
		case TranslationResult.ErrorLanguageNotSupported:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationErrorLanguageNotSupported");
			break;
		case TranslationResult.ImportFileEmpty:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationImportFileEmpty");
			break;
		case TranslationResult.ErrorProxyNotAvailable:
			pageTitle.Text = TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable");
			break;
		case TranslationResult.ErrorServiceBusy:
			pageTitle.Text = TranslationResources.GetString("TaxonomyTranslationErrorServiceBusy");
			break;
		case TranslationResult.ErrorXliffNotSupported:
			pageTitle.Text = TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceXlifffDisabled");
			break;
		case TranslationResult.ErrorCustom:
			pageTitle.Text = SPHttpUtility.HtmlEncode(((Page)this).Request.QueryString["text"]);
			break;
		default:
			pageTitle.Text = SPHttpUtility.HtmlEncode(((Page)this).Request.QueryString["message"]);
			break;
		}
	}

	private void PopulateValuesAndDefaults(DialogOption option)
	{
		TermSet termSet = RetrieveTermSet();
		List<SPLocale> termStoreLocales = GetTermStoreLocales(termSet);
		List<SPLocale> list = null;
		List<SPLocale> locales = null;
		if (option == DialogOption.Machine)
		{
			if (TranslationJob.IsServiceEnabled(SPServiceContext.Current))
			{
				list = GetMachineTargetLocales(termStoreLocales);
				locales = list;
			}
			else
			{
				SPUtility.Redirect(UrlForResult(TranslationResult.ErrorProxyNotAvailable), (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
			if (!TranslationJob.IsFileExtensionSupported(SPServiceContext.Current, "xlf"))
			{
				SPUtility.Redirect(UrlForResult(TranslationResult.ErrorXliffNotSupported), (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
			if (list.Count < 2)
			{
				SPUtility.Redirect(UrlForResult(TranslationResult.ErrorLanguageNotSupported), (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
		}
		else
		{
			list = termStoreLocales;
			locales = termStoreLocales;
		}
		allTermsRadioButton.Checked = true;
		NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(termSet, NavigationTermSetView.Empty);
		NavigationTermSetAttachedWeb navigationAttachedWeb = GetNavigationAttachedWeb(asResolvedByView);
		bool shouldEnableIncludeLocalCustomProperties = navigationAttachedWeb != null || asResolvedByView.IsNavigationTermSet;
		CultureInfo sourceLocale = null;
		CultureInfo targetLocale = null;
		if (navigationAttachedWeb != null)
		{
			TryRunWithAttachedWeb(navigationAttachedWeb, delegate(SPWeb web)
			{
				PublishingWeb val = (PublishingWeb.IsPublishingWeb(web) ? PublishingWeb.GetPublishingWeb(web) : null);
				if (val != null && val.IsInVariationHierarchy)
				{
					shouldEnableIncludeLocalCustomProperties = false;
					if (!val.IsInVariationSourceHierarchy)
					{
						GetDefaultLocales(val, out sourceLocale, out targetLocale);
					}
				}
			});
		}
		int selectedLcid = -1;
		if (sourceLocale != null)
		{
			selectedLcid = sourceLocale.LCID;
		}
		int selectedLcid2 = -1;
		if (targetLocale != null)
		{
			selectedLcid2 = targetLocale.LCID;
		}
		includeLocalCustomPropertiesCheckBox.Checked = false;
		includeLocalCustomPropertiesCheckBox.Visible = shouldEnableIncludeLocalCustomProperties;
		includeLocalCustomPropertiesCheckBox.Enabled = shouldEnableIncludeLocalCustomProperties;
		PopulateDropDownList(sourceLanguageSelector, list, selectedLcid);
		PopulateDropDownList(targetLanguageSelector, locales, selectedLcid2);
		sourceLanguageSelector.Style.Add(HtmlTextWriterStyle.Width, "auto");
		targetLanguageSelector.Style.Remove(HtmlTextWriterStyle.Width);
	}

	private DialogOption RetrieveTranslationOption()
	{
		DialogOption result = DialogOption.Undefined;
		if (int.TryParse(translationOptionHiddenField.Value, out var result2))
		{
			result = (DialogOption)result2;
		}
		return result;
	}

	private TermSet RetrieveTermSet()
	{
		return RetrieveTermSetCore(translationTermSetIdHiddenField.Value, translationTermStoreIdHiddenField.Value);
	}

	private static TermSet RetrieveTermSetCore(string termSetIdString, string termStoreIdString)
	{
		TermSet result = null;
		if (Guid.TryParse(termSetIdString, out var result2) && Guid.TryParse(termStoreIdString, out var result3))
		{
			TaxonomySession taxonomySession = Commands.CreateTaxonomySessionForTranslation(SPContext.Current.Web);
			TermStore termStore = taxonomySession.TermStores[result3];
			result = termStore.GetTermSet(result2);
		}
		return result;
	}

	private static List<SPLocale> GetTermStoreLocales(TermSet termSet)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		List<SPLocale> list = new List<SPLocale>(termSet.TermStore.Languages.Count);
		SPLocaleCollection locales = SPContext.Current.Site.RootWeb.RegionalSettings.Locales;
		foreach (SPLocale item in (SPBaseCollection)locales)
		{
			SPLocale val = item;
			if (termSet.TermStore.Languages.Contains(val.LCID))
			{
				list.Add(val);
			}
		}
		list.Sort((SPLocale x, SPLocale y) => string.Compare(x.DisplayName, y.DisplayName, StringComparison.CurrentCulture));
		return list;
	}

	private static List<SPLocale> GetMachineTargetLocales(List<SPLocale> termStoreLocales)
	{
		List<SPLocale> list = new List<SPLocale>(termStoreLocales.Count);
		foreach (SPLocale termStoreLocale in termStoreLocales)
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(termStoreLocale.LCID);
			if (TranslationJob.IsLanguageSupported(SPServiceContext.Current, cultureInfo))
			{
				list.Add(termStoreLocale);
			}
		}
		return list;
	}

	private void ServeStreamForDownload()
	{
		TermSet termSet = RetrieveTermSet();
		CultureInfo cultureInfo = null;
		if (((Page)this).Request.QueryString["source"] != null)
		{
			cultureInfo = GetSelectedLanguageById(((Page)this).Request.QueryString["source"]);
		}
		CultureInfo cultureInfo2 = null;
		if (((Page)this).Request.QueryString["target"] != null)
		{
			cultureInfo2 = GetSelectedLanguageById(((Page)this).Request.QueryString["target"]);
		}
		bool changesOnly = false;
		if (((Page)this).Request.QueryString["changesOnly"] != null)
		{
			changesOnly = Convert.ToBoolean(((Page)this).Request.QueryString["changesOnly"], CultureInfo.InvariantCulture);
		}
		bool forceLocalCustomProperties = false;
		if (((Page)this).Request.QueryString["includeLCPs"] != null)
		{
			forceLocalCustomProperties = Convert.ToBoolean(((Page)this).Request.QueryString["includeLCPs"], CultureInfo.InvariantCulture);
		}
		CommonUtilities.ConfirmNotNull((object)termSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)cultureInfo, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)cultureInfo2, "targetLanguage");
		using MemoryStream memoryStream = new MemoryStream();
		Commands.ExportTermSet(termSet, TranslationType.Vendor, cultureInfo, cultureInfo2, changesOnly, forceLocalCustomProperties, memoryStream);
		string text = termSet.Name + ".xlf";
		((Page)this).Response.Clear();
		((Page)this).Response.ClearHeaders();
		((Page)this).Response.ContentType = "text/xml";
		((Page)this).Response.AppendHeader("Content-Disposition", "attachment;filename=\"" + SPHttpUtility.UrlEncodeFilenameForHttpHeader(text) + "\"");
		memoryStream.WriteTo(HttpContext.Current.Response.OutputStream);
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}

	private static string UrlForResult(TranslationResult status)
	{
		return UrlForResult(status, string.Empty);
	}

	private static string UrlForResult(TranslationResult status, string messageText)
	{
		int num = (int)status;
		return UrlForMessage(num.ToString(CultureInfo.InvariantCulture), messageText);
	}

	private static string UrlForMessage(string message, string messageText)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}&{5}={6}", "taxonomytranslationdialog.aspx", "option", 3.ToString(CultureInfo.InvariantCulture), "message", message, "text", messageText);
	}

	private string UrlForDownload()
	{
		TermSet termSet = RetrieveTermSet();
		CultureInfo selectedLanguage = GetSelectedLanguage(sourceLanguageSelector);
		CultureInfo selectedLanguage2 = GetSelectedLanguage(targetLanguageSelector);
		bool flag = updatedTermsRadioButton.Checked;
		bool flag2 = includeLocalCustomPropertiesCheckBox.Checked;
		return string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}&{5}={6}&{7}={8}&{9}={10}&{11}={12}&{13}={14}", "taxonomytranslationdialog.aspx", "option", 4.ToString(CultureInfo.InvariantCulture), "termSetId", termSet.Id.ToString(), "termStoreId", termSet.TermStore.Id.ToString(), "source", selectedLanguage.LCID.ToString(CultureInfo.InvariantCulture), "target", selectedLanguage2.LCID.ToString(CultureInfo.InvariantCulture), "changesOnly", flag.ToString(CultureInfo.InvariantCulture), "includeLCPs", flag2.ToString(CultureInfo.InvariantCulture));
	}

	private void CloseDialog()
	{
		((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}

	private static void PopulateDropDownList(DropDownList selector, List<SPLocale> locales, int selectedLcid = -1)
	{
		selector.Items.Clear();
		selector.ClearSelection();
		if (selectedLcid == -1)
		{
			selector.Items.Add(new ListItem(string.Empty, selectedLcid.ToString(CultureInfo.InvariantCulture)));
			selector.SelectedIndex = 0;
		}
		for (int i = 0; i < locales.Count; i = checked(i + 1))
		{
			SPLocale val = locales[i];
			ListItem item = new ListItem(val.DisplayName, val.LCID.ToString(CultureInfo.InvariantCulture));
			selector.Items.Add(item);
			if (val.LCID == selectedLcid)
			{
				selector.SelectedIndex = i;
			}
		}
	}

	private static CultureInfo GetSelectedLanguage(DropDownList selector)
	{
		if (selector.SelectedIndex == 0 && GetSelectedLanguageById(selector.Items[0].Value) == null)
		{
			return null;
		}
		if (-1 < selector.SelectedIndex && selector.SelectedIndex < selector.Items.Count)
		{
			string value = selector.Items[selector.SelectedIndex].Value;
			return GetSelectedLanguageById(value);
		}
		return null;
	}

	private static CultureInfo GetSelectedLanguageById(string lcidString)
	{
		if (int.TryParse(lcidString, out var result))
		{
			return CultureInfo.GetCultureInfo(result);
		}
		return null;
	}

	private static NavigationTermSetAttachedWeb GetNavigationAttachedWeb(NavigationTermSet termSet)
	{
		if (termSet == null)
		{
			return null;
		}
		NavigationTermSetAttachedWeb val = null;
		val = termSet.GetAttachedWeb();
		if (val == null)
		{
			return null;
		}
		if (val.SiteId == Guid.Empty || val.WebId == Guid.Empty)
		{
			return null;
		}
		return val;
	}

	private static void TryRunWithAttachedWeb(NavigationTermSetAttachedWeb attachedWeb, Action<SPWeb> action)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(attachedWeb.SiteId);
			try
			{
				SPWeb val2 = val.OpenWeb(attachedWeb.WebId);
				try
				{
					action(val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979014u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TaxonomyTranslationDialog.PopulateValuesAndDefaults: Failed to open attached web. (SiteId: {0}, WebId: {1})", attachedWeb.SiteId, attachedWeb.WebId);
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
		}
	}

	private static void GetDefaultLocales(PublishingWeb pubWeb, out CultureInfo sourceCulture, out CultureInfo targetCulture)
	{
		sourceCulture = null;
		targetCulture = null;
		CachedVariationSettings val = CachedVariationSettings.CreateVariationSettings(pubWeb.Web.Site);
		if (int.TryParse(val.SourceLabel.Locale, out var result))
		{
			sourceCulture = CultureInfo.GetCultureInfo(result);
		}
		if (int.TryParse(pubWeb.Label.Locale, out result))
		{
			targetCulture = CultureInfo.GetCultureInfo(result);
		}
	}

	private static TranslationResult GetResultFromRecords(RecordCollection records)
	{
		MetricsVisitor metricsVisitor = new MetricsVisitor();
		records.Accept(metricsVisitor, RecordVisitOrder.UniqueId, latestSuccessesOnly: true, excludePreviouslyVisited: false);
		TranslationResult result = TranslationResult.Success;
		if (metricsVisitor.TermSetItemSuccesses == 0)
		{
			result = TranslationResult.NoRecordSuccesses;
		}
		else if (metricsVisitor.TermSetItemWarnings > 0 || metricsVisitor.TermSetItemErrors > 0)
		{
			result = TranslationResult.SuccessWithRecordErrors;
		}
		return result;
	}
}
