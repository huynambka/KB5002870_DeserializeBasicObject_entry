using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class AssignmentIntersectedCalendars : IntersectedCalendars
{
	private AssnCntr assnCntr;

	private AssnNode assnNode;

	protected override bool IgnoreSecondaryCalendar
	{
		set
		{
			assnNode.SetInternalIgnoreResourceCalendar(assnCntr, value);
			((IntersectedCalendars)this).IgnoreSecondaryCalendar = value;
		}
	}

	public AssignmentIntersectedCalendars(CalendarFunctionality primaryCalendar, CalendarFunctionality secondaryCalendar, AssnCntr assnCntr, AssnNode assnNode)
		: base(primaryCalendar, secondaryCalendar)
	{
		ULS.ShipAssertTag(926316337u, ULSCat.msoulscat_PS_ProjectOperations, assnCntr != null && assnNode != null);
		this.assnCntr = assnCntr;
		this.assnNode = assnNode;
	}
}
