using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentByQueryToolPart : ToolPart
{
	private delegate void SetStringDelegate(string theValue);

	private delegate void SetFilterOperatorDelegate(ContentByQueryWebPart.FilterFieldQueryOperator filterOperator);

	private delegate void SetValueDelegate(string value, bool isCustomValue, bool includeChildren);

	private enum ShowFieldCondition
	{
		Filterable,
		Sortable
	}

	private const string ToolPartQualifier = "CBQToolPart";

	private const string AudienceCheckboxOnClickScript = "checkAudience";

	private const string FieldType = "fieldType";

	private const string IsTaxonomyField = "isTaxonomyField";

	private const string IsMultiTaxonomyField = "isMultiTaxonomyField";

	private const string SspId = "sspId";

	private const string TermSetID = "termSetID";

	private const string FieldID = "fieldID";

	private const string FieldName = "fieldName";

	private const string ShowFilterHelpHandler = "mso_showFilterHelpHandler";

	private const string ShowDataViewMappingHelpHandler = "mso_showDataViewMappingHelpHandler";

	private const string MasterPageGalleryURL = "_catalogs/masterpage";

	private bool isOnPreRender;

	private string toolPartTitle = Resources.GetString("CbqToolpartTitle");

	private string sourceLabelText = Resources.GetString("SourceLabel");

	private string showItemsFromListRadioLabelText = Resources.GetString("ShowItemsFromListRadioLabel");

	private string showItemsFromSiteRadioLabelText = Resources.GetString("ShowItemsFromSiteRadioLabel");

	private string showItemsFromAllSitesRadioLabelText = Resources.GetString("ShowItemsFromAllSitesRadioLabel");

	private string showPickerBrowseButtonLabelText = Resources.GetString("CbqPickerBrowseButtonLabel");

	private string showItemsFromListErrorText = Resources.GetString("CBQVirtualListNotValid");

	private string listTypeLabelText = Resources.GetString("CbqListTypeLabel");

	private string showItemsFromThisListTypeLabelText = Resources.GetString("CbqShowItemsFromThisListTypeLabel");

	private string contentTypeLabelText = Resources.GetString("ContentTypeLabel");

	private string showItemsFromAllContentTypeLabelText = Resources.GetString("CbqShowItemsFromAllContentTypeLabel");

	private string showItemsFromThisContentTypeGroupLabelText = Resources.GetString("CbqShowItemsFromThisContentTypeGroupLabel");

	private string showItemsFromThisContentTypeLabelText = Resources.GetString("ShowItemsFromThisContentTypeLabel");

	private string showChildrenFromThisContentTypeLabelText = Resources.GetString("CbqShowChildrenFromThisContentTypeLabelText");

	private string audienceTargetingLabelText = Resources.GetString("SummaryLinkToolPartAudieneOptionsTitle");

	private string taxonomyContextLabelText = Resources.GetString("CbqTaxonomyContextTitle");

	private string additionalFiltersLabelText = Resources.GetString("AdditionalFiltersLabel");

	private string showItemsWhenLabelText = Resources.GetString("ShowItemsWhenLabel");

	private string andRadioLabelText = Resources.GetString("AndRadioLabel");

	private string orRadioLabelText = Resources.GetString("OrRadioLabel");

	private string noneLabelText = Resources.GetString("CbqNoneLabel");

	private string noneFilterLabelText = Resources.GetString("CbqNoFilterLabel");

	private string helpImageOpenText = Resources.GetString("CBQHelpImageOpenHelp");

	private string helpImageCloseText = Resources.GetString("CBQHelpImageCloseHelp");

	private string filterHelpLabelText1 = Resources.GetString("CBQFilterHelpText1");

	private string filterHelpLabelText2 = Resources.GetString("CBQFilterHelpText2");

	private string filterHelpLabelText3 = Resources.GetString("CBQFilterHelpText3");

	private string filterHelpLabelText4 = Resources.GetString("CBQFilterHelpText4");

	private string filterHelpLabelText5 = Resources.GetString("CBQFilterHelpText5");

	private string dataViewMappingHelpLabelText1 = Resources.GetString("CBQDataViewMappingHelpText1");

	private string dataViewMappingHelpLabelText2 = Resources.GetString("CBQDataViewMappingHelpText2");

	private string dataViewMappingHelpLabelText3 = Resources.GetString("CBQDataViewMappingHelpText3");

	private string dataViewMappingHelpLabelText4 = Resources.GetString("CBQDataViewMappingHelpText4");

	private string groupingAndSortingLabelText = Resources.GetString("GroupingAndSortingLabel");

	private string groupBySiteLabelText = Resources.GetString("GroupBySiteLabel");

	private string groupByAudienceLabelText = Resources.GetString("SummaryLinkToolPartGroupByAudienceText");

	private string groupItemsByLabelText = Resources.GetString("GroupItemsByLabel");

	private string showExampleInAscOrderLabelText = Resources.GetString("ShowExampleInAscOrderLabel");

	private string showExampleInDescOrderLabelText = Resources.GetString("ShowExampleInDescOrderLabel");

	private string showGroupsInAscOrderLabelText = Resources.GetString("ShowGroupsInAscOrderLabel");

	private string showGroupsInDescOrderLabelText = Resources.GetString("ShowGroupsInDescOrderLabel");

	private string numberOfColumnsLabelText = Resources.GetString("NumberOfColumnsLabel");

	private string showItemsInAscOrderLabelText = Resources.GetString("ShowItemsInAscOrderLabel");

	private string showItemsInDescOrderLabelText = Resources.GetString("ShowItemsInDescOrderLabel");

	private string sortItemsByLabelText = Resources.GetString("SortItemsByLabel");

	private string limitNumberOfItemsLabelText = Resources.GetString("LimitNumberOfItemsLabel");

	private string itemLimitLabelText = Resources.GetString("ItemLimitLabel");

	private string invalidItemLimitErrorText = Resources.GetString("CbqItemLimitErrorText");

	private string stylesLabelText = Resources.GetString("StylesLabel");

	private string groupStyleLabelText = Resources.GetString("GroupStyleLabel");

	private string itemStyleLabelText = Resources.GetString("ItemStyleLabel");

	private string playMediaInBrowserLabelText = Resources.GetString("CbqPlayMediaInBrowserLabel");

	private string fieldsToDisplayLabelText = Resources.GetString("FieldsToDisplayLabel");

	private string errorCBQGeneral = Resources.GetString("CbqGeneralError");

	private string errorCustomValue = Resources.GetString("CbqErrorCustomValue");

	private string feedSectionLabelText = Resources.GetString("CbqFeedSectionLabel");

	private string feedEnabledLabelText = Resources.GetString("CbqFeedEnabledLabel");

	private string feedTitleLabelText = Resources.GetString("CbqFeedTitleLabel");

	private string feedDescriptionLabelText = Resources.GetString("CbqFeedDescriptionLabel");

	private string dateTodayOptionLabelText = Resources.GetString("CbqTodayDateOptionLabelText");

	private string userMeOptionLabelText = Resources.GetString("CbqMeOptionLabelText");

	private string userMeWarningLabelText = Resources.GetString("CbqMeWarningLabelText");

	private string customOptionLabelText = Resources.GetString("CbqCustomOptionLabelText");

	private string booleanYesOptionLabelText = Resources.GetString("CbqBooleanYesOptionLabelText");

	private string booleanNoOptionLabelText = Resources.GetString("CbqBooleanNoOptionLabelText");

	private string includeChildrenTaxFieldLabelText = Resources.GetString("CbqIncludeChildrenTaxFieldLabelText");

	private string filterByDateAccessibilityLabelText = Resources.GetString("CbqFilterByDateAccessibility");

	private string filterOperatorAccessibilityLabelText = Resources.GetString("CbqFilterOperatorAccessibility");

	private string filterByValueAccessibilityLabelText = Resources.GetString("CbqFilterByValueAccessibility");

	private string filterFieldAccessibilityLabelText = Resources.GetString("CbqFilterFieldAccessibility");

	private string listSmtButtonAccessibilityLabelText = Resources.GetString("CbqListSmtButtonAccessibility");

	private string webSmtButtonAccessibilityLabelText = Resources.GetString("CbqWebSmtButtonAccessibility");

	private static string doclibListServerTemplate = Convert.ToString(1, CultureInfo.InvariantCulture);

	private HtmlGenericControl configureLayoutSection;

	private HtmlGenericControl configureQuerySection;

	private RadioButton showItemsFromListRadioButton;

	private RadioButton showItemsFromSiteRadioButton;

	private RadioButton showItemsFromAllSitesRadioButton;

	private TextBox showItemsFromListTextBox;

	private TextBox showItemsFromSiteTextBox;

	private HtmlInputButton browseSiteSmtButton;

	private HtmlInputButton browseListSmtButton;

	private System.Web.UI.WebControls.Label showItemsFromListErrorMessage;

	private HtmlSelect showItemsOfListTypeDropDown;

	private HtmlSelect showItemsOfContentTypeDropDown;

	private HtmlSelect showItemsOfContentTypeGroupDropDown;

	private CheckBox showChildrensOfContentTypeCheckbox;

	private System.Web.UI.WebControls.Label showChildrensOfContentTypeLabel;

	private HtmlSelect filter1FieldDropDown;

	private DropDownList filter1OperatorDropDown;

	private TextBox filter1ValueTextBox;

	private RadioButton filter1AndRadioButton;

	private RadioButton filter1OrRadioButton;

	private HtmlSelect filter2FieldDropDown;

	private DropDownList filter2OperatorDropDown;

	private TextBox filter2ValueTextBox;

	private RadioButton filter2AndRadioButton;

	private RadioButton filter2OrRadioButton;

	private HtmlSelect filter3FieldDropDown;

	private DropDownList filter3OperatorDropDown;

	private TextBox filter3ValueTextBox;

	private Panel filter1DateDiv;

	private Panel filter2DateDiv;

	private Panel filter3DateDiv;

	private RadioButton filter1DateTodayRadioButton;

	private RadioButton filter2DateTodayRadioButton;

	private RadioButton filter3DateTodayRadioButton;

	private RadioButton filter1DateValueRadioButton;

	private RadioButton filter2DateValueRadioButton;

	private RadioButton filter3DateValueRadioButton;

	private RadioButton filter1DateCustomRadioButton;

	private RadioButton filter2DateCustomRadioButton;

	private RadioButton filter3DateCustomRadioButton;

	private DateTimeControl filter1DateControl;

	private DateTimeControl filter2DateControl;

	private DateTimeControl filter3DateControl;

	private TextBox filter1DateCustomTextBox;

	private TextBox filter2DateCustomTextBox;

	private TextBox filter3DateCustomTextBox;

	private Panel filter1UserDiv;

	private Panel filter2UserDiv;

	private Panel filter3UserDiv;

	private RadioButton filter1UserMeRadioButton;

	private RadioButton filter2UserMeRadioButton;

	private RadioButton filter3UserMeRadioButton;

	private RadioButton filter1UserValueRadioButton;

	private RadioButton filter2UserValueRadioButton;

	private RadioButton filter3UserValueRadioButton;

	private RadioButton filter1UserCustomRadioButton;

	private RadioButton filter2UserCustomRadioButton;

	private RadioButton filter3UserCustomRadioButton;

	private PeopleEditor filter1UserValuePeopleEditor;

	private PeopleEditor filter2UserValuePeopleEditor;

	private PeopleEditor filter3UserValuePeopleEditor;

	private TextBox filter1UserCustomTextBox;

	private TextBox filter2UserCustomTextBox;

	private TextBox filter3UserCustomTextBox;

	private Panel filter1BooleanDiv;

	private Panel filter2BooleanDiv;

	private Panel filter3BooleanDiv;

	private RadioButton filter1BooleanYesRadioButton;

	private RadioButton filter2BooleanYesRadioButton;

	private RadioButton filter3BooleanYesRadioButton;

	private RadioButton filter1BooleanNoRadioButton;

	private RadioButton filter2BooleanNoRadioButton;

	private RadioButton filter3BooleanNoRadioButton;

	private RadioButton filter1BooleanCustomRadioButton;

	private RadioButton filter2BooleanCustomRadioButton;

	private RadioButton filter3BooleanCustomRadioButton;

	private TextBox filter1BooleanCustomTextBox;

	private TextBox filter2BooleanCustomTextBox;

	private TextBox filter3BooleanCustomTextBox;

	private Panel filter1TaxDiv;

	private Panel filter2TaxDiv;

	private Panel filter3TaxDiv;

	private RadioButton filter1TaxValueRadioButton;

	private RadioButton filter2TaxValueRadioButton;

	private RadioButton filter3TaxValueRadioButton;

	private RadioButton filter1TaxCustomRadioButton;

	private RadioButton filter2TaxCustomRadioButton;

	private RadioButton filter3TaxCustomRadioButton;

	private TaxonomyWebTaggingControl filter1TaxFieldControl;

	private TaxonomyWebTaggingControl filter2TaxFieldControl;

	private TaxonomyWebTaggingControl filter3TaxFieldControl;

	private TextBox filter1TaxCustomTextBox;

	private TextBox filter2TaxCustomTextBox;

	private TextBox filter3TaxCustomTextBox;

	private Panel filter1IncludeChildrenTaxFieldDiv;

	private Panel filter2IncludeChildrenTaxFieldDiv;

	private Panel filter3IncludeChildrenTaxFieldDiv;

	private CheckBox filter1IncludeChildrenTaxFieldCheckBox;

	private CheckBox filter2IncludeChildrenTaxFieldCheckBox;

	private CheckBox filter3IncludeChildrenTaxFieldCheckBox;

	private System.Web.UI.WebControls.Label filter1ErrorMessage;

	private System.Web.UI.WebControls.Label filter2ErrorMessage;

	private System.Web.UI.WebControls.Label filter3ErrorMessage;

	private Panel filterHelpPanel;

	private Image filterHelpImage;

	private Panel dataViewMappingHelpPanel;

	private Image dataViewMappingHelpImage;

	private HtmlSelect groupItemsByDropDown;

	private RadioButton showGroupsInAscOrderRadioButton;

	private RadioButton showGroupsInDescOrderRadioButton;

	private System.Web.UI.WebControls.Label showGroupsInAscOrderRadioButtonLabel;

	private System.Web.UI.WebControls.Label showGroupsInDescOrderRadioButtonLabel;

	private DropDownList numberOfColumnsDropDown;

	private System.Web.UI.WebControls.Label numberOfColumnsDropDownLabel;

	private HtmlSelect sortItemsByDropDown;

	private RadioButton showItemsInAscOrderRadioButton;

	private RadioButton showItemsInDescOrderRadioButton;

	private System.Web.UI.WebControls.Label showItemsInAscOrderRadioButtonLabel;

	private System.Web.UI.WebControls.Label showItemsInDescOrderRadioButtonLabel;

	private CheckBox limitNumberOfItemsCheckBox;

	private System.Web.UI.WebControls.Label limitNumberOfItemsLabel;

	private TextBox itemLimitTextBox;

	private System.Web.UI.WebControls.Label itemLimitLabel;

	private CompareValidator itemLimitValidator;

	private CheckBox filterAudiencesCheckBox;

	private System.Web.UI.WebControls.Label filterAudiencesLabel;

	private CheckBox filterAudiencesUntargetedCheckBox;

	private System.Web.UI.WebControls.Label filterAudiencesUntargetedLabel;

	private CheckBox filterByContextTermCheckBox;

	private System.Web.UI.WebControls.Label filterByContextTermCheckBoxLabel;

	private DropDownList groupStyleDropDown;

	private DropDownList itemStyleDropDown;

	private CheckBox playMediaInBrowserCheckbox;

	private Panel[] fieldsToDisplayPanels;

	private System.Web.UI.WebControls.Label[] fieldsToDisplayLabels;

	private TextBox[] fieldsToDisplayTextBoxes;

	private System.Web.UI.WebControls.Label[] fieldsToDisplayErrorMessages;

	private CheckBox feedEnabledCheckbox;

	private System.Web.UI.WebControls.Label feedEnabledLabel;

	private TextBox feedTitleTextBox;

	private System.Web.UI.WebControls.Label feedTitleLabel;

	private TextBox feedDescriptionTextBox;

	private System.Web.UI.WebControls.Label feedDescriptionLabel;

	private ContentByQueryWebPart contentByQueryWebPart;

	private uint numberOfContentToContent;

	private uint numberOfDataViewMapping;

	private uint numberOfDataViewMultiMapping;

	private static string regexFieldGroupName = "FieldGroupName";

	private SortedList fields;

	private SortedList contentTypes;

	private SPList targetList;

	private SPWeb targetWeb;

	private bool shouldDisposeTargetWeb;

	private bool feedEnableSet;

	private bool feedEnable;

	private static string regexTokenName = "TokenName";

	private static string regexFileName = "FileName";

	internal static string regexFieldName = "FieldName";

	internal static string regexGroupName = "GroupName";

	private static Regex slotNameRegex = new Regex("(?<TokenName>.+)_(?<FileName>.+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static Regex fieldGroupNameRegex = new Regex("(?<FieldName>[^\\[]+)\\[(?<GroupName>.+)\\]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private string[][] cachedFilterOperators;

	private static bool WebPartIsInLayoutsPage
	{
		get
		{
			if (SPUtility.CheckForCustomToolpane(CommonUtilities.CurrentUri.AbsoluteUri) && PublishingWeb.IsPublishingWeb(SPContext.Current.Web))
			{
				return CommonUtilities.IsLayoutsPage(HttpContext.Current.Request.Form["MSOTlPn_Uri"]);
			}
			return false;
		}
	}

	private string[][] filterOperators
	{
		get
		{
			if (cachedFilterOperators == null)
			{
				string[][] array = new string[10][]
				{
					new string[2]
					{
						Resources.GetString("CbqFilterEqualToLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Eq.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterNotEqualToLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Neq.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterGreaterThanLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Gt.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterGreaterThanOrEqualToLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Geq.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterLessThanLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Lt.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterLessThanOrEqualToLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Leq.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterBeginsWithLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.BeginsWith.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterContainsLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.Contains.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterContainsAnyLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.ContainsAny.ToString()
					},
					new string[2]
					{
						Resources.GetString("CbqFilterContainsAllLabel"),
						ContentByQueryWebPart.FilterFieldQueryOperator.ContainsAll.ToString()
					}
				};
				cachedFilterOperators = array;
			}
			return cachedFilterOperators;
		}
	}

	private void setFilterField1(string filterField)
	{
		contentByQueryWebPart.FilterField1 = filterField;
	}

	private void setFilterType1(string filterType)
	{
		contentByQueryWebPart.FilterType1 = filterType;
	}

	private void setFilterOperator1(ContentByQueryWebPart.FilterFieldQueryOperator filterOperator)
	{
		contentByQueryWebPart.FilterOperator1 = filterOperator;
	}

	private void setFilterValue1(string filterValue, bool isCustomValue, bool includeChildren)
	{
		contentByQueryWebPart.FilterDisplayValue1 = filterValue;
		contentByQueryWebPart.Filter1IsCustomValue = isCustomValue;
		contentByQueryWebPart.FilterIncludeChildren1 = includeChildren;
		contentByQueryWebPart.FilterValue1 = setFilterValueHelper(filterValue, contentByQueryWebPart.FilterType1, isCustomValue, filter1ErrorMessage);
	}

	private void setFilterField2(string filterField)
	{
		contentByQueryWebPart.FilterField2 = filterField;
	}

	private void setFilterType2(string filterType)
	{
		contentByQueryWebPart.FilterType2 = filterType;
	}

	private void setFilterOperator2(ContentByQueryWebPart.FilterFieldQueryOperator filterOperator)
	{
		contentByQueryWebPart.FilterOperator2 = filterOperator;
	}

	private void setFilterValue2(string filterValue, bool isCustomValue, bool includeChildren)
	{
		contentByQueryWebPart.FilterDisplayValue2 = filterValue;
		contentByQueryWebPart.Filter2IsCustomValue = isCustomValue;
		contentByQueryWebPart.FilterIncludeChildren2 = includeChildren;
		contentByQueryWebPart.FilterValue2 = setFilterValueHelper(filterValue, contentByQueryWebPart.FilterType2, isCustomValue, filter2ErrorMessage);
	}

	private void setFilterField3(string filterField)
	{
		contentByQueryWebPart.FilterField3 = filterField;
	}

	private void setFilterType3(string filterType)
	{
		contentByQueryWebPart.FilterType3 = filterType;
	}

	private void setFilterOperator3(ContentByQueryWebPart.FilterFieldQueryOperator filterOperator)
	{
		contentByQueryWebPart.FilterOperator3 = filterOperator;
	}

	private void setFilterValue3(string filterValue, bool isCustomValue, bool includeChildren)
	{
		contentByQueryWebPart.FilterDisplayValue3 = filterValue;
		contentByQueryWebPart.Filter3IsCustomValue = isCustomValue;
		contentByQueryWebPart.FilterIncludeChildren3 = includeChildren;
		contentByQueryWebPart.FilterValue3 = setFilterValueHelper(filterValue, contentByQueryWebPart.FilterType3, isCustomValue, filter3ErrorMessage);
	}

	private string setFilterValueHelper(string filterValue, string filterType, bool isCustomValue, System.Web.UI.WebControls.Label filterErrorMessage)
	{
		//IL_00cf: Expected O, but got Unknown
		string result = filterValue;
		bool flag = true;
		if (isCustomValue)
		{
			if (!isPageFieldValue(filterValue) && !ContentByQueryWebPart.isQueryString(filterValue))
			{
				if (!filterType.Equals("DateTime", StringComparison.OrdinalIgnoreCase))
				{
					showCBQErrorMessage(filterErrorMessage, errorCustomValue);
				}
				try
				{
					Convert.ToDouble(filterValue, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					showCBQErrorMessage(filterErrorMessage, errorCustomValue);
				}
				catch (OverflowException)
				{
					showCBQErrorMessage(filterErrorMessage, errorCustomValue);
				}
			}
		}
		else if ((filterType.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase) || filterType.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase)) && string.IsNullOrEmpty(filterValue))
		{
			if (string.IsNullOrEmpty(filterValue))
			{
				showCBQErrorMessage(filterErrorMessage, Resources.GetString("CBQEMMFilterEmpty"));
			}
			flag = false;
		}
		checked
		{
			if (flag && isPageFieldValue(filterValue))
			{
				try
				{
					result = replacePageFieldNameWithFieldGuid(filterValue, filterType, isCustomValue);
					numberOfContentToContent++;
				}
				catch (WebPartPageUserException ex3)
				{
					WebPartPageUserException ex4 = ex3;
					showCBQErrorMessage(filterErrorMessage, ((Exception)(object)ex4).Message);
				}
			}
			filterErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
			return result;
		}
	}

	private void showCBQErrorMessage(System.Web.UI.WebControls.Label filterErrorMessage, string errorMessage)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		filterErrorMessage.Text = SPHttpUtility.HtmlEncode(errorMessage);
		filterErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "inline");
		filterErrorMessage.Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
		if (isOnPreRender)
		{
			((ToolPart)this).ErrorText = errorMessage;
			return;
		}
		throw new WebPartPageUserException(errorCBQGeneral);
	}

	private SPFieldCollection GetCurrentFields()
	{
		if (targetWeb != null)
		{
			return targetWeb.AvailableFields;
		}
		if (targetList != null)
		{
			return targetList.Fields;
		}
		return SPContext.Current.Web.AvailableFields;
	}

	private SPListTemplateCollection GetCurrentListTemplates()
	{
		if (targetWeb != null)
		{
			return targetWeb.ListTemplates;
		}
		if (targetList != null)
		{
			return targetList.ParentWeb.ListTemplates;
		}
		return SPContext.Current.Web.ListTemplates;
	}

	internal static string getWSSIdFromTaxIds(string input, string filterField, bool includeChildren, SPFieldCollection collection, bool operatorIsContainsAll)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		SPField val = null;
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		try
		{
			Guid guid = new Guid(filterField);
			val = collection[guid];
		}
		catch (FormatException)
		{
			val = collection.GetFieldByInternalName(filterField);
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
		string[] array = input.Split(';');
		SPSite site = SPContext.Current.Site;
		if (val.Id != ContentByQueryWebPartConstants.catchAllId)
		{
			if (val is TaxonomyField { TermSetId: var termSetId, SspId: var sspId } taxonomyField)
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split('|');
					if (array3.Length == 2)
					{
						Guid termId = new Guid(array3[1]);
						int[] wssIds = ((!taxonomyField.IsKeyword) ? TaxonomyField.GetWssIdsOfTerm(site, sspId, termSetId, termId, includeChildren, 500) : TaxonomyField.GetWssIdsOfKeywordTerm(site, termId, 500));
						addWssIdIntoString(stringBuilder, wssIds);
					}
				}
			}
		}
		else
		{
			string[] array4 = array;
			foreach (string text2 in array4)
			{
				string[] array5 = text2.Split('|');
				if (array5.Length != 2)
				{
					continue;
				}
				Guid termId2 = new Guid(array5[1]);
				int[] wssIdsOfKeywordTerm = TaxonomyField.GetWssIdsOfKeywordTerm(site, termId2, 500);
				addWssIdIntoString(stringBuilder, wssIdsOfKeywordTerm);
				TaxonomySession taxonomySession = new TaxonomySession(site);
				Term term = taxonomySession.GetTerm(termId2);
				if (term == null)
				{
					continue;
				}
				foreach (TermSet termSet in term.TermSets)
				{
					wssIdsOfKeywordTerm = TaxonomyField.GetWssIdsOfTerm(site, termSet.TermStore.Id, termSet.Id, termId2, includeChildren, 500);
					addWssIdIntoString(stringBuilder, wssIdsOfKeywordTerm);
				}
				if (operatorIsContainsAll)
				{
					stringBuilder.Append("^");
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static void addWssIdIntoString(StringBuilder sb, int[] wssIds)
	{
		NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
		if (wssIds.Length == 0)
		{
			addFieldIntoString(sb, "0", ";");
			return;
		}
		foreach (int num in wssIds)
		{
			addFieldIntoString(sb, Convert.ToString(num, numberFormatInfo), ";");
		}
	}

	private static bool isPageFieldValue(string value)
	{
		if (value != null)
		{
			return ContentByQueryWebPartConstants.pageFieldValueRegex.IsMatch(value.Trim());
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((Part)(object)this).Title = toolPartTitle;
		contentByQueryWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as ContentByQueryWebPart;
		if (contentByQueryWebPart == null)
		{
			throw new ContentByQueryWebPartException(Resources.GetString("ErrorCbqWrongWebpart"));
		}
		((ToolPart)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(((Control)(object)this).Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15);
		isOnPreRender = true;
		populateCBQControls();
		isOnPreRender = false;
		createClientScripts();
		applyStateField(configureQuerySection, "configureQuery");
		applyStateField(configureLayoutSection, "configureLayout");
		if (shouldDisposeTargetWeb)
		{
			ContentByQueryWebPart.DisposeWeb((targetWeb != null) ? targetWeb : targetList.Lists.Web);
		}
		((EditorPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new ContentByQueryWebPartException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		((Part)(object)this).Title = ((Part)(object)this).Title;
		((Control)this).OnLoad(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
		((ToolPart)this).ApplyChanges();
		ApplySourceControlGroupChanges(supressExceptions: false, out var _);
		ApplyListTypeControlGroupChanges();
		ApplyContentTypeControlGroupChanges();
		ApplyAdditionalFiltersControlGroupChanges();
		ApplyGroupingAndSortingControlGroupChanges();
		ApplyAudienceTargetingOptionChanges();
		ApplyFilterByContextTermChanges();
		ApplyStylesControlGroupChanges();
		ApplyFieldsToDisplayControlGroupChanges();
		ApplyFeedControlGroupChanges();
		if (shouldDisposeTargetWeb)
		{
			ContentByQueryWebPart.DisposeWeb((targetWeb != null) ? targetWeb : targetList.Lists.Web);
		}
	}

	private void ApplyAudienceTargetingOptionChanges()
	{
		if (filterAudiencesCheckBox != null)
		{
			contentByQueryWebPart.FilterByAudience = filterAudiencesCheckBox.Checked;
		}
		if (filterAudiencesUntargetedCheckBox != null)
		{
			contentByQueryWebPart.ShowUntargetedItems = filterAudiencesUntargetedCheckBox.Checked;
		}
	}

	private void ApplyFilterByContextTermChanges()
	{
		if (filterByContextTermCheckBox != null)
		{
			contentByQueryWebPart.FilterByContextTerm = filterByContextTermCheckBox.Checked;
		}
	}

	private string getFieldBaseType(string fieldName)
	{
		SPField val = null;
		try
		{
			Guid guid = new Guid(fieldName);
			val = GetCurrentFields()[guid];
		}
		catch (FormatException)
		{
			try
			{
				val = GetCurrentFields().GetFieldByInternalName(fieldName);
			}
			catch (ArgumentException)
			{
			}
		}
		if (val != null)
		{
			return getFieldBaseType(val);
		}
		return string.Empty;
	}

	private static string getFieldBaseType(SPField field)
	{
		string result = field.FieldTypeDefinition.BaseRenderingTypeName;
		if (string.Compare(field.TypeAsString, "User", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = field.TypeAsString;
		}
		return result;
	}

	private string getFieldType(string fieldName)
	{
		SPField val = null;
		try
		{
			Guid guid = new Guid(fieldName);
			val = GetCurrentFields()[guid];
		}
		catch (FormatException)
		{
			try
			{
				val = GetCurrentFields().GetFieldByInternalName(fieldName);
			}
			catch (ArgumentException)
			{
			}
		}
		if (val != null)
		{
			if (val.Id != ContentByQueryWebPartConstants.catchAllId)
			{
				if (val is TaxonomyField taxonomyField)
				{
					if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
					{
						return "TaxonomyFieldTypeMulti";
					}
					return "TaxonomyFieldType";
				}
				return val.TypeAsString;
			}
			return "TaxonomyFieldTypeMulti";
		}
		return string.Empty;
	}

	private void ApplyGroupingAndSortingControlGroupChanges()
	{
		contentByQueryWebPart.GroupBy = groupItemsByDropDown.Value;
		contentByQueryWebPart.GroupByFieldType = getFieldType(groupItemsByDropDown.Value);
		if (showGroupsInAscOrderRadioButton.Checked)
		{
			contentByQueryWebPart.GroupByDirection = ContentByQueryWebPart.SortDirection.Asc;
		}
		else
		{
			contentByQueryWebPart.GroupByDirection = ContentByQueryWebPart.SortDirection.Desc;
		}
		contentByQueryWebPart.DisplayColumns = int.Parse(numberOfColumnsDropDown.SelectedValue, CultureInfo.InvariantCulture);
		contentByQueryWebPart.SortBy = sortItemsByDropDown.Value;
		contentByQueryWebPart.SortByFieldType = getFieldType(sortItemsByDropDown.Value);
		if (showItemsInAscOrderRadioButton.Checked)
		{
			contentByQueryWebPart.SortByDirection = ContentByQueryWebPart.SortDirection.Asc;
		}
		else
		{
			contentByQueryWebPart.SortByDirection = ContentByQueryWebPart.SortDirection.Desc;
		}
		if (limitNumberOfItemsCheckBox.Checked)
		{
			try
			{
				contentByQueryWebPart.ItemLimit = int.Parse(itemLimitTextBox.Text, CultureInfo.InvariantCulture);
				return;
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(913274674u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Attempt to set invalid CBQ item limit {0}", ex.Message);
				return;
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(913274675u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Attempt to set invalid CBQ item limit {0}", ex2.Message);
				return;
			}
			catch (OverflowException ex3)
			{
				ULS.SendTraceTag(913274676u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Attempt to set invalid CBQ item limit {0}", ex3.Message);
				return;
			}
		}
		contentByQueryWebPart.ItemLimit = -1;
	}

	private void ApplyStylesControlGroupChanges()
	{
		if (itemStyleDropDown.SelectedItem != null)
		{
			contentByQueryWebPart.ItemStyle = itemStyleDropDown.SelectedValue;
		}
		if (groupStyleDropDown.SelectedItem != null)
		{
			contentByQueryWebPart.GroupStyle = groupStyleDropDown.SelectedValue;
		}
		contentByQueryWebPart.PlayMediaInBrowser = playMediaInBrowserCheckbox.Checked;
	}

	private void ApplyFieldsToDisplayControlGroupChanges()
	{
		//IL_00c9: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		ArrayList allSlotNames = contentByQueryWebPart.AllSlotNames;
		int count = allSlotNames.Count;
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		numberOfDataViewMapping = 0u;
		numberOfDataViewMultiMapping = 0u;
		string selectedValue = itemStyleDropDown.SelectedValue;
		ArrayList arrayList = contentByQueryWebPart.SlotNamesOfAllItemStyles[selectedValue] as ArrayList;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			string text = fieldsToDisplayTextBoxes[i].Text;
			string text2 = allSlotNames[i] as string;
			bool isShown = arrayList.Contains(text2);
			string empty = string.Empty;
			try
			{
				empty = getDataMappingFromInput(text2, text, stringBuilder, isShown);
				hashtable.Add(text2, empty);
				if ("LinkUrl".Equals(text2))
				{
					contentByQueryWebPart.UseCopyUtil = string.IsNullOrEmpty(empty);
				}
			}
			catch (WebPartPageUserException ex)
			{
				WebPartPageUserException ex2 = ex;
				fieldsToDisplayErrorMessages[i].Text = SPHttpUtility.HtmlEncode(((Exception)(object)ex2).Message);
				fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.Display, "inline");
				fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
				throw new WebPartPageUserException(errorCBQGeneral);
			}
			fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.Display, "none");
		}
		Hashtable stringAsHashTable = getStringAsHashTable(contentByQueryWebPart.DataMappings, '|', ':');
		addTableIntoTable(hashtable, stringAsHashTable);
		contentByQueryWebPart.DataMappings = getHashTableAsString(stringAsHashTable, ":", "|");
		contentByQueryWebPart.DataMappingViewFields = stringBuilder.ToString();
	}

	private void ApplyFeedControlGroupChanges()
	{
		contentByQueryWebPart.FeedEnabled = feedEnabledCheckbox.Checked;
		contentByQueryWebPart.FeedTitle = feedTitleTextBox.Text;
		contentByQueryWebPart.FeedDescription = feedDescriptionTextBox.Text;
	}

	private void ApplyAdditionalFiltersControlGroupChanges()
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		numberOfContentToContent = 0u;
		ApplyFilterTriplet(filter1FieldDropDown, getFieldType(filter1FieldDropDown.Value), getFieldBaseType(filter1FieldDropDown.Value), filter1OperatorDropDown, filter1ValueTextBox, filter1DateValueRadioButton, filter1DateCustomRadioButton, filter1DateControl, filter1DateCustomTextBox, filter1UserValueRadioButton, filter1UserCustomRadioButton, filter1UserValuePeopleEditor, filter1UserCustomTextBox, filter1BooleanYesRadioButton, filter1BooleanCustomRadioButton, filter1BooleanCustomTextBox, filter1TaxCustomRadioButton, filter1TaxCustomTextBox, filter1IncludeChildrenTaxFieldCheckBox, filter1TaxFieldControl, setFilterField1, setFilterType1, setFilterOperator1, setFilterValue1);
		if (filter1AndRadioButton.Checked)
		{
			contentByQueryWebPart.Filter1ChainingOperator = ContentByQueryWebPart.FilterChainingOperator.And;
		}
		else
		{
			contentByQueryWebPart.Filter1ChainingOperator = ContentByQueryWebPart.FilterChainingOperator.Or;
		}
		ApplyFilterTriplet(filter2FieldDropDown, getFieldType(filter2FieldDropDown.Value), getFieldBaseType(filter2FieldDropDown.Value), filter2OperatorDropDown, filter2ValueTextBox, filter2DateValueRadioButton, filter2DateCustomRadioButton, filter2DateControl, filter2DateCustomTextBox, filter2UserValueRadioButton, filter2UserCustomRadioButton, filter2UserValuePeopleEditor, filter2UserCustomTextBox, filter2BooleanYesRadioButton, filter2BooleanCustomRadioButton, filter2BooleanCustomTextBox, filter2TaxCustomRadioButton, filter2TaxCustomTextBox, filter2IncludeChildrenTaxFieldCheckBox, filter2TaxFieldControl, setFilterField2, setFilterType2, setFilterOperator2, setFilterValue2);
		if (filter2AndRadioButton.Checked)
		{
			contentByQueryWebPart.Filter2ChainingOperator = ContentByQueryWebPart.FilterChainingOperator.And;
		}
		else
		{
			contentByQueryWebPart.Filter2ChainingOperator = ContentByQueryWebPart.FilterChainingOperator.Or;
		}
		if (HasMultiValueTaxonomyWithOr(contentByQueryWebPart.Filter1ChainingOperator, contentByQueryWebPart.Filter2ChainingOperator, getFieldType(filter1FieldDropDown.Value), getFieldType(filter2FieldDropDown.Value), getFieldType(filter3FieldDropDown.Value)))
		{
			throw new WebPartPageUserException(errorCBQGeneral);
		}
		ApplyFilterTriplet(filter3FieldDropDown, getFieldType(filter3FieldDropDown.Value), getFieldBaseType(filter3FieldDropDown.Value), filter3OperatorDropDown, filter3ValueTextBox, filter3DateValueRadioButton, filter3DateCustomRadioButton, filter3DateControl, filter3DateCustomTextBox, filter3UserValueRadioButton, filter3UserCustomRadioButton, filter3UserValuePeopleEditor, filter3UserCustomTextBox, filter3BooleanYesRadioButton, filter3BooleanCustomRadioButton, filter3BooleanCustomTextBox, filter3TaxCustomRadioButton, filter3TaxCustomTextBox, filter3IncludeChildrenTaxFieldCheckBox, filter3TaxFieldControl, setFilterField3, setFilterType3, setFilterOperator3, setFilterValue3);
	}

	private static void ApplyFilterTriplet(HtmlSelect filterFieldDropDown, string filterFieldType, string filterFieldBaseType, DropDownList filterOperatorDropDown, TextBox filterValueTextBox, RadioButton filterDateValueRadioButton, RadioButton filterDateCustomRadioButton, DateTimeControl filterDateControl, TextBox filterDateCustomTextBox, RadioButton filterUserValueRadioButton, RadioButton filterUserCustomRadioButton, PeopleEditor filterUserValuePeopleEditor, TextBox filterUserCustomTextBox, RadioButton filterBooleanYesValueRadioButton, RadioButton filterBooleanCustomRadioButton, TextBox filterBooleanCustomTextBox, RadioButton filterTaxCustomRadioButton, TextBox filterTaxCustomTextBox, CheckBox filterIncludeChildrenTaxFieldCheckBox, TaxonomyWebTaggingControl filterTaxFieldControl, SetStringDelegate setFilterField, SetStringDelegate setFilterType, SetFilterOperatorDelegate setFilterOperator, SetValueDelegate setFilterValue)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		setFilterField(filterFieldDropDown.Value);
		if (filterFieldType.Equals("TaxonomyFieldType") || filterFieldType.Equals("TaxonomyFieldTypeMulti"))
		{
			setFilterType(filterFieldType);
		}
		else
		{
			setFilterType(filterFieldBaseType);
		}
		if (!string.IsNullOrEmpty(filterFieldDropDown.Value))
		{
			if (filterOperatorDropDown.SelectedItem != null)
			{
				setFilterOperator((ContentByQueryWebPart.FilterFieldQueryOperator)Enum.Parse(typeof(ContentByQueryWebPart.FilterFieldQueryOperator), filterOperatorDropDown.SelectedItem.Value));
			}
			else
			{
				setFilterOperator(ContentByQueryWebPart.FilterFieldQueryOperator.Eq);
			}
			if (filterFieldBaseType.Equals("DateTime", StringComparison.OrdinalIgnoreCase))
			{
				if (filterDateValueRadioButton.Checked)
				{
					if (!filterDateControl.IsValid)
					{
						throw new WebPartPageUserException("");
					}
					setFilterValue(SPUtility.CreateISO8601DateTimeFromSystemDateTime(filterDateControl.SelectedDate), isCustomValue: false, includeChildren: false);
				}
				else if (filterDateCustomRadioButton.Checked)
				{
					setFilterValue(filterDateCustomTextBox.Text, isCustomValue: true, includeChildren: false);
				}
				else
				{
					setFilterValue("[Today]", isCustomValue: false, includeChildren: false);
				}
			}
			else if (filterFieldBaseType.Equals("User", StringComparison.OrdinalIgnoreCase))
			{
				if (filterUserValueRadioButton.Checked)
				{
					if (!((EntityEditor)filterUserValuePeopleEditor).IsValid)
					{
						throw new WebPartPageUserException("");
					}
					setFilterValue(getUserDisplayName(filterUserValuePeopleEditor), isCustomValue: false, includeChildren: false);
				}
				else if (filterUserCustomRadioButton.Checked)
				{
					setFilterValue(filterUserCustomTextBox.Text, isCustomValue: true, includeChildren: false);
				}
				else
				{
					setFilterValue("[Me]", isCustomValue: false, includeChildren: false);
				}
			}
			else if (filterFieldBaseType.Equals("Boolean", StringComparison.OrdinalIgnoreCase))
			{
				if (filterBooleanCustomRadioButton.Checked)
				{
					setFilterValue(filterBooleanCustomTextBox.Text, isCustomValue: true, includeChildren: false);
				}
				else if (filterBooleanYesValueRadioButton.Checked)
				{
					setFilterValue("1", isCustomValue: false, includeChildren: false);
				}
				else
				{
					setFilterValue("0", isCustomValue: false, includeChildren: false);
				}
			}
			else if (filterFieldType.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase) || filterFieldType.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase))
			{
				bool flag = filterTaxCustomRadioButton.Checked;
				bool includeChildren = filterIncludeChildrenTaxFieldCheckBox.Checked;
				if (flag)
				{
					setFilterValue(filterTaxCustomTextBox.Text, isCustomValue: true, includeChildren);
				}
				else
				{
					setFilterValue(filterTaxFieldControl.Text, isCustomValue: false, includeChildren);
				}
			}
			else
			{
				setFilterValue(filterValueTextBox.Text, isCustomValue: false, includeChildren: false);
			}
		}
		else
		{
			setFilterOperator(ContentByQueryWebPart.FilterFieldQueryOperator.Eq);
			setFilterValue(string.Empty, isCustomValue: false, includeChildren: false);
		}
	}

	private static string getUserDisplayName(PeopleEditor picker)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (((EntityEditor)picker).ResolvedEntities.Count <= 0)
		{
			return string.Empty;
		}
		PickerEntity val = (PickerEntity)((EntityEditor)picker).ResolvedEntities[0];
		object obj = val.EntityData[PeopleEditorEntityDataKeys.UserId];
		return "[" + ((obj != null) ? obj.ToString() : "0") + ";#" + val.Key + "]";
	}

	private void ApplySourceControlGroupChanges(bool supressExceptions, out bool clearInvalidMappings)
	{
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		clearInvalidMappings = false;
		((DataFormWebPart)contentByQueryWebPart).ListName = string.Empty;
		string text = ((Control)(object)this).Page.Request.Form["__EVENTTARGET"];
		string text2 = ((Control)(object)this).Page.Request.Form["__EVENTARGUMENT"];
		if (showItemsFromSiteRadioButton.Checked || (text != null && text.Equals(showItemsFromSiteRadioButton.ClientID)))
		{
			if (!showItemsFromSiteRadioButton.Checked)
			{
				showItemsFromSiteRadioButton.Checked = true;
				showItemsFromSiteTextBox.Text = text2;
				showItemsFromListTextBox.Enabled = false;
				browseListSmtButton.Disabled = true;
				showItemsFromSiteTextBox.Enabled = true;
				browseSiteSmtButton.Disabled = false;
				ClearFilterField();
				clearInvalidMappings = true;
			}
			if (!validateWebUrl(showItemsFromSiteTextBox.Text, supressExceptions))
			{
				showItemsFromSiteTextBox.Text = SPContext.Current.Web.ServerRelativeUrl;
			}
			contentByQueryWebPart.WebUrl = ContentByQueryWebPart.MakeSiteRelExp(showItemsFromSiteTextBox.Text);
			contentByQueryWebPart.ListGuid = string.Empty;
			showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
			shouldDisposeTargetWeb = false;
			targetWeb = getQueryWeb(out shouldDisposeTargetWeb);
		}
		else if (showItemsFromAllSitesRadioButton.Checked || (text != null && text.Equals(showItemsFromAllSitesRadioButton.ClientID)))
		{
			if (!showItemsFromAllSitesRadioButton.Checked)
			{
				showItemsFromAllSitesRadioButton.Checked = true;
				showItemsFromListTextBox.Enabled = false;
				browseListSmtButton.Disabled = true;
				showItemsFromSiteTextBox.Enabled = false;
				browseSiteSmtButton.Disabled = true;
				ClearFilterField();
				clearInvalidMappings = true;
			}
			contentByQueryWebPart.WebUrl = string.Empty;
			contentByQueryWebPart.ListGuid = string.Empty;
			showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
		else
		{
			if (!showItemsFromListRadioButton.Checked && (text == null || !text.Equals(showItemsFromListRadioButton.ClientID)))
			{
				return;
			}
			string text3 = "/";
			string text4 = (showItemsFromListRadioButton.Checked ? showItemsFromListTextBox.Text : text2);
			text4 = text4.TrimEnd('/', ' ');
			int num = text4.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && checked(num + 1) < text4.Length)
			{
				if (num != 0 && !text4.Equals("_catalogs/masterpage", StringComparison.OrdinalIgnoreCase))
				{
					int num2 = text4.IndexOf("_catalogs/masterpage", StringComparison.OrdinalIgnoreCase);
					text3 = ((num2 <= 0) ? text4.Substring(0, num) : text4.Substring(0, num2));
				}
				if (text3.EndsWith("/Lists", StringComparison.OrdinalIgnoreCase))
				{
					text3 = text3.Substring(0, text3.LastIndexOf("Lists", StringComparison.OrdinalIgnoreCase));
				}
			}
			bool flag = validateWebUrl(text3, supressExceptions);
			SPWeb val = null;
			if (flag)
			{
				val = ContentByQueryWebPart.getWeb(text3, out shouldDisposeTargetWeb);
			}
			else
			{
				val = SPContext.Current.Web;
				text3 = val.ServerRelativeUrl;
				shouldDisposeTargetWeb = false;
			}
			SPList val2 = validateListUrl(val, text4, supressExceptions);
			if (val2 != null)
			{
				targetList = val2;
				contentByQueryWebPart.BaseType = string.Empty;
				contentByQueryWebPart.ServerTemplate = ((Enum)targetList.BaseTemplate).ToString("d");
				contentByQueryWebPart.WebUrl = ContentByQueryWebPart.MakeSiteRelExp(text3);
				contentByQueryWebPart.ListGuid = val2.ID.ToString();
				((DataFormWebPart)contentByQueryWebPart).ListName = getQueryListTitle();
				if (TopicPageUtilities.DoesListContainTaxonomyFields(val2))
				{
					EnableTaxonomyContextControls(enable: true);
				}
				if (!showItemsFromListRadioButton.Checked)
				{
					showItemsFromListTextBox.Text = text2;
					showItemsFromListTextBox.Enabled = true;
					browseListSmtButton.Disabled = false;
					showItemsFromSiteTextBox.Enabled = false;
					browseSiteSmtButton.Disabled = true;
					ClearFilterField();
					clearInvalidMappings = true;
				}
			}
			showItemsFromListRadioButton.Checked = true;
		}
	}

	private void EnableTaxonomyContextControls(bool enable)
	{
		if (filterByContextTermCheckBox != null)
		{
			filterByContextTermCheckBox.Enabled = enable;
			filterByContextTermCheckBoxLabel.Enabled = enable;
			if (enable)
			{
				filterByContextTermCheckBox.Attributes.Remove("disabled");
				filterByContextTermCheckBoxLabel.Attributes.Remove("disabled");
			}
			else
			{
				filterByContextTermCheckBox.Attributes.Add("disabled", "disabled");
				filterByContextTermCheckBoxLabel.Attributes.Add("disabled", "disabled");
			}
		}
	}

	private void ClearFilterField()
	{
		contentByQueryWebPart.FilterField1 = string.Empty;
		contentByQueryWebPart.FilterField2 = string.Empty;
		contentByQueryWebPart.FilterField3 = string.Empty;
		contentByQueryWebPart.FilterValue1 = string.Empty;
		contentByQueryWebPart.FilterValue2 = string.Empty;
		contentByQueryWebPart.FilterValue3 = string.Empty;
		contentByQueryWebPart.FilterType1 = string.Empty;
		contentByQueryWebPart.FilterType2 = string.Empty;
		contentByQueryWebPart.FilterType3 = string.Empty;
		contentByQueryWebPart.FilterDisplayValue1 = string.Empty;
		contentByQueryWebPart.FilterDisplayValue2 = string.Empty;
		contentByQueryWebPart.FilterDisplayValue3 = string.Empty;
	}

	private static bool validateWebUrl(string webUrl, bool supressExceptions)
	{
		//IL_001e: Expected O, but got Unknown
		try
		{
			ContentByQueryWebPart.getWeb(webUrl, out var _);
		}
		catch (ArgumentException e)
		{
			if (supressExceptions)
			{
				return false;
			}
			reportWebUrlInputError(e, webUrl);
		}
		catch (SPException ex)
		{
			SPException e2 = ex;
			if (supressExceptions)
			{
				return false;
			}
			reportWebUrlInputError((Exception)(object)e2, webUrl);
		}
		catch (FileNotFoundException e3)
		{
			if (supressExceptions)
			{
				return false;
			}
			reportWebUrlInputError(e3, webUrl);
		}
		return true;
	}

	private static void reportWebUrlInputError(Exception e, string webUrl)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = SPContext.Current.Web;
		string serverRelativeUrl = web.ServerRelativeUrl;
		ULS.SendTraceTag(929459817u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CBQToolPart: Site url {0} is invalid. {1}", webUrl, e.Message);
		throw new WebPartPageUserException(Resources.GetFormattedString("SiteUrlInputError", serverRelativeUrl));
	}

	private static void reportWebUrlError(Exception e, string webUrl)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(929459818u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: Site URL {0} is invalid {1}", webUrl, e.Message);
		throw new WebPartPageUserException(Resources.GetFormattedString("SiteUrlError"));
	}

	private SPWeb getQueryWeb(out bool shouldDisposeWeb)
	{
		//IL_0065: Expected O, but got Unknown
		SPWeb result = SPContext.Current.Site.RootWeb;
		string webUrl = ContentByQueryWebPart.MakeServerRelUrl(contentByQueryWebPart.WebUrl);
		shouldDisposeWeb = false;
		try
		{
			switch (contentByQueryWebPart.CurrentQueryScope())
			{
			case ContentByQueryWebPart.QueryScope.WebAndBelow:
				result = ContentByQueryWebPart.getWeb(webUrl, out shouldDisposeWeb);
				break;
			case ContentByQueryWebPart.QueryScope.List:
				result = ContentByQueryWebPart.getWeb(webUrl, out shouldDisposeWeb);
				break;
			case ContentByQueryWebPart.QueryScope.SiteCollection:
				break;
			}
		}
		catch (ArgumentException e)
		{
			reportWebUrlError(e, webUrl);
		}
		catch (SPException ex)
		{
			SPException e2 = ex;
			reportWebUrlError((Exception)(object)e2, webUrl);
		}
		catch (FileNotFoundException e3)
		{
			reportWebUrlError(e3, webUrl);
		}
		return result;
	}

	private void closeQueryWeb(SPWeb web)
	{
		if (web != null)
		{
			ContentByQueryWebPart.QueryScope queryScope = contentByQueryWebPart.CurrentQueryScope();
			if (queryScope == ContentByQueryWebPart.QueryScope.WebAndBelow || queryScope == ContentByQueryWebPart.QueryScope.List)
			{
				web.Close();
			}
		}
	}

	private SPList validateListUrl(SPWeb web, string listUrl, bool supressExceptions)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(listUrl))
		{
			ULS.SendTraceTag(1647264u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CBQToolPart: The list url is empty, it may be deleted");
			showCBQErrorMessage(showItemsFromListErrorMessage, Resources.GetFormattedString("ListNameError"));
			return null;
		}
		SPList val = null;
		bool flag = true;
		try
		{
			val = web.GetList(listUrl);
		}
		catch (SPException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		checked
		{
			if (val == null)
			{
				try
				{
					int num = listUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
					if (num >= 0 && num + 1 < listUrl.Length)
					{
						string text = listUrl.Substring(num + 1);
						val = web.Lists[text];
					}
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(929459819u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: The list url {0} is invalid. {1}", listUrl, ex3.Message);
					string text2 = web.ServerRelativeUrl;
					populateShowItemsFromListTextBox();
					flag = false;
					if (supressExceptions)
					{
						return null;
					}
					if (!text2.EndsWith("/", StringComparison.Ordinal))
					{
						text2 += "/";
					}
					throw new WebPartPageUserException(Resources.GetFormattedString("ListNameInputError", text2));
				}
			}
			if (val.HasExternalDataSource)
			{
				populateShowItemsFromListTextBox();
				flag = false;
				if (supressExceptions)
				{
					showItemsFromListErrorMessage.Text = SPHttpUtility.HtmlEncode(showItemsFromListErrorText);
					showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "inline");
					showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.WhiteSpace, "normal");
					return null;
				}
				showCBQErrorMessage(showItemsFromListErrorMessage, showItemsFromListErrorText);
			}
			if (flag)
			{
				showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
			return val;
		}
	}

	private string getQueryListUrl()
	{
		//IL_0085: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = null;
		SPList val2 = null;
		bool shouldDisposeWeb = false;
		try
		{
			val = getQueryWeb(out shouldDisposeWeb);
			if (!string.IsNullOrEmpty(contentByQueryWebPart.ListGuid))
			{
				try
				{
					Guid guid = new Guid(contentByQueryWebPart.ListGuid);
					val2 = val.Lists[guid];
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(929459820u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: {0} is an invalid guid. {1}", contentByQueryWebPart.ListGuid, ex.Message);
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(929459821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: {0} is an invalid guid. {1}", contentByQueryWebPart.ListGuid, ((Exception)(object)ex3).Message);
				}
			}
			if (val2 == null && !string.IsNullOrEmpty(((DataFormWebPart)contentByQueryWebPart).ListName))
			{
				try
				{
					val2 = val.Lists[((DataFormWebPart)contentByQueryWebPart).ListName];
				}
				catch (ArgumentException ex4)
				{
					ULS.SendTraceTag(1718778423u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: No list with name \"{0}\" exists. {1}", contentByQueryWebPart.ListGuid, ex4.Message);
				}
			}
		}
		finally
		{
			if (shouldDisposeWeb)
			{
				closeQueryWeb(val);
			}
		}
		if (val2 == null)
		{
			throw new WebPartPageUserException(Resources.GetFormattedString("ListGuidError"));
		}
		return val2.RootFolder.ServerRelativeUrl;
	}

	private string getQueryListTitle()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = null;
		bool shouldDisposeWeb = false;
		try
		{
			val = getQueryWeb(out shouldDisposeWeb);
			Guid guid = new Guid(contentByQueryWebPart.ListGuid);
			SPList val2 = val.Lists[guid];
			return val2.Title;
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1718778424u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: {0} is an invalid guid. {1}", contentByQueryWebPart.ListGuid, ex.Message);
			throw new WebPartPageUserException(Resources.GetFormattedString("ListGuidError"));
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(1718778425u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CBQToolPart: {0} is an invalid guid. {1}", contentByQueryWebPart.ListGuid, ((Exception)(object)ex3).Message);
			throw new WebPartPageUserException(Resources.GetFormattedString("ListGuidError"));
		}
		finally
		{
			if (shouldDisposeWeb)
			{
				closeQueryWeb(val);
			}
		}
	}

	private void ApplyListTypeControlGroupChanges()
	{
		if (!showItemsFromListRadioButton.Checked)
		{
			string value = showItemsOfListTypeDropDown.Value;
			contentByQueryWebPart.BaseType = string.Empty;
			contentByQueryWebPart.ServerTemplate = value;
		}
	}

	private void ApplyContentTypeControlGroupChanges()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(showItemsOfContentTypeGroupDropDown.Value))
		{
			contentByQueryWebPart.ContentTypeBeginsWithId = "";
			contentByQueryWebPart.ContentTypeName = "";
		}
		else if (showChildrensOfContentTypeCheckbox.Checked)
		{
			contentByQueryWebPart.ContentTypeName = "";
			populateData();
			SPContentType val = (SPContentType)contentTypes[showItemsOfContentTypeDropDown.Value];
			contentByQueryWebPart.ContentTypeBeginsWithId = ((contentByQueryWebPart.CurrentQueryScope() != ContentByQueryWebPart.QueryScope.List) ? ((object)val.Id/*cast due to .constrained prefix*/).ToString() : ((object)val.Parent.Id/*cast due to .constrained prefix*/).ToString());
		}
		else
		{
			contentByQueryWebPart.ContentTypeBeginsWithId = "";
			contentByQueryWebPart.ContentTypeName = showItemsOfContentTypeDropDown.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		createCBQControls();
		initializeCBQControlGroups();
		populateSourceControlGroup();
		filter1TaxFieldControl.WidthCss = "tmt-displang";
		filter2TaxFieldControl.WidthCss = "tmt-displang";
		filter3TaxFieldControl.WidthCss = "tmt-displang";
		((Control)this).CreateChildControls();
	}

	private void createCBQControls()
	{
		Panel panel = new Panel();
		panel.CssClass = "ms-ToolPartSpacing";
		((Control)(object)this).Controls.Add(panel);
		if (!string.IsNullOrEmpty(contentByQueryWebPart.QueryOverride) || !string.IsNullOrEmpty(contentByQueryWebPart.ListsOverride))
		{
			Panel panel2 = new Panel();
			panel2.CssClass = "ms-ToolPaneError";
			panel2.Style.Add(HtmlTextWriterStyle.PaddingTop, "4px");
			System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
			label.Text = SPHttpUtility.HtmlEncode(Resources.GetString("CbqWarningOverride"));
			panel2.Controls.Add(label);
			((Control)(object)this).Controls.Add(panel2);
		}
		createConfigureQuerySectionControls();
		createConfigureLayoutSectionControls();
	}

	private void initializeCBQControlGroups()
	{
		showItemsFromListRadioButton.GroupName = "CBQToolPartShowItemsGroup";
		showItemsFromSiteRadioButton.GroupName = "CBQToolPartShowItemsGroup";
		showItemsFromAllSitesRadioButton.GroupName = "CBQToolPartShowItemsGroup";
		filter1AndRadioButton.GroupName = "CBQToolPartfilter1AndOrGroup";
		filter1OrRadioButton.GroupName = "CBQToolPartfilter1AndOrGroup";
		filter2AndRadioButton.GroupName = "CBQToolPartfilter2AndOrGroup";
		filter2OrRadioButton.GroupName = "CBQToolPartfilter2AndOrGroup";
		filter1DateValueRadioButton.GroupName = "CBQToolPartfilter1DateGroup";
		filter2DateValueRadioButton.GroupName = "CBQToolPartfilter2DateGroup";
		filter3DateValueRadioButton.GroupName = "CBQToolPartfilter3DateGroup";
		filter1DateTodayRadioButton.GroupName = "CBQToolPartfilter1DateGroup";
		filter2DateTodayRadioButton.GroupName = "CBQToolPartfilter2DateGroup";
		filter3DateTodayRadioButton.GroupName = "CBQToolPartfilter3DateGroup";
		filter1DateCustomRadioButton.GroupName = "CBQToolPartfilter1DateGroup";
		filter2DateCustomRadioButton.GroupName = "CBQToolPartfilter2DateGroup";
		filter3DateCustomRadioButton.GroupName = "CBQToolPartfilter3DateGroup";
		filter1UserValueRadioButton.GroupName = "CBQToolPartfilter1UserGroup";
		filter2UserValueRadioButton.GroupName = "CBQToolPartfilter2UserGroup";
		filter3UserValueRadioButton.GroupName = "CBQToolPartfilter3UserGroup";
		filter1UserMeRadioButton.GroupName = "CBQToolPartfilter1UserGroup";
		filter2UserMeRadioButton.GroupName = "CBQToolPartfilter2UserGroup";
		filter3UserMeRadioButton.GroupName = "CBQToolPartfilter3UserGroup";
		filter1UserCustomRadioButton.GroupName = "CBQToolPartfilter1UserGroup";
		filter2UserCustomRadioButton.GroupName = "CBQToolPartfilter2UserGroup";
		filter3UserCustomRadioButton.GroupName = "CBQToolPartfilter3UserGroup";
		filter1BooleanYesRadioButton.GroupName = "CBQToolPartfilter1BooleanGroup";
		filter2BooleanYesRadioButton.GroupName = "CBQToolPartfilter2BooleanGroup";
		filter3BooleanYesRadioButton.GroupName = "CBQToolPartfilter3BooleanGroup";
		filter1BooleanNoRadioButton.GroupName = "CBQToolPartfilter1BooleanGroup";
		filter2BooleanNoRadioButton.GroupName = "CBQToolPartfilter2BooleanGroup";
		filter3BooleanNoRadioButton.GroupName = "CBQToolPartfilter3BooleanGroup";
		filter1BooleanCustomRadioButton.GroupName = "CBQToolPartfilter1BooleanGroup";
		filter2BooleanCustomRadioButton.GroupName = "CBQToolPartfilter2BooleanGroup";
		filter3BooleanCustomRadioButton.GroupName = "CBQToolPartfilter3BooleanGroup";
		filter1TaxValueRadioButton.GroupName = "CBQToolPartfilter1TaxGroup";
		filter2TaxValueRadioButton.GroupName = "CBQToolPartfilter2TaxGroup";
		filter3TaxValueRadioButton.GroupName = "CBQToolPartfilter3TaxGroup";
		filter1TaxCustomRadioButton.GroupName = "CBQToolPartfilter1TaxGroup";
		filter2TaxCustomRadioButton.GroupName = "CBQToolPartfilter2TaxGroup";
		filter3TaxCustomRadioButton.GroupName = "CBQToolPartfilter3TaxGroup";
		showGroupsInAscOrderRadioButton.GroupName = "CBQToolPartshowGroupsInOrderGroup";
		showGroupsInDescOrderRadioButton.GroupName = "CBQToolPartshowGroupsInOrderGroup";
		showItemsInAscOrderRadioButton.GroupName = "CBQToolPartshowItemsInOrderGroup";
		showItemsInDescOrderRadioButton.GroupName = "CBQToolPartshowItemsInOrderGroup";
	}

	private static void addToolPaneControl(Table sectionTable, string label, Control newControl)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		label2.Text = SPHttpUtility.HtmlEncode(label);
		tableCell.Controls.Add(new LiteralControl("<b>"));
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl(":"));
		tableCell.Controls.Add(new LiteralControl("</b>"));
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><div class=\"UserControlGroup\"><nobr>"));
		tableCell.Controls.Add(newControl);
		tableCell.Controls.Add(new LiteralControl("</nobr></div></div>"));
		tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		tableRow.Cells.Add(tableCell);
		sectionTable.Rows.Add(tableRow);
	}

	private void addToolPaneWithHelpControl(Table sectionTable, string label, Panel panel, Image image, Control bodyControl, string sourceID, string clientScript)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		label2.Text = SPHttpUtility.HtmlEncode(label);
		tableCell.Controls.Add(new LiteralControl("<b>"));
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl(":"));
		tableCell.Controls.Add(new LiteralControl("</b>"));
		HyperLink hyperLink = new HyperLink();
		hyperLink.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		image.ID = sourceID + "_HELP_IMAGE";
		image.Attributes.Add("name", image.ClientID);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;&nbsp;&nbsp;"));
		hyperLink.Controls.Add(image);
		hyperLink.Controls.Add(new LiteralControl("&nbsp;"));
		tableCell.Controls.Add(hyperLink);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		hyperLink.ID = sourceID + "_HELP_IMAGEANCHOR";
		hyperLink.Attributes.Add("name", hyperLink.ClientID);
		hyperLink.Attributes.Add("onClick", clientScript);
		tableRow.Cells.Add(tableCell);
		sectionTable.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		panel.ID = sourceID + "_HELP_PANEL";
		panel.Attributes.Add("name", panel.ClientID);
		tableCell2.Controls.Add(panel);
		tableRow2.Cells.Add(tableCell2);
		sectionTable.Rows.Add(tableRow2);
		TableRow tableRow3 = new TableRow();
		TableCell tableCell3 = new TableCell();
		tableCell3.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><div class=\"UserControlGroup\"><nobr>"));
		tableCell3.Controls.Add(bodyControl);
		tableCell3.Controls.Add(new LiteralControl("</nobr></div></div>"));
		tableCell3.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
		image.ImageUrl = "/_layouts/images/helpicon.gif";
		image.Attributes.Add("alt", helpImageOpenText);
		panel.Style.Add(HtmlTextWriterStyle.Display, "none");
		tableRow3.Cells.Add(tableCell3);
		sectionTable.Rows.Add(tableRow3);
	}

	private void createConfigureQuerySectionControls()
	{
		configureQuerySection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, Resources.GetString("ExpandCategoryConfigureQuery"), Resources.GetString("CollapseCategoryConfigureQuery"), Resources.GetString("CategoryConfigureQuery"), "configureQuery", "WSSEndUser_WCMContentQuery", removeUserSectionTitleBorder: false);
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Style["border-collapse"] = "collapse";
		table.Attributes.Add("width", "100%");
		addToolPaneControl(table, sourceLabelText, createSourceControlGroup());
		addToolPaneControl(table, listTypeLabelText, createListTypeControlGroup());
		addToolPaneControl(table, contentTypeLabelText, createContentTypeControlGroup());
		addToolPaneControl(table, audienceTargetingLabelText, createAudienceControlGroup());
		if (TopicPageUtilities.IsFeatureActive(SPContext.Current.Web))
		{
			addToolPaneControl(table, taxonomyContextLabelText, createTaxonomyContextControlGroup());
		}
		createFilterHelpControlGroup();
		addToolPaneWithHelpControl(table, additionalFiltersLabelText, filterHelpPanel, filterHelpImage, createAdditionalFiltersControlGroup(), "CBQFilter", "mso_showFilterHelpHandler()");
		configureQuerySection.Controls.Add(table);
	}

	private Table createSourceControlGroup()
	{
		Table table = new Table();
		table.ID = "souceControlGroup";
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Top;
		showItemsFromAllSitesRadioButton = new RadioButton();
		showItemsFromAllSitesRadioButton.GroupName = "sourceGroup";
		showItemsFromAllSitesRadioButton.ID = "CBQToolPartshowItemsFromAllSitesRadioButton";
		showItemsFromAllSitesRadioButton.Attributes.Add("onClick", "mso_setEnableSourceTextBox()");
		tableCell.Controls.Add(showItemsFromAllSitesRadioButton);
		tableRow.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = SPHttpUtility.HtmlEncode(showItemsFromAllSitesRadioLabelText);
		label.AssociatedControlID = showItemsFromAllSitesRadioButton.ID;
		tableCell2.Controls.Add(label);
		tableRow.Cells.Add(tableCell2);
		table.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell3 = new TableCell();
		tableCell3.VerticalAlign = VerticalAlign.Top;
		showItemsFromSiteRadioButton = new RadioButton();
		showItemsFromSiteRadioButton.GroupName = "sourceGroup";
		showItemsFromSiteRadioButton.ID = "CBQToolPartshowItemsFromSiteRadioButton";
		showItemsFromSiteRadioButton.Attributes.Add("onClick", "mso_setEnableSourceTextBox()");
		tableCell3.Controls.Add(showItemsFromSiteRadioButton);
		tableRow2.Cells.Add(tableCell3);
		TableCell tableCell4 = new TableCell();
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		label2.Text = SPHttpUtility.HtmlEncode(showItemsFromSiteRadioLabelText);
		label2.AssociatedControlID = showItemsFromSiteRadioButton.ID;
		tableCell4.Controls.Add(label2);
		showItemsFromSiteTextBox = new TextBox();
		showItemsFromSiteTextBox.ID = "CBQToolPartshowItemsFromSiteTextBox";
		showItemsFromSiteTextBox.Width = Unit.Pixel(95);
		showItemsFromSiteTextBox.ToolTip = showItemsFromSiteRadioLabelText;
		showItemsFromSiteTextBox.CssClass = "ms-input";
		browseSiteSmtButton = new HtmlInputButton();
		browseSiteSmtButton.Attributes.Add("Title", webSmtButtonAccessibilityLabelText);
		browseSiteSmtButton.ID = "CBQToolPartbrowseSiteSmtButton";
		browseSiteSmtButton.Attributes.Add("onClick", "EnsureScript('PickerTreeDialog.js', typeof(LaunchPickerTreeDialog), mso_launchSiteSmtPicker);");
		browseSiteSmtButton.Value = showPickerBrowseButtonLabelText;
		tableCell4.Controls.Add(new LiteralControl("<div>"));
		tableCell4.Controls.Add(showItemsFromSiteTextBox);
		tableCell4.Controls.Add(browseSiteSmtButton);
		tableCell4.Controls.Add(new LiteralControl("</div>"));
		tableRow2.Cells.Add(tableCell4);
		table.Rows.Add(tableRow2);
		TableRow tableRow3 = new TableRow();
		TableCell tableCell5 = new TableCell();
		tableCell5.VerticalAlign = VerticalAlign.Top;
		showItemsFromListRadioButton = new RadioButton();
		showItemsFromListRadioButton.GroupName = "sourceGroup";
		showItemsFromListRadioButton.ID = "CBQToolPartshowItemsFromListRadioButton";
		showItemsFromListRadioButton.Attributes.Add("onClick", "mso_setEnableSourceTextBox()");
		tableCell5.Controls.Add(showItemsFromListRadioButton);
		tableRow3.Cells.Add(tableCell5);
		TableCell tableCell6 = new TableCell();
		System.Web.UI.WebControls.Label label3 = new System.Web.UI.WebControls.Label();
		label3.Text = SPHttpUtility.HtmlEncode(showItemsFromListRadioLabelText);
		label3.AssociatedControlID = showItemsFromListRadioButton.ID;
		tableCell6.Controls.Add(label3);
		showItemsFromListTextBox = new TextBox();
		showItemsFromListTextBox.ID = "CBQToolPartshowItemsFromListTextBox";
		showItemsFromListTextBox.Width = Unit.Pixel(95);
		showItemsFromListTextBox.ToolTip = showItemsFromListRadioLabelText;
		showItemsFromListTextBox.CssClass = "ms-input";
		browseListSmtButton = new HtmlInputButton();
		browseListSmtButton.Attributes.Add("Title", listSmtButtonAccessibilityLabelText);
		browseListSmtButton.ID = "CBQToolPartbrowseListSmtButton";
		if (SPContext.Current.Web.UIVersion == 4)
		{
			browseListSmtButton.Attributes.Add("onClick", "mso_launchListSmtPicker()");
		}
		else
		{
			browseListSmtButton.Attributes.Add("onClick", "EnsureScript('PickerTreeDialog.js', typeof(LaunchPickerTreeDialog), null);ExecuteOrDelayUntilScriptLoaded(mso_launchListSmtPicker,'PickerTreeDialog.js');");
		}
		browseListSmtButton.Value = showPickerBrowseButtonLabelText;
		tableCell6.Controls.Add(new LiteralControl("<div>"));
		tableCell6.Controls.Add(showItemsFromListTextBox);
		tableCell6.Controls.Add(browseListSmtButton);
		tableCell6.Controls.Add(new LiteralControl("</div>"));
		tableRow3.Cells.Add(tableCell6);
		table.Rows.Add(tableRow3);
		showItemsFromListErrorMessage = new System.Web.UI.WebControls.Label();
		showItemsFromListErrorMessage.ID = "CBQToolPartshowItemsFromListErrorMessage";
		showItemsFromListErrorMessage.Text = SPHttpUtility.HtmlEncode(string.Empty);
		showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Width, "100%");
		showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Color, "Red");
		showItemsFromListErrorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
		TableRow tableRow4 = new TableRow();
		TableCell tableCell7 = new TableCell();
		tableCell7.Controls.Add(showItemsFromListErrorMessage);
		tableCell7.Attributes.Add("colspan", "2");
		tableRow4.Cells.Add(tableCell7);
		table.Rows.Add(tableRow4);
		return table;
	}

	private Table createListTypeControlGroup()
	{
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		Panel panel = new Panel();
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		showItemsOfListTypeDropDown = new HtmlSelect();
		showItemsOfListTypeDropDown.ID = "CBQToolPartshowItemsOfListTypeDropDown";
		showItemsOfListTypeDropDown.Attributes.Add("onChange", "mso_UpdateContentTypeGroup();");
		showItemsOfListTypeDropDown.Style.Add(HtmlTextWriterStyle.Width, "100%");
		label.Text = SPHttpUtility.HtmlEncode(showItemsFromThisListTypeLabelText);
		label.AssociatedControlID = showItemsOfListTypeDropDown.ID;
		if (!string.IsNullOrEmpty(contentByQueryWebPart.ListsOverride))
		{
			label.Enabled = false;
			showItemsOfListTypeDropDown.Disabled = true;
		}
		table.Rows.Add(tableRow);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(label);
		tableCell.Controls.Add(panel);
		panel.Controls.Add(showItemsOfListTypeDropDown);
		return table;
	}

	private Table createContentTypeControlGroup()
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		showItemsOfContentTypeGroupDropDown = new HtmlSelect();
		showItemsOfContentTypeGroupDropDown.ID = "CBQToolPartshowItemsOfContentTypeGroupDropDown";
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		showItemsOfContentTypeDropDown = new HtmlSelect();
		showItemsOfContentTypeDropDown.ID = "CBQToolPartshowItemsOfContentTypeDropDown";
		label2.Text = SPHttpUtility.HtmlEncode(showItemsFromThisContentTypeLabelText);
		label2.AssociatedControlID = showItemsOfContentTypeDropDown.ID;
		label.Text = SPHttpUtility.HtmlEncode(showItemsFromThisContentTypeGroupLabelText);
		label.AssociatedControlID = showItemsOfContentTypeGroupDropDown.ID;
		showItemsOfContentTypeDropDown.Attributes.Add("onChange", "mso_UpdateQueryDropDown()");
		showItemsOfContentTypeGroupDropDown.Attributes.Add("onChange", "mso_UpdateContentType();");
		tableCell.Controls.Add(label);
		tableCell.Controls.Add(new LiteralControl("<div>"));
		tableCell.Controls.Add(showItemsOfContentTypeGroupDropDown);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl("<div>"));
		tableCell.Controls.Add(showItemsOfContentTypeDropDown);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		if (!string.IsNullOrEmpty(contentByQueryWebPart.QueryOverride))
		{
			label.Enabled = false;
			showItemsOfContentTypeGroupDropDown.Disabled = true;
			label2.Enabled = false;
			showItemsOfContentTypeDropDown.Disabled = true;
		}
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		table.Rows.Add(tableRow2);
		TableCell tableCell2 = new TableCell();
		tableCell2.Width = Unit.Pixel(10);
		tableRow2.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		tableRow2.Cells.Add(tableCell3);
		Table table2 = new Table();
		tableCell3.Controls.Add(table2);
		table2.Rows.Add(createBooleanControlGroupContainer(out showChildrensOfContentTypeCheckbox, "CBQToolPartcontentTypeChildrens", out showChildrensOfContentTypeLabel, showChildrenFromThisContentTypeLabelText));
		return table;
	}

	private Table createAudienceControlGroup()
	{
		Table table = new Table();
		TableRow row = createBooleanControlGroupContainer(out filterAudiencesCheckBox, "CBQToolPartfilterByAudienceCheckbox", out filterAudiencesLabel, Resources.GetString("SummaryLinkToolPartAudieneEnableText"));
		filterAudiencesCheckBox.Attributes.Add("onclick", "checkAudience()");
		table.Rows.Add(row);
		TableRow row2 = createBooleanControlGroupContainer(out filterAudiencesUntargetedCheckBox, "CBQToolPartfilterByAudienceUntargetedCheckbox", out filterAudiencesUntargetedLabel, Resources.GetString("SummaryLinkToolPartShowUntargetedAudieneText"));
		table.Rows.Add(row2);
		return table;
	}

	private Table createTaxonomyContextControlGroup()
	{
		Table table = new Table();
		TableRow row = createBooleanControlGroupContainer(out filterByContextTermCheckBox, "CBQToolPartapplyContextTermCheckBox", out filterByContextTermCheckBoxLabel, Resources.GetString("CbqFilterByContextTermCheckboxLabel"));
		table.Rows.Add(row);
		EnableTaxonomyContextControls(enable: false);
		return table;
	}

	private void createFilterHelpControlGroup()
	{
		filterHelpPanel = new Panel();
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FFF9BD");
		tableCell.Style.Add(HtmlTextWriterStyle.PaddingLeft, "5px");
		tableCell.Style.Add(HtmlTextWriterStyle.PaddingRight, "5px");
		tableCell.Style.Add(HtmlTextWriterStyle.Display, "inline");
		tableCell.Style.Add(HtmlTextWriterStyle.FontSize, "smaller");
		tableCell.Controls.Add(new LiteralControl("<div>"));
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Style.Add(HtmlTextWriterStyle.Display, "list-item");
		label.Text = SPHttpUtility.HtmlEncode(filterHelpLabelText1);
		tableCell.Controls.Add(label);
		tableCell.Controls.Add(new LiteralControl("<br>"));
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		label2.Style.Add(HtmlTextWriterStyle.Display, "list-item");
		label2.Text = SPHttpUtility.HtmlEncode(filterHelpLabelText2);
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl("<br>"));
		System.Web.UI.WebControls.Label label3 = new System.Web.UI.WebControls.Label();
		label3.Style.Add(HtmlTextWriterStyle.Display, "list-item");
		label3.Text = SPHttpUtility.HtmlEncode(filterHelpLabelText3);
		tableCell.Controls.Add(label3);
		tableCell.Controls.Add(new LiteralControl("<br>"));
		System.Web.UI.WebControls.Label label4 = new System.Web.UI.WebControls.Label();
		label4.Style.Add(HtmlTextWriterStyle.Display, "list-item");
		label4.Text = SPHttpUtility.HtmlEncode(filterHelpLabelText4);
		tableCell.Controls.Add(label4);
		tableCell.Controls.Add(new LiteralControl("<br>"));
		System.Web.UI.WebControls.Label label5 = new System.Web.UI.WebControls.Label();
		label5.Style.Add(HtmlTextWriterStyle.Display, "list-item");
		label5.Text = SPHttpUtility.HtmlEncode(filterHelpLabelText5);
		tableCell.Controls.Add(label5);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		filterHelpPanel.Controls.Add(table);
		filterHelpImage = new Image();
	}

	private void createDataViewMappingHelpControlGroup()
	{
		dataViewMappingHelpPanel = new Panel();
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FFF9BD");
		tableCell.Style.Add(HtmlTextWriterStyle.PaddingLeft, "5px");
		tableCell.Style.Add(HtmlTextWriterStyle.PaddingRight, "5px");
		tableCell.Style.Add(HtmlTextWriterStyle.Display, "inline");
		tableCell.Style.Add(HtmlTextWriterStyle.FontSize, "smaller");
		tableCell.Controls.Add(new LiteralControl("<div>"));
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = SPHttpUtility.HtmlEncode(dataViewMappingHelpLabelText1);
		tableCell.Controls.Add(label);
		tableCell.Controls.Add(new LiteralControl("<br><br>"));
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		label2.Text = SPHttpUtility.HtmlEncode(dataViewMappingHelpLabelText2);
		tableCell.Controls.Add(label2);
		tableCell.Controls.Add(new LiteralControl("<br>"));
		HyperLink hyperLink = new HyperLink();
		hyperLink.Style.Add(HtmlTextWriterStyle.Cursor, "hand");
		hyperLink.Style.Add(HtmlTextWriterStyle.TextDecoration, "underline");
		System.Web.UI.WebControls.Label label3 = new System.Web.UI.WebControls.Label();
		label3.Text = SPHttpUtility.HtmlEncode(dataViewMappingHelpLabelText3);
		hyperLink.Controls.Add(label3);
		hyperLink.Attributes.Add("onClick", "mso_showSiteColumnGalleryHandler()");
		hyperLink.Style.Add(HtmlTextWriterStyle.Color, "Blue");
		tableCell.Controls.Add(hyperLink);
		tableCell.Controls.Add(new LiteralControl("<br><br>"));
		System.Web.UI.WebControls.Label label4 = new System.Web.UI.WebControls.Label();
		label4.Text = SPHttpUtility.HtmlEncode(dataViewMappingHelpLabelText4);
		tableCell.Controls.Add(label4);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		dataViewMappingHelpPanel.Controls.Add(table);
		dataViewMappingHelpImage = new Image();
	}

	private Table createAdditionalFiltersControlGroup()
	{
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		bool flag = !string.IsNullOrEmpty(contentByQueryWebPart.QueryOverride);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = SPHttpUtility.HtmlEncode(showItemsWhenLabelText);
		label.Enabled = !flag;
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(createFilterTripletControlGroup(out filter1FieldDropDown, "CBQToolPartfilter1FieldDropDown", out filter1OperatorDropDown, "CBQToolPartfilter1OperatorDropDown", out filter1ValueTextBox, "CBQToolPartfilter1ValueTextBox", out filter1DateDiv, "CBQToolPartfilter1DateDiv", out filter1DateTodayRadioButton, "CBQToolPartfilter1DateTodayRadioButton", out filter1DateValueRadioButton, "CBQToolPartfilter1DateValueRadioButton", out filter1DateCustomRadioButton, "CBQToolPartfilter1DateCustomRadioButton", out filter1DateControl, "CBQToolPartfilter1DateControl", out filter1DateCustomTextBox, "CBQToolPartfilter1DateCustomTextBox", out filter1UserDiv, "CBQToolPartfilter1UserDiv", out filter1UserMeRadioButton, "CBQToolPartfilter1UserMeRadioButton", out filter1UserValueRadioButton, "CBQToolPartfilter1UserValueRadioButton", out filter1UserCustomRadioButton, "CBQToolPartfilter1UserCustomRadioButton", out filter1UserValuePeopleEditor, "CBQToolPartfilter1UserValuePeopleEditor", out filter1UserCustomTextBox, "CBQToolPartfilter1UserCustomTextBox", out filter1BooleanDiv, "CBQToolPartfilter1BooleanDiv", out filter1BooleanYesRadioButton, "CBQToolPartfilter1BooleanYesRadioButton", out filter1BooleanNoRadioButton, "CBQToolPartfilter1BooleanNoRadioButton", out filter1BooleanCustomRadioButton, "CBQToolPartfilter1BooleanCustomRadioButton", out filter1BooleanCustomTextBox, "CBQToolPartfilter1BooleanCustomTextBox", out filter1TaxDiv, "CBQToolPartfilter1TaxDiv", out filter1TaxValueRadioButton, "CBQToolPartfilter1TaxValueRadioButton", out filter1TaxCustomRadioButton, "CBQToolPartfilter1TaxCustomRadioButton", out filter1TaxFieldControl, "CBQToolPartfilter1TaxFieldControl", out filter1TaxCustomTextBox, "CBQToolPartfilter1TaxCustomTextBox", out filter1IncludeChildrenTaxFieldDiv, "CBQToolPartfilter1IncludeChildrenTaxFieldDiv", out filter1IncludeChildrenTaxFieldCheckBox, "CBQToolPartfilter1IncludeChildrenTaxFieldCheckBox", out filter1ErrorMessage, "CBQToolPartfilter1ErrorMessage", 1, flag));
		tableRow2.Cells.Add(tableCell2);
		table.Rows.Add(tableRow2);
		table.Rows.Add(createFilterAndOrRow(out filter1AndRadioButton, "CBQToolPartfilter1AndRadioButton", out filter1OrRadioButton, "CBQToolPartfilter1OrRadioButton", flag));
		TableRow tableRow3 = new TableRow();
		TableCell tableCell3 = new TableCell();
		tableCell3.Controls.Add(createFilterTripletControlGroup(out filter2FieldDropDown, "CBQToolPartfilter2FieldDropDown", out filter2OperatorDropDown, "CBQToolPartfilter2OperatorDropDown", out filter2ValueTextBox, "CBQToolPartfilter2ValueTextBox", out filter2DateDiv, "CBQToolPartfilter2DateDiv", out filter2DateTodayRadioButton, "CBQToolPartfilter2DateTodayRadioButton", out filter2DateValueRadioButton, "CBQToolPartfilter2DateValueRadioButton", out filter2DateCustomRadioButton, "CBQToolPartfilter2DateCustomRadioButton", out filter2DateControl, "CBQToolPartfilter2DateControl", out filter2DateCustomTextBox, "CBQToolPartfilter2DateCustomTextBox", out filter2UserDiv, "CBQToolPartfilter2UserDiv", out filter2UserMeRadioButton, "CBQToolPartfilter2UserMeRadioButton", out filter2UserValueRadioButton, "CBQToolPartfilter2UserValueRadioButton", out filter2UserCustomRadioButton, "CBQToolPartfilter2UserCustomRadioButton", out filter2UserValuePeopleEditor, "CBQToolPartfilter2UserValuePeopleEditor", out filter2UserCustomTextBox, "CBQToolPartfilter2UserCustomTextBox", out filter2BooleanDiv, "CBQToolPartfilter2BooleanDiv", out filter2BooleanYesRadioButton, "CBQToolPartfilter2BooleanYesRadioButton", out filter2BooleanNoRadioButton, "CBQToolPartfilter2BooleanNoRadioButton", out filter2BooleanCustomRadioButton, "CBQToolPartfilter2BooleanCustomRadioButton", out filter2BooleanCustomTextBox, "CBQToolPartfilter2BooleanCustomTextBox", out filter2TaxDiv, "CBQToolPartfilter2TaxDiv", out filter2TaxValueRadioButton, "CBQToolPartfilter2TaxValueRadioButton", out filter2TaxCustomRadioButton, "CBQToolPartfilter2TaxCustomRadioButton", out filter2TaxFieldControl, "CBQToolPartfilter2TaxFieldControl", out filter2TaxCustomTextBox, "CBQToolPartfilter2TaxCustomTextBox", out filter2IncludeChildrenTaxFieldDiv, "CBQToolPartfilter2IncludeChildrenTaxFieldDiv", out filter2IncludeChildrenTaxFieldCheckBox, "CBQToolPartfilter2IncludeChildrenTaxFieldCheckBox", out filter2ErrorMessage, "CBQToolPartfilter2ErrorMessage", 2, flag));
		tableRow3.Cells.Add(tableCell3);
		table.Rows.Add(tableRow3);
		table.Rows.Add(createFilterAndOrRow(out filter2AndRadioButton, "CBQToolPartfilter2AndRadioButton", out filter2OrRadioButton, "CBQToolPartfilter2OrRadioButton", flag));
		TableRow tableRow4 = new TableRow();
		TableCell tableCell4 = new TableCell();
		tableCell4.Controls.Add(createFilterTripletControlGroup(out filter3FieldDropDown, "CBQToolPartfilter3Field3DropDown", out filter3OperatorDropDown, "CBQToolPartfilter3Operator3DropDown", out filter3ValueTextBox, "CBQToolPartfilter3ValueTextBox", out filter3DateDiv, "CBQToolPartfilter3DateDiv", out filter3DateTodayRadioButton, "CBQToolPartfilter3DateTodayRadioButton", out filter3DateValueRadioButton, "CBQToolPartfilter3DateValueRadioButton", out filter3DateCustomRadioButton, "CBQToolPartfilter3DateCustomRadioButton", out filter3DateControl, "CBQToolPartfilter3DateControl", out filter3DateCustomTextBox, "CBQToolPartfilter3DateCustomTextBox", out filter3UserDiv, "CBQToolPartfilter3UserDiv", out filter3UserMeRadioButton, "CBQToolPartfilter3UserMeRadioButton", out filter3UserValueRadioButton, "CBQToolPartfilter3UserValueRadioButton", out filter3UserCustomRadioButton, "CBQToolPartfilter3UserCustomRadioButton", out filter3UserValuePeopleEditor, "CBQToolPartfilter3UserValuePeopleEditor", out filter3UserCustomTextBox, "CBQToolPartfilter3UserCustomTextBox", out filter3BooleanDiv, "CBQToolPartfilter3BooleanDiv", out filter3BooleanYesRadioButton, "CBQToolPartfilter3BooleanYesRadioButton", out filter3BooleanNoRadioButton, "CBQToolPartfilter3BooleanNoRadioButton", out filter3BooleanCustomRadioButton, "CBQToolPartfilter3BooleanCustomRadioButton", out filter3BooleanCustomTextBox, "CBQToolPartfilter3BooleanCustomTextBox", out filter3TaxDiv, "CBQToolPartfilter3TaxDiv", out filter3TaxValueRadioButton, "CBQToolPartfilter3TaxValueRadioButton", out filter3TaxCustomRadioButton, "CBQToolPartfilter3TaxCustomRadioButton", out filter3TaxFieldControl, "CBQToolPartfilter3TaxFieldControl", out filter3TaxCustomTextBox, "CBQToolPartfilter3TaxCustomTextBox", out filter3IncludeChildrenTaxFieldDiv, "CBQToolPartfilter3IncludeChildrenTaxFieldDiv", out filter3IncludeChildrenTaxFieldCheckBox, "CBQToolPartfilter3IncludeChildrenTaxFieldCheckBox", out filter3ErrorMessage, "CBQToolPartfilter3ErrorMessage", 3, flag));
		tableRow4.Cells.Add(tableCell4);
		table.Rows.Add(tableRow4);
		return table;
	}

	private Table createFilterTripletControlGroup(out HtmlSelect fieldsDropDown, string fieldsDropDownID, out DropDownList operatorDropDown, string operatorDropDownID, out TextBox valueTextBox, string valueTextBoxID, out Panel dateDiv, string dateDivID, out RadioButton dateTodayRadioButton, string dateTodayRadioButtonID, out RadioButton dateValueRadioButton, string dateValueRadioButtonID, out RadioButton dateCustomRadioButton, string dateCustomRadioButtonID, out DateTimeControl dateControl, string dateControlID, out TextBox dateCustomTextBox, string dateCustomTextBoxID, out Panel userDiv, string userDivID, out RadioButton userMeRadioButton, string userMeRadioButtonID, out RadioButton userValueRadioButton, string userValueRadioButtonID, out RadioButton userCustomRadioButton, string userCustomRadioButtonID, out PeopleEditor userValuePeopleEditor, string userValuePeopleEditorID, out TextBox userCustomTextBox, string userCustomTextBoxID, out Panel booleanDiv, string booleanDivID, out RadioButton booleanYesRadioButton, string booleanYesRadioButtonID, out RadioButton booleanNoRadioButton, string booleanNoRadioButtonID, out RadioButton booleanCustomRadioButton, string booleanCustomRadioButtonID, out TextBox booleanCustomTextBox, string booleanCustomTextBoxID, out Panel taxDiv, string taxDivID, out RadioButton taxValueRadioButton, string taxValueRadioButtonID, out RadioButton taxCustomRadioButton, string taxCustomRadioButtonID, out TaxonomyWebTaggingControl taxFieldControl, string taxFieldControlID, out TextBox taxCustomTextBox, string taxCustomTextBoxID, out Panel includeChildrenTaxFieldDiv, string includeChildrenTaxFieldDivID, out CheckBox includeChildrenTaxFieldCheckBox, string includeChildrenTaxFieldCheckBoxID, out System.Web.UI.WebControls.Label errorMessage, string errorMessageID, int groupNum, bool disabled)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		fieldsDropDown = new HtmlSelect();
		fieldsDropDown.ID = fieldsDropDownID;
		operatorDropDown = new DropDownList();
		operatorDropDown.ID = operatorDropDownID;
		valueTextBox = new TextBox();
		valueTextBox.ID = valueTextBoxID;
		dateDiv = new Panel();
		dateDiv.ID = dateDivID;
		dateTodayRadioButton = new RadioButton();
		dateTodayRadioButton.ID = dateTodayRadioButtonID;
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		dateValueRadioButton = new RadioButton();
		dateValueRadioButton.ID = dateValueRadioButtonID;
		dateControl = new DateTimeControl();
		((Control)(object)dateControl).ID = dateControlID;
		dateCustomRadioButton = new RadioButton();
		dateCustomRadioButton.ID = dateCustomRadioButtonID;
		System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
		dateCustomTextBox = new TextBox();
		dateCustomTextBox.ID = dateCustomTextBoxID;
		userDiv = new Panel();
		userDiv.ID = userDivID;
		userMeRadioButton = new RadioButton();
		userMeRadioButton.ID = userMeRadioButtonID;
		System.Web.UI.WebControls.Label label3 = new System.Web.UI.WebControls.Label();
		userValueRadioButton = new RadioButton();
		userValueRadioButton.ID = userValueRadioButtonID;
		userValuePeopleEditor = new PeopleEditor();
		((Control)(object)userValuePeopleEditor).ID = userValuePeopleEditorID;
		userValuePeopleEditor.AugmentEntitiesFromUserInfo = true;
		userCustomRadioButton = new RadioButton();
		userCustomRadioButton.ID = userCustomRadioButtonID;
		System.Web.UI.WebControls.Label label4 = new System.Web.UI.WebControls.Label();
		userCustomTextBox = new TextBox();
		userCustomTextBox.ID = userCustomTextBoxID;
		booleanDiv = new Panel();
		booleanDiv.ID = booleanDivID;
		booleanYesRadioButton = new RadioButton();
		booleanYesRadioButton.ID = booleanYesRadioButtonID;
		System.Web.UI.WebControls.Label label5 = new System.Web.UI.WebControls.Label();
		booleanNoRadioButton = new RadioButton();
		booleanNoRadioButton.ID = booleanNoRadioButtonID;
		System.Web.UI.WebControls.Label label6 = new System.Web.UI.WebControls.Label();
		booleanCustomRadioButton = new RadioButton();
		booleanCustomRadioButton.ID = booleanCustomRadioButtonID;
		System.Web.UI.WebControls.Label label7 = new System.Web.UI.WebControls.Label();
		booleanCustomTextBox = new TextBox();
		booleanCustomTextBox.ID = booleanCustomTextBoxID;
		taxDiv = new Panel();
		taxDiv.ID = taxDivID;
		taxValueRadioButton = new RadioButton();
		taxValueRadioButton.ID = taxValueRadioButtonID;
		taxCustomRadioButton = new RadioButton();
		taxCustomRadioButton.ID = taxCustomRadioButtonID;
		taxFieldControl = new TaxonomyWebTaggingControl();
		taxFieldControl.ID = taxFieldControlID;
		System.Web.UI.WebControls.Label label8 = new System.Web.UI.WebControls.Label();
		taxCustomTextBox = new TextBox();
		taxCustomTextBox.ID = taxCustomTextBoxID;
		includeChildrenTaxFieldDiv = new Panel();
		includeChildrenTaxFieldDiv.ID = includeChildrenTaxFieldDivID;
		includeChildrenTaxFieldCheckBox = new CheckBox();
		includeChildrenTaxFieldCheckBox.ID = includeChildrenTaxFieldCheckBoxID;
		System.Web.UI.WebControls.Label label9 = new System.Web.UI.WebControls.Label();
		errorMessage = new System.Web.UI.WebControls.Label();
		errorMessage.ID = errorMessageID;
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		TableRow tableRow3 = new TableRow();
		TableCell tableCell3 = new TableCell();
		TableRow tableRow4 = new TableRow();
		TableCell tableCell4 = new TableCell();
		TableRow tableRow5 = new TableRow();
		TableCell tableCell5 = new TableCell();
		table.Width = Unit.Percentage(100.0);
		string value = "mso_showValueHandler" + groupNum + "();";
		fieldsDropDown.Attributes.Add("Title", filterFieldAccessibilityLabelText);
		fieldsDropDown.Style.Add(HtmlTextWriterStyle.Width, "100%");
		fieldsDropDown.Attributes.Add("onChange", value);
		fieldsDropDown.Attributes.Add("onFocusOut", value);
		operatorDropDown.Style.Add(HtmlTextWriterStyle.Width, "100%");
		operatorDropDown.ToolTip = filterOperatorAccessibilityLabelText;
		valueTextBox.Style.Add(HtmlTextWriterStyle.Width, "100%");
		valueTextBox.ToolTip = filterByValueAccessibilityLabelText;
		valueTextBox.CssClass = "ms-input";
		createFilterValueDateOptions(dateDiv, dateTodayRadioButton, label, dateValueRadioButton, dateControl, dateCustomRadioButton, label2, dateCustomTextBox, groupNum);
		dateDiv.Style.Add(HtmlTextWriterStyle.Width, "100%");
		createFilterValueUserOptions(userDiv, userMeRadioButton, label3, userValueRadioButton, userValuePeopleEditor, userCustomRadioButton, label4, userCustomTextBox, groupNum);
		userDiv.Style.Add(HtmlTextWriterStyle.Width, "100%");
		createFilterValueBooleanOptions(booleanDiv, booleanYesRadioButton, label5, booleanNoRadioButton, label6, booleanCustomRadioButton, label7, booleanCustomTextBox, groupNum);
		booleanDiv.Style.Add(HtmlTextWriterStyle.Width, "100%");
		taxFieldControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		createFilterValueTaxOptions(taxDiv, taxValueRadioButton, taxFieldControl, taxCustomRadioButton, label8, taxCustomTextBox, groupNum);
		taxDiv.Style.Add(HtmlTextWriterStyle.Width, "100%");
		createFilterValueIncludeChildrenOptions(includeChildrenTaxFieldDiv, includeChildrenTaxFieldCheckBox, label9, includeChildrenTaxFieldLabelText);
		includeChildrenTaxFieldDiv.Style.Add(HtmlTextWriterStyle.Width, "100%");
		errorMessage.Text = SPHttpUtility.HtmlEncode(string.Empty);
		errorMessage.Style.Add(HtmlTextWriterStyle.Width, "100%");
		errorMessage.Style.Add(HtmlTextWriterStyle.Color, "Red");
		errorMessage.Style.Add(HtmlTextWriterStyle.Display, "none");
		fieldsDropDown.Disabled = disabled;
		operatorDropDown.Enabled = !disabled;
		valueTextBox.Enabled = !disabled;
		dateTodayRadioButton.Enabled = !disabled;
		label.Enabled = !disabled;
		dateValueRadioButton.Enabled = !disabled;
		dateControl.Enabled = !disabled;
		dateCustomRadioButton.Enabled = !disabled;
		label2.Enabled = !disabled;
		dateCustomTextBox.Enabled = !disabled;
		userMeRadioButton.Enabled = !disabled;
		label3.Enabled = !disabled;
		userValueRadioButton.Enabled = !disabled;
		((WebControl)(object)userValuePeopleEditor).Enabled = !disabled;
		userCustomRadioButton.Enabled = !disabled;
		label4.Enabled = !disabled;
		userCustomTextBox.Enabled = !disabled;
		booleanYesRadioButton.Enabled = !disabled;
		label5.Enabled = !disabled;
		booleanNoRadioButton.Enabled = !disabled;
		label6.Enabled = !disabled;
		booleanCustomRadioButton.Enabled = !disabled;
		label7.Enabled = !disabled;
		booleanCustomTextBox.Enabled = !disabled;
		taxValueRadioButton.Enabled = !disabled;
		taxCustomRadioButton.Enabled = !disabled;
		taxFieldControl.Enabled = !disabled;
		label8.Enabled = !disabled;
		taxCustomTextBox.Enabled = !disabled;
		includeChildrenTaxFieldCheckBox.Enabled = !disabled;
		label9.Enabled = !disabled;
		table.Rows.Add(tableRow);
		tableRow.Cells.Add(tableCell);
		tableCell.Controls.Add(fieldsDropDown);
		table.Rows.Add(tableRow2);
		tableRow2.Cells.Add(tableCell2);
		tableCell2.Controls.Add(operatorDropDown);
		table.Rows.Add(tableRow3);
		tableRow3.Cells.Add(tableCell3);
		tableCell3.Controls.Add(valueTextBox);
		tableCell3.Controls.Add(dateDiv);
		tableCell3.Controls.Add(userDiv);
		tableCell3.Controls.Add(booleanDiv);
		tableCell3.Controls.Add(taxDiv);
		table.Rows.Add(tableRow4);
		tableRow4.Cells.Add(tableCell4);
		tableCell4.Controls.Add(includeChildrenTaxFieldDiv);
		table.Rows.Add(tableRow5);
		tableRow5.Cells.Add(tableCell5);
		tableCell5.Controls.Add(errorMessage);
		return table;
	}

	private void InitializeCalendarControl(DateTimeControl dateControl)
	{
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		CommonUtilities.InitializeDatePickerControl(context, dateControl, dateOnly: true, isRequiredField: false, useAsEndDate: false, useTimeZoneAdjustment: false);
		((Control)(object)dateControl).Visible = true;
	}

	private void createFilterValueDateOptions(Panel div, RadioButton dateTodayRadioButton, System.Web.UI.WebControls.Label dateTodayLabel, RadioButton dateValueRadioButton, DateTimeControl dateControl, RadioButton dateCustomRadioButton, System.Web.UI.WebControls.Label dateCustomLabel, TextBox dateCustomTextBox, int groupNum)
	{
		Table table = new Table();
		dateTodayRadioButton.Checked = true;
		dateTodayLabel.Text = SPHttpUtility.HtmlEncode(dateTodayOptionLabelText);
		dateTodayLabel.AssociatedControlID = dateTodayRadioButton.ID;
		dateValueRadioButton.ToolTip = filterByDateAccessibilityLabelText;
		InitializeCalendarControl(dateControl);
		dateControl.ToolTip = filterByDateAccessibilityLabelText;
		dateCustomLabel.Text = SPHttpUtility.HtmlEncode(customOptionLabelText);
		string changeJavaScript = "mso_setDateOption" + groupNum + "()";
		createFilterValueOptionRow(table, dateTodayRadioButton, dateTodayLabel, changeJavaScript);
		createFilterValueOptionRow(table, dateValueRadioButton, (Control)(object)dateControl, changeJavaScript);
		createFilterValueOptionRow(table, dateCustomRadioButton, dateCustomLabel, dateCustomTextBox, changeJavaScript);
		div.Controls.Add(table);
	}

	private void createFilterValueUserOptions(Panel div, RadioButton userMeRadioButton, System.Web.UI.WebControls.Label userMeLabel, RadioButton userValueRadioButton, PeopleEditor userValuePeopleEditor, RadioButton userCustomRadioButton, System.Web.UI.WebControls.Label userCustomLabel, TextBox userCustomTextBox, int groupNum)
	{
		Table table = new Table();
		userMeRadioButton.Checked = true;
		userMeLabel.Text = SPHttpUtility.HtmlEncode(userMeOptionLabelText) + SPHttpUtility.NoEncode("<BR>") + SPHttpUtility.HtmlEncode(userMeWarningLabelText);
		userMeLabel.AssociatedControlID = userMeRadioButton.ID;
		userValueRadioButton.ToolTip = filterByValueAccessibilityLabelText;
		userValuePeopleEditor.SelectionSet = "User";
		((EntityEditor)userValuePeopleEditor).MultiSelect = false;
		((EntityEditor)userValuePeopleEditor).ValidatorEnabled = true;
		userCustomLabel.Text = SPHttpUtility.HtmlEncode(customOptionLabelText);
		string changeJavaScript = "mso_setUserOption" + groupNum + "()";
		createFilterValueOptionRow(table, userMeRadioButton, userMeLabel, changeJavaScript);
		createFilterValueOptionRow(table, userValueRadioButton, (Control)(object)userValuePeopleEditor, changeJavaScript);
		createFilterValueOptionRow(table, userCustomRadioButton, userCustomLabel, userCustomTextBox, changeJavaScript);
		div.Controls.Add(table);
	}

	private void createFilterValueTaxOptions(Panel div, RadioButton taxValueRadioButton, TaxonomyWebTaggingControl taxControl, RadioButton taxCustomRadioButton, System.Web.UI.WebControls.Label taxCustomLabel, TextBox taxCustomTextBox, int groupNum)
	{
		Table table = new Table();
		taxValueRadioButton.Checked = true;
		taxCustomLabel.Text = SPHttpUtility.HtmlEncode(customOptionLabelText);
		string changeJavaScript = "mso_setTaxOption" + groupNum + "()";
		createFilterValueOptionRow(table, taxValueRadioButton, taxControl, changeJavaScript);
		createFilterValueOptionRow(table, taxCustomRadioButton, taxCustomLabel, taxCustomTextBox, changeJavaScript);
		div.Controls.Add(table);
	}

	private void createFilterValueBooleanOptions(Panel div, RadioButton booleanYesRadioButton, System.Web.UI.WebControls.Label booleanYesLabel, RadioButton booleanNoRadioButton, System.Web.UI.WebControls.Label booleanNoLabel, RadioButton booleanCustomButton, System.Web.UI.WebControls.Label booleanCustomLabel, TextBox booleanCustomTextBox, int groupNum)
	{
		Table table = new Table();
		booleanYesRadioButton.Checked = true;
		booleanYesLabel.Text = SPHttpUtility.HtmlEncode(booleanYesOptionLabelText);
		booleanYesLabel.AssociatedControlID = booleanYesRadioButton.ID;
		booleanNoLabel.Text = SPHttpUtility.HtmlEncode(booleanNoOptionLabelText);
		booleanNoLabel.AssociatedControlID = booleanNoRadioButton.ID;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		table.Controls.Add(tableRow);
		tableRow.Controls.Add(tableCell);
		tableCell.Controls.Add(booleanYesRadioButton);
		tableRow.Controls.Add(tableCell2);
		tableCell2.Controls.Add(booleanYesLabel);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell3 = new TableCell();
		TableCell tableCell4 = new TableCell();
		table.Controls.Add(tableRow2);
		tableRow2.Controls.Add(tableCell3);
		tableCell3.Controls.Add(booleanNoRadioButton);
		tableRow2.Controls.Add(tableCell4);
		tableCell4.Controls.Add(booleanNoLabel);
		booleanCustomLabel.Text = SPHttpUtility.HtmlEncode(customOptionLabelText);
		string changeJavaScript = "mso_setBooleanOption" + groupNum + "()";
		createFilterValueOptionRow(table, booleanCustomButton, booleanCustomLabel, booleanCustomTextBox, changeJavaScript);
		div.Controls.Add(table);
	}

	private static void createFilterValueIncludeChildrenOptions(Panel div, CheckBox includeChildrenCheckBox, System.Web.UI.WebControls.Label includeChildrenLabel, string includeChildrenLabelText)
	{
		Table table = new Table();
		includeChildrenCheckBox.Checked = false;
		includeChildrenLabel.Text = SPHttpUtility.HtmlEncode(includeChildrenLabelText);
		includeChildrenLabel.AssociatedControlID = includeChildrenCheckBox.ID;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		table.Controls.Add(tableRow);
		tableRow.Controls.Add(tableCell);
		tableCell.Controls.Add(includeChildrenCheckBox);
		tableRow.Controls.Add(tableCell2);
		tableCell2.Controls.Add(includeChildrenLabel);
		div.Controls.Add(table);
	}

	private static void createFilterValueOptionRow(Table table, RadioButton rowRadioButton, Control rowOptionControl, string changeJavaScript)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Top;
		rowRadioButton.InputAttributes.Add("onChange", changeJavaScript);
		rowRadioButton.InputAttributes.Add("onKeyDown", changeJavaScript);
		rowRadioButton.InputAttributes.Add("onClick", changeJavaScript);
		table.Controls.Add(tableRow);
		tableRow.Controls.Add(tableCell);
		tableCell.Controls.Add(rowRadioButton);
		tableRow.Controls.Add(tableCell2);
		tableCell2.Controls.Add(rowOptionControl);
	}

	private static void createFilterValueOptionRow(Table table, RadioButton rowRadioButton, System.Web.UI.WebControls.Label rowLabel, TextBox rowTextBox, string changeJavaScript)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		tableCell.VerticalAlign = VerticalAlign.Top;
		rowRadioButton.InputAttributes.Add("onChange", changeJavaScript);
		rowRadioButton.InputAttributes.Add("onKeyDown", changeJavaScript);
		rowRadioButton.InputAttributes.Add("onClick", changeJavaScript);
		table.Controls.Add(tableRow);
		tableRow.Controls.Add(tableCell);
		tableCell.Controls.Add(rowRadioButton);
		tableRow.Controls.Add(tableCell2);
		tableCell2.Controls.Add(rowLabel);
		tableCell2.Controls.Add(new LiteralControl("<br>"));
		rowTextBox.Style.Add(HtmlTextWriterStyle.Width, "100%");
		tableCell2.Controls.Add(rowTextBox);
	}

	private TableRow createFilterAndOrRow(out RadioButton andRadioButton, string andRadioButtonID, out RadioButton orRadioButton, string orRadioButtonID, bool disabled)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableRow.HorizontalAlign = HorizontalAlign.Center;
		andRadioButton = new RadioButton();
		andRadioButton.ID = andRadioButtonID;
		andRadioButton.Text = SPHttpUtility.HtmlEncode(andRadioLabelText);
		andRadioButton.ToolTip = andRadioLabelText;
		andRadioButton.Enabled = !disabled;
		tableCell.Controls.Add(andRadioButton);
		tableCell.Controls.Add(new LiteralControl("&nbsp;&nbsp;"));
		orRadioButton = new RadioButton();
		orRadioButton.ID = orRadioButtonID;
		orRadioButton.Text = SPHttpUtility.HtmlEncode(orRadioLabelText);
		orRadioButton.Enabled = !disabled;
		tableCell.Controls.Add(orRadioButton);
		tableRow.Cells.Add(tableCell);
		return tableRow;
	}

	private void createConfigureLayoutSectionControls()
	{
		configureLayoutSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, Resources.GetString("ExpandCategoryConfigureLayout"), Resources.GetString("CollapseCategoryConfigureLayout"), Resources.GetString("CategoryConfigureLayout"), "configureLayout", null, removeUserSectionTitleBorder: true);
		Table table = new Table();
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Style["border-collapse"] = "collapse";
		table.Attributes.Add("width", "100%");
		addToolPaneControl(table, groupingAndSortingLabelText, createGroupAndSortingControlGroup());
		addToolPaneControl(table, stylesLabelText, createStylesControlGroup());
		createDataViewMappingHelpControlGroup();
		addToolPaneWithHelpControl(table, fieldsToDisplayLabelText, dataViewMappingHelpPanel, dataViewMappingHelpImage, createFieldsToDisplayControlGroup(), "CBQDataViewMapping", "mso_showDataViewMappingHelpHandler()");
		addToolPaneControl(table, feedSectionLabelText, createFeedControlGroup());
		configureLayoutSection.Controls.Add(table);
	}

	private bool FeedEnabled()
	{
		if (!feedEnableSet)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(SPContext.Current.Site);
			ICachedPage pageForCurrentItem = manager.ObjectFactory.GetPageForCurrentItem();
			if (pageForCurrentItem != null)
			{
				_ = pageForCurrentItem.UniqueId;
				feedEnable = !string.IsNullOrEmpty(pageForCurrentItem.UniqueId.ToString());
			}
			else if (SPContext.Current.File != null)
			{
				_ = SPContext.Current.File.UniqueId;
				feedEnable = !string.IsNullOrEmpty(SPContext.Current.File.UniqueId.ToString());
			}
			else if (SPUtility.CheckForCustomToolpane(CommonUtilities.CurrentUri.AbsoluteUri) && PublishingWeb.IsPublishingWeb(SPContext.Current.Web))
			{
				feedEnable = ((WebPart)(object)contentByQueryWebPart).Zone != null && CommonUtilities.IsLayoutsPage(HttpContext.Current.Request.Form["MSOTlPn_Uri"]);
			}
			else
			{
				feedEnable = false;
			}
			feedEnableSet = true;
		}
		return feedEnable;
	}

	private Table createGroupAndSortingControlGroup()
	{
		Table table = new Table();
		table.Attributes.Add("width", "100%");
		bool disabled = !string.IsNullOrEmpty(contentByQueryWebPart.QueryOverride);
		table.Rows.Add(createHtmlSelectRow(out groupItemsByDropDown, "CBQToolPartgroupItemsByDropDown", groupItemsByLabelText, disabled));
		groupItemsByDropDown.Attributes.Add("onChange", "mso_setEnableGroupDropDownOptions()");
		table.Rows.Add(createSortDirectionRow(out showGroupsInAscOrderRadioButtonLabel, showGroupsInAscOrderLabelText, showExampleInAscOrderLabelText, out showGroupsInAscOrderRadioButton, "CBQToolPartshowGroupsInAscOrderRadioButton", isAscending: true, disabled));
		table.Rows.Add(createSortDirectionRow(out showGroupsInDescOrderRadioButtonLabel, showGroupsInDescOrderLabelText, showExampleInDescOrderLabelText, out showGroupsInDescOrderRadioButton, "CBQToolPartshowGroupsInDescOrderRadioButton", isAscending: false, disabled));
		table.Rows.Add(createDropDownRow(out numberOfColumnsDropDown, "CBQToolPartnumberOfColumnsDropDown", out numberOfColumnsDropDownLabel, numberOfColumnsLabelText, maxWidth: false));
		table.Rows.Add(createEmptyRow());
		table.Rows.Add(createHtmlSelectRow(out sortItemsByDropDown, "CBQToolPartsortItemsByDropDown", sortItemsByLabelText, disabled));
		sortItemsByDropDown.Attributes.Add("onChange", "mso_setEnableSortDropDownOptions()");
		table.Rows.Add(createSortDirectionRow(out showItemsInAscOrderRadioButtonLabel, showItemsInAscOrderLabelText, showExampleInAscOrderLabelText, out showItemsInAscOrderRadioButton, "CBQToolPartshowItemsInAscOrderRadioButton", isAscending: true, disabled));
		table.Rows.Add(createSortDirectionRow(out showItemsInDescOrderRadioButtonLabel, showItemsInDescOrderLabelText, showExampleInDescOrderLabelText, out showItemsInDescOrderRadioButton, "CBQToolPartshowItemsInDescOrderRadioButton", isAscending: false, disabled));
		table.Rows.Add(createEmptyRow());
		table.Rows.Add(createLimitNumberOfItemsRow());
		return table;
	}

	private TableRow createLimitNumberOfItemsRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableRow.Cells.Add(tableCell);
		Table table = new Table();
		table.Attributes.Add("width", "100%");
		tableCell.Controls.Add(table);
		table.Rows.Add(createBooleanControlGroupContainer(out limitNumberOfItemsCheckBox, "CBQToolPartlimitNumberOfItemsCheckBox", out limitNumberOfItemsLabel, limitNumberOfItemsLabelText));
		limitNumberOfItemsCheckBox.Attributes.Add("onClick", "mso_toggleEnableItemLimitTextBox()");
		TableRow tableRow2 = new TableRow();
		table.Rows.Add(tableRow2);
		TableCell cell = new TableCell();
		tableRow2.Cells.Add(cell);
		TableCell tableCell2 = new TableCell();
		tableRow2.Cells.Add(tableCell2);
		itemLimitTextBox = new TextBox();
		itemLimitTextBox.ID = "CBQToolPartitemLimitTextBox";
		itemLimitTextBox.Width = 32;
		itemLimitLabel = new System.Web.UI.WebControls.Label();
		itemLimitLabel.AssociatedControlID = itemLimitTextBox.ID;
		itemLimitLabel.ID = itemLimitTextBox.ID + "Label";
		itemLimitLabel.Text = SPHttpUtility.HtmlEncode(itemLimitLabelText);
		tableCell2.Controls.Add(itemLimitLabel);
		tableCell2.Controls.Add(new LiteralControl(":"));
		tableCell2.Controls.Add(itemLimitTextBox);
		TableRow tableRow3 = new TableRow();
		table.Rows.Add(tableRow3);
		TableCell cell2 = new TableCell();
		tableRow3.Cells.Add(cell2);
		TableCell tableCell3 = new TableCell();
		tableRow3.Cells.Add(tableCell3);
		itemLimitValidator = new CompareValidator();
		itemLimitValidator.ControlToValidate = itemLimitTextBox.ID;
		itemLimitValidator.Text = SPHttpUtility.HtmlEncode(invalidItemLimitErrorText);
		itemLimitValidator.ValueToCompare = "0";
		itemLimitValidator.Type = ValidationDataType.Integer;
		itemLimitValidator.Operator = ValidationCompareOperator.GreaterThan;
		itemLimitValidator.Display = ValidatorDisplay.Dynamic;
		tableCell3.Controls.Add(itemLimitValidator);
		return tableRow;
	}

	private Table createStylesControlGroup()
	{
		Table table = new Table();
		table.Attributes.Add("width", "100%");
		table.Rows.Add(createDropDownRow(out groupStyleDropDown, "CBQToolPartgroupStyleDropDown", groupStyleLabelText, maxWidth: true));
		table.Rows.Add(createDropDownRow(out itemStyleDropDown, "CBQToolPartitemStyleDropDown", itemStyleLabelText, maxWidth: true));
		table.Rows.Add(createEmptyRow());
		table.Rows.Add(createBooleanControlGroupContainer(out playMediaInBrowserCheckbox, "CBQToolPartplayMediaInBrowserCheckbox", out var _, playMediaInBrowserLabelText));
		return table;
	}

	private Table createFieldsToDisplayControlGroup()
	{
		Table table = new Table();
		table.Attributes.Add("width", "100%");
		ArrayList allSlotNames = contentByQueryWebPart.AllSlotNames;
		int count = allSlotNames.Count;
		fieldsToDisplayPanels = new Panel[count];
		fieldsToDisplayLabels = new System.Web.UI.WebControls.Label[count];
		fieldsToDisplayTextBoxes = new TextBox[count];
		fieldsToDisplayErrorMessages = new System.Web.UI.WebControls.Label[count];
		for (int i = 0; i < count; i = checked(i + 1))
		{
			Table table2 = new Table();
			table2.Attributes.Add("width", "100%");
			string name = allSlotNames[i] as string;
			fieldsToDisplayLabels[i] = new System.Web.UI.WebControls.Label();
			fieldsToDisplayLabels[i].ID = "CBQToolPartfieldsToDisplay" + i + "Label";
			string localizedSlotName = getLocalizedSlotName(name);
			fieldsToDisplayLabels[i].Text = SPHttpUtility.HtmlEncode(localizedSlotName);
			fieldsToDisplayLabels[i].Style.Add(HtmlTextWriterStyle.Width, "100%");
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			table2.Rows.Add(tableRow);
			tableRow.Cells.Add(tableCell);
			tableCell.Controls.Add(fieldsToDisplayLabels[i]);
			fieldsToDisplayTextBoxes[i] = new TextBox();
			fieldsToDisplayTextBoxes[i].ID = "CBQToolPartfieldsToDisplay" + i + "TextBox";
			fieldsToDisplayTextBoxes[i].Style.Add(HtmlTextWriterStyle.Width, "100%");
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			table2.Rows.Add(tableRow2);
			tableRow2.Cells.Add(tableCell2);
			tableCell2.Controls.Add(fieldsToDisplayTextBoxes[i]);
			fieldsToDisplayErrorMessages[i] = new System.Web.UI.WebControls.Label();
			fieldsToDisplayErrorMessages[i].ID = "CBQToolPartfieldsToDisplay" + i + "ErrorMessage";
			fieldsToDisplayErrorMessages[i].Text = SPHttpUtility.HtmlEncode(string.Empty);
			fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.Width, "100%");
			fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.Color, "Red");
			fieldsToDisplayErrorMessages[i].Style.Add(HtmlTextWriterStyle.Display, "none");
			TableRow tableRow3 = new TableRow();
			TableCell tableCell3 = new TableCell();
			table2.Rows.Add(tableRow3);
			tableRow3.Cells.Add(tableCell3);
			tableCell3.Controls.Add(fieldsToDisplayErrorMessages[i]);
			fieldsToDisplayPanels[i] = new Panel();
			fieldsToDisplayPanels[i].ID = "CBQToolPartfieldsToDisplay" + i + "Panel";
			fieldsToDisplayPanels[i].Style.Add(HtmlTextWriterStyle.Width, "100%");
			fieldsToDisplayPanels[i].Controls.Add(table2);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			table.Rows.Add(tableRow4);
			tableRow4.Cells.Add(tableCell4);
			tableCell4.Controls.Add(fieldsToDisplayPanels[i]);
		}
		string value = "mso_showFieldsHandler();";
		itemStyleDropDown.Attributes.Add("onChange", value);
		itemStyleDropDown.Attributes.Add("onFocusOut", value);
		table.Enabled = string.IsNullOrEmpty(contentByQueryWebPart.DataColumnRenames);
		return table;
	}

	private Table createFeedControlGroup()
	{
		SPWebApplication val = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
		Table table = new Table();
		table.Attributes.Add("width", "100%");
		if (!FeedEnabled())
		{
			table.Rows.Add(createErrorContainer(Resources.GetString("CbqWarningFeedNotSupported")));
		}
		table.Rows.Add(createBooleanControlGroupContainer(out feedEnabledCheckbox, "CBQToolPartfeedEnabledCheckbox", out feedEnabledLabel, feedEnabledLabelText));
		if (!FeedEnabled())
		{
			feedEnabledCheckbox.Enabled = false;
		}
		else
		{
			feedEnabledCheckbox.Attributes.Add("onClick", "mso_toggleEnableFeedTextBoxes()");
		}
		feedTitleTextBox = new TextBox();
		feedTitleTextBox.Enabled = val.SyndicationEnabled;
		feedTitleTextBox.ID = "CBQToolPartfeedTitleTextBox";
		feedTitleTextBox.Width = Unit.Percentage(100.0);
		feedTitleTextBox.CssClass = "ms-input";
		table.Rows.Add(createControlRow(out feedTitleLabel, feedTitleLabelText, feedTitleTextBox, indent: true));
		feedDescriptionTextBox = new TextBox();
		feedDescriptionTextBox.Enabled = val.SyndicationEnabled;
		feedDescriptionTextBox.ID = "CBQToolPartfeedDescriptionTextBox";
		feedDescriptionTextBox.Width = Unit.Percentage(100.0);
		feedDescriptionTextBox.CssClass = "ms-input";
		table.Rows.Add(createControlRow(out feedDescriptionLabel, feedDescriptionLabelText, feedDescriptionTextBox, indent: true));
		return table;
	}

	private static TableRow createControlRow(out System.Web.UI.WebControls.Label label, string text, Control input, bool indent)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (indent)
		{
			TableCell cell = new TableCell();
			tableRow.Cells.Add(cell);
			tableCell.ColumnSpan = 2;
		}
		else
		{
			tableCell.ColumnSpan = 3;
		}
		tableRow.Cells.Add(tableCell);
		label = new System.Web.UI.WebControls.Label();
		tableCell.Controls.Add(label);
		Panel panel = new Panel();
		panel.Controls.Add(input);
		tableCell.Controls.Add(panel);
		label.AssociatedControlID = input.ID;
		label.ID = input.ID + "Label";
		label.Text = SPHttpUtility.HtmlEncode(text);
		return tableRow;
	}

	private static TableRow createSortDirectionRow(out System.Web.UI.WebControls.Label sortLabel, string text, string exampleLabel, out RadioButton dirButton, string dirButtonID, bool isAscending, bool disabled)
	{
		TableRow tableRow = new TableRow();
		dirButton = new RadioButton();
		dirButton.ID = dirButtonID;
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableCell.Attributes.Add("align", "middle");
		tableCell.Attributes.Add("nowrap", "nowrap");
		tableCell2.Attributes.Add("width", "16");
		tableCell2.Attributes.Add("nowrap", "nowrap");
		tableCell3.VerticalAlign = VerticalAlign.Top;
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		tableRow.Cells.Add(tableCell3);
		tableCell.Controls.Add(dirButton);
		HtmlImage htmlImage = new HtmlImage();
		if (isAscending)
		{
			htmlImage.Src = "/_layouts/images/sortasc.gif";
			dirButton.Checked = true;
		}
		else
		{
			htmlImage.Src = "/_layouts/images/sortdesc.gif";
		}
		htmlImage.Alt = text;
		htmlImage.Width = 30;
		htmlImage.Height = 32;
		htmlImage.Border = 0;
		tableCell2.Controls.Add(htmlImage);
		sortLabel = new System.Web.UI.WebControls.Label();
		sortLabel.ID = dirButton.ID + "Label";
		sortLabel.AssociatedControlID = dirButton.ID;
		sortLabel.Text = SPHttpUtility.HtmlEncode(text) + SPHttpUtility.NoEncode("<BR>") + SPHttpUtility.HtmlEncode(exampleLabel);
		tableCell3.Controls.Add(sortLabel);
		htmlImage.Disabled = disabled;
		sortLabel.Enabled = !disabled;
		dirButton.Enabled = !disabled;
		return tableRow;
	}

	private static TableRow createErrorContainer(string text)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableRow.Cells.Add(tableCell);
		Panel panel = new Panel();
		panel.CssClass = "ms-ToolPaneError";
		panel.Style.Add(HtmlTextWriterStyle.PaddingTop, "4px");
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = SPHttpUtility.HtmlEncode(text);
		panel.Controls.Add(label);
		tableCell.Controls.Add(panel);
		return tableRow;
	}

	private static TableRow createBooleanControlGroupContainer(out CheckBox checkbox, string checkboxID, out System.Web.UI.WebControls.Label checkboxLabel, string text)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		tableCell2.ColumnSpan = 2;
		tableCell2.Width = Unit.Percentage(100.0);
		checkbox = new CheckBox();
		checkbox.ID = checkboxID;
		tableCell.Controls.Add(checkbox);
		checkboxLabel = new System.Web.UI.WebControls.Label();
		checkboxLabel.ID = checkbox.ID + "Label";
		checkboxLabel.AssociatedControlID = checkbox.ID;
		checkboxLabel.Text = SPHttpUtility.HtmlEncode(text);
		tableCell2.Controls.Add(checkboxLabel);
		return tableRow;
	}

	private static TableRow createEmptyRow()
	{
		TableRow tableRow = new TableRow();
		tableRow.Height = 10;
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableRow.Cells.Add(tableCell);
		return tableRow;
	}

	private static TableRow createDropDownRow(out DropDownList dropDownControl, string dropDownControlID, string text, bool maxWidth)
	{
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		return createDropDownRow(out dropDownControl, dropDownControlID, out label, text, maxWidth);
	}

	private static TableRow createDropDownRow(out DropDownList dropDownControl, string dropDownControlID, out System.Web.UI.WebControls.Label label, string text, bool maxWidth)
	{
		dropDownControl = new DropDownList();
		dropDownControl.ID = dropDownControlID;
		if (maxWidth)
		{
			dropDownControl.Style.Add(HtmlTextWriterStyle.Width, "100%");
		}
		return createControlRow(out label, text, dropDownControl, indent: false);
	}

	private static TableRow createHtmlSelectRow(out HtmlSelect htmlSelectControl, string htmlSelectControlID, string text, bool disabled)
	{
		htmlSelectControl = new HtmlSelect();
		htmlSelectControl.ID = htmlSelectControlID;
		htmlSelectControl.Disabled = disabled;
		htmlSelectControl.Style.Add(HtmlTextWriterStyle.Width, "100%");
		System.Web.UI.WebControls.Label label;
		TableRow result = createControlRow(out label, text, htmlSelectControl, indent: false);
		label.Enabled = !disabled;
		return result;
	}

	internal static string getLocalizedSlotName(string name)
	{
		string text = string.Empty;
		bool flag = false;
		if (slotNameRegex.IsMatch(name))
		{
			string text2 = slotNameRegex.Match(name).Groups[regexTokenName].Value.Trim();
			string text3 = slotNameRegex.Match(name).Groups[regexFileName].Value.Trim();
			text = SPUtility.GetLocalizedString("$Resources:" + text3 + "," + text2 + ";", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			if (!string.IsNullOrEmpty(text))
			{
				flag = true;
			}
			else
			{
				name = text2;
			}
		}
		if (!flag)
		{
			text = Resources.GetString(ResourceFileType.Satellite, name);
			if (string.IsNullOrEmpty(text))
			{
				text = name;
			}
		}
		return text;
	}

	private string replacePageFieldNameWithFieldGuid(string input, string fieldType, bool isCustomValue)
	{
		if (WebPartIsInLayoutsPage)
		{
			return input;
		}
		SPField fieldFromPageFieldName = getFieldFromPageFieldName(input, fieldType, isCustomValue, contentByQueryWebPart);
		return "[PageFieldValue:" + fieldFromPageFieldName.Id.ToString() + ":" + fieldFromPageFieldName.InternalName + ":" + fieldFromPageFieldName.TypeAsString + "]";
	}

	internal static SPField getFieldFromPageFieldName(string input, string fieldType, bool isCustomValue, ContentByQueryWebPart cbq)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		string text = ContentByQueryWebPartConstants.pageFieldValueRegex.Match(input.Trim()).Groups[regexFieldGroupName].Value.Trim();
		string empty = string.Empty;
		string text2 = string.Empty;
		if (fieldGroupNameRegex.IsMatch(text))
		{
			empty = fieldGroupNameRegex.Match(text).Groups[regexFieldName].Value.Trim();
			text2 = fieldGroupNameRegex.Match(text).Groups[regexGroupName].Value.Trim();
		}
		else
		{
			empty = text;
		}
		Hashtable hashtable = (Hashtable)cbq.AllFieldsForFilters[string.Empty];
		SPField val = null;
		if (!hashtable.Contains(empty))
		{
			throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindField", empty));
		}
		ArrayList arrayList = hashtable[empty] as ArrayList;
		checked
		{
			if (arrayList.Count == 1)
			{
				object obj = arrayList[0];
				val = (SPField)((obj is SPField) ? obj : null);
				if (!string.IsNullOrEmpty(text2) && !text2.Equals(val.Group, StringComparison.OrdinalIgnoreCase))
				{
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindField", empty));
				}
				if (isCustomValue && !fieldType.Equals(val.TypeAsString, StringComparison.OrdinalIgnoreCase))
				{
					throw new WebPartPageUserException(Resources.GetString("CbqErrorFieldTypeMisMatch"));
				}
			}
			else
			{
				if (string.IsNullOrEmpty(text2))
				{
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorMultipleGroup", empty));
				}
				bool flag = false;
				int num = 0;
				while (!flag && num < arrayList.Count)
				{
					object obj2 = arrayList[num];
					SPField val2 = (SPField)((obj2 is SPField) ? obj2 : null);
					if (text2.Equals(val2.Group, StringComparison.OrdinalIgnoreCase) && (!isCustomValue || isValidTypeForCustomValue(fieldType, val2.TypeAsString)))
					{
						flag = true;
					}
					num++;
				}
				if (!flag)
				{
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindGroup", text2));
				}
				object obj3 = arrayList[num - 1];
				val = (SPField)((obj3 is SPField) ? obj3 : null);
			}
			return val;
		}
	}

	private static bool isValidTypeForCustomValue(string filterType, string customValueType)
	{
		if (string.Compare(filterType, "TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(filterType, "TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.Compare(customValueType, "TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return string.Compare(customValueType, "TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase) == 0;
			}
			return true;
		}
		return string.Compare(filterType, customValueType, StringComparison.OrdinalIgnoreCase) == 0;
	}

	private static Hashtable getStringAsHashTable(string input, char delim1, char delim2)
	{
		Hashtable hashtable = new Hashtable();
		if (!string.IsNullOrEmpty(input))
		{
			string[] array = input.Split(delim1);
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				string empty = string.Empty;
				string value = string.Empty;
				if (!string.IsNullOrEmpty(array[i]))
				{
					string[] array2 = array[i].Split(delim2);
					empty = array2[0];
					if (array2.Length > 1)
					{
						value = array2[1];
					}
					if (!string.IsNullOrEmpty(empty))
					{
						hashtable.Add(empty, value);
					}
				}
			}
		}
		return hashtable;
	}

	private static string getHashTableAsString(Hashtable table, string delim1, string delim2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IDictionaryEnumerator enumerator = table.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string field = enumerator.Key as string;
			string field2 = enumerator.Value as string;
			addFieldIntoString(stringBuilder, field, delim1, field2, delim2);
		}
		return stringBuilder.ToString();
	}

	private static void addTableIntoTable(Hashtable tableToAdd, Hashtable tableToBeAdded)
	{
		IDictionaryEnumerator enumerator = tableToAdd.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string key = enumerator.Key as string;
			string value = enumerator.Value as string;
			if (tableToBeAdded.Contains(key))
			{
				tableToBeAdded[key] = value;
			}
			else
			{
				tableToBeAdded.Add(key, value);
			}
		}
	}

	private string getDataMappingFromInput(string slotName, string input, StringBuilder dataMappingFields, bool isShown)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		string[] array = input.Trim().Split(';');
		Hashtable allFieldsForDataViewMapping = contentByQueryWebPart.AllFieldsForDataViewMapping;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string empty = string.Empty;
				string text2 = string.Empty;
				if (fieldGroupNameRegex.IsMatch(text))
				{
					empty = fieldGroupNameRegex.Match(text).Groups[regexFieldName].Value.Trim();
					text2 = fieldGroupNameRegex.Match(text).Groups[regexGroupName].Value.Trim();
				}
				else
				{
					empty = text;
				}
				SPField field = null;
				if (!allFieldsForDataViewMapping.Contains(empty))
				{
					SPFieldCollection currentFields = GetCurrentFields();
					try
					{
						field = currentFields.GetFieldByInternalName(empty);
						if (isSafeDataMapping(field, slotName))
						{
							addFieldIntoDataMapping(field, stringBuilder, dataMappingFields);
							num++;
						}
					}
					catch (ArgumentException)
					{
						empty = text;
						text2 = string.Empty;
						if (!allFieldsForDataViewMapping.Contains(text))
						{
							throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindField", empty));
						}
					}
				}
				ArrayList arrayList = allFieldsForDataViewMapping[empty] as ArrayList;
				if (field != null)
				{
					continue;
				}
				if (arrayList.Count == 1)
				{
					object obj = arrayList[0];
					field = (SPField)((obj is SPField) ? obj : null);
					if (string.IsNullOrEmpty(text2) || text2.Equals(field.Group))
					{
						if (isSafeDataMapping(field, slotName))
						{
							addFieldIntoDataMapping(field, stringBuilder, dataMappingFields);
							num++;
							continue;
						}
						if ("LinkUrl".Equals(slotName))
						{
							contentByQueryWebPart.UseCopyUtil = true;
						}
						throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorUnSafeDataMapping", empty));
					}
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindGroup", text2));
				}
				if (isFieldWithGroupNameInList(arrayList, text2, ref field))
				{
					if (isSafeDataMapping(field, slotName))
					{
						addFieldIntoDataMapping(field, stringBuilder, dataMappingFields);
						num++;
						continue;
					}
					if ("LinkUrl".Equals(slotName))
					{
						contentByQueryWebPart.UseCopyUtil = true;
					}
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorUnSafeDataMapping", empty));
				}
				if (string.IsNullOrEmpty(text2))
				{
					throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorMultipleGroup", empty));
				}
				throw new WebPartPageUserException(Resources.GetFormattedString("CbqErrorCannotFindGroup", text2));
			}
			if (isShown)
			{
				if (num > 0)
				{
					numberOfDataViewMapping++;
				}
				if (num > 1)
				{
					numberOfDataViewMultiMapping++;
				}
			}
			return stringBuilder.ToString();
		}
	}

	private static bool isFieldWithGroupNameInList(ArrayList fieldList, string groupName, ref SPField field)
	{
		for (int i = 0; i < fieldList.Count; i = checked(i + 1))
		{
			object obj = fieldList[i];
			field = (SPField)((obj is SPField) ? obj : null);
			if (groupName.Equals(field.Group, StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(groupName) && field.Group.Equals("_Hidden", StringComparison.OrdinalIgnoreCase) && !field.InternalName.Equals("BaseName", StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
		}
		return false;
	}

	private static void addFieldIntoDataMapping(SPField field, StringBuilder dataMappingResult, StringBuilder dataMappingFields)
	{
		string field2 = "{" + field.Id.ToString() + "}";
		addFieldIntoString(dataMappingResult, field2, ",", field.InternalName, ",", field.TypeAsString, ";");
		if (dataMappingFields != null)
		{
			addFieldIntoString(dataMappingFields, field2, ",", field.TypeAsString, ";");
		}
	}

	private bool isSafeDataMapping(SPField field, string slotName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		if ("LinkUrl".Equals(slotName))
		{
			int selectedIndex = showItemsOfListTypeDropDown.SelectedIndex;
			int num = listTemplateBaseTypeFromTemplateType(showItemsOfListTypeDropDown.Items[selectedIndex].Value);
			if ((int)field.Type != 11)
			{
				if ("FileRef".Equals(field.InternalName))
				{
					if (targetList == null || (int)targetList.BaseType == 0 || (int)targetList.BaseType == 5 || (int)targetList.BaseType == 4)
					{
						if (targetList == null && num != 0 && num != 4)
						{
							return num != 5;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private int listTemplateBaseTypeFromTemplateType(string templateTypeString)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I4, but got Unknown
		int num = int.Parse(templateTypeString, CultureInfo.InvariantCulture);
		if (num == 301)
		{
			return 0;
		}
		SPListTemplateCollection currentListTemplates = GetCurrentListTemplates();
		foreach (SPListTemplate item in (SPBaseCollection)currentListTemplates)
		{
			SPListTemplate val = item;
			if ((int)val.Type == num)
			{
				return (int)val.BaseType;
			}
		}
		throw new ArgumentException(Resources.GetString("ErrorCbqNoSuchTemplateType"));
	}

	internal static void addFieldIntoString(StringBuilder sb, string field, string delim)
	{
		sb.Append(field);
		sb.Append(delim);
	}

	internal static void addFieldIntoString(StringBuilder sb, string field1, string delim1, string field2, string delim2)
	{
		addFieldIntoString(sb, field1, delim1);
		addFieldIntoString(sb, field2, delim2);
	}

	internal static void addFieldIntoString(StringBuilder sb, string field1, string delim1, string field2, string delim2, string field3, string delim3)
	{
		addFieldIntoString(sb, field1, delim1);
		addFieldIntoString(sb, field2, delim2);
		addFieldIntoString(sb, field3, delim3);
	}

	internal static string getFilterDisplayValue(string filterValue, string filterType)
	{
		string result = filterValue;
		if (filterType.Equals("Text", StringComparison.OrdinalIgnoreCase))
		{
			result = SPHttpUtility.HtmlDecode(filterValue);
		}
		return result;
	}

	private void populateCBQControls()
	{
		bool clearInvalidMappings = false;
		ApplySourceControlGroupChanges(supressExceptions: true, out clearInvalidMappings);
		populateData();
		populateContentTypeGroupDropDown();
		populateContentTypeDropDown();
		populateListTypeDropDown();
		populateAdditionalFiltersControlGroup();
		populateGroupingAndSortingControlGroup();
		populateStylesControlGroup();
		populateFieldsToDisplayControlGroup(clearInvalidMappings);
		populateFeedControlGroup();
		populateAudienceTargetingControlGroup();
		populateTaxonomyContextControlGroup();
	}

	private static void populateSetDropDownSelection(HtmlSelect dropdown, string value)
	{
		ListItem listItem = dropdown.Items.FindByValue(value);
		if (listItem != null)
		{
			dropdown.SelectedIndex = -1;
			listItem.Selected = true;
		}
	}

	private static void populateSetDropDownSelection(DropDownList dropdown, string value)
	{
		ListItem listItem = dropdown.Items.FindByValue(value);
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	private void populateSourceControlGroup()
	{
		switch (contentByQueryWebPart.CurrentQueryScope())
		{
		case ContentByQueryWebPart.QueryScope.List:
			showItemsFromListRadioButton.Checked = true;
			populateShowItemsFromListTextBox();
			break;
		case ContentByQueryWebPart.QueryScope.SiteCollection:
			showItemsFromAllSitesRadioButton.Checked = true;
			break;
		case ContentByQueryWebPart.QueryScope.WebAndBelow:
			showItemsFromSiteRadioButton.Checked = true;
			populateShowItemsFromSiteTextBox();
			break;
		}
	}

	private void populateShowItemsFromSiteTextBox()
	{
		showItemsFromSiteTextBox.Text = ContentByQueryWebPart.MakeServerRelUrl(contentByQueryWebPart.WebUrl);
	}

	private void populateShowItemsFromListTextBox()
	{
		string text;
		try
		{
			text = getQueryListUrl();
		}
		catch (WebPartPageUserException)
		{
			text = string.Empty;
		}
		showItemsFromListTextBox.Text = text;
	}

	private void populateListTypeDropDown()
	{
		showItemsOfListTypeDropDown.Items.Clear();
		SortedList sortedList = new SortedList();
		AppendListTypes(sortedList, GetCurrentListTemplates());
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,posts_schema_blg_title;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		ListItem listItem = new ListItem(localizedString, ((Enum)(SPListTemplateType)301).ToString("d"));
		sortedList[listItem.Text] = listItem;
		listItem.Attributes.Add("BaseType", "0");
		ListItem[] array = new ListItem[sortedList.Count];
		sortedList.Values.CopyTo(array, 0);
		showItemsOfListTypeDropDown.Items.AddRange(array);
		string value = contentByQueryWebPart.BaseType;
		if (string.IsNullOrEmpty(value))
		{
			value = contentByQueryWebPart.ServerTemplate;
		}
		if (string.IsNullOrEmpty(value))
		{
			value = "850";
		}
		populateSetDropDownSelection(showItemsOfListTypeDropDown, value);
		if (targetList != null)
		{
			showItemsOfListTypeDropDown.Disabled = true;
		}
		else
		{
			showItemsOfListTypeDropDown.Disabled = false;
		}
	}

	private static void AppendListTypes(SortedList sortedListItems, SPListTemplateCollection listTypes)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (sortedListItems == null || listTypes == null)
		{
			return;
		}
		foreach (SPListTemplate item in (SPBaseCollection)listTypes)
		{
			SPListTemplate val = item;
			int num = (int)val.Type;
			if (num != 110 && num != 118 && num != 117 && num != 10102 && num != 600)
			{
				string text = val.Name;
				int num2 = 1;
				if (sortedListItems.ContainsKey(text))
				{
					num2 = checked(num2 + 1);
					text = val.Name + " (" + num2 + ")";
				}
				ListItem listItem = new ListItem(text, Convert.ToString(num, CultureInfo.InvariantCulture));
				sortedListItems[listItem.Text] = listItem;
				listItem.Attributes.Add("BaseType", ((Enum)val.BaseType).ToString("D"));
			}
		}
	}

	private bool IsEqualToCTBeginsWithId(SPContentType ct)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return string.Compare(((object)((contentByQueryWebPart.CurrentQueryScope() != ContentByQueryWebPart.QueryScope.List) ? ct.Id : ct.Parent.Id)/*cast due to .constrained prefix*/).ToString(), contentByQueryWebPart.ContentTypeBeginsWithId, StringComparison.OrdinalIgnoreCase) == 0;
	}

	private void populateContentTypeGroupDropDown()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		showItemsOfContentTypeGroupDropDown.Items.Clear();
		SortedList sortedList = new SortedList();
		string value = "";
		IDictionaryEnumerator enumerator = contentTypes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPContentType val = (SPContentType)enumerator.Value;
			if (!sortedList.ContainsKey(val.Group))
			{
				ListItem value2 = new ListItem(val.Group, val.Group);
				sortedList[val.Group] = value2;
			}
			if (string.Compare(val.Name, contentByQueryWebPart.ContentTypeName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				value = val.Group;
			}
			else if (IsEqualToCTBeginsWithId(val))
			{
				value = val.Group;
			}
		}
		ListItem[] array = new ListItem[sortedList.Count];
		sortedList.Values.CopyTo(array, 0);
		showItemsOfContentTypeGroupDropDown.Items.AddRange(array);
		ListItem item = new ListItem(showItemsFromAllContentTypeLabelText, "");
		showItemsOfContentTypeGroupDropDown.Items.Insert(0, item);
		populateSetDropDownSelection(showItemsOfContentTypeGroupDropDown, value);
	}

	private void populateContentTypeDropDown()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		showItemsOfContentTypeDropDown.Items.Clear();
		if (targetList == null)
		{
			showChildrensOfContentTypeCheckbox.Checked = true;
			showChildrensOfContentTypeCheckbox.Enabled = false;
		}
		else
		{
			showChildrensOfContentTypeCheckbox.Checked = false;
			showChildrensOfContentTypeCheckbox.Enabled = true;
		}
		string value = contentByQueryWebPart.ContentTypeName;
		IDictionaryEnumerator enumerator = contentTypes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPContentType val = (SPContentType)enumerator.Value;
			ListItem item = new ListItem(val.Name, val.Name);
			showItemsOfContentTypeDropDown.Items.Add(item);
			if (IsEqualToCTBeginsWithId(val))
			{
				value = val.Name;
				showChildrensOfContentTypeCheckbox.Checked = true;
			}
		}
		ListItem item2 = new ListItem(showItemsFromAllContentTypeLabelText, "");
		showItemsOfContentTypeDropDown.Items.Insert(0, item2);
		populateSetDropDownSelection(showItemsOfContentTypeDropDown, value);
	}

	private void populateAudienceTargetingControlGroup()
	{
		if (filterAudiencesCheckBox != null)
		{
			filterAudiencesCheckBox.Checked = contentByQueryWebPart.FilterByAudience;
		}
		if (filterAudiencesUntargetedCheckBox != null)
		{
			filterAudiencesUntargetedCheckBox.Checked = contentByQueryWebPart.ShowUntargetedItems;
		}
	}

	private void populateTaxonomyContextControlGroup()
	{
		if (filterByContextTermCheckBox != null && filterByContextTermCheckBox.Enabled)
		{
			filterByContextTermCheckBox.Checked = contentByQueryWebPart.FilterByContextTerm;
		}
	}

	private void populateAdditionalFiltersControlGroup()
	{
		populateFilterFieldDropDown(filter1FieldDropDown, contentByQueryWebPart.FilterField1, ShowFieldCondition.Filterable);
		populateFilterOperatorDropDown(filter1OperatorDropDown, contentByQueryWebPart.FilterOperator1);
		if (string.IsNullOrEmpty(contentByQueryWebPart.FilterDisplayValue1) && !string.IsNullOrEmpty(contentByQueryWebPart.FilterValue1))
		{
			contentByQueryWebPart.FilterDisplayValue1 = getFilterDisplayValue(contentByQueryWebPart.FilterValue1, contentByQueryWebPart.FilterType1);
		}
		populateFilterValueTextBox(filter1ValueTextBox, contentByQueryWebPart.FilterField1, contentByQueryWebPart.FilterDisplayValue1, contentByQueryWebPart.FilterType1, contentByQueryWebPart.FilterIncludeChildren1, contentByQueryWebPart.Filter1IsCustomValue, filter1DateTodayRadioButton, filter1DateValueRadioButton, filter1DateCustomRadioButton, filter1DateControl, filter1DateCustomTextBox, filter1UserMeRadioButton, filter1UserValueRadioButton, filter1UserCustomRadioButton, filter1UserValuePeopleEditor, filter1UserCustomTextBox, filter1BooleanYesRadioButton, filter1BooleanNoRadioButton, filter1BooleanCustomRadioButton, filter1BooleanCustomTextBox, filter1TaxValueRadioButton, filter1TaxCustomRadioButton, filter1TaxFieldControl, filter1TaxCustomTextBox, filter1IncludeChildrenTaxFieldCheckBox);
		populateFilterChainingRadioGroup(filter1AndRadioButton, filter1OrRadioButton, contentByQueryWebPart.Filter1ChainingOperator);
		populateFilterFieldDropDown(filter2FieldDropDown, contentByQueryWebPart.FilterField2, ShowFieldCondition.Filterable);
		populateFilterOperatorDropDown(filter2OperatorDropDown, contentByQueryWebPart.FilterOperator2);
		if (string.IsNullOrEmpty(contentByQueryWebPart.FilterDisplayValue2) && !string.IsNullOrEmpty(contentByQueryWebPart.FilterValue2))
		{
			contentByQueryWebPart.FilterDisplayValue2 = getFilterDisplayValue(contentByQueryWebPart.FilterValue2, contentByQueryWebPart.FilterType2);
		}
		populateFilterValueTextBox(filter2ValueTextBox, contentByQueryWebPart.FilterField2, contentByQueryWebPart.FilterDisplayValue2, contentByQueryWebPart.FilterType2, contentByQueryWebPart.FilterIncludeChildren2, contentByQueryWebPart.Filter2IsCustomValue, filter2DateTodayRadioButton, filter2DateValueRadioButton, filter2DateCustomRadioButton, filter2DateControl, filter2DateCustomTextBox, filter2UserMeRadioButton, filter2UserValueRadioButton, filter2UserCustomRadioButton, filter2UserValuePeopleEditor, filter2UserCustomTextBox, filter2BooleanYesRadioButton, filter2BooleanNoRadioButton, filter2BooleanCustomRadioButton, filter2BooleanCustomTextBox, filter2TaxValueRadioButton, filter2TaxCustomRadioButton, filter2TaxFieldControl, filter2TaxCustomTextBox, filter2IncludeChildrenTaxFieldCheckBox);
		populateFilterChainingRadioGroup(filter2AndRadioButton, filter2OrRadioButton, contentByQueryWebPart.Filter2ChainingOperator);
		populateFilterFieldDropDown(filter3FieldDropDown, contentByQueryWebPart.FilterField3, ShowFieldCondition.Filterable);
		populateFilterOperatorDropDown(filter3OperatorDropDown, contentByQueryWebPart.FilterOperator3);
		if (string.IsNullOrEmpty(contentByQueryWebPart.FilterDisplayValue3) && !string.IsNullOrEmpty(contentByQueryWebPart.FilterValue3))
		{
			contentByQueryWebPart.FilterDisplayValue3 = getFilterDisplayValue(contentByQueryWebPart.FilterValue3, contentByQueryWebPart.FilterType3);
		}
		populateFilterValueTextBox(filter3ValueTextBox, contentByQueryWebPart.FilterField3, contentByQueryWebPart.FilterDisplayValue3, contentByQueryWebPart.FilterType3, contentByQueryWebPart.FilterIncludeChildren3, contentByQueryWebPart.Filter3IsCustomValue, filter3DateTodayRadioButton, filter3DateValueRadioButton, filter3DateCustomRadioButton, filter3DateControl, filter3DateCustomTextBox, filter3UserMeRadioButton, filter3UserValueRadioButton, filter3UserCustomRadioButton, filter3UserValuePeopleEditor, filter3UserCustomTextBox, filter3BooleanYesRadioButton, filter3BooleanNoRadioButton, filter3BooleanCustomRadioButton, filter3BooleanCustomTextBox, filter3TaxValueRadioButton, filter3TaxCustomRadioButton, filter3TaxFieldControl, filter3TaxCustomTextBox, filter3IncludeChildrenTaxFieldCheckBox);
	}

	private static void populateFilterChainingRadioGroup(RadioButton andRadioButton, RadioButton orRadioButton, ContentByQueryWebPart.FilterChainingOperator chainingOperator)
	{
		if (chainingOperator == ContentByQueryWebPart.FilterChainingOperator.And)
		{
			andRadioButton.Checked = true;
		}
		else
		{
			orRadioButton.Checked = true;
		}
	}

	private void populateFilterFieldDropDown(HtmlSelect fieldDropDown, string selectedValue, ShowFieldCondition showCondition)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		fieldDropDown.Items.Clear();
		ListItem item = new ListItem(noneFilterLabelText, "");
		fieldDropDown.Items.Add(item);
		string text = ((showCondition != ShowFieldCondition.Filterable) ? contentByQueryWebPart.AdditionalGroupAndSortFields : contentByQueryWebPart.AdditionalFilterFields);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			foreach (string text2 in array)
			{
				string[] array2 = text2.Split(',');
				string text3 = array2[0];
				if (!string.IsNullOrEmpty(text3))
				{
					string text4 = ((array2.Length <= 1) ? text3 : array2[1]);
					ListItem item2 = new ListItem(text4, text3);
					fieldDropDown.Items.Add(item2);
				}
			}
		}
		Guid parsedGuid = Guid.Empty;
		bool flag = StringUtility.TryParseGuid(selectedValue, out parsedGuid);
		IDictionaryEnumerator enumerator = fields.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string text5 = (string)enumerator.Key;
			SPField val = (SPField)enumerator.Value;
			if ((showCondition == ShowFieldCondition.Filterable && val.Filterable) || (showCondition == ShowFieldCondition.Sortable && val.Sortable))
			{
				if (targetList != null)
				{
					ListItem item3 = new ListItem(text5, val.InternalName);
					fieldDropDown.Items.Add(item3);
				}
				else
				{
					ListItem item4 = new ListItem(text5, val.Id.ToString("B"));
					fieldDropDown.Items.Add(item4);
				}
				if (!flag && targetList == null && selectedValue.Equals(val.InternalName, StringComparison.OrdinalIgnoreCase))
				{
					selectedValue = val.Id.ToString("B");
				}
			}
		}
		if (!string.IsNullOrEmpty(selectedValue) && fieldDropDown.Items.FindByValue(selectedValue) == null)
		{
			try
			{
				parsedGuid = new Guid(selectedValue);
				selectedValue = ((targetList == null) ? parsedGuid.ToString("B") : GetCurrentFields()[parsedGuid].InternalName);
			}
			catch (FormatException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		populateSetDropDownSelection(fieldDropDown, selectedValue);
	}

	private void populateFilterOperatorDropDown(DropDownList filterDropDown, ContentByQueryWebPart.FilterFieldQueryOperator currentValue)
	{
		filterDropDown.Items.Clear();
		int length = filterOperators.GetLength(0);
		for (int i = 0; i < length; i = checked(i + 1))
		{
			ListItem listItem = new ListItem(filterOperators[i][0], filterOperators[i][1]);
			if (string.Compare(listItem.Value, currentValue.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				listItem.Selected = true;
			}
			filterDropDown.Items.Add(listItem);
		}
	}

	private void populateFilterValueTextBox(TextBox filterValueTextBox, string filterField, string currentValue, string fieldtype, bool includeChildren, bool isCustomValue, RadioButton filterTodayDate, RadioButton filterSpecificDate, RadioButton filterCustomDate, DateTimeControl filterDateTime, TextBox filterDateTextBox, RadioButton filterUserMeRadioButton, RadioButton filterUserValueRadioButton, RadioButton filterUserCustomRadioButton, PeopleEditor filterUserValue, TextBox filterUserTextBox, RadioButton filterBooleanYesRadioButton, RadioButton filterBooleanNoRadioButton, RadioButton filterBooleanCustomRadioButton, TextBox filterBooleanCustomTextBox, RadioButton filterTaxValueRadioButton, RadioButton filterTaxCustomRadioButton, TaxonomyWebTaggingControl filterTaxFieldControl, TextBox filterTaxTextBox, CheckBox filterIncludeChildrenTaxField)
	{
		if (fieldtype != null && fieldtype.Equals("DateTime", StringComparison.OrdinalIgnoreCase))
		{
			if (isCustomValue)
			{
				filterTodayDate.Checked = false;
				filterSpecificDate.Checked = false;
				filterCustomDate.Checked = true;
				filterDateTextBox.Text = currentValue;
				return;
			}
			if (string.Compare(currentValue, "[Today]", StringComparison.OrdinalIgnoreCase) != 0)
			{
				filterTodayDate.Checked = false;
				filterSpecificDate.Checked = true;
				filterCustomDate.Checked = false;
				try
				{
					filterDateTime.SelectedDate = SPUtility.CreateDateTimeFromISO8601DateTimeString(currentValue);
					return;
				}
				catch (FormatException)
				{
					filterDateTime.SelectedDate = DateTime.Today;
					return;
				}
				catch (ArithmeticException)
				{
					filterDateTime.SelectedDate = DateTime.Today;
					return;
				}
				catch (ArgumentException)
				{
					filterDateTime.SelectedDate = DateTime.Today;
					return;
				}
			}
			filterTodayDate.Checked = true;
			filterSpecificDate.Checked = false;
			filterCustomDate.Checked = false;
		}
		else if (fieldtype != null && fieldtype.Equals("User", StringComparison.OrdinalIgnoreCase))
		{
			if (isCustomValue)
			{
				filterUserMeRadioButton.Checked = false;
				filterUserValueRadioButton.Checked = false;
				filterUserCustomRadioButton.Checked = true;
				filterUserTextBox.Text = currentValue;
				return;
			}
			if (string.Compare(currentValue, "[Me]", StringComparison.OrdinalIgnoreCase) == 0)
			{
				filterUserMeRadioButton.Checked = true;
				filterUserValueRadioButton.Checked = false;
				filterUserCustomRadioButton.Checked = false;
				return;
			}
			filterUserMeRadioButton.Checked = false;
			filterUserValueRadioButton.Checked = true;
			filterUserCustomRadioButton.Checked = false;
			if (ContentByQueryWebPart.userLookupRegex.IsMatch(currentValue))
			{
				currentValue = ContentByQueryWebPart.userLookupRegex.Match(currentValue).Groups[2].Value;
			}
			filterUserValue.CommaSeparatedAccounts = currentValue;
		}
		else if (fieldtype != null && fieldtype.Equals("Boolean", StringComparison.OrdinalIgnoreCase))
		{
			if (isCustomValue)
			{
				filterBooleanCustomRadioButton.Checked = true;
				filterBooleanCustomTextBox.Text = currentValue;
			}
			else if (string.Compare(currentValue, "1", StringComparison.OrdinalIgnoreCase) == 0)
			{
				filterBooleanYesRadioButton.Checked = true;
			}
			else
			{
				filterBooleanNoRadioButton.Checked = true;
			}
		}
		else if (fieldtype != null && (fieldtype.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) || fieldtype.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase)))
		{
			if (isCustomValue)
			{
				filterTaxCustomRadioButton.Checked = true;
				filterTaxValueRadioButton.Checked = false;
				filterTaxTextBox.Text = currentValue;
			}
			else
			{
				filterTaxCustomRadioButton.Checked = false;
				filterTaxValueRadioButton.Checked = true;
				filterTaxFieldControl.Text = currentValue;
			}
			populateTaxFieldControl(filterTaxFieldControl, filterField);
			filterIncludeChildrenTaxField.Checked = includeChildren;
		}
		else
		{
			filterValueTextBox.Text = currentValue;
		}
	}

	private void populateTaxFieldControl(TaxonomyWebTaggingControl taxFieldControl, string filterField)
	{
		TaxonomyField taxonomyField = null;
		SPField val = null;
		try
		{
			Guid guid = new Guid(filterField);
			val = GetCurrentFields()[guid];
		}
		catch (FormatException)
		{
			val = GetCurrentFields().GetFieldByInternalName(filterField);
		}
		if (val != null)
		{
			if (val.Id != ContentByQueryWebPartConstants.catchAllId)
			{
				taxonomyField = val as TaxonomyField;
				taxFieldControl.SSPList = taxonomyField.SspId.ToString();
				taxFieldControl.TermSetList = taxonomyField.TermSetId.ToString();
				taxFieldControl.IsMulti = ((SPFieldLookup)taxonomyField).AllowMultipleValues;
				taxFieldControl.FieldName = ((SPField)taxonomyField).Title;
				taxFieldControl.FieldId = ((SPField)taxonomyField).Id.ToString();
				if (taxonomyField.IsKeyword)
				{
					taxFieldControl.IsSpanTermSets = true;
					taxFieldControl.IsSpanTermStores = true;
					taxFieldControl.IsDisplayPickerButton = false;
					taxFieldControl.TermSetList = Guid.Empty.ToString();
					taxFieldControl.SSPList = Guid.Empty.ToString();
				}
				else
				{
					taxFieldControl.SSPList = taxonomyField.SspId.ToString();
					taxFieldControl.TermSetList = taxonomyField.TermSetId.ToString();
				}
			}
			else
			{
				taxFieldControl.IsMulti = true;
				taxFieldControl.FieldName = val.Title;
				taxFieldControl.FieldId = val.Id.ToString();
				taxFieldControl.IsDisplayPickerButton = false;
				taxFieldControl.IsIncludeDeprecated = true;
				taxFieldControl.IsSpanTermSets = true;
				taxFieldControl.IsSpanTermStores = true;
				taxFieldControl.TermSetList = Guid.Empty.ToString();
				taxFieldControl.SSPList = Guid.Empty.ToString();
			}
		}
		taxFieldControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
	}

	private void populateGroupingAndSortingControlGroup()
	{
		populateFilterFieldDropDown(groupItemsByDropDown, contentByQueryWebPart.GroupBy, ShowFieldCondition.Sortable);
		ListItem item = new ListItem(groupByAudienceLabelText, CrossListQueryCacheConstants.AudienceFieldColumnId);
		groupItemsByDropDown.Items.Insert(1, item);
		if (contentByQueryWebPart.CurrentQueryScope() != ContentByQueryWebPart.QueryScope.List)
		{
			ListItem item2 = new ListItem(groupBySiteLabelText, "ProjectProperty.Title");
			groupItemsByDropDown.Items.Insert(2, item2);
		}
		populateSetDropDownSelection(groupItemsByDropDown, contentByQueryWebPart.GroupBy);
		if (contentByQueryWebPart.GroupByDirection == ContentByQueryWebPart.SortDirection.Asc)
		{
			showGroupsInAscOrderRadioButton.Checked = true;
		}
		else
		{
			showGroupsInDescOrderRadioButton.Checked = true;
		}
		populateDisplayColumnsDropDown();
		populateFilterFieldDropDown(sortItemsByDropDown, contentByQueryWebPart.SortBy, ShowFieldCondition.Sortable);
		if (contentByQueryWebPart.SortByDirection == ContentByQueryWebPart.SortDirection.Asc)
		{
			showItemsInAscOrderRadioButton.Checked = true;
		}
		else
		{
			showItemsInDescOrderRadioButton.Checked = true;
		}
		if (contentByQueryWebPart.ItemLimit == -1)
		{
			limitNumberOfItemsCheckBox.Checked = false;
			itemLimitTextBox.Text = Convert.ToString(15, CultureInfo.InvariantCulture);
		}
		else
		{
			limitNumberOfItemsCheckBox.Checked = true;
			itemLimitTextBox.Text = contentByQueryWebPart.ItemLimit.ToString(CultureInfo.InvariantCulture);
		}
	}

	private void populateDisplayColumnsDropDown()
	{
		numberOfColumnsDropDown.Items.Clear();
		for (int i = 1; i < 6; i = checked(i + 1))
		{
			string text = i.ToString(CultureInfo.InvariantCulture);
			ListItem item = new ListItem(text, text);
			numberOfColumnsDropDown.Items.Add(item);
		}
		string value = contentByQueryWebPart.DisplayColumns.ToString(CultureInfo.InvariantCulture);
		populateSetDropDownSelection(numberOfColumnsDropDown, value);
	}

	private void populateStylesControlGroup()
	{
		populateItemStylesDropDown();
		populateGroupStylesDropDown();
		playMediaInBrowserCheckbox.Checked = contentByQueryWebPart.PlayMediaInBrowser;
	}

	private void populateFieldsToDisplayControlGroup(bool clearInvalidMappings)
	{
		ArrayList allSlotNames = contentByQueryWebPart.AllSlotNames;
		Hashtable stringAsHashTable = getStringAsHashTable(contentByQueryWebPart.DataMappings, '|', ':');
		Hashtable stringAsHashTable2 = getStringAsHashTable(contentByQueryWebPart.CommonViewFields, ';', ',');
		checked
		{
			for (int i = 0; i < allSlotNames.Count; i++)
			{
				string text = allSlotNames[i] as string;
				string text2 = string.Empty;
				if (stringAsHashTable.Contains(text))
				{
					text2 = stringAsHashTable[text] as string;
					if (clearInvalidMappings && "LinkUrl".Equals(text))
					{
						StringBuilder stringBuilder = new StringBuilder();
						string[] array = text2.Trim().Split(';');
						for (int j = 0; j < array.Length; j++)
						{
							string text3 = array[j].Trim();
							if (!string.IsNullOrEmpty(text3))
							{
								string[] array2 = text3.Trim().Split(',');
								Guid fieldId = Guid.Empty;
								string internalName = string.Empty;
								if (array2.Length > 1)
								{
									fieldId = new Guid(array2[0]);
									internalName = array2[1];
								}
								SPField dataMappingField = getDataMappingField(fieldId, internalName, SPContext.Current.Web);
								if (isSafeDataMapping(dataMappingField, text))
								{
									addFieldIntoDataMapping(dataMappingField, stringBuilder, null);
								}
							}
						}
						text2 = stringBuilder.ToString();
					}
					text2 = getDisplayedDataViewMapping(SPContext.Current.Web, text2);
				}
				else if (stringAsHashTable2.ContainsKey(text))
				{
					SPField dataMappingField2 = getDataMappingField(Guid.Empty, text, SPContext.Current.Web);
					text2 = ContentByQueryWebPart.GetFieldTitle(dataMappingField2);
				}
				fieldsToDisplayTextBoxes[i].Text = text2;
			}
		}
	}

	private SPField getDataMappingField(Guid fieldId, string internalName, SPWeb web)
	{
		SPField result = null;
		if (contentByQueryWebPart.CurrentQueryScope() == ContentByQueryWebPart.QueryScope.List)
		{
			if (targetList != null)
			{
				result = ContentByQueryWebPart.getFieldFromCollection(Guid.Empty, internalName, targetList.Fields);
			}
		}
		else if (web != null)
		{
			result = ContentByQueryWebPart.getFieldFromCollection(fieldId, internalName, web.AvailableFields);
		}
		return result;
	}

	private string getDisplayedDataViewMapping(SPWeb web, string input)
	{
		if (string.IsNullOrEmpty(input) || web == null)
		{
			return string.Empty;
		}
		string[] array = input.Trim().Split(';');
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable allFieldsForDataViewMapping = contentByQueryWebPart.AllFieldsForDataViewMapping;
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			string text = array[i].Trim();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Trim().Split(',');
			Guid fieldId = Guid.Empty;
			string internalName = string.Empty;
			if (array2.Length > 1)
			{
				fieldId = new Guid(array2[0]);
				internalName = array2[1];
			}
			SPField dataMappingField = getDataMappingField(fieldId, internalName, web);
			if (dataMappingField == null)
			{
				continue;
			}
			stringBuilder.Append(ContentByQueryWebPart.GetFieldTitle(dataMappingField));
			ArrayList arrayList = allFieldsForDataViewMapping[ContentByQueryWebPart.GetFieldTitle(dataMappingField)] as ArrayList;
			if (arrayList.Count > 1 && !string.Equals(dataMappingField.Group, "_Hidden", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(" [");
				stringBuilder.Append(dataMappingField.Group);
				stringBuilder.Append("]; ");
				continue;
			}
			if (dataMappingField.InternalName.Equals("FileLeafRef", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Remove(0, stringBuilder.Length);
				stringBuilder.Append(dataMappingField.InternalName);
			}
			stringBuilder.Append("; ");
		}
		return stringBuilder.ToString();
	}

	private void populateFeedControlGroup()
	{
		feedTitleTextBox.Text = contentByQueryWebPart.FeedTitle;
		feedDescriptionTextBox.Text = contentByQueryWebPart.FeedDescription;
		feedEnabledCheckbox.Checked = contentByQueryWebPart.FeedEnabled;
	}

	private void populateItemStylesDropDown()
	{
		contentByQueryWebPart.PopulateItemDropDown(itemStyleDropDown, contentByQueryWebPart.ItemStyle);
	}

	private void populateGroupStylesDropDown()
	{
		contentByQueryWebPart.PopulateHeaderDropDown(groupStyleDropDown, contentByQueryWebPart.GroupStyle);
	}

	private static bool HasMultiValueTaxonomyWithOr(ContentByQueryWebPart.FilterChainingOperator filter1ChainingOperator, ContentByQueryWebPart.FilterChainingOperator filter2ChainingOperator, string filter1Type, string filter2Type, string filter3Type)
	{
		if (filter1ChainingOperator != ContentByQueryWebPart.FilterChainingOperator.Or || string.IsNullOrEmpty(filter2Type) || (!(filter1Type == "TaxonomyFieldTypeMulti") && !(filter2Type == "TaxonomyFieldTypeMulti")))
		{
			if (filter2ChainingOperator == ContentByQueryWebPart.FilterChainingOperator.Or && !string.IsNullOrEmpty(filter3Type))
			{
				if (!(filter2Type == "TaxonomyFieldTypeMulti"))
				{
					return filter3Type == "TaxonomyFieldTypeMulti";
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void applyStateField(HtmlGenericControl sectionContainerControl, string id)
	{
		string text = ((Control)(object)this).Page.Request.Form[sectionContainerControl.ClientID + "_STATEFIELD"];
		if ("1" == text)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "stateFieldClick" + id, "mso_onclick" + id + "();");
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, sectionContainerControl.ClientID + "_STATEFIELD", text);
	}

	private void createClientScripts()
	{
		addListSmtPickerControlClientScript();
		addSiteSmtPickerControlClientScript();
		addListTemplateDropDownClientScript();
		addContentTypeDropDownClientScript();
		addDataClientScript();
		addUpdateQueryDropDownClientScript();
		addLimitCheckBoxClientScript();
		addFeedEnabledCheckBoxClientScript();
		addSourceRadioClientScript();
		addGroupByDropDownClientScript();
		addSortByDropDownClientScript();
		createClientScriptForAudienceControls();
		addFilterGroupScript(1, filter1FieldDropDown, filter1OperatorDropDown, filter1ValueTextBox, filter1DateDiv, filter1DateValueRadioButton, filter1DateCustomRadioButton, filter1DateCustomTextBox, filter1UserDiv, filter1UserValueRadioButton, filter1UserCustomRadioButton, filter1UserValuePeopleEditor, filter1UserCustomTextBox, filter1BooleanDiv, filter1BooleanCustomRadioButton, filter1BooleanCustomTextBox, filter1TaxDiv, filter1TaxCustomRadioButton, filter1TaxFieldControl, filter1TaxCustomTextBox, filter1IncludeChildrenTaxFieldDiv);
		addFilterGroupScript(2, filter2FieldDropDown, filter2OperatorDropDown, filter2ValueTextBox, filter2DateDiv, filter2DateValueRadioButton, filter2DateCustomRadioButton, filter2DateCustomTextBox, filter2UserDiv, filter2UserValueRadioButton, filter2UserCustomRadioButton, filter2UserValuePeopleEditor, filter2UserCustomTextBox, filter2BooleanDiv, filter2BooleanCustomRadioButton, filter2BooleanCustomTextBox, filter2TaxDiv, filter2TaxCustomRadioButton, filter2TaxFieldControl, filter2TaxCustomTextBox, filter2IncludeChildrenTaxFieldDiv);
		addFilterGroupScript(3, filter3FieldDropDown, filter3OperatorDropDown, filter3ValueTextBox, filter3DateDiv, filter3DateValueRadioButton, filter3DateCustomRadioButton, filter3DateCustomTextBox, filter3UserDiv, filter3UserValueRadioButton, filter3UserCustomRadioButton, filter3UserValuePeopleEditor, filter3UserCustomTextBox, filter3BooleanDiv, filter3BooleanCustomRadioButton, filter3BooleanCustomTextBox, filter3TaxDiv, filter3TaxCustomRadioButton, filter3TaxFieldControl, filter3TaxCustomTextBox, filter3IncludeChildrenTaxFieldDiv);
		addFilterAndOrScript(2, filter1OrRadioButton, filter1AndRadioButton);
		addFilterAndOrScript(3, filter2OrRadioButton, filter2AndRadioButton);
		addFieldToDisplayScript();
		addShowHelpTextScript(filterHelpPanel, filterHelpImage, "mso_showFilterHelpHandler");
		addShowHelpTextScript(dataViewMappingHelpPanel, dataViewMappingHelpImage, "mso_showDataViewMappingHelpHandler");
		addShowSiteColumnGalleryScript();
	}

	private void createClientScriptForAudienceControls()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("function ");
		stringBuilder.Append("checkAudience");
		stringBuilder.AppendLine("() {");
		stringBuilder.Append("  var cbAudience = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(filterAudiencesCheckBox.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.Append("  var cbUntargeted = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(filterAudiencesUntargetedCheckBox.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.Append("  var lbUntargeted = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(filterAudiencesUntargetedLabel.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.Append("  var ddlGroupBy = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(groupItemsByDropDown.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.AppendLine("  if (cbAudience == null || cbUntargeted == null || ddlGroupBy == null)");
		stringBuilder.AppendLine("      return;");
		stringBuilder.AppendLine(" var groupByAudienceIndex = 1;");
		stringBuilder.AppendLine("  if (!cbAudience.checked)");
		stringBuilder.AppendLine("  {");
		stringBuilder.AppendLine("    cbUntargeted.disabled = true;");
		stringBuilder.AppendLine("    lbUntargeted.disabled = true;");
		stringBuilder.AppendLine("    cbUntargeted.checked = false;");
		stringBuilder.AppendLine("    if (ddlGroupBy.options.selectedIndex == groupByAudienceIndex)");
		stringBuilder.AppendLine("      ddlGroupBy.options.selectedIndex = 0;");
		stringBuilder.AppendLine("    if (ddlGroupBy.options[groupByAudienceIndex].value == '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CrossListQueryCacheConstants.AudienceFieldColumnId) + "')");
		stringBuilder.AppendLine("      ddlGroupBy.remove(groupByAudienceIndex);");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  else");
		stringBuilder.AppendLine("  {");
		stringBuilder.AppendLine("    cbUntargeted.disabled = false;");
		stringBuilder.AppendLine("    lbUntargeted.disabled = false;");
		stringBuilder.AppendLine("    if (ddlGroupBy.options[groupByAudienceIndex].value != '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CrossListQueryCacheConstants.AudienceFieldColumnId) + "')");
		stringBuilder.AppendLine("    {");
		stringBuilder.AppendLine("      var optAudience = document.createElement('option');");
		stringBuilder.AppendLine("      optAudience.value = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(CrossListQueryCacheConstants.AudienceFieldColumnId) + "';");
		stringBuilder.AppendLine("      optAudience.text = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(groupByAudienceLabelText) + "';");
		stringBuilder.AppendLine("      ddlGroupBy.options.add(optAudience, groupByAudienceIndex);");
		stringBuilder.AppendLine("    }");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("}");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "__AUDIENCECONTROLS__", stringBuilder.ToString());
	}

	private void addLimitCheckBoxClientScript()
	{
		string text = "\r\n                function mso_toggleEnableItemLimitTextBox()\r\n                {\r\n                    if (!document.getElementById) return;\r\n                \r\n                    var itemLimitTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(itemLimitTextBox.ClientID) + "')\r\n                    var itemLimitTextBoxLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(itemLimitLabel.ClientID) + "')\r\n                    var itemLimitCheckBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(limitNumberOfItemsCheckBox.ClientID) + "')\r\n                    var itemLimitValidator = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(itemLimitValidator.ClientID) + "')\r\n                    \r\n                    if (itemLimitTextBox == null\r\n                        || itemLimitCheckBox == null\r\n                        || itemLimitValidator == null\r\n                        || itemLimitTextBoxLabel == null) return;\r\n                    \r\n                    itemLimitTextBox.disabled = !itemLimitCheckBox.checked;\r\n                    itemLimitTextBoxLabel.disabled = !itemLimitCheckBox.checked;\r\n                    ValidatorEnable(itemLimitValidator, itemLimitCheckBox.checked);\r\n                }";
		string text2 = "\r\n                function addDisplayLimitCheck()\r\n                {\r\n                    var buttonSection = document.getElementById('MSOTlPn_ToolPaneButtons');\r\n                    for (var i = 0; i < buttonSection.childNodes.length; i++)\r\n                    {\r\n                        var button = buttonSection.childNodes[i];\r\n                        if (button.nodeType == '1' &&\r\n                            (button.id.indexOf('OKBtn') > 0 ||\r\n                             button.id.indexOf('AppBtn') > 0))\r\n                        {\r\n                            var oldonclick = (button.onclick)?button.onclick:function(){};\r\n                            button.onclick = function()\r\n                            {\r\n                                var itemLimitTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(itemLimitTextBox.ClientID) + "');\r\n                                if (itemLimitTextBox != null && itemLimitTextBox.value > 100)\r\n                                {\r\n                                    if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("CBQDisplayLimitWarning")) + "'))\r\n                                        oldonclick();\r\n                                    else\r\n                                        return false;\r\n                                }\r\n                                else\r\n                                {\r\n                                    oldonclick();\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n                }\r\n                ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "toggleItemLimitTextBox", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "toggleItemLimitTextBoxOnLoad", "mso_toggleEnableItemLimitTextBox();");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "checkDisplayLimit", text2);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "checkDisplayLimitOnLoad", "addDisplayLimitCheck();");
	}

	private void addFeedEnabledCheckBoxClientScript()
	{
		string text = "\r\n                function mso_toggleEnableFeedTextBoxes()\r\n                {\r\n                    if (!document.getElementById) return;\r\n                \r\n                    var feedEnableCheckBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedEnabledCheckbox.ClientID) + "')\r\n                    var feedEnableLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedEnabledLabel.ClientID) + "')\r\n                    \r\n                    var feedDescriptionTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedDescriptionTextBox.ClientID) + "')\r\n                    var feedDescriptionLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedDescriptionLabel.ClientID) + "')\r\n\r\n                    var feedTitleTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedTitleTextBox.ClientID) + "')\r\n                    var feedTitleLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(feedTitleLabel.ClientID) + "')\r\n\r\n                    if (feedEnableCheckBox == null\r\n                        || feedEnableLabel == null\r\n                        || feedDescriptionTextBox == null\r\n                        || feedDescriptionLabel == null\r\n                        || feedTitleTextBox == null\r\n                        || feedTitleLabel == null) return;\r\n\r\n                    if (feedEnableCheckBox.disabled) feedEnableCheckBox.checked = false;\r\n                    feedEnableLabel.disabled = feedEnableCheckBox.disabled;\r\n                    feedDescriptionTextBox.disabled = !feedEnableCheckBox.checked;\r\n                    feedDescriptionLabel.disabled = !feedEnableCheckBox.checked;\r\n                    feedTitleTextBox.disabled = !feedEnableCheckBox.checked;\r\n                    feedTitleLabel.disabled = !feedEnableCheckBox.checked;\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "toggleEnableFeedTextBoxes", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "toggleEnableFeedTextBoxesOnLoad", "mso_toggleEnableFeedTextBoxes();");
	}

	private void addSourceRadioClientScript()
	{
		string text = "\r\n                function mso_setEnableSourceTextBox()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var listTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromListTextBox.ClientID) + "');\r\n                    var siteTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromSiteTextBox.ClientID) + "');\r\n                    var listBrowseButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(browseListSmtButton.ClientID) + "');\r\n                    var siteBrowseButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(browseSiteSmtButton.ClientID) + "');\r\n                    var allRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromAllSitesRadioButton.ClientID) + "');\r\n                    var siteRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromSiteRadioButton.ClientID) + "');\r\n                    var listRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromListRadioButton.ClientID) + "');\r\n                    var listTypeDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfListTypeDropDown.ClientID) + "');\r\n                    var filterByContextTermCheckbox = document.getElementById('" + ((filterByContextTermCheckBox != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(filterByContextTermCheckBox.ClientID) : "") + "');\r\n                    var filterByContextTermLabel = document.getElementById('" + ((filterByContextTermCheckBoxLabel != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(filterByContextTermCheckBoxLabel.ClientID) : "") + "');\r\n\r\n                    if (listTextBox == null \r\n                        || siteTextBox == null \r\n                        || listBrowseButton == null\r\n                        || siteBrowseButton == null\r\n                        || allRadioButton == null\r\n                        || siteRadioButton == null\r\n                        || listRadioButton == null\r\n                        || listTypeDropDown == null) return;\r\n\r\n                    if (listRadioButton.checked == true)\r\n                    {\r\n                        listTextBox.disabled = false;\r\n                        siteTextBox.disabled = true;\r\n                        listBrowseButton.disabled = false;\r\n                        siteBrowseButton.disabled = true;\r\n                        listTypeDropDown.disabled = true;\r\n                        if (listTextBox.value != '')\r\n                        {\r\n                            disablePostbackControls();\r\n                            __doPostBack('" + showItemsFromListRadioButton.ClientID + "', listTextBox.value);\r\n                        }\r\n                    }\r\n                    else if (siteRadioButton.checked == true)\r\n                    {\r\n                        listTextBox.disabled = true;\r\n                        siteTextBox.disabled = false;\r\n                        listBrowseButton.disabled = true;\r\n                        siteBrowseButton.disabled = false;\r\n                        listTypeDropDown.disabled = false;\r\n                        if (filterByContextTermCheckbox != null)\r\n                        {\r\n                            filterByContextTermCheckbox.disabled = true;\r\n                            filterByContextTermLabel.disabled = true;\r\n                        }\r\n                        if (siteTextBox.value != '')\r\n                        {\r\n                            disablePostbackControls();\r\n                            __doPostBack('" + showItemsFromSiteRadioButton.ClientID + "', siteTextBox.value);\r\n                        }\r\n                    }\r\n                    else if (allRadioButton.checked == true)\r\n                    {\r\n                        listTextBox.disabled = true;\r\n                        siteTextBox.disabled = true;\r\n                        listBrowseButton.disabled = true;\r\n                        siteBrowseButton.disabled = true;\r\n                        listTypeDropDown.disabled = false;\r\n                        if (filterByContextTermCheckbox != null)\r\n                        {\r\n                            filterByContextTermCheckbox.disabled = true;\r\n                            filterByContextTermLabel.disabled = true;\r\n                        }\r\n                        disablePostbackControls();\r\n                        __doPostBack('" + showItemsFromAllSitesRadioButton.ClientID + "', '');\r\n                    }\r\n                }\r\n                function disablePostbackControls()\r\n                {\r\n                    var sourceControls = document.getElementById('" + configureQuerySection.ClientID + "');\r\n                    var buttonControls = document.getElementById('MSOTlPn_ToolPaneButtons');\r\n                    disableAllControls(sourceControls);\r\n                    disableAllControls(buttonControls);\r\n                }\r\n                function disableAllControls(object)\r\n                {\r\n                    if (object != null && typeof(object.disabled) != 'undefined' && !object.disabled)\r\n                        object.disabled = true;\r\n                    if (object.childNodes != null && object.childNodes.length > 0)\r\n                    {\r\n                        for (var i = 0; i < object.childNodes.length; i++)\r\n                            disableAllControls(object.childNodes[i]);\r\n                    }\r\n                }\r\n                ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setEnableSourceTextBox", text);
	}

	private void addGroupByDropDownClientScript()
	{
		string text = "\r\n                function mso_setEnableGroupDropDownOptions()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var groupDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(groupItemsByDropDown.ClientID) + "');\r\n                    var numColumnDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(numberOfColumnsDropDown.ClientID) + "');\r\n                    var numColumnDropDownLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(numberOfColumnsDropDownLabel.ClientID) + "');\r\n                    var groupAscRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showGroupsInAscOrderRadioButton.ClientID) + "');\r\n                    var groupAscRadioButtonLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showGroupsInAscOrderRadioButtonLabel.ClientID) + "');\r\n                    var groupDescRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showGroupsInDescOrderRadioButton.ClientID) + "');\r\n                    var groupDescRadioButtonLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showGroupsInDescOrderRadioButtonLabel.ClientID) + "');\r\n\r\n                    if (groupDropDown == null\r\n                        || numColumnDropDown == null\r\n                        || numColumnDropDownLabel == null\r\n                        || groupAscRadioButton == null\r\n                        || groupAscRadioButtonLabel == null\r\n                        || groupDescRadioButton == null\r\n                        || groupDescRadioButtonLabel == null) return;\r\n\r\n                    var disabled = groupDropDown.value == ''\r\n\r\n                    numColumnDropDown.disabled = disabled;\r\n                    numColumnDropDownLabel.disabled = disabled;\r\n                    groupAscRadioButton.disabled = disabled;\r\n                    groupDescRadioButton.disabled = disabled;\r\n                    groupAscRadioButton.parentNode.disabled = disabled;\r\n                    groupDescRadioButton.parentNode.disabled = disabled;\r\n                    groupAscRadioButtonLabel.disabled = disabled;\r\n                    groupDescRadioButtonLabel.disabled = disabled;\r\n\r\n                    if (!groupAscRadioButton.checked && !groupDescRadioButton.checked)\r\n                    {\r\n                        groupAscRadioButton.checked = true;\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setEnableGroupDropDownOptions", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setEnableGroupDropDownOptionsOnLoad", "mso_setEnableGroupDropDownOptions();");
	}

	private void addSortByDropDownClientScript()
	{
		string text = "\r\n                function mso_setEnableSortDropDownOptions()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var sortDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sortItemsByDropDown.ClientID) + "');\r\n                    var sortAscRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsInAscOrderRadioButton.ClientID) + "');\r\n                    var sortAscRadioButtonLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsInAscOrderRadioButtonLabel.ClientID) + "');\r\n                    var sortDescRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsInDescOrderRadioButton.ClientID) + "');\r\n                    var sortDescRadioButtonLabel = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsInDescOrderRadioButtonLabel.ClientID) + "');\r\n\r\n                    if (sortDropDown == null\r\n                        || sortAscRadioButton == null\r\n                        || sortAscRadioButtonLabel == null\r\n                        || sortDescRadioButton == null\r\n                        || sortDescRadioButtonLabel == null) return;\r\n\r\n                    var disabled = sortDropDown.value == '';\r\n\r\n                    sortAscRadioButton.disabled = disabled;\r\n                    sortDescRadioButton.disabled = disabled;\r\n                    sortAscRadioButton.parentNode.disabled = disabled;\r\n                    sortDescRadioButton.parentNode.disabled = disabled;\r\n                    sortAscRadioButtonLabel.disabled = disabled;\r\n                    sortDescRadioButtonLabel.disabled = disabled;\r\n\r\n                    if (!sortAscRadioButton.checked && !sortDescRadioButton.checked)\r\n                    {\r\n                        sortAscRadioButton.checked = true;\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setEnableSortDropDownOptions", text);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setEnableSortDropDownOptionsOnLoad", "mso_setEnableSortDropDownOptions();");
	}

	private void addFilterGroupScript(int groupNum, HtmlSelect filterFieldDropDown, DropDownList operatorDropDown, TextBox valueTextBox, Panel dateDiv, RadioButton dateValueRadioButton, RadioButton dateCustomRadioButton, TextBox dateCustomTextBox, Panel userDiv, RadioButton userValueRadioButton, RadioButton userCustomRadioButton, PeopleEditor userValuePeopleEditor, TextBox userCustomTextBox, Panel booleanDiv, RadioButton booleanCustomRadioButton, TextBox booleanCustomTextBox, Panel taxDiv, RadioButton taxCustomRadioButton, TaxonomyWebTaggingControl taxControl, TextBox taxCustomTextBox, Panel includeChildrenTaxFieldDiv)
	{
		string text = checked("\r\n                function mso_showValueHandler" + groupNum + "()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var filterFieldDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(filterFieldDropDown.ClientID) + "');\r\n                    var filterOperatorDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(operatorDropDown.ClientID) + "');\r\n                    var filterDateDiv = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(dateDiv.ClientID) + "');\r\n                    var filterUserDiv = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userDiv.ClientID) + "');\r\n                    var filterBooleanDiv = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(booleanDiv.ClientID) + "');\r\n                    var filterTaxDiv = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxDiv.ClientID) + "');\r\n                    var filterTaxControl = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxControl.ClientID) + "');\r\n                    var filterIncludeChildrenTaxFieldDiv = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(includeChildrenTaxFieldDiv.ClientID) + "');\r\n                    var filterValueTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(valueTextBox.ClientID) + "');\r\n           \r\n                    \r\n                    if (filterFieldDropDown == null\r\n                        || filterOperatorDropDown == null\r\n                        || filterDateDiv == null\r\n                        || filterUserDiv == null\r\n                        || filterBooleanDiv == null\r\n                        || filterTaxDiv == null\r\n                        || filterTaxControl == null\r\n                        || filterIncludeChildrenTaxFieldDiv == null\r\n                        || filterValueTextBox == null) return;\r\n\r\n                    var selectedIndex = filterFieldDropDown.selectedIndex;\r\n                    if (selectedIndex == -1) return;\r\n                    var selectedValue = filterFieldDropDown.value;" + getAllOperators() + "var disableState = (selectedValue == '') || filterFieldDropDown.disabled;\r\n                    mso_setDisableFilterOption" + groupNum + "(disableState);\r\n                    if (typeof mso_setDisableFilterGroup" + (groupNum + 1) + " != 'undefined')\r\n                    {\r\n                        mso_setDisableFilterGroup" + (groupNum + 1) + "(disableState);\r\n                        mso_showValueHandler" + (groupNum + 1)) + "();\r\n                    }\r\n                    \r\n                    var fieldType = filterFieldDropDown.options[selectedIndex].getAttribute('fieldType');\r\n                    var isTaxonomyField = filterFieldDropDown.options[selectedIndex].getAttribute('isTaxonomyField');\r\n                    var operatorIndex;\r\n                    if (fieldType != null && fieldType.toUpperCase() == 'DATETIME')\r\n                    {\r\n                        filterDateDiv.style.display = '';\r\n                        filterUserDiv.style.display = 'none';\r\n                        filterBooleanDiv.style.display = 'none';\r\n                        filterTaxDiv.style.display = 'none';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = 'none';\r\n                        filterValueTextBox.style.display = 'none';\r\n                        operatorIndex = operatorIndexList['Other'];\r\n                        mso_setDateOption" + groupNum + "()\r\n                    } \r\n                    else if (fieldType != null && fieldType.toUpperCase() == 'USER')\r\n                    {\r\n                        filterDateDiv.style.display = 'none';\r\n                        filterUserDiv.style.display = '';\r\n                        filterBooleanDiv.style.display = 'none';\r\n                        filterTaxDiv.style.display = 'none';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = 'none';\r\n                        filterValueTextBox.style.display = 'none';\r\n                        operatorIndex = operatorIndexList['Other'];\r\n                        mso_setUserOption" + groupNum + "()\r\n                    } \r\n                    else if (fieldType != null && fieldType.toUpperCase() == 'BOOLEAN')\r\n                    {\r\n                        filterDateDiv.style.display = 'none';\r\n                        filterUserDiv.style.display = 'none';\r\n                        filterBooleanDiv.style.display = '';\r\n                        filterTaxDiv.style.display = 'none';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = 'none';\r\n                        filterValueTextBox.style.display = 'none';\r\n                        operatorIndex = operatorIndexList['Bool'];\r\n                        mso_setBooleanOption" + groupNum + "()\r\n                    } \r\n                    else if (fieldType != null && fieldType.toUpperCase() == 'NUMBER')\r\n                    {\r\n                        filterDateDiv.style.display = 'none';\r\n                        filterUserDiv.style.display = 'none';\r\n                        filterBooleanDiv.style.display = 'none';\r\n                        filterTaxDiv.style.display = 'none';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = 'none';\r\n                        filterValueTextBox.style.display = '';\r\n                        operatorIndex = operatorIndexList['Number'];\r\n                    }\r\n                    else if (isTaxonomyField != null && isTaxonomyField.toUpperCase() == 'TRUE')\r\n                    {\r\n                        var isMultiTaxonomyField = filterFieldDropDown.options[selectedIndex].getAttribute('isMultiTaxonomyField');\r\n                        filterDateDiv.style.display = 'none';\r\n                        filterUserDiv.style.display = 'none';\r\n                        filterBooleanDiv.style.display = 'none';\r\n                        filterTaxDiv.style.display = '';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = '';\r\n                        var isMulti = false;\r\n                        if (isMultiTaxonomyField != null && isMultiTaxonomyField.toUpperCase() == 'TRUE')\r\n                        {\r\n                            operatorIndex = operatorIndexList['Contain'];\r\n                            isMulti = true;\r\n                        }\r\n                        else\r\n                        {\r\n                            operatorIndex = operatorIndexList['Equal'];\r\n                            isMulti = false;\r\n                        }\r\n                        filterValueTextBox.style.display = 'none';\r\n                        \r\n                        var sspId = filterFieldDropDown.options[selectedIndex].getAttribute('sspId');\r\n                        var termSetID = filterFieldDropDown.options[selectedIndex].getAttribute('termSetID');\r\n                        var fieldID = filterFieldDropDown.options[selectedIndex].getAttribute('fieldID');\r\n                        var fieldName = filterFieldDropDown.options[selectedIndex].getAttribute('fieldName');\r\n                       \r\n                        var taxArea = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxControl.ContainerId) + "');\r\n                           \r\n                        if (taxArea != null)\r\n                        {\r\n                            var displayPickerButton = false;\r\n                            if(sspId != '')\r\n                            {\r\n                                taxArea['SspId'] = sspId;\r\n                                taxArea['TermSetId'] = termSetID;   \r\n                                taxArea['FieldId'] = fieldID;\r\n                                taxArea['FieldName'] = fieldName;\r\n                                taxArea['IsMulti'] = isMulti;\r\n                                taxArea['IsIncludeDeprecated'] = false;\r\n                                taxArea['IsSpanTermSets'] = false;\r\n                                taxArea['IsSpanTermStores'] = false;\r\n                                taxArea['DisplayPickerButton'] = true;\r\n                                displayPickerButton = true;\r\n                            }\r\n                            else\r\n                            {\r\n                                taxArea['IsIncludeDeprecated'] = true;\r\n                                taxArea['IsMulti'] = true;\r\n                                taxArea['IsSpanTermSets'] = true;\r\n                                taxArea['IsSpanTermStores'] = true;\r\n                                taxArea['TermSetId'] = '00000000-0000-0000-0000-000000000000';\r\n                                taxArea['SspId'] = '00000000-0000-0000-0000-000000000000';\r\n                                taxArea['DisplayPickerButton'] = false;\r\n                                displayPickerButton = false;\r\n                            }\r\n                            if (IsFullNameDefined('Microsoft.SharePoint.Taxonomy.ControlObject'))\r\n                            {\r\n                                var taxControl = new Microsoft.SharePoint.Taxonomy.ControlObject(taxArea);\r\n                                if (taxControl != null)\r\n                                {\r\n                                    taxControl.setDisplayPickerButton(displayPickerButton);\r\n                                }\r\n                            }\r\n                        }\r\n                        mso_setTaxOption" + groupNum + "()\r\n                    }\r\n                    else\r\n                    {\r\n                        filterDateDiv.style.display = 'none';\r\n                        filterUserDiv.style.display = 'none';\r\n                        filterBooleanDiv.style.display = 'none';\r\n                        filterTaxDiv.style.display = 'none';\r\n                        filterIncludeChildrenTaxFieldDiv.style.display = 'none';\r\n                        filterValueTextBox.style.display = '';\r\n                        operatorIndex = operatorIndexList['Other'];\r\n                    }\r\n                    mso_updateFilterOperatorDropDown" + groupNum + "(filterOperatorDropDown, operators, operatorIndex);\r\n                }\r\n                \r\n                function mso_updateFilterOperatorDropDown" + groupNum + "(operatorDropDown, operators, operatorIndex)\r\n                {\r\n                    var selectedOption = operatorDropDown.value;\r\n                    operatorDropDown.innerHTML = '';\r\n                    \r\n                    for (var i = 0; i < operatorIndex.length; i++)\r\n                    {\r\n                        var index = operatorIndex[i];\r\n                        var operator = operators[index];\r\n                            \r\n                        var option = document.createElement('OPTION');\r\n                        option.text = operator[0];\r\n                        option.value = operator[1];\r\n                        operatorDropDown.options.add(option);\r\n                       \r\n                        if (option.value == selectedOption) option.selected = true;\r\n                    }\r\n                }           \r\n\r\n                function mso_setDateOption" + groupNum + "()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var specifyDateRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(dateValueRadioButton.ClientID) + "');\r\n                    var customDateRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(dateCustomRadioButton.ClientID) + "');\r\n                    var customDateTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(dateCustomTextBox.ClientID) + "');\r\n\r\n                    if (specifyDateRadio == null\r\n                        || customDateRadio == null\r\n                        || customDateTextBox == null) return;\r\n\r\n                    ChangeDateTimeControlState( 'CBQToolPartfilter" + groupNum + "DateControl', !specifyDateRadio.checked );\r\n                   \r\n                    customDateTextBox.disabled = !customDateRadio.checked;\r\n                }\r\n\r\n                function mso_setUserOption" + groupNum + "()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var userValueRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userValueRadioButton.ClientID) + "');\r\n                    var userValuePeopleEditor = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)userValuePeopleEditor).ClientID) + "');\r\n                    var userCustomRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userCustomRadioButton.ClientID) + "');\r\n                    var userCustomTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userCustomTextBox.ClientID) + "');                    \r\n\r\n                    if (userValueRadio == null\r\n                        || userValuePeopleEditor == null\r\n                        || userCustomRadio == null\r\n                        || userCustomTextBox == null) return;\r\n\r\n                    userValuePeopleEditor.disabled = !userValueRadio.checked;\r\n                    ValidatorEnable(userValuePeopleEditor, userValueRadio.checked);\r\n                    userValuePeopleEditor.style.visibility = '';\r\n                    \r\n                    userCustomTextBox.disabled = !userCustomRadio.checked;\r\n                }\r\n                \r\n                function mso_setTaxOption" + groupNum + "()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var taxControl = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxControl.ClientID) + "');\r\n                    var taxCustomRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxCustomRadioButton.ClientID) + "');\r\n                    var taxCustomTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(taxCustomTextBox.ClientID) + "');                    \r\n\r\n                    if (taxControl == null\r\n                        || taxCustomRadio == null\r\n                        || taxCustomTextBox == null) return;\r\n                    \r\n                    taxControl.disabled = taxCustomRadio.checked;\r\n                    taxCustomTextBox.disabled = !taxCustomRadio.checked;\r\n                }                \r\n\r\n                function mso_setBooleanOption" + groupNum + "()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var booleanCustomRadio = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(booleanCustomRadioButton.ClientID) + "');\r\n                    var booleanCustomTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(booleanCustomTextBox.ClientID) + "');                    \r\n\r\n                    if (booleanCustomRadio == null\r\n                        || booleanCustomTextBox == null) return;\r\n                    \r\n                    booleanCustomTextBox.disabled = !booleanCustomRadio.checked;\r\n                }  \r\n\r\n                function mso_setDisableFilterGroup" + groupNum + "(disableState)\r\n                {\r\n                    mso_setDisableFilterField" + groupNum + "(disableState);\r\n                    mso_setDisableFilterOption" + groupNum + "(disableState);\r\n                    if (typeof mso_setDisableFilterAndOr" + groupNum + " != 'undefined')\r\n                    {\r\n                        mso_setDisableFilterAndOr" + groupNum + "(disableState);\r\n                    }\r\n                }\r\n\r\n                function mso_setDisableFilterField" + groupNum + "(disableState)\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var filterFieldDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(filterFieldDropDown.ClientID) + "');\r\n                    \r\n                    if (filterFieldDropDown == null) return;\r\n\r\n                    filterFieldDropDown.disabled = disableState;\r\n\r\n                    if (disableState) filterFieldDropDown.value = '';\r\n                    mso_showValueHandler" + groupNum + "();\r\n                }\r\n\r\n                function mso_setDisableFilterOption" + groupNum + "(disableState)\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var filterOperatorDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(operatorDropDown.ClientID) + "');\r\n                    var filterValueDropDown = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(valueTextBox.ClientID) + "');\r\n\r\n                    if (filterOperatorDropDown == null\r\n                        || filterValueDropDown == null) return;\r\n\r\n                    filterOperatorDropDown.disabled = disableState;\r\n                    filterValueDropDown.disabled = disableState;\r\n                }";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "setDateOptionOnLoad" + groupNum, "mso_setDateOption" + groupNum + "();");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "showValueHandlerOnLoad" + groupNum, "mso_showValueHandler" + groupNum + "();");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "filterGroupScript" + groupNum, text);
	}

	private void addFilterAndOrScript(int groupNum, RadioButton filterOrRadioButton, RadioButton filterAndRadioButton)
	{
		string text = "\r\n                function mso_setDisableFilterAndOr" + groupNum + "(disableState)\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var filterOrRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(filterOrRadioButton.ClientID) + "');\r\n                    var filterAndRadioButton = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(filterAndRadioButton.ClientID) + "');\r\n\r\n                    if (filterOrRadioButton == null\r\n                        || filterAndRadioButton == null) return;\r\n\r\n                    filterOrRadioButton.disabled = disableState;\r\n                    filterAndRadioButton.disabled = disableState;\r\n\r\n                    filterOrRadioButton.parentNode.disabled = disableState;\r\n                    filterAndRadioButton.parentNode.disabled = disableState;\r\n\r\n                    if (disableState == false \r\n                        && !filterAndRadioButton.selected \r\n                        && !filterOrRadioButton.selected)\r\n                    {\r\n                        filterAndRadioButton.selected = true;\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "filterAndOrScript" + groupNum, text);
	}

	private string getAllOperators()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(" var operators = new Array();");
		stringBuilder.AppendLine(" var operator;");
		for (int i = 0; i < filterOperators.Length; i = checked(i + 1))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "operator = new Array('{0}','{1}'); operators.push(operator);", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(filterOperators[i][0]),
				SPHttpUtility.EcmaScriptStringLiteralEncode(filterOperators[i][1])
			});
		}
		stringBuilder.AppendLine(" var operatorIndexList = {");
		stringBuilder.AppendLine("'Contain':['8','9'],");
		stringBuilder.AppendLine("'Equal':['0'],");
		stringBuilder.AppendLine("'Bool':['0','1'],");
		stringBuilder.AppendLine("'Number':['0','1','2','3','4','5'],");
		stringBuilder.AppendLine("'Other':['0','1','2','3','4','5','6','7']");
		stringBuilder.AppendLine("};");
		return stringBuilder.ToString();
	}

	private void addShowHelpTextScript(Panel panel, Image image, string functionName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("function " + functionName + "()");
		stringBuilder.AppendLine("{");
		stringBuilder.AppendLine("   if (!document.getElementById) return;");
		stringBuilder.AppendLine();
		stringBuilder.Append("   var helpPanel = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(panel.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.Append("   var helpImage = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(image.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("   if( helpPanel == null ||  helpImage == null) return;");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("   if( helpPanel.style.display == 'none' )");
		stringBuilder.AppendLine("   {");
		stringBuilder.AppendLine("       helpPanel.style.display = '';");
		stringBuilder.AppendLine("       helpImage.src = '/_layouts/images/ptclose.gif';");
		stringBuilder.Append("       helpImage.alt = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(helpImageCloseText));
		stringBuilder.AppendLine("';");
		stringBuilder.AppendLine("   }");
		stringBuilder.AppendLine("   else");
		stringBuilder.AppendLine("   {");
		stringBuilder.AppendLine("       helpPanel.style.display = 'none';");
		stringBuilder.AppendLine("       helpImage.src = '/_layouts/images/helpicon.gif';");
		stringBuilder.Append("       helpImage.alt = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(helpImageOpenText));
		stringBuilder.AppendLine("';");
		stringBuilder.AppendLine("   }");
		stringBuilder.AppendLine("}");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), functionName, stringBuilder.ToString());
	}

	private void addShowSiteColumnGalleryScript()
	{
		SPWeb web = SPContext.Current.Web;
		string urlToEncode = SPUtility.GetWebLayoutsFolder(web) + "mngfield.aspx";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("function mso_showSiteColumnGalleryHandler()");
		stringBuilder.AppendLine("{");
		stringBuilder.Append("   window.open('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.UrlPathEncode(urlToEncode)));
		stringBuilder.AppendLine("');");
		stringBuilder.AppendLine("}");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_showSiteColumnGalleryHandler", stringBuilder.ToString());
	}

	private void addFieldToDisplayScript()
	{
		string slotNamsOfAllItemStylesAsString = getSlotNamsOfAllItemStylesAsString();
		string fieldsToDisplayPanelsAsString = getFieldsToDisplayPanelsAsString();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("function mso_showFieldsHandler()");
		stringBuilder.AppendLine("{");
		stringBuilder.AppendLine("   if (!document.getElementById) return;");
		stringBuilder.AppendLine();
		stringBuilder.Append("   var itemStyleDropDown = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(itemStyleDropDown.ClientID));
		stringBuilder.AppendLine("');");
		stringBuilder.AppendLine("   var selectedIndex = itemStyleDropDown.selectedIndex;");
		stringBuilder.AppendLine("   if (selectedIndex == -1) return;");
		stringBuilder.AppendLine("   var selectedValue = itemStyleDropDown.value;");
		stringBuilder.Append(slotNamsOfAllItemStylesAsString);
		stringBuilder.Append(fieldsToDisplayPanelsAsString);
		stringBuilder.AppendLine("   var slots = itemStyleData[selectedValue];");
		stringBuilder.AppendLine("   var i = 0;");
		stringBuilder.AppendLine("   var j = 0;");
		stringBuilder.AppendLine("   var found = 0;");
		stringBuilder.AppendLine("   for (; i < panelList.length; i++)");
		stringBuilder.AppendLine("   {");
		stringBuilder.AppendLine("       found = 0;");
		stringBuilder.AppendLine("       for (j = 0; j < slots.length; j++ )");
		stringBuilder.AppendLine("       {");
		stringBuilder.AppendLine("           if ( slots[j] == i )");
		stringBuilder.AppendLine("           {");
		stringBuilder.AppendLine("               found = 1;");
		stringBuilder.AppendLine("           }");
		stringBuilder.AppendLine("       }");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("       if (found)");
		stringBuilder.AppendLine("       {");
		stringBuilder.AppendLine("           panelList[i].style.display = '';");
		stringBuilder.AppendLine("       }");
		stringBuilder.AppendLine("       else");
		stringBuilder.AppendLine("       {");
		stringBuilder.AppendLine("           panelList[i].style.display = 'none';");
		stringBuilder.AppendLine("       }");
		stringBuilder.AppendLine("   }");
		stringBuilder.AppendLine("}");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "showFieldsHandlerOnLoad", "mso_showFieldsHandler();");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "showFieldsHandler", stringBuilder.ToString());
	}

	private string getSlotNamsOfAllItemStylesAsString()
	{
		Hashtable slotNamesOfAllItemStyles = contentByQueryWebPart.SlotNamesOfAllItemStyles;
		ArrayList itemStyleList = contentByQueryWebPart.ItemStyleList;
		ArrayList allSlotNames = contentByQueryWebPart.AllSlotNames;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(" var itemStyleData = \n");
		stringBuilder.Append("{\n");
		checked
		{
			for (int i = 0; i < itemStyleList.Count; i++)
			{
				string text = itemStyleList[i] as string;
				ArrayList arrayList = slotNamesOfAllItemStyles[text] as ArrayList;
				stringBuilder.Append("\"");
				stringBuilder.Append(text);
				stringBuilder.Append("\": [\n");
				for (int j = 0; j < arrayList.Count; j++)
				{
					string value = SPHttpUtility.HtmlEncode(arrayList[j] as string);
					stringBuilder.Append("\"");
					stringBuilder.Append(allSlotNames.IndexOf(value));
					stringBuilder.Append("\"");
					if (j < arrayList.Count - 1)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append("\n");
				}
				stringBuilder.Append("]");
				if (i < itemStyleList.Count - 1)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("};\n");
			return stringBuilder.ToString();
		}
	}

	private string getFieldsToDisplayPanelsAsString()
	{
		int value = fieldsToDisplayPanels.Length;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(" var panelList = new Array(");
		stringBuilder.Append(value);
		stringBuilder.Append(");\n");
		for (int i = 0; i < fieldsToDisplayPanels.Length; i = checked(i + 1))
		{
			stringBuilder.Append("panelList[");
			stringBuilder.Append(i);
			stringBuilder.Append("] = document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(fieldsToDisplayPanels[i].ClientID));
			stringBuilder.Append("');");
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	private void addListSmtPickerControlClientScript()
	{
		string text = string.Empty;
		if (contentByQueryWebPart.CurrentQueryScope() == ContentByQueryWebPart.QueryScope.List)
		{
			try
			{
				string listId = contentByQueryWebPart.getListId();
				bool shouldDisposeWeb;
				SPWeb web = ContentByQueryWebPart.getWeb(ContentByQueryWebPart.MakeServerRelUrl(contentByQueryWebPart.WebUrl), out shouldDisposeWeb);
				try
				{
					SPList list = web.Lists[new Guid(listId)];
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(list);
					text = SPHttpUtility.EcmaScriptStringLiteralEncode(objectSerializer.Id);
				}
				finally
				{
					if (shouldDisposeWeb)
					{
						ContentByQueryWebPart.DisposeWeb(web);
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (FormatException)
			{
			}
			catch (COMException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		string text2 = "\r\n                var lastSelectedListSmtPickerId = '" + text + "';\r\n                function mso_launchListSmtPicker()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var listTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromListTextBox.ClientID) + "');\r\n                    if (listTextBox == null) return;\r\n\r\n                    var serverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.ServerRelativeUrl) + "';\r\n\r\n                    var callback = function(results)\r\n                    {\r\n                        if (results == null \r\n                        || results[1] == null\r\n                        || results[3] == null) return;\r\n\r\n                        lastSelectedListSmtPickerId = results[0];\r\n                        var listUrl = '/';\r\n                        if (results[3].charAt(0) == '/') results[3] = results[3].substring(1);\r\n                        listUrl = listUrl + results[3];\r\n                        listTextBox.value = listUrl;\r\n                        disablePostbackControls();\r\n                        __doPostBack('" + showItemsFromListRadioButton.ClientID + "', listTextBox.value);\r\n                    };\r\n                    LaunchPickerTreeDialog('CbqPickerSelectListTitle','CbqPickerSelectListText','websLists','', serverUrl, lastSelectedListSmtPickerId,'','','/_layouts/images/smt_icon.gif','', callback, '', '');\r\n                    \r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_launchListSmtPicker", text2);
	}

	private void addSiteSmtPickerControlClientScript()
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(contentByQueryWebPart.WebUrl))
		{
			try
			{
				bool shouldDisposeWeb;
				SPWeb web = ContentByQueryWebPart.getWeb(ContentByQueryWebPart.MakeServerRelUrl(contentByQueryWebPart.WebUrl), out shouldDisposeWeb);
				try
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(web);
					text = SPHttpUtility.EcmaScriptStringLiteralEncode(objectSerializer.Id);
				}
				finally
				{
					if (shouldDisposeWeb)
					{
						ContentByQueryWebPart.DisposeWeb(web);
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		string text2 = "\r\n                var lastSelectedSiteSmtPickerId = '" + text + "';\r\n                function mso_launchSiteSmtPicker()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var siteTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromSiteTextBox.ClientID) + "');\r\n                    if (siteTextBox == null) return;\r\n\r\n                    var serverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.ServerRelativeUrl) + "';\r\n\r\n                    var callback = function(results)\r\n                    {\r\n                        if (results == null\r\n                        || results[1] == null) return;\r\n                    \r\n                        lastSelectedSiteSmtPickerId = results[0];\r\n                        siteTextBox.value = results[1];\r\n                        disablePostbackControls();\r\n                        __doPostBack('" + showItemsFromSiteRadioButton.ClientID + "', siteTextBox.value);\r\n                    };\r\n                    LaunchPickerTreeDialog('CbqPickerSelectSiteTitle','CbqPickerSelectSiteText','websOnly','',serverUrl, lastSelectedSiteSmtPickerId,'','','/_layouts/images/smt_icon.gif','', callback, '', '');                    \r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_launchSiteSmtPicker", text2);
	}

	private void addListTemplateDropDownClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                var mso_disabledContentTypeGroups = new Array();\r\n                function mso_UpdateContentTypeGroup()\r\n                {{\r\n                    if (!document.getElementById) return;\r\n\r\n                    var listTemplateDropDown = document.getElementById('{0}');\r\n                    var contentTypeGroupDropDown = document.getElementById('{1}');\r\n\r\n                    if (listTemplateDropDown == null\r\n                        || contentTypeGroupDropDown == null) return;\r\n\r\n                    var selectedTemplateOption = listTemplateDropDown.options[listTemplateDropDown.selectedIndex];\r\n                    var selectedBaseType = 0;\r\n                    var baseTypeAttribute = selectedTemplateOption.attributes.getNamedItem('BaseType');\r\n                    if (baseTypeAttribute != null)\r\n                        selectedBaseType = baseTypeAttribute.value;\r\n                    var selectedGroup = contentTypeGroupDropDown.value;\r\n\r\n                    for (var i=0; i<contentTypeGroupDropDown.options.length; i++)\r\n                    {{\r\n                        mso_disabledContentTypeGroups.push(contentTypeGroupDropDown.options[i].text);\r\n                    }}\r\n                    contentTypeGroupDropDown.innerHTML = '';\r\n\r\n                    for (var i=0; i<contentTypes.length; i++)\r\n                    {{\r\n                        var contentType = contentTypes[i];\r\n                        if (mso_ValidContentTypeForSelectedBaseType(selectedBaseType, contentType))\r\n                        {{\r\n                            var pos = 0;\r\n                            for (; pos<mso_disabledContentTypeGroups.length; pos++)\r\n                            {{\r\n                                if (mso_disabledContentTypeGroups[pos] == contentType[1])\r\n                                    break;\r\n                            }}\r\n                            if (pos < mso_disabledContentTypeGroups.length)\r\n                            {{\r\n                                var option = document.createElement('option');\r\n                                option.text = mso_disabledContentTypeGroups[pos];\r\n                                option.value = mso_disabledContentTypeGroups[pos];\r\n                                contentTypeGroupDropDown.options.add(option);\r\n                                if (selectedGroup == mso_disabledContentTypeGroups[pos])\r\n                                    option.selected = true;\r\n                                var lastGroup = mso_disabledContentTypeGroups.pop();\r\n                                if (pos < mso_disabledContentTypeGroups.length)\r\n                                    mso_disabledContentTypeGroups[pos] = lastGroup;\r\n                            }}\r\n                        }}\r\n\r\n                        if (mso_disabledContentTypeGroups.length == 0)\r\n                            break;\r\n                    }}\r\n\r\n                    contentTypeGroupDropDown.onchange();\r\n                }}\r\n\r\n                function mso_ValidContentTypeForSelectedBaseType(baseType, contentType)\r\n                {{\r\n                    if (baseType == '" + doclibListServerTemplate + "')\r\n                    {{\r\n                        return (contentType[2] == 'True' || contentType[3] == 'True');\r\n                    }}\r\n                    else \r\n                    {{\r\n                        return (contentType[2] == 'False');\r\n                    }}\r\n                }}\r\n                ", new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfListTypeDropDown.ClientID),
			SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfContentTypeGroupDropDown.ClientID)
		});
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_UpdateContentTypeGroupOnLoad", "mso_UpdateContentTypeGroup();");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_UpdateContentTypeGroup", stringBuilder.ToString());
	}

	private void addContentTypeDropDownClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                function mso_UpdateContentType()\r\n                {{\r\n                    if (!document.getElementById) return;\r\n\r\n                    var listTemplateDropDown = document.getElementById('{0}');\r\n                    var contentTypeDropDown = document.getElementById('{1}');\r\n                    var contentTypeGroupDropDown = document.getElementById('{2}');\r\n                    var contentTypeChildrenCheckbox= document.getElementById('{3}');\r\n                    var contentTypeChildrenLabel = document.getElementById('{4}');\r\n\r\n                    if (listTemplateDropDown == null\r\n                        || contentTypeDropDown == null\r\n                        || contentTypeGroupDropDown == null\r\n                        || contentTypeChildrenCheckbox == null\r\n                        || contentTypeChildrenLabel == null) return;\r\n\r\n                    var selectedTemplateOption = listTemplateDropDown.options[listTemplateDropDown.selectedIndex];\r\n                    var selectedBaseType = 0;\r\n                    var baseTypeAttribute = selectedTemplateOption.attributes.getNamedItem('BaseType');\r\n                    if (baseTypeAttribute != null)\r\n                        selectedBaseType = baseTypeAttribute.value;\r\n                    var selectedGroup = contentTypeGroupDropDown.value;\r\n                    var selectedOption = contentTypeDropDown.value;\r\n                    contentTypeDropDown.innerHTML = '';\r\n\r\n                    for (var i=0; i<contentTypes.length; i++)\r\n                    {{\r\n                        var contentType = contentTypes[i];\r\n                        if (contentType[1] == selectedGroup && mso_ValidContentTypeForSelectedBaseType(selectedBaseType, contentType))\r\n                        {{\r\n                            var option = document.createElement('OPTION');\r\n                            option.text = contentType[0];\r\n                            option.value = contentType[0];\r\n                            contentTypeDropDown.options.add(option);\r\n                            if (option.value == selectedOption) option.selected = true;\r\n                        }}\r\n                    }}\r\n\r\n                    var disabled = contentTypeDropDown.value == '{5}';\r\n                    contentTypeDropDown.disabled = disabled;\r\n                    contentTypeChildrenCheckbox.disabled = disabled;\r\n                    contentTypeChildrenLabel.disabled = disabled;\r\n\r\n                    contentTypeDropDown.onchange();\r\n                }}", SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfListTypeDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfContentTypeDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfContentTypeGroupDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(showChildrensOfContentTypeCheckbox.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(showChildrensOfContentTypeLabel.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromAllContentTypeLabelText));
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_UpdateContentTypeOnLoad", "mso_UpdateContentType();");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_UpdateContentType", stringBuilder.ToString());
	}

	private string getFieldKey(SPField field)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPField val = (SPField)fields[ContentByQueryWebPart.GetFieldTitle(field)];
		if (val == null || val == field || val.InternalName == field.InternalName)
		{
			return ContentByQueryWebPart.GetFieldTitle(field);
		}
		return ContentByQueryWebPart.GetFieldTitle(field) + " [" + field.Group + "]";
	}

	private void populateData()
	{
		if (fields != null)
		{
			return;
		}
		fields = new SortedList();
		contentTypes = new SortedList();
		if (showItemsFromSiteRadioButton.Checked)
		{
			PopulateFieldsFromWeb(targetWeb);
			return;
		}
		if (showItemsFromListRadioButton.Checked)
		{
			try
			{
				if (targetList != null)
				{
					PopulateFieldsFromList(targetList);
				}
				return;
			}
			catch (FileNotFoundException)
			{
				return;
			}
			catch (FormatException)
			{
				return;
			}
			catch (COMException)
			{
				return;
			}
			catch (ArgumentException)
			{
				return;
			}
		}
		PopulateFieldsFromWeb(SPContext.Current.Site.RootWeb);
	}

	private void PopulateFieldsFromWeb(SPWeb web)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(web, "web");
		CommonUtilities.ConfirmNotNull(fields, "fields");
		CommonUtilities.ConfirmNotNull(contentTypes, "contentTypes");
		SPField val = web.AvailableFields[SPBuiltInFieldId.FileRef];
		string fieldKey = getFieldKey(val);
		fields[fieldKey] = val;
		PopulateFieldsHelper(web.AvailableFields);
		foreach (SPContentType item in (SPBaseCollection)web.AvailableContentTypes)
		{
			SPContentType val2 = item;
			if (string.Compare(val2.Group, "_hidden", StringComparison.OrdinalIgnoreCase) != 0 && !contentTypes.ContainsKey(val2.Name))
			{
				contentTypes[val2.Name] = val2;
			}
			PopulateFieldsHelper(val2.Fields);
		}
	}

	private void PopulateFieldsHelper(SPFieldCollection fieldCollection)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(fieldCollection, "fieldCollection");
		CommonUtilities.ConfirmNotNull(fields, "fields");
		foreach (SPField item in (SPBaseCollection)fieldCollection)
		{
			SPField val = item;
			if (ShowFieldInUI(val))
			{
				string fieldKey = getFieldKey(val);
				if (!fields.ContainsKey(fieldKey))
				{
					fields[fieldKey] = val;
				}
			}
		}
	}

	private bool ShowFieldInUI(SPField field)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((field.Hidden || (int)field.Type == 12 || (!field.Filterable && !field.Sortable) || (targetList == null && IsMultiLookupField(field))) && !(field.Id == SPBuiltInFieldId.Created) && !(field.Id == SPBuiltInFieldId.Modified))
		{
			if (targetList != null)
			{
				return field.Id == ContentByQueryWebPartConstants.catchAllId;
			}
			return false;
		}
		return true;
	}

	private void PopulateFieldsFromList(SPList list)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(list, "list");
		CommonUtilities.ConfirmNotNull(fields, "fields");
		CommonUtilities.ConfirmNotNull(contentTypes, "contentTypes");
		SPField val = list.Fields[SPBuiltInFieldId.FileRef];
		string fieldKey = getFieldKey(val);
		fields[fieldKey] = val;
		PopulateFieldsHelper(list.Fields);
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val2 = item;
			if (string.Compare(val2.Group, "_hidden", StringComparison.OrdinalIgnoreCase) != 0 && !contentTypes.ContainsKey(val2.Name))
			{
				contentTypes[val2.Name] = val2;
			}
			PopulateFieldsHelper(val2.Fields);
		}
	}

	private static bool IsMultiLookupField(SPField field)
	{
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val != null)
		{
			return val.AllowMultipleValues;
		}
		return false;
	}

	private static bool isTaxonomyField(SPField field)
	{
		TaxonomyField taxonomyField = field as TaxonomyField;
		return taxonomyField != null;
	}

	private static int AddFilters(StringBuilder sb, ShowFieldCondition showCondition, string additionalField)
	{
		int num = 0;
		if (!string.IsNullOrEmpty(additionalField))
		{
			string[] array = additionalField.Split(';');
			foreach (string text in array)
			{
				string[] array2 = text.Split(',');
				string text2 = array2[0];
				if (!string.IsNullOrEmpty(text2))
				{
					num = checked(num + 1);
					string text3 = ((array2.Length <= 1) ? text2 : array2[1]);
					if (showCondition == ShowFieldCondition.Filterable)
					{
						sb.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','{1}','None','True','False','False','False','','','','');fields.push(field);", new object[2]
						{
							SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
							SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
						});
					}
					else
					{
						sb.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','{1}','None','False','True','False','False','','','','');fields.push(field);", new object[2]
						{
							SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
							SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
						});
					}
				}
			}
		}
		return num;
	}

	private static string[] getTaxFieldInformation(SPField field)
	{
		string[] array = new string[6];
		if (field is TaxonomyField taxonomyField)
		{
			array[0] = "True";
			if (!taxonomyField.IsKeyword)
			{
				array[1] = ((SPFieldLookup)taxonomyField).AllowMultipleValues.ToString();
				array[2] = taxonomyField.TermSetId.ToString();
				array[3] = ((SPField)taxonomyField).Id.ToString();
				array[4] = ((SPField)taxonomyField).Title;
				array[5] = taxonomyField.SspId.ToString();
			}
			else
			{
				array[1] = "True";
				array[2] = string.Empty;
				array[3] = string.Empty;
				array[4] = string.Empty;
				array[5] = string.Empty;
			}
		}
		else if (field.Id == ContentByQueryWebPartConstants.catchAllId)
		{
			array[0] = "True";
			array[1] = "True";
			array[2] = string.Empty;
			array[3] = string.Empty;
			array[4] = string.Empty;
			array[5] = string.Empty;
		}
		else
		{
			array[0] = "False";
			array[1] = "False";
			array[2] = string.Empty;
			array[3] = string.Empty;
			array[4] = string.Empty;
			array[5] = string.Empty;
		}
		return array;
	}

	private void addDataClientScript()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var fields = new Array();var field;");
		int num = 2;
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','','None','True','False','False','False','','','','');fields.push(field);", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(noneFilterLabelText) });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','','None','False','True','False','False','','','','');fields.push(field);", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(noneLabelText) });
		checked
		{
			num += AddFilters(stringBuilder, ShowFieldCondition.Filterable, contentByQueryWebPart.AdditionalFilterFields);
			num += AddFilters(stringBuilder, ShowFieldCondition.Sortable, contentByQueryWebPart.AdditionalGroupAndSortFields);
			IDictionaryEnumerator enumerator = fields.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string text = (string)enumerator.Key;
				SPField val = (SPField)enumerator.Value;
				string fieldBaseType = getFieldBaseType(val);
				string[] taxFieldInformation = getTaxFieldInformation(val);
				if (targetList == null)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}');fields.push(field);", SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Id.ToString("B")), SPHttpUtility.EcmaScriptStringLiteralEncode(fieldBaseType), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Filterable.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Sortable.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[0]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[1]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[2]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[3]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[4]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[5]));
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "field = new Array('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}');fields.push(field);", SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(val.InternalName), SPHttpUtility.EcmaScriptStringLiteralEncode(fieldBaseType), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Filterable.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(val.Sortable.ToString()), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[0]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[1]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[2]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[3]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[4]), SPHttpUtility.EcmaScriptStringLiteralEncode(taxFieldInformation[5]));
				}
			}
			stringBuilder.Append("var contentTypes = new Array();var contentType;var fieldsIndex;");
			stringBuilder.Append("fieldsIndex = new Array(0");
			for (int i = 1; i < fields.Count + num; i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { i });
			}
			stringBuilder.Append(");");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "contentType = new Array('{0}','{1}','False', 'True', fieldsIndex);contentTypes.push(contentType);", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromAllContentTypeLabelText),
				SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsFromAllContentTypeLabelText)
			});
			SPWeb web = SPContext.Current.Web;
			IDictionaryEnumerator enumerator2 = contentTypes.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				SPContentType val2 = (SPContentType)enumerator2.Value;
				SortedList sortedList = new SortedList();
				SPField field = web.AvailableFields[SPBuiltInFieldId.Author];
				string fieldKey = getFieldKey(field);
				setFieldIndex(sortedList, fieldKey);
				SPField field2 = web.AvailableFields[SPBuiltInFieldId.Editor];
				string fieldKey2 = getFieldKey(field2);
				setFieldIndex(sortedList, fieldKey2);
				SPField field3 = web.AvailableFields[SPBuiltInFieldId.CheckoutUser];
				string fieldKey3 = getFieldKey(field3);
				setFieldIndex(sortedList, fieldKey3);
				SPField field4 = web.AvailableFields[SPBuiltInFieldId.Order];
				string fieldKey4 = getFieldKey(field4);
				setFieldIndex(sortedList, fieldKey4);
				SPField field5 = web.AvailableFields[SPBuiltInFieldId._ModerationStatus];
				string fieldKey5 = getFieldKey(field5);
				setFieldIndex(sortedList, fieldKey5);
				SPField field6 = web.AvailableFields[SPBuiltInFieldId.Modified];
				string fieldKey6 = getFieldKey(field6);
				setFieldIndex(sortedList, fieldKey6);
				SPField field7 = web.AvailableFields[SPBuiltInFieldId.Created];
				string fieldKey7 = getFieldKey(field7);
				setFieldIndex(sortedList, fieldKey7);
				foreach (SPField item in (SPBaseCollection)val2.Fields)
				{
					SPField field8 = item;
					if (ShowFieldInUI(field8))
					{
						string fieldKey8 = getFieldKey(field8);
						setFieldIndex(sortedList, fieldKey8);
					}
				}
				stringBuilder.Append("fieldsIndex = new Array(0");
				for (int j = 1; j < num; j++)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { j });
				}
				IDictionaryEnumerator enumerator4 = sortedList.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					int num2 = (int)enumerator4.Value;
					stringBuilder.AppendFormat(",{0}", (num2 + num).ToString(CultureInfo.InvariantCulture));
				}
				stringBuilder.Append(");");
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				object[] array = new object[4]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(val2.Name),
					SPHttpUtility.EcmaScriptStringLiteralEncode(val2.Group),
					null,
					null
				};
				SPContentTypeId id = val2.Id;
				array[2] = SPHttpUtility.EcmaScriptStringLiteralEncode(((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Document).ToString(CultureInfo.InvariantCulture));
				SPContentTypeId id2 = val2.Id;
				array[3] = SPHttpUtility.EcmaScriptStringLiteralEncode(((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.Folder).ToString(CultureInfo.InvariantCulture));
				stringBuilder.AppendFormat(invariantCulture, "contentType = new Array('{0}','{1}','{2}','{3}',fieldsIndex);contentTypes.push(contentType);", array);
			}
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_CbqData", stringBuilder.ToString());
		}
	}

	private void setFieldIndex(SortedList contentTypeFieldsIndex, string fieldKey)
	{
		int num = fields.IndexOfKey(fieldKey);
		if (num >= 0)
		{
			contentTypeFieldsIndex[fieldKey] = num;
		}
	}

	private void addUpdateQueryDropDownClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                function mso_UpdateQueryDropDown()\r\n                {{\r\n                    if (!document.getElementById) return;\r\n\r\n                    var contentTypeDropDown = document.getElementById('{0}');\r\n                    var groupByDropDown = document.getElementById('{1}');\r\n                    var sortByDropDown = document.getElementById('{2}');\r\n                    var filterField1DropDown = document.getElementById('{3}');\r\n                    var filterField2DropDown = document.getElementById('{4}')\r\n                    var filterField3DropDown = document.getElementById('{5}')\r\n\r\n                    if (contentTypeDropDown == null\r\n                        || groupByDropDown == null\r\n                        || sortByDropDown == null\r\n                        || filterField1DropDown == null\r\n                        || filterField2DropDown == null\r\n                        || filterField3DropDown == null) return;\r\n\r\n                    var contentType = contentTypeDropDown.value;\r\n\r\n                    mso_UpdateGroupByDropDown(groupByDropDown, contentType);\r\n                    mso_UpdateDropDown(sortByDropDown, 'sortable', contentType);\r\n                    mso_UpdateDropDown(filterField1DropDown, 'filterable', contentType);\r\n                    mso_UpdateDropDown(filterField2DropDown, 'filterable', contentType);\r\n                    mso_UpdateDropDown(filterField3DropDown, 'filterable', contentType);\r\n\r\n                }}", SPHttpUtility.EcmaScriptStringLiteralEncode(showItemsOfContentTypeDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(groupItemsByDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(sortItemsByDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(filter1FieldDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(filter2FieldDropDown.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(filter3FieldDropDown.ClientID));
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                function mso_UpdateGroupByDropDown(groupByDropDown, contentType)\r\n                {{\r\n                    var selectedOption = groupByDropDown.value\r\n\r\n                    mso_UpdateDropDown(groupByDropDown, 'groupable', contentType);\r\n                \r\n                    var audienceOption = document.createElement('OPTION');\r\n                    audienceOption.text = '{0}';\r\n                    audienceOption.value = '{1}';\r\n                    audienceOption.setAttribute('fieldType','{0}');\r\n                    groupByDropDown.options.add(audienceOption, 1);\r\n                    if (audienceOption.value == selectedOption) audienceOption.selected = true;", new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(groupByAudienceLabelText),
			SPHttpUtility.EcmaScriptStringLiteralEncode(CrossListQueryCacheConstants.AudienceFieldColumnId)
		});
		if (contentByQueryWebPart.CurrentQueryScope() != ContentByQueryWebPart.QueryScope.List)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                    var siteOption = document.createElement('OPTION');\r\n                    siteOption.text = '{0}';\r\n                    siteOption.value = '{1}';\r\n                    siteOption.setAttribute('fieldType','{0}');\r\n                    groupByDropDown.options.add(siteOption, 2);\r\n                    if (siteOption.value == selectedOption) siteOption.selected = true;", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(groupBySiteLabelText),
				SPHttpUtility.EcmaScriptStringLiteralEncode("ProjectProperty.Title")
			});
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                    {0}();\r\n                }}", new object[1] { "checkAudience" });
		stringBuilder.Append("\r\n                function mso_UpdateDropDown(dropdown, dropDownType, contentTypeSpecified)\r\n                {\r\n                    var selectedOption = dropdown.value;\r\n                    dropdown.innerHTML = '';\r\n\r\n                    for (var i=0; i<contentTypes.length; i++)\r\n                    {\r\n                        var contentType = contentTypes[i]; \r\n                        if (contentType[0] == contentTypeSpecified)\r\n                        {\r\n                            for (var j=0; j<contentType[4].length; j++)\r\n                            {\r\n                                var fieldIndex = contentType[4][j];\r\n                                var field = fields[fieldIndex];\r\n                                \r\n                                if (dropDownType == 'filterable' && field[3] == 'True'\r\n                                    || dropDownType == 'sortable' && field[4] == 'True'\r\n                                    || dropDownType == 'groupable' && field[4] == 'True' && field[2].toUpperCase() != 'DATETIME' )\r\n                                {\r\n                                    var option = document.createElement('OPTION');\r\n                                    option.text = field[0];\r\n                                    option.value = field[1];");
		stringBuilder.Append("                   option.setAttribute('fieldType',field[2]);");
		stringBuilder.Append("                   option.setAttribute('isTaxonomyField', field[5]);");
		stringBuilder.Append("                   option.setAttribute('isMultiTaxonomyField', field[6]);");
		stringBuilder.Append("                   option.setAttribute('termSetID', field[7]);");
		stringBuilder.Append("                   option.setAttribute('fieldID', field[8]);");
		stringBuilder.Append("                   option.setAttribute('fieldName', field[9]);");
		stringBuilder.Append("                   option.setAttribute('sspId', field[10]);");
		stringBuilder.Append("                   dropdown.options.add(option);\r\n                                    if (option.value == selectedOption) option.selected = true;\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n                    dropdown.onchange();\r\n                }");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentByQueryToolPart), "mso_UpdateDropDown", stringBuilder.ToString());
	}
}
