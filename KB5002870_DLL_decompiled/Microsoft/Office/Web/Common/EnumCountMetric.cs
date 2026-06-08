using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class EnumCountMetric : Metric
{
	private Type _enumType;

	private Dictionary<int, uint> _enumCounts;

	public override uint this[Enum enumValue]
	{
		get
		{
			int key = Convert.ToInt32(enumValue);
			if (!_enumCounts.TryGetValue(key, out var value))
			{
				value = 0u;
				_enumCounts[key] = 0u;
			}
			CheckType(enumValue);
			return value;
		}
		set
		{
			CheckType(enumValue);
			_enumCounts[Convert.ToInt32(enumValue)] = value;
		}
	}

	private void CheckType(Enum enumKey)
	{
		if (_enumType == null)
		{
			_enumType = enumKey.GetType();
		}
	}

	public EnumCountMetric(MetricId name)
		: base(name)
	{
		_enumCounts = new Dictionary<int, uint>();
	}

	public override string SummaryForLogging()
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			foreach (KeyValuePair<int, uint> enumCount in _enumCounts)
			{
				if (_enumType == null)
				{
					stringBuilder.AppendFormat("{{{0}: {1}}}", enumCount.Key, enumCount.Value);
				}
				else
				{
					stringBuilder.AppendFormat("{{{0}: {1}}}", Enum.GetName(_enumType, enumCount.Key), enumCount.Value);
				}
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(2925716u, (LogCategory)704, ex, "");
		}
		return $"[{base.Id}: {stringBuilder}] ";
	}
}
