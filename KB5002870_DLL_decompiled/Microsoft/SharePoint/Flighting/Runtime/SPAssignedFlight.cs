using System.Globalization;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class SPAssignedFlight
{
	public string NumberLine { get; set; }

	public string Name { get; set; }

	public FlightStatus Status { get; set; }

	public SPAssignedFlight(string numberLine, string name, FlightStatus status)
	{
		NumberLine = numberLine;
		Name = name;
		Status = status;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Flight {0}: {1}:{2}", new object[3]
		{
			Status.ToString(),
			NumberLine,
			Name
		});
	}
}
