using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class PerfMeasurementCollection : IPerfMeasurementCollection
{
	private readonly ConcurrentDictionary<PerfMeasurementId, IPerfMeasurement> _perfMeasurements;

	private readonly IPerfMeasurementFactory _perfMeasurementFactory;

	private readonly string _rootOperation;

	public IPerfMeasurement this[PerfMeasurementId id]
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _perfMeasurements.GetOrAdd(id, (PerfMeasurementId perfMeasurementId) => _perfMeasurementFactory.Create(perfMeasurementId, _rootOperation));
		}
		set
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			_perfMeasurements.AddOrUpdate(id, value, (PerfMeasurementId key, IPerfMeasurement oldValue) => value);
		}
	}

	public static IPerfMeasurementCollection Create(string rootOperation = null)
	{
		return new PerfMeasurementCollection(new PerfMeasurementFactory(), rootOperation);
	}

	public PerfMeasurementCollection(IPerfMeasurementFactory perfMeasurementFactory, string rootOperation = null)
	{
		_perfMeasurementFactory = perfMeasurementFactory;
		_perfMeasurements = new ConcurrentDictionary<PerfMeasurementId, IPerfMeasurement>();
		_rootOperation = rootOperation;
	}

	public IPerfMeasurementScoper GetPerfScoper(PerfMeasurementId id)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new PerfMeasurementScoper(this[id]);
	}

	public void LogPendingPerfMeasurements()
	{
		foreach (KeyValuePair<PerfMeasurementId, IPerfMeasurement> perfMeasurement in _perfMeasurements)
		{
			if (perfMeasurement.Value.DontLogOnEnd)
			{
				perfMeasurement.Value.LogToUls();
			}
		}
	}
}
