using System.IO;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorLogDestinations
{
	private bool toConsole;

	private string toFile;

	private bool toULS;

	private SPLog toSPLog;

	internal static string DefaultLogFile = Path.GetTempPath() + "SPDataSourceMigratorLog.log";

	internal bool ToConsole
	{
		get
		{
			return toConsole;
		}
		set
		{
			toConsole = value;
		}
	}

	internal string ToFile
	{
		get
		{
			return toFile;
		}
		set
		{
			toFile = value;
		}
	}

	internal bool ToULS
	{
		get
		{
			return toULS;
		}
		set
		{
			toULS = value;
		}
	}

	internal SPLog ToSPLog
	{
		get
		{
			return toSPLog;
		}
		set
		{
			toSPLog = value;
		}
	}

	internal SPDataSourceMigratorLogDestinations()
	{
		toConsole = false;
		toFile = null;
		toFile = null;
		toULS = true;
		toSPLog = null;
	}
}
