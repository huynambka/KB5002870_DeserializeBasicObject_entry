using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DataParameters : UserControl, IHasLocalResources
{
	protected HtmlInputHidden hidParameters;

	protected DataGrid dtgParameters;

	private List<TextBox> txtName = new List<TextBox>();

	private List<DropDownList> ddlDataType = new List<DropDownList>();

	private List<TextBox> txtDefaultValue = new List<TextBox>();

	private List<DropDownList> ddlDisplayName = new List<DropDownList>();

	private IDataBindingPage DataBindingPage => (IDataBindingPage)Page;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		dtgParameters.ItemDataBound += dtgParameters_ItemDataBound;
		int result = 0;
		if (int.TryParse(base.Request[hidParameters.Name], out result) && result > 0)
		{
			BindParameterGrid();
		}
	}

	private void dtgParameters_ItemDataBound(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
		{
			txtName.Add((TextBox)e.Item.FindControl("txtName"));
			ddlDataType.Add((DropDownList)e.Item.FindControl("ddlDataType"));
			txtDefaultValue.Add((TextBox)e.Item.FindControl("txtDefaultValue"));
			ddlDisplayName.Add((DropDownList)e.Item.FindControl("ddlDisplayName"));
		}
	}

	private bool ShowDisplayNameDropDownMenu()
	{
		if (DataBindingPage.ChartDataBinding.DataSource is DataSourceWebList || DataBindingPage.ChartDataBinding.DataSource is DataSourceExcelService)
		{
			return true;
		}
		return false;
	}

	public void BindLists()
	{
		BindParameterGrid();
		DataView dataView = DataBindingPage.ChartDataBinding.DataSource.Data as DataView;
		if (ShowDisplayNameDropDownMenu())
		{
			foreach (TextBox item in txtName)
			{
				item.Attributes.Add("style", "display:none");
			}
			foreach (DropDownList item2 in ddlDisplayName)
			{
				item2.Items.Clear();
				IDictionary<string, string> columnMapping = DataBindingPage.ChartDataBinding.DataSource.ColumnMapping;
				item2.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("DataParameters_ascx_Empty"), ""));
				foreach (DataColumn column in dataView.Table.Columns)
				{
					string displayNameFromInternalName = ChartDataBindingHelper.GetDisplayNameFromInternalName(columnMapping, column.ColumnName);
					item2.Items.Add(new ListItem(displayNameFromInternalName, column.ColumnName));
				}
			}
		}
		else
		{
			foreach (DropDownList item3 in ddlDisplayName)
			{
				item3.Attributes.Add("style", "display:none");
			}
		}
		foreach (DropDownList item4 in ddlDataType)
		{
			item4.Items.Clear();
			foreach (int value in Enum.GetValues(typeof(TypeCode)))
			{
				item4.Items.Add(new ListItem(ResourceHelper.GetMossChartGlobalResource("DataParameters_ascx_" + (TypeCode)value), ((TypeCode)value).ToString()));
			}
		}
	}

	private void BindParameterGrid()
	{
		hidParameters.Value = 32.ToString(CultureInfo.InvariantCulture);
		string[] dataSource = new string[32];
		dtgParameters.DataSource = dataSource;
		dtgParameters.DataBind();
	}

	public void LoadUI(DataParameterCollection parameterList)
	{
		BindLists();
		for (int i = 0; i < parameterList.Count && i < txtName.Count; i = checked(i + 1))
		{
			if (ShowDisplayNameDropDownMenu())
			{
				ddlDisplayName[i].SelectedValue = parameterList[i].Name;
			}
			else
			{
				txtName[i].Text = parameterList[i].Name;
			}
			ddlDataType[i].SelectedValue = parameterList[i].Type.ToString();
			txtDefaultValue[i].Text = parameterList[i].DefaultValue;
			ddlDisplayName[i].SelectedValue = parameterList[i].Name;
		}
	}

	public void SaveUI(DataParameterCollection parameterList)
	{
		parameterList.Clear();
		for (int i = 0; i < txtName.Count; i = checked(i + 1))
		{
			if (string.IsNullOrEmpty(txtDefaultValue[i].Text.Trim()))
			{
				continue;
			}
			DataParameter dataParameter = new DataParameter();
			if (ShowDisplayNameDropDownMenu())
			{
				if (string.IsNullOrEmpty(ddlDisplayName[i].SelectedValue))
				{
					continue;
				}
				dataParameter.Name = ddlDisplayName[i].SelectedValue;
			}
			else
			{
				if (string.IsNullOrEmpty(txtName[i].Text.Trim()))
				{
					continue;
				}
				dataParameter.Name = txtName[i].Text;
			}
			dataParameter.Type = (TypeCode)Enum.Parse(typeof(TypeCode), ddlDataType[i].SelectedValue);
			dataParameter.DefaultValue = txtDefaultValue[i].Text;
			parameterList.Add(dataParameter);
		}
	}
}
