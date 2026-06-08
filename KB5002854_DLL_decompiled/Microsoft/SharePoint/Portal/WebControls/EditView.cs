using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditView : LayoutsPageBase
{
	private const string Referrer = "Referrer";

	private const string WebPartId = "WebPartId";

	private const string DescendingSuffix = " DESC";

	private const string Position = "Position";

	private const string IsDisplayed = "IsDisplayed";

	private const string IsTitle = "IsTitle";

	private const string Name = "Name";

	private const string NoOfFiltersField = "NoOfFiltersField";

	private const string NoOfQueriesField = "NoOfQueriesField";

	private const int TotalNoOfFilters = 5;

	private const int TotalNoOfQueries = 5;

	private BusinessDataListWebPart webPart;

	private IEntity entity;

	private IView bdcView;

	private View view;

	private UserProfile userProfile;

	private SPLimitedWebPartManager wpManager;

	private string strReferrer;

	private IList<IFilter> currentFilterCollection;

	protected InputFormRadioButton queryFromUser;

	protected InputFormRadioButton queryAllItems;

	protected InputFormRadioButton queryCriteria;

	protected CheckBox allowUserQueries;

	protected DropDownList[] queryFilters;

	protected DropDownList[] queryOperators;

	protected InputFormRadioButton[] queryValue;

	protected InputFormTextBox[] queryValueTxt;

	protected InputFormRadioButton[] queryProfileProperty;

	protected DropDownList[] queryProfileProperties;

	protected DropDownList queryFilters0;

	protected DropDownList queryFilters1;

	protected DropDownList queryFilters2;

	protected DropDownList queryFilters3;

	protected DropDownList queryFilters4;

	protected DropDownList queryOperators0;

	protected DropDownList queryOperators1;

	protected DropDownList queryOperators2;

	protected DropDownList queryOperators3;

	protected DropDownList queryOperators4;

	protected InputFormRadioButton queryValue0;

	protected InputFormRadioButton queryValue1;

	protected InputFormRadioButton queryValue2;

	protected InputFormRadioButton queryValue3;

	protected InputFormRadioButton queryValue4;

	protected InputFormTextBox queryValueTxt0;

	protected InputFormTextBox queryValueTxt1;

	protected InputFormTextBox queryValueTxt2;

	protected InputFormTextBox queryValueTxt3;

	protected InputFormTextBox queryValueTxt4;

	protected InputFormRadioButton queryProfileProperty0;

	protected InputFormRadioButton queryProfileProperty1;

	protected InputFormRadioButton queryProfileProperty2;

	protected InputFormRadioButton queryProfileProperty3;

	protected InputFormRadioButton queryProfileProperty4;

	protected DropDownList queryProfileProperties0;

	protected DropDownList queryProfileProperties1;

	protected DropDownList queryProfileProperties2;

	protected DropDownList queryProfileProperties3;

	protected DropDownList queryProfileProperties4;

	protected InputFormTextBox textItemLimit;

	protected InputFormRadioButton noLimit;

	protected InputFormRadioButton allowLimit;

	protected Table columnTable;

	protected RadioButton filterFromUser;

	protected RadioButton filterCriteria;

	protected DropDownList filterFilters0;

	protected DropDownList filterFilters1;

	protected DropDownList filterFilters2;

	protected DropDownList filterFilters3;

	protected DropDownList filterFilters4;

	protected DropDownList filterOperators0;

	protected DropDownList filterOperators1;

	protected DropDownList filterOperators2;

	protected DropDownList filterOperators3;

	protected DropDownList filterOperators4;

	protected InputFormTextBox filterValueTxt0;

	protected InputFormTextBox filterValueTxt1;

	protected InputFormTextBox filterValueTxt2;

	protected InputFormTextBox filterValueTxt3;

	protected InputFormTextBox filterValueTxt4;

	protected DropDownList[] filterFilters;

	protected DropDownList[] filterOperators;

	protected InputFormTextBox[] filterValueTxt;

	protected DropDownList firstColumn;

	protected RadioButton sortAsc1;

	protected RadioButton sortDsc1;

	protected DropDownList secondColumn;

	protected RadioButton sortAsc2;

	protected RadioButton sortDsc2;

	protected InputFormTextBox textPageLimit;

	protected InputFormRadioButton noPaging;

	protected InputFormRadioButton allowPaging;

	protected Button BtnCancel;

	protected PlaceHolder filterContainer;

	protected InputFormCustomValidator CustValItemLimit;

	protected Label ItemLimitDescription;

	protected Label QuerySectionDescription;

	protected Label FilterSectionDescription;

	private IList<IFilter> CurrentFilterCollection
	{
		get
		{
			if (currentFilterCollection == null)
			{
				currentFilterCollection = new List<IFilter>();
				IMethodInstance methodInstanceToExecute = webPart.GetMethodInstanceToExecute();
				if (methodInstanceToExecute != null)
				{
					foreach (IFilter item in (IEnumerable<IFilter>)methodInstanceToExecute.GetFilters())
					{
						if (BdcUtility.CheckPropertyValue((IMetadataObject)(object)item.FilterDescriptor, "IsDefault", typeof(bool), true))
						{
							currentFilterCollection.Insert(0, item);
						}
						else
						{
							currentFilterCollection.Add(item);
						}
					}
				}
			}
			return currentFilterCollection;
		}
	}

	protected override void OnInitComplete(EventArgs e)
	{
		((Page)this).OnInitComplete(e);
		InitializeArrays();
		PopulateOperatorSection(queryOperators);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		BtnCancel.CausesValidation = false;
		if (((Control)(object)this).Page.IsPostBack)
		{
			strReferrer = ((Control)(object)this).ViewState["Referrer"].ToString();
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "NoOfFiltersField", SPRequestParameterUtility.GetValueCheckType<int>(((Control)(object)this).Page.Request, "NoOfFiltersField", (SPRequestParameterSource)1));
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "NoOfQueriesField", SPRequestParameterUtility.GetValueCheckType<int>(((Control)(object)this).Page.Request, "NoOfQueriesField", (SPRequestParameterSource)1));
		}
		else
		{
			strReferrer = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "PageUrl");
			if (strReferrer == null || strReferrer.Length <= 0)
			{
				ULS.SendTraceTag(962884455u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "PageInfo.GetPageInfo().UrlReferer is null or empty");
				return;
			}
			((Control)(object)this).ViewState["Referrer"] = strReferrer;
		}
		try
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Page.Request, "WebPartId");
			if (!value.HasValue)
			{
				ULS.SendTraceTag(962884456u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Page.Request.QueryString[WebPartId] is null or empty");
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			wpManager = contextWeb.GetLimitedWebPartManager(strReferrer, PersonalizationScope.Shared);
			webPart = (BusinessDataListWebPart)(object)wpManager.WebParts[value.Value];
			if (webPart == null)
			{
				ULS.SendTraceTag(1667326775u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "EditView page: Could not find the webpart on the referrer page.");
				return;
			}
			if (webPart.View == null)
			{
				webPart.View = webPart.GetDefaultView();
			}
			view = webPart.View;
			entity = webPart.BdcEntity;
			bdcView = webPart.GetBdcView();
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			userProfile = profileLoader.GetUserProfile();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(962884457u, ULSCat.msoulscat_SPS_BusinessData, ex, "Unexpected exception in edit view page. 'strReferrer' was {0}", (strReferrer == null) ? "[NULL]" : strReferrer);
		}
		if (view == null)
		{
			return;
		}
		IFieldCollection fields = webPart.GetBdcView().Fields;
		FillColumnsSection(fields);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "NoOfFiltersField", view.FilterValues.Count.ToString(CultureInfo.CurrentCulture));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "NoOfQueriesField", view.QueryValues.Count.ToString(CultureInfo.CurrentCulture));
		FillQuerySection();
		FillItemLimitSection();
		firstColumn.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6603)));
		secondColumn.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6603)));
		FillFilterSection(fields);
		string[] array = view.SortExpression.Split(',');
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					bool flag = true;
					if (text.Length > " DESC".Length && text.Substring(text.Length - " DESC".Length).ToUpper(CultureInfo.InvariantCulture) == " DESC")
					{
						text = text.Substring(0, text.Length - " DESC".Length);
						flag = false;
					}
					DropDownList dropDownList;
					RadioButton radioButton;
					RadioButton radioButton2;
					if (i == 0)
					{
						dropDownList = firstColumn;
						radioButton = sortAsc1;
						radioButton2 = sortDsc1;
					}
					else
					{
						dropDownList = secondColumn;
						radioButton = sortAsc2;
						radioButton2 = sortDsc2;
					}
					dropDownList.SelectedValue = text;
					radioButton.Checked = flag;
					radioButton2.Checked = !flag;
				}
			}
			FillPagingSection();
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		View view = webPart.View;
		View view2 = new View();
		view2.DisplayStreamableFields = view.DisplayStreamableFields;
		view2.QueryValues.Clear();
		view2.RetrieveAllItems = ((CheckBox)(object)queryAllItems).Checked;
		view2.AllowUserQueries = allowUserQueries.Checked || ((CheckBox)(object)queryFromUser).Checked;
		checked
		{
			if (((CheckBox)(object)queryCriteria).Checked)
			{
				int value = SPRequestParameterUtility.GetValue<int>(((Control)(object)this).Page.Request, "NoOfQueriesField", (SPRequestParameterSource)1);
				for (int i = 0; i < value; i++)
				{
					Filter filter = Filter.FromEncoded(queryFilters[i].SelectedValue, queryOperators[i].SelectedValue, ((TextBox)(object)queryValueTxt[i]).Text);
					filter.IsValueProfileProperty = ((CheckBox)(object)queryProfileProperty[i]).Checked;
					if (filter.IsValueProfileProperty)
					{
						filter.Value = BusinessDataListWebPart.UserProfileQueryPrefix + " " + queryProfileProperties[i].SelectedValue;
					}
					else
					{
						filter.Value = ((TextBox)(object)queryValueTxt[i]).Text;
					}
					view2.QueryValues.Add(filter);
				}
			}
			if (((CheckBox)(object)allowLimit).Checked)
			{
				view2.AllowItemLimiting = true;
				view2.MaxItems = uint.Parse(((TextBox)(object)textItemLimit).Text, CultureInfo.CurrentCulture);
			}
			else
			{
				view2.AllowItemLimiting = false;
				view2.MaxItems = 0u;
			}
			string[] array = (string[])((Control)(object)this).ViewState["fieldNames"];
			Hashtable hashtable = new Hashtable();
			for (int j = 0; j < array.Length; j++)
			{
				CheckBox checkBox = (CheckBox)columnTable.FindControl("IsDisplayed" + j);
				if (checkBox.Checked)
				{
					DropDownList dropDownList = (DropDownList)columnTable.FindControl("Position" + j);
					hashtable[dropDownList.SelectedIndex] = array[j];
				}
				RadioButton radioButton = (RadioButton)columnTable.FindControl("IsTitle" + j);
				if (radioButton.Checked)
				{
					view2.TitleField = array[j];
				}
			}
			view2.Fields.Clear();
			for (int k = 0; k < array.Length; k++)
			{
				if (hashtable[k] != null)
				{
					view2.Fields.Add((string)hashtable[k]);
				}
			}
			view2.FilterValues.Clear();
			if (filterCriteria.Checked)
			{
				int value2 = SPRequestParameterUtility.GetValue<int>(((Control)(object)this).Page.Request, "NoOfFiltersField", (SPRequestParameterSource)1);
				for (int l = 0; l < value2; l++)
				{
					Filter item = Filter.FromEncoded(filterFilters[l].SelectedValue, filterOperators[l].SelectedValue, ((TextBox)(object)filterValueTxt[l]).Text);
					view2.FilterValues.Add(item);
				}
			}
			view2.SortExpression = "";
			if (firstColumn.SelectedIndex > 0)
			{
				view2.SortExpression = firstColumn.SelectedValue;
				if (sortDsc1.Checked)
				{
					view2.SortExpression += " DESC";
				}
			}
			if (secondColumn.SelectedIndex > 0)
			{
				if (!string.IsNullOrEmpty(view2.SortExpression))
				{
					view2.SortExpression += ",";
				}
				view2.SortExpression += secondColumn.SelectedValue;
				if (sortDsc2.Checked)
				{
					view2.SortExpression += " DESC";
				}
			}
			if (((CheckBox)(object)allowPaging).Checked)
			{
				view2.AllowPaging = true;
				view2.MaxItemsInPage = uint.Parse(((TextBox)(object)textPageLimit).Text, CultureInfo.CurrentCulture);
			}
			else
			{
				view2.AllowPaging = false;
				view2.MaxItemsInPage = 0u;
			}
			webPart.View = view2;
			string listXsl = BusinessDataWebPartXsl.GetListXsl(((DataFormWebPart)webPart).Xsl, view, view2, bdcView);
			((DataFormWebPart)webPart).Xsl = listXsl;
			webPart.ClearXslCache();
			wpManager.SaveChanges((WebPart)(object)webPart);
			Redirect();
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	protected void CustomValidatorColumn(object source, ServerValidateEventArgs args)
	{
		string[] array = (string[])((Control)(object)this).ViewState["fieldNames"];
		args.IsValid = false;
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			CheckBox checkBox = (CheckBox)columnTable.FindControl("IsDisplayed" + i);
			if (checkBox.Checked)
			{
				args.IsValid = true;
				break;
			}
		}
	}

	protected void CustomValidatorItemLimit(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (!((CheckBox)(object)allowLimit).Checked)
		{
			return;
		}
		args.IsValid = false;
		if (!string.IsNullOrEmpty(((TextBox)(object)textItemLimit).Text))
		{
			int num = 0;
			try
			{
				num = int.Parse(((TextBox)(object)textItemLimit).Text, CultureInfo.CurrentCulture);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(962884458u, ULSCat.msoulscat_SPS_BusinessData, ex);
				return;
			}
			if (num > 0)
			{
				args.IsValid = true;
			}
		}
	}

	protected void CustomValidatorPageLimit(object source, ServerValidateEventArgs args)
	{
		if (!((CheckBox)(object)allowPaging).Checked)
		{
			return;
		}
		args.IsValid = false;
		if (!string.IsNullOrEmpty(((TextBox)(object)textPageLimit).Text))
		{
			int num = 0;
			try
			{
				num = int.Parse(((TextBox)(object)textPageLimit).Text, CultureInfo.CurrentCulture);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(962884459u, ULSCat.msoulscat_SPS_BusinessData, ex);
				return;
			}
			if (num > 0)
			{
				args.IsValid = true;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		AddScripts();
		UpdateQueryOperatorSection();
		FillTableHeaderPointers();
		checked
		{
			for (int i = 0; i < 5; i++)
			{
				((WebControl)(object)queryValueTxt[i]).Attributes["onchange"] = "if(this.value != '') document.getElementById('" + ((Control)(object)queryCriteria).ClientID + "').checked = true;";
			}
			for (int j = 0; j < 5; j++)
			{
				((WebControl)(object)filterValueTxt[j]).Attributes["onchange"] = "if(this.value != '') document.getElementById('" + filterCriteria.ClientID + "').checked = true;";
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "0");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "1");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "2");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "3");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "4");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "5");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "6");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "7");
			((Page)this).ClientScript.RegisterForEventValidation(queryOperators[i].UniqueID, "8");
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	private void InitializeArrays()
	{
		queryFilters = new DropDownList[5] { queryFilters0, queryFilters1, queryFilters2, queryFilters3, queryFilters4 };
		queryOperators = new DropDownList[5] { queryOperators0, queryOperators1, queryOperators2, queryOperators3, queryOperators4 };
		queryValueTxt = (InputFormTextBox[])(object)new InputFormTextBox[5] { queryValueTxt0, queryValueTxt1, queryValueTxt2, queryValueTxt3, queryValueTxt4 };
		queryValue = (InputFormRadioButton[])(object)new InputFormRadioButton[5] { queryValue0, queryValue1, queryValue2, queryValue3, queryValue4 };
		queryProfileProperty = (InputFormRadioButton[])(object)new InputFormRadioButton[5] { queryProfileProperty0, queryProfileProperty1, queryProfileProperty2, queryProfileProperty3, queryProfileProperty4 };
		queryProfileProperties = new DropDownList[5] { queryProfileProperties0, queryProfileProperties1, queryProfileProperties2, queryProfileProperties3, queryProfileProperties4 };
		filterFilters = new DropDownList[5] { filterFilters0, filterFilters1, filterFilters2, filterFilters3, filterFilters4 };
		filterOperators = new DropDownList[5] { filterOperators0, filterOperators1, filterOperators2, filterOperators3, filterOperators4 };
		filterValueTxt = (InputFormTextBox[])(object)new InputFormTextBox[5] { filterValueTxt0, filterValueTxt1, filterValueTxt2, filterValueTxt3, filterValueTxt4 };
	}

	private void Redirect()
	{
		if (strReferrer != null)
		{
			SPUtility.Redirect(strReferrer, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	private void CreateTableHeader()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6605));
		tableCell.ID = "IsDisplayed";
		tableCell.Style[HtmlTextWriterStyle.FontWeight] = "bold";
		tableCell.Style[HtmlTextWriterStyle.TextAlign] = "center";
		tableRow.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		tableCell2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6606));
		tableCell2.ID = "IsTitle";
		tableCell2.Style[HtmlTextWriterStyle.FontWeight] = "bold";
		tableCell2.Style[HtmlTextWriterStyle.TextAlign] = "center";
		tableRow.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		tableCell3.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6607));
		tableCell3.ID = "Name";
		tableCell3.Style[HtmlTextWriterStyle.FontWeight] = "bold";
		tableCell3.Style[HtmlTextWriterStyle.TextAlign] = "left";
		tableRow.Cells.Add(tableCell3);
		TableCell tableCell4 = new TableCell();
		tableCell4.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6608));
		tableCell4.ID = "Position";
		tableCell4.Style[HtmlTextWriterStyle.FontWeight] = "bold";
		tableCell4.Style[HtmlTextWriterStyle.TextAlign] = "center";
		tableRow.Cells.Add(tableCell4);
		columnTable.Rows.Add(tableRow);
	}

	private static void Select(DropDownList dd, string value)
	{
		ListItem listItem = dd.Items.FindByValue(value);
		if (listItem != null)
		{
			dd.SelectedValue = listItem.Value;
		}
	}

	private void AddScripts()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5505));
		string text2 = "\r\n\t\t        AttachEvent('submit', Sharepoint_CheckForExistingPost, document.forms[0]);\r\n\t\t        var PostInProgress = false;\r\n\t\t        function Sharepoint_CheckForExistingPost()\r\n\t\t        {\r\n\t\t\t        if(!Page_IsValid)\r\n\t\t\t\t        return;\r\n\t\t\t        if (PostInProgress) \r\n\t\t\t        {\r\n\t\t\t\t        event.returnValue = false;\r\n\t\t\t\t        window.status = '" + text + "';\r\n\t\t\t        }\r\n\t\t\t        else \r\n\t\t\t        {\r\n\t\t\t\t        PostInProgress = true;\r\n\t\t\t        }\r\n\t\t        }\r\n            ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "PageBaseCheckPostCheck", text2);
		string text3 = "\r\nvar FilterBlockName = 'FilterBlockName';\r\nvar filterBlockCount = 0;        \r\nfilterBlockCount = document.getElementById('NoOfFiltersField').value;\r\n\r\nfor(var i = filterBlockCount; i < 5; ++i)\r\n{\r\n    document.all[FilterBlockName+i].style.display = 'none';\r\n}\r\n\r\nif(filterBlockCount == 0)\r\n{\r\n    document.all[FilterBlockName+0].style.display = '';\r\n    filterBlockCount = 1;\r\n    document.getElementById('NoOfFiltersField').value = filterBlockCount;\r\n}\r\n\r\nif(filterBlockCount < 2)\r\n{\r\n    document.getElementById('linkRemoveFilter').style.display = 'none';\r\n}\r\n\r\nelse if(filterBlockCount >= 5)\r\n{\r\n    filterBlockCount = 5;\r\n    document.getElementById('NoOfFiltersField').value = filterBlockCount;\r\n    document.getElementById('linkAddFilter').style.display = 'none';\r\n}    \r\n\r\nvar QueryBlockName = 'QueryBlockName';\r\nvar queryBlockCount = 0;\r\nqueryBlockCount = document.getElementById('NoOfQueriesField').value;\r\nfor(var i = queryBlockCount; i < 5; ++i)\r\n{\r\n    document.all[QueryBlockName+i].style.display = 'none';\r\n}\r\n\r\nvar queryCriteriaButton = document.getElementById('" + ((Control)(object)queryCriteria).ClientID + "');\t\r\nif(queryBlockCount == 0 && !queryCriteriaButton.disabled)\r\n{\r\n    document.all[QueryBlockName+0].style.display = '';\r\n    queryBlockCount = 1;\r\n    document.getElementById('NoOfQueriesField').value = queryBlockCount;\r\n}\r\n\r\nif(queryBlockCount < 2)\r\n{\r\n    document.getElementById('linkRemoveQuery').style.display = 'none';\r\n}\r\nelse if(queryBlockCount >= 5)\r\n{\r\n    queryBlockCount = 5;\r\n    document.getElementById('NoOfQueriesField').value = ueryBlockCount;\r\n    document.getElementById('linkAddQuery').style.display = 'none';\r\n}    \r\n\r\nif(queryCriteriaButton.disabled)\r\n{\r\n    document.getElementById('linkAddQuery').style.display = 'none';\r\n    document.getElementById('linkRemoveQuery').style.display = 'none';\r\n}\r\n\r\nfunction FilterChanged(event)\r\n{\r\n    var filterDropDown = event.srcElement || event.target;\r\n\tvar div = filterDropDown.parentNode;\r\n    var operatorDropDown = div.getElementsByTagName('SELECT')[1];\r\n\r\n    // remove existing operators. we can't use DOM methods because of an IE 6 bug\r\n    for(var i=operatorDropDown.options.length-1; i>=0; i--)\r\n    {\r\n        operatorDropDown.options[i] = null;\r\n    }\r\n\r\n    var filterName = filterDropDown.value;\r\n    var option;\r\n    if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Wildcard)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6146) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)0)) + "');\r\n        operatorDropDown.options.add(option);\r\n\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6148) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)1)) + "');\r\n        operatorDropDown.options.add(option);\r\n\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6149) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)3)) + "');\r\n        operatorDropDown.options.add(option);\r\n\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6150) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)2)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Equals)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6146) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)0)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.NotEquals)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6147) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)4)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Less)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6151) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)5)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.LessEq)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6153) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)6)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.Greater)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6152) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)7)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n    else if(filterName.indexOf('" + WCUtil.EcmaText(Filter.EncodeNamePrefix(FilterType.GreaterEq)) + "') == 0)\r\n    {\r\n        option = new Option('" + WCUtil.EcmaText((LocStringId)6154) + "',\r\n                            '" + WCUtil.EcmaText(Filter.EncodeOperator((FilterOperator)8)) + "');\r\n        operatorDropDown.options.add(option);\r\n    }\r\n\r\n    operatorDropDown.selectedIndex = 0;\r\n}\r\n\r\nfunction SetAllowUserQueriesState()\r\n{\r\n    var allowUserQueries = document.getElementById('" + allowUserQueries.ClientID + "');\t\r\n    var queryFromUser = document.getElementById('" + ((Control)(object)queryFromUser).ClientID + "');\t\r\n    allowUserQueries.disabled = queryFromUser.checked;\r\n    if(queryFromUser.checked)\r\n    {\r\n\t\tallowUserQueries.checked = true;\r\n    }\r\n}\r\n\r\nSetAllowUserQueriesState();\r\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "InitFilterBlocks", text3);
	}

	private void FillColumnsSection(IFieldCollection fieldsCollection)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		CreateTableHeader();
		Hashtable hashtable = new Hashtable();
		foreach (IField item in (IEnumerable<IField>)fieldsCollection)
		{
			hashtable[item.Name] = item;
		}
		string[] array = new string[hashtable.Count];
		int num = 0;
		checked
		{
			foreach (string field in view.Fields)
			{
				IField val = (IField)hashtable[field];
				if (val != null)
				{
					hashtable.Remove(field);
					TableRow tableRow = new TableRow();
					TableCell tableCell = new TableCell();
					CheckBox checkBox = new CheckBox();
					checkBox.Checked = true;
					checkBox.ID = "IsDisplayed" + num;
					Label label = new Label();
					label.Text = WCUtil.Text((LocStringId)6605);
					label.Style[HtmlTextWriterStyle.Display] = "none";
					label.Attributes["for"] = checkBox.ClientID;
					label.AssociatedControlID = checkBox.ID;
					tableCell.Controls.Add(checkBox);
					tableCell.Controls.Add(label);
					tableCell.Style[HtmlTextWriterStyle.TextAlign] = "center";
					tableRow.Cells.Add(tableCell);
					TableCell tableCell2 = new TableCell();
					RadioButton radioButton = new RadioButton();
					radioButton.ID = "IsTitle" + num;
					radioButton.GroupName = "IsTitle";
					radioButton.Checked = view.TitleField == field;
					Label label2 = new Label();
					label2.Text = WCUtil.Text((LocStringId)6606);
					label2.Style[HtmlTextWriterStyle.Display] = "none";
					label2.Attributes["for"] = radioButton.ClientID;
					label2.AssociatedControlID = radioButton.ID;
					tableCell2.Style[HtmlTextWriterStyle.TextAlign] = "center";
					tableCell2.Controls.Add(radioButton);
					tableCell2.Controls.Add(label2);
					tableRow.Cells.Add(tableCell2);
					TableCell tableCell3 = new TableCell();
					tableCell3.Text = SPHttpUtility.HtmlEncode(BdcUtility.GetLocalizedName(val));
					tableCell3.Style[HtmlTextWriterStyle.TextAlign] = "left";
					array[num] = val.Name;
					tableRow.Cells.Add(tableCell3);
					TableCell tableCell4 = new TableCell();
					DropDownList dropDownList = new DropDownList();
					dropDownList.Attributes.Add("onchange", "Reorder(this," + num + "," + array.Length + ")");
					dropDownList.ID = "Position" + num;
					dropDownList.ToolTip = WCUtil.Text((LocStringId)6608);
					for (int i = 1; i <= ((IReadOnlyCollection<IField>)(object)fieldsCollection).Count; i++)
					{
						dropDownList.Items.Add(new ListItem(i.ToString(NumberFormatInfo.CurrentInfo)));
					}
					dropDownList.SelectedIndex = num++;
					tableCell4.Style[HtmlTextWriterStyle.TextAlign] = "center";
					tableCell4.Controls.Add(dropDownList);
					tableRow.Cells.Add(tableCell4);
					columnTable.Rows.Add(tableRow);
				}
			}
			IField[] array2 = (IField[])(object)new IField[hashtable.Count];
			hashtable.Values.CopyTo(array2, 0);
			Array.Sort(array2, new FieldComparer());
			IField[] array3 = array2;
			foreach (IField val2 in array3)
			{
				TableRow tableRow2 = new TableRow();
				TableCell tableCell5 = new TableCell();
				CheckBox checkBox2 = new CheckBox();
				checkBox2.ID = "IsDisplayed" + num;
				checkBox2.Checked = false;
				tableCell5.Style[HtmlTextWriterStyle.TextAlign] = "center";
				tableCell5.Controls.Add(checkBox2);
				tableRow2.Cells.Add(tableCell5);
				TableCell tableCell6 = new TableCell();
				RadioButton radioButton2 = new RadioButton();
				radioButton2.ID = "IsTitle" + num;
				radioButton2.GroupName = "IsTitle";
				radioButton2.Checked = view.TitleField == val2.Name;
				tableCell6.Style[HtmlTextWriterStyle.TextAlign] = "center";
				tableCell6.Controls.Add(radioButton2);
				tableRow2.Cells.Add(tableCell6);
				TableCell tableCell7 = new TableCell();
				tableCell7.Style[HtmlTextWriterStyle.TextAlign] = "left";
				tableCell7.Text = SPHttpUtility.HtmlEncode(BdcUtility.GetLocalizedName(val2));
				array[num] = val2.Name;
				tableRow2.Cells.Add(tableCell7);
				TableCell tableCell8 = new TableCell();
				DropDownList dropDownList2 = new DropDownList();
				dropDownList2.Attributes.Add("onchange", "Reorder(this," + num + "," + array.Length + ")");
				dropDownList2.ID = "Position" + num;
				for (int k = 1; k <= ((IReadOnlyCollection<IField>)(object)fieldsCollection).Count; k++)
				{
					dropDownList2.Items.Add(new ListItem(k.ToString(NumberFormatInfo.CurrentInfo)));
				}
				dropDownList2.SelectedIndex = num++;
				tableCell8.Style[HtmlTextWriterStyle.TextAlign] = "center";
				tableCell8.Controls.Add(dropDownList2);
				tableRow2.Cells.Add(tableCell8);
				columnTable.Rows.Add(tableRow2);
			}
			((Control)(object)this).ViewState["fieldNames"] = array;
		}
	}

	private void FillQuerySection()
	{
		QuerySectionDescription.Text = GetStringWithSystemName((LocStringId)6610);
		if (view.QueryValues.Count == 0)
		{
			if (view.RetrieveAllItems)
			{
				((CheckBox)(object)queryFromUser).Checked = false;
				((CheckBox)(object)queryCriteria).Checked = false;
				((CheckBox)(object)queryAllItems).Checked = true;
			}
			else
			{
				((CheckBox)(object)queryFromUser).Checked = true;
				((CheckBox)(object)queryCriteria).Checked = false;
				((CheckBox)(object)queryAllItems).Checked = false;
			}
		}
		else
		{
			((CheckBox)(object)queryCriteria).Checked = true;
			((CheckBox)(object)queryFromUser).Checked = false;
			((CheckBox)(object)queryAllItems).Checked = false;
		}
		allowUserQueries.Checked = view.AllowUserQueries;
		allowUserQueries.Text = StringResourceManager.GetString((LocStringId)6613);
		((WebControl)(object)queryCriteria).Attributes["OnClick"] = "SetAllowUserQueriesState();";
		((WebControl)(object)queryFromUser).Attributes["OnClick"] = "SetAllowUserQueriesState();";
		((WebControl)(object)queryAllItems).Attributes["OnClick"] = "SetAllowUserQueriesState();";
		PopulateQueryFilterSection();
		if (Microsoft.Office.Server.Administration.UserProfileService.IsEnabled)
		{
			PopulateUserProfileSection();
		}
	}

	private void PopulateQueryFilterSection()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		bool flag = false;
		checked
		{
			foreach (IFilter item in CurrentFilterCollection)
			{
				for (int i = 0; i < 5; i++)
				{
					bool flag2 = BdcUtility.CheckPropertyValue((IMetadataObject)(object)item.FilterDescriptor, "CaseSensitive", typeof(bool), true);
					string text = BdcUtility.GetLocalizedName(item);
					FilterType type;
					if (item is WildcardFilter)
					{
						if (flag2)
						{
							text += WCUtil.Text(htmlEncode: false, (LocStringId)6133);
						}
						type = FilterType.Wildcard;
					}
					else
					{
						if (!(item is ComparisonFilter))
						{
							continue;
						}
						if (flag2)
						{
							text += WCUtil.Text(htmlEncode: false, (LocStringId)6133);
						}
						type = BusinessDataListWebPart.GetComparisonFilterType((ComparisonFilter)item);
					}
					queryFilters[i].Items.Add(new ListItem(text, Filter.EncodeName(((IMetadataStruct)item.FilterDescriptor).Name, type)));
					flag = true;
				}
			}
			if (!flag)
			{
				((CheckBox)(object)queryAllItems).Checked = true;
				((CheckBox)(object)queryCriteria).Checked = false;
				((CheckBox)(object)queryFromUser).Checked = false;
				allowUserQueries.Enabled = false;
				((WebControl)(object)queryCriteria).Enabled = false;
				((WebControl)(object)queryFromUser).Enabled = false;
				allowUserQueries.Enabled = false;
			}
			for (int j = 0; j < 5; j++)
			{
				queryFilters[j].Attributes["OnChange"] = "FilterChanged(event);";
			}
			for (int k = 0; k < view.QueryValues.Count; k++)
			{
				Select(queryFilters[k], view.QueryValues[k].EncodedName);
			}
		}
	}

	private static void PopulateOperatorSection(DropDownList[] operators)
	{
		for (int i = 0; i < operators.Length; i = checked(i + 1))
		{
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6146), Filter.EncodeOperator((FilterOperator)0)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6147), Filter.EncodeOperator((FilterOperator)4)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6151), Filter.EncodeOperator((FilterOperator)5)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6153), Filter.EncodeOperator((FilterOperator)6)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6152), Filter.EncodeOperator((FilterOperator)7)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6154), Filter.EncodeOperator((FilterOperator)8)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6148), Filter.EncodeOperator((FilterOperator)1)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6149), Filter.EncodeOperator((FilterOperator)3)));
			operators[i].Items.Add(new ListItem(WCUtil.Text(htmlEncode: false, (LocStringId)6150), Filter.EncodeOperator((FilterOperator)2)));
		}
	}

	private void PopulateUserProfileSection()
	{
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			if (userProfile == null)
			{
				continue;
			}
			ArrayList arrayList = new ArrayList();
			foreach (ProfileSubtypeProperty property in userProfile.Properties)
			{
				if (!property.CoreProperty.IsMultivalued)
				{
					arrayList.Add(property.Name);
				}
			}
			arrayList.Sort();
			foreach (string item in arrayList)
			{
				queryProfileProperties[i].Items.Add(new ListItem(SPHttpUtility.HtmlEncode(item), item));
			}
		}
	}

	private void UpdateQueryOperatorSection()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			for (int i = 0; i < 5; i++)
			{
				Filter filter = (string.IsNullOrEmpty(queryFilters[i].SelectedValue) ? null : Filter.FromEncoded(queryFilters[i].SelectedValue));
				queryOperators[i].EnableViewState = false;
				BusinessDataListWebPart.PopulateFilterOperators(queryOperators[i], filter);
			}
			for (int j = 0; j < view.QueryValues.Count; j++)
			{
				queryOperators[j].SelectedValue = Filter.EncodeOperator(view.QueryValues[j].Operator);
				if (view.QueryValues[j].IsValueProfileProperty)
				{
					string text = view.QueryValues[j].Value;
					if (text.StartsWith(BusinessDataListWebPart.UserProfileQueryPrefix, StringComparison.CurrentCultureIgnoreCase))
					{
						text = text.Substring(BusinessDataListWebPart.UserProfileQueryPrefix.Length).TrimStart();
					}
					queryProfileProperties[j].SelectedValue = text;
					((CheckBox)(object)queryProfileProperty[j]).Checked = true;
				}
				else
				{
					((TextBox)(object)queryValueTxt[j]).Text = view.QueryValues[j].Value.ToString();
					((CheckBox)(object)queryValue[j]).Checked = true;
				}
			}
		}
	}

	private string GetStringWithSystemName(LocStringId lsid)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return WCUtil.Text(false, lsid, SPHttpUtility.HtmlEncode(BdcUtility.GetLocalizedName((IMetadataObject)(object)((IDataClass)entity).GetLobSystem())));
	}

	private void FillItemLimitSection()
	{
		ItemLimitDescription.Text = GetStringWithSystemName((LocStringId)6609);
		bool flag = false;
		foreach (IFilter item in CurrentFilterCollection)
		{
			if (item is LimitFilter)
			{
				flag = true;
			}
		}
		if (view.AllowItemLimiting && flag)
		{
			((CheckBox)(object)allowLimit).Checked = true;
			((TextBox)(object)textItemLimit).Text = view.MaxItems.ToString(NumberFormatInfo.CurrentInfo);
			return;
		}
		((CheckBox)(object)noLimit).Checked = true;
		if (!flag)
		{
			((WebControl)(object)allowLimit).Enabled = false;
			((WebControl)(object)textItemLimit).Enabled = false;
		}
	}

	private void FillFilterSection(IFieldCollection fieldsCollection)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		FilterSectionDescription.Text = GetStringWithSystemName((LocStringId)6611);
		if (view.FilterValues.Count == 0)
		{
			filterFromUser.Checked = true;
			filterCriteria.Checked = false;
		}
		else
		{
			filterFromUser.Checked = false;
			filterCriteria.Checked = true;
		}
		checked
		{
			foreach (IField item in (IEnumerable<IField>)fieldsCollection)
			{
				string localizedName = BdcUtility.GetLocalizedName(item);
				for (int i = 0; i < 5; i++)
				{
					filterFilters[i].Items.Add(new ListItem(localizedName, Filter.EncodeName(item.Name, FilterType.Wildcard)));
				}
				firstColumn.Items.Add(new ListItem(localizedName, item.Name));
				secondColumn.Items.Add(new ListItem(localizedName, item.Name));
			}
			for (int j = 0; j < view.FilterValues.Count; j++)
			{
				Select(filterFilters[j], view.FilterValues[j].EncodedName);
			}
			PopulateOperatorSection(filterOperators);
			for (int k = 0; k < view.FilterValues.Count; k++)
			{
				filterOperators[k].SelectedValue = Filter.EncodeOperator(view.FilterValues[k].Operator);
				((TextBox)(object)filterValueTxt[k]).Text = view.FilterValues[k].Value;
			}
		}
	}

	private void FillPagingSection()
	{
		if (view.AllowPaging)
		{
			((CheckBox)(object)allowPaging).Checked = true;
			((TextBox)(object)textPageLimit).Text = view.MaxItemsInPage.ToString(NumberFormatInfo.CurrentInfo);
		}
		else
		{
			((CheckBox)(object)noPaging).Checked = true;
		}
	}

	private void FillTableHeaderPointers()
	{
		TableRow tableRow = columnTable.Rows[0];
		checked
		{
			for (int i = 1; i < columnTable.Rows.Count; i++)
			{
				TableRow tableRow2 = columnTable.Rows[i];
				for (int j = 0; j < tableRow2.Cells.Count; j++)
				{
					tableRow2.Cells[j].Attributes.Add("headers", tableRow.Cells[j].ClientID);
				}
			}
		}
	}
}
