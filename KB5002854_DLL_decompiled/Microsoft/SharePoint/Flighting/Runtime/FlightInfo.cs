using System;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class FlightInfo
{
	public string Name { get; private set; }

	public string NumberLine { get; private set; }

	public FlightStatus Status { get; private set; }

	public FlightInfo(string name, string numberLine, FlightStatus status)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("name is null or white space");
		}
		Name = name;
		NumberLine = numberLine;
		Status = status;
	}
}
