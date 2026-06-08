using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ItemQueryControl : PickerQueryControlBase
{
	private const int maxRows = 200;

	private const int maxEntityInstances = 10000;

	protected LiteralControl infoText;

	private ILobSystemInstance systemInstance;

	private IEntity bdcEntity;

	private string selectFilterText = SPResource.GetString("BusinessDataItemPicker_SelectFilter_Text");

	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "OnFilterChanged", GetScriptForFilterChanged());
		EnsureChildControls();
		try
		{
			PopulateFilterList();
			SetInfoText();
			EnsureBdcEntity();
			if (bdcEntity.EstimatedInstanceCount <= 10000)
			{
				if (!Page.IsPostBack)
				{
					IssueQuery(string.Empty, base.ColumnList.SelectedValue, 0, int.MaxValue);
				}
			}
			else if (base.ColumnList.Items.Count == 1)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Error");
				QueryButton.Enabled = false;
			}
			base.ColumnList.Attributes["onchange"] = "OnFilterChanged(this)";
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498738u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while initializing the Entity Picker " + ex.ToString());
			base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false);
		}
		base.OnLoad(e);
	}

	protected override int IssueQuery(string searchString, string filterName, int pageIndex, int pageSize)
	{
		//IL_0087: Expected O, but got Unknown
		ULS.SendTraceTag(892498740u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Entering ItemQueryControl::IssueQuery");
		IFilterCollection val = null;
		DataTable dataTable = null;
		IEntityInstanceEnumerator val2 = null;
		try
		{
			try
			{
				string searchString2 = searchString.Replace("\\", "\\\\").Replace("*", "\\*");
				EnsureBdcEntity();
				val = bdcEntity.GetDefaultFinderFilters();
				SetFilters(searchString2, filterName, val);
				val2 = bdcEntity.FindFiltered(val, systemInstance);
				EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(val2, 201, createSerializedIdColumn: true);
				dataTable = entityDataTableAdapter.EntitiesAsDataTable;
			}
			catch (AuthenticationException ex)
			{
				AuthenticationException ex2 = ex;
				ULS.SendTraceTag(1701476403u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "AuthenticationException thrown while performing the BDC query in Entity Picker " + ((object)ex2).ToString());
				base.PickerDialog.HtmlMessage = BdcClientUtil.GetAccessDeniedErrorString(ex2, displayCredentialsLink: true, redirect: false, openInNewWindow: true);
				return 0;
			}
			catch (FormatException ex3)
			{
				ULS.SendTraceTag(1667391799u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex3.ToString());
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_TypeMismatch_Error");
				return 0;
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(1667838329u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex4.ToString());
				base.PickerDialog.ErrorMessage = ex4.Message;
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(892498788u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex5.ToString());
				base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex5, systemInstance, bdcEntity, execution: true);
				return 0;
			}
			int count = dataTable.Rows.Count;
			if (base.ColumnList.Items.Count == 1)
			{
				if (dataTable.Rows.Count > 200)
				{
					if (!string.IsNullOrEmpty(searchString))
					{
						base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Warning");
					}
					base.PickerDialog.ErrorMessage += SPResource.GetString("BusinessDataItemPicker_TooManyResults_Error");
				}
				else if (!string.IsNullOrEmpty(searchString))
				{
					base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoFilters_Warning");
				}
			}
			else if (dataTable.Rows.Count > 200)
			{
				base.PickerDialog.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_TooManyResults_Error");
			}
			if (dataTable.Rows.Count == 0 && !string.IsNullOrEmpty(searchString))
			{
				base.PickerDialog.ErrorMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataItemPicker_NoEntityInstancesFound"), new object[1] { searchString });
			}
			try
			{
				INamedPropertyDictionary properties = ((IMetadataObject)bdcEntity).GetProperties();
				if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Title"))
				{
					string sort = ((IReadOnlyDictionary<string, object>)(object)properties)["Title"].ToString();
					dataTable.DefaultView.Sort = sort;
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(892498796u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while retrieving CanonicalNamePropertyName " + ex6.ToString());
				ULS.SendTraceTag(892498797u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Proceeding with out sorting the result set.");
			}
			base.PickerDialog.Results = dataTable.DefaultView.ToTable();
			ULS.SendTraceTag(892498798u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ItemQueryControl::IssueQuery");
			return count;
		}
		finally
		{
			if (val2 != null)
			{
				((ICloseable)val2).Close();
			}
		}
	}

	private void SetFilters(string searchString, string filterName, IFilterCollection filterCollection)
	{
		if (string.IsNullOrEmpty(filterName))
		{
			return;
		}
		for (int i = 0; i < ((IReadOnlyCollection<IFilter>)(object)filterCollection).Count; i++)
		{
			FilterBase filterBase = (FilterBase)(object)((IReadOnlyCollection<IFilter>)(object)filterCollection)[i];
			if (filterBase is LimitFilter limitFilter)
			{
				limitFilter.Value = Math.Min(201u, limitFilter.Value);
			}
			if (!filterName.Equals(selectFilterText) && filterBase.Name != filterName)
			{
				continue;
			}
			WildcardFilter wildcardFilter = filterBase as WildcardFilter;
			ComparisonFilter comparisonFilter = filterBase as ComparisonFilter;
			if (wildcardFilter != null)
			{
				string text = "*";
				wildcardFilter.SystemIndependentValue = text + searchString + text;
			}
			else if (comparisonFilter != null)
			{
				Exception ex = null;
				try
				{
					object value = BdcClientUtil.ChangeValueType(searchString, comparisonFilter.GetValueType(), CultureInfo.CurrentCulture);
					comparisonFilter.Value = value;
				}
				catch (InvalidCastException ex2)
				{
					ex = ex2;
				}
				catch (FormatException ex3)
				{
					ex = ex3;
				}
				catch (OverflowException ex4)
				{
					ex = ex4;
				}
				if (ex != null && !string.IsNullOrEmpty(searchString))
				{
					ULS.SendTraceTag(1731211321u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception while converting the search string '" + searchString + "' to the datatype of filter '" + filterBase.Name + "': " + ex.ToString());
				}
			}
		}
	}

	private void SetInfoText()
	{
		string valueToEncode = string.Empty;
		if (base.ColumnList.SelectedIndex != -1)
		{
			ListItem listItem = base.ColumnList.Items[base.ColumnList.SelectedIndex];
			valueToEncode = listItem.Attributes["description"];
		}
		infoText.Text = SPHttpUtility.NoEncode("<DIV id=\"filterDescription\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncode(valueToEncode) + "<DIV>");
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		infoText = new LiteralControl();
		Controls.Add(infoText);
	}

	public override PickerEntity GetEntity(DataRow dr)
	{
		if (dr == null)
		{
			throw new ArgumentException(SPResource.GetString("Exception_ItemQueryControl_cs0"));
		}
		PickerEntity pickerEntity = new PickerEntity();
		try
		{
			pickerEntity.Key = dr["BdcIdentity"] as string;
			string primaryColumnName = ((ItemPickerDialog)base.PickerDialog).PrimaryColumnName;
			string text = string.Empty;
			if (!string.IsNullOrEmpty(primaryColumnName) && dr.Table.Columns.Contains(primaryColumnName) && dr[primaryColumnName] != null)
			{
				text = Convert.ToString(dr[primaryColumnName], CultureInfo.CurrentCulture);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = pickerEntity.Key;
			}
			pickerEntity.DisplayText = text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498799u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception while reading data from the datatable. Possibly caused by an invalid column name " + ex.ToString());
			base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false);
			return null;
		}
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	protected void PopulateFilterList()
	{
		try
		{
			EnsureBdcEntity();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498800u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception in PopulateFilterDropDown: " + ex.ToString()));
			base.PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false);
			return;
		}
		IFilterCollection defaultFinderFilters = bdcEntity.GetDefaultFinderFilters();
		base.ColumnList.Items.Clear();
		string text = string.Empty;
		List<ListItem> list = new List<ListItem>();
		foreach (FilterBase item in (IEnumerable<IFilter>)defaultFinderFilters)
		{
			if (!(item is WildcardFilter) && !BdcClientUtil.FilterIsComparisonEqualsFilter(item))
			{
				continue;
			}
			string valueToEncode = string.Empty;
			INamedPropertyDictionary properties = ((IMetadataObject)item.FilterDescriptor).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("CaseSensitive"))
			{
				object obj = ((IReadOnlyDictionary<string, object>)(object)properties)["CaseSensitive"];
				if (obj != null && obj.GetType() == typeof(bool) && (bool)obj)
				{
					valueToEncode = SPResource.GetString("BusinessDataItemPicker_CaseSensitiveSearch_Text");
				}
			}
			string filterDisplayName = GetFilterDisplayName(item);
			ListItem listItem = new ListItem(filterDisplayName, item.Name);
			listItem.Attributes["description"] = SPHttpUtility.HtmlEncode(valueToEncode);
			list.Add(listItem);
			if (!Page.IsPostBack && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("IsDefault"))
			{
				text = item.Name;
			}
		}
		list.Sort(new ListItemComparer());
		ListItem listItem2 = new ListItem(selectFilterText, selectFilterText);
		listItem2.Attributes["description"] = string.Empty;
		base.ColumnList.Items.Add(listItem2);
		foreach (ListItem item2 in list)
		{
			base.ColumnList.Items.Add(item2);
		}
		if (!string.IsNullOrEmpty(text))
		{
			base.ColumnList.SelectedValue = text;
		}
		else
		{
			base.ColumnList.SelectedValue = selectFilterText;
		}
	}

	protected void EnsureBdcEntity()
	{
		ItemPickerDialog itemPickerDialog = (ItemPickerDialog)base.PickerDialog;
		if (bdcEntity == null)
		{
			bdcEntity = BdcClientUtil.GetEntity(itemPickerDialog.MetadataCatalog, itemPickerDialog.EntityNamespace, itemPickerDialog.EntityName);
		}
		if (systemInstance == null)
		{
			systemInstance = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)bdcEntity).GetLobSystem().GetLobSystemInstances())[itemPickerDialog.SystemInstanceName];
		}
	}

	private static string GetScriptForFilterChanged()
	{
		return "\r\n                   function OnFilterChanged(list)\r\n                   {\r\n                        var listItem = list.options[list.selectedIndex];\r\n                        var div = document.all.filterDescription;\r\n                        div.innerText = listItem.description;\r\n                   }\r\n                   ";
	}

	private static string GetFilterDisplayName(FilterBase filter)
	{
		if (((IMetadataObject)filter.FilterDescriptor).ContainsLocalizedDisplayName())
		{
			return ((IMetadataObject)filter.FilterDescriptor).GetLocalizedDisplayName();
		}
		return ((IMetadataObject)filter.FilterDescriptor).GetDefaultDisplayName();
	}
}
