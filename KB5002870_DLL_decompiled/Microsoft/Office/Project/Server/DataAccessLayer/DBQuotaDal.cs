using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class DBQuotaDal : DBQuotaDalBase, IDBQuotaDal
{
	private class QuotaSettings : IDBQuotaSettings
	{
		public bool IsEnabled { get; set; }

		public int ReadOnlyMegaByteLimit { get; set; }

		public int ReadOnlyWarningThreshold { get; set; }

		public int MaxDbMegaByteSize { get; set; }
	}

	private const int MinWarningThreshold = 0;

	private const int MaxWarningThreshold = 100;

	private IPlatformContext _context;

	internal DBQuotaDal(DAL dal, IPlatformContext context, DataStoreEnum store)
		: base(dal, store)
	{
		_context = context;
	}

	public IDBQuotaSettings GetDatabaseQuotaSettings()
	{
		DBQuotaSettingsDataSet quotaSettings = GetQuotaSettings();
		DBQuotaSettingsDataSet.QuotaSettingsDataTable quotaSettings2 = quotaSettings.QuotaSettings;
		if (quotaSettings2 == null || quotaSettings2.Rows == null || quotaSettings2.Rows.Count <= 0)
		{
			ULS.SendTraceTag(1927388u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Did not find database quota settings in the MSP_DATABASE_QUOTAS table.");
			QuotaSettings quotaSettings3 = new QuotaSettings();
			quotaSettings3.IsEnabled = true;
			quotaSettings3.ReadOnlyMegaByteLimit = 25600;
			quotaSettings3.ReadOnlyWarningThreshold = 90;
			quotaSettings3.MaxDbMegaByteSize = 25600;
			return quotaSettings3;
		}
		QuotaSettings quotaSettings4 = new QuotaSettings();
		quotaSettings4.IsEnabled = quotaSettings2[0].ENABLED;
		quotaSettings4.ReadOnlyMegaByteLimit = quotaSettings2[0].READ_ONLY_LIMIT_MB;
		quotaSettings4.ReadOnlyWarningThreshold = quotaSettings2[0].READ_ONLY_WARNING_THRESHOLD;
		quotaSettings4.MaxDbMegaByteSize = quotaSettings2[0].MAX_DB_SIZE_MB;
		return quotaSettings4;
	}

	public void UpdateQuotaSettings(IDBQuotaSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (settings.MaxDbMegaByteSize < settings.ReadOnlyMegaByteLimit)
		{
			throw new InvalidOperationException("The MaxDbMegaByteSize value must be greater than the ReadOnlyMegaByteLimit value.");
		}
		if (settings.ReadOnlyWarningThreshold < 0 || settings.ReadOnlyWarningThreshold > 100)
		{
			throw new ArgumentOutOfRangeException("settings.ReadOnlyWarningThreshold", string.Format(CultureInfo.InvariantCulture, "The ReadOnlyWarningThreshold value must be between {0} and {1}", new object[2] { 0, 100 }));
		}
		SetQuotaSettings(settings.IsEnabled, settings.ReadOnlyMegaByteLimit, settings.ReadOnlyWarningThreshold, settings.MaxDbMegaByteSize);
	}

	public int CurrentDatabaseSizeMB()
	{
		DBQuotaUsageDataSet quotaUsage = GetQuotaUsage();
		if (quotaUsage.QuotaUsage.Rows.Count > 0)
		{
			return quotaUsage.QuotaUsage[0].SizeInMb;
		}
		return 0;
	}

	public void ClearProjectDatabaseSizeLimit()
	{
	}

	public void SetProjectDatabaseSizeLimit(int megaByteLimit)
	{
	}

	public void SetQuotaUsage(Dictionary<Guid, double> totalUsageBySiteId)
	{
		SetQuotaUsage(GetQuotaUsageUdtRecord(totalUsageBySiteId));
	}

	private static IEnumerable<DatabaseQuotaUsageUdtRecord> GetQuotaUsageUdtRecord(Dictionary<Guid, double> totalUsageBySiteId)
	{
		return totalUsageBySiteId.Select((KeyValuePair<Guid, double> qu) => new DatabaseQuotaUsageUdtRecord
		{
			SiteId = qu.Key,
			SIZE_IN_MB = Convert.ToInt32(Math.Round(qu.Value)),
			CACHED_DATETIME = DateTime.UtcNow
		});
	}
}
