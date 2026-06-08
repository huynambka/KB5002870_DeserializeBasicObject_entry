using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Web.Common.WebService;

public class BrowserUlsLogBatch : IWireDeserializable
{
	private readonly HashSet<int> SupportedProtocolVersions = new HashSet<int> { 0, 1 };

	public long TimestampBase { get; private set; }

	public List<BrowserUlsLogRecord> LogRecords { get; private set; }

	public string UserSessionId { get; private set; }

	public int? UploadId { get; private set; }

	public int ProtocolVersion { get; private set; }

	public void Deserialize(WireDeserializer deserializer)
	{
		InvalidSerializationException ex = null;
		List<string> list = new List<string>();
		foreach (string key in deserializer.GetKeys())
		{
			try
			{
				switch (key)
				{
				case "T":
					TimestampBase = deserializer.GetLong();
					break;
				case "L":
					LogRecords = new List<BrowserUlsLogRecord>();
					deserializer.GetListOfObjects(LogRecords);
					break;
				case "S":
					UserSessionId = deserializer.GetString();
					break;
				case "I":
					UploadId = deserializer.GetInt();
					break;
				case "V":
					ProtocolVersion = deserializer.GetInt();
					break;
				default:
					list.Add(key);
					deserializer.GetString();
					break;
				}
			}
			catch (InvalidSerializationException ex2)
			{
				ex = ex ?? ex2;
			}
		}
		if (!SupportedProtocolVersions.Contains(ProtocolVersion))
		{
			throw new InvalidSerializationException(string.Format(CultureInfo.InvariantCulture, "Unsupported protocol version '{0}' for BrowserUlsLogBatch", new object[1] { ProtocolVersion }));
		}
		if (ex != null)
		{
			throw ex;
		}
		if (list.Count > 0)
		{
			Log.TraceTag(18711582u, (LogCategory)375, Log.Level.Info, "Encountered invalid key(s) '{0}' in a BrowserUlsLogBatch", string.Join(",", list));
		}
	}
}
