using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public abstract class AppHostSettings
{
	public HostWacApplication App { get; private set; }

	protected abstract string FavIconFileName { get; }

	public abstract string ViewerQuerystringParams { get; }

	public abstract string ViewerPathAndPage { get; }

	private string CommonResourceFolder { get; set; }

	private string FavIconFolder { get; set; }

	public string FavIconPath => HostEnvironment.StaticContentAdapter.Resolve((FavIconFolder ?? CommonResourceFolder) + FavIconFileName);

	public abstract string AppName(RegionalSettings regionalInfo);

	protected AppHostSettings(HostWacApplication app, string commonResourceFolder)
		: this(app, commonResourceFolder, null)
	{
	}

	protected AppHostSettings(HostWacApplication app, string commonResourceFolder, string favIconFolder)
	{
		App = app;
		CommonResourceFolder = commonResourceFolder;
		FavIconFolder = favIconFolder;
	}

	public static AppHostSettings HostSettingsForApplication(HostWacApplication app, string commonResourceFolder)
	{
		return app switch
		{
			HostWacApplication.Word => new WordHostSettings(commonResourceFolder), 
			HostWacApplication.PowerPoint => new PptHostSettings(commonResourceFolder), 
			HostWacApplication.Excel => new ExcelHostSettings(commonResourceFolder), 
			_ => null, 
		};
	}
}
