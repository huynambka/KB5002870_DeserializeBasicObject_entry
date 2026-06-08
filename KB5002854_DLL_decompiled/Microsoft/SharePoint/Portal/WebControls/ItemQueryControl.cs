using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ItemQueryControl : PickerQueryControlBase
{
	private const int maxRows = 200;

	protected LiteralControl infoText;

	private LobSystemInstance systemInstance;

	private Entity bdcEntity;

	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "OnFilterChanged", GetScriptForFilterChanged());
		((Control)(object)this).EnsureChildControls();
		try
		{
			PopulateFilterList();
			SetInfoText();
			if (((PickerQueryControlBase)this).ColumnList.Items.Count == 0)
			{
				EnsureBdcEntity();
				if (bdcEntity.EstimatedInstanceCount <= 200)
				{
					((PickerQueryControlBase)this).IssueQuery(string.Empty, (string)null, 0, int.MaxValue);
				}
				else
				{
					((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6243);
					base.QueryButton.Enabled = false;
					base.QueryTextBox.Enabled = false;
					((PickerQueryControlBase)this).ColumnList.Enabled = false;
				}
			}
			((PickerQueryControlBase)this).ColumnList.Attributes["onchange"] = "OnFilterChanged(this)";
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989432u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while initializing the Entity Picker " + ex.ToString());
			((PickerQueryControlBase)this).PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false, javaScriptSsoUrl: false);
		}
		((Control)this).OnLoad(e);
	}

	protected override int IssueQuery(string searchString, string filterName, int pageIndex, int pageSize)
	{
		ULS.SendTraceTag(925989433u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering ItemQueryControl::IssueQuery");
		FilterCollection filterCollection = null;
		DataTable dataTable = null;
		IEntityInstanceEnumerator entityInstanceEnumerator = null;
		if (string.IsNullOrEmpty(searchString) && ((PickerQueryControlBase)this).ColumnList.Items.Count > 0)
		{
			((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6242);
			return 0;
		}
		try
		{
			try
			{
				searchString = searchString.Replace("\\", "\\\\").Replace("*", "\\*");
				EnsureBdcEntity();
				filterCollection = bdcEntity.GetFinderFilters();
				SetFilters(searchString, filterName, filterCollection);
				entityInstanceEnumerator = bdcEntity.FindFiltered(filterCollection, systemInstance);
				EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(entityInstanceEnumerator, 201, createSerializedIdColumn: true);
				dataTable = entityDataTableAdapter.EntitiesAsDataTable;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(925989473u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while performing the BDC query in Entity Picker " + ex.ToString());
				((PickerQueryControlBase)this).PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: true, javaScriptSsoUrl: true);
				return 0;
			}
			int count = dataTable.Rows.Count;
			if (dataTable.Rows.Count > 200)
			{
				((PickerQueryControlBase)this).PickerDialog.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults", new object[0]);
			}
			try
			{
				NamedPropertyDictionary properties = bdcEntity.GetProperties();
				if (properties.ContainsKey("Title"))
				{
					string sort = properties["Title"].ToString();
					dataTable.DefaultView.Sort = sort;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(925989474u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while retrieving CanonicalNamePropertyName " + ex2.ToString());
				ULS.SendTraceTag(925989475u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Proceeding with out sorting the result set.");
			}
			((PickerQueryControlBase)this).PickerDialog.Results = dataTable.DefaultView.ToTable();
			ULS.SendTraceTag(925989476u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ItemQueryControl::IssueQuery");
			return count;
		}
		finally
		{
			entityInstanceEnumerator?.Close();
		}
	}

	private void SetFilters(string searchString, string filterName, FilterCollection filterCollection)
	{
		if (string.IsNullOrEmpty(filterName))
		{
			return;
		}
		for (int i = 0; i < filterCollection.Count; i = checked(i + 1))
		{
			FilterBase filterBase = filterCollection[i];
			if (filterBase is LimitFilter limitFilter)
			{
				limitFilter.Value = Math.Min(201u, limitFilter.MaximumValue);
			}
			if (!(filterBase.Name != filterName))
			{
				EqualsFilter equalsFilter = filterBase as EqualsFilter;
				WildcardFilter wildcardFilter = filterBase as WildcardFilter;
				ComparisonFilter comparisonFilter = filterBase as ComparisonFilter;
				if (equalsFilter != null)
				{
					equalsFilter.Value = StringUtils.ChangeType(searchString, equalsFilter.GetFilterValueType(), CultureInfo.CurrentCulture);
				}
				else if (wildcardFilter != null)
				{
					string text = "*";
					wildcardFilter.SystemIndependentValue = text + searchString + text;
				}
				else if (comparisonFilter != null)
				{
					comparisonFilter.Value = StringUtils.ChangeType(searchString, comparisonFilter.GetFilterValueType(), CultureInfo.CurrentCulture);
				}
			}
		}
	}

	private void SetInfoText()
	{
		string text = string.Empty;
		if (((PickerQueryControlBase)this).ColumnList.SelectedIndex != -1)
		{
			ListItem listItem = ((PickerQueryControlBase)this).ColumnList.Items[((PickerQueryControlBase)this).ColumnList.SelectedIndex];
			text = listItem.Attributes["description"];
		}
		infoText.Text = SPHttpUtility.NoEncode("<DIV id=\"filterDescription\" class=\"ms-descriptiontext\">" + SPHttpUtility.HtmlEncode(text) + "<DIV>");
	}

	protected override void CreateChildControls()
	{
		((PickerQueryControlBase)this).CreateChildControls();
		infoText = new LiteralControl();
		((Control)(object)this).Controls.Add(infoText);
	}

	public override PickerEntity GetEntity(DataRow dr)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (dr == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7292));
		}
		PickerEntity val = new PickerEntity();
		try
		{
			val.Key = dr["__serializedId"] as string;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989477u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception while reading data from the datatable. Possibly caused by an invalid column name " + ex.ToString());
			((PickerQueryControlBase)this).PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false, javaScriptSsoUrl: false);
			return null;
		}
		val.IsResolved = true;
		return val;
	}

	protected void PopulateFilterList()
	{
		try
		{
			EnsureBdcEntity();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989478u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception in PopulateFilterDropDown: " + ex.ToString()));
			((PickerQueryControlBase)this).PickerDialog.HtmlMessage = ItemPickerDialog.ConstructPickerError(ex, systemInstance, bdcEntity, execution: false, javaScriptSsoUrl: false);
			return;
		}
		FilterCollection finderFilters = bdcEntity.GetFinderFilters();
		((PickerQueryControlBase)this).ColumnList.Items.Clear();
		string text = string.Empty;
		SortedList sortedList = new SortedList();
		foreach (FilterBase item in finderFilters)
		{
			if (item is WildcardFilter || item is EqualsFilter || BdcClientUtil.FilterIsComparisonEqualsFilter(item))
			{
				string attributeToEncode = string.Empty;
				NamedPropertyDictionary properties = item.FilterDescriptor.GetProperties();
				if (item is EqualsFilter)
				{
					attributeToEncode = ((!properties.ContainsKey("CaseSensitive")) ? StringResourceManager.GetString((LocStringId)6240) : StringResourceManager.GetString((LocStringId)6241));
				}
				else if (properties.ContainsKey("CaseSensitive"))
				{
					attributeToEncode = StringResourceManager.GetString((LocStringId)6239);
				}
				string filterDisplayName = GetFilterDisplayName(item);
				ListItem listItem = new ListItem(filterDisplayName, item.Name);
				listItem.Attributes["description"] = HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode);
				sortedList.Add(filterDisplayName, listItem);
				if (!((Control)(object)this).Page.IsPostBack && properties.ContainsKey("IsDefault"))
				{
					text = item.Name;
				}
			}
		}
		foreach (string key in sortedList.Keys)
		{
			((PickerQueryControlBase)this).ColumnList.Items.Add((ListItem)sortedList[key]);
		}
		if (!string.IsNullOrEmpty(text))
		{
			((PickerQueryControlBase)this).ColumnList.SelectedValue = text;
		}
	}

	protected void EnsureBdcEntity()
	{
		ItemPickerDialog itemPickerDialog = (ItemPickerDialog)(object)((PickerQueryControlBase)this).PickerDialog;
		if (systemInstance == null)
		{
			systemInstance = LobSystemInstance.GetById(itemPickerDialog.SystemInstanceId);
		}
		if (bdcEntity == null)
		{
			bdcEntity = Entity.GetById(itemPickerDialog.EntityId);
		}
	}

	private static string GetScriptForFilterChanged()
	{
		return "\r\n                   function OnFilterChanged(list)\r\n                   {\r\n                        var listItem = list.options[list.selectedIndex];\r\n                        var div = document.all.filterDescription;\r\n                        div.innerText = listItem.description;\r\n                   }\r\n                   ";
	}

	private static string GetFilterDisplayName(FilterBase filter)
	{
		if (filter.FilterDescriptor.ContainsLocalizedDisplayName())
		{
			return filter.FilterDescriptor.GetLocalizedDisplayName();
		}
		return filter.FilterDescriptor.GetDefaultDisplayName();
	}
}
