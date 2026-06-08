using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class ExcelHostSettings : AppHostSettings
{
	protected override string FavIconFileName => "FavIcon_Excel.ico";

	public override string ViewerQuerystringParams => "?";

	public override string ViewerPathAndPage => "/x/_layouts/xlviewerinternal.aspx";

	public ExcelHostSettings(string commonResourceFolder)
		: base(HostWacApplication.Excel, commonResourceFolder)
	{
	}

	public ExcelHostSettings(string commonResourceFolder, string favIconFolder)
		: base(HostWacApplication.Excel, commonResourceFolder, favIconFolder)
	{
	}

	public override string AppName(RegionalSettings regionalInfo)
	{
		return "Microsoft Excel Online";
	}
}
