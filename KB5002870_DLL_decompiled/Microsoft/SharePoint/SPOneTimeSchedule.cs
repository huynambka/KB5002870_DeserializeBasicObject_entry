using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPOneTimeSchedule : SPSchedule
{
	private DateTime m_dt;

	public DateTime Time
	{
		get
		{
			return m_dt;
		}
		set
		{
			m_dt = value;
		}
	}

	public override string Description => SPResource.GetString("TimerJobDescOneTime");

	public SPOneTimeSchedule()
	{
		m_dt = DateTime.MinValue;
	}

	public SPOneTimeSchedule(DateTime dt)
	{
		m_dt = dt;
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		return m_dt;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return null;
	}
}
