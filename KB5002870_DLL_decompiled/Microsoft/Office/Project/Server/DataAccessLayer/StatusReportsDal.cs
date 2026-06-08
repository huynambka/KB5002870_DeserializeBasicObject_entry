using System;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class StatusReportsDal : StatusReportsDalBase
{
	private static TableInfo[] srTableInfo = new TableInfo[6]
	{
		new TableInfo("Reports", "MSP_SR_REPORTS", new string[6] { "SR_UID", "SR_MGR_RES_UID", "SR_NAME", "SR_IS_ENABLED", "SR_IS_UNREQUESTED", "SR_FORMAT" }, new string[1] { "SR_UID" }, hasShadowTable: false, hasTimestamps: true),
		new TableInfo("Frequencies", "MSP_SR_FREQUENCIES", new string[10] { "SR_UID", "SR_START_DATE", "SR_FREQ", "SR_FREQPAR1", "SR_FREQPAR2", "SR_FREQPAR3", "SR_FREQPAR4", "SR_FREQPAR5", "SR_FREQPAR6", "SR_FREQPAR_DATE" }, new string[2] { "SR_UID", "SR_START_DATE" }, hasShadowTable: false, hasTimestamps: true),
		new TableInfo("Requests", "MSP_SR_REQUESTS", new string[5] { "SR_UID", "SR_REQ_RECEIVER_RES_UID", "SR_REQ_DUE_DATE", "SR_REQ_IS_NEW_REQUEST", "SR_REQ_IS_ENABLED" }, new string[2] { "SR_UID", "SR_REQ_RECEIVER_RES_UID" }, hasShadowTable: false, hasTimestamps: true),
		new TableInfo("Responses", "MSP_SR_RESPONSES", new string[11]
		{
			"SR_RESP_UID", "SR_UID", "RES_UID", "SR_RESP_PERIOD_START_DATE", "SR_RESP_PERIOD_FINISH_DATE", "SR_RESP_SUBMIT_STATUS", "SR_RESP_SUBMIT_DATE", "SR_RESP_SENT_UID", "SR_RESP_NUM_SECTIONS", "SR_RESP_IS_MATCHING",
			"SR_RESP_IS_NEW_RESPONSE"
		}, new string[1] { "SR_RESP_UID" }, hasShadowTable: false, hasTimestamps: true),
		new TableInfo("Distribution", "MSP_SR_DISTRIBUTION", new string[2] { "SR_DISTR_RECIP_RES_UID", "SR_RESP_UID" }, new string[2] { "SR_DISTR_RECIP_RES_UID", "SR_RESP_UID" }, hasShadowTable: false, hasTimestamps: true),
		new TableInfo("Sections", "MSP_SR_SECTIONS", new string[6] { "SR_SECTION_UID", "SR_RESP_UID", "SR_SECTION_TEXT", "SR_SECTION_INDEX", "SR_SECTION_NAME", "SR_SECTION_DESC" }, new string[1] { "SR_SECTION_UID" }, hasShadowTable: false, hasTimestamps: true)
	};

	internal StatusReportsDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void UpdateStatusReportsDataSetToDatabase(StatusReportsDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(srTableInfo, ds);
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
		_dal.CommitTransaction();
	}
}
