using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public abstract class TimeScaleClass
{
	[ClientCallableType(ServerTypeId = "EE543539-5482-49E9-936E-53D3929CB03F")]
	public enum TimeScale : short
	{
		Days = 3,
		Weeks,
		Months,
		Quarters,
		Years
	}
}
