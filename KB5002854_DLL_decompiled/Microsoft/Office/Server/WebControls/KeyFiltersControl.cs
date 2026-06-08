using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[MdsCompliant(IsCompliant = true)]
public class KeyFiltersControl : TemplateBasedControl, IPostBackEventHandler
{
	private const string filterFormContainerID = "FilterFormContainer";

	private const string KeyFiltersContainerId = "idKeyFiltersContainer";

	private const string previousMDNContextListViewStateName = "KeyFiltersPreviousListId";

	private const string KeyFiltersApplyArg = "KeyFiltersApplyPostbackEvent";

	private const string KeyFiltersClearArg = "KeyFiltersClearPostbackEvent";

	internal Dictionary<string, DropDownList> lookupRangeOperatorControls = new Dictionary<string, DropDownList>();

	private SimpleItemForm currentFiltersForm;

	private bool m_childControlsCreated;

	private Control filterFormContainer;

	private bool clickedApplyFilters;

	private bool clickedClearFilters;

	private bool alreadyAppliedFilters;

	public override bool Visible
	{
		get
		{
			return ((Control)this).Visible;
		}
		set
		{
			((Control)this).Visible = value;
		}
	}

	public SimpleItemForm CurrentFiltersForm
	{
		get
		{
			if (currentFiltersForm == null)
			{
				currentFiltersForm = CreateKeyFiltersForm();
			}
			return currentFiltersForm;
		}
	}

	internal string FilterFormContainerElementId
	{
		get
		{
			if (filterFormContainer == null)
			{
				return string.Empty;
			}
			return "idKeyFiltersContainer";
		}
	}

