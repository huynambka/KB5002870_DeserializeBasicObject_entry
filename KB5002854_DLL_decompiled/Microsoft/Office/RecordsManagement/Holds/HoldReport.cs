using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Holds;

internal class HoldReport : IReportDataSource, IDisposable
{
	internal const string s_strReqdParamWeb = "Web";

	internal const string s_strReqdParamHold = "Hold";

	internal const string s_strReqdParamHeldItems = "HeldItems";

	internal const int cColumns = 2;

	internal const int iColumnTitle = 0;

	internal const int iColumnUrl = 1;

	private SPWeb m_web;

	private SPListItem m_hold;

	private List<KeyValuePair<string, string>> m_heldItems;

	private int m_iRowData;

	private string[] m_rgstrColData = new string[2];

	public bool HasMoreData
	{
		get
		{
			if (m_heldItems != null)
			{
				return m_iRowData < m_heldItems.Count;
			}
			return false;
		}
	}

	public void Dispose()
	{
	}

	public void StartQuery(SPSite site, Hashtable query)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		ref SPWeb web = ref m_web;
		object obj = query["Web"];
		web = (SPWeb)((obj is SPWeb) ? obj : null);
		ref SPListItem hold = ref m_hold;
		object obj2 = query["Hold"];
		hold = (SPListItem)((obj2 is SPListItem) ? obj2 : null);
		m_heldItems = query["HeldItems"] as List<KeyValuePair<string, string>>;
		if (m_web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!Hold.IsHoldEnabled(m_web))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_Err_NoData));
		}
		if (m_hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		if (m_heldItems == null)
		{
			throw new ArgumentNullException("heldItems");
		}
	}

	public void StartReport(Hashtable parameters)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPFieldLookupValue val = new SPFieldLookupValue((string)((SPItem)m_hold)[Hold.HoldsListColumn_ManagedBy]);
		parameters["HoldName"] = m_hold.Title;
		parameters["HoldDesc"] = (string)((SPItem)m_hold)[Hold.HoldsListColumn_Description];
		parameters["HoldManager"] = val.LookupValue;
		parameters["HoldDiscoveryQueries"] = (string)((SPItem)m_hold)[Hold.HoldsListColumn_HoldSearchQueries];
		parameters["RptDate"] = ReportBase.StrPrettyPrint(DateTime.UtcNow);
	}

	public string[] GetNextDataRow()
	{
		if (m_heldItems != null && m_iRowData < m_heldItems.Count)
		{
			m_rgstrColData[0] = m_heldItems[m_iRowData].Key;
			m_rgstrColData[1] = m_heldItems[m_iRowData].Value;
			m_iRowData++;
		}
		else if (m_heldItems != null && m_heldItems.Count == 0)
		{
			m_heldItems = null;
		}
		else
		{
			m_rgstrColData = null;
		}
		return m_rgstrColData;
	}
}
