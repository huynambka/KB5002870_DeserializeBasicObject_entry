using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditResultSourceControl : UserControl
{
	protected enum FocusOnFields
	{
		FocusOn_Name,
		FocusOn_RemoteServiceUrl,
		FocusOn_ReverseProxyCertId
	}

	internal const string SourceIdParam = "sourceid";

	internal const string CopyModeParam = "copymode";

	internal const string ViewModeParam = "view";

	internal const string TestModeParam = "test";

	internal const string ElementToFocusOnQueryStringParamId = "focusOn";

	internal const string ExchangeAutoDiscover = "autodiscover=true";

	internal const string ExchangeAutoDiscoverUrl = "http://auto?autodiscover=true";

	protected const string Basic = "Basic";

	protected const string NTLM = "NTLM";

	protected const string Digest = "Digest";

	internal ResultSourcePageMode mode;

	private FederationManager manager;

	private bool isSpo;

	protected bool isSSOBasicError;

	protected bool isSSODigestError;

	protected bool isSSONTLMError;

	protected Label pageLevelError;

	protected Button BottomBtnOk;

	protected Button BottomBtnCancel;

	protected Button BottomTestBtnEdit;

	protected InputFormSection nameSourceSection;

	protected InputFormTextBox sourceNameTextBox;

	protected InputFormCustomValidator sourceNameVal;

	protected InputFormControl descriptionInputFormControl;

	protected InputFormTextBox descriptionTextBox;

	protected InputFormTextBox testResultTextBox;

	protected InputFormSection testSourceSection;

	protected InputFormSection sourceProtocolSection;

	protected InputFormRadioButton localSharepointRadioButton;

	protected InputFormRadioButton remoteSharepointRadioButton;

	protected InputFormRadioButton openSearchRadioButton;

	protected InputFormRadioButton exchangeSearchRadioButton;

	protected InputFormSection remoteServiceUrlSection;

	protected InputFormSection sourceUrlSection;

	protected InputFormSection sourceSubTypeSection;

	protected InputFormSection exchangeSourceUrlSection;

	protected InputFormTextBox sourceUrlTextBox;

	protected InputFormTextBox remoteServiceUrlTextBox;

	protected InputFormTextBox exchangeSourceUrlTextBox;

	protected InputFormRadioButton sharepointSearchRadioButton;

	protected InputFormRadioButton peopleSearchRadioButton;

	protected InputFormSection partialResultSubTypeSection;

	protected InputFormCheckBox sharepointPartialResultsCheckBox;

	protected InputFormCheckBox exchangeAutoConfigureCheckBox;

	protected Label exchangeMultiSourceWarning;

	protected InputFormSection queryTransformationSection;

	protected InputFormTextBox queryTransformationConfigureQueryTextBox;

	protected Button btnLaunchQueryBuilder;

	protected HtmlContainerControl authSection;

	protected InputFormSection localSharepointAuthSection;

	protected InputFormSection remoteSharepointAuthSection;

	protected InputFormSection openSearchAuthSection;

	protected InputFormSection exchangeSearchAuthSection;

	protected RadioButtonWithChildren localSharepointDefaultAuthRadioButton;

	protected RadioButtonWithChildren localSharepointBasicAuthRadioButton;

	protected RadioButtonWithChildren remoteSharepointDefaultAuthRadioButton;

	protected RadioButtonWithChildren remoteSharepointReverseProxyAuthRadioButton;

	protected InputFormTextBox remoteReverseProxyCertIdTextBox;

	protected InputFormTextBox localAccessUsernameTextBox;

	protected InputFormTextBox localAccessPasswordTextBox;

	protected InputFormTextBox localAccessPasswordConfirmTextBox;

	protected InputFormTextBox localBasicAuthAccountChangedHidden;

	protected RadioButtonWithChildren noneRadioButton;

	protected RadioButtonWithChildren corpBasicAuthRadioButton;

	protected RadioButtonWithChildren corpDigestAuthRadioButton;

	protected RadioButtonWithChildren ntlmAuthRadioButton;

	protected RadioButtonWithChildren appPoolAuthRadioButton;

	protected RadioButtonWithChildren corpFormsAuthRadioButton;

	protected RadioButtonWithChildren corpCookiesAuthRadioButton;

	protected InputFormTextBox basicAuthUsernameTextBox;

	protected InputFormTextBox basicAuthPasswordTextBox;

	protected InputFormTextBox basicAuthPasswordConfirmTextBox;

	protected InputFormTextBox digestAuthUsernameTextBox;

	protected InputFormTextBox digestAuthPasswordTextBox;

	protected InputFormTextBox digestAuthPasswordConfirmTextBox;

	protected InputFormTextBox ntlmUsernameTextBox;

	protected InputFormTextBox ntlmPasswordTextBox;

	protected InputFormTextBox ntlmPasswordConfirmTextBox;

	protected InputFormTextBox editSourceIdHidden;

	protected InputFormTextBox basicAuthAccountChangedHidden;

	protected InputFormTextBox digestAuthAccountChangedHidden;

	protected InputFormTextBox ntlmAuthAccountChangedHidden;

	protected FormsAuthenticationControl formsAuthenticationControl;

	protected FormsAuthenticationControl cookiesAuthenticationControl;

	protected HtmlInputHidden editSourceFieldToFocusOn;

	protected HiddenField builderReturnData;

	protected HiddenField pageLevel;

	internal SearchObjectOwner objectOwner { get; set; }

	internal SearchServiceApplication ssa { get; set; }

	internal SearchServiceApplicationProxy ssaProxy { get; set; }

	private FederationManager Manager
	{
		get
		{
			if (manager == null)
			{
				if (objectOwner.Level == SearchObjectLevel.Ssa)
				{
					manager = new FederationManager(ssa);
				}
				else
				{
					manager = new FederationManager(ssaProxy);
				}
			}
			return manager;
		}
	}

	private Source Source { get; set; }

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		isSpo = SearchAdminUtils.IsSpo();
		((CheckBox)(object)localSharepointRadioButton).CheckedChanged += RenderDynamicSections;
		((CheckBox)(object)remoteSharepointRadioButton).CheckedChanged += RenderDynamicSections;
		((CheckBox)(object)openSearchRadioButton).CheckedChanged += RenderDynamicSections;
		((CheckBox)(object)exchangeSearchRadioButton).CheckedChanged += RenderDynamicSections;
		formsAuthenticationControl.SearchApplication = ssa;
		cookiesAuthenticationControl.SearchApplication = ssa;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.RegisterHiddenField(ClientID + "isSSOBasicError", isSSOBasicError.ToString(CultureInfo.InvariantCulture).ToUpperInvariant());
		Page.RegisterHiddenField(ClientID + "isSSODigestError", isSSODigestError.ToString(CultureInfo.InvariantCulture).ToUpperInvariant());
		Page.RegisterHiddenField(ClientID + "isSSONTLMError", isSSONTLMError.ToString(CultureInfo.InvariantCulture).ToUpperInvariant());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.Dialog.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.Rte.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "Srch.Resources.resx", false, true);
		pageLevelError.Visible = false;
		pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Empty);
		((BaseValidator)(object)sourceNameVal).IsValid = true;
		pageLevel.Value = SearchObjectAdminPageBase.LevelParameterValues[objectOwner.Level];
		if (!base.IsPostBack)
		{
			((Control)(object)sourceNameTextBox).Focus();
			if (!string.IsNullOrEmpty(base.Request.QueryString["focusOn"]))
			{
				int result = -1;
				string s = base.Request.QueryString["focusOn"];
				if (int.TryParse(s, out result))
				{
					switch ((FocusOnFields)result)
					{
					case FocusOnFields.FocusOn_RemoteServiceUrl:
						((Control)(object)remoteServiceUrlTextBox).Focus();
						break;
					case FocusOnFields.FocusOn_ReverseProxyCertId:
						((Control)(object)remoteReverseProxyCertIdTextBox).Focus();
						break;
					default:
						((Control)(object)sourceNameTextBox).Focus();
						break;
					}
				}
			}
		}
		string text = base.Request.QueryString["sourceid"];
		string value = base.Request.QueryString["copymode"];
		string value2 = base.Request.QueryString["view"];
		string value3 = base.Request.QueryString["test"];
		Guid guid = Guid.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			guid = new Guid(text);
			if (!string.IsNullOrEmpty(value))
			{
				mode = ResultSourcePageMode.CopySourceMode;
			}
			else if (!string.IsNullOrEmpty(value2))
			{
				mode = ResultSourcePageMode.ViewSourceMode;
			}
			else if (!string.IsNullOrEmpty(value3))
			{
				mode = ResultSourcePageMode.TestSourceMode;
			}
			else
			{
				mode = ResultSourcePageMode.EditSourceMode;
			}
		}
		else
		{
			mode = ResultSourcePageMode.AddSourceMode;
		}
		if (guid != Guid.Empty)
		{
			Source = Manager.GetSource(guid, objectOwner);
			if (Source.BuiltIn && !string.IsNullOrEmpty(value3))
			{
				ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.TestResultSource_CantEditBuiltInSource));
			}
		}
		if (mode == ResultSourcePageMode.EditSourceMode && Source.Owner.Level != objectOwner.Level)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ManageResultSources_AccessDenied_Text));
			mode = ResultSourcePageMode.ViewSourceMode;
		}
		RegisterScripts();
		if (mode == ResultSourcePageMode.ViewSourceMode || mode == ResultSourcePageMode.TestSourceMode)
		{
			SetReadOnly();
		}
		if (base.IsPostBack)
		{
			if (Page.Request.Form[ClientID + "isSSOBasicError"].Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				isSSOBasicError = true;
			}
			else
			{
				isSSOBasicError = false;
			}
			if (Page.Request.Form[ClientID + "isSSODigestError"].Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				isSSODigestError = true;
			}
			else
			{
				isSSODigestError = false;
			}
			if (Page.Request.Form[ClientID + "isSSONTLMError"].Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				isSSONTLMError = true;
			}
			else
			{
				isSSONTLMError = false;
			}
			if (!((CheckBox)(object)exchangeSearchRadioButton).Checked)
			{
				return;
			}
			exchangeMultiSourceWarning.Visible = false;
			if (((CheckBox)(object)exchangeAutoConfigureCheckBox).Checked)
			{
				((TextBox)(object)exchangeSourceUrlTextBox).Text = "http://auto?autodiscover=true";
				((Control)(object)exchangeSourceUrlTextBox).Visible = false;
			}
			else
			{
				if (((TextBox)(object)exchangeSourceUrlTextBox).Text.Contains("autodiscover=true"))
				{
					((TextBox)(object)exchangeSourceUrlTextBox).Text = string.Empty;
				}
				((Control)(object)exchangeSourceUrlTextBox).Visible = true;
			}
			if (DoesAppropriateNumberOfExchangeSourceExists())
			{
				exchangeMultiSourceWarning.Visible = true;
				exchangeMultiSourceWarning.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditResultSources_MutipleExchangeSources_Warning));
			}
		}
		else
		{
			LoadSource();
			ShowHideSections();
			if (mode == ResultSourcePageMode.TestSourceMode)
			{
				BottomBtnOk.Visible = false;
				TestSource(guid);
			}
			else
			{
				BottomTestBtnEdit.Visible = false;
			}
		}
	}

	protected void RenderDynamicSections(object sender, EventArgs e)
	{
		ShowHideSections();
	}

	protected void ShowHideSections()
	{
		if (SearchAdminUtils.IsSPFSKU())
		{
			((Control)(object)remoteSharepointRadioButton).Visible = false;
			((CheckBox)(object)remoteSharepointRadioButton).Checked = false;
		}
		else
		{
			sourceProtocolSection.Description = StringResourceManager.GetString(LocStringId.EditResultSource_SourceTypeHelp_Text) + StringResourceManager.GetString(LocStringId.EditResultSource_SourceTypeRemoteSPHelp_Text);
		}
		((Control)(object)remoteServiceUrlSection).Visible = ((CheckBox)(object)remoteSharepointRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)sourceUrlSection).Visible = ((CheckBox)(object)openSearchRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)sourceSubTypeSection).Visible = (((CheckBox)(object)localSharepointRadioButton).Checked || ((CheckBox)(object)remoteSharepointRadioButton).Checked) && mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)exchangeSourceUrlSection).Visible = ((CheckBox)(object)exchangeSearchRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)partialResultSubTypeSection).Visible = ((CheckBox)(object)localSharepointRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)localSharepointAuthSection).Visible = ((CheckBox)(object)localSharepointRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode && mode != ResultSourcePageMode.ViewSourceMode;
		((Control)(object)remoteSharepointAuthSection).Visible = ((CheckBox)(object)remoteSharepointRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode && mode != ResultSourcePageMode.ViewSourceMode;
		((Control)(object)openSearchAuthSection).Visible = ((CheckBox)(object)openSearchRadioButton).Checked && mode != ResultSourcePageMode.TestSourceMode && mode != ResultSourcePageMode.ViewSourceMode;
		((Control)(object)exchangeSearchAuthSection).Visible = false;
		if (mode == ResultSourcePageMode.ViewSourceMode || mode == ResultSourcePageMode.TestSourceMode)
		{
			authSection.Visible = false;
		}
		else
		{
			authSection.Visible = !((CheckBox)(object)exchangeSearchRadioButton).Checked;
			if (isSpo)
			{
				if (((CheckBox)(object)localSharepointRadioButton).Checked)
				{
					((CheckBox)(object)localSharepointDefaultAuthRadioButton).Checked = true;
					((Control)(object)localSharepointDefaultAuthRadioButton).Visible = true;
					((WebControl)(object)localSharepointDefaultAuthRadioButton).Enabled = false;
					((CheckBox)(object)localSharepointBasicAuthRadioButton).Checked = false;
					((Control)(object)localSharepointBasicAuthRadioButton).Visible = true;
					((WebControl)(object)localSharepointBasicAuthRadioButton).Enabled = false;
				}
				if (((CheckBox)(object)openSearchRadioButton).Checked)
				{
					((CheckBox)(object)noneRadioButton).Checked = true;
					((Control)(object)noneRadioButton).Visible = true;
					((WebControl)(object)noneRadioButton).Enabled = false;
					((Control)(object)corpBasicAuthRadioButton).Visible = true;
					((WebControl)(object)corpBasicAuthRadioButton).Enabled = false;
					((Control)(object)corpDigestAuthRadioButton).Visible = true;
					((WebControl)(object)corpDigestAuthRadioButton).Enabled = false;
					((Control)(object)ntlmAuthRadioButton).Visible = true;
					((WebControl)(object)ntlmAuthRadioButton).Enabled = false;
					((Control)(object)corpFormsAuthRadioButton).Visible = true;
					((WebControl)(object)corpFormsAuthRadioButton).Enabled = false;
					((Control)(object)corpCookiesAuthRadioButton).Visible = true;
					((WebControl)(object)corpCookiesAuthRadioButton).Enabled = false;
					((Control)(object)appPoolAuthRadioButton).Visible = true;
					((WebControl)(object)appPoolAuthRadioButton).Enabled = false;
				}
			}
		}
		btnLaunchQueryBuilder.Enabled = (((CheckBox)(object)localSharepointRadioButton).Checked || ((CheckBox)(object)remoteSharepointRadioButton).Checked) && mode != ResultSourcePageMode.ViewSourceMode;
		((Control)(object)testSourceSection).Visible = mode == ResultSourcePageMode.TestSourceMode;
		((Control)(object)descriptionInputFormControl).Visible = mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)sourceProtocolSection).Visible = mode != ResultSourcePageMode.TestSourceMode;
		((Control)(object)queryTransformationSection).Visible = mode != ResultSourcePageMode.TestSourceMode;
		if (mode == ResultSourcePageMode.TestSourceMode)
		{
			nameSourceSection.Description = "";
		}
	}

	private void LoadSource()
	{
		if (mode == ResultSourcePageMode.EditSourceMode || mode == ResultSourcePageMode.ViewSourceMode)
		{
			((TextBox)(object)editSourceIdHidden).Text = SPHttpUtility.HtmlEncode(Source.Id.ToString());
		}
		if (mode == ResultSourcePageMode.AddSourceMode && !base.IsPostBack)
		{
			((TextBox)(object)queryTransformationConfigureQueryTextBox).Text = SPHttpUtility.NoEncode("{searchTerms}");
		}
		if (mode == ResultSourcePageMode.EditSourceMode || mode == ResultSourcePageMode.CopySourceMode || mode == ResultSourcePageMode.ViewSourceMode || mode == ResultSourcePageMode.TestSourceMode)
		{
			((TextBox)(object)sourceNameTextBox).Text = SPHttpUtility.NoEncode(Source.Name);
			((TextBox)(object)descriptionTextBox).Text = SPHttpUtility.NoEncode(Source.Description);
			if (Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderGuid || Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderGuid)
			{
				((CheckBox)(object)localSharepointRadioButton).Checked = true;
				((CheckBox)(object)remoteSharepointRadioButton).Checked = false;
				((CheckBox)(object)openSearchRadioButton).Checked = false;
				((CheckBox)(object)exchangeSearchRadioButton).Checked = false;
				((Control)(object)remoteServiceUrlSection).Visible = false;
				((CheckBox)(object)sharepointSearchRadioButton).Checked = Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderGuid;
				((CheckBox)(object)peopleSearchRadioButton).Checked = Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderGuid;
				((Control)(object)sourceSubTypeSection).Visible = true;
				((Control)(object)sourceUrlSection).Visible = false;
				((Control)(object)exchangeSourceUrlSection).Visible = false;
				((Control)(object)partialResultSubTypeSection).Visible = true;
			}
			else if (Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderGuid || Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderGuid)
			{
				((CheckBox)(object)localSharepointRadioButton).Checked = false;
				((CheckBox)(object)remoteSharepointRadioButton).Checked = true;
				((CheckBox)(object)openSearchRadioButton).Checked = false;
				((CheckBox)(object)exchangeSearchRadioButton).Checked = false;
				((Control)(object)remoteServiceUrlSection).Visible = true;
				((Control)(object)sourceSubTypeSection).Visible = true;
				((Control)(object)sourceUrlSection).Visible = false;
				((Control)(object)exchangeSourceUrlSection).Visible = false;
				((Control)(object)partialResultSubTypeSection).Visible = false;
				((CheckBox)(object)sharepointSearchRadioButton).Checked = Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderGuid;
				((CheckBox)(object)peopleSearchRadioButton).Checked = Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderGuid;
				((TextBox)(object)remoteServiceUrlTextBox).Text = SPHttpUtility.NoEncode(Source.ConnectionUrlTemplate);
			}
			else if (Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderGuid)
			{
				((CheckBox)(object)localSharepointRadioButton).Checked = false;
				((CheckBox)(object)remoteSharepointRadioButton).Checked = false;
				((CheckBox)(object)openSearchRadioButton).Checked = true;
				((CheckBox)(object)exchangeSearchRadioButton).Checked = false;
				((Control)(object)remoteServiceUrlSection).Visible = false;
				((Control)(object)sourceSubTypeSection).Visible = false;
				((Control)(object)sourceUrlSection).Visible = true;
				((Control)(object)exchangeSourceUrlSection).Visible = false;
				((Control)(object)partialResultSubTypeSection).Visible = false;
				((TextBox)(object)sourceUrlTextBox).Text = SPHttpUtility.NoEncode(Source.ConnectionUrlTemplate);
			}
			else if (Source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderGuid)
			{
				((CheckBox)(object)localSharepointRadioButton).Checked = false;
				((CheckBox)(object)remoteSharepointRadioButton).Checked = false;
				((CheckBox)(object)openSearchRadioButton).Checked = false;
				((CheckBox)(object)exchangeSearchRadioButton).Checked = true;
				((Control)(object)remoteServiceUrlSection).Visible = false;
				((Control)(object)sourceSubTypeSection).Visible = false;
				((Control)(object)sourceUrlSection).Visible = false;
				((Control)(object)exchangeSourceUrlSection).Visible = true;
				((Control)(object)partialResultSubTypeSection).Visible = false;
				if (Source.ConnectionUrlTemplate.Contains("autodiscover=true"))
				{
					((CheckBox)(object)exchangeAutoConfigureCheckBox).Checked = true;
					((Control)(object)exchangeSourceUrlTextBox).Visible = false;
				}
				((TextBox)(object)exchangeSourceUrlTextBox).Text = SPHttpUtility.NoEncode(Source.ConnectionUrlTemplate);
				exchangeMultiSourceWarning.Visible = false;
			}
			if (Source.QueryTransform != null)
			{
				((TextBox)(object)queryTransformationConfigureQueryTextBox).Text = SPHttpUtility.NoEncode(Source.QueryTransform.QueryTemplate);
				Microsoft.Office.Server.Search.Administration.QueryBuilderState qbState = QueryRulesUtilities.CreateQueryBuilderState(Source.QueryTransform, "ResultSource");
				builderReturnData.Value = SPHttpUtility.NoEncode(QueryRulesUtilities.SerializeQueryBuilderState(qbState));
				((CheckBox)(object)sharepointPartialResultsCheckBox).Checked = false;
				if (Source.QueryTransform.OverrideProperties != null && Source.QueryTransform.OverrideProperties.TryGetValue("AllowPartialResults", out var value))
				{
					((CheckBox)(object)sharepointPartialResultsCheckBox).Checked = !(bool)value;
				}
			}
		}
		if (mode == ResultSourcePageMode.ViewSourceMode || mode == ResultSourcePageMode.TestSourceMode)
		{
			authSection.Visible = false;
			((WebControl)(object)sharepointPartialResultsCheckBox).Enabled = false;
		}
		else
		{
			InitializeAuthenticationSection();
		}
	}

	private bool SaveSource()
	{
		//IL_0317: Expected O, but got Unknown
		if (!Page.IsValid)
		{
			return false;
		}
		try
		{
			if (mode == ResultSourcePageMode.AddSourceMode || mode == ResultSourcePageMode.CopySourceMode)
			{
				Source = Manager.CreateSource(objectOwner);
			}
			else
			{
				Guid sourceId = new Guid(((TextBox)(object)editSourceIdHidden).Text);
				Source = Manager.GetSource(sourceId, objectOwner);
			}
			Source.Name = ((TextBox)(object)sourceNameTextBox).Text;
			Source.Description = ((TextBox)(object)descriptionTextBox).Text;
			bool flag = false;
			if (((CheckBox)(object)localSharepointRadioButton).Checked)
			{
				Source.ConnectionUrlTemplate = string.Empty;
				if (((CheckBox)(object)sharepointSearchRadioButton).Checked)
				{
					Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderGuid;
				}
				else
				{
					Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderGuid;
				}
				flag = true;
			}
			else if (((CheckBox)(object)remoteSharepointRadioButton).Checked)
			{
				Source.ConnectionUrlTemplate = ((TextBox)(object)remoteServiceUrlTextBox).Text;
				if (((CheckBox)(object)sharepointSearchRadioButton).Checked)
				{
					Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderGuid;
				}
				else
				{
					Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderGuid;
				}
			}
			else if (((CheckBox)(object)openSearchRadioButton).Checked)
			{
				Source.ConnectionUrlTemplate = ((TextBox)(object)sourceUrlTextBox).Text;
				Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderGuid;
			}
			else if (((CheckBox)(object)exchangeSearchRadioButton).Checked)
			{
				Source.ConnectionUrlTemplate = ((TextBox)(object)exchangeSourceUrlTextBox).Text;
				Source.ProviderId = Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderGuid;
			}
			if (builderReturnData != null && !string.IsNullOrEmpty(builderReturnData.Value))
			{
				Microsoft.Office.Server.Search.Administration.QueryBuilderState queryBuilderState = QueryRulesUtilities.DeserializeQueryBuilderState(builderReturnData.Value);
				QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
				if (flag)
				{
					queryTransformProperties["AllowPartialResults"] = !((CheckBox)(object)sharepointPartialResultsCheckBox).Checked;
					queryBuilderState.Properties["AllowPartialResults"] = !((CheckBox)(object)sharepointPartialResultsCheckBox).Checked;
				}
				QueryRulesUtilities.ReadQueryBuilderState(queryBuilderState, queryTransformProperties);
				Source.CreateQueryTransform(queryTransformProperties, ((TextBox)(object)queryTransformationConfigureQueryTextBox).Text);
			}
			else
			{
				QueryTransformProperties queryTransformProperties2 = new QueryTransformProperties();
				if (flag)
				{
					queryTransformProperties2["AllowPartialResults"] = !((CheckBox)(object)sharepointPartialResultsCheckBox).Checked;
				}
				Source.CreateQueryTransform(queryTransformProperties2, ((TextBox)(object)queryTransformationConfigureQueryTextBox).Text);
			}
			FillSourceAuthenticationInfo();
			Source.Commit();
		}
		catch (UnauthorizedAccessException ex)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(ex.Message);
			return false;
		}
		catch (SearchObjectConcurrencyException ex2)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(ex2.Message);
			return false;
		}
		catch (SearchObjectDuplicateNameException ex3)
		{
			((BaseValidator)(object)sourceNameVal).ErrorMessage = SPHttpUtility.HtmlEncode(ex3.Message);
			((BaseValidator)(object)sourceNameVal).IsValid = false;
			return false;
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(((Exception)(object)ex5).Message);
			return false;
		}
		catch (Exception ex6)
		{
			pageLevelError.Visible = true;
			pageLevelError.Text = SPHttpUtility.HtmlEncode(ex6.Message);
			return false;
		}
		return true;
	}

	protected void FillSourceAuthenticationInfo()
	{
		if (((CheckBox)(object)localSharepointRadioButton).Checked)
		{
			if (((CheckBox)(object)localSharepointDefaultAuthRadioButton).Checked)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.LocalNTAuth);
			}
			else if (!string.IsNullOrEmpty(((TextBox)(object)localBasicAuthAccountChangedHidden).Text))
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountBasicAuth);
				AccountAuthCredentials accountAuthCredentials = new AccountAuthCredentials();
				accountAuthCredentials.UserName = ((TextBox)(object)localAccessUsernameTextBox).Text;
				accountAuthCredentials.Password = ((TextBox)(object)localAccessPasswordTextBox).Text;
				Source.AuthInfo.Data = accountAuthCredentials;
			}
			return;
		}
		if (((CheckBox)(object)remoteSharepointRadioButton).Checked)
		{
			if (((CheckBox)(object)remoteSharepointDefaultAuthRadioButton).Checked)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.PerUserBasicAuth);
				return;
			}
			Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SSO);
			SsoAuthData ssoAuthData = new SsoAuthData();
			ssoAuthData.SsoAppId = ((TextBox)(object)remoteReverseProxyCertIdTextBox).Text;
			Source.AuthInfo.Data = ssoAuthData;
			return;
		}
		if (((CheckBox)(object)openSearchRadioButton).Checked)
		{
			if (((CheckBox)(object)noneRadioButton).Checked)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.Anonymous);
			}
			else if (((CheckBox)(object)corpBasicAuthRadioButton).Checked)
			{
				if (!string.IsNullOrEmpty(((TextBox)(object)basicAuthAccountChangedHidden).Text))
				{
					Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountBasicAuth);
					AccountAuthCredentials accountAuthCredentials2 = new AccountAuthCredentials();
					accountAuthCredentials2.UserName = ((TextBox)(object)basicAuthUsernameTextBox).Text;
					accountAuthCredentials2.Password = ((TextBox)(object)basicAuthPasswordTextBox).Text;
					Source.AuthInfo.Data = accountAuthCredentials2;
				}
			}
			else if (((CheckBox)(object)corpDigestAuthRadioButton).Checked)
			{
				if (!string.IsNullOrEmpty(((TextBox)(object)digestAuthAccountChangedHidden).Text))
				{
					Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountDigest);
					AccountAuthCredentials accountAuthCredentials3 = new AccountAuthCredentials();
					accountAuthCredentials3.UserName = ((TextBox)(object)digestAuthUsernameTextBox).Text;
					accountAuthCredentials3.Password = ((TextBox)(object)digestAuthPasswordTextBox).Text;
					Source.AuthInfo.Data = accountAuthCredentials3;
				}
			}
			else if (((CheckBox)(object)ntlmAuthRadioButton).Checked)
			{
				if (!string.IsNullOrEmpty(((TextBox)(object)ntlmAuthAccountChangedHidden).Text))
				{
					Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountNTLM);
					AccountAuthCredentials accountAuthCredentials4 = new AccountAuthCredentials();
					accountAuthCredentials4.UserName = ((TextBox)(object)ntlmUsernameTextBox).Text;
					accountAuthCredentials4.Password = ((TextBox)(object)ntlmPasswordTextBox).Text;
					Source.AuthInfo.Data = accountAuthCredentials4;
				}
			}
			else if (((CheckBox)(object)appPoolAuthRadioButton).Checked && isSpo)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.Anonymous);
			}
			else if (((CheckBox)(object)appPoolAuthRadioButton).Checked && !isSpo)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.ApplicationPoolIdentity);
			}
			else if (((CheckBox)(object)corpFormsAuthRadioButton).Checked)
			{
				if (formsAuthenticationControl.HasChanges)
				{
					Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountFormsAuthentication);
					FormsAuthCredentials formsAuthCredentials = new FormsAuthCredentials();
					if (formsAuthenticationControl.PrivateInputs != null && formsAuthenticationControl.PrivateInputs.AllKeys != null)
					{
						for (int i = 0; i < formsAuthenticationControl.PrivateInputs.AllKeys.Length; i++)
						{
							formsAuthCredentials.SecureableNameValuePairs.Add(formsAuthenticationControl.PrivateInputs.AllKeys[i], SearchAdminUtils.SecureStringFromString(formsAuthenticationControl.PrivateInputs[i]));
						}
					}
					if (formsAuthenticationControl.PublicInputs != null && formsAuthenticationControl.PublicInputs.AllKeys != null)
					{
						for (int j = 0; j < formsAuthenticationControl.PublicInputs.AllKeys.Length; j++)
						{
							formsAuthCredentials.NameValuePairs.Add(formsAuthenticationControl.PublicInputs.AllKeys[j], formsAuthenticationControl.PublicInputs[j]);
						}
					}
					formsAuthCredentials.ErrorPageUrl = formsAuthenticationControl.LoginPageLocation;
					formsAuthCredentials.AuthSubmissionPath = formsAuthenticationControl.AuthSubmissionPath;
					formsAuthCredentials.AuthSubmissionMethod = formsAuthenticationControl.AuthSubmissionMethod;
					Source.AuthInfo.Data = formsAuthCredentials;
				}
			}
			else if (((CheckBox)(object)corpCookiesAuthRadioButton).Checked && cookiesAuthenticationControl.HasChanges)
			{
				Source.AuthInfo = new AuthenticationInformation(FederationAuthType.SingleAccountCookie);
				CookieAuthData cookieAuthData = new CookieAuthData();
				if (cookiesAuthenticationControl.Cookies != null)
				{
					foreach (Cookie cookie in cookiesAuthenticationControl.Cookies)
					{
						cookieAuthData.Cookies.Add(cookie);
					}
				}
				cookieAuthData.ErrorPageUrl = cookiesAuthenticationControl.LoginPageLocation;
				Source.AuthInfo.Data = cookieAuthData;
			}
		}
		if (((CheckBox)(object)exchangeSearchRadioButton).Checked)
		{
			Source.AuthInfo = null;
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                // event handler for when the admin changes the username or password of a local source.\r\n                //\r\n                function OnLocalAccountChange()\r\n                {\r\n                    document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)localBasicAuthAccountChangedHidden).ClientID));
		stringBuilder.Append("').value = '1';\r\n                }\r\n                ");
		stringBuilder.Append("\r\n                function OnBasicAuthAccountChange()\r\n                {\r\n                    document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)basicAuthAccountChangedHidden).ClientID));
		stringBuilder.Append("').value = '1';\r\n                }\r\n                function OnDigestAuthAccountChange()\r\n                {\r\n                    document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)digestAuthAccountChangedHidden).ClientID));
		stringBuilder.Append("').value = '1';\r\n                }\r\n                function OnNTLMAuthAccountChange()\r\n                {\r\n                    document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)ntlmAuthAccountChangedHidden).ClientID));
		stringBuilder.Append("').value = '1';\r\n                }\r\n            ");
		SPPageContentManager.RegisterClientScriptBlock((Control)this, GetType(), "__EditResultSourceScripts__", stringBuilder.ToString());
	}

	protected void InitializeAuthenticationSection()
	{
		if (((CheckBox)(object)localSharepointRadioButton).Checked)
		{
			if (mode == ResultSourcePageMode.CopySourceMode || Source == null || Source.AuthInfo == null || Source.AuthInfo.AuthenticationType == FederationAuthType.LocalNTAuth)
			{
				((CheckBox)(object)localSharepointDefaultAuthRadioButton).Checked = true;
				return;
			}
			FederationAuthType authenticationType = Source.AuthInfo.AuthenticationType;
			if (authenticationType == FederationAuthType.SingleAccountBasicAuth)
			{
				AccountAuthCredentials accountAuthCredentials = Source.AuthInfo.Data as AccountAuthCredentials;
				((CheckBox)(object)localSharepointBasicAuthRadioButton).Checked = true;
				((TextBox)(object)localAccessUsernameTextBox).Text = SPHttpUtility.NoEncode(accountAuthCredentials.UserName);
				((TextBox)(object)localAccessPasswordTextBox).Text = SPHttpUtility.NoEncode("random password");
				((TextBox)(object)localAccessPasswordConfirmTextBox).Text = ((TextBox)(object)localAccessPasswordTextBox).Text;
				if (string.IsNullOrEmpty(accountAuthCredentials.UserName) || string.IsNullOrEmpty(accountAuthCredentials.Password))
				{
					((TextBox)(object)localBasicAuthAccountChangedHidden).Text = SPHttpUtility.NoEncode("1");
				}
			}
		}
		else if (((CheckBox)(object)remoteSharepointRadioButton).Checked)
		{
			if (mode == ResultSourcePageMode.CopySourceMode || Source == null || Source.AuthInfo == null)
			{
				((CheckBox)(object)remoteSharepointDefaultAuthRadioButton).Checked = true;
				return;
			}
			FederationAuthType authenticationType2 = Source.AuthInfo.AuthenticationType;
			if (authenticationType2 == FederationAuthType.SSO)
			{
				SsoAuthData ssoAuthData = Source.AuthInfo.Data as SsoAuthData;
				((CheckBox)(object)remoteSharepointReverseProxyAuthRadioButton).Checked = true;
				if (ssoAuthData.SsoAppId != null)
				{
					((TextBox)(object)remoteReverseProxyCertIdTextBox).Text = SPHttpUtility.NoEncode(ssoAuthData.SsoAppId);
				}
			}
			else
			{
				((CheckBox)(object)remoteSharepointDefaultAuthRadioButton).Checked = true;
			}
		}
		else
		{
			if (!((CheckBox)(object)openSearchRadioButton).Checked)
			{
				return;
			}
			if (mode == ResultSourcePageMode.CopySourceMode || Source == null || Source.AuthInfo == null)
			{
				((CheckBox)(object)noneRadioButton).Checked = true;
				return;
			}
			switch (Source.AuthInfo.AuthenticationType)
			{
			case FederationAuthType.ApplicationPoolIdentity:
				if (IsNonDefaultTenant(objectOwner.SPSiteSubscriptionId))
				{
					((CheckBox)(object)noneRadioButton).Checked = true;
				}
				else
				{
					((CheckBox)(object)appPoolAuthRadioButton).Checked = true;
				}
				break;
			case FederationAuthType.SingleAccountBasicAuth:
			{
				AccountAuthCredentials accountAuthCredentials4 = Source.AuthInfo.Data as AccountAuthCredentials;
				((CheckBox)(object)corpBasicAuthRadioButton).Checked = true;
				((TextBox)(object)basicAuthUsernameTextBox).Text = SPHttpUtility.NoEncode(accountAuthCredentials4.UserName);
				((TextBox)(object)basicAuthPasswordTextBox).Text = SPHttpUtility.NoEncode("random password");
				((TextBox)(object)basicAuthPasswordConfirmTextBox).Text = ((TextBox)(object)basicAuthPasswordTextBox).Text;
				if (string.IsNullOrEmpty(accountAuthCredentials4.UserName) || string.IsNullOrEmpty(accountAuthCredentials4.Password))
				{
					((TextBox)(object)basicAuthAccountChangedHidden).Text = SPHttpUtility.NoEncode("1");
				}
				break;
			}
			case FederationAuthType.SingleAccountDigest:
			{
				AccountAuthCredentials accountAuthCredentials2 = Source.AuthInfo.Data as AccountAuthCredentials;
				((CheckBox)(object)corpDigestAuthRadioButton).Checked = true;
				((TextBox)(object)digestAuthUsernameTextBox).Text = SPHttpUtility.NoEncode(accountAuthCredentials2.UserName);
				((TextBox)(object)digestAuthPasswordTextBox).Text = SPHttpUtility.NoEncode("random password");
				((TextBox)(object)digestAuthPasswordConfirmTextBox).Text = ((TextBox)(object)digestAuthPasswordTextBox).Text;
				if (string.IsNullOrEmpty(accountAuthCredentials2.UserName) || string.IsNullOrEmpty(accountAuthCredentials2.Password))
				{
					((TextBox)(object)digestAuthAccountChangedHidden).Text = SPHttpUtility.NoEncode("1");
				}
				break;
			}
			case FederationAuthType.SingleAccountFormsAuthentication:
			{
				FormsAuthCredentials formsAuthCredentials = Source.AuthInfo.Data as FormsAuthCredentials;
				((CheckBox)(object)corpFormsAuthRadioButton).Checked = true;
				NameValueCollection nameValueCollection3 = new NameValueCollection();
				NameValueCollection nameValueCollection4 = new NameValueCollection();
				StringCollection stringCollection2 = new StringCollection();
				nameValueCollection3.Add("publicinput", "publicinput");
				nameValueCollection4.Add("privateinput", "privateinput");
				stringCollection2.Add("storedcookie");
				string text2 = "http://server/login.aspx";
				Uri loginPageUri2 = new Uri(text2);
				string text3 = "get";
				if (formsAuthCredentials != null)
				{
					loginPageUri2 = new Uri(formsAuthCredentials.ErrorPageUrl);
					text2 = (string.IsNullOrEmpty(formsAuthCredentials.AuthSubmissionPath) ? text2 : formsAuthCredentials.AuthSubmissionPath);
					text3 = (string.IsNullOrEmpty(formsAuthCredentials.AuthSubmissionMethod) ? text3 : formsAuthCredentials.AuthSubmissionMethod);
				}
				formsAuthenticationControl.Initialize(loginPageUri2, text3, text2, nameValueCollection3, nameValueCollection4, stringCollection2, Source.LastModifiedDate.ToLocalTime());
				break;
			}
			case FederationAuthType.SingleAccountNTLM:
			{
				((CheckBox)(object)ntlmAuthRadioButton).Checked = true;
				AccountAuthCredentials accountAuthCredentials3 = Source.AuthInfo.Data as AccountAuthCredentials;
				bool flag = false;
				if (accountAuthCredentials3 != null)
				{
					flag = !string.IsNullOrEmpty(accountAuthCredentials3.UserName) && !string.IsNullOrEmpty(accountAuthCredentials3.Password);
					((TextBox)(object)ntlmUsernameTextBox).Text = SPHttpUtility.NoEncode(accountAuthCredentials3.UserName);
					((TextBox)(object)ntlmPasswordTextBox).Text = SPHttpUtility.NoEncode("random password");
					((TextBox)(object)ntlmPasswordConfirmTextBox).Text = ((TextBox)(object)ntlmPasswordTextBox).Text;
				}
				if (!flag)
				{
					((TextBox)(object)ntlmAuthAccountChangedHidden).Text = SPHttpUtility.NoEncode("1");
				}
				break;
			}
			case FederationAuthType.SingleAccountCookie:
			{
				((CheckBox)(object)corpCookiesAuthRadioButton).Checked = true;
				CookieAuthData cookieAuthData = Source.AuthInfo.Data as CookieAuthData;
				NameValueCollection nameValueCollection = new NameValueCollection();
				NameValueCollection nameValueCollection2 = new NameValueCollection();
				StringCollection stringCollection = new StringCollection();
				nameValueCollection.Add("publicinput", "publicinput");
				nameValueCollection2.Add("privateinput", "privateinput");
				stringCollection.Add("storedcookie");
				string text = "http://server/login.aspx";
				Uri loginPageUri = new Uri(text);
				string authSubmissionMethod = "get";
				if (cookieAuthData != null)
				{
					loginPageUri = new Uri(cookieAuthData.ErrorPageUrl);
				}
				cookiesAuthenticationControl.Initialize(loginPageUri, authSubmissionMethod, text, nameValueCollection, nameValueCollection2, stringCollection, Source.LastModifiedDate.ToLocalTime());
				break;
			}
			default:
				((CheckBox)(object)noneRadioButton).Checked = true;
				break;
			}
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (Page.IsValid && SaveSource())
		{
			RedirectToManageSourcePage();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		RedirectToManageSourcePage();
	}

	protected void RedirectToManageSourcePage()
	{
		string empty = string.Empty;
		if (objectOwner.Level == SearchObjectLevel.Ssa)
		{
			empty = "ManageResultSourcesSSA.aspx?" + SearchObjectAdminPageBase.GetPageLevelParam(objectOwner.Level);
			empty = SearchApplicationAdminPageBase.AddSearchApplicationParameterToUrl(empty, ssa);
			SPUtility.Redirect(empty, (SPRedirectFlags)64, HttpContext.Current);
		}
		else
		{
			empty = "ManageResultSources.aspx?" + SearchObjectAdminPageBase.GetPageLevelParam(objectOwner.Level);
			SPUtility.Redirect(empty, (SPRedirectFlags)5, HttpContext.Current);
		}
	}

	public void ValidateLocalSourceBasicAuthUserName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)localSharepointRadioButton).Checked && ((CheckBox)(object)localSharepointBasicAuthRadioButton).Checked)
		{
			args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)localAccessUsernameTextBox).Text);
		}
	}

	public void ValidateLocalSourceBasicAuthPassword(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)localSharepointBasicAuthRadioButton).Checked && ((CheckBox)(object)localSharepointBasicAuthRadioButton).Checked)
		{
			args.IsValid = ((TextBox)(object)localAccessPasswordTextBox).Text != null && string.Equals(((TextBox)(object)localAccessPasswordTextBox).Text, ((TextBox)(object)localAccessPasswordConfirmTextBox).Text, StringComparison.Ordinal);
		}
	}

	public void ValidateBasicAuthUserName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)corpBasicAuthRadioButton).Checked)
		{
			args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)basicAuthUsernameTextBox).Text);
		}
	}

	public void ValidateBasicAuthPassword(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)corpBasicAuthRadioButton).Checked)
		{
			args.IsValid = ((TextBox)(object)basicAuthPasswordTextBox).Text != null && string.Equals(((TextBox)(object)basicAuthPasswordTextBox).Text, ((TextBox)(object)basicAuthPasswordConfirmTextBox).Text, StringComparison.Ordinal);
		}
	}

	public void ValidateDigestAuthUserName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)corpDigestAuthRadioButton).Checked)
		{
			args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)digestAuthUsernameTextBox).Text);
		}
	}

	public void ValidateDigestAuthPassword(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)corpDigestAuthRadioButton).Checked)
		{
			args.IsValid = digestAuthPasswordTextBox != null && string.Equals(((TextBox)(object)digestAuthPasswordTextBox).Text, ((TextBox)(object)digestAuthPasswordConfirmTextBox).Text, StringComparison.Ordinal);
		}
	}

	public void ValidateNTLMUserName(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)ntlmAuthRadioButton).Checked)
		{
			args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)ntlmUsernameTextBox).Text);
		}
	}

	public void ValidateNTLMPassword(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)openSearchRadioButton).Checked && ((CheckBox)(object)ntlmAuthRadioButton).Checked)
		{
			args.IsValid = string.Equals(((TextBox)(object)ntlmPasswordTextBox).Text, ((TextBox)(object)ntlmPasswordConfirmTextBox).Text, StringComparison.Ordinal);
		}
	}

	public void ValidateReverseProxyAuthCertSSOId(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)remoteSharepointRadioButton).Checked && ((CheckBox)(object)remoteSharepointReverseProxyAuthRadioButton).Checked)
		{
			args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)remoteReverseProxyCertIdTextBox).Text);
		}
	}

	public void ValidateRemoteServiceUrl(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!((CheckBox)(object)remoteSharepointRadioButton).Checked)
		{
			return;
		}
		args.IsValid = !string.IsNullOrEmpty(((TextBox)(object)remoteServiceUrlTextBox).Text);
		if (!args.IsValid)
		{
			return;
		}
		try
		{
			new Uri(((TextBox)(object)remoteServiceUrlTextBox).Text);
		}
		catch (UriFormatException)
		{
			args.IsValid = false;
		}
	}

	private void SetReadOnly()
	{
		BottomBtnOk.Visible = false;
		BottomBtnCancel.Text = StringResourceManager.GetString(LocStringId.ManageResultSources_OK_ButtonText);
		((WebControl)(object)sourceNameTextBox).Enabled = false;
		((WebControl)(object)descriptionTextBox).Enabled = false;
		((WebControl)(object)testResultTextBox).Enabled = false;
		((WebControl)(object)localSharepointRadioButton).Enabled = false;
		((WebControl)(object)remoteSharepointRadioButton).Enabled = false;
		((WebControl)(object)openSearchRadioButton).Enabled = false;
		((WebControl)(object)exchangeSearchRadioButton).Enabled = false;
		((WebControl)(object)sourceUrlTextBox).Enabled = false;
		((WebControl)(object)remoteServiceUrlTextBox).Enabled = false;
		((WebControl)(object)exchangeSourceUrlTextBox).Enabled = false;
		((WebControl)(object)sharepointSearchRadioButton).Enabled = false;
		((WebControl)(object)peopleSearchRadioButton).Enabled = false;
		((WebControl)(object)sharepointPartialResultsCheckBox).Enabled = false;
		((WebControl)(object)exchangeAutoConfigureCheckBox).Enabled = false;
		exchangeMultiSourceWarning.Enabled = false;
		((WebControl)(object)localSharepointDefaultAuthRadioButton).Enabled = false;
		((WebControl)(object)localSharepointBasicAuthRadioButton).Enabled = false;
		((WebControl)(object)remoteSharepointDefaultAuthRadioButton).Enabled = false;
		((WebControl)(object)remoteSharepointReverseProxyAuthRadioButton).Enabled = false;
		((WebControl)(object)remoteReverseProxyCertIdTextBox).Enabled = false;
		((WebControl)(object)queryTransformationConfigureQueryTextBox).Enabled = false;
		btnLaunchQueryBuilder.Enabled = false;
		((WebControl)(object)localAccessUsernameTextBox).Enabled = false;
		((WebControl)(object)localAccessPasswordTextBox).Enabled = false;
		((WebControl)(object)localAccessPasswordConfirmTextBox).Enabled = false;
		((WebControl)(object)noneRadioButton).Enabled = false;
		((WebControl)(object)corpBasicAuthRadioButton).Enabled = false;
		((WebControl)(object)corpDigestAuthRadioButton).Enabled = false;
		((WebControl)(object)ntlmAuthRadioButton).Enabled = false;
		((WebControl)(object)appPoolAuthRadioButton).Enabled = false;
		((WebControl)(object)corpFormsAuthRadioButton).Enabled = false;
		((WebControl)(object)corpCookiesAuthRadioButton).Enabled = false;
		((WebControl)(object)basicAuthUsernameTextBox).Enabled = false;
		((WebControl)(object)basicAuthPasswordTextBox).Enabled = false;
		((WebControl)(object)basicAuthPasswordConfirmTextBox).Enabled = false;
		((WebControl)(object)digestAuthUsernameTextBox).Enabled = false;
		((WebControl)(object)digestAuthPasswordTextBox).Enabled = false;
		((WebControl)(object)digestAuthPasswordConfirmTextBox).Enabled = false;
		((WebControl)(object)ntlmUsernameTextBox).Enabled = false;
		((WebControl)(object)ntlmPasswordTextBox).Enabled = false;
		((WebControl)(object)ntlmPasswordConfirmTextBox).Enabled = false;
		formsAuthenticationControl.Enabled = false;
		cookiesAuthenticationControl.Enabled = false;
	}

	private void TestSource(Guid sourceId)
	{
		int num = 0;
		bool flag;
		string text;
		do
		{
			flag = false;
			manager.GetSource(sourceId, objectOwner);
			KeywordQuery keywordQuery = new KeywordQuery(SPContext.Current.Web);
			keywordQuery.SourceId = sourceId;
			keywordQuery.QueryText = "Microsoft";
			keywordQuery.SortList.Clear();
			keywordQuery.RefinementFilters.Clear();
			keywordQuery.HiddenConstraints = "";
			keywordQuery.Refiners = "";
			keywordQuery.SelectProperties.Clear();
			keywordQuery.HitHighlightedProperties.Clear();
			keywordQuery.EnableStemming = false;
			keywordQuery.EnablePhonetic = false;
			keywordQuery.EnableNicknames = false;
			keywordQuery.TrimDuplicates = false;
			keywordQuery.BypassResultTypes = false;
			keywordQuery.ReorderingRules.Clear();
			keywordQuery.EnableInterleaving = false;
			keywordQuery.EnableQueryRules = false;
			keywordQuery.ProcessBestBets = false;
			keywordQuery.ProcessPersonalFavorites = false;
			SearchExecutor searchExecutor = new SearchExecutor();
			text = "";
			try
			{
				searchExecutor.ExecuteQuery(keywordQuery);
			}
			catch (RemoteSharepointException ex)
			{
				editSourceFieldToFocusOn.Value = 1.ToString();
				RemoteSharepointException.RemoteSharePointExceptionInfo details = RemoteSharepointException.GetDetails(ex.Message);
				StringBuilder stringBuilder = new StringBuilder();
				switch (details.exType)
				{
				case RemoteSharepointException.RemoteSharePointExceptionType.WebException:
					stringBuilder.Append(StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceTestFailureReason_Web));
					break;
				case RemoteSharepointException.RemoteSharePointExceptionType.CertException:
					stringBuilder.Append(StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceTestFailureReason_SSO));
					editSourceFieldToFocusOn.Value = 2.ToString();
					break;
				default:
					stringBuilder.Append(StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceTestFailureReason_General));
					break;
				}
				stringBuilder.Append(" ");
				stringBuilder.Append(details.exMessage);
				text = stringBuilder.ToString();
			}
			catch (ArgumentOutOfRangeException ex2)
			{
				text = ex2.Message;
				if (ex2.InnerException != null)
				{
					text = text + "(" + ex2.InnerException.Message + ")";
				}
				if (text.Contains("Parameter name: SourceId"))
				{
					num++;
					if (num < 20)
					{
						flag = true;
						Thread.Sleep(1000);
					}
				}
			}
			catch (Exception ex3)
			{
				text = ex3.Message;
				if (ex3.InnerException != null)
				{
					text = text + "(" + ex3.InnerException.Message + ")";
				}
			}
		}
		while (flag);
		BottomBtnCancel.OnClientClick = "CancelTestSource();return false;";
		if (string.IsNullOrEmpty(text))
		{
			text = StringResourceManager.GetString(LocStringId.TestResultSource_TestDetailsTextBox_Value_Succeeded);
			BottomTestBtnEdit.Visible = false;
			BottomBtnCancel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_OkButton_Text));
		}
		else
		{
			BottomTestBtnEdit.Visible = true;
		}
		((TextBox)(object)testResultTextBox).Text = SPHttpUtility.HtmlEncode(text);
	}

	private bool DoesAppropriateNumberOfExchangeSourceExists()
	{
		SearchObjectFilter filter = new SearchObjectFilter(objectOwner);
		int num = (from source in Manager.ListSources(filter, includeInactive: false)
			where source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderGuid
			select source).Count();
		if (mode == ResultSourcePageMode.EditSourceMode)
		{
			return num > 1;
		}
		return num > 0;
	}

	private static bool IsNonDefaultTenant(Guid subscriptionId)
	{
		if (subscriptionId == Guid.Empty || subscriptionId == SearchObjectOwner.DefaultTenantId)
		{
			return false;
		}
		return true;
	}
}
