using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public abstract class AEntityMetricWithLock : AEntityMetric
{
	private object _locker = new object();

	protected AEntityMetricWithLock(string name)
		: base(name)
	{
	}

	[OnDeserializing]
	private void CreateLockOnDeserializing(StreamingContext context)
	{
		_locker = new object();
	}

	protected void ExecuteActionInLock(Action callback)
	{
		lock (_locker)
		{
			callback();
		}
	}

	protected T ExecuteFunctionInLock<T>(Func<T> callback)
	{
		lock (_locker)
		{
			return callback();
		}
	}
}
