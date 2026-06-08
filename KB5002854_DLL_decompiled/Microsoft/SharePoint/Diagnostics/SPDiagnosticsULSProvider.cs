using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("AA4331A5-C5D3-44ae-9E19-257052D8BAA1")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsULSProvider : SPDiagnosticsProvider
{
	[Persisted]
	private ULSLogFileProcessor.TraceLevel m_Level;

	[Persisted]
	private List<string> m_EventIDsIncluded;

	[Persisted]
	private List<string> m_EventIDsExcluded;

	public TraceSeverity Level
	{
		get
		{
			return (TraceSeverity)m_Level;
		}
		set
		{
			if (!Enum.IsDefined(typeof(ULSLogFileProcessor.TraceLevel), (int)value))
			{
				throw new ArgumentException("Level");
			}
			m_Level = (ULSLogFileProcessor.TraceLevel)value;
		}
	}

	public IList<string> IncludedEventIDs
	{
		get
		{
			if (m_EventIDsIncluded == null)
			{
				m_EventIDsIncluded = new List<string>();
			}
			return m_EventIDsIncluded;
		}
	}

	public IList<string> ExcludedEventIDs
	{
		get
		{
			if (m_EventIDsExcluded == null)
			{
				m_EventIDsExcluded = new List<string>();
			}
			return m_EventIDsExcluded;
		}
	}

	public override string TableName => "ULSTraceLog";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("ProcessID", SqlDbType.Int));
			list.Add(new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 32));
			list.Add(new SPColumnDefinition("ThreadID", SqlDbType.Int));
			list.Add(new SPColumnDefinition("Area", SqlDbType.NVarChar, 32));
			list.Add(new SPColumnDefinition("Category", SqlDbType.NVarChar, 32));
			list.Add(new SPColumnDefinition("Level", SqlDbType.NVarChar, 16));
			list.Add(new SPColumnDefinition("EventID", SqlDbType.NVarChar, 15));
			list.Add(new SPColumnDefinition("Message", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
			return list;
		}
	}

	public override string Description => SPResource.GetString("SPDiagnosticsULSProviderDescription");

	public SPDiagnosticsULSProvider()
	{
	}

	public SPDiagnosticsULSProvider(SPService service)
		: base(SPResource.GetString("SPDiagnosticsULSProviderTitle"), "job-diagnostics-uls-provider", "every 10 minutes", service, SPJobLockType.None)
	{
		m_Level = ULSLogFileProcessor.TraceLevel.Monitorable;
	}

	public override void Sync()
	{
		ULS.SendTraceTag(1634560312u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "SPDiagnosticsULSProvider.Sync");
		try
		{
			string machineName = Environment.MachineName;
			DateTime dateTime = GetLastSyncUtc(machineName).ToLocalTime();
			if ((DateTime.Now - dateTime).TotalDays > 1.0)
			{
				dateTime = DateTime.Now.AddDays(-1.0);
			}
			ULSLogFileProcessor.TraceLevel level = m_Level;
			ULSLogFileProcessor.Configuration config = default(ULSLogFileProcessor.Configuration);
			config.File = null;
			config.Directory = ULSLogFileProcessor.GetTraceDirectory();
			config.ContextKey = null;
			config.AssembleMessages = true;
			config.ForwardScan = true;
			config.Filter = new ULSLogFileProcessor.FilterDefinition
			{
				StartTime = dateTime.AddMilliseconds(1.0),
				EndTime = DateTime.Now,
				ExcludeNestedCorrelation = false,
				Level = level,
				EventIDIncluded = ((m_EventIDsIncluded == null) ? null : m_EventIDsIncluded.ToArray()),
				EventIDExcluded = ((m_EventIDsExcluded == null) ? null : m_EventIDsExcluded.ToArray())
			};
			ULSLogFileProcessor uLSLogFileProcessor = new ULSLogFileProcessor(config);
			int num = 0;
			using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(TableName, base.SqlSession);
			foreach (LogFileEntry record in uLSLogFileProcessor.GetRecords())
			{
				int result = 0;
				string text = string.Empty;
				int num2 = record.Process.IndexOf("(0x", StringComparison.OrdinalIgnoreCase);
				int num3 = record.Process.LastIndexOf(")", StringComparison.OrdinalIgnoreCase);
				if (num2 > 0 && num3 > 0 && num3 - num2 > 3)
				{
					text = ((!int.TryParse(record.Process.Substring(num2 + 3, num3 - num2 - 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result)) ? "0x0" : record.Process.Substring(0, num2 - 1));
				}
				sPBulkUsageDBProcessor.WriteToCache(record.Timestamp.ToUniversalTime(), Columns, machineName, result, text, record.ThreadID, record.Area, record.Category, ULSLogFileProcessor.ParseLevel(record.Level).ToString(), record.EventID, record.Message, record.Correlation);
				if (num++ > 10000)
				{
					sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
					num = 0;
				}
			}
			sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634560313u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "SPDiagnosticsULSProvider:  Exception thrown while writing event to logging db: {0}", ex.ToString());
		}
	}
}
