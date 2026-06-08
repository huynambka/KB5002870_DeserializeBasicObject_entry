using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyItemPicker : UserControl
{
	private const string LoadTaxonomyItemPickerScript = "\r\n            function loadTaxonomyItemPickerScript()\r\n            {\r\n                EnsureScript('TaxonomyItemPickerScript.js', typeof(Microsoft.SharePoint.Taxonomy.TaxonomyItemPickerScript), null);\r\n            }\r\n            ExecuteOrDelayUntilScriptLoaded(loadTaxonomyItemPickerScript, 'ScriptForWebTaggingUI.js');\r\n            ";

	private const string scriptKey = "taxEditorJavaScript";

	private const string functionSetResetEnabled = "\r\n            var resetEnabled = false;\r\n            function setResetEnabled(value)\r\n            {\r\n                resetEnabled = value;\r\n            }";

	private const string functionResetTextBoxBodyStart = "\r\n            if (resetEnabled)\r\n            {\r\n                var textbox = document.getElementById('";

	private const string functionResetTextBoxBodyEnd = "');\r\n                textbox.value = '';\r\n                Microsoft.SharePoint.Taxonomy.TaxonomyItemPickerScript.showReuseTaxTree();\r\n                resetEnabled = false;\r\n            }";

	private const string functionGetFindTermsTextBodyStart = "\r\n            var textbox = document.getElementById('";

	private const string functionGetFindTermsTextBodyEnd = "');\r\n            return textbox.value;";

	protected TextBox termSetSearchBox;

	protected System.Web.UI.WebControls.Label termSetSearchBoxLabel;

	protected HtmlInputHidden taxonomyItemPickerTermStoreId;

	protected HtmlInputHidden taxonomyItemPickerGroupId;

	protected HtmlInputHidden taxonomyItemPickerTermSetId;

	protected HtmlInputHidden taxonomyItemPickerTermPath;

	protected HtmlInputHidden taxonomyItemPickerOptions;

	protected DelegateValidationControl taxonomyItemPickerValidator;

	private Guid termStoreId;

	private Guid termSetId;

	private Guid groupId;

	private Guid termId;

	private bool taxonomyFeatureEnabled;

	[Category("TaxonomyItemPicker")]
	[PersistenceMode(PersistenceMode.Attribute)]
	public Guid TermStoreId
	{
		get
		{
			return termStoreId;
		}
		set
		{
			termStoreId = value;
		}
	}

	[Category("TaxonomyItemPicker")]
	[PersistenceMode(PersistenceMode.Attribute)]
	public Guid TermSetId
	{
		get
		{
			return termSetId;
		}
		set
		{
			termSetId = value;
		}
	}

	[Category("TaxonomyItemPicker")]
	[PersistenceMode(PersistenceMode.Attribute)]
	public Guid GroupId
	{
		get
		{
			return groupId;
		}
		set
		{
			groupId = value;
		}
	}

	[Category("TaxonomyItemPicker")]
	[PersistenceMode(PersistenceMode.Attribute)]
	public Guid TermId
	{
		get
		{
			return termId;
		}
		set
		{
			termId = value;
		}
	}

	[Category("TaxonomyItemPicker")]
	[DefaultValue(true)]
	public bool AllowSelectTermStore { get; set; }

	[Category("TaxonomyItemPicker")]
	[DefaultValue(true)]
	public bool AllowSelectGroup { get; set; }

	[Category("TaxonomyItemPicker")]
	[DefaultValue(true)]
	public bool AllowSelectTermSet { get; set; }

	[Category("TaxonomyItemPicker")]
	[DefaultValue(true)]
	public bool AllowSelectTerm { get; set; }

	[Category("Validation")]
	[DefaultValue(false)]
	public bool RequireAvailableForTagging { get; set; }

	[Category("Validation")]
	[DefaultValue(true)]
	public bool RequireSelection { get; set; }

	public TaxonomyItemPicker()
	{
		AllowSelectTermStore = true;
		AllowSelectGroup = true;
		AllowSelectTermSet = true;
		AllowSelectTerm = true;
		RequireAvailableForTagging = false;
		RequireSelection = true;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		taxonomyFeatureEnabled = SPContext.Current.Site.WebApplication is SPAdministrationWebApplication || SPContext.Current.Site.Features[FeatureIds.Taxonomy] != null;
		if (!taxonomyFeatureEnabled)
		{
			ViewStateMode = ViewStateMode.Disabled;
			taxonomyItemPickerValidator.ErrorMessage = Resources.GetString("ErrorFeatureNotActivated");
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/" + SPUtility.ContextLayoutsFolder + "/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/WebTaggingUI.css"));
		ScriptLink.Register((Control)this, Page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
		ScriptLink.RegisterScriptAfterUI(Page, "ScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(Page, "SP.Core.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "sp.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "TreeControl.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "TaxonomyItemPickerScript.js", false);
		taxonomyItemPickerValidator.ValidationCallback = TermSetValidationCallback;
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "taxEditorJavaScript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "taxEditorJavaScript", GetJavascript());
		}
		if (base.IsPostBack && base.IsViewStateEnabled && taxonomyFeatureEnabled)
		{
			ReadFromHiddenFields();
		}
	}

	public object GetSelectedObject(TaxonomySession taxonomySession)
	{
		CommonUtilities.ConfirmNotNull(taxonomySession, "taxonomySession");
		object obj = ConvertGuidsToTaxonomyObject(taxonomySession, termStoreId, groupId, termSetId, termId);
		if (GetValidationErrorOrNull(obj) != null)
		{
			return null;
		}
		return obj;
	}

	public void SetSelectedObject(object taxonomyObject)
	{
		string validationErrorOrNull = GetValidationErrorOrNull(taxonomyObject);
		if (validationErrorOrNull != null)
		{
			throw new InvalidOperationException(validationErrorOrNull);
		}
		ConvertTaxonomyObjectToGuids(taxonomyObject, out termStoreId, out groupId, out termSetId, out termId);
		WriteToHiddenFields(taxonomyObject);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		object taxonomyObject = ConvertGuidsToTaxonomyObject(taxonomySession, termStoreId, groupId, termSetId, termId);
		WriteToHiddenFields(taxonomyObject);
		base.Render(writer);
	}

	private void TermSetValidationCallback(DelegateValidationControl validationControl)
	{
		if (base.IsViewStateEnabled && taxonomyFeatureEnabled && Visible)
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			object taxonomyObject = ConvertGuidsToTaxonomyObject(taxonomySession, termStoreId, groupId, termSetId, termId);
			string validationErrorOrNull = GetValidationErrorOrNull(taxonomyObject);
			if (validationErrorOrNull != null)
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = validationErrorOrNull;
			}
			else
			{
				ConvertTaxonomyObjectToGuids(taxonomyObject, out termStoreId, out groupId, out termSetId, out termId);
			}
		}
	}

	private void WriteToHiddenFields(object taxonomyObject)
	{
		taxonomyItemPickerTermStoreId.Value = string.Empty;
		taxonomyItemPickerGroupId.Value = string.Empty;
		taxonomyItemPickerTermSetId.Value = string.Empty;
		taxonomyItemPickerTermPath.Value = string.Empty;
		string text = ":";
		if (AllowSelectTermStore)
		{
			text += "AllowSelectTermStore:";
		}
		if (AllowSelectGroup)
		{
			text += "AllowSelectGroup:";
		}
		if (AllowSelectTermSet)
		{
			text += "AllowSelectTermSet:";
		}
		if (AllowSelectTerm)
		{
			text += "AllowSelectTerm:";
		}
		taxonomyItemPickerOptions.Value = text;
		ConvertTaxonomyObjectToGuids(taxonomyObject, out var guid, out var guid2, out var guid3, out var _);
		if (guid != Guid.Empty)
		{
			taxonomyItemPickerTermStoreId.Value = guid.ToString();
		}
		if (guid2 != Guid.Empty)
		{
			taxonomyItemPickerGroupId.Value = guid2.ToString();
		}
		if (guid3 != Guid.Empty)
		{
			taxonomyItemPickerTermSetId.Value = guid3.ToString();
		}
		if (taxonomyObject is Term term)
		{
			taxonomyItemPickerTermPath.Value = GetGuidPathForTerm(term);
		}
	}

	private void ReadFromHiddenFields()
	{
		if (!Guid.TryParse(taxonomyItemPickerTermStoreId.Value, out termStoreId))
		{
			termStoreId = Guid.Empty;
		}
		if (!Guid.TryParse(taxonomyItemPickerTermSetId.Value, out termSetId))
		{
			termSetId = Guid.Empty;
		}
		if (!Guid.TryParse(taxonomyItemPickerGroupId.Value, out groupId))
		{
			groupId = Guid.Empty;
		}
		string text = taxonomyItemPickerTermPath.Value ?? string.Empty;
		string[] source = text.Split('|');
		if (!Guid.TryParse(source.LastOrDefault(), out termId))
		{
			termId = Guid.Empty;
		}
	}

	private string GetValidationErrorOrNull(object taxonomyObject)
	{
		if (RequireSelection && taxonomyObject == null)
		{
			return Resources.GetString("TaxonomyItemPickerNoSelection");
		}
		bool flag = false;
		if (!AllowSelectTermStore)
		{
			flag = taxonomyObject is TermStore;
		}
		if (!AllowSelectGroup)
		{
			flag = taxonomyObject is Group;
		}
		if (!AllowSelectTermSet)
		{
			flag = taxonomyObject is TermSet;
		}
		if (!AllowSelectTerm)
		{
			flag = taxonomyObject is Term;
		}
		if (flag)
		{
			return Resources.GetString("TaxonomyItemPickerDisallowedSelection");
		}
		if (RequireAvailableForTagging)
		{
			if (taxonomyObject is Term term)
			{
				if (!term.IsAvailableForTagging || !term.TermSet.IsAvailableForTagging)
				{
					return Resources.GetString("TaxonomyItemPickerNotAvailableForTagging");
				}
			}
			else if (taxonomyObject is TermSet { IsAvailableForTagging: false })
			{
				return Resources.GetString("TaxonomyItemPickerNotAvailableForTagging");
			}
		}
		return null;
	}

	private static object ConvertGuidsToTaxonomyObject(TaxonomySession taxonomySession, Guid termStoreId, Guid groupId, Guid termSetId, Guid termId)
	{
		object result = null;
		if (termStoreId != Guid.Empty)
		{
			TermStore termStore = taxonomySession.TermStores.FirstOrDefault((TermStore ts) => ts.Id == termStoreId);
			if (termStore != null)
			{
				if (!(termSetId != Guid.Empty))
				{
					result = ((!(groupId != Guid.Empty)) ? ((object)termStore) : ((object)termStore.GetGroup(groupId)));
				}
				else
				{
					TermSet termSet = termStore.GetTermSet(termSetId);
					if (termSet != null)
					{
						result = ((!(termId != Guid.Empty)) ? ((TermSetItem)termSet) : ((TermSetItem)termSet.GetTerm(termId)));
					}
				}
			}
		}
		return result;
	}

	private static void ConvertTaxonomyObjectToGuids(object taxonomyObject, out Guid termStoreId, out Guid groupId, out Guid termSetId, out Guid termId)
	{
		termStoreId = Guid.Empty;
		groupId = Guid.Empty;
		termSetId = Guid.Empty;
		termId = Guid.Empty;
		if (taxonomyObject == null)
		{
			return;
		}
		if (taxonomyObject is TermStore termStore)
		{
			termStoreId = termStore.Id;
			return;
		}
		if (taxonomyObject is Group obj)
		{
			termStoreId = obj.TermStore.Id;
			groupId = obj.Id;
			return;
		}
		if (taxonomyObject is TermSet termSet)
		{
			termStoreId = termSet.TermStore.Id;
			groupId = termSet.Group.Id;
			termSetId = termSet.Id;
			return;
		}
		if (taxonomyObject is Term term)
		{
			termStoreId = term.TermStore.Id;
			groupId = term.TermSet.Group.Id;
			termSetId = term.TermSet.Id;
			termId = term.Id;
			return;
		}
		throw new ArgumentException(Resources.GetString("TaxonomyObjectTypeIsRequired"));
	}

	private static string GetGuidPathForTerm(Term term)
	{
		List<string> list = new List<string>(10);
		for (Term term2 = term; term2 != null; term2 = term2.Parent)
		{
			list.Add(term2.Id.ToString());
		}
		list.Reverse();
		return string.Join("|", list);
	}

	private string GetJavascript()
	{
		JavascriptBuilder javascriptBuilder = new JavascriptBuilder();
		javascriptBuilder.Append("\r\n            var resetEnabled = false;\r\n            function setResetEnabled(value)\r\n            {\r\n                resetEnabled = value;\r\n            }");
		javascriptBuilder.AppendLine();
		javascriptBuilder.AppendGetLiteralFunction("getFeatureEnabled", taxonomyFeatureEnabled);
		javascriptBuilder.AppendFunctionFragments("resetTextBox", "\r\n            if (resetEnabled)\r\n            {\r\n                var textbox = document.getElementById('", termSetSearchBox.ClientID, "');\r\n                textbox.value = '';\r\n                Microsoft.SharePoint.Taxonomy.TaxonomyItemPickerScript.showReuseTaxTree();\r\n                resetEnabled = false;\r\n            }");
		javascriptBuilder.AppendFunctionFragments("getFindText", "\r\n            var textbox = document.getElementById('", termSetSearchBox.ClientID, "');\r\n            return textbox.value;");
		javascriptBuilder.AppendLine();
		javascriptBuilder.AppendGetLiteralFunction("getTermStoreInputTextId", taxonomyItemPickerTermStoreId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetInputTextId", taxonomyItemPickerTermSetId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getGroupInputTextId", taxonomyItemPickerGroupId.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermPathInputTextId", taxonomyItemPickerTermPath.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getOptionsInputTextId", taxonomyItemPickerOptions.ClientID);
		Uri uri = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		javascriptBuilder.AppendGetEncodedLiteralFunction("getWebServicePath", uri.AbsoluteUri);
		javascriptBuilder.AppendGetLiteralFunction("getWebId", SPContext.Current.Web.ID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetSearchBoxId", termSetSearchBox.ClientID);
		javascriptBuilder.AppendGetLiteralFunction("getTermSetSearchBoxLabelId", termSetSearchBoxLabel.ClientID);
		javascriptBuilder.AppendLine();
		javascriptBuilder.AppendGetLiteralFunction("getLCID", CultureInfo.CurrentUICulture.LCID);
		javascriptBuilder.Append("\r\n            function loadTaxonomyItemPickerScript()\r\n            {\r\n                EnsureScript('TaxonomyItemPickerScript.js', typeof(Microsoft.SharePoint.Taxonomy.TaxonomyItemPickerScript), null);\r\n            }\r\n            ExecuteOrDelayUntilScriptLoaded(loadTaxonomyItemPickerScript, 'ScriptForWebTaggingUI.js');\r\n            ");
		javascriptBuilder.AppendLine();
		return javascriptBuilder.ToString();
	}
}
