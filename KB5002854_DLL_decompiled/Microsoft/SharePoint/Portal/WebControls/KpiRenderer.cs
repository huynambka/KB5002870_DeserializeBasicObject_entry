using System;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class KpiRenderer
{
	private Kpi kpi;

	private KpiFilterProvider filterProvider;

	private SPListItem mcKpiItem;

	private string mcColumnName;

	private string[] mcMembers;

	public KpiRenderer(Kpi kpi, KpiFilterProvider filterProvider, SPListItem mcKpiItem, string mcColumnName, string[] mcMembers)
	{
		this.kpi = kpi;
		this.filterProvider = filterProvider;
		this.mcKpiItem = mcKpiItem;
		this.mcColumnName = mcColumnName;
		this.mcMembers = mcMembers;
	}

	public void extractKpiInfo(XmlTextWriter xtw)
	{
		checked
		{
			KPIConsts.KPIData[] array;
			bool isPartOfMultiColumnRow;
			if (!string.IsNullOrEmpty(mcColumnName))
			{
				array = new KPIConsts.KPIData[mcMembers.Length + 1];
				isPartOfMultiColumnRow = true;
			}
			else
			{
				array = new KPIConsts.KPIData[1];
				isPartOfMultiColumnRow = false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					if (i == 0 || mcMembers == null || mcMembers.Length == 0)
					{
						array[i] = getKpiData(kpi, null, isPartOfMultiColumnRow: false);
					}
					else
					{
						array[i] = getKpiData(kpi, mcMembers[i - 1], isPartOfMultiColumnRow);
					}
				}
				catch (FormatException ex)
				{
					ULS.SendExceptionTag(930115944u, ULSCat.msoulscat_SPS_BusinessData, ex, "Format error occurred in retrieving kpi data, number format is not correct.  list: {0}  item: {1}.", kpi.ListItem.ParentList.DefaultViewUrl, kpi.ListItem.Name);
					outputErrorMessage(StringResourceManager.GetString((LocStringId)6016), xtw);
					return;
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(909342312u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Error occurred in retrieving kpi data.  list: {0}  item: {1}.", kpi.ListItem.ParentList.DefaultViewUrl, kpi.ListItem.Name);
					outputError(ex2, xtw);
					return;
				}
				catch (SPQueryThrottledException)
				{
					ULS.SendTraceTag(1630760312u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Throttling Error occurred in retrieving kpi data.  list: {0}  item: {1}.", kpi.ListItem.ParentList.DefaultViewUrl, kpi.ListItem.Name);
					outputErrorMessage(StringResourceManager.GetString((LocStringId)6018), xtw);
					return;
				}
				catch (Exception ex4)
				{
					ULS.SendExceptionTag(930115945u, ULSCat.msoulscat_SPS_BusinessData, ex4, "Generic error occurred in retrieving kpi data.  list: {0}  item: {1}.", kpi.ListItem.ParentList.DefaultViewUrl, kpi.ListItem.Name);
					outputErrorMessage(StringResourceManager.GetString((LocStringId)6017), xtw);
					return;
				}
			}
			xtw.WriteStartElement("KpiDatas");
			xtw.WriteStartElement("Problem");
			bool flag = false;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].StatusIcon <= 0.0 && array[j].StatusIcon != double.MinValue)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				xtw.WriteString("Yes");
			}
			else
			{
				xtw.WriteString("No");
			}
			xtw.WriteEndElement();
			xtw.WriteStartElement("Filtered");
			if (array[0].Filtered)
			{
				xtw.WriteString("Yes");
			}
			else
			{
				xtw.WriteString("No");
			}
			xtw.WriteEndElement();
			for (int k = 0; k < array.Length; k++)
			{
				xtw.WriteStartElement("KpiData");
				xtw.WriteStartElement("Goal");
				xtw.WriteString(SPHttpUtility.NoEncode(array[k].FormattedGoal));
				xtw.WriteEndElement();
				xtw.WriteStartElement("Value");
				xtw.WriteString(SPHttpUtility.NoEncode(array[k].FormattedValue));
				xtw.WriteEndElement();
				xtw.WriteStartElement("Image");
				xtw.WriteString(array[k].StatusIcon.ToString(CultureInfo.InvariantCulture));
				xtw.WriteEndElement();
				xtw.WriteStartElement("TrendImage");
				xtw.WriteString(array[k].TrendIcon.ToString(CultureInfo.InvariantCulture));
				xtw.WriteEndElement();
				xtw.WriteEndElement();
			}
			if (array[0].ChildKpis != null && array[0].ChildKpis.Length > 0)
			{
				xtw.WriteStartElement("ChildKpis");
				renderChildKpis(xtw, array, 1);
				xtw.WriteEndElement();
			}
			xtw.WriteEndElement();
		}
	}

	private KPIConsts.KPIData getKpiData(Kpi currentKpi, string member, bool isPartOfMultiColumnRow)
	{
		KPIConsts.KPIData kPIData = null;
		if (isPartOfMultiColumnRow && !matchMultiColumnMember(kpi))
		{
			return new KPIConsts.KPIData();
		}
		if (currentKpi == null)
		{
			return new KPIConsts.KPIData();
		}
		return isPartOfMultiColumnRow ? currentKpi.CalculateKpiData(filterProvider, mcColumnName, member) : currentKpi.GetKpiData(filterProvider, null, null);
	}

	private void renderChildKpis(XmlTextWriter xtw, KPIConsts.KPIData[] kpiDatas, int depth)
	{
		if (kpiDatas[0].ChildKpis == null || kpiDatas[0].ChildKpis.Length == 0)
		{
			return;
		}
		checked
		{
			for (int i = 0; i < kpiDatas[0].ChildKpis.Length; i++)
			{
				xtw.WriteStartElement("Kpi");
				xtw.WriteStartElement("Problem");
				bool flag = false;
				for (int j = 0; j < kpiDatas.Length; j++)
				{
					if (kpiDatas[j] != null && kpiDatas[j].ChildKpis != null && kpiDatas[j].ChildKpis[i] != null && kpiDatas[j].ChildKpis[i].StatusIcon <= 0.0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					xtw.WriteString("Yes");
				}
				else
				{
					xtw.WriteString("No");
				}
				xtw.WriteEndElement();
				xtw.WriteStartElement("Title");
				xtw.WriteString(SPHttpUtility.NoEncode(kpiDatas[0].ChildKpis[i].Name));
				xtw.WriteEndElement();
				for (int k = 0; k < kpiDatas.Length && kpiDatas[k] != null && kpiDatas[k].ChildKpis != null && kpiDatas[k].ChildKpis[i] != null; k++)
				{
					xtw.WriteStartElement("KpiData");
					xtw.WriteStartElement("Goal");
					xtw.WriteString(SPHttpUtility.NoEncode(kpiDatas[k].ChildKpis[i].FormattedGoal));
					xtw.WriteEndElement();
					xtw.WriteStartElement("Value");
					xtw.WriteString(SPHttpUtility.NoEncode(kpiDatas[k].ChildKpis[i].FormattedValue));
					xtw.WriteEndElement();
					xtw.WriteStartElement("Image");
					xtw.WriteString(kpiDatas[k].ChildKpis[i].StatusIcon.ToString(CultureInfo.InvariantCulture));
					xtw.WriteEndElement();
					xtw.WriteStartElement("TrendImage");
					xtw.WriteString(kpiDatas[k].ChildKpis[i].TrendIcon.ToString(CultureInfo.InvariantCulture));
					xtw.WriteEndElement();
					xtw.WriteEndElement();
				}
				if (kpiDatas[0].ChildKpis[i].ChildKpis != null && kpiDatas[0].ChildKpis[i].ChildKpis.Length > 0)
				{
					xtw.WriteStartElement("ChildKpis");
					KPIConsts.KPIData[] array = new KPIConsts.KPIData[kpiDatas.Length];
					for (int l = 0; l < array.Length && kpiDatas[l] != null && kpiDatas[l].ChildKpis != null && kpiDatas[l].ChildKpis[i] != null; l++)
					{
						array[l] = kpiDatas[l].ChildKpis[i];
					}
					renderChildKpis(xtw, array, depth + 1);
					xtw.WriteEndElement();
				}
				xtw.WriteEndElement();
			}
		}
	}

	private static void outputError(Exception ex, XmlTextWriter xtw)
	{
		string message = ex.Message;
		Exception innerException = ex.InnerException;
		SecureStoreCredentialsNotFoundException ex2 = (SecureStoreCredentialsNotFoundException)(object)((innerException is SecureStoreCredentialsNotFoundException) ? innerException : null);
		if (ex2 != null && ex2.CredentialManagementUrl != null)
		{
			message = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2410), new object[1] { ex2.CredentialManagementUrl }));
		}
		outputErrorMessage(message, xtw);
	}

	private static void outputErrorMessage(string message, XmlTextWriter xtw)
	{
		xtw.WriteStartElement("KpiDatas");
		xtw.WriteStartElement("Error");
		xtw.WriteString(message);
		xtw.WriteEndElement();
		xtw.WriteEndElement();
		xtw.Flush();
	}

	private bool matchMultiColumnMember(Kpi compareKpi)
	{
		return string.Compare(KPIHelper.GetUrlFromProperty(compareKpi.ListItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")), KPIHelper.GetUrlFromProperty(mcKpiItem, new Guid("A9EA6E2D-BC5C-4ccc-BAD8-8DDFE519710F")), StringComparison.OrdinalIgnoreCase) == 0;
	}
}
