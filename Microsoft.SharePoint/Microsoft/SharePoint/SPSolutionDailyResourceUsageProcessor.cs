using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001234 RID: 4660
	internal class SPSolutionDailyResourceUsageProcessor : SPSolutionResourceUsageLogProcessor
	{
		// Token: 0x0600B8A0 RID: 47264 RVA: 0x004AED3C File Offset: 0x004ACF3C
		public SPSolutionDailyResourceUsageProcessor(SqlSession session)
			: base(session)
		{
			this.m_BatchSproc = "proc_ProcessSolutionResourceUsageWindowedData";
			this.m_DeleteSproc = "proc_TruncateResourceUsageWindowed";
		}

		// Token: 0x0600B8A1 RID: 47265 RVA: 0x004AED5B File Offset: 0x004ACF5B
		public override void Execute()
		{
			this.TruncateDailyResourceUsage();
			this.ResetSiteWarnings();
		}

		// Token: 0x0600B8A2 RID: 47266 RVA: 0x004AED6C File Offset: 0x004ACF6C
		private void ResetSiteWarnings()
		{
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ResetSiteResourceUsageWarnings())
				{
					this.m_SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894220U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when resetting site collection resource usage warnings in database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B8A3 RID: 47267 RVA: 0x004AEDF0 File Offset: 0x004ACFF0
		protected void TruncateDailyResourceUsage()
		{
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TruncateResourceUsageDaily(new int?(base.RetentionDays)))
				{
					this.m_SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894221U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when deleting old resource usage information from database. Exception data: \n" + ex.ToString() });
			}
		}
	}
}
