using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.Telemetry;

public class EntityDataRecorder : IEntityDataRecorder
{
	private static Lazy<IEntityDataRecorder> _instance = new Lazy<IEntityDataRecorder>(() => new EntityDataRecorder());

	public static IEntityDataRecorder Instance => _instance.Value;

	public void Record(IEntityData data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (data.Perf == null)
		{
			throw new ArgumentException("EntityData.Perf is null", "data.Perf");
		}
		HealthRecorder.Record(CreateQosSession(data));
	}

	internal QosSession CreateQosSession(IEntityData data)
	{
		Dictionary<string, int> errors = data.Health.ErrorData.ToDictionary((ErrorData x) => x.ErrorId, (ErrorData x) => x.Hits);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (string entityDimension in data.EntityDimensions)
		{
			dictionary[entityDimension] = data.Dimensions.GetDimension(entityDimension);
		}
		dictionary["recordId"] = data.EntityId;
		dictionary["dataSource"] = data.EntityName;
		List<QosSessionData> list = new List<QosSessionData>();
		foreach (IEntityMetric value in data.Metrics.Values)
		{
			list.Add(new QosSessionData(value.Name, value.Type, value.GetValueAndReset()));
		}
		List<string> flights = new List<string>();
		return new QosSession(dictionary, errors, list, flights, data.Perf.DurationMs, DateTime.UtcNow);
	}
}
