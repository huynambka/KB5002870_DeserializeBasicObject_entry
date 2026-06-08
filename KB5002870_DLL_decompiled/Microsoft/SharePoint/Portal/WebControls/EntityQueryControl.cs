using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityQueryControl : PickerQueryControlBase
{
	internal const string ColNameLobSystemInstanceId = "ColLobSystemInstanceId";

	internal const string ColNameEntityId = "ColEntityId";

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		if (ApplicationRegistry.GetLobSystems().Count == 0)
		{
			((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6279);
			((WebControl)(object)this).Enabled = false;
		}
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((PickerQueryControlBase)this).OnPreRender(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			((PickerQueryControlBase)this).ExecuteQuery(string.Empty, string.Empty);
		}
		((PickerQueryControlBase)this).ColumnList.Visible = false;
	}

	public override PickerEntity GetEntity(DataRow dataRow)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (dataRow == null)
		{
			throw new ArgumentNullException("dataRow");
		}
		PickerEntity val = new PickerEntity();
		val.DisplayText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
		{
			dataRow["ColEntityName"],
			dataRow["ColLobSystemInstanceName"]
		});
		val.Key = dataRow["ColLobSystemInstanceId"].ToString() + " " + dataRow["ColEntityId"].ToString();
		val.IsResolved = true;
		return val;
	}

	protected override int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
	{
		if (search == null)
		{
			search = string.Empty;
		}
		BdcAccessor bdcAccessor = new BdcAccessor();
		EntityPickerExtendedData entityPickerExtendedData = ((EntityPickerDialog)(object)((PickerQueryControlBase)this).PickerDialog).EntityPickerExtendedData;
		foreach (BdcAccessor.Validator validator in entityPickerExtendedData.Validators)
		{
			bdcAccessor.AddMatchValidator(validator);
		}
		IList<Pair<LobSystemInstance, Entity>> list = bdcAccessor.FindMatching(search);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentCulture;
		dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColEntityName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ColLobSystemInstanceId", typeof(uint)));
		dataTable.Columns.Add(new DataColumn("ColEntityId", typeof(uint)));
		foreach (Pair<LobSystemInstance, Entity> item in list)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["ColLobSystemInstanceName"] = BdcClientUtil.GetLocalizedName(item.First);
			dataRow["ColEntityName"] = BdcClientUtil.GetLocalizedName(item.Second);
			dataRow["ColLobSystemInstanceId"] = item.First.Id;
			dataRow["ColEntityId"] = item.Second.Id;
			dataTable.Rows.Add(dataRow);
		}
		if (string.IsNullOrEmpty(search) && dataTable.Rows.Count == 0)
		{
			((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)6279);
		}
		((PickerQueryControlBase)this).PickerDialog.Results = dataTable;
		return dataTable.Rows.Count;
	}
}
