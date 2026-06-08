using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class Assignment
{
	public enum OtherType
	{
		Regular,
		TaskOnlyWork,
		FixedCosts,
		FixedCostsAndTaskOnly,
		RegularUnassigned
	}

	[ClientCallableType(ServerTypeId = "6D28999C-2A96-4D18-9290-C6E226AC4F31")]
	public enum WorkContourType
	{
		Flat,
		BackLoaded,
		FrontLoaded,
		DoublePeak,
		EarlyPeak,
		LatePeak,
		Bell,
		Turtle,
		UserDefined
	}

	public const double OneHourOfWork = 60000.0;

	public static readonly int MIN_COST_RATETABLE = 0;

	public static readonly int MAX_COST_RATETABLE = 4;
}
