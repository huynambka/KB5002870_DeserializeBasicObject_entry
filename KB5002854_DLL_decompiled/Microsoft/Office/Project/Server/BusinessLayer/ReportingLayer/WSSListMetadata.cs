using System;
using System.Collections;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class WSSListMetadata
{
	private IPlatformContext m_context;

	private ReportingWssDal m_reportingWssDal;

	private ArrayList m_wssFieldMetadataArray;

	private SPWeb m_web;

	private SPList m_list;

	private int m_listType;

	private string m_strLastQueryChangeToken;

	private string m_strRDBTableName;

	private string m_strFieldUniqueIDColumnName;

	private string m_strFieldIDColumnName;

	internal int ListType => m_listType;

	internal string RDBTableName => m_strRDBTableName;

	internal string FieldUniqueIDColumnName => m_strFieldUniqueIDColumnName;

	internal string FieldIDColumnName => m_strFieldIDColumnName;

	internal ArrayList Fields => m_wssFieldMetadataArray;

	internal WSSListMetadata(IPlatformContext context, int listType, string strLastQueryChangeToken, string strRDBTableName, string strFieldUniqueIDColumnName, string strFieldIDColumnName, ReportingWSSFieldMetadataDataSet wssFieldMetadataData)
	{
		m_context = context;
		m_reportingWssDal = m_context.Dal.Reporting.ReportingWss;
		m_listType = listType;
		m_web = null;
		m_list = null;
		m_strLastQueryChangeToken = strLastQueryChangeToken;
		m_strRDBTableName = strRDBTableName;
		m_strFieldUniqueIDColumnName = strFieldUniqueIDColumnName;
		m_strFieldIDColumnName = strFieldIDColumnName;
		m_wssFieldMetadataArray = new ArrayList();
		for (int i = 0; i < wssFieldMetadataData.WSSFieldMetadata.Count; i++)
		{
			ReportingWSSFieldMetadataDataSet.WSSFieldMetadataRow fieldRow = wssFieldMetadataData.WSSFieldMetadata[i];
			m_wssFieldMetadataArray.Add(new WSSFieldMetadata(listType, fieldRow));
		}
	}

	internal SPList GetList(SPWeb spweb)
	{
		if (m_web == spweb)
		{
			return m_list;
		}
		SPList val = (SPList)(ListType switch
		{
			1100 => GetIRDList(spweb, "Lists/Issues"), 
			1101 => GetIRDList(spweb, "Lists/Risks"), 
			1104 => GetIRDList(spweb, "Lists/Deliverables"), 
			_ => GetOtherList(spweb), 
		});
		m_context.Error.SendTraceTag(2450048u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format("[RDS] Syncing List[DefaultViewUrl={1}] for ListType={0}.", ListType, (val == null) ? string.Empty : val.DefaultViewUrl));
		m_web = spweb;
		m_list = val;
		return val;
	}

	private SPList GetIRDList(SPWeb spweb, string listUrl)
	{
		try
		{
			return spweb.GetList($"{spweb.Url}/{listUrl}");
		}
		catch
		{
			return null;
		}
	}

	private SPList GetOtherList(SPWeb spweb)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		SPList result = null;
		foreach (SPList item in (SPBaseCollection)spweb.Lists)
		{
			SPList val = item;
			if ((int)val.BaseTemplate == ListType)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	internal SPChangeToken GetLastQueryChangeToken()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		if (m_strLastQueryChangeToken == null)
		{
			return null;
		}
		try
		{
			return new SPChangeToken(m_strLastQueryChangeToken);
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(1635086433u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.WSSCannotCreateSPChangeToken, ULSTraceLevel.High, m_strLastQueryChangeToken, ListType, ex);
			return null;
		}
	}

	internal void ValidateWssListMetadata(Guid siteId, Guid projectUid, SPList splist, WssSyncError wssSyncError)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)splist.BaseTemplate;
		m_reportingWssDal.ValidateRDBWSSTable(RDBTableName, Fields, num, wssSyncError);
		for (int i = 0; i < m_wssFieldMetadataArray.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)m_wssFieldMetadataArray[i];
			try
			{
				SPField fieldByInternalName = splist.Fields.GetFieldByInternalName(wSSFieldMetadata.SPInternalName);
				wSSFieldMetadata.IsPresentOnSPList = true;
				if (wSSFieldMetadata.SPType != fieldByInternalName.Type)
				{
					wssSyncError.SetFatalLevel(num);
					throw new ReportException("The field: '" + wSSFieldMetadata.SPInternalName + "' on the list for project '" + projectUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' should have type " + ((object)wSSFieldMetadata.SPType).ToString() + ". It was found having a different type (" + ((object)fieldByInternalName.Type).ToString() + ") ");
				}
			}
			catch (ArgumentException)
			{
				if (wSSFieldMetadata.IsOptional)
				{
					m_context.Error.SendTraceTag(1635086434u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] Prepare the transfer of SP list {0} for project '{1}'. Optional field {2} was missing from the SP list and was ignored.", num, projectUid, wSSFieldMetadata.SPInternalName);
					continue;
				}
				wssSyncError.SetFatalLevel(num);
				throw new ReportException($"Failed to prepare the transfer of SP list {num} for project '{projectUid.ToString(string.Empty, CultureInfo.InvariantCulture)}'. The field {wSSFieldMetadata.SPInternalName} was missing from the SP list and was ignored.");
			}
		}
	}
}
