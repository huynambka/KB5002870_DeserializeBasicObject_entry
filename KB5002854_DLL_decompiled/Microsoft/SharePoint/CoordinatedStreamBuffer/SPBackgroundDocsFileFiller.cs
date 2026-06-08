using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPBackgroundDocsFileFiller : SPBackgroundSqlFileFiller
{
	private Guid? m_parentId;

	private Guid m_siteId;

	private Guid m_docId;

	private SPFileLevel? m_level;

	private byte m_partition;

	private long m_bsn;

	internal SPBackgroundDocsFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int chunkSize, SqlSession session, SPCoordinatedStreamBuffer csb, Guid siteId, Guid? parentId, Guid docId, SPFileLevel? level, byte partition, long bsn)
		: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundDocsFileFiller(Partition={0},BSN={1})", new object[2] { partition, bsn }), parentScope, fillerMgr, diagState, chunkSize, session, csb)
	{
		m_siteId = siteId;
		m_parentId = parentId;
		m_docId = docId;
		m_level = level;
		m_partition = partition;
		m_bsn = bsn;
	}

	protected override SPSqlCommand GetCommand(SPInterval i)
	{
		return SPStoredProceduresContent.proc_ReadStream(m_siteId, m_parentId, m_docId, (byte?)((!m_level.HasValue) ? ((ValueType)(byte?)null) : ((ValueType)m_level)), m_partition, m_bsn, (int)i.OffsetLeft + 1, (int)i.Count);
	}

	protected override void RecordAdditionalInformationForException(Exception e)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("siteId", m_siteId);
			dictionary.Add("parentId", m_parentId);
			dictionary.Add("docId", m_docId);
			dictionary.Add("level", m_level);
			dictionary.Add("partition", m_partition);
			dictionary.Add("bsn", m_bsn);
			dictionary.Add("ExceptionType", e.GetType().FullName);
			dictionary.Add("ExceptionMessage", e.Message);
			SPReliabilityMonitorBase.WriteFailureTag(7946513u, "FailedSQLReadBlob", null, Guid.Empty, SPLogType.Diagnostic, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7946514u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", ex);
		}
	}
}
