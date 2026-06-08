using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPerformanceMonitorCreationData : SPAutoSerializingObject
{
	[Persisted]
	private string m_Category = string.Empty;

	[Persisted]
	private string m_Counter = string.Empty;

	[Persisted]
	private string m_Instance = string.Empty;

	[Persisted]
	private SPHealthScoreCalculator m_HealthScoreCalculator;

	public string Category => m_Category;

	public string Counter => m_Counter;

	public string Instance => m_Instance;

	public SPHealthScoreCalculator AssociatedHealthScoreCalculator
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

	public SPPerformanceMonitorCreationData()
	{
	}

	public SPPerformanceMonitorCreationData(string category, string counter, string instance, SPHealthScoreCalculator calculator)
	{
		m_Category = category;
		m_Counter = counter;
		m_Instance = instance;
		m_HealthScoreCalculator = calculator;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Category:{0}\tCounter:{1}\tInstance:{2}{3}", Category, Counter, Instance, Environment.NewLine);
	}
}
