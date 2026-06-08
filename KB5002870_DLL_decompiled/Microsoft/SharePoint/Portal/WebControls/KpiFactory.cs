using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class KpiFactory
{
	private static SPContentTypeId StaticKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088401");

	private static SPContentTypeId SharePointKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088402");

	private static SPContentTypeId ExcelKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088403");

	private static SPContentTypeId ASKpiCTID = new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088404");

	public static Kpi GetKpi(SPListItem listItem)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Kpi kpi = GetCachedKpi(listItem);
		if (kpi == null)
		{
			Type type = null;
			SPContentTypeId val = (SPContentTypeId)((SPItem)listItem)["ContentTypeId"];
			if (((SPContentTypeId)(ref val)).IsChildOf(StaticKpiCTID))
			{
				type = typeof(StaticKpi);
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(SharePointKpiCTID))
			{
				type = typeof(SharePointKpi);
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(ExcelKpiCTID))
			{
				type = typeof(ExcelKpi);
			}
			else if (((SPContentTypeId)(ref val)).IsChildOf(ASKpiCTID))
			{
				type = typeof(AnalysisServicesKpi);
			}
			if (type != null)
			{
				kpi = Activator.CreateInstance(type, listItem) as Kpi;
				CacheKpi(kpi);
			}
		}
		return kpi;
	}

	public static IEnumerable<Kpi> GetKpis(SPList list)
	{
		ICollection<SPListItem> kpiItems = KPIHelper.GetKpiListItems(list).Values;
		foreach (SPListItem item in kpiItems)
		{
			yield return GetKpi(item);
		}
	}

	private static string GetHashKeyForListItem(SPListItem item)
	{
		string result = null;
		if (((SPItem)item).ID != 0)
		{
			result = "kpi" + item.UniqueId.GetHashCode();
		}
		return result;
	}

	private static Kpi GetCachedKpi(SPListItem listItem)
	{
		Kpi result = null;
		string hashKeyForListItem = GetHashKeyForListItem(listItem);
		HttpContext current = HttpContext.Current;
		if (hashKeyForListItem != null && current != null)
		{
			result = current.Items[hashKeyForListItem] as Kpi;
		}
		return result;
	}

	private static void CacheKpi(Kpi kpi)
	{
		string hashKeyForListItem = GetHashKeyForListItem(kpi.ListItem);
		HttpContext current = HttpContext.Current;
		if (hashKeyForListItem != null && current != null)
		{
			current.Items[hashKeyForListItem] = kpi;
		}
	}
}
