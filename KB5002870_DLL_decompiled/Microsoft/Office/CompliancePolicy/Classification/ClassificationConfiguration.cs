using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Classification;

public sealed class ClassificationConfiguration
{
	private class ReadOnlyClassificationPropertyBag : IPropertyBag
	{
		private const int ComOK = 0;

		private const int ComFAIL = -2147467259;

		private Dictionary<string, object> properties;

		internal ReadOnlyClassificationPropertyBag(Dictionary<string, object> properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.properties = properties;
		}

		public int Read(string propertyName, ref object propertyValue, IErrorLog errorLog)
		{
			if (properties.ContainsKey(propertyName))
			{
				propertyValue = properties[propertyName];
				return 0;
			}
			return -2147467259;
		}

		public int Write(string propertyName, ref object propertyValue)
		{
			throw new NotSupportedException();
		}
	}

	private const int DefaultPerformanceMonitorPollPeriod = 60000;

	private Dictionary<string, object> properties;

	private IPropertyBag propertyBag;

	public int? MaxRulePackageCacheCount
	{
		get
		{
			return (int?)RetrievePropertyHelper("MaxRulePackageCacheCount");
		}
		set
		{
			SetPropertyHelper("MaxRulePackageCacheCount", value);
		}
	}

	public int? MaxRulePackageCacheStorage
	{
		get
		{
			return (int?)RetrievePropertyHelper("MaxRulePackageCacheStorage");
		}
		set
		{
			SetPropertyHelper("MaxRulePackageCacheStorage", value);
		}
	}

	public int? PerformanceMonitorPollPeriod
	{
		get
		{
			return (int?)RetrievePropertyHelper("PerformanceMonitorPollPeriod");
		}
		set
		{
			SetPropertyHelper("PerformanceMonitorPollPeriod", value);
		}
	}

	public int? RulePackageCachePollPeriod
	{
		get
		{
			return (int?)RetrievePropertyHelper("RulePackageCachePollPeriod");
		}
		set
		{
			SetPropertyHelper("RulePackageCachePollPeriod", value);
		}
	}

	public int? RulePackageCacheRetrievalWaitTime
	{
		get
		{
			return (int?)RetrievePropertyHelper("RulePackageCacheRetrievalWaitTime");
		}
		set
		{
			SetPropertyHelper("RulePackageCacheRetrievalWaitTime", value);
		}
	}

	public string TraceSessionId
	{
		get
		{
			return (string)RetrievePropertyHelper("TraceSessionId");
		}
		set
		{
			SetPropertyHelper("TraceSessionId", value);
		}
	}

	public int? TraceSessionLevel
	{
		get
		{
			return (int?)RetrievePropertyHelper("TraceSessionLevel");
		}
		set
		{
			SetPropertyHelper("TraceSessionLevel", value);
		}
	}

	public bool? UseLazyRegexCompilation
	{
		get
		{
			return (bool?)RetrievePropertyHelper("UseLazyRegexCompilation");
		}
		set
		{
			SetPropertyHelper("UseLazyRegexCompilation", value);
		}
	}

	public bool? UseMemoryToImprovePerformance
	{
		get
		{
			return (bool?)RetrievePropertyHelper("UseMemoryToImprovePerformance");
		}
		set
		{
			SetPropertyHelper("UseMemoryToImprovePerformance", value);
		}
	}

	internal IPropertyBag PropertyBag => propertyBag;

	public ClassificationConfiguration()
	{
		properties = new Dictionary<string, object>();
		propertyBag = new ReadOnlyClassificationPropertyBag(properties);
	}

	public void EnablePerformanceCollection()
	{
		PerformanceMonitorPollPeriod = 60000;
		propertyBag = new ReadOnlyClassificationPropertyBag(properties);
	}

	private object RetrievePropertyHelper(string propertyName)
	{
		if (properties.ContainsKey(propertyName))
		{
			return properties[propertyName];
		}
		return null;
	}

	private void SetPropertyHelper(string propertyName, object value)
	{
		if (value == null && properties.ContainsKey(propertyName))
		{
			properties.Remove(propertyName);
		}
		else
		{
			properties[propertyName] = value;
		}
	}
}
