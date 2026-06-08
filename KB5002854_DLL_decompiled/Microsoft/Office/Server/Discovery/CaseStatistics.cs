using System;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal class CaseStatistics
{
	private SPWeb m_caseWeb;

	private int[] m_sourceStatuses;

	private int[] m_exportStatuses;

	private bool sourceInitialized;

	private bool exportInitialized;

	internal CaseStatistics(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_caseWeb = web;
		sourceInitialized = false;
		exportInitialized = false;
	}

	internal int GetSourceStatusCount(DiscoveryStatus status)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		EnsureInitializedSources();
		return m_sourceStatuses[status];
	}

	internal void IncrementSourceStatusCount(DiscoveryStatus status)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EnsureInitializedSources();
		m_sourceStatuses[status]++;
	}

	internal void DecrementSourceStatusCount(DiscoveryStatus status)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EnsureInitializedSources();
		m_sourceStatuses[status]--;
	}

	internal int GetExportStatusCount(ExportStatus status)
	{
		EnsureInitializedExport();
		return m_exportStatuses[(int)status];
	}

	internal void IncrementExportStatusCount(ExportStatus status)
	{
		EnsureInitializedExport();
		m_exportStatuses[(int)status] = m_exportStatuses[(int)status] + 1;
	}

	internal void DecrementExportStatusCount(ExportStatus status)
	{
		EnsureInitializedExport();
		m_exportStatuses[(int)status] = m_exportStatuses[(int)status] - 1;
	}

	private void EnsureInitializedSources()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		if (sourceInitialized)
		{
			return;
		}
		int length = Enum.GetValues(typeof(DiscoveryStatus)).Length;
		m_sourceStatuses = new int[length];
		try
		{
			SPList list = EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoverySourcesList);
			SPQuery val = new SPQuery();
			val.ViewFields = $"<FieldRef ID=\"{DlcFieldIds.EDiscoveryRawStatus}\"/>";
			SPListItemCollection items = list.GetItems(val);
			if (items != null && ((SPBaseCollection)items).Count > 0)
			{
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem val2 = item;
					int num = Convert.ToInt32(val2[DlcFieldIds.EDiscoveryRawStatus]);
					m_sourceStatuses[num]++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584512u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Fail to get statistics data for sources. Exception {0}", ex.ToString());
			InitializeSourcesToZeros();
		}
		sourceInitialized = true;
	}

	private void EnsureInitializedExport()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		if (exportInitialized)
		{
			return;
		}
		int length = Enum.GetValues(typeof(ExportStatus)).Length;
		m_exportStatuses = new int[length];
		try
		{
			SPList list = EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoveryExportsList);
			SPQuery val = new SPQuery();
			val.ViewFields = $"<FieldRef ID=\"{DlcFieldIds.EDiscoveryRawStatus}\"/>";
			SPListItemCollection items = list.GetItems(val);
			if (items != null && ((SPBaseCollection)items).Count > 0)
			{
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem val2 = item;
					int num = Convert.ToInt32(val2[DlcFieldIds.EDiscoveryRawStatus]);
					m_exportStatuses[num]++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17584513u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Fail to get statistics data for export. Exception {0}", ex.ToString());
			InitializeExportsToZeros();
		}
		exportInitialized = true;
	}

	private void InitializeSourcesToZeros()
	{
		for (int i = 0; i < m_sourceStatuses.Length; i++)
		{
			m_sourceStatuses[i] = 0;
		}
	}

	private void InitializeExportsToZeros()
	{
		for (int i = 0; i < m_exportStatuses.Length; i++)
		{
			m_exportStatuses[i] = 0;
		}
	}
}
