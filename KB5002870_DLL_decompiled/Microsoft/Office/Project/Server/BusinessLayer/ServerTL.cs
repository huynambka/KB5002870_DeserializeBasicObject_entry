using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ServerTL
{
	internal const string XmlBarTaskTag = "t";

	internal const string XmlCalloutTag = "ft";

	internal const string XmlMilestoneTag = "m";

	internal const string XmlWinprojSrc = "0";

	internal const string XmlWssListSrc = "1";

	public static readonly Guid ServerTimelineUID = new Guid("778AE485-6C78-4D31-99B4-B5FFFF503C17");

	internal static readonly Guid ProjectCenterUID = new Guid("38DD25C2-55F1-43FB-BC7B-E3E8F10A0314");

	internal static readonly Guid SchedWebPartUID = new Guid("4D890797-9076-43B6-9444-0087C146E7B2");

	public static List<Guid> supportedTimelines = new List<Guid> { ProjectCenterUID, SchedWebPartUID };
}
