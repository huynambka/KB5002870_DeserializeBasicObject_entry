using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal class SPRUMLogger
{
	public delegate bool TryParse(string stringValue, out object value);

	internal struct SPRUMEntry
	{
		internal uint Entry;

		internal TryParse TryParse;

		internal SPRUMEntry(uint entry, TryParse tryParse)
		{
			Entry = entry;
			TryParse = tryParse;
		}
	}

	private readonly BWsaData _wsaData;

	internal static SPRUMEntry[] rumEntries = new SPRUMEntry[36]
	{
		new SPRUMEntry(0u, TryParseULONG),
		new SPRUMEntry(1u, TryParseULONG),
		new SPRUMEntry(2u, TryParseULONG),
		new SPRUMEntry(3u, TryParseULONG),
		new SPRUMEntry(4u, TryParseULONG),
		new SPRUMEntry(5u, TryParseULONG),
		new SPRUMEntry(6u, TryParseULONG),
		new SPRUMEntry(7u, TryParseULONG),
		new SPRUMEntry(8u, TryParseULONG),
		new SPRUMEntry(9u, TryParseULONG),
		new SPRUMEntry(10u, TryParseULONG),
		new SPRUMEntry(11u, TryParseULONG),
		new SPRUMEntry(12u, TryParseULONG),
		new SPRUMEntry(13u, TryParseULONG),
		new SPRUMEntry(14u, TryParseULONG),
		new SPRUMEntry(15u, TryParseULONG),
		new SPRUMEntry(16u, TryParseULONG),
		new SPRUMEntry(17u, TryParseULONG),
		new SPRUMEntry(18u, TryParseULONG),
		new SPRUMEntry(19u, TryParseULONG),
		new SPRUMEntry(20u, TryParseULONG),
		new SPRUMEntry(21u, TryParseULONG),
		new SPRUMEntry(22u, TryParseULONG),
		new SPRUMEntry(23u, TryParseULONG),
		new SPRUMEntry(24u, TryParseULONG),
		new SPRUMEntry(25u, TryParseULONG),
		new SPRUMEntry(26u, TryParseULONG),
		new SPRUMEntry(27u, TryParseULONG),
		new SPRUMEntry(28u, TryParseULONG),
		new SPRUMEntry(29u, TryParseULONG),
		new SPRUMEntry(30u, TryParseULONG),
		new SPRUMEntry(31u, TryParseULONG),
		new SPRUMEntry(32u, TryParseINT),
		new SPRUMEntry(33u, TryParseINT),
		new SPRUMEntry(34u, TryParseULONG),
		new SPRUMEntry(35u, TryParseULONG)
	};

	internal static bool TryParseULONG(string stringValue, out object value)
	{
		ulong result = 0uL;
		bool result2 = ulong.TryParse(stringValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
		value = result;
		return result2;
	}

	internal static bool TryParseINT(string stringValue, out object value)
	{
		int result = 0;
		bool result2 = int.TryParse(stringValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
		value = result;
		return result2;
	}

	internal SPRUMLogger(BWsaData wsaData)
	{
		if (wsaData == null)
		{
			throw new ArgumentNullException("wsaData");
		}
		_wsaData = wsaData;
	}

	internal void CollectStream()
	{
		Guid pageCorrelationId = Guid.Empty;
		Dictionary<uint, Dictionary<uint, object>> streamInfo = GetStreamInfo(_wsaData, out pageCorrelationId);
		if (streamInfo != null && streamInfo.Count > 0 && streamInfo.ContainsKey(0u))
		{
			RUMUsageProvider local = RUMUsageProvider.Local;
			local.WriteUsageEntries(pageCorrelationId, streamInfo[0u]);
		}
	}

	internal static Dictionary<uint, Dictionary<uint, object>> GetStreamInfo(BWsaData wsaData)
	{
		Guid pageCorrelationId = Guid.Empty;
		return GetStreamInfo(wsaData, out pageCorrelationId);
	}

	internal static Dictionary<uint, Dictionary<uint, object>> GetStreamInfo(BWsaData wsaData, out Guid pageCorrelationId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		pageCorrelationId = Guid.Empty;
		if (wsaData.wsaStreams == null)
		{
			return null;
		}
		Dictionary<uint, Dictionary<uint, object>> dictionary = null;
		BWsaStreamEntry[] wsaStreams = wsaData.wsaStreams;
		foreach (BWsaStreamEntry bWsaStreamEntry in wsaStreams)
		{
			if (bWsaStreamEntry.Id != 11016)
			{
				continue;
			}
			if (bWsaStreamEntry.Rows == null)
			{
				return null;
			}
			SPMonitoredScope val = new SPMonitoredScope("SPRUMLogger.CollectStreamRow");
			try
			{
				dictionary = new Dictionary<uint, Dictionary<uint, object>>();
				if (!Guid.TryParse(wsaData.CorrelationId, out pageCorrelationId))
				{
					pageCorrelationId = Guid.Empty;
				}
				WsaStreamRow[] rows = bWsaStreamEntry.Rows;
				foreach (WsaStreamRow row in rows)
				{
					CollectStreamRow(row, dictionary);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return dictionary;
	}

	private static void CollectStreamRow(WsaStreamRow row, Dictionary<uint, Dictionary<uint, object>> properties)
	{
		if (row == null)
		{
			return;
		}
		object[] vals = row.Vals;
		if (vals == null || vals.Length < 1 || (vals.Length - 1) % 2 != 0)
		{
			return;
		}
		uint result = 0u;
		if (!uint.TryParse(vals[0].ToString(), out result))
		{
			return;
		}
		if (!properties.ContainsKey(result))
		{
			properties[result] = new Dictionary<uint, object>();
		}
		int num = 1;
		while (num < vals.Length && (vals.Length < 2 || !object.Equals(vals[num + 1], "")))
		{
			uint result2 = 0u;
			object value;
			if (num > 2 && !uint.TryParse(vals[num].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				num += 2;
			}
			else if (!uint.TryParse(vals[num++].ToString(), out result2))
			{
				num++;
			}
			else if (result2 > 35)
			{
				ULS.SendTraceTag(5559778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "SPRUMLogger.CollectStreamRow invalid index");
			}
			else if (!rumEntries[result2].TryParse(vals[num++].ToString(), out value))
			{
				ULS.SendTraceTag(5559779u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "SPRUMLogger.CollectStreamRow invalid data format");
			}
			else if (!properties[result].ContainsKey(result2))
			{
				properties[result].Add(result2, value);
			}
			else
			{
				properties[result][result2] = value;
			}
		}
	}
}
