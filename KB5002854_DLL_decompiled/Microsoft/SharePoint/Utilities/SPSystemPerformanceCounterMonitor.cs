using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSystemPerformanceCounterMonitor : SPSystemPerformanceMonitor
{
	internal const string s_PROCESS_NAME_KEY = "PROCESS_NAME";

	internal const string s_IISSITE_NAME_KEY = "IISSITE_NAME";

	private SPPerformanceCounterMonitorInternal m_SystemCounter;

	private string m_Instance = string.Empty;

	private string m_Object = string.Empty;

	private string m_Counter = string.Empty;

	private string m_Computer = string.Empty;

	private string m_Name = string.Empty;

	private float m_LastValue;

	private string m_CounterError = string.Empty;

	private SPHealthScoreCalculator m_HealthScoreCalculator;

	internal DateTime UpdateTime
	{
		get
		{
			if (m_SystemCounter != null)
			{
				return m_SystemCounter.UpdateTime;
			}
			return DateTime.MinValue;
		}
	}

	public override object LastValue => m_LastValue;

	internal SPHealthScoreCalculator HealthScoreCalculator
	{
		get
		{
			return m_HealthScoreCalculator;
		}
		set
		{
			m_HealthScoreCalculator = value;
		}
	}

	internal int HealthScore
	{
		get
		{
			if (m_HealthScoreCalculator == null || !string.IsNullOrEmpty(m_CounterError))
			{
				return 0;
			}
			float num = (float)LastValue;
			return m_HealthScoreCalculator.CalculateScore(num);
		}
	}

	internal string RelativeInstance
	{
		get
		{
			string text = m_Instance;
			if (text != null)
			{
				if (m_Instance.Equals("PROCESS_NAME", StringComparison.InvariantCulture))
				{
					text = SPSecurity.ProcessName;
				}
				else if (m_Instance.Equals("IISSITE_NAME", StringComparison.InvariantCulture))
				{
					text = SPPerformanceCounterAgent.GetInstanceName();
				}
			}
			return text;
		}
	}

	internal SPPerformanceCounterMonitorInternal InternalCounter => m_SystemCounter;

	public override string Computer
	{
		get
		{
			if (string.IsNullOrEmpty(m_Computer))
			{
				m_Computer = Environment.MachineName;
			}
			return m_Computer;
		}
	}

	public string Category => m_Object;

	public string Counter => m_Counter;

	public string CounterError => m_CounterError;

	public string Instance => m_Instance;

	public override string Name
	{
		get
		{
			if (string.IsNullOrEmpty(m_Name))
			{
				m_Name = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}{3}{4}:", m_Computer, m_Object, m_Counter, string.IsNullOrEmpty(RelativeInstance) ? string.Empty : "\\", RelativeInstance);
			}
			return m_Name;
		}
	}

	public override object Value
	{
		get
		{
			float num = 0f;
			if (m_SystemCounter != null)
			{
				try
				{
					num = (m_LastValue = ((!(m_SystemCounter.Instance == "*")) ? ((float)m_SystemCounter.NextValue) : ((float)m_SystemCounter.GetValueForSpecificInstance(RelativeInstance.ToUpperInvariant()))));
					m_CounterError = string.Empty;
				}
				catch (Exception ex)
				{
					m_CounterError = ex.Message;
				}
			}
			else
			{
				try
				{
					m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(m_Computer, m_Object, m_Counter, RelativeInstance);
					num = (m_LastValue = (float)m_SystemCounter.NextValue);
					m_CounterError = string.Empty;
				}
				catch (Exception ex2)
				{
					m_CounterError = ex2.Message;
				}
			}
			return num;
		}
	}

	public override string Description => Name;

	public override bool ValueIsExcessive => HealthScore >= 10;

	public override string DiagnosticData => ToString();

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor)
		{
			result = Name.Equals(sPSystemPerformanceCounterMonitor.Name, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	public override string RenderValueForWeb()
	{
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(Value.ToString()));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1} at {2}", new object[3]
		{
			Name,
			LastValue,
			UpdateTime.ToLongTimeString()
		});
	}

	private SPSystemPerformanceCounterMonitor()
	{
	}

	public SPSystemPerformanceCounterMonitor(string category, string counter)
		: this(category, counter, string.Empty)
	{
	}

	public SPSystemPerformanceCounterMonitor(string category, string counter, string instance)
		: this(Environment.MachineName, category, counter, instance)
	{
	}

	public SPSystemPerformanceCounterMonitor(string computer, string category, string counter, string instance)
	{
		if (category == null || counter == null)
		{
			throw new ArgumentNullException();
		}
		m_Computer = ((computer == null) ? Environment.MachineName : computer);
		m_Object = category;
		m_Counter = counter;
		m_Instance = ((instance == null) ? string.Empty : instance);
		try
		{
			m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(m_Computer, m_Object, m_Counter, RelativeInstance);
		}
		catch (Exception ex)
		{
			m_CounterError = ex.Message;
			m_SystemCounter = null;
		}
	}

	public SPSystemPerformanceCounterMonitor(string computer, string category, string counter, SPSystemPerformanceCounterRelativeInstance instanceEnum)
	{
		switch (instanceEnum)
		{
		case SPSystemPerformanceCounterRelativeInstance.RelativeProcess:
			m_Instance = "PROCESS_NAME";
			break;
		case SPSystemPerformanceCounterRelativeInstance.RelativeWebSite:
			m_Instance = "IISSITE_NAME";
			break;
		}
		m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(m_Computer, m_Object, m_Counter, RelativeInstance);
	}

	public SPSystemPerformanceCounterMonitor(SPPerformanceMonitorCreationData creationData)
		: this(creationData.Category, creationData.Counter, creationData.Instance)
	{
	}
}
