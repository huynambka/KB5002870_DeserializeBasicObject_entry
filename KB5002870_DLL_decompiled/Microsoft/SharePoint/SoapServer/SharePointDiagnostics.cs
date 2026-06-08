using System;
using System.ComponentModel;
using System.Web.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/diagnostics/", Description = "SharePoint Diagnostics Web Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class SharePointDiagnostics : GenericService
{
	private IContainer components;

	private static bool IsUserAuthenticated => SPUtilityInternal.IsUserAuthenticated;

	private static int Delay => SPDiagnosticsService.Local.ScriptErrorReportingDelay;

	private static bool RequireAuth => SPDiagnosticsService.Local.ScriptErrorReportingRequireAuth;

	private static bool Enabled => SPDiagnosticsService.Local.ScriptErrorReportingEnabled;

	public SharePointDiagnostics()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[WebMethod]
	public string SendClientScriptErrorReport(string message, string file, int line, string client, string stack, string team, string originalFile)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (message == null)
			{
				message = string.Empty;
			}
			if (file == null)
			{
				file = string.Empty;
			}
			if (client == null)
			{
				client = string.Empty;
			}
			if (stack == null)
			{
				stack = string.Empty;
			}
			if (team == null)
			{
				team = string.Empty;
			}
			if (originalFile == null)
			{
				originalFile = string.Empty;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(1630550068u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "Message: " + message);
				ULS.SendTraceTag(1630550069u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "File: " + file);
				ULS.SendTraceTag(1630550070u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "Line: " + line);
				ULS.SendTraceTag(1630550071u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "Client: " + client);
				ULS.SendTraceTag(1630550072u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "Stack: " + stack);
				ULS.SendTraceTag(1630550073u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "TeamName: " + team);
				ULS.SendTraceTag(1630550113u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "OriginalFileName: " + originalFile);
			}
			if (!Enabled || (RequireAuth && !IsUserAuthenticated))
			{
				ULS.SendTraceTag(1630550114u, (ULSCatBase)(object)ULSCat.msoulscat_ULS, (ULSTraceLevel)100, "Will not send report to Watson because reporting is disabled or user is not authenticated.");
				return null;
			}
			ClientScriptExceptionParams val = default(ClientScriptExceptionParams);
			if (string.IsNullOrEmpty(team))
			{
				val.ProductName = "UNKNOWN";
			}
			else
			{
				val.ProductName = team;
			}
			val.ProductVersion = SPVersion.FullBuildVersion;
			val.ErrorMessage = message;
			val.ErrorFile = file;
			val.ErrorColumn = 0;
			val.ErrorLine = line;
			val.ClientInfo = client;
			val.CallStack = stack;
			val.Delay = Delay;
			val.OriginalFileName = originalFile;
			string[] array = ULS.SendClientScriptWatsonException(val);
			if (array == null)
			{
				return null;
			}
			return string.Join("\n", array);
		}
		catch (Exception ex)
		{
			Globals.DebugWrite2Log(ex);
			throw SoapServerException.HandleException(ex);
		}
	}
}
