using System;
using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class PortfolioStrategyPagePropertyGroup : IPropertyGroup
{
	private Guid viewUid;

	private DataSet viewReportsDataSet;

	[PWAProperty(PersistenceType.IfChanged)]
	public bool IsSidebarHidden { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public Guid ViewUid
	{
		get
		{
			return viewUid;
		}
		set
		{
			if (viewReportsDataSet != null && viewReportsDataSet.Tables != null && viewReportsDataSet.Tables.Count > 0)
			{
				IsViewAvailable = viewReportsDataSet.Tables[0].Rows.Count > 0;
				bool flag = false;
				bool flag2 = false;
				string viewName = null;
				foreach (DataRow row in viewReportsDataSet.Tables[0].Rows)
				{
					if ((Guid)row["WVIEW_UID"] == value)
					{
						viewUid = value;
						ViewName = (string)row["WVIEW_NAME"];
						flag = true;
						break;
					}
					if ((Guid)row["WVIEW_UID"] == ViewConstants.PortfolioAnalysesSummaryViewUid)
					{
						flag2 = true;
						viewName = (string)row["WVIEW_NAME"];
					}
				}
				if (!flag && IsViewAvailable)
				{
					if (flag2)
					{
						viewUid = ViewConstants.PortfolioAnalysesSummaryViewUid;
						ViewName = viewName;
					}
					else
					{
						viewUid = (Guid)viewReportsDataSet.Tables[0].Rows[0]["WVIEW_UID"];
						ViewName = (string)viewReportsDataSet.Tables[0].Rows[0]["WVIEW_NAME"];
					}
				}
			}
			else
			{
				viewUid = Guid.Empty;
				IsViewAvailable = false;
				ViewName = null;
			}
		}
	}

	[PWAProperty(PersistenceType.Never)]
	public string ViewName { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string ViewXml { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool IsViewAvailable { get; set; }

	public PortfolioStrategyPagePropertyGroup()
	{
		viewReportsDataSet = PJContext.Current.PSI.PWAWebService.ViewGetViewReportsByType(ViewConstants.ViewType.ANALYSIS, Guid.Empty);
		ViewXml = ViewsUtility.GetXmlForRibbon(viewReportsDataSet, ViewConstants.ViewType.ANALYSIS);
		ViewUid = ViewConstants.PortfolioAnalysesSummaryViewUid;
	}
}
