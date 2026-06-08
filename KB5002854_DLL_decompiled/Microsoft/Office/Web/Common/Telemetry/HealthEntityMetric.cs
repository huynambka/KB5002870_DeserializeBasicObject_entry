using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class HealthEntityMetric : AEntityMetric, IHealthEntityMetric, IEntityMetric
{
	private Func<DateTime> _getTimeUtc;

	[DataMember]
	private readonly ConcurrentDictionary<string, ErrorData> _errorMap;

	public override string Type => "Health";

	public List<ErrorData> ErrorData
	{
		get
		{
			List<ErrorData> list = _errorMap.Select((KeyValuePair<string, ErrorData> x) => x.Value).ToList();
			list.Sort(ErrorDataDecreasingTimeComparer.Instance);
			return list;
		}
	}

	internal HealthEntityMetric(string name)
		: base(name)
	{
		_errorMap = new ConcurrentDictionary<string, ErrorData>();
		SetTimeCallback();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		SetTimeCallback();
	}

	internal void SetTimeCallback(Func<DateTime> getTimeUtc = null)
	{
		_getTimeUtc = getTimeUtc ?? ((Func<DateTime>)(() => DateTime.UtcNow));
	}

	public override object GetValueAndReset()
	{
		return ErrorData;
	}

	public void RecordErrors(params string[] errorIds)
	{
		foreach (string errorId in errorIds)
		{
			GetOrAddError(errorId).Increment();
		}
	}

	public void RecordErrors(params ErrorData[] errors)
	{
		foreach (ErrorData errorData in errors)
		{
			GetOrAddError(errorData.ErrorId).Merge(errorData);
		}
	}

	private ErrorData GetOrAddError(string errorId)
	{
		return _errorMap.GetOrAdd(errorId, (string eid) => new ErrorData(eid, _getTimeUtc(), 0));
	}
}
