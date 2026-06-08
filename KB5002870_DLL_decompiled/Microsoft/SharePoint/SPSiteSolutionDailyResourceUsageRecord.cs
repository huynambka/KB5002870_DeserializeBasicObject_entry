using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSolutionDailyResourceUsageRecord
{
	private Guid m_SolutionId;

	private Guid m_ResourceId;

	private int m_DaysAgo;

	private int m_SampleCount;

	private double m_ResourceUsage;

	public Guid SolutionId
	{
		get
		{
			return m_SolutionId;
		}
		set
		{
			m_SolutionId = value;
		}
	}

	public Guid ResourceId
	{
		get
		{
			return m_ResourceId;
		}
		set
		{
			m_ResourceId = value;
		}
	}

	public int DaysAgo
	{
		get
		{
			return m_DaysAgo;
		}
		set
		{
			m_DaysAgo = value;
		}
	}

	public int SampleCount
	{
		get
		{
			return m_SampleCount;
		}
		set
		{
			m_SampleCount = value;
		}
	}

	public double ResourceUsage
	{
		get
		{
			return m_ResourceUsage;
		}
		set
		{
			m_ResourceUsage = value;
		}
	}
}
