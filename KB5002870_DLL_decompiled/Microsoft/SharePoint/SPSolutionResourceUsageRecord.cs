using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionResourceUsageRecord
{
	private Guid m_SiteId;

	private Guid m_SolutionId;

	private Guid m_ResourceId;

	private DateTime m_StartTime;

	private DateTime m_EndTime;

	private int m_SampleCount;

	private double m_ResourceUsage;

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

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

	public DateTime StartTime
	{
		get
		{
			return m_StartTime;
		}
		set
		{
			m_StartTime = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return m_EndTime;
		}
		set
		{
			m_EndTime = value;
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

	public SPSolutionResourceUsageRecord()
	{
		m_SiteId = Guid.Empty;
		m_SolutionId = Guid.Empty;
		m_ResourceId = Guid.Empty;
		m_StartTime = new DateTime(0L);
		m_EndTime = new DateTime(0L);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SiteId = ");
		stringBuilder.Append(SiteId);
		stringBuilder.Append(", SolutionId = ");
		stringBuilder.Append(SolutionId);
		stringBuilder.Append(", ResourceId = ");
		stringBuilder.Append(ResourceId);
		SPUserCodeService local = SPUserCodeService.Local;
		if (local != null && local.ResourceMeasures != null)
		{
			SPResourceMeasure sPResourceMeasure = local.ResourceMeasures[ResourceId];
			if (sPResourceMeasure != null)
			{
				stringBuilder.Append(" (");
				stringBuilder.Append(sPResourceMeasure.Name);
				stringBuilder.Append(")");
			}
		}
		stringBuilder.Append(", StartTime = ");
		stringBuilder.Append(StartTime);
		stringBuilder.Append(", EndTime = ");
		stringBuilder.Append(EndTime);
		stringBuilder.Append(", SampleCount = ");
		stringBuilder.Append(SampleCount);
		stringBuilder.Append(", ResourceUsage = ");
		stringBuilder.Append(ResourceUsage);
		return stringBuilder.ToString();
	}
}
