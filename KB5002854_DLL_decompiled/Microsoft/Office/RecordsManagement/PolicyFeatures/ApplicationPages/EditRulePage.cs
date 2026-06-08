using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Controls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class EditRulePage : LayoutsPageBase
{
	private const char conditionSeparatorChar = '&';

	private const string persistedFieldControlCollection = "editPagePersistedFCCollection";

	private const string persistedFieldControlCTName = "editPagePersistedFCCTName";

	private const string iteratorTemplateName = "PropertyIterator";

	private const int MaxRuleConditions = 6;

	private const string Source = "Source";

	private const string ItemId = "Id";

	private const string TextFieldXml = "<Field Name=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"{1}\" Group=\"_Hidden\" Type=\"Text\" DisplayName=\"{2}\" Required=\"FALSE\" FromBaseType=\"TRUE\" Customization=\"\" ShowInNewForm=\"TRUE\" ShowInEditForm=\"TRUE\" ID=\"{{{3}}}\" />";

	private const string OpTranslationPrefix = "DocumentRoutingRules_OperatorNames_";

	private const string DefaultFolderPartitionName = "%1 - %2";

	protected Literal pageTitle;

	protected Literal pageTitleinTitlePage;

	protected Literal equalsOp;

	protected RadioButton ruleActiveRadioButton;

	protected RadioButton ruleInactiveRadioButton;

	protected RadioButton localTargetRadioButton;

	protected RadioButton externalRouterRadioButton;

	private static readonly Guid DoNotUseCacheInOfficialFileHost = new Guid("1D4ED04F-27D0-4084-AADB-165B25CC43F3");

	protected DropDownList contentTypeGroupList;

	protected DropDownList contentTypeList;

	protected HtmlInputHidden selectedCT;

	protected HtmlInputHidden existingConditions;

	protected HtmlInputHidden processingComplete;

	protected HtmlInputHidden conditionSelections;

	protected HtmlInputHidden compiledAliases;

	protected DropDownList rulePriorityList;

	protected DropDownList contentTypePropertyList;

	protected DropDownList customRouterList;

	protected DropDownList availableColumns;

	protected DropDownList externalRouterList;

	protected HiddenField contentTypeClientLists;

	protected TextBox addContentTypeTextBox;

	protected TextBox conditionXmlTextBox;

	protected TextBox selectTargetTextBox;

	protected TextBox folderNameFormatTextBox;

	protected HtmlGenericControl folderNameFormatValidation;

	protected HtmlGenericControl externalConnectionsDisallowed;

	protected CheckBox createFoldersCheckBox;

	protected CheckBox useAliasesCheckBox;

	protected ListBox contentTypeListBox;

	protected HtmlTableCell conditionControls;

	protected HtmlGenericControl ctSelectValidation;

	protected TextField nameField;

	protected TextField descField;

	protected TextField pathField;

	protected InputFormControl addClauseLabel;

	protected InputFormControl sampleClauseLabel;

	protected RuleFieldIterator conditionControlIterator;

	protected InputFormSection customRouterSection;

	protected PageError pageErrorControl;

	private Hashtable ctHashByGroup;

	private Hashtable ctIdHashByGroup;

	private Hashtable groupIdHash;

	private bool isContentTypeSelected;

	private bool contentTypeHasChanged;

	private string selectedContentTypeName;

	private string strselectedContentTypeId;

	private SPContentType selectedContentType;

	private SPContentType previousContentType;

	private SPFieldCollection fields;

	private string fieldCollectionXml;

	private Hashtable allFields;

	private Hashtable validFields;

	private Hashtable fieldMappings;

	private Hashtable fieldSchemaTable;

	private int listItemId;

	private bool inEditMode;

	private EcmDocumentRouterRule contextRule;

	private bool hasCustomRouters;

	private bool allFieldsValid;

	private SPSimpleItem myFCItem;

	private bool enableCrossSiteRouting;

	private bool showCrossSiteRouting;

	private bool isPageContentType;

	private bool hasPageLib;

	private bool hasPageLibSet;

	private string m_ConditionsString = string.Empty;

	private string FinishUrl
	{
		get
		{
			string text = SPHttpUtility.UrlPathDecode(((Page)this).Request.QueryString["Source"], false);
			if (string.IsNullOrEmpty(text))
			{
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
				text = ecmDocumentRoutingWeb.RoutingRuleList.RootFolder.ServerRelativeUrl;
			}
			return text;
		}
	}

	private SPResourcePath FinishPath
	{
		get
		{
			SPResourcePath val = SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(((Page)this).Request.QueryString["Source"], false));
			if (SPResourcePath.IsNullOrEmpty(val))
			{
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
				val = ecmDocumentRoutingWeb.RoutingRuleList.RootFolder.ServerRelativePath;
			}
			return val;
		}
	}

	private static string PageLibName => PageUtility.GetPagesListName(SPContext.Current.Web);

	private static string PageLibUrl => CommonUtilities.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, PageLibName);

	private static bool ContextWebHasPageLib
	{
		get
		{
			try
			{
				return SPContext.Current.Web.Lists[PageLibName] != null;
			}
			catch (ArgumentException)
			{
				return false;
			}
		}
	}

	private bool HasPageLib
	{
		get
		{
			if (!hasPageLibSet)
			{
				hasPageLib = ContextWebHasPageLib;
				hasPageLibSet = true;
			}
			return hasPageLib;
		}
	}

	private static string PleaseSelectCT => PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_SelectContentType, CultureInfo.CurrentUICulture);

	private bool IsValidContentType
	{
		get
		{
			if (!string.IsNullOrEmpty(selectedContentTypeName))
			{
				return !string.Equals(selectedContentTypeName, PleaseSelectCT);
			}
			return false;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
		if (!ecmDocumentRoutingWeb.IsRoutingEnabled)
		{
			throw new DocumentRoutingFeatureNotActiveException();
		}
		enableCrossSiteRouting = (showCrossSiteRouting = ecmDocumentRoutingWeb.EnableCrossSiteRouting);
		string text = SPHttpUtility.UrlPathDecode(((Page)this).Request.QueryString["Id"], false);
		if (string.IsNullOrEmpty(text))
		{
			SPContext.Current.FormContext.FormMode = (SPControlMode)3;
			inEditMode = false;
		}
		else
		{
			listItemId = int.Parse(text, CultureInfo.InvariantCulture);
			SPContext.Current.FormContext.FormMode = (SPControlMode)2;
			inEditMode = true;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected O, but got Unknown
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected O, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		if (inEditMode)
		{
			string text = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RoutingRuleEditPageEditRule, CultureInfo.CurrentUICulture));
			pageTitle.Text = text;
			pageTitleinTitlePage.Text = text;
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
			SPListItem itemById = ecmDocumentRoutingWeb.RoutingRuleList.GetItemById(listItemId);
			contextRule = new EcmDocumentRouterRule(itemById, forCaching: false);
			RoutableContentType fromString = RoutableContentType.GetFromString(contextRule.ContentTypeString);
			strselectedContentTypeId = fromString.ID;
			SPContentTypeId val = (SPContentTypeId)(string.IsNullOrEmpty(strselectedContentTypeId) ? SPContentTypeId.Empty : new SPContentTypeId(strselectedContentTypeId));
			selectedContentType = ((val != SPContentTypeId.Empty) ? SPContext.Current.Web.AvailableContentTypes[val] : null);
			if (selectedContentType == null)
			{
				inEditMode = false;
			}
			else
			{
				selectedContentTypeName = selectedContentType.Name;
			}
		}
		else
		{
			string text2 = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RoutingRuleEditPageNewRule, CultureInfo.CurrentUICulture));
			pageTitle.Text = text2;
			pageTitleinTitlePage.Text = text2;
		}
		if (((Page)this).IsPostBack)
		{
			RoutableContentType fromString2 = RoutableContentType.GetFromString(((Page)this).Request.Form.Get(contentTypeList.UniqueID));
			selectedContentTypeName = ((fromString2 != null) ? fromString2.LocalizedName : string.Empty);
			strselectedContentTypeId = fromString2.ID;
			SPContentTypeId val2 = (SPContentTypeId)(string.IsNullOrEmpty(strselectedContentTypeId) ? SPContentTypeId.Empty : new SPContentTypeId(strselectedContentTypeId));
			selectedContentType = ((val2 != SPContentTypeId.Empty) ? SPContext.Current.Web.AvailableContentTypes[val2] : null);
		}
		string pleaseSelectCT = PleaseSelectCT;
		isContentTypeSelected = IsValidContentType && selectedContentType != null;
		if (isContentTypeSelected)
		{
			SPContentTypeId id = selectedContentType.Id;
			isPageContentType = ((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page) || ((object)selectedContentType.Id/*cast due to .constrained prefix*/).Equals((object)ContentTypeId.Page);
			contentTypeListBox.Items.Clear();
			fieldSchemaTable = new Hashtable();
			bool isSpo = Utility.IsSpoFarm(((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm);
			StringBuilder stringBuilder = new StringBuilder("<Fields>");
			for (int i = 0; i < 6; i++)
			{
				foreach (SPField item2 in (SPBaseCollection)selectedContentType.Fields)
				{
					SPField val3 = item2;
					bool makeHidden = !EcmDocumentRouterRuleCondition.IsValidFieldForRuleConditions(val3);
					if (!(val3.TypeAsString == "TaxonomyFieldType") && !(val3.TypeAsString == "TaxonomyFieldTypeMulti") && EcmDocumentRouterRuleComparableType.IsAlternativeSupportedFullStringType(val3.Type))
					{
						string value = string.Format(CultureInfo.CurrentUICulture, "<Field Name=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" StaticName=\"{1}\" Group=\"_Hidden\" Type=\"Text\" DisplayName=\"{2}\" Required=\"FALSE\" FromBaseType=\"TRUE\" Customization=\"\" ShowInNewForm=\"TRUE\" ShowInEditForm=\"TRUE\" ID=\"{{{3}}}\" />", UniquifyName(val3.InternalName, i), val3.StaticName, val3.Title, val3.Id.ToString());
						stringBuilder.Append(value);
					}
					else
					{
						stringBuilder.Append(UniquifyFieldSchema(val3.SchemaXml, val3.InternalName, makeHidden, i));
					}
					if (i == 0 && IsValidFieldForAutoFolder(val3, isSpo))
					{
						fieldSchemaTable.Add(val3.Id.ToString(), val3);
						contentTypePropertyList.Items.Add(new ListItem(EscapeDelimiters(val3.Title), val3.Id.ToString()));
					}
				}
			}
			stringBuilder.Append("</Fields>");
			fieldCollectionXml = stringBuilder.ToString();
			fields = new SPFieldCollection(SPContext.Current.Web, fieldCollectionXml);
		}
		ruleActiveRadioButton.Checked = true;
		localTargetRadioButton.Checked = true;
		SPWeb web = SPContext.Current.Web;
		ctHashByGroup = new Hashtable();
		ctIdHashByGroup = new Hashtable();
		contentTypeList.Items.Add(pleaseSelectCT);
		SortedDictionary<string, SPContentType> sortedDictionary = new SortedDictionary<string, SPContentType>();
		foreach (SPContentType item3 in (SPBaseCollection)web.AvailableContentTypes)
		{
			SPContentType val4 = item3;
			if (!sortedDictionary.ContainsKey(val4.Name))
			{
				sortedDictionary.Add(val4.Name, val4);
			}
		}
		foreach (SPContentType value2 in sortedDictionary.Values)
		{
			RoutableContentType routableContentType = new RoutableContentType(value2);
			string text3 = value2.Group;
			if (value2.Hidden || !(text3 != "_Hidden"))
			{
				continue;
			}
			SPContentTypeId id2 = value2.Id;
			if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.Document))
			{
				SPContentTypeId id3 = value2.Id;
				if (!((SPContentTypeId)(ref id3)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					continue;
				}
			}
			if (!ctHashByGroup.ContainsKey(text3))
			{
				ctHashByGroup.Add(text3, value2.Name);
				ctIdHashByGroup.Add(text3, routableContentType.ToString());
			}
			else
			{
				UpdateHashtableWithNewContentTypeProperty(text3, value2.Name, ref ctHashByGroup);
				UpdateHashtableWithNewContentTypeProperty(text3, routableContentType.ToString(), ref ctIdHashByGroup);
			}
			contentTypeList.Items.Add(new ListItem(value2.Name, routableContentType.ToString()));
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		int count = ctHashByGroup.Keys.Count;
		stringBuilder2.Append("var ctArrayKeys = new Array(" + count.ToString(CultureInfo.InvariantCulture) + ");\n");
		stringBuilder2.Append("var ctArrayValues = new Array(" + count.ToString(CultureInfo.InvariantCulture) + ");\n");
		stringBuilder2.Append("var ctIdArrayValues = new Array(" + count.ToString(CultureInfo.InvariantCulture) + ");\n");
		groupIdHash = new Hashtable();
		int num = 0;
		SortedDictionary<string, string> sortedDictionary2 = new SortedDictionary<string, string>();
		foreach (string key in ctHashByGroup.Keys)
		{
			sortedDictionary2.Add(key, key);
		}
		foreach (string key2 in sortedDictionary2.Keys)
		{
			string text5 = key2.ToString();
			stringBuilder2.Append("ctArrayKeys[" + SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)) + "] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "';\n");
			groupIdHash.Add(text5, num.ToString(CultureInfo.InvariantCulture));
			object obj = ctHashByGroup[key2];
			string text6 = ((obj != null) ? obj.ToString() : string.Empty);
			stringBuilder2.Append("ctArrayValues[" + SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)) + "] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "';\n");
			object obj2 = ctIdHashByGroup[key2];
			string text7 = ((obj2 != null) ? obj2.ToString() : string.Empty);
			stringBuilder2.Append("ctIdArrayValues[" + SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)) + "] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text7) + "';\n");
			ListItem item = new ListItem(text5, num.ToString(CultureInfo.InvariantCulture));
			contentTypeGroupList.Items.Add(item);
			num++;
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctGroupTypeArray", stringBuilder2.ToString());
		if (!((Page)this).IsPostBack)
		{
			PopulatePriorityDropDown();
			folderNameFormatTextBox.Text = "%1 - %2";
			PopulateCustomRouterDropDown();
			if (!hasCustomRouters)
			{
				((Control)(object)customRouterSection).Visible = false;
			}
			if (enableCrossSiteRouting)
			{
				PopulateExternalRouterDropDown();
			}
			if (inEditMode)
			{
				rulePriorityList.SelectedValue = contextRule.Priority;
				DocumentRouterAutoFolderSettings autoFolderSettings = contextRule.AutoFolderSettings;
				if (autoFolderSettings != null && autoFolderSettings.AutoFolderPropertyId != Guid.Empty)
				{
					ListItem listItem = contentTypePropertyList.Items.FindByValue(autoFolderSettings.AutoFolderPropertyId.ToString());
					if (listItem != null)
					{
						createFoldersCheckBox.Checked = autoFolderSettings.Enabled;
						if (!string.IsNullOrEmpty(autoFolderSettings.AutoFolderFolderNameFormat))
						{
							folderNameFormatTextBox.Text = autoFolderSettings.AutoFolderFolderNameFormat;
						}
						contentTypePropertyList.SelectedValue = listItem.Value;
					}
				}
				folderNameFormatValidation.InnerText = string.Empty;
				if (!string.IsNullOrEmpty(contextRule.CustomRouter))
				{
					customRouterList.SelectedValue = contextRule.CustomRouter;
					string[] array = contextRule.CustomRouter.Split('|');
					if (array.Length > 1)
					{
						customRouterList.SelectedValue = array[0];
					}
				}
				if (contextRule.RouteToExternalLocation)
				{
					externalRouterList.SelectedValue = contextRule.TargetPath;
				}
				if (selectedContentType != null)
				{
					contentTypeGroupList.SelectedValue = groupIdHash[selectedContentType.Group].ToString();
				}
				string text8 = ctHashByGroup[selectedContentType.Group].ToString();
				string[] array2 = text8.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] == selectedContentTypeName)
					{
						selectedCT.Value = (j + 1).ToString(CultureInfo.InvariantCulture);
					}
				}
				ruleActiveRadioButton.Checked = contextRule.Enabled;
				ruleInactiveRadioButton.Checked = !contextRule.Enabled;
				if (enableCrossSiteRouting)
				{
					localTargetRadioButton.Checked = !contextRule.RouteToExternalLocation;
					externalRouterRadioButton.Checked = contextRule.RouteToExternalLocation;
				}
			}
		}
		SPPageContentManager.RegisterOnSubmitStatement(((Control)(object)this).Page, typeof(EditRulePage), "postbackPrep", "CompileAliases();prepForPostback();");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private static bool IsValidFieldForAutoFolder(SPField field, bool isSpo)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (field.Hidden)
		{
			return false;
		}
		if (!field.Required && (int)field.Type != 8)
		{
			return false;
		}
		if (field.Id.Equals(SPBuiltInFieldId.FileLeafRef))
		{
			return false;
		}
		if (isSpo && field is SPFieldUser)
		{
			return false;
		}
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val != null && val.AllowMultipleValues)
		{
			return false;
		}
		return true;
	}

	private static void UpdateHashtableWithNewContentTypeProperty(string groupName, string property, ref Hashtable tableToUpdate)
	{
		object obj = tableToUpdate[groupName];
		string text = ((obj != null) ? obj.ToString() : string.Empty);
		tableToUpdate.Remove(groupName);
		tableToUpdate.Add(groupName, text + EcmDocumentRouterRule.ContentTypeNameSeparator + property);
	}

	private void PopulateAliases(string aliasList, bool skipFirstAlias)
	{
		string[] array = aliasList.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (skipFirstAlias)
			{
				skipFirstAlias = false;
			}
			else if (!string.IsNullOrEmpty(text) && text != selectedContentTypeName)
			{
				SPContentType val = SPContext.Current.Web.AvailableContentTypes[text];
				if (val == null || DocumentSet.GetDocSetContentTypeFromShadow(SPContext.Current.Web, val) == null)
				{
					contentTypeListBox.Items.Add(text);
				}
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		equalsOp.Text = SPHttpUtility.HtmlEncode(TranslateOpNameToLocalizedResource(SupportedOperators.IsEqual.ToString()));
		processingComplete.Value = bool.FalseString;
		if (isContentTypeSelected)
		{
			ctSelectValidation.InnerText = string.Empty;
			((Control)(object)addClauseLabel).Visible = true;
			((Control)(object)sampleClauseLabel).Visible = false;
		}
		else
		{
			((Control)(object)addClauseLabel).Visible = false;
			((Control)(object)sampleClauseLabel).Visible = true;
		}
		((LayoutsPageBase)this).OnLoad(e);
		showCrossSiteRouting &= externalRouterList.Items != null && externalRouterList.Items.Count > 0;
		createFoldersCheckBox.Enabled = contentTypePropertyList.Items.Count > 0;
		hasCustomRouters = customRouterList.Items.Count > 1;
	}

	protected override void CreateChildControls()
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		if (!isContentTypeSelected)
		{
			return;
		}
		if (((Control)(object)this).Page.IsPostBack && ((Control)(object)this).ViewState != null)
		{
			object obj = ((Control)(object)this).ViewState["editPagePersistedFCCTName"];
			if (obj != null)
			{
				string text = obj.ToString();
				if (!string.IsNullOrEmpty(text) && text != strselectedContentTypeId)
				{
					object obj2 = ((Control)(object)this).ViewState["editPagePersistedFCCollection"];
					if (obj2 != null)
					{
						contentTypeHasChanged = true;
						previousContentType = SPContext.Current.Web.AvailableContentTypes[new SPContentTypeId(text)];
						string text2 = obj2.ToString();
						SPFieldCollection val = new SPFieldCollection(SPContext.Current.Web, text2);
						object[] array = new object[((SPBaseCollection)val).Count];
						SPSimpleItem val2 = new SPSimpleItem(val, array);
						SPContext context = SPContext.GetContext(HttpContext.Current, (SPItem)(object)val2, SPContext.Current.Web);
						RuleFieldIterator ruleFieldIterator = new RuleFieldIterator();
						context.FormContext.FormMode = (SPControlMode)2;
						((Control)(object)ruleFieldIterator).ID = ((object)previousContentType.Id/*cast due to .constrained prefix*/).ToString();
						((FormComponent)ruleFieldIterator).ItemContext = context;
						((FormComponent)ruleFieldIterator).ControlMode = (SPControlMode)2;
						((TemplateBasedControl)ruleFieldIterator).TemplateName = "PropertyIterator";
						((Control)(object)ruleFieldIterator).Visible = false;
						conditionControls.Controls.Add((Control)(object)ruleFieldIterator);
					}
				}
			}
		}
		object[] array2 = new object[((SPBaseCollection)fields).Count];
		myFCItem = new SPSimpleItem(fields, array2);
		SPContext context2 = SPContext.GetContext(HttpContext.Current, (SPItem)(object)myFCItem, SPContext.Current.Web);
		RuleFieldIterator ruleFieldIterator2 = new RuleFieldIterator();
		context2.FormContext.FormMode = (SPControlMode)2;
		((Control)(object)ruleFieldIterator2).ID = ((object)selectedContentType.Id/*cast due to .constrained prefix*/).ToString();
		((FormComponent)ruleFieldIterator2).ItemContext = context2;
		((FormComponent)ruleFieldIterator2).ControlMode = (SPControlMode)2;
		((TemplateBasedControl)ruleFieldIterator2).TemplateName = "PropertyIterator";
		validFields = ruleFieldIterator2.ControlFields;
		allFields = ruleFieldIterator2.AllFields;
		fieldMappings = ruleFieldIterator2.FieldMappings;
		if (!((Page)this).IsPostBack && inEditMode)
		{
			existingConditions.Value = GenerateClientConditionsFromRuleConditions(contextRule.Conditions, init: true);
		}
		conditionControls.Controls.Add((Control)(object)ruleFieldIterator2);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		externalRouterList.Visible = showCrossSiteRouting;
		localTargetRadioButton.Visible = showCrossSiteRouting;
		externalRouterRadioButton.Visible = showCrossSiteRouting;
		externalConnectionsDisallowed.InnerText = ((showCrossSiteRouting && isPageContentType) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "editrule_disabledpageroutewarning")) : string.Empty);
		externalRouterRadioButton.Enabled = !isPageContentType;
		if (((Control)(object)this).Page.IsPostBack && ((Control)(object)this).ViewState != null && previousContentType != null)
		{
			conditionControls.Controls.Remove(conditionControls.FindControl(((object)previousContentType.Id/*cast due to .constrained prefix*/).ToString()));
		}
		((Control)(object)this).ViewState["editPagePersistedFCCollection"] = fieldCollectionXml;
		((Control)(object)this).ViewState["editPagePersistedFCCTName"] = strselectedContentTypeId;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		if (selectedContentType != null)
		{
			SPFieldCollection val = selectedContentType.Fields;
			int count = ((SPBaseCollection)val).Count;
			stringBuilder.Append("var availableOps = new Array(" + SPHttpUtility.EcmaScriptStringLiteralEncode(count.ToString(CultureInfo.InvariantCulture)) + ");\n");
			stringBuilder2.Append("var availableOpsLoc = new Array(" + SPHttpUtility.EcmaScriptStringLiteralEncode(count.ToString(CultureInfo.InvariantCulture)) + ");\n");
			int num = 0;
			availableColumns.Items.Clear();
			contentTypeListBox.Items.Clear();
			contentTypeListBox.Items.Insert(0, new ListItem(selectedContentTypeName));
			if (((Control)(object)this).Page.IsPostBack)
			{
				if (!string.IsNullOrEmpty(compiledAliases.Value))
				{
					PopulateAliases(compiledAliases.Value, contentTypeHasChanged);
				}
				useAliasesCheckBox.Checked = !string.IsNullOrEmpty(compiledAliases.Value) && string.Compare(selectedContentTypeName, compiledAliases.Value, StringComparison.OrdinalIgnoreCase) != 0;
			}
			else
			{
				string aliases = contextRule.Aliases;
				if (!string.IsNullOrEmpty(aliases))
				{
					PopulateAliases(aliases, skipFirstAlias: false);
				}
				useAliasesCheckBox.Checked = !string.IsNullOrEmpty(aliases);
			}
			foreach (SPField item2 in (SPBaseCollection)val)
			{
				SPField val2 = item2;
				RoutableField routableField = new RoutableField(val2);
				if (validFields[routableField.Guid].ToString() != "Excluded")
				{
					ListItem item = new ListItem(val2.Title, EscapeDelimiters(routableField.ToString()));
					availableColumns.Items.Add(item);
					EcmDocumentRouterRuleComparableType comparableTypeForFieldType = EcmDocumentRouterRuleEvaluator.GetComparableTypeForFieldType(val2.Type, val2.TypeAsString, SPContext.Current.Site, null, Guid.Empty);
					StringBuilder stringBuilder3 = new StringBuilder();
					StringBuilder stringBuilder4 = new StringBuilder();
					string[] sortedOperators = comparableTypeForFieldType.GetSortedOperators();
					foreach (string text in sortedOperators)
					{
						string text2 = ((stringBuilder3.Length <= 0) ? text : (EcmDocumentRouterRule.ContentTypeNameSeparator + text));
						string text3 = TranslateOpNameToLocalizedResource(text);
						string text4 = ((stringBuilder3.Length <= 0) ? text3 : (EcmDocumentRouterRule.ContentTypeNameSeparator + text3));
						stringBuilder3.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
						stringBuilder4.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text4));
					}
					stringBuilder.Append("availableOps[" + SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)) + "] = '" + stringBuilder3.ToString() + "';\n");
					stringBuilder2.Append("availableOpsLoc[" + SPHttpUtility.EcmaScriptStringLiteralEncode(num.ToString(CultureInfo.InvariantCulture)) + "] = '" + stringBuilder4.ToString() + "';\n");
					num++;
				}
			}
			if (((Page)this).IsPostBack)
			{
				if (!contentTypeHasChanged && IsValidContentType)
				{
					EcmDocumentRouterRule ecmDocumentRouterRule = new EcmDocumentRouterRule(SPContext.Current.Web);
					RoutableContentType routableContentType = new RoutableContentType(selectedContentType);
					ecmDocumentRouterRule.ContentTypeString = routableContentType.ToString();
					string text5 = GenerateConditionsFromPostback();
					ecmDocumentRouterRule.ConditionsString = (IsBlankConditionSet(text5) ? GenerateOneBlankCondition() : text5);
					existingConditions.Value = GenerateClientConditionsFromRuleConditions(ecmDocumentRouterRule.Conditions, init: false);
				}
				else if (contentTypeHasChanged)
				{
					EcmDocumentRouterRule ecmDocumentRouterRule2 = new EcmDocumentRouterRule(SPContext.Current.Web);
					RoutableContentType routableContentType2 = new RoutableContentType(selectedContentType);
					ecmDocumentRouterRule2.ContentTypeString = routableContentType2.ToString();
					ecmDocumentRouterRule2.ConditionsString = GenerateOneBlankCondition();
					existingConditions.Value = GenerateClientConditionsFromRuleConditions(ecmDocumentRouterRule2.Conditions, init: false);
				}
				if (string.IsNullOrEmpty(((BaseTextField)pathField).Text) && HasPageLib)
				{
					SPContentTypeId id = selectedContentType.Id;
					if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.Page))
					{
						((BaseFieldControl)pathField).Value = PageLibUrl;
					}
				}
			}
			else if (inEditMode)
			{
				existingConditions.Value = GenerateClientConditionsFromRuleConditions(contextRule.Conditions, init: false);
			}
		}
		else
		{
			existingConditions.Value = string.Empty;
			useAliasesCheckBox.Checked = false;
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "selectedOpsArray", stringBuilder.ToString());
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "selectedOpsLocArray", stringBuilder2.ToString());
		contentTypeGroupList.Attributes["onchange"] = "updateListedContentTypes(this, '" + contentTypeList.ClientID + "')";
		contentTypeList.Attributes["onchange"] = "updatePageForSelectedContentType(this)";
		contentTypeListBox.Attributes["onchange"] = "UpdateRemoveButton(this)";
		availableColumns.Attributes["onchange"] = "UpdateOperatorsAndFieldControl(this)";
		createFoldersCheckBox.Attributes.Add("onclick", "AutoCreateFoldersOnClick(this)");
		useAliasesCheckBox.Attributes.Add("onclick", "UpdateAliases(this)");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "escapeDelimiters", "function EscapeDelimiters(val){return val.replace(/\\//g, \"_x002F_\").replace(/\\&/g, \"_x0026_\");}\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "prcid", "var prcid = '" + processingComplete.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "exitPage", "if (document.getElementById(prcid).value == '" + bool.TrueString + "') {window.frameElement.commitPopup();}\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "maxRuleLimit", "var MAX_CLAUSE_LIMIT = " + 6.ToString(CultureInfo.InvariantCulture) + ";var selectedColumns = new Array(MAX_CLAUSE_LIMIT);var fieldControls = new Array(MAX_CLAUSE_LIMIT);var clausePostbackValues = new Array(MAX_CLAUSE_LIMIT);var currentActiveClauses = 0;var clauseIds = new Array(MAX_CLAUSE_LIMIT);for(i=0;i<clauseIds.length;i++){clauseIds[i] = unusedClauseStr;}");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "postToPage", "function PostToPage() {" + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(contentTypeList, string.Empty) + "}");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "rulePriority", "var rpdid = '" + rulePriorityList.ClientID + "';\n");
		TextBox textBox = (TextBox)((Control)(object)((TemplateBasedControl)pathField).TemplateContainer).FindControl("TextField");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ttbid", "var ttbid = '" + textBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctpid", "var ctpid = '" + contentTypePropertyList.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "fnfid", "var fnfid = '" + folderNameFormatTextBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "crlid", "var crlid = '" + customRouterList.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "excid", "var excid = '" + existingConditions.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctlid", "var ctlid = '" + contentTypeList.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctgid", "var ctgid = '" + contentTypeGroupList.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "irbid", "var irbid = '" + ruleInactiveRadioButton.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "erbid", "var erbid = '" + externalRouterRadioButton.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "acfid", "var acfid = '" + createFoldersCheckBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "uacid", "var uacid = '" + useAliasesCheckBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "hcaid", "var hcaid = '" + compiledAliases.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "actid", "var actid = '" + addContentTypeTextBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "acbid", "var acbid = '" + availableColumns.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctbid", "var ctbid = '" + contentTypeListBox.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "sctid", "var sctid = '" + selectedCT.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "exrid", "var exrid = '" + externalRouterList.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "currUrl", "var currUrl = '" + SPEncode.ScriptEncode(SPContext.Current.Web.Url) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "currAnchor", "var currAnchor = '" + SmtUtilities.SerializedWebId(SPContext.Current.Web) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "currCT", "var currCT = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(selectedContentTypeName)) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctSelectionInit", "ctStorage = document.getElementById(sctid);ctSelectBox = document.getElementById(ctlid);ctgSelectBox = document.getElementById(ctgid);activeClauseTable = document.getElementById('activeClauses');clauseSelectorTemplate = document.getElementById('clonableSelector');availableColumnBox = document.getElementById('" + availableColumns.ClientID + "');condControlTable = document.getElementById('conditionControlTable');selectedConditions = document.getElementById('" + conditionSelections.ClientID + "');\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "ctGroupTypeInit", "updateListedContentTypes(document.getElementById('" + contentTypeGroupList.ClientID + "'), '" + contentTypeList.ClientID + "');\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "autoFolderingInit", "AutoCreateFoldersOnClick(document.getElementById(acfid));\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "persistedSelectedCT", "ctStoragePersistedValue = ctStorage.value;\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "selectedCTInit", "RestoreSelectedContentType();\n");
		if (contextRule != null && contextRule.RouteToExternalLocation)
		{
			textBox.Text = string.Empty;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(EditRulePage), "restoreExtCond", "RestoreExistingConditions();\n");
		((Control)(object)this).Page.ClientScript.RegisterForEventValidation(contentTypeList.ClientID, "Routing Rule");
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private static string TranslateOpNameToLocalizedResource(string opName)
	{
		return PolicyResourceManager.GetString("DocumentRoutingRules_OperatorNames_" + opName, CultureInfo.CurrentUICulture);
	}

	protected void ButtonOkUpdateRule_Click(object sender, EventArgs e)
	{
		//IL_046d: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		allFieldsValid = true;
		try
		{
			RoutableContentType routableContentType = null;
			string contentTypeString = string.Empty;
			if (!IsValidContentType)
			{
				allFieldsValid = false;
				ctSelectValidation.InnerText = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_SelectAContentType, CultureInfo.CurrentUICulture);
			}
			else
			{
				ctSelectValidation.InnerText = string.Empty;
				routableContentType = new RoutableContentType(selectedContentType);
				contentTypeString = routableContentType.ToString();
			}
			SPWeb web = SPContext.Current.Web;
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(web);
			EcmDocumentRouterRule ecmDocumentRouterRule = new EcmDocumentRouterRule(web);
			ULS.SendTraceTag(2004449897u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Attempting to Update rule '{0}' from UI", ecmDocumentRouterRule.Name);
			if (routableContentType != null)
			{
				ecmDocumentRouterRule.ContentTypeString = contentTypeString;
				ecmDocumentRouterRule.ConditionsString = GenerateConditionsFromPostback();
				ecmDocumentRouterRule.Priority = rulePriorityList.SelectedValue;
				SPContentTypeId id = routableContentType.GetMatchingContentTypeFromWeb(web).Id;
				bool flag = ((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet);
				if (useAliasesCheckBox.Checked || flag)
				{
					ecmDocumentRouterRule.Aliases = compiledAliases.Value;
				}
				else
				{
					ecmDocumentRouterRule.Aliases = string.Empty;
				}
				ecmDocumentRouterRule.Enabled = ruleActiveRadioButton.Checked;
				ecmDocumentRouterRule.CustomRouter = (hasCustomRouters ? customRouterList.SelectedValue : string.Empty);
			}
			if (string.IsNullOrEmpty(((BaseFieldControl)nameField).Value as string))
			{
				allFieldsValid = false;
			}
			ecmDocumentRouterRule.Name = ((BaseFieldControl)nameField).Value as string;
			if (ecmDocumentRouterRule.RouteToExternalLocation = showCrossSiteRouting && externalRouterRadioButton.Checked)
			{
				ecmDocumentRouterRule.TargetPath = externalRouterList.SelectedValue;
			}
			else
			{
				string text = ((BaseTextField)pathField).Text;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						ecmDocumentRouterRule.SetTargetPathCore(text, out var selectedLibrary);
						if (selectedLibrary != null)
						{
							if (IsValidContentType && selectedLibrary.ContentTypes[selectedContentTypeName] == null)
							{
								allFieldsValid = false;
								((BaseFieldControl)pathField).IsValid = false;
								((BaseFieldControl)pathField).ErrorMessage = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_SelectedLibraryMissingCT, CultureInfo.CurrentUICulture);
							}
						}
						else if (((BaseFieldControl)pathField).IsValid)
						{
							allFieldsValid = false;
							((BaseFieldControl)pathField).IsValid = false;
							((BaseFieldControl)pathField).ErrorMessage = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_NoLibrarySelected, CultureInfo.CurrentUICulture);
						}
					}
					catch (SPException)
					{
						allFieldsValid = false;
						((BaseFieldControl)pathField).IsValid = false;
						((BaseFieldControl)pathField).ErrorMessage = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_NoLibrarySelected, CultureInfo.CurrentUICulture);
					}
					catch (DirectoryNotFoundException)
					{
						allFieldsValid = false;
						((BaseFieldControl)pathField).IsValid = false;
						((BaseFieldControl)pathField).ErrorMessage = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_NoLibrarySelected, CultureInfo.CurrentUICulture);
					}
				}
				else
				{
					allFieldsValid = false;
					((BaseFieldControl)pathField).IsValid = false;
					((BaseFieldControl)pathField).ErrorMessage = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_TargetLibraryBlank, CultureInfo.CurrentUICulture);
				}
				DocumentRouterAutoFolderSettings autoFolderSettings = ecmDocumentRouterRule.AutoFolderSettings;
				if (autoFolderSettings == null)
				{
					throw new InvalidOperationException();
				}
				folderNameFormatValidation.InnerText = string.Empty;
				if (createFoldersCheckBox.Enabled && createFoldersCheckBox.Checked)
				{
					ListItem selectedItem = contentTypePropertyList.SelectedItem;
					string text2 = selectedItem.Text;
					string value = selectedItem.Value;
					string text3 = folderNameFormatTextBox.Text.Trim();
					string text4 = validateFolderName(text3);
					if (!string.IsNullOrEmpty(text4))
					{
						allFieldsValid = false;
						folderNameFormatValidation.InnerText = text4;
					}
					else
					{
						SPField val = (SPField)fieldSchemaTable[value];
						if (val != null)
						{
							autoFolderSettings.Enabled = true;
							autoFolderSettings.AutoFolderPropertyName = text2;
							autoFolderSettings.AutoFolderPropertyInternalName = val.InternalName;
							autoFolderSettings.AutoFolderPropertyId = val.Id;
							autoFolderSettings.AutoFolderFolderNameFormat = text3;
							autoFolderSettings.AutoFolderPropertyTypeAsString = val.TypeAsString;
							if (val.TypeAsString == "TaxonomyFieldType" || val.TypeAsString == "TaxonomyFieldTypeMulti")
							{
								TaxonomyField taxonomyField = (TaxonomyField)(object)val;
								if (taxonomyField != null)
								{
									autoFolderSettings.TaxTermStoreId = taxonomyField.SspId;
								}
							}
						}
					}
				}
				else
				{
					autoFolderSettings.Enabled = false;
				}
			}
			if (!allFieldsValid)
			{
				return;
			}
			try
			{
				ecmDocumentRoutingWeb.UpdateRule(ecmDocumentRouterRule, SPContext.Current.ListItem);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(2004509028u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Attempting to Update rule '{0}' from UI failed due to a list item save failure. Message:{1}, Stack Trace:{2} ", ecmDocumentRouterRule.Name, ((Exception)(object)ex4).Message, ((Exception)(object)ex4).StackTrace);
				pageErrorControl.ErrorText = ((Exception)(object)ex4).Message;
				pageErrorControl.Visible = true;
				return;
			}
			ULS.SendTraceTag(1903588456u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Attempt to update rule '{0}' from UI was successful", ecmDocumentRouterRule.Name);
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1630893430u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: Attempt to update rule from UI failed because of an unexpected exception. Exception: {0}, Message: {1}, Stack Trace: {2}", ex5.GetType().ToString(), ex5.Message, ex5.StackTrace);
			pageErrorControl.ErrorText = ex5.Message;
			pageErrorControl.Visible = true;
			return;
		}
		if (SPContext.Current.Web.UIVersion == 3 || !SPContext.Current.IsPopUI)
		{
			SPUtility.Redirect(FinishPath, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		else
		{
			processingComplete.Value = bool.TrueString;
		}
	}

	private string validateFolderName(string autoFolderNameFormat)
	{
		if (!createFoldersCheckBox.Checked)
		{
			return string.Empty;
		}
		string result = string.Empty;
		if (string.IsNullOrEmpty(autoFolderNameFormat))
		{
			result = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_FolderFormatBlank, CultureInfo.CurrentUICulture);
		}
		else
		{
			string folderName = autoFolderNameFormat.Replace("%1", "VALID").Replace("%2", "VALID");
			if (!Utility.IsValidFolderName(folderName, allowPoundPercent: false))
			{
				result = Utility.GetSharePointResourceString("InvalidFileOrFolderName", autoFolderNameFormat);
			}
		}
		return result;
	}

	private BaseFieldControl GetBaseFieldControlForCondition(int clauseNum, int fcIndexWithinClause)
	{
		Control control = conditionControls.Controls[0].Controls[clauseNum * availableColumns.Items.Count + fcIndexWithinClause].Controls[3];
		return (BaseFieldControl)(object)((control is BaseFieldControl) ? control : null);
	}

	private SPField GetFieldForCondition(int clauseNum, int fcIndexWithinClause)
	{
		int result = -1;
		SPField result2 = null;
		if (int.TryParse(fieldMappings[fcIndexWithinClause.ToString(CultureInfo.InvariantCulture)].ToString(), out result) && result >= 0)
		{
			result2 = ((SPItem)myFCItem).Fields[clauseNum * allFields.Count + result];
		}
		return result2;
	}

	private string GenerateClientConditionsFromRuleConditions(EcmDocumentRouterRuleConditionCollection conditions, bool init)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		if (conditions != null)
		{
			int count = conditions.Count;
			for (int i = 0; i < count; i++)
			{
				EcmDocumentRouterRuleCondition ecmDocumentRouterRuleCondition = conditions[i];
				RoutableField fromString = RoutableField.GetFromString(ecmDocumentRouterRuleCondition.ColumnName);
				string text = validFields[fromString.Guid].ToString();
				string s = allFields[fromString.Guid].ToString();
				if (!(text != "Excluded"))
				{
					continue;
				}
				int num = int.Parse(s, CultureInfo.InvariantCulture);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('&');
				}
				stringBuilder.Append(EscapeDelimiters(ecmDocumentRouterRuleCondition.ColumnName) + EcmDocumentRouterRule.ContentTypeNameSeparator + ecmDocumentRouterRuleCondition.Operator);
				SPField val = selectedContentType.Fields[new Guid(fromString.Guid)];
				if (string.Compare(val.Title, fromString.Title, StringComparison.OrdinalIgnoreCase) != 0)
				{
					stringBuilder.Remove(0, stringBuilder.Length);
					fromString = new RoutableField(val);
					stringBuilder.Append(EscapeDelimiters(fromString.ToString()) + EcmDocumentRouterRule.ContentTypeNameSeparator + ecmDocumentRouterRuleCondition.Operator);
				}
				try
				{
					object obj = PrepValueForFieldControl(ecmDocumentRouterRuleCondition.MatchValue.ToString(), val.Type, val);
					((SPItem)myFCItem)[i * allFields.Count + num] = obj;
					if (!init)
					{
						int fcIndexWithinClause = int.Parse(text, CultureInfo.InvariantCulture);
						BaseFieldControl baseFieldControlForCondition = GetBaseFieldControlForCondition(i, fcIndexWithinClause);
						baseFieldControlForCondition.Value = obj;
					}
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(1647928697u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Couldn't set the value on a field in the Edit Rule page.  This probably occurred because a field type has changed.  Field Name: {0}, Field ID: {1}, Field Type: {2}, Value:{3}, Message:{4}, Stack Trace: {5}", val.Title, val.Id.ToString(), val.TypeAsString, ecmDocumentRouterRuleCondition.MatchValue.ToString(), ex.Message, ex.StackTrace);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static string EscapeDelimiters(string s)
	{
		return s.Replace(EcmDocumentRouterRule.ContentTypeNameSeparator, "_x002F_").Replace(EcmDocumentRouterRule.RoutingRuleClauseSeparator, "_x0026_");
	}

	private static object PrepValueForFieldControl(string objString, SPFieldType fieldType, SPField fieldIfInvalidType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		if ((int)fieldType == 4)
		{
			return DateTime.Parse(objString, CultureInfo.CurrentCulture);
		}
		if ((int)fieldType == 0)
		{
			if (fieldIfInvalidType.TypeAsString == "TaxonomyFieldType")
			{
				return new TaxonomyFieldValue(objString, fieldIfInvalidType);
			}
			if (fieldIfInvalidType.TypeAsString == "TaxonomyFieldTypeMulti")
			{
				return new TaxonomyFieldValueCollection(objString, fieldIfInvalidType);
			}
			return objString;
		}
		if ((int)fieldType == 8)
		{
			if (!bool.TryParse(objString, out var result))
			{
				result = false;
			}
			return result;
		}
		return objString;
	}

	private string GenerateConditionsFromPostback()
	{
		if (string.IsNullOrEmpty(m_ConditionsString))
		{
			StringBuilder stringBuilder = new StringBuilder("<Conditions>");
			string[] array = conditionSelections.Value.Split('&');
			int num = 0;
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
				if (!string.IsNullOrEmpty(array3[0]))
				{
					string text2 = array3[2];
					if (text2 == EcmDocumentRouterRuleComparableType.EmptyOperators[0] || text2 == EcmDocumentRouterRuleComparableType.EmptyOperators[1])
					{
						stringBuilder.Append(GetConditionXmlFragment(array3[1], text2, string.Empty));
					}
					else
					{
						int fcIndexWithinClause = int.Parse(array3[0], CultureInfo.InvariantCulture);
						BaseFieldControl baseFieldControlForCondition = GetBaseFieldControlForCondition(num, fcIndexWithinClause);
						SPField fieldForCondition = GetFieldForCondition(num, fcIndexWithinClause);
						object fieldValue = GetFieldValue(fieldForCondition, baseFieldControlForCondition.Value);
						if (fieldValue != null && !string.IsNullOrEmpty(fieldValue.ToString()))
						{
							stringBuilder.Append(GetConditionXmlFragment(array3[1], text2, fieldValue.ToString()));
						}
					}
				}
				num++;
			}
			stringBuilder.Append("</Conditions>");
			m_ConditionsString = stringBuilder.ToString();
		}
		return m_ConditionsString;
	}

	private static object GetFieldValue(SPField baseField, object originalValue)
	{
		//IL_010d: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		if (baseField == null || originalValue == null)
		{
			return null;
		}
		object obj = null;
		SPFieldType type = baseField.Type;
		if ((int)type != 0)
		{
			DateTime result;
			if ((int)type != 4)
			{
				if ((int)type == 20)
				{
					SPFieldUser val = (SPFieldUser)(object)((baseField is SPFieldUser) ? baseField : null);
					if (val != null && !((SPFieldLookup)val).AllowMultipleValues)
					{
						SPFieldUserValue val2 = new SPFieldUserValue(SPContext.Current.Web, originalValue.ToString());
						if (((SPFieldLookupValue)val2).LookupId != -1 && string.IsNullOrEmpty(((SPFieldLookupValue)val2).LookupValue))
						{
							if (val2.User != null)
							{
								obj = ((object)new SPFieldLookupValue(((SPFieldLookupValue)val2).LookupId, ((SPPrincipal)val2.User).Name)).ToString();
							}
							else if ((int)val.SelectionMode == 1 && val.SelectionGroup == 0)
							{
								try
								{
									SPGroup byID = SPContext.Current.Web.SiteGroups.GetByID(((SPFieldLookupValue)val2).LookupId);
									if (byID != null)
									{
										obj = ((object)new SPFieldLookupValue(((SPFieldLookupValue)val2).LookupId, ((SPPrincipal)byID).Name)).ToString();
									}
								}
								catch (SPException ex)
								{
									SPException ex2 = ex;
									ULS.SendTraceTag(1681352240u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "The full name for the user [Id= {0}] used in a rule condition could not be found in site {1}. Rule may not match incoming content. Add the user as a member and create the rule again. {2}", ((SPFieldLookupValue)val2).LookupId.ToString(NumberFormatInfo.InvariantInfo), SPContext.Current.Web.Url, ((Exception)(object)ex2).Message);
									obj = null;
								}
							}
						}
						else
						{
							SPPrincipalInfo val3 = SPUtility.ResolvePrincipal(SPContext.Current.Web, ((SPFieldLookupValue)val2).LookupValue, (SPPrincipalType)(((int)val.SelectionMode == 0) ? 1 : 15), (SPPrincipalSource)15, (SPUserCollection)null, false);
							if (val3 != null && !string.IsNullOrEmpty(val3.DisplayName))
							{
								obj = (object)new SPFieldLookupValue(((SPFieldLookupValue)val2).LookupId, val3.DisplayName);
							}
							else
							{
								obj = null;
								ULS.SendTraceTag(1681352241u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "The full name for the user [Name= {0}] used in a rule condition could not be found in site {1}. Rule may not match incoming content. Add the user as a member and create the rule again.", ((SPFieldLookupValue)val2).LookupValue, SPContext.Current.Web.Url);
							}
						}
					}
				}
			}
			else if (originalValue is DateTime dateTime)
			{
				obj = dateTime.ToUniversalTime().ToString("r", DateTimeFormatInfo.InvariantInfo);
			}
			else if (DateTime.TryParse(originalValue.ToString(), CultureInfo.CurrentCulture, DateTimeStyles.None, out result))
			{
				obj = result.ToUniversalTime().ToString("r", DateTimeFormatInfo.InvariantInfo);
			}
		}
		else if (baseField is TaxonomyField taxonomyField)
		{
			obj = ((SPField)taxonomyField).GetValidatedString(originalValue);
		}
		if (obj != null)
		{
			return obj;
		}
		return originalValue;
	}

	private string GenerateOneBlankCondition()
	{
		return "<Conditions>" + GetConditionXmlFragment(availableColumns.Items[0].Value, SupportedOperators.IsEqual.ToString(), string.Empty) + "</Conditions>";
	}

	private static string GetConditionXmlFragment(string columnName, string op, string val)
	{
		return "<Condition Column=\"" + SPHttpUtility.HtmlEncode(columnName) + "\" Operator=\"" + SPHttpUtility.HtmlEncode(op) + "\" Value=\"" + SPHttpUtility.HtmlEncode(val) + "\" />";
	}

	private static bool IsBlankConditionSet(string conditions)
	{
		return conditions.Equals("<Conditions></Conditions>", StringComparison.OrdinalIgnoreCase);
	}

	private void PopulateCustomRouterDropDown()
	{
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
		customRouterList.Items.Clear();
		Router[] routerCollection = Router.GetRouterCollection(ecmDocumentRoutingWeb.RoutingRuleList);
		customRouterList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RecordSeriesDefaultRouterName, CultureInfo.CurrentUICulture), "None"));
		if (routerCollection != null && routerCollection.Length > 0)
		{
			Router[] array = routerCollection;
			foreach (Router router in array)
			{
				customRouterList.Items.Add(new ListItem(router.Name, router.Name));
			}
			hasCustomRouters = true;
		}
		else
		{
			hasCustomRouters = false;
		}
	}

	private void PopulateExternalRouterDropDown()
	{
		ICollection<SPOfficialFileHost> collection = (SPKillSwitch.IsActivated(DoNotUseCacheInOfficialFileHost, "03/12/2018", "DoNotUseCacheInOfficialFileHost") ? Microsoft.Office.DocumentManagement.CommonUtility.GetOfficialFileHosts(SPContext.Current.Web.Site) : Microsoft.Office.DocumentManagement.CommonUtility.GetOfficialFileHostsWithoutCache(SPContext.Current.Web.Site));
		foreach (SPOfficialFileHost item in collection)
		{
			string officialFileName = item.OfficialFileName;
			externalRouterList.Items.Add(new ListItem(officialFileName, officialFileName));
		}
	}

	private void PopulatePriorityDropDown()
	{
		rulePriorityList.Items.Clear();
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_1, CultureInfo.CurrentUICulture), "1"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_2, CultureInfo.CurrentUICulture), "2"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_3, CultureInfo.CurrentUICulture), "3"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_4, CultureInfo.CurrentUICulture), "4"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_5, CultureInfo.CurrentUICulture), "5"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_6, CultureInfo.CurrentUICulture), "6"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_7, CultureInfo.CurrentUICulture), "7"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_8, CultureInfo.CurrentUICulture), "8"));
		rulePriorityList.Items.Add(new ListItem(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RuleList_RulePriority_9, CultureInfo.CurrentUICulture), "9"));
		rulePriorityList.SelectedIndex = 4;
	}

	private static string UniquifyName(string s, int id)
	{
		return s + id.ToString(CultureInfo.InvariantCulture);
	}

	private static string ReplaceFieldSchemaAttribute(string schema, string attributeName, string newValue, bool remove, bool addIfNotPresent)
	{
		string result = schema;
		string text = (remove ? " " : (" " + attributeName + "=\"" + newValue + "\""));
		int num = schema.IndexOf(" " + attributeName + "=", StringComparison.Ordinal);
		if (num >= 0)
		{
			int num2 = num + schema.Substring(num).IndexOf('"');
			int num3 = num2 + 1 + schema.Substring(num2 + 1).IndexOf('"');
			result = schema.Substring(0, num) + text + schema.Substring(num3 + 1);
		}
		else if (addIfNotPresent)
		{
			int num4 = schema.LastIndexOf('"') + 1;
			result = schema.Substring(0, num4) + text + schema.Substring(num4);
		}
		return result;
	}

	private static string UniquifyFieldSchema(string s, string fieldName, bool makeHidden, int id)
	{
		string schema = ReplaceFieldSchemaAttribute(s, "Name", UniquifyName(fieldName, id), remove: false, addIfNotPresent: false);
		string text = ReplaceFieldSchemaAttribute(schema, "Required", "FALSE", remove: false, addIfNotPresent: false);
		string schema2 = text;
		if (makeHidden)
		{
			schema2 = ReplaceFieldSchemaAttribute(text, "Hidden", "TRUE", remove: false, addIfNotPresent: true);
		}
		string schema3 = ReplaceFieldSchemaAttribute(schema2, "RichTextMode", null, remove: true, addIfNotPresent: false);
		return ReplaceFieldSchemaAttribute(schema3, "RichText", null, remove: true, addIfNotPresent: false);
	}
}
