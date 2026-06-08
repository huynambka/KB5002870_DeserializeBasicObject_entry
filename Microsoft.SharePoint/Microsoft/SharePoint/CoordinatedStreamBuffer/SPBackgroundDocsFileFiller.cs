using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A88 RID: 6792
	internal class SPBackgroundDocsFileFiller : SPBackgroundSqlFileFiller
	{
		// Token: 0x06010FA3 RID: 69539 RVA: 0x00693234 File Offset: 0x00691434
		internal SPBackgroundDocsFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int chunkSize, SqlSession session, SPCoordinatedStreamBuffer csb, Guid siteId, Guid? parentId, Guid docId, SPFileLevel? level, byte partition, long bsn)
			: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundDocsFileFiller(Partition={0},BSN={1})", new object[] { partition, bsn }), parentScope, fillerMgr, diagState, chunkSize, session, csb)
		{
			this.m_siteId = siteId;
			this.m_parentId = parentId;
			this.m_docId = docId;
			this.m_level = level;
			this.m_partition = partition;
			this.m_bsn = bsn;
		}

		// Token: 0x06010FA4 RID: 69540 RVA: 0x006932AC File Offset: 0x006914AC
		protected override SPSqlCommand GetCommand(SPInterval i)
		{
			Guid? guid = new Guid?(this.m_siteId);
			Guid? parentId = this.m_parentId;
			Guid? guid2 = new Guid?(this.m_docId);
			byte? b;
			if (this.m_level != null)
			{
				SPFileLevel? level = this.m_level;
				b = ((level != null) ? new byte?((byte)level.GetValueOrDefault()) : null);
			}
			else
			{
				b = null;
			}
			return SPStoredProceduresContent.proc_ReadStream(guid, parentId, guid2, b, new byte?(this.m_partition), new long?(this.m_bsn), new int?((int)i.OffsetLeft + 1), new int?((int)i.Count));
		}

		// Token: 0x06010FA5 RID: 69541 RVA: 0x0069334C File Offset: 0x0069154C
		protected override void RecordAdditionalInformationForException(Exception e)
		{
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("siteId", this.m_siteId);
				dictionary.Add("parentId", this.m_parentId);
				dictionary.Add("docId", this.m_docId);
				dictionary.Add("level", this.m_level);
				dictionary.Add("partition", this.m_partition);
				dictionary.Add("bsn", this.m_bsn);
				dictionary.Add("ExceptionType", e.GetType().FullName);
				dictionary.Add("ExceptionMessage", e.Message);
				SPReliabilityMonitorBase.WriteFailureTag(7946513U, "FailedSQLReadBlob", null, Guid.Empty, SPLogType.Diagnostic, dictionary, null, null, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7946514U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", new object[] { ex });
			}
		}

		// Token: 0x0400AE33 RID: 44595
		private Guid? m_parentId;

		// Token: 0x0400AE34 RID: 44596
		private Guid m_siteId;

		// Token: 0x0400AE35 RID: 44597
		private Guid m_docId;

		// Token: 0x0400AE36 RID: 44598
		private SPFileLevel? m_level;

		// Token: 0x0400AE37 RID: 44599
		private byte m_partition;

		// Token: 0x0400AE38 RID: 44600
		private long m_bsn;
	}
}
