using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is deprecated for Taxonomy Control")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ChoiceQueryControl : SimpleQueryControl
{
	protected override void OnPreRender(EventArgs e)
	{
		((PickerQueryControlBase)this).OnPreRender(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			((PickerQueryControlBase)this).ExecuteQuery(string.Empty, string.Empty);
		}
		((PickerQueryControlBase)this).ColumnList.Visible = false;
	}

	protected override int IssueQuery(string searchString, string groupName, int pageIndex, int pageSize)
	{
		_ = (ChoiceEditor)(object)((PickerDialog)(ChoiceDialog)(object)((PickerQueryControlBase)this).PickerDialog).EditorControl;
		List<string> list = new List<string>();
		string[] array = list.ToArray();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(string);
		dataColumn.ColumnName = "Value";
		dataTable.Columns.Add(dataColumn);
		string[] array2 = array;
		foreach (string value in array2)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Value"] = value;
			dataTable.Rows.Add(dataRow);
		}
		((PickerQueryControlBase)this).PickerDialog.Results = dataTable;
		if (dataTable.Rows.Count == 0)
		{
			if (string.IsNullOrEmpty(searchString))
			{
				((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6480);
			}
			else
			{
				((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6481);
			}
		}
		return dataTable.Rows.Count;
	}

	public override PickerEntity GetEntity(DataRow dr)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (dr == null)
		{
			throw new ArgumentNullException("dr");
		}
		PickerEntity val = new PickerEntity();
		val.Key = (string)dr["Value"];
		val.DisplayText = (string)dr["Value"];
		val.IsResolved = true;
		val.EntityData.Clear();
		return val;
	}
}
