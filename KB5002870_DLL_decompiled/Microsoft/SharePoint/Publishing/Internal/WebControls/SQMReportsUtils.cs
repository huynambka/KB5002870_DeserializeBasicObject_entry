using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class SQMReportsUtils
{
	private enum ReportIds
	{
		SmtCustomReport,
		SmtCheckOutUser,
		SmtMyDrafts,
		SmtMyPendingDocs,
		SmtMyPendingTasks,
		SmtAllDraftDocs,
		SmtAllLiveDocs,
		SmtAllExpireDocs
	}

	private struct ReportMappings
	{
		public ReportIds id;

		public string reportName;

		public ReportMappings(string name, ReportIds id)
		{
			this.id = id;
			reportName = name;
		}
	}

	private static readonly ReportMappings[] mapReports = new ReportMappings[7]
	{
		new ReportMappings("SmtCheckOutUser", ReportIds.SmtCheckOutUser),
		new ReportMappings("SmtMyDrafts", ReportIds.SmtMyDrafts),
		new ReportMappings("SmtMyPendingDocs", ReportIds.SmtMyPendingDocs),
		new ReportMappings("SmtMyPendingTasks", ReportIds.SmtMyPendingTasks),
		new ReportMappings("SmtAllDraftDocs", ReportIds.SmtAllDraftDocs),
		new ReportMappings("SmtAllLiveDocs", ReportIds.SmtAllLiveDocs),
		new ReportMappings("SmtAllExpireDocs", ReportIds.SmtAllExpireDocs)
	};

	internal static void AddSqmStream(string reportId, uint recordsCount)
	{
		uint value = 0u;
		ReportMappings[] array = mapReports;
		for (int i = 0; i < array.Length; i++)
		{
			ReportMappings reportMappings = array[i];
			if (reportId.Equals(reportMappings.reportName))
			{
				value = checked((uint)reportMappings.id);
				break;
			}
		}
		SQM.AddTo2WideStream(SQMDP.DATAID_CMSSMTREPORTSSTREAM, value, recordsCount);
	}
}
