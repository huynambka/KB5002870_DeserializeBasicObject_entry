using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal abstract class QueryTraceAggregatorBase<TParser, TBuffer, TAggregatedBuffer, TVerboseBuffer> : TraceAggregator<TParser, TBuffer> where TParser : TraceEventParser where TBuffer : QueryDataBufferBase<TAggregatedBuffer, TVerboseBuffer>, new() where TAggregatedBuffer : DataBuffer, new() where TVerboseBuffer : DataBuffer, new()
{
	private class PendingQueryLatencyDataBuffer
	{
		private Dictionary<string, TVerboseBuffer> pendingVerboseBuffers = new Dictionary<string, TVerboseBuffer>();

		private object pendingVerboseBuffersLock = new object();

		internal PendingQueryLatencyDataBuffer()
		{
		}

		internal TVerboseBuffer GetPendingBuffer(string key)
		{
			TVerboseBuffer value = null;
			lock (pendingVerboseBuffersLock)
			{
				pendingVerboseBuffers.TryGetValue(key, out value);
				return value;
			}
		}

		internal void AddPendingBuffer(string key, TVerboseBuffer buffer)
		{
			lock (pendingVerboseBuffersLock)
			{
				pendingVerboseBuffers[key] = buffer;
			}
		}

		internal void RemovePendingBuffers(List<string> keys)
		{
			lock (pendingVerboseBuffersLock)
			{
				foreach (string key in keys)
				{
					pendingVerboseBuffers.Remove(key);
				}
			}
		}

		internal Dictionary<string, TVerboseBuffer> RemoveBuffersOlderThan(TimeSpan timeout)
		{
			Dictionary<string, TVerboseBuffer> dictionary = new Dictionary<string, TVerboseBuffer>();
			lock (pendingVerboseBuffersLock)
			{
				List<string> list = new List<string>();
				DateTime utcNow = DateTime.UtcNow;
				foreach (KeyValuePair<string, TVerboseBuffer> pendingVerboseBuffer in pendingVerboseBuffers)
				{
					string key = pendingVerboseBuffer.Key;
					TVerboseBuffer value = pendingVerboseBuffer.Value;
					if (utcNow.Subtract(value.EventTime) > timeout)
					{
						list.Add(key);
						dictionary.Add(key, value);
					}
				}
				foreach (string item in list)
				{
					pendingVerboseBuffers.Remove(item);
				}
				return dictionary;
			}
		}

		internal int NumberOfPendingBuffers()
		{
			return pendingVerboseBuffers.Count;
		}
	}

	private DateTime lastAggregatedBufferFlushTime = DateTime.UtcNow - TimeSpan.FromMinutes(1.0);

	private ConcurrentDictionary<Guid, QueryHealthMonitoringSettingsWrapper> m_settingsMap = new ConcurrentDictionary<Guid, QueryHealthMonitoringSettingsWrapper>();

	private Dictionary<Guid, PendingQueryLatencyDataBuffer> pendingVerboseBufferMap = new Dictionary<Guid, PendingQueryLatencyDataBuffer>();

	protected abstract string QueryHealthMonitoringComponent { get; }

	protected virtual string[] QueryTableNames => null;

	protected TVerboseBuffer GetPendingBuffer(Guid applicationId, string key)
	{
		TVerboseBuffer result = null;
		if (pendingVerboseBufferMap.TryGetValue(applicationId, out var value))
		{
			return value.GetPendingBuffer(key);
		}
		return result;
	}

	protected void AddPendingBuffer(Guid applicationId, string key, TVerboseBuffer buffer)
	{
		if (!pendingVerboseBufferMap.TryGetValue(applicationId, out var value))
		{
			value = new PendingQueryLatencyDataBuffer();
			pendingVerboseBufferMap[applicationId] = value;
		}
		value.AddPendingBuffer(key, buffer);
	}

	protected void RemovePendingBuffer(Guid applicationId, string key)
	{
		if (pendingVerboseBufferMap.TryGetValue(applicationId, out var value))
		{
			List<string> list = new List<string>();
			list.Add(key);
			value.RemovePendingBuffers(list);
		}
	}

	protected void RemovePendingBuffers(Guid applicationId, List<string> keys)
	{
		if (pendingVerboseBufferMap.TryGetValue(applicationId, out var value))
		{
			value.RemovePendingBuffers(keys);
		}
	}

	protected virtual void MovePendingBuffersToActiveBuffers()
	{
		try
		{
			foreach (Guid key in pendingVerboseBufferMap.Keys)
			{
				PendingQueryLatencyDataBuffer pendingQueryLatencyDataBuffer = pendingVerboseBufferMap[key];
				QueryHealthMonitoringSettings aggregatorSettings = TraceDiagnosticsProvider.GetAggregatorSettings(key, "Overall");
				TimeSpan timeout = TimeSpan.FromMinutes(2.0);
				Dictionary<string, TVerboseBuffer> buffersToMove = pendingQueryLatencyDataBuffer.RemoveBuffersOlderThan(timeout);
				MoveBuffersToActive(key, buffersToMove);
				while (pendingQueryLatencyDataBuffer.NumberOfPendingBuffers() > aggregatorSettings.BufferFlushThreshold)
				{
					double totalSeconds = timeout.TotalSeconds;
					timeout = TimeSpan.FromSeconds(totalSeconds / 2.0);
					buffersToMove = pendingQueryLatencyDataBuffer.RemoveBuffersOlderThan(timeout);
					MoveBuffersToActive(key, buffersToMove);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(906381u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to move pending to active buffers. {0}", new object[1] { ex.ToString() }));
		}
	}

	private void MoveBuffersToActive(Guid applicationId, Dictionary<string, TVerboseBuffer> buffersToMove)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, TBuffer> activeBuffers)
		{
			if (buffersToMove.Count > 0)
			{
				if (!activeBuffers.TryGetValue(applicationId, out var value))
				{
					value = new TBuffer();
					Guid applicationId2 = applicationId;
					value.ApplicationId = applicationId2;
					activeBuffers[applicationId] = value;
				}
				foreach (KeyValuePair<string, TVerboseBuffer> item in buffersToMove)
				{
					value.VerboseQueryTimings[item.Key] = item.Value;
				}
			}
		});
	}

	protected override void MoveActiveBuffersToReadyBuffers()
	{
		AccessActiveBuffersNoRefresh(delegate(Dictionary<Guid, TBuffer> activeBuffers)
		{
			List<Guid> list = new List<Guid>();
			Dictionary<Guid, TBuffer> dictionary = new Dictionary<Guid, TBuffer>();
			foreach (KeyValuePair<Guid, TBuffer> activeBuffer in activeBuffers)
			{
				Guid key = activeBuffer.Key;
				TBuffer value = activeBuffer.Value;
				QueryHealthMonitoringSettings aggregatorSettings = TraceDiagnosticsProvider.GetAggregatorSettings(key, QueryHealthMonitoringComponent);
				TimeSpan timeSpan = TimeSpan.FromSeconds(aggregatorSettings.AggregatedBufferFlushTimeoutMinutes * 60 - 10);
				DateTime utcNow = DateTime.UtcNow;
				if (utcNow.Subtract(lastAggregatedBufferFlushTime) > timeSpan || value.AggregatedQueryTimings.Count > aggregatorSettings.BufferFlushThreshold)
				{
					PushBackReadyBuffer(value);
					list.Add(key);
					lastAggregatedBufferFlushTime = utcNow;
				}
				else
				{
					TBuffer value2 = new TBuffer();
					Dictionary<string, TAggregatedBuffer> aggregatedQueryTimings = value.AggregatedQueryTimings;
					value2.AggregatedQueryTimings = aggregatedQueryTimings;
					value2.ApplicationId = key;
					DateTime eventTime = value.EventTime;
					value2.EventTime = eventTime;
					Dictionary<string, TAggregatedBuffer> aggregatedQueryTimings2 = new Dictionary<string, TAggregatedBuffer>();
					value.AggregatedQueryTimings = aggregatedQueryTimings2;
					PushBackReadyBuffer(value);
					dictionary.Add(key, value2);
				}
			}
			foreach (Guid item in list)
			{
				activeBuffers.Remove(item);
			}
			foreach (Guid key2 in dictionary.Keys)
			{
				activeBuffers[key2] = dictionary[key2];
			}
		});
	}

	public override void UpdateSettings(ILoggingProvider persist)
	{
		foreach (SearchServiceApplication activeSearchServiceApplication in TraceDiagnosticsProvider.getActiveSearchServiceApplications())
		{
			UpdateSettings(((SPPersistedObject)activeSearchServiceApplication).Id, persist);
		}
	}

	protected virtual void UpdateSettings(Guid appId, ILoggingProvider persist)
	{
		if (QueryTableNames == null)
		{
			return;
		}
		QueryHealthMonitoringSettingsWrapper settings = GetSettings(appId);
		QueryHealthMonitoringSettingsWrapper newSettings = new QueryHealthMonitoringSettingsWrapper(TraceDiagnosticsProvider.GetAggregatorSettings(appId, QueryHealthMonitoringComponent));
		if (newSettings == null)
		{
			return;
		}
		if (settings != null)
		{
			if (settings.MaxSizeMb != newSettings.MaxSizeMb)
			{
				UpdateMaxTotalSize(newSettings.MaxSizeMb, persist);
			}
			if (settings.RetentionPeriodDays != newSettings.RetentionPeriodDays)
			{
				UpdateRetentionPeriod(newSettings.RetentionPeriodDays, persist);
			}
		}
		else
		{
			UpdateMaxTotalSize(newSettings.MaxSizeMb, persist);
			UpdateRetentionPeriod(newSettings.RetentionPeriodDays, persist);
		}
		m_settingsMap.AddOrUpdate(appId, newSettings, (Guid key, QueryHealthMonitoringSettingsWrapper oldValue) => newSettings);
	}

	protected QueryHealthMonitoringSettingsWrapper GetSettings(Guid appId)
	{
		QueryHealthMonitoringSettingsWrapper value = null;
		if (!m_settingsMap.TryGetValue(appId, out value))
		{
			value = null;
		}
		return value;
	}

	private void UpdateMaxTotalSize(int sizeMb, ILoggingProvider persist)
	{
		if (QueryTableNames == null)
		{
			return;
		}
		long num = (long)sizeMb * 1024L * 1024;
		string[] queryTableNames = QueryTableNames;
		foreach (string text in queryTableNames)
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.prc_SetConfigValue");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			string value = "Max Total Bytes - " + text;
			sqlCommand.Parameters.Add(new SqlParameter("@ConfigName", SqlDbType.NVarChar, 255)).Value = value;
			sqlCommand.Parameters.Add(new SqlParameter("@ConfigValue", SqlDbType.NVarChar, 255)).Value = num.ToString(CultureInfo.InvariantCulture);
			try
			{
				persist.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException)
			{
				ULS.SendTraceTag(1978446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error while updating MaxTotalSizeInBytes for {0}", text);
			}
		}
	}

	private void UpdateRetentionPeriod(int retentionPeriod, ILoggingProvider persist)
	{
		if (QueryTableNames == null)
		{
			return;
		}
		string[] queryTableNames = QueryTableNames;
		foreach (string text in queryTableNames)
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("dbo.proc_AlterRetentionForType");
			sPSqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = text;
			sPSqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = retentionPeriod;
			try
			{
				persist.ExecuteNonQuery((SqlCommand)sPSqlCommand);
			}
			catch (SqlException)
			{
				ULS.SendTraceTag(1978447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error while updating RetentionPeriod for {0}", text);
			}
		}
	}
}