	private Guid PreviousMDNContextListId
	{
		get
		{
			if (((Control)(object)this).ViewState["KeyFiltersPreviousListId"] != null)
			{
				return (Guid)((Control)(object)this).ViewState["KeyFiltersPreviousListId"];
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["KeyFiltersPreviousListId"] = value;
		}
	}

	public KeyFiltersControl()
	{
		((TemplateBasedControl)this).TemplateOverride = (TemplateOverride)1;
	}

	protected override void OnInit(EventArgs e)
	{
		MetadataNavigationContext.Current.KeyFiltersControl = this;
		((Control)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (MetadataNavigationContext.Current.IsAssetPickerMode && ((Control)(object)this).Visible != MetadataNavigationContext.Current.ShowKeyFilters)
		{
			((Control)(object)this).Visible = MetadataNavigationContext.Current.ShowKeyFilters;
		}
		if (((Control)(object)this).Visible)
		{
			string text = "_mdnSubmitKeyFilters";
			if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, typeof(KeyFiltersControl), text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\nfunction _mdnSubmitKeyFilters(clearKeyFilters) {\r\n    var strUrl = GetUrlWithNoSortParameters('');\r\n    strUrl = RemovePagingArgs(strUrl);\r\n\r\n    var reSetPreQMark = /\\?/;\r\n    strUrl = strUrl.replace(reSetPreQMark , '?&');\r\n\r\n    if(clearKeyFilters)\r\n    {\r\n        var reFilterArgs = /&Filter[^&]*/gi;\r\n        strUrl = strUrl.replace(reFilterArgs, '');\r\n    }\r\n\r\n    var reIndexKey = /&IndexKey=[^&]*/gi;\r\n    strUrl = strUrl.replace(reIndexKey, '');\r\n\r\n    var reFallbackLimit = /&FallbackLimit=[^&]*/gi;\r\n    strUrl = strUrl.replace(reFallbackLimit, '');\r\n    \r\n    var reOverrideScopeKey = /&OverrideScope=[^&]*/gi;\r\n    strUrl = strUrl.replace(reOverrideScopeKey, '');\r\n\r\n    var reRestoreQMark = /\\?\\&/;\r\n    strUrl = strUrl.replace(reRestoreQMark, '?');\r\n\r\n    if (typeof(MSOWebPartPageFormName) != 'undefined')\r\n    {\r\n        var form = document.forms[MSOWebPartPageFormName];\r\n        if (null != form)\r\n        {\r\n            form.action = STSPageUrlValidation(strUrl);\r\n        }\r\n    }\r\n\r\n    if(clearKeyFilters)\r\n    {\r\n        ");
				stringBuilder.Append(((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, "KeyFiltersClearPostbackEvent"));
				stringBuilder.Append(";\r\n    }\r\n    else\r\n    {\r\n        ");
				stringBuilder.Append(((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, "KeyFiltersApplyPostbackEvent"));
				stringBuilder.Append(";\r\n    }\r\n}");
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(KeyFiltersControl), text, stringBuilder.ToString());
			}
		}
		((Control)this).OnPreRender(e);
	}

	internal void RegisterRangeOperatorControl(string fieldInternalName, SPFieldType fieldType, DropDownList rangeOperatorDropDown)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between I4 and Unknown
		if (rangeOperatorDropDown != null && !string.IsNullOrEmpty(fieldInternalName))
		{
			lookupRangeOperatorControls[fieldInternalName] = rangeOperatorDropDown;
			bool dateRangeOptions = 4 == (int)fieldType;
			rangeOperatorDropDown.DataSource = GenerateDropDownRangeOperatorChoices(dateRangeOptions);
			rangeOperatorDropDown.DataTextField = "Text";
			rangeOperatorDropDown.DataValueField = "Value";
			rangeOperatorDropDown.DataBind();
		}
	}

	internal static DropDownList CurrentRangeOperatorDropDown(string fieldInternalName)
	{
		DropDownList result = null;
		if (!string.IsNullOrEmpty(fieldInternalName) && MetadataNavigationContext.Current != null && MetadataNavigationContext.Current.KeyFiltersControl != null && MetadataNavigationContext.Current.KeyFiltersControl.lookupRangeOperatorControls.ContainsKey(fieldInternalName))
		{
			result = MetadataNavigationContext.Current.KeyFiltersControl.lookupRangeOperatorControls[fieldInternalName];
		}
		return result;
	}

	internal static string CurrentRangeOperatorSelectedValue(string fieldInternalName)
	{
		string result = "Eq";
		DropDownList dropDownList = CurrentRangeOperatorDropDown(fieldInternalName);
		if (dropDownList != null && !string.IsNullOrEmpty(dropDownList.SelectedValue) && ("Geq" == dropDownList.SelectedValue || "Leq" == dropDownList.SelectedValue))
		{
			result = dropDownList.SelectedValue;
		}
		return result;
	}

	internal static void SetRangeOperatorSelectedValue(string fieldInternalName, string rangeOperatorValue)
	{
		string selectedValue = "Eq";
		if (!string.IsNullOrEmpty(rangeOperatorValue) && ("Geq" == rangeOperatorValue || "Leq" == rangeOperatorValue))
		{
			selectedValue = rangeOperatorValue;
		}
		DropDownList dropDownList = CurrentRangeOperatorDropDown(fieldInternalName);
		if (dropDownList != null)
		{
			dropDownList.SelectedValue = selectedValue;
		}
	}

	private static ListItemCollection GenerateDropDownRangeOperatorChoices(bool dateRangeOptions)
	{
		ListItemCollection listItemCollection = new ListItemCollection();
		ListItem listItem = new ListItem();
		ListItem listItem2 = new ListItem();
		ListItem listItem3 = new ListItem();
		if (dateRangeOptions)
		{
			listItem.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_DateEq, CultureInfo.CurrentUICulture);
			listItem2.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_DateLeq, CultureInfo.CurrentUICulture);
			listItem3.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_DateGeq, CultureInfo.CurrentUICulture);
		}
		else
		{
			listItem.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_NumberEq, CultureInfo.CurrentUICulture);
			listItem2.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_NumberLeq, CultureInfo.CurrentUICulture);
			listItem3.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilterRangeOperation_NumberGeq, CultureInfo.CurrentUICulture);
		}
		listItem.Value = "Eq";
		listItemCollection.Add(listItem);
		listItem2.Value = "Leq";
		listItemCollection.Add(listItem2);
		listItem3.Value = "Geq";
		listItemCollection.Add(listItem3);
		return listItemCollection;
	}

	internal void ApplyOrClearKeyFilterConditionsToContext()
	{
		if (MetadataNavigationContext.Current.XsltListViewWebPart != null && CurrentFiltersForm != null)
		{
			alreadyAppliedFilters = true;
			Dictionary<string, FilterOperation> filterOperations = ((DataFormWebPart)MetadataNavigationContext.Current.XsltListViewWebPart).FilterOperations;
			if (clickedClearFilters)
			{
				ULS.SendTraceTag(2004448378u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "KeyFiltersControl: Clicked on ClearFilters so clearing all filters from the XsltListViewWebPart and emptying filter form values.");
				filterOperations.Clear();
			}
			if (clickedApplyFilters || MetadataNavigationContext.TreeNodeWasClicked)
			{
				ApplyFiltersFromFieldControlsValues();
			}
		}
	}

	private void ApplyFiltersFromFieldControlsValues()
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		SPFormContext formContext = ((FormComponent)CurrentFiltersForm).ItemContext.FormContext;
		Dictionary<string, FilterOperation> filterOperations = ((DataFormWebPart)MetadataNavigationContext.Current.XsltListViewWebPart).FilterOperations;
		FilterOperation val = null;
		if (filterOperations.ContainsKey("ID"))
		{
			val = filterOperations["ID"];
		}
		if (clickedApplyFilters && val != null && val.OperationType == "Geq" && MetadataNavigationContext.Current != null && MetadataNavigationContext.Current.FallbackLimitId <= 0)
		{
			QueryClause queryClause = new QueryClause("ID", "Counter", "Geq", (-1).ToString(CultureInfo.InvariantCulture));
			ULS.SendTraceTag(1731688807u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Applying key filters: Removing stale lower limit ID Geq filter: [ID > {0}] replace with override [{1}]", val.FilterValue.ToString(CultureInfo.InvariantCulture), queryClause.ToString());
			MetadataNavigationContext.Current.AddOverrideClause(queryClause);
			MetadataNavigationContext.Current.XsltListViewWebPart.AddServerFilterOperationHash = true;
		}
		filterOperations.Clear();
		ULS.SendTraceTag(2004448610u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: KeyFiltersControl: Clicked on ApplyFilters, so setting key filter values for XsltListViewWebPart during DataBinding [{0}]", ((FormComponent)CurrentFiltersForm).ItemContext.Fields.SchemaXml);
		foreach (BaseFieldControl item in formContext.FieldControlCollection)
		{
			BaseFieldControl val2 = item;
			DateTimeField val3 = (DateTimeField)(object)((val2 is DateTimeField) ? val2 : null);
			if (val2 is NumberField || val2 is CurrencyField || null != val3)
			{
				if (val3 != null)
				{
					val3.Validate(true);
				}
				else
				{
					val2.Validate();
				}
			}
			QueryClause fieldControlValueQueryClause = GetFieldControlValueQueryClause(val2);
			if (fieldControlValueQueryClause != null && !MatchesCurrentTreeField(((FieldMetadata)val2).FieldName))
			{
				if (MetadataNavigationContext.Current.IsListRootFolder)
				{
					MetadataNavigationContext.Current.ForceViewScope = (SPViewScope)2;
				}
				ULS.SendTraceTag(2004448873u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "KeyFiltersControl[{0}]: Add overriding query clause in context [{1}]{2}", ((FieldMetadata)val2).FieldName, fieldControlValueQueryClause.ToString(), fieldControlValueQueryClause.ClauseXml);
				MetadataNavigationContext.Current.AddOverrideClause(fieldControlValueQueryClause);
				MetadataNavigationContext.Current.XsltListViewWebPart.AddServerFilterOperationHash = true;
			}
		}
	}

	internal static QueryClause GetFieldControlValueQueryClause(BaseFieldControl eachFieldControl)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between I4 and Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (eachFieldControl == null)
		{
			return null;
		}
		SPFieldType val = ((FieldMetadata)eachFieldControl).Field.Type;
		object value = eachFieldControl.Value;
		Guid termGuid = Guid.Empty;
		bool termIncludeDescendents = false;
		string text = ((value == null) ? string.Empty : value.ToString());
		UserField val2 = (UserField)(object)((eachFieldControl is UserField) ? eachFieldControl : null);
		if (val2 != null && value != null)
		{
			val = (SPFieldType)7;
			text = GetUserFieldValueFilterString(value);
		}
		DateTimeField val3 = (DateTimeField)(object)((eachFieldControl is DateTimeField) ? eachFieldControl : null);
		if (val3 != null && value != null)
		{
			text = GetDateFieldValueFilterString(value);
		}
		if (eachFieldControl is TaxonomyFieldControl && value != null)
		{
			val = (SPFieldType)7;
			text = GetTaxFieldValueFilterString(value, ((FieldMetadata)eachFieldControl).Field as TaxonomyField, out termGuid, out termIncludeDescendents);
		}
		DropDownChoiceField val4 = (DropDownChoiceField)(object)((eachFieldControl is DropDownChoiceField) ? eachFieldControl : null);
		if (val4 != null && value != null)
		{
			SPField val5 = MetadataNavigationContext.Current.List.Fields[((FieldMetadata)val4).Field.Id];
			if ((int)val5.Type == 8)
			{
				val = (SPFieldType)8;
				text = GetBooleanFieldValueFilterString(value);
			}
			else if ((int)val5.Type == 25)
			{
				val = (SPFieldType)25;
				text = GetCtFieldValueFilterString(MetadataNavigationContext.Current.List, value);
			}
		}
		QueryClause queryClause = null;
		if (!string.IsNullOrEmpty(text))
		{
			if (7 != (int)val)
			{
				queryClause = ((!SimpleItemForm.IsFieldTypeRangeCapable(val)) ? CreateBasicEqualityClause(eachFieldControl, text) : CreateRangeClause(eachFieldControl, text));
			}
			else
			{
				queryClause = CreateLookupInClause(eachFieldControl, text);
				if (Guid.Empty != termGuid)
				{
					queryClause.TermId = termGuid;
					queryClause.TermIncludeDescendents = termIncludeDescendents;
				}
			}
			queryClause.CorrectClauseXmlValueType(val);
		}
		return queryClause;
	}

	private static QueryClause CreateBasicEqualityClause(BaseFieldControl eachFieldControl, string eachFilterValueString)
	{
		return new QueryClause(((FieldMetadata)eachFieldControl).Field.InternalName, ((object)(SPFieldType)2).ToString(), "Eq", eachFilterValueString);
	}

	private static QueryClause CreateRangeClause(BaseFieldControl eachFieldControl, string eachFilterValueString)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between I4 and Unknown
		string clauseOperator = CurrentRangeOperatorSelectedValue(((FieldMetadata)eachFieldControl).Field.InternalName);
		return new QueryClause(clauseFieldCamlType: (4 != (int)((FieldMetadata)eachFieldControl).Field.Type) ? ((object)(SPFieldType)2).ToString() : ((object)(SPFieldType)4).ToString(), clauseFieldName: ((FieldMetadata)eachFieldControl).Field.InternalName, clauseOperator: clauseOperator, clauseValue: eachFilterValueString);
	}

	private static QueryClause CreateLookupInClause(BaseFieldControl eachFieldControl, string eachFilterValueString)
	{
		bool flag = false;
		if (((FieldMetadata)eachFieldControl).Field is TaxonomyField { IsKeyword: not false })
		{
			flag = true;
		}
		return new QueryClause(flag ? "TaxCatchAll" : ((FieldMetadata)eachFieldControl).Field.InternalName, ((object)(SPFieldType)2).ToString(), "In", eachFilterValueString, clauseIsLookupId: true);
	}

	private static string GetBooleanFieldValueFilterString(object filterValue)
	{
		string value = filterValue as string;
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldYes", (object[])null);
		if (!text.Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			return "0";
		}
		return "1";
	}

	private static string GetBooleanFieldValueFromFilterString(string filterString)
	{
		if (string.IsNullOrEmpty(filterString))
		{
			return string.Empty;
		}
		if (!"1".Equals(filterString, StringComparison.Ordinal))
		{
			return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldNo", (object[])null);
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldYes", (object[])null);
	}

	private static string GetCtFieldValueFilterString(SPList parentList, object filterValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		string text = filterValue as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		SPContentType val = parentList.ContentTypes[text];
		return ((object)val.Id/*cast due to .constrained prefix*/).ToString();
	}

	private static string GetCtFieldValueFromFilterString(SPList parentList, string filterString)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(filterString))
		{
			return string.Empty;
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(filterString);
		return parentList.ContentTypes[val].Name;
	}

	private static string GetTaxFieldValueFilterString(object filterValue, TaxonomyField taxonomyField, out Guid termGuid, out bool termIncludeDescendents)
	{
		termIncludeDescendents = false;
		termGuid = Guid.Empty;
		TaxonomyFieldValue taxonomyFieldValue = filterValue as TaxonomyFieldValue;
		ICollection<TaxonomyFieldValue> collection = filterValue as ICollection<TaxonomyFieldValue>;
		if (collection == null && taxonomyFieldValue != null && !string.IsNullOrEmpty(taxonomyFieldValue.TermGuid))
		{
			collection = new List<TaxonomyFieldValue>(1);
			collection.Add(taxonomyFieldValue);
		}
		if (taxonomyField == null || collection == null || collection.Count == 0)
		{
			return string.Empty;
		}
		Guid termSetId = (taxonomyField.IsKeyword ? Guid.Empty : taxonomyField.TermSetId);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TaxonomyFieldValue item in collection)
		{
			try
			{
				termGuid = new Guid(item.TermGuid);
			}
			catch (FormatException)
			{
				continue;
			}
			int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, taxonomyField.SspId, termSetId, termGuid, includeDescendants: false, 500);
			List<int> list = new List<int>(wssIdsOfTerm);
			if (taxonomyField.IsKeyword)
			{
				AppendIdsForKeywordTermsInOtherTermsets(termGuid, taxonomyField, list);
			}
			foreach (int item2 in list)
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(item2);
				flag = false;
			}
		}
		string text = stringBuilder.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return 0.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	private static void AppendIdsForKeywordTermsInOtherTermsets(Guid termGuid, TaxonomyField taxonomyField, List<int> wssItemIdList)
	{
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		Term term = taxonomySession.GetTerm(termGuid);
		if (term == null)
		{
			return;
		}
		foreach (TermSet termSet in term.TermSets)
		{
			if (termSet.Id != Guid.Empty)
			{
				int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(SPContext.Current.Site, taxonomyField.SspId, termSet.Id, termGuid, includeDescendants: false, 500);
				wssItemIdList.AddRange(wssIdsOfTerm);
			}
		}
	}

	private static string GetDateFieldValueFilterString(object filterValue)
	{
		if (filterValue == null || !(filterValue is DateTime dateTime))
		{
			return string.Empty;
		}
		return dateTime.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
	}

	private static string GetUserFieldValueFilterString(object filterValue)
	{
		int result = -1;
		string text = filterValue as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		int.TryParse(text, out result);
		return result.ToString(CultureInfo.InvariantCulture);
	}

	internal static bool MatchesCurrentTreeField(string fieldInternalName)
	{
		if (HttpContext.Current == null)
		{
			return false;
		}
		string strA = HttpContext.Current.Request.QueryString["TreeField"];
		return 0 == string.Compare(strA, fieldInternalName, StringComparison.OrdinalIgnoreCase);
	}

	internal void MatchKeyFiltersFormToContextFilterValues()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		if (MetadataNavigationContext.Current.XsltListViewWebPart == null)
		{
			return;
		}
		ULS.SendTraceTag(2004448874u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "KeyFiltersControl: Matching filter values for XsltListViewWebPart back into key filters form after OnPreRender");
		Dictionary<string, FilterOperation> filterOperations = ((DataFormWebPart)MetadataNavigationContext.Current.XsltListViewWebPart).FilterOperations;
		if (CurrentFiltersForm == null || ((FormComponent)CurrentFiltersForm).ItemContext == null || ((FormComponent)CurrentFiltersForm).ItemContext.FormContext == null)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		SPContext itemContext = ((FormComponent)CurrentFiltersForm).ItemContext;
		if (itemContext.FormContext.FieldControlCollection.Count == 0)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		((Control)(object)this).Visible = true;
		((Control)(object)CurrentFiltersForm).Visible = true;
		foreach (BaseFieldControl item in itemContext.FormContext.FieldControlCollection)
		{
			BaseFieldControl val = item;
			SPField val2 = itemContext.Fields[((FieldMetadata)val).Field.Id];
			string text = ((FieldMetadata)val).FieldName;
			if (val2 is TaxonomyField { IsKeyword: not false })
			{
				text = "TaxCatchAll";
			}
			if (!filterOperations.ContainsKey(text))
			{
				continue;
			}
			FilterOperation val3 = filterOperations[text];
			string text2 = ((val3.FilterValue == null) ? string.Empty : val3.FilterValue);
			ULS.SendTraceTag(2004448875u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "KeyFiltersControl: Setting XsltListViewWebPart filter value into key filters form: [{0}]=[{1}]", text, text2);
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			object fieldKeyFilterValueFromWebPartFilter = GetFieldKeyFilterValueFromWebPartFilter(text2, val2, itemContext.List);
			if (fieldKeyFilterValueFromWebPartFilter == null)
			{
				continue;
			}
			try
			{
				val.Value = fieldKeyFilterValueFromWebPartFilter;
				SetRangeOperatorSelectedValue(((FieldMetadata)val).FieldName, val3.OperationType);
				if (!(val.Value is TaxonomyFieldValueCollection taxonomyFieldValueCollection))
				{
					continue;
				}
				TaxonomyFieldValueCollection taxonomyFieldValueCollection2 = new TaxonomyFieldValueCollection(SPContext.Current.List.Fields[val2.Id]);
				Dictionary<string, TaxonomyFieldValue> dictionary = new Dictionary<string, TaxonomyFieldValue>();
				bool flag = false;
				foreach (TaxonomyFieldValue item2 in taxonomyFieldValueCollection)
				{
					if (dictionary.ContainsKey(item2.TermGuid))
					{
						flag = true;
						continue;
					}
					taxonomyFieldValueCollection2.Add(item2);
					dictionary.Add(item2.TermGuid, item2);
				}
				if (flag)
				{
					val.Value = taxonomyFieldValueCollection2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2004448880u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "KeyFiltersControl: Failed to set key fitler value from web part [{0}]=[{1}] - {2}", text, (fieldKeyFilterValueFromWebPartFilter == null) ? "{Null value}" : fieldKeyFilterValueFromWebPartFilter.ToString(), ex.ToString());
				if (text2 == null)
				{
					throw;
				}
			}
		}
	}

	private static object GetFieldKeyFilterValueFromWebPartFilter(string filterValueString, SPField eachSPField, SPList list)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		object obj = null;
		SPFieldType type = eachSPField.Type;
		if ((int)type == 6)
		{
			obj = filterValueString;
			SPField val = list.Fields[eachSPField.Id];
			if ((int)val.Type == 8)
			{
				obj = GetBooleanFieldValueFromFilterString(filterValueString);
			}
			else if ((int)val.Type == 25)
			{
				obj = GetCtFieldValueFromFilterString(list, filterValueString);
			}
		}
		else if ((int)type == 4)
		{
			if (DateTime.TryParse(filterValueString, out var result))
			{
				obj = result;
			}
			else
			{
				obj = null;
				ULS.SendTraceTag(1717974373u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "KeyFiltersControl: Failed parse DateTime from web part filter operation [{0}] - Filter value: {1}", eachSPField.InternalName, filterValueString);
			}
		}
		else if ((int)type == 10 || (int)type == 9 || (int)type == 1 || (int)type == 20)
		{
			double result2 = 0.0;
			if (double.TryParse(filterValueString, NumberStyles.Any, CultureInfo.InvariantCulture, out result2))
			{
				obj = result2;
				if ((int)type == 20)
				{
					obj = filterValueString;
				}
			}
			else
			{
				obj = null;
				ULS.SendTraceTag(1717974374u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "KeyFiltersControl: Failed parse number from web part filter operation [{0}] - Filter value: {1}", eachSPField.InternalName, filterValueString);
			}
		}
		else if ((int)type == 0)
		{
			filterValueString = filterValueString.Replace(",", SPFieldMultiColumnValue.Delimiter + " " + SPFieldMultiColumnValue.Delimiter);
			filterValueString = filterValueString + SPFieldMultiColumnValue.Delimiter + " ";
			obj = new TaxonomyFieldValueCollection(filterValueString, SPContext.Current.List.Fields[eachSPField.Id]);
		}
		else
		{
			obj = null;
		}
		return obj;
	}

	internal void ResetCurrentFiltersForm()
	{
		if (currentFiltersForm != null)
		{
			((Control)(object)currentFiltersForm).Visible = false;
			((Control)(object)currentFiltersForm).ID = "ClearedKeyFiltersForm";
			((FormComponent)currentFiltersForm).ItemContext.FormContext.FieldControlCollection.Clear();
			filterFormContainer.Controls.Remove((Control)(object)currentFiltersForm);
		}
		currentFiltersForm = CreateKeyFiltersForm();
		if (currentFiltersForm != null)
		{
			bool visible = (((Control)(object)currentFiltersForm).Visible = true);
			((Control)(object)this).Visible = visible;
		}
		if (filterFormContainer != null)
		{
			filterFormContainer.Controls.Add((Control)(object)CurrentFiltersForm);
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (m_childControlsCreated || MetadataNavigationContext.Current.IsConfigPageMode)
		{
			return;
		}
		if (!MetadataNavigationContext.Current.UseCurrentPageUrl)
		{
			bool flag = Guid.Empty != MetadataNavigationContext.Current.ListId;
			bool flag2 = SPContext.Current.ItemId > 0;
			if (!flag || (flag && flag2) || !MetadataNavigationContext.Current.ShowKeyFilters)
			{
				return;
			}
		}
		((Control)(object)this).Visible = true;
		((TemplateBasedControl)this).CreateChildControls();
		filterFormContainer = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("FilterFormContainer");
		if (filterFormContainer == null)
		{
			string message = string.Format(CultureInfo.CurrentUICulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilters_NoFilterFormContainerInTemplate, CultureInfo.CurrentUICulture), new object[2]
			{
				((TemplateBasedControl)this).TemplateName,
				"FilterFormContainer"
			});
			throw new ArgumentException(message);
		}
		if (MetadataNavigationContext.Current.ShowKeyFilters)
		{
			if (PreviousMDNContextListId == Guid.Empty)
			{
				PreviousMDNContextListId = MetadataNavigationContext.Current.ListId;
			}
			if (CurrentFiltersForm == null)
			{
				filterFormContainer.Controls.Add(new LiteralControl(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFilters_NoConfiguredFilters, CultureInfo.CurrentUICulture)));
				((Control)(object)this).Visible = false;
			}
			else
			{
				((TemplateBasedControl)CurrentFiltersForm).AlternateTemplate = ((TemplateBasedControl)this).AlternateTemplate;
				if (PreviousMDNContextListId != MetadataNavigationContext.Current.ListId)
				{
					filterFormContainer.EnableViewState = false;
				}
				filterFormContainer.Controls.Add((Control)(object)CurrentFiltersForm);
			}
		}
		else
		{
			((Control)(object)this).Visible = false;
		}
		PreviousMDNContextListId = MetadataNavigationContext.Current.ListId;
		m_childControlsCreated = true;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		switch (eventArgument)
		{
		case "KeyFiltersApplyPostbackEvent":
			clickedApplyFilters = true;
			EnsureReapplyAndForceDataBind();
			break;
		case "KeyFiltersClearPostbackEvent":
			clickedClearFilters = true;
			ResetCurrentFiltersForm();
			EnsureReapplyAndForceDataBind();
			break;
		}
	}

	private void EnsureReapplyAndForceDataBind()
	{
		if (alreadyAppliedFilters)
		{
			ApplyOrClearKeyFilterConditionsToContext();
			MetadataNavigationContext.Current.ForceDataBind(rebuildCache: true);
		}
	}

	private SimpleItemForm CreateKeyFiltersForm()
	{
		MetadataNavigationSettings current = MetadataNavigationSettings.Current;
		SimpleItemForm simpleItemForm = null;
		if (current != null && current.IsEnabled && MetadataNavigationContext.Current.List != null)
		{
			SPFieldCollection fields = MetadataNavigationContext.Current.List.Fields;
			simpleItemForm = new SimpleItemForm(MetadataNavigationContext.Current.Web);
			((FormComponent)simpleItemForm).ControlMode = (SPControlMode)2;
			((TemplateBasedControl)simpleItemForm).AlternateTemplate = ((TemplateBasedControl)this).AlternateTemplate;
			List<SPField> list = new List<SPField>();
			foreach (MetadataNavigationKeyFilter configuredKeyFilter in current.ConfiguredKeyFilters)
			{
				SPField val = configuredKeyFilter.TryGetFieldObject(fields);
				if (val != null)
				{
					list.Add(val);
				}
			}
			simpleItemForm.CreateSimpleItemFieldsSchema(list);
		}
		return simpleItemForm;
	}
}
