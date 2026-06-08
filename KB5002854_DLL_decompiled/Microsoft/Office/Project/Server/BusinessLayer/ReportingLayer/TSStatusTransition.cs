using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal struct TSStatusTransition
{
	private TimesheetEnum.Status StartStatus;

	private TimesheetEnum.Status EndStatus;

	public TSStatusTransition(TimesheetEnum.Status start, TimesheetEnum.Status end)
	{
		StartStatus = start;
		EndStatus = end;
	}

	public static bool operator ==(TSStatusTransition st1, TSStatusTransition st2)
	{
		if (object.ReferenceEquals(st1, st2))
		{
			return true;
		}
		if ((object)st1 == null || (object)st2 == null)
		{
			return false;
		}
		if (st1.StartStatus.Equals(st2.StartStatus))
		{
			return st1.EndStatus.Equals(st2.EndStatus);
		}
		return false;
	}

	public static bool operator !=(TSStatusTransition st1, TSStatusTransition st2)
	{
		return !(st1 == st2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		TSStatusTransition tSStatusTransition = (TSStatusTransition)obj;
		if (StartStatus.Equals(tSStatusTransition.StartStatus))
		{
			return EndStatus.Equals(tSStatusTransition.EndStatus);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return System.Convert.ToInt32(StartStatus) * 10 + System.Convert.ToInt32(EndStatus);
	}
}
