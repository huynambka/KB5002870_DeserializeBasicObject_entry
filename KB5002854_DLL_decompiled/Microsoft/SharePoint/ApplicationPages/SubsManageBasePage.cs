using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SubsManageBasePage : LayoutsPageBase
{
	protected void UpdateAlerts(SPUser user, bool bSiteSubs, PlaceHolder PanelImmediate, PlaceHolder PanelDaily, PlaceHolder PanelWeekly, PlaceHolder PanelNoAlerts, Repeater RepeaterImmediate, Repeater RepeaterDaily, Repeater RepeaterWeekly)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected I4, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Invalid comparison between Unknown and I4
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Invalid comparison between Unknown and I4
		if (user == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPResource.GetString("AlertAllChanges", new object[0]);
		SPResource.GetString("AlertListAddChanges", new object[0]);
		SPResource.GetString("AlertListModifyChanges", new object[0]);
		SPResource.GetString("AlertListDeleteChanges", new object[0]);
		SPResource.GetString("AlertItemModifyChanges", new object[0]);
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		AddDatatableColumns(dataTable);
		AddDatatableColumns(dataTable2);
		AddDatatableColumns(dataTable3);
		int num = 0;
		SPAlertCollection alerts = user.Alerts;
		foreach (SPAlert item in (SPBaseCollection)alerts)
		{
			SPAlert val = item;
			if ((int)val.DeliveryChannels == 3)
			{
				continue;
			}
			SPAlertFrequency alertFrequency = val.AlertFrequency;
			DataTable dataTable4;
			switch ((int)alertFrequency)
			{
			case 0:
				dataTable4 = dataTable;
				break;
			case 1:
				dataTable4 = dataTable2;
				break;
			case 2:
				dataTable4 = dataTable3;
				break;
			default:
				continue;
			}
			DataRow dataRow = dataTable4.NewRow();
			dataRow["Index"] = num++;
			dataRow["SubId"] = val.ID.ToString("B", CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture);
			dataRow["Title"] = SPHttpUtility.HtmlEncode(val.Title);
			dataRow["DeliveryChannels"] = DeliveryChannelToString(val.DeliveryChannels);
			if (!bSiteSubs)
			{
				dataRow["EditUrl"] = "SubEdit.aspx?Alert=" + dataRow["SubId"];
				if ((int)val.AlertType != 2)
				{
					dataRow["EditUrl"] = string.Concat("SubEdit.aspx?Alert=", dataRow["SubId"], "&List=", val.ListID.ToString("B").ToUpper());
					if ((int)val.AlertType == 1)
					{
						int itemID = val.ItemID;
						DataRow dataRow2;
						(dataRow2 = dataRow)["EditUrl"] = string.Concat(dataRow2["EditUrl"], "&ID=", itemID.ToString());
					}
				}
			}
			dataTable4.Rows.Add(dataRow);
		}
		if (dataTable.Rows != null && dataTable.Rows.Count > 0)
		{
			PanelImmediate.Visible = true;
			RepeaterImmediate.DataSource = dataTable;
			RepeaterImmediate.DataBind();
		}
		else
		{
			PanelImmediate.Visible = false;
		}
		if (dataTable2.Rows != null && dataTable2.Rows.Count > 0)
		{
			PanelDaily.Visible = true;
			RepeaterDaily.DataSource = dataTable2;
			RepeaterDaily.DataBind();
		}
		else
		{
			PanelDaily.Visible = false;
		}
		if (dataTable3.Rows != null && dataTable3.Rows.Count > 0)
		{
			PanelWeekly.Visible = true;
			RepeaterWeekly.DataSource = dataTable3;
			RepeaterWeekly.DataBind();
		}
		else
		{
			PanelWeekly.Visible = false;
		}
		if (PanelImmediate.Visible || PanelDaily.Visible || PanelWeekly.Visible)
		{
			PanelNoAlerts.Visible = false;
		}
		else
		{
			PanelNoAlerts.Visible = true;
		}
	}

	protected void AddDatatableColumns(DataTable dtable)
	{
		dtable.Columns.Add(new DataColumn("Index", typeof(int)));
		dtable.Columns.Add(new DataColumn("SubId", typeof(string)));
		dtable.Columns.Add(new DataColumn("Title", typeof(string)));
		dtable.Columns.Add(new DataColumn("EditUrl", typeof(string)));
		dtable.Columns.Add(new DataColumn("DeliveryChannels", typeof(string)));
	}

	protected void DeleteAlerts(SPUser user, bool bSiteSubs, PlaceHolder PanelImmediate, PlaceHolder PanelDaily, PlaceHolder PanelWeekly, PlaceHolder PanelNoAlerts, Repeater RepeaterImmediate, Repeater RepeaterDaily, Repeater RepeaterWeekly)
	{
		if (user == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPControl.GetContextWeb(((Control)(object)this).Context);
		SPAlertCollection alerts = user.Alerts;
		string[] values = ((Page)this).Request.Params.GetValues("SubIdImmediate");
		if (values != null)
		{
			for (int i = 0; i < values.Length; i++)
			{
				alerts.Delete(new Guid(values[i]));
			}
		}
		values = ((Page)this).Request.Params.GetValues("SubIdDaily");
		if (values != null)
		{
			for (int i = 0; i < values.Length; i++)
			{
				alerts.Delete(new Guid(values[i]));
			}
		}
		values = ((Page)this).Request.Params.GetValues("SubIdWeekly");
		if (values != null)
		{
			for (int i = 0; i < values.Length; i++)
			{
				alerts.Delete(new Guid(values[i]));
			}
		}
	}

	private string DeliveryChannelToString(SPAlertDeliveryChannels deliveryChannel)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		if ((int)deliveryChannel == 1)
		{
			string arg = SPResource.GetString("AlertSPAlertDeliveryChannels_Email", new object[0]);
			stringBuilder.AppendFormat("{0}", arg);
		}
		if ((int)deliveryChannel == 2)
		{
			string arg2 = SPResource.GetString("AlertSPAlertDeliveryChannels_Sms", new object[0]);
			stringBuilder.AppendFormat("{0}", arg2);
		}
		return stringBuilder.ToString();
	}
}
