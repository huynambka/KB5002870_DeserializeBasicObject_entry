using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class WordHostSettings : AppHostSettings
{
	protected override string FavIconFileName => "FavIcon_Word.ico";

	public override string ViewerQuerystringParams => "?";

	public override string ViewerPathAndPage => "/wv/wordviewerframe.aspx";

	public WordHostSettings(string commonResourceFolder)
		: base(HostWacApplication.Word, commonResourceFolder)
	{
	}

	public WordHostSettings(string commonResourceFolder, string favIconFolder)
		: base(HostWacApplication.Word, commonResourceFolder, favIconFolder)
	{
	}

	public override string AppName(RegionalSettings regionalInfo)
	{
		return AApplication.GetResourceString("WordWebCompanionFull", regionalInfo.UICultureForResx);
	}
}
