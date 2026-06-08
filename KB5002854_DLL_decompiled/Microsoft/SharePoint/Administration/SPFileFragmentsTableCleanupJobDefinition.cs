using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("9B0E9993-D086-4ce2-ABA9-B634E78A9E31")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPFileFragmentsTableCleanupJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-filefragments-cleanup";

	public override string DisplayName => SPResource.GetString("TimerJobTitleCellStorageDataCleanup");

	public override string Description => SPResource.GetString("SPCellStorageDataCleanupJobDescription");

	public override bool EnableBackup => true;

	public SPFileFragmentsTableCleanupJobDefinition()
	{
	}

	public SPFileFragmentsTableCleanupJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
		{
			return;
		}
		DateTime? dateTime = null;
		for (int i = 0; i < base.FetchLimit; i++)
		{
			if (jobState.ShouldStop)
			{
				break;
			}
			bool moreFilesToProcess = true;
			ExecuteProcCleanupExpiredStreams(db, out var lastExpireTime, out moreFilesToProcess);
			if (!moreFilesToProcess)
			{
				break;
			}
			if (lastExpireTime.HasValue)
			{
				ULS.SendTraceTag(8214750u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "SPFileFragmentsTableCleanupJobDefinition : DatabaseId : {0}, Database Name : {1} Last Expire Time (UTC): {2}", db.Id, db.Name ?? "Unknown", lastExpireTime.ToString());
				if (!dateTime.HasValue || dateTime > lastExpireTime.Value)
				{
					dateTime = lastExpireTime.Value;
				}
			}
		}
		ULS.SendTraceTag(8214751u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SPFileFragmentsTableCleanupJobDefinition : DatabaseId : {0}, Database Name : {1} Oldest Expire Time (UTC): {2}", db.Id, db.Name ?? "Unknown", dateTime.HasValue ? dateTime.Value.ToString(CultureInfo.InvariantCulture) : "None");
		if (dateTime.HasValue)
		{
			int days = (DateTime.UtcNow - dateTime.Value).Days;
			int fileFragmentsCleanupJobDelayThreshold = GetFileFragmentsCleanupJobDelayThreshold(db.WebApplication);
			if (days > fileFragmentsCleanupJobDelayThreshold)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPFileFragmentsTableCleanupJobDefinition : Oldest unexpired streams are too old. This database needs attention. DatabaseId : {0}, Database Name : {1} Oldest Expire Time (UTC): {2}  Difference in Days : {3} Threshold : {4}", db.Id, db.Name ?? "Unknown", dateTime.Value.ToString(CultureInfo.InvariantCulture), days, fileFragmentsCleanupJobDelayThreshold);
				ULS.SendTraceTag(8693599u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, output);
			}
		}
	}

	private static int GetFileFragmentsCleanupJobDelayThreshold(SPWebApplication wa)
	{
		if (!SPUtility.GetPropertyValueFromWebApplicationPropertyBag<int>(wa, "FileFragmentsCleanupJobDelayThreshold", out var propertyValue))
		{
			return 2;
		}
		return propertyValue;
	}

	private static void ExecuteProcCleanupExpiredStreams(SPContentDatabase db, out DateTime? lastExpireTime, out bool moreFilesToProcess)
	{
		SqlParameter LastExpireTime = null;
		lastExpireTime = null;
		moreFilesToProcess = true;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CleanupExpiredStreams(DateTime.UtcNow, 1L, true, out LastExpireTime);
		SqlSession sqlSession = db.SqlSession;
		bool bindRequestGuid = sqlSession.BindRequestGuid;
		if (!db.SupportsBITSStubFileCleanUp)
		{
			sPSqlCommand.Parameters.RemoveAt("@EnableBITSStubFileCleanup");
		}
		if (!db.SupportsCleanupExpiredStreamsLastExpireTime)
		{
			sPSqlCommand.Parameters.RemoveAt("@LastExpireTime");
		}
		try
		{
			sqlSession.BindRequestGuid = db.SupportsABSForDocStreams;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		finally
		{
			sqlSession.BindRequestGuid = bindRequestGuid;
		}
		if (LastExpireTime != null)
		{
			lastExpireTime = LastExpireTime.Value as DateTime?;
		}
		if (sPSqlCommand.ReturnValue == 18)
		{
			moreFilesToProcess = false;
		}
		else if (sPSqlCommand.ReturnValue != 0)
		{
			throw new Win32Exception(sPSqlCommand.ReturnValue);
		}
	}
}
