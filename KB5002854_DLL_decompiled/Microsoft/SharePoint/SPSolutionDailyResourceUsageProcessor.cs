using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSolutionDailyResourceUsageProcessor : SPSolutionResourceUsageLogProcessor
{
	public SPSolutionDailyResourceUsageProcessor(SqlSession session)
		: base(session)
	{
		m_BatchSproc = "proc_ProcessSolutionResourceUsageWindowedData";
		m_DeleteSproc = "proc_TruncateResourceUsageWindowed";
	}

	public override void Execute()
	{
		TruncateDailyResourceUsage();
		ResetSiteWarnings();
	}

	private void ResetSiteWarnings()
	{
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ResetSiteResourceUsageWarnings();
			m_SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894220u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when resetting site collection resource usage warnings in database. Exception data: \n" + ex.ToString());
		}
	}

	protected void TruncateDailyResourceUsage()
	{
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TruncateResourceUsageDaily(base.RetentionDays);
			m_SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894221u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when deleting old resource usage information from database. Exception data: \n" + ex.ToString());
		}
	}
}
