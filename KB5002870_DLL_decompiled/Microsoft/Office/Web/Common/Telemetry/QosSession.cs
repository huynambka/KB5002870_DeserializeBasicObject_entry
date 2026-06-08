using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class QosSession
{
	[DataMember(Name = "dimensions")]
	private Dictionary<string, object> _dimensions;

	[DataMember(Name = "errors")]
	private Dictionary<string, int> _errors;

	[DataMember(Name = "flights")]
	private List<string> _flights;

	[DataMember(IsRequired = false, Name = "time", Order = 0)]
	private DateTime _time;

	[DataMember(IsRequired = false, Name = "data", Order = 1)]
	private List<QosSessionData> _data;

	[DataMember(IsRequired = false, Name = "duration", Order = 2)]
	private int _sessionDurationMs;

	public IReadOnlyDictionary<string, object> Dimensions => _dimensions;

	public IReadOnlyDictionary<string, int> Errors => _errors;

	public IReadOnlyList<string> Flights => _flights;

	public DateTime Time => _time;

	public IReadOnlyList<QosSessionData> Data => _data;

	public int SessionDurationMs => _sessionDurationMs;

	public IReadOnlyDictionary<string, object> CustomDimensions => Dimensions.Where((KeyValuePair<string, object> x) => !QosDimension.Names.Contains(x.Key)).ToDictionary((KeyValuePair<string, object> x) => x.Key, (KeyValuePair<string, object> x) => x.Value);

	public string AllowEarlyFeatures => GetBoolDimensionOrFalseString("allowEarlyFeatures");

	public string Application => GetStringDimensionOrEmpty("application");

	public string ApplicationLcid => GetStringDimensionOrEmpty("applicationLcid");

	public string ApplicationMode => GetStringDimensionOrEmpty("applicationMode");

	public string ApplicationModeExtended => GetStringDimensionOrEmpty("applicationModeExtended");

	public string ArrVersion => GetStringDimensionOrEmpty("arrVersion");

	public string Browser => GetStringDimensionOrEmpty("browser");

	public string BrowserLcid => GetStringDimensionOrEmpty("browserLcid");

	public string BrowserMajorVersion => GetStringDimensionOrEmpty("browserMajorVersion");

	public string BrowserMinorVersion => GetStringDimensionOrEmpty("browserMinorVersion");

	public string ClientVersion => GetStringDimensionOrEmpty("clientVersion");

	public string DataSource => GetStringDimensionOrEmpty("dataSource");

	public string DeviceName => GetStringDimensionOrEmpty("deviceName");

	public string DocumentSessionId => GetStringDimensionOrEmpty("documentSessionId");

	public string DssVersion => GetStringDimensionOrEmpty("dssVersion");

	public string FailureContext => GetStringDimensionOrEmpty("failureContext");

	public string FileExtension => GetStringDimensionOrEmpty("fileExtension");

	public string Host => GetStringDimensionOrEmpty("host");

	public string HostDatacenterHint => GetStringDimensionOrEmpty("hostDatacenterHint");

	public string IsAnonymousUser => GetBoolDimensionOrFalseString("isAnonymousUser");

	public string IsBasicEditingSession => GetBoolDimensionOrFalseString("isBasicEditingSession");

	public string IsBusinessUser => GetBoolDimensionOrFalseString("isBusinessUser");

	public string IsCollabSession => GetBoolDimensionOrFalseString("isCollabSession");

	public string IsEduUser => GetBoolDimensionOrFalseString("isEduUser");

	public string Os => GetStringDimensionOrEmpty("os");

	public string OsMajorVersion => GetStringDimensionOrEmpty("osMajorVersion");

	public string OsMinorVersion => GetStringDimensionOrEmpty("osMinorVersion");

	public string RecordId => GetStringDimensionOrEmpty("recordId");

	public string Ring => GetStringDimensionOrEmpty("ring");

	public string WacDatacenter => GetStringDimensionOrEmpty("wacDatacenter");

	public string WacSessionId => GetStringDimensionOrEmpty("wacSessionId");

	public string WfeVersion => GetStringDimensionOrEmpty("wfeVersion");

	public string FullObjectJson => JsonConvert.SerializeObject((object)this, (Formatting)0);

	public string FlightsJson => JsonConvert.SerializeObject((object)Flights, (Formatting)0);

	public string CustomDimensionsJson => JsonConvert.SerializeObject((object)CustomDimensions, (Formatting)0);

	public string DataJson => JsonConvert.SerializeObject((object)Data, (Formatting)0);

	private QosSession()
	{
	}

	public QosSession(Dictionary<string, object> dimensions, Dictionary<string, int> errors, List<QosSessionData> data, List<string> flights, int sessionDurationMs, DateTime time)
	{
		_dimensions = dimensions;
		_errors = errors;
		_data = data;
		_flights = flights;
		_time = time;
		_sessionDurationMs = sessionDurationMs;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext sc)
	{
		if (_time == default(DateTime))
		{
			_time = DateTime.UtcNow;
		}
	}

	internal string GetStringDimensionOrEmpty(string key)
	{
		if (!_dimensions.TryGetValue(key, out var value))
		{
			return string.Empty;
		}
		return value.ToString();
	}

	internal bool GetBoolDimensionOrFalse(string key)
	{
		if (_dimensions.TryGetValue(key, out var value) && bool.TryParse(value.ToString(), out var result))
		{
			return result;
		}
		return false;
	}

	internal string GetBoolDimensionOrFalseString(string key)
	{
		return GetBoolDimensionOrFalse(key).ToString().ToUpperInvariant();
	}
}
