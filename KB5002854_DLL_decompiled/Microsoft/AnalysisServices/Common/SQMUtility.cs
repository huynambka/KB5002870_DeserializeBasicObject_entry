using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

public static class SQMUtility
{
	public const uint DATAPOINT_GMAddinNoOfTablesLoaded = 536u;

	public const uint DATAPOINT_GMAddinAvgRowsPerTable = 534u;

	public const uint DATAPOINT_GMAddinNoOfDataSources = 537u;

	public const uint DATAPOINT_GMAddinNoOfPivotTables = 538u;

	public const uint DATAPOINT_GMAddinDataSourceType = 535u;

	public const uint DATAPOINT_GMAddinWorkbookSize = 541u;

	public const uint DATAPOINT_GMAddinAvgColumnsPerTable = 540u;

	public const uint DATAPOINT_GMAddinPowerPivotLoaded = 691u;

	private static DataPoint.SessionName sessionName;

	private static SQM sqm;

	public static long NoOfRowsImported { get; set; }

	public static int NoOfColumnsImported { get; set; }

	public static int NoOfTablesImported { get; set; }

	static SQMUtility()
	{
		sessionName = DataPoint.SessionName.GeminiXLAddin;
	}

	private static void SetDefaultProperties()
	{
		sqm.SQMServerName = "http://sqm.microsoft.com/sqm/SQLServer/sqmserver.dll";
		sqm.DataFileExtension = "sqm";
		sqm.CompanyName = "Microsoft";
		sqm.ProductName = "Microsoft SQL Server";
		sqm.CustomerFeedbackRegistryEntry = "CustomerFeedback";
		sqm.MSFTInternalRegistryEntry = "MSFTInternal";
		sqm.DatabaseFileName = "Gemini";
		sqm.ProductVersion = "130";
		sqm.InitialDelay = 45000;
		sqm.BalloonTimeoutDelay = 180000;
		sqm.PostUploadDelay = 600000;
		sqm.MaxBalloonCaptionLength = 63;
		sqm.TrayNotificationCaption = SRCommon.SQMTrayNotificationCaption;
		sqm.TrayNotificationText = SRCommon.SQMTrayNotificationText;
		try
		{
			sqm.DataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), sqm.CompanyName + "\\" + sqm.ProductName + "\\" + sqm.ProductVersion + "\\");
		}
		catch (ArgumentException)
		{
		}
	}

	public static void InitializeSQMSession(CultureInfo uiCulture, string sqmPath, CustomOrderedDictionary customCEIPRegKeyValues)
	{
		InitializeSQMSession(uiCulture, sqmPath, customCEIPRegKeyValues, showNotifyIcon: true);
	}

	public static void InitializeSQMSession(CultureInfo uiCulture, string sqmPath, CustomOrderedDictionary customCEIPRegKeyValues, bool showNotifyIcon)
	{
		try
		{
			SQMAPI.LoadSqmLibrary(sqmPath);
			sqm = SQMAPI.InitializeSQMSession(sessionName, showNotifyIcon);
			SetDefaultProperties();
			sqm.SetUserPreferenceRegKeyValues(customCEIPRegKeyValues);
			sqm.InitalizeSQM();
			SetSQMDataPoint(48u, 5u);
			sqm.UICulture = uiCulture;
			sqm.CEPUrl = string.Format(CultureInfo.InvariantCulture, "http://www.microsoft.com/products/ceip/{0}/default.mspx", uiCulture.Name);
		}
		catch (Exception)
		{
		}
	}

	public static void InitializeSQMSession(CultureInfo uiCulture, string sqmPath)
	{
		InitializeSQMSession(uiCulture, sqmPath, null);
	}

	public static void SetSQMDataPoint(uint dataPoint, uint value)
	{
		if (sqm == null)
		{
			return;
		}
		try
		{
			SQMAPI.SetSqmDataPoint(sessionName, dataPoint, value);
		}
		catch (Exception)
		{
		}
	}

	public static void SetIncrementDataPoint(uint dataPoint, uint value)
	{
		if (sqm == null)
		{
			return;
		}
		try
		{
			SQMAPI.IncrementSqmDataPoint(sessionName, dataPoint, value);
		}
		catch (Exception)
		{
		}
	}

	public static void CloseSession()
	{
		try
		{
			SQMAPI.CloseSQMSession(sessionName);
			sqm = null;
			EndSQMLibrary();
		}
		catch (Exception)
		{
		}
	}

	public static void EndSQMLibrary()
	{
		try
		{
			SQMAPI.FreeSqmLibrary();
		}
		catch (Exception)
		{
		}
	}

	public static void ShowSettingsDialog(IWin32Window owner, bool isOfficeBasedHost)
	{
		if (sqm == null)
		{
			return;
		}
		try
		{
			sqm.ShowSettingsDialog(owner, isOfficeBasedHost);
		}
		catch (Exception)
		{
		}
	}

	public static void ShowSettingsDialog(IWin32Window owner)
	{
		ShowSettingsDialog(owner, isOfficeBasedHost: false);
	}
}
