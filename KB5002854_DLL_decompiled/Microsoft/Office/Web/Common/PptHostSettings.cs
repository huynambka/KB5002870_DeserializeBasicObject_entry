using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class PptHostSettings : AppHostSettings
{
	protected override string FavIconFileName => "FavIcon_PPT.ico";

	public override string ViewerQuerystringParams => "?PowerPointView=ReadingView&";

	public override string ViewerPathAndPage => "/p/PowerPointFrame.aspx";

	public PptHostSettings(string commonResourceFolder)
		: base(HostWacApplication.PowerPoint, commonResourceFolder)
	{
	}

	public PptHostSettings(string commonResourceFolder, string favIconFolder)
		: base(HostWacApplication.PowerPoint, commonResourceFolder, favIconFolder)
	{
	}

	public override string AppName(RegionalSettings regionalInfo)
	{
		return AApplication.GetResourceString("PowerPointWebCompanionFull", regionalInfo.UICultureForResx);
	}
}
