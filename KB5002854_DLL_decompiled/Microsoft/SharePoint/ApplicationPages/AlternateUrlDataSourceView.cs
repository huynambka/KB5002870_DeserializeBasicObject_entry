using System;
using System.Collections;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AlternateUrlDataSourceView : DataTableDataSourceView
{
	private SPAlternateUrlCollection m_collection;

	protected override string[] ColumnNames => new string[7] { "IncomingUrl", "Zone", "ZoneEnum", "ZoneOrdinal", "OutboundUrl", "Id", "IsDefaultOutboundUrl" };

	protected override string DefaultSortExpression => "Id ASC, ZoneOrdinal ASC";

	public AlternateUrlDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_collection = AdministrationDataSourceView.GetFarmObject<SPAlternateUrlCollection>(parameterValues, "CollectionId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		if ((SPPersistedObject)(object)m_collection != (SPPersistedObject)null)
		{
			AddCollectionToTable(m_collection, table);
			return;
		}
		foreach (SPAlternateUrlCollection item in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)SPFarm.Local.AlternateUrlCollections)
		{
			AddCollectionToTable(item, table);
		}
	}

	private void AddCollectionToTable(SPAlternateUrlCollection collection, DataTable table)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		SPAlternateUrl responseUrl = collection.GetResponseUrl((SPUrlZone)0);
		foreach (SPAlternateUrl item in collection)
		{
			if (item != null)
			{
				DataRow dataRow = table.NewRow();
				table.Rows.Add(dataRow);
				dataRow["IncomingUrl"] = SPHttpUtility.NoEncode(item.IncomingUrl);
				dataRow["Zone"] = SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(item.UrlZone));
				dataRow["ZoneEnum"] = SPHttpUtility.NoEncode(Enum.GetName(typeof(SPUrlZone), item.UrlZone));
				dataRow["ZoneOrdinal"] = ((Enum)item.UrlZone).ToString("d");
				SPAlternateUrl responseUrl2 = collection.GetResponseUrl(item.UrlZone);
				if (responseUrl2 != null)
				{
					dataRow["OutboundUrl"] = SPHttpUtility.NoEncode(responseUrl2.IncomingUrl);
				}
				dataRow["Id"] = SPHttpUtility.NoEncode((object)((SPPersistedObject)collection).Id);
				dataRow["IsDefaultOutboundUrl"] = SPHttpUtility.NoEncode((object)((object)item).Equals((object)responseUrl));
			}
		}
	}
}
