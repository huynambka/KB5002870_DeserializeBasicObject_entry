using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
[KnownType(typeof(AverageValueEntityMetric))]
[KnownType(typeof(DimensionCollection))]
[KnownType(typeof(MaxCountEntityMetric))]
[KnownType(typeof(RawCountEntityMetric))]
public class EntityData : IEntityData
{
	public class Factory : IEntityDataFactory
	{
		private static readonly Lazy<IEntityDataFactory> _instance = new Lazy<IEntityDataFactory>(() => new Factory());

		public static IEntityDataFactory Instance => _instance.Value;

		public IEntityData CreateInstance(string entityId, string entityName, IDimensionCollection dimensions, string[] entityDimensions = null)
		{
			HealthEntityMetric health = new HealthEntityMetric($"{entityName}Health");
			PerfEntityMetric perf = new PerfEntityMetric($"{entityName}DurationMs");
			return new EntityData(entityId, entityName, dimensions, entityDimensions, health, perf);
		}
	}

	[DataMember]
	private volatile int _complete;

	[DataMember(Name = "_defaultDimensions")]
	private readonly string[] _entityDimensions;

	[DataMember(Name = "Health", Order = 0, IsRequired = false)]
	private readonly HealthEntityMetric _health;

	[DataMember(Name = "Perf", Order = 0, IsRequired = false)]
	private readonly PerfEntityMetric _perf;

	[DataMember]
	private readonly Dictionary<string, IEntityMetric> _metrics = new Dictionary<string, IEntityMetric>();

	[DataMember]
	private readonly IDimensionCollection _dimensions;

	internal bool Complete => _complete != 0;

	public IReadOnlyList<string> EntityDimensions => _entityDimensions;

	public IHealthEntityMetric Health => _health;

	public IPerfEntityMetric Perf => _perf;

	public IReadOnlyDictionary<string, IEntityMetric> Metrics => _metrics;

	public IDimensionCollection Dimensions => _dimensions;

	[DataMember]
	public string EntityId { get; private set; }

	[DataMember(Order = 0)]
	public string EntityName { get; private set; }

	internal EntityData(string entityId, string entityName, IDimensionCollection dimensions, string[] entityDimensions, HealthEntityMetric health, PerfEntityMetric perf)
	{
		EntityName = entityName;
		EntityId = entityId;
		_dimensions = dimensions;
		_entityDimensions = entityDimensions ?? new string[0];
		_health = health;
		_perf = perf;
		Perf.Start();
	}

	public void UpdateDimension(string name, string value)
	{
		_dimensions.UpdateDimension(name, value);
	}

	public bool TryUpdateDimension(string name, string value)
	{
		return _dimensions.TryUpdateDimension(name, value);
	}

	public void RegisterMetric(IEntityMetric metric)
	{
		if (_metrics.ContainsKey(metric.Name))
		{
			throw new ArgumentException($"A metric with name '{metric.Name}' has already been registered");
		}
		_metrics[metric.Name] = metric;
	}

	public T GetMetric<T>(string name) where T : class, IEntityMetric
	{
		IEntityMetric value = null;
		if (!Metrics.TryGetValue(name, out value))
		{
			throw new ArgumentException($"No metric with name {name} exists for entity '{Health.Name}'!");
		}
		return (value as T) ?? throw new ArgumentException($"Metric '{name}' was requested as type {typeof(T)} but is actually type {value.GetType()}");
	}

	public bool TryGetMetric<T>(string name, out T metric) where T : class, IEntityMetric
	{
		IEntityMetric value = null;
		metric = (Metrics.TryGetValue(name, out value) ? (value as T) : null);
		return metric != null;
	}

	public void RecordErrors(params string[] errorIds)
	{
		Health.RecordErrors(errorIds);
	}

	public void RecordErrors(params ErrorData[] errors)
	{
		Health.RecordErrors(errors);
	}

	public bool EndEntityAndRecordData(IEntityDataRecorder recorder)
	{
		bool num = Interlocked.Exchange(ref _complete, 1) == 0;
		if (num)
		{
			Perf.End();
			recorder.Record(this);
			return num;
		}
		Log.TraceTag(37888026u, (LogCategory)913, Log.Level.Info, $"Not ending entity {EntityName} with id {EntityId} because it is already completed.");
		return num;
	}
}
