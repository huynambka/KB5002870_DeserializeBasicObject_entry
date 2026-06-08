using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("0434F18C-6164-4162-BC04-F7B2F0D298C2")]
internal class SPDiskQuotaWarningJobDefinition : SPContentDatabaseJobDefinition
{
	protected internal enum DiskWarningForSiteColumns
	{
		FullUrl,
		Id,
		Email,
		Language
	}

	protected internal struct DiskWarningForSite
	{
		public string FullUrl { get; set; }

		public Guid SiteId { get; set; }

		public string EmailAddress { get; set; }

		public int Language { get; set; }
	}

	internal const string DefaultName = "job-diskquota-warning";

	private const string SqlWarningQuotaQuery = "EXEC proc_QMGetDiskWarning @dtLast = @dtLastOut OUTPUT, @dtCur = @dtCurOut OUTPUT";

	private const string SqlSetWarningSitesAsProcessed = "EXEC proc_QMMarkDiskWarning @dtLast, @dtCur";

	public override string DisplayName => SPResource.GetString("TimerJobTitleDiskQuotaWarning");

	public override bool EnableBackup => true;

	public override string Description => SPResource.GetString("DiskQuotaWarningJobDescription");

	public SPDiskQuotaWarningJobDefinition()
	{
	}

	public SPDiskQuotaWarningJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		DateTime lastUpdate;
		DateTime currentDate;
		List<DiskWarningForSite> sitesInWarning = GetSitesInWarning(db, out lastUpdate, out currentDate);
		foreach (Guid item in sitesInWarning.Select((DiskWarningForSite s) => s.SiteId).Distinct())
		{
			SPQuotaEmail.SentWarningQuotaEmail(item);
		}
		MarkSitesAsProcessed(db, lastUpdate, currentDate);
	}

	private List<DiskWarningForSite> GetSitesInWarning(SPContentDatabase db, out DateTime lastUpdate, out DateTime currentDate)
	{
		List<DiskWarningForSite> list = new List<DiskWarningForSite>();
		lastUpdate = DateTime.MinValue;
		currentDate = DateTime.MinValue;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitesInWarning", TaggingUtilities.ReserveTag(17581345u), TaggingUtilities.ReserveTag(17581346u), TaggingUtilities.ReserveTag(17581347u), SPLogType.Diagnostic);
		try
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make("EXEC proc_QMGetDiskWarning @dtLast = @dtLastOut OUTPUT, @dtCur = @dtCurOut OUTPUT");
			sqlCommand.Parameters.Add("@dtLastOut", SqlDbType.Date);
			sqlCommand.Parameters["@dtLastOut"].Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add("@dtCurOut", SqlDbType.Date);
			sqlCommand.Parameters["@dtCurOut"].Direction = ParameterDirection.Output;
			using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					object[] array = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array);
					list.Add(new DiskWarningForSite
					{
						FullUrl = (string)array[0],
						SiteId = (Guid)array[1],
						EmailAddress = (string)array[2],
						Language = (int)array[3]
					});
				}
				sqlDataReader.Close();
			}
			lastUpdate = (DateTime)sqlCommand.Parameters["@dtLastOut"].Value;
			currentDate = (DateTime)sqlCommand.Parameters["@dtCurOut"].Value;
		}
		catch (DbException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17581376u), ex);
			ULS.SendTraceTag(17581377u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get sites that are at their quota warning for database: {0}. Error message:{2}", db.Id, ex.Message);
		}
		sPReliabilityMonitor.Success();
		return list;
	}

	private void MarkSitesAsProcessed(SPContentDatabase db, DateTime lastUpdate, DateTime currentDate)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MarkQuotaWarningSitesAsProcessed", TaggingUtilities.ReserveTag(17581378u), TaggingUtilities.ReserveTag(17581379u), TaggingUtilities.ReserveTag(17581380u), SPLogType.Diagnostic);
		try
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make("EXEC proc_QMMarkDiskWarning @dtLast, @dtCur");
			sqlCommand.Parameters.Add("@dtLast", SqlDbType.Date);
			sqlCommand.Parameters["@dtLast"].Value = lastUpdate;
			sqlCommand.Parameters.Add("@dtCur", SqlDbType.Date);
			sqlCommand.Parameters["@dtCur"].Value = currentDate;
			int num = db.SqlSession.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(17581381u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updated {0} sites warning time in database {1}:", num, db.Id);
		}
		catch (DbException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17581382u), ex);
			ULS.SendTraceTag(17581383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot update site last quota warning time for database: {0}. Error message:{2}", db.Id, ex.Message);
		}
		sPReliabilityMonitor.Success();
	}
}
