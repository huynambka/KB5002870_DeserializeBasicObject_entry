using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyFieldEditor : UserControl, IFieldEditor
{
	private const string LoadFieldEditorScript = "\r\n            function loadFieldEditorJS()\r\n            {\r\n                EnsureScript('FieldEditor.js', typeof(Microsoft.SharePoint.Taxonomy.FieldEditor), null);\r\n            }\r\n            ExecuteOrDelayUntilScriptLoaded(loadFieldEditorJS, 'ScriptForWebTaggingUI.js');\r\n            ";

	private const string scriptKey = "taxEditorJavaScript";

	private const string functionSetResetEnabled = "\r\n            var resetEnabled = false;\r\n            function setResetEnabled(value)\r\n            {\r\n                resetEnabled = value;\r\n            }";

	private const string functionResetTextBoxBodyStart = "\r\n            if (resetEnabled)\r\n            {\r\n                var textbox = document.getElementById('";

	private const string functionResetTextBoxBodyEnd = "');\r\n                textbox.value = '';\r\n                Microsoft.SharePoint.Taxonomy.FieldEditor.showReuseTaxTree();\r\n                resetEnabled = false;\r\n            }";

	private const string functionGetFindTermsTextBodyStart = "\r\n            var textbox = document.getElementById('";

	private const string functionGetFindTermsTextBodyEnd = "');\r\n            return textbox.value;";

	private const string functionSetCreateTermSetId = "\r\n            var createTermSetId = 'not yet set';\r\n            function setCreateTermSetId(termSetId)\r\n            {\r\n                createTermSetId = termSetId;\r\n            }";

	private const string functionTunnelToTSMT = "function tunnelToTSMT()\r\n            {\r\n                if (!document.getElementById('";

	private const string functionTunnelToTSMTMiddle = "').disabled)\r\n                {\r\n                var textInput = $get(getCreateTermSetInputTextId());\r\n                if (!textInput || textInput.value == '00000000-0000-0000-0000-000000000000') \r\n                {\r\n                    return false;\r\n                }\r\n                var openLink = confirm('";

	private const string functionTunnelToTSMTMiddle2 = "');\r\n                if (openLink)\r\n                {\r\n                    var forms = document.getElementsByTagName('form');\r\n                    var link = '";

	private const string functionTunnelToTSMTEndDlg = "';\r\n                link += createTermSetId;\r\n                return window.open(link,'','scrollbars=no,menubar=no,height=600,width=800,resizable=yes,toolbar=no,location=no,status=no');\r\n                }\r\n            return openLink;\r\n            }\r\n            return false;\r\n        }";

	private const string functionTunnelToTSMTEnd = "';\r\n                    link += createTermSetId;\r\n                    for (var i=0;i<forms.length;i++)\r\n                    {\r\n                        var index = forms[i].action.indexOf('Source=',0);\r\n                        if (index >= 0)\r\n                        {\r\n                            index += 7;\r\n                            var start = forms[i].action.substring(0, index);\r\n                            var end = forms[i].action.substring(index, forms[i].action.length);\r\n                            var endOfSource = end.indexOf('&',0);\r\n                            if (endOfSource >= 0)\r\n                            {\r\n                                end = end.substring(endOfSource, end.length);\r\n                            }\r\n                            else\r\n                            {\r\n                                end='';\r\n                            }     \r\n                            forms[i].action = start + link + end;\r\n                        }\r\n                        else\r\n                        {\r\n                            forms[i].action = forms[i].action + '&Source=' + link;\r\n                        }\r\n                    }\r\n                }\r\n                return openLink;\r\n            }\r\n            return false;\r\n        }";

	protected CheckBox multipleAllowed;

	protected RadioButton displayTerm;

	protected RadioButton displayPath;

	protected RadioButton reuseTermSet;

	protected RadioButton createTermSet;

	protected RadioButton fillInTrue;

	protected RadioButton fillInFalse;

	protected TaxonomyWebTaggingControl defaultValueControl;

	protected TextBox createTermSetName;

	protected TextBox createTermSetDescription;

	protected TextBox termSetSearchBox;

	protected System.Web.UI.WebControls.Label createTermSetDescriptionLabel;

	protected System.Web.UI.WebControls.Label createTermSetNameLabel;

	protected System.Web.UI.WebControls.Label termSetSearchBoxLabel;

	protected System.Web.UI.WebControls.Label createTermSetWarning;

	protected Literal tunnelToTermStoreLinkText;

	protected TextBox reuseSspId;

	protected TextBox reuseGroupId;

	protected TextBox reuseTermSetId;

	protected TextBox reuseAnchorId;

	protected TextBox reuseAnchorIdPath;

	protected TextBox createSspId;

	protected TextBox createTermSetId;

	protected TextBox createAnchorId;

	protected TextBox createAnchorIdPath;

	protected MenuTemplate termECBMenu;

	protected MenuTemplate termSetECBMenu;

	protected TreeControl reuseTreeControl;

	protected DelegateValidationControl treeControlValidator;

	protected DelegateValidationControl defaultControlValidator;

	private bool allowFillinDefault = true;

	public bool DisplayAsNewSection => true;

	private bool IsNewField
	{
		get
		{
			if (ViewState["isNewField"] == null)
			{
				return false;
			}
			return (bool)ViewState["isNewField"];
		}
		set
		{
			ViewState["isNewField"] = value;
		}
	}

	public void InitializeWithField(SPField field)
	{
		TaxonomyField taxonomyField = field as TaxonomyField;
		if (!Page.IsPostBack)
		{
			IsNewField = taxonomyField == null;
			if (IsNewField)
			{
				PopulateDefaultTaxonomyValues();
			}
			else
			{
				PopulateFromField(taxonomyField);
			}
			multipleAllowed.Attributes["onclick"] = "var cbx = document.getElementById('" + multipleAllowed.ClientID + "');if (cbx != null) ChangeRIAndUniquenessDependingOnMultiVal(cbx.checked);";
		}
	}

	public void OnSaveChange(SPField field, bool isNewField)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("TSMTDataCorruption"));
		}
		if (field is TaxonomyField taxonomyField)
		{
			((SPFieldLookup)taxonomyField).AllowMultipleValues = multipleAllowed.Checked;
			if (isNewField)
			{
				SaveNewProperties(taxonomyField);
			}
			else
			{
				SaveOldProperties(taxonomyField);
			}
			taxonomyField.IsPathRendered = !displayTerm.Checked;
			SPUserEngagement.WriteLog("Taxonomy_FieldChangesSaved", (Dictionary<string, object>)null);
			return;
		}
		throw new ArgumentNullException(Resources.GetString("TaxonomyFieldNull"));
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(Page, "ScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(Page, "SP.Core.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "TreeControl.js", false);
		ScriptLink.RegisterOnDemand(Page, "FieldEditor.js", false);
		treeControlValidator.ValidationCallback = TermSetValidationCallback;
		defaultControlValidator.ValidationCallback = DefaultValueValidationCallback;
		createTermSet.Attributes.Add("onClick", "Microsoft.SharePoint.Taxonomy.FieldEditor.disableReuseSection(true, true);Microsoft.SharePoint.Taxonomy.FieldEditor.disableCreateSection(false, true);");
		reuseTermSet.Attributes.Add("onClick", "Microsoft.SharePoint.Taxonomy.FieldEditor.disableReuseSection(false, true);Microsoft.SharePoint.Taxonomy.FieldEditor.disableCreateSection(true, true);");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "taxEditorJavaScript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "taxEditorJavaScript", GetJavascript());
		}
		defaultValueControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		defaultValueControl.IsMulti = false;
		defaultValueControl.FieldName = Resources.GetString("DefaultValueName");
		defaultValueControl.Language = CultureInfo.CurrentUICulture.LCID;
		if (SPAppRequestContext.Current != null)
		{
			tunnelToTermStoreLinkText.Visible = false;
		}
	}

	private void DefaultValueValidationCallback(DelegateValidationControl validationControl)
	{
		if (!string.IsNullOrEmpty(defaultValueControl.Text))
		{
			if (reuseTermSet.Checked)
			{
				defaultValueControl.SSPList = reuseSspId.Text;
				defaultValueControl.TermSetList = reuseTermSetId.Text;
			}
			else
			{
				defaultValueControl.SSPList = createSspId.Text;
				defaultValueControl.TermSetList = createTermSetId.Text;
			}
			if (multipleAllowed.Checked)
			{
				defaultValueControl.IsMulti = true;
			}
			else
			{
				defaultValueControl.IsMulti = false;
			}
			string reason;
			if (defaultValueControl.SSPList == Guid.Empty.ToString())
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = Resources.GetString("TermSetNotPicked");
			}
			else if (!defaultValueControl.Validate(out reason))
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = reason;
			}
		}
	}

	private void TermSetValidationCallback(DelegateValidationControl validationControl)
	{
		SPFeature val = SPContext.Current.Site.Features[new Guid("73EF14B1-13A9-416b-A9B5-ECECA2B0604C")];
		if (val == null)
		{
			validationControl.IsValid = false;
			validationControl.ErrorMessage = Resources.GetString("ErrorFeatureNotActivated");
		}
		try
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			TermStore termStore = null;
			Guid termSetId;
			if (reuseTermSet.Checked)
			{
				termSetId = new Guid(reuseTermSetId.Text);
				Guid index = new Guid(reuseSspId.Text);
				termStore = taxonomySession.TermStores[index];
			}
			else
			{
				termSetId = new Guid(createTermSetId.Text);
				termStore = taxonomySession.DefaultSiteCollectionTermStore;
			}
			if (termStore != null)
			{
				TermSet termSet = termStore.GetTermSet(termSetId);
				if (termSet == null)
				{
					validationControl.IsValid = false;
					validationControl.ErrorMessage = Resources.GetString("TermSetNotPicked");
				}
				else if (!termSet.IsAvailableForTagging)
				{
					validationControl.IsValid = false;
					validationControl.ErrorMessage = Resources.GetString("TermSetNotAvailable");
				}
			}
			else
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = Resources.GetString("ErrorTermStoreNotFound");
			}
		}
		catch (FormatException)
		{
			validationControl.IsValid = false;
			validationControl.ErrorMessage = Resources.GetString("TermSetNotPicked");
		}
		catch (ArgumentOutOfRangeException)
		{
			validationControl.IsValid = false;
			validationControl.ErrorMessage = Resources.GetString("TermSetNotPicked");
		}
	}

	private void PopulateDefaultTaxonomyValues()
	{
		reuseSspId.Text = Guid.Empty.ToString();
		reuseAnchorId.Text = Guid.Empty.ToString();
		reuseGroupId.Text = Guid.Empty.ToString();
		reuseTermSetId.Text = Guid.Empty.ToString();
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		createSspId.Text = ((taxonomySession.DefaultSiteCollectionTermStore != null) ? taxonomySession.DefaultSiteCollectionTermStore.Id.ToString() : Guid.Empty.ToString());
		createAnchorId.Text = Guid.Empty.ToString();
		createTermSetId.Text = Guid.Empty.ToString();
		reuseAnchorIdPath.Text = string.Empty;
	}

	private void SaveNewProperties(TaxonomyField field)
	{
		field.SaveNewFieldProperty("SspId", Guid.Empty.ToString());
		if (createTermSet.Checked)
		{
			field.SaveNewFieldProperty("SspId", createSspId.Text);
			field.SspId = new Guid(createSspId.Text);
			field.SaveNewFieldProperty("TermSetId", createTermSetId.Text);
			field.TermSetId = new Guid(createTermSetId.Text);
			field.SaveNewFieldProperty("AnchorId", Guid.Empty.ToString());
			field.SaveNewFieldProperty("SspId", createSspId.Text);
		}
		else
		{
			field.SaveNewFieldProperty("SspId", reuseSspId.Text);
			field.SspId = new Guid(reuseSspId.Text);
			field.SaveNewFieldProperty("TermSetId", reuseTermSetId.Text);
			field.TermSetId = new Guid(reuseTermSetId.Text);
			field.SaveNewFieldProperty("AnchorId", reuseAnchorId.Text);
			if (createTermSetId.Text != Guid.Empty.ToString() && createTermSetId.Text != reuseTermSetId.Text)
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(field.Web.Site, field.Web.ID, (field.List == null) ? Guid.Empty : field.List.ID, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore defaultSiteCollectionTermStore = session.DefaultSiteCollectionTermStore;
				if (defaultSiteCollectionTermStore != null)
				{
					TermSet termSet = defaultSiteCollectionTermStore.GetTermSet(new Guid(createTermSetId.Text));
					if (termSet != null && termSet.Owner == ((SPPrincipal)field.Web.CurrentUser).Name && !termSet.Group.IsSystemGroup)
					{
						termSet.Delete();
						defaultSiteCollectionTermStore.CommitAll();
					}
				}
			}
		}
		if (string.IsNullOrEmpty(defaultValueControl.Text))
		{
			((SPField)field).DefaultValue = null;
		}
		else
		{
			SetDefaultValue(field);
		}
		field.SaveNewFieldProperty("UserCreated", createTermSet.Checked.ToString());
		field.SaveNewFieldProperty("Open", fillInTrue.Checked.ToString());
		field.SaveNewFieldProperty("IsPathRendered", displayPath.Checked.ToString());
	}

	private void SaveOldProperties(TaxonomyField field)
	{
		field.SspId = Guid.Empty;
		if (createTermSet.Checked)
		{
			field.SspId = new Guid(createSspId.Text);
			field.TermSetId = new Guid(createTermSetId.Text);
			field.AnchorId = Guid.Empty;
		}
		else
		{
			field.SspId = new Guid(reuseSspId.Text);
			field.TermSetId = new Guid(reuseTermSetId.Text);
			field.AnchorId = new Guid(reuseAnchorId.Text);
			if (createTermSetId.Text != Guid.Empty.ToString() && createTermSetId.Text != reuseTermSetId.Text)
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(field.Web.Site, field.Web.ID, (field.List == null) ? Guid.Empty : field.List.ID, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore defaultSiteCollectionTermStore = session.DefaultSiteCollectionTermStore;
				if (defaultSiteCollectionTermStore != null)
				{
					TermSet termSet = defaultSiteCollectionTermStore.GetTermSet(new Guid(createTermSetId.Text));
					if (termSet != null && termSet.Owner == ((SPPrincipal)field.Web.CurrentUser).Name && !termSet.Group.IsSystemGroup)
					{
						termSet.Delete();
						defaultSiteCollectionTermStore.CommitAll();
					}
				}
			}
		}
		if (string.IsNullOrEmpty(defaultValueControl.Text))
		{
			((SPField)field).DefaultValue = null;
		}
		else
		{
			SetDefaultValue(field);
		}
		field.UserCreated = createTermSet.Checked;
		field.Open = fillInTrue.Checked;
		field.IsPathRendered = displayPath.Checked;
	}

	private void SetDefaultValue(TaxonomyField field)
	{
		if (((SPFieldLookup)field).AllowMultipleValues)
		{
			TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)field);
			taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(defaultValueControl.Text);
			((SPField)field).DefaultValue = ((SPField)field).GetValidatedString((object)taxonomyFieldValueCollection);
		}
		else
		{
			TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)field);
			taxonomyFieldValue.PopulateFromLabelGuidPair(defaultValueControl.Text);
			((SPField)field).DefaultValue = ((SPField)field).GetValidatedString((object)taxonomyFieldValue);
		}
	}

	private void PopulateFromField(TaxonomyField field)
	{
		multipleAllowed.Checked = ((SPFieldLookup)field).AllowMultipleValues;
		createTermSet.Checked = field.UserCreated;
		reuseTermSet.Checked = !createTermSet.Checked;
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		TermStore termStore;
		try
		{
			termStore = taxonomySession.TermStores[field.SspId];
			if (createTermSet.Checked)
			{
				createSspId.Text = termStore.Id.ToString();
			}
			else
			{
				reuseSspId.Text = termStore.Id.ToString();
				createSspId.Text = ((taxonomySession.DefaultSiteCollectionTermStore != null) ? taxonomySession.DefaultSiteCollectionTermStore.Id.ToString() : Guid.Empty.ToString());
			}
			defaultValueControl.SSPList = termStore.Id.ToString();
		}
		catch (ArgumentOutOfRangeException)
		{
			termStore = null;
			reuseTermSetId.Text = Guid.Empty.ToString();
			reuseGroupId.Text = Guid.Empty.ToString();
			reuseSspId.Text = Guid.Empty.ToString();
			createTermSetId.Text = Guid.Empty.ToString();
			createSspId.Text = ((taxonomySession.DefaultSiteCollectionTermStore != null) ? taxonomySession.DefaultSiteCollectionTermStore.Id.ToString() : Guid.Empty.ToString());
			defaultValueControl.GroupId = Guid.Empty;
		}
		if (termStore != null)
		{
			_ = field.TermSetId;
			if (reuseTermSet.Checked)
			{
				reuseTermSetId.Text = field.TermSetId.ToString();
				createTermSetId.Text = Guid.Empty.ToString();
			}
			else
			{
				createTermSetId.Text = field.TermSetId.ToString();
				reuseTermSetId.Text = Guid.Empty.ToString();
			}
			defaultValueControl.TermSetList = field.TermSetId.ToString();
			TermSet termSet = termStore.GetTermSet(field.TermSetId);
			if (termSet != null)
			{
				reuseGroupId.Text = termSet.Group.Id.ToString();
				defaultValueControl.GroupId = termSet.Group.Id;
				allowFillinDefault = !termSet.IsOpenForTermCreation || field.Open;
			}
			else
			{
				reuseTermSetId.Text = Guid.Empty.ToString();
				reuseGroupId.Text = Guid.Empty.ToString();
				reuseSspId.Text = Guid.Empty.ToString();
				createTermSetId.Text = Guid.Empty.ToString();
				createSspId.Text = ((taxonomySession.DefaultSiteCollectionTermStore != null) ? taxonomySession.DefaultSiteCollectionTermStore.Id.ToString() : Guid.Empty.ToString());
				defaultValueControl.GroupId = Guid.Empty;
			}
			_ = field.AnchorId;
			if (reuseTermSet.Checked)
			{
				reuseAnchorId.Text = field.AnchorId.ToString();
				createAnchorId.Text = Guid.Empty.ToString();
			}
			else
			{
				createAnchorId.Text = field.AnchorId.ToString();
				reuseAnchorId.Text = Guid.Empty.ToString();
			}
			if (field.AnchorId != Guid.Empty)
			{
				string empty = string.Empty;
				Term term = termStore.GetTerm(field.TermSetId, field.AnchorId);
				StringBuilder stringBuilder = new StringBuilder();
				while (term != null)
				{
					stringBuilder.Insert(0, term.Id);
					stringBuilder.Insert(0, '|');
					term = term.Parent;
				}
				empty = stringBuilder.ToString();
				if (reuseTermSet.Checked)
				{
					reuseAnchorIdPath.Text = empty;
				}
				else
				{
					createAnchorIdPath.Text = empty;
				}
			}
		}
		if (!string.IsNullOrEmpty(((SPField)field).DefaultValue))
		{
			if (((SPFieldLookup)field).AllowMultipleValues)
			{
				if (((SPField)field).DefaultValueTyped is TaxonomyFieldValueCollection taxonomyFieldValueCollection)
				{
					defaultValueControl.Text = taxonomyFieldValueCollection.ToString();
				}
			}
			else if (((SPField)field).DefaultValueTyped is TaxonomyFieldValue taxonomyFieldValue)
			{
				defaultValueControl.Text = taxonomyFieldValue.ToString();
			}
		}
		fillInTrue.Checked = field.Open;
		fillInFalse.Checked = !fillInTrue.Checked;
		displayPath.Checked = field.IsPathRendered;
		displayTerm.Checked = !displayPath.Checked;
		if (!field.UserCreated)
		{
			reuseTermSet.Enabled = false;
			createTermSet.Enabled = false;
		}
		termSetSearchBox.Enabled = false;
	}

	private string GetJavascript()
	{
		JavascriptBuilder javascriptBuilder = new JavascriptBuilder();
		javascriptBuilder.Append("\r\n            var resetEnabled = false;\r\n            function setResetEnabled(value)\r\n            {\r\n                resetEnabled = value;\r\n            }");
		javascriptBuilder.AppendLine();
		SPFeature val = SPContext.Current.Site.Features[FeatureIds.Taxonomy];
		javascriptBuilder.AppendGetLiteralFunction("getFeatureEnabled", val != null);
		javascriptBuilder.AppendFunctionFragments("resetTextBox", "\r\n            if (resetEnabled)\r\n            {\r\n                var textbox = document.getElementById('", termSetSearchBox.ClientID, "');\r\n                textbox.value = '';\r\n                Microsoft.SharePoint.Taxonomy.FieldEditor.showReuseTaxTree();\r\n                resetEnabled = false;\r\n            }");
		javascriptBuilder.AppendFunctionFragments("getFindText", "\r\n            var textbox = document.getElementById('", termSetSearchBox.ClientID, "');\r\n            return textbox.value;");
		javascriptBuilder.Append("function tunnelToTSMT()\r\n            {\r\n                if (!document.getElementById('");
		javascriptBuilder.Append(createTermSetDescription.ClientID);
		javascriptBuilder.Append("').disabled)\r\n                {\r\n                var textInput = $get(getCreateTermSetInputTextId());\r\n                if (!textInput || textInput.value == '00000000-0000-0000-0000-000000000000') \r\n                {\r\n                    return false;\r\n                }\r\n                var openLink = confirm('");
		javascriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("TunnelToTermStore")));
		javascriptBuilder.Append("');\r\n                if (openLink)\r\n                {\r\n                    var forms = document.getElementsByTagName('form');\r\n                    var link = '");
		Uri uri = new Uri(SPContext.Current.Web.Url);
		string absoluteUri = uri.AbsoluteUri;
		javascriptBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(absoluteUri));
		if (!absoluteUri.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			javascriptBuilder.Append("/");
		}
		javascriptBuilder.Append(CommonUtilities.RelativeLayoutsVersionUrl + "termstoremanager.aspx?SiteUrlAndTermSetId=");
		javascriptBuilder.Append(SPContext.Current.Web.ID.ToString());
		javascriptBuilder.Append("|");
		if (SPContext.Current.List != null)
		{
			javascriptBuilder.Append(SPContext.Current.List.ID.ToString());
		}
		javascriptBuilder.Append("|");
		if (SPRequestParameterUtility.HasParameter(Context.Request, "IsDlg"))
		{
			javascriptBuilder.Append("';\r\n                link += createTermSetId;\r\n                return window.open(link,'','scrollbars=no,menubar=no,height=600,width=800,resizable=yes,toolbar=no,location=no,status=no');\r\n                }\r\n            return openLink;\r\n            }\r\n            return false;\r\n        }");
		}
		else
		{
			javascriptBuilder.Append("';\r\n                    link += createTermSetId;\r\n                    for (var i=0;i<forms.length;i++)\r\n                    {\r\n                        var index = forms[i].action.indexOf('Source=',0);\r\n                        if (index >= 0)\r\n                        {\r\n                            index += 7;\r\n                            var start = forms[i].action.substring(0, index);\r\n                            var end = forms[i].action.substring(index, forms[i].action.length);\r\n                            var endOfSource = end.indexOf('&',0);\r\n                            if (endOfSource >= 0)\r\n                            {\r\n                                end = end.substring(endOfSource, end.length);\r\n                            }\r\n                            else\r\n                            {\r\n                                end='';\r\n                            }     \r\n                            forms[i].action = start + link + end;\r\n                        }\r\n                        else\r\n                        {\r\n                            forms[i].action = forms[i].action + '&Source=' + link;\r\n                        }\r\n                    }\r\n                }\r\n                return openLink;\r\n            }\r\n            return false;\r\n        }");
		}
		javascriptBuilder.AppendLine();
		javascriptBuilder.AppendGetLiteralFunction("getGroupInputTextId", reuseGroupId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetInputTextId", reuseTermSetId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getSspInputTextId", reuseSspId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateSspInputTextId", createSspId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getAnchorInputTextId", reuseAnchorId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getAnchorPathInputTextId", reuseAnchorIdPath.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateTermSetInputTextId", createTermSetId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateAnchorInputTextId", createAnchorId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateAnchorPathInputTextId", createAnchorIdPath.ClientID);
		Uri uri2 = new Uri(SPContext.Current.Site.Url);
		javascriptBuilder.AppendGetEncodedLiteralFunction("getWebServicePath", uri2.AbsoluteUri);
		javascriptBuilder.AppendGetLiteralFunction("getWebId", SPContext.Current.Web.ID);
		javascriptBuilder.AppendGetLiteralFunction("getListId", (SPContext.Current.List != null) ? SPContext.Current.List.ID : Guid.Empty);
		javascriptBuilder.AppendGetLiteralFunction("getTermEcbMenu", ((Control)(object)termECBMenu).ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTSEcbMenu", ((Control)(object)termSetECBMenu).ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetSearchBoxId", termSetSearchBox.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetSearchBoxLabelId", termSetSearchBoxLabel.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateTermSetDescriptionId", createTermSetDescription.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateTermSetWarning", createTermSetWarning.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getCreateTermSetDescriptionLabelId", createTermSetDescriptionLabel.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getDefaultValueId", defaultValueControl.ContainerId);
		javascriptBuilder.AppendGetLiteralFunction("getFillInFalseId", fillInFalse.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getFillInTrueId", fillInTrue.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getAllowMultiId", multipleAllowed.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getIsReuseTermSet", reuseTermSet.Checked);
		javascriptBuilder.Append("\r\n            var createTermSetId = 'not yet set';\r\n            function setCreateTermSetId(termSetId)\r\n            {\r\n                createTermSetId = termSetId;\r\n            }");
		javascriptBuilder.AppendLine();
		javascriptBuilder.AppendGetLiteralFunction("getAllowFillinDefault", allowFillinDefault);
		javascriptBuilder.AppendGetLiteralFunction("getIsNewField", IsNewField);
		javascriptBuilder.AppendGetLiteralFunction("getLCID", CultureInfo.CurrentUICulture.LCID);
		javascriptBuilder.Append("\r\n            function loadFieldEditorJS()\r\n            {\r\n                EnsureScript('FieldEditor.js', typeof(Microsoft.SharePoint.Taxonomy.FieldEditor), null);\r\n            }\r\n            ExecuteOrDelayUntilScriptLoaded(loadFieldEditorJS, 'ScriptForWebTaggingUI.js');\r\n            ");
		javascriptBuilder.AppendLine();
		return javascriptBuilder.ToString();
	}
}
