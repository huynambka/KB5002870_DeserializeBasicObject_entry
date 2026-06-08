using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Holds;

internal class HoldReportsWriter : IDisposable
{
	internal class HoldReportEntry
	{
		public SPListItem HoldItem;

		public IPushReportData Report;

		public bool PendingRelease;

		public int FailureCount;
	}

	private SPSite m_site;

	private Dictionary<string, HoldReportEntry> m_htHoldReport;

	private string[] m_formatedReportRow = new string[2];

	private static Guid s_guidUseSPResourcePath = new Guid("{051CD03B-242F-496B-9337-CCCF57461261}");

	public HoldReportsWriter(SPSite site)
	{
		m_htHoldReport = new Dictionary<string, HoldReportEntry>();
		m_site = site;
	}

	public void Dispose()
	{
		Dictionary<string, HoldReportEntry>.Enumerator enumerator = m_htHoldReport.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.Report != null)
			{
				enumerator.Current.Value.Report.Dispose();
			}
		}
	}

	public void Initialize(Dictionary<string, SPList> holdsLists)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		Dictionary<string, SPList>.Enumerator enumerator = holdsLists.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPListItemCollection items = enumerator.Current.Value.Items;
			IEnumerator enumerator2 = ((SPBaseCollection)items).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				SPListItem val = (SPListItem)enumerator2.Current;
				HoldReportEntry holdReportEntry = new HoldReportEntry();
				holdReportEntry.HoldItem = val;
				holdReportEntry.Report = null;
				holdReportEntry.PendingRelease = (string)((SPItem)val)[Hold.HoldsListColumn_HoldStatusInternal] == Utility.GetWebLangResourceString(val.Web, PolicyResourceManager.Ids.HoldIsPendingRelease);
				holdReportEntry.FailureCount = 0;
				m_htHoldReport.Add(Hold.GetHoldSpecificUrl(m_site, val), holdReportEntry);
			}
		}
	}

	public void WriteReportsAndProcessMissingHolds(SPFieldMultiChoiceValue holdsForItem, SPListItem item, bool removeMissingHolds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
		bool flag = false;
		List<SPListItem> list = new List<SPListItem>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < holdsForItem.Count; i++)
		{
			string text = holdsForItem[i];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentNullException("holdsForItem");
			}
			if (m_htHoldReport.ContainsKey(text))
			{
				if (!m_htHoldReport[text].PendingRelease)
				{
					HoldReportEntry holdReportEntry = m_htHoldReport[text];
					IPushReportData pushReportData = holdReportEntry.Report;
					if (pushReportData == null)
					{
						if (holdReportEntry.HoldItem == null)
						{
							throw new ArgumentException("m_htHoldReport");
						}
						pushReportData = (holdReportEntry.Report = CreateNewReport(holdReportEntry.HoldItem));
						m_htHoldReport[text] = holdReportEntry;
						ULS.SendTraceTag(1647930998u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "New hold report entry created for {0}.", text);
					}
					CreateFormattedRow(SPUrlUtility.CombineUrl(item.Web.Url, item.Path.DecodedUrl), item.Title);
					pushReportData.WriteNextRow(m_formatedReportRow);
					val.Add(text);
				}
				else if (removeMissingHolds)
				{
					flag = true;
					SPListItem holdItem = m_htHoldReport[text].HoldItem;
					list.Add(holdItem);
					ULS.SendTraceTag(1647930999u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Removing item {0} from hold {1}.", item.Path, holdItem.Path);
					list2.Add(text);
					Hold.WriteHoldAuditLog(item, holdItem, null);
				}
			}
			else if (removeMissingHolds)
			{
				flag = true;
				Hold.WriteHoldAuditLog(item, text);
			}
		}
		if (!flag || !removeMissingHolds || Hold.RemoveHoldProcessHeldItem(item, val, list, bThrow: false))
		{
			return;
		}
		foreach (string item2 in list2)
		{
			m_htHoldReport[item2].FailureCount++;
		}
	}

	private void CreateFormattedRow(string url, string holdTitle)
	{
		m_formatedReportRow[0] = holdTitle;
		m_formatedReportRow[1] = url;
	}

	private IPushReportData CreateNewReport(SPListItem hold)
	{
		ExcelTemplateReport holdReport = Hold.GetHoldReport(m_site);
		return holdReport.GetPushReportData((int reportNumber) => Hold.ReportNameGenerator(m_site, hold, reportNumber), delegate(Stream reportStream, ReportBase reportBasedExcelTemplateReport)
		{
			SaveReport(m_site, hold, reportStream, reportBasedExcelTemplateReport);
		}, () => Hold.GetHoldReportParameters(hold));
	}

	private static void SaveReport(SPSite currentSite, SPListItem hold, Stream reportStream, ReportBase reportBasedExcelTemplateReport)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Invalid comparison between Unknown and I4
		SPFile val = null;
		bool flag = false;
		SPWeb web = hold.Web;
		ExcelTemplateReport excelTemplateReport = (ExcelTemplateReport)reportBasedExcelTemplateReport;
		try
		{
			SPList holdReportsList = Hold.GetHoldReportsList(web);
			val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "HoldReportsWriter.SaveReportKillSwitchId")) ? ContentIterator.GetFileInFolder(holdReportsList.RootFolder, excelTemplateReport.FileName) : ContentIterator.GetFileInFolder(holdReportsList.RootFolder, excelTemplateReport.FileNamePath));
		}
		catch
		{
			try
			{
				SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
				val2.Overwrite = false;
				SPResourcePath val3 = SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathEncode(excelTemplateReport.FileName, true));
				val = Hold.GetHoldReportsList(web).RootFolder.Files.Add(val3, reportStream, val2);
				((SPItem)val.Item)[Hold.HoldsReportListColumn_SiteUrl] = SPHttpUtility.UrlPathEncode(currentSite.Url, true);
				((SPItem)val.Item)[Hold.HoldsReportListColumn_HoldItem] = hold.Title;
				((SPItem)val.Item)[Hold.HoldsReportListColumn_HoldItemUrl] = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, hold.Path.DecodedUrl);
				((SPItem)val.Item).Update();
				flag = true;
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcHoldCantGenerateReport_sss.Send(hold.Title, hold.Web.Url, ex.Message);
			}
		}
		if (flag || val == null)
		{
			return;
		}
		try
		{
			if ((int)val.CheckOutType != 2)
			{
				val.CheckIn("");
			}
			val.CheckOut();
			val.SaveBinary(reportStream);
			val.CheckIn("");
		}
		catch (Exception ex2)
		{
			ULSEvent.eventDlcHoldCantSaveReport_sss.Send(hold.Title, hold.Web.Url, ex2.Message);
		}
	}

	public void EndAllReports()
	{
		Dictionary<string, HoldReportEntry>.Enumerator enumerator = m_htHoldReport.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.Report != null)
			{
				enumerator.Current.Value.Report.EndPushReport();
			}
			if (enumerator.Current.Value.PendingRelease && enumerator.Current.Value.FailureCount == 0)
			{
				SPListItem holdItem = enumerator.Current.Value.HoldItem;
				int iD = ((SPItem)holdItem).ID;
				SPWeb web = holdItem.Web;
				((SPItem)holdItem)[Hold.HoldsListColumn_HoldStatusInternal] = Utility.GetWebLangResourceString(web, PolicyResourceManager.Ids.HoldReadyForDelete);
				holdItem.SystemUpdate();
				holdItem = Hold.GetHold(web, iD);
				((SPItem)holdItem).Delete();
			}
		}
	}
}
