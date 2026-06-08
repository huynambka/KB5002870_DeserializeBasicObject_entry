using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web;
using Common;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.Web.Common.AppSettingsProviders;
using Microsoft.Office.Web.Common.Async;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.WebAppsPortal;
using Microsoft.Online.BOX.Shell;
using Microsoft.Online.BOX.UI.Shell;

namespace Microsoft.Office.Web.Common.WebService;

public sealed class O365ShellServiceProxy : HttpTaskAsyncHandler
{
	private const string DocumentQuerySignatureParameterName = "qs";

	private const string O365ShellServiceUrlSetting = "O365ShellServiceUrl";

	private const string O365ShellServiceCertificateName = "WAC2O365Shell";

	private const string OfficeAppTypeParameterName = "at";

	public override bool IsReusable => false;

	public override async Task ProcessRequestAsync(HttpContext context)
	{
		Log.TraceTag(6370522u, (LogCategory)489, Log.Level.Verbose, "Processing request in O365 Shell Service Proxy");
		await ProcessRequestInternalAsync(context);
	}

	private async Task ProcessRequestInternalAsync(HttpContext context)
	{
		Log.TraceTag(6370523u, (LogCategory)489, Log.Level.Verbose, "ProcessRequestInternalAsync in O365 Shell Service Proxy called");
		BaseUser baseUserAndValidate = GetBaseUserAndValidate(context);
		if (baseUserAndValidate == null)
		{
			Log.TraceTag(6410517u, (LogCategory)489, Log.Level.Verbose, "Cannot get valid base user from the request. Returning HTTP status: 400.");
			context.Response.StatusCode = 400;
			context.ApplicationInstance.CompleteRequest();
		}
		BaseDocument baseDocumentAndCheckFile = GetBaseDocumentAndCheckFile(context, baseUserAndValidate);
		if (baseDocumentAndCheckFile == null)
		{
			Log.TraceTag(6410518u, (LogCategory)489, Log.Level.Verbose, "Cannot get valid base document from the request. Returning HTTP status: 400.");
			context.Response.StatusCode = 400;
			context.ApplicationInstance.CompleteRequest();
		}
		NavBarMainLinkID navBarMainLinkId = GetNavBarMainLinkId(context);
		ShellServiceInformation shellServiceInformation;
		using (PerfMeasurementFactory.StartNew((PerfMeasurementId)128))
		{
			shellServiceInformation = await RequestO365ShellInfoAsync(baseDocumentAndCheckFile, baseUserAndValidate, navBarMainLinkId);
		}
		Log.TraceTag(6370525u, (LogCategory)489, Log.Level.Verbose, "Preparing response.");
		if (shellServiceInformation == null)
		{
			Log.TraceTag(6410519u, (LogCategory)489, Log.Level.Warning, "Response from O365 Shell Service is null. Returning HTTP status: 500.");
			context.Response.StatusCode = 500;
			context.ApplicationInstance.CompleteRequest();
		}
		Log.TraceTag(6370526u, (LogCategory)489, Log.Level.Verbose, "Sending response.");
		MsoSpHttpUtility.AddCommonContentHeaders(context.ApplicationInstance.Context.Response);
		context.Response.ContentType = "application/json; charset=utf-8";
		context.Response.Output.Write(shellServiceInformation.Serialize());
		context.Response.StatusCode = 200;
		context.ApplicationInstance.CompleteRequest();
		Log.TraceTag(6370527u, (LogCategory)489, Log.Level.Verbose, "ProcessRequestInternalAsync completed.");
	}

	private BaseUser GetBaseUserAndValidate(HttpContext context)
	{
		BaseUser baseUser = IdentityEnvironment.UserAdapter.GetBaseUser(context);
		Canary.ValidateAndRenew(context, baseUser);
		return baseUser;
	}

	private BaseDocument GetBaseDocumentAndCheckFile(HttpContext context, BaseUser user)
	{
		string querySignature = context.Request.QueryString["qs"];
		BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromQuerySignature(querySignature);
		BaseDocumentCache.Instance.CheckBaseDocument(baseDocument, user, requiresVersion: false);
		return baseDocument;
	}

	private async Task<ShellServiceInformation> RequestO365ShellInfoAsync(BaseDocument document, BaseUser user, NavBarMainLinkID navBarLinkId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (document == null || !UnifiedHeaderAppSettingsProvider.UseO365ShellService(document))
		{
			Log.TraceTag(6410520u, (LogCategory)489, Log.Level.Warning, "Not getting Shell Info from O365 Shell Service.");
			return null;
		}
		if (document.Culture == null)
		{
			Log.TraceTag(6559259u, (LogCategory)489, Log.Level.Warning, "Document culture is empty.");
			return null;
		}
		if (user == null)
		{
			Log.TraceTag(6559260u, (LogCategory)489, Log.Level.Warning, "User is empty.");
			return null;
		}
		string url = GetO365ShellServiceUrl();
		if (string.IsNullOrEmpty(url))
		{
			Log.TraceTag(6559261u, (LogCategory)489, Log.Level.Warning, "O365 Shell Service URL is empty.");
			return null;
		}
		X509Certificate2 certificate;
		try
		{
			certificate = GetCertificate();
		}
		catch (Exception ex)
		{
			Log.TraceTag(6559262u, (LogCategory)489, Log.Level.Warning, "Fail to obtain certificate for O365 Shell Service call. Message: " + ex.Message);
			return null;
		}
		if (certificate == null)
		{
			Log.TraceTag(6559263u, (LogCategory)489, Log.Level.Warning, "Cannot obtain certificate for O365 Shell Service call.");
			return null;
		}
		string puid = document.HostAuthenticationId;
		if (string.IsNullOrEmpty(puid))
		{
			Log.TraceTag(6628353u, (LogCategory)489, Log.Level.Warning, "Cannot obtain the user id from the document.");
			return null;
		}
		string userPrincipalName = document.UserPrincipalName;
		if (string.IsNullOrEmpty(userPrincipalName))
		{
			Log.TraceTag(6628354u, (LogCategory)489, Log.Level.Warning, "Cannot obtain the principal user name from the document.");
			return null;
		}
		ShellServiceProxyResponse val = await AsyncCorrelationHelper.RunInBackground(() => O365ShellService.GetO365ShellSerivceInfo(url, certificate, document.Culture.Name, puid, userPrincipalName, true, Log.CorrelationGet().ToString(), (WorkloadAuthenticationId)19, navBarLinkId));
		return new ShellServiceInformation
		{
			CssUrl = val.CssUrl,
			JsUrl = val.JsUrl,
			NavBarDataJson = val.NavBarDataJson
		};
	}

	private NavBarMainLinkID GetNavBarMainLinkId(HttpContext context)
	{
		string text = context.Request.QueryString["at"];
		if (Enum.TryParse<OfficeAppType>(text, ignoreCase: true, out var result))
		{
			switch (result)
			{
			case OfficeAppType.Word:
				return (NavBarMainLinkID)27;
			case OfficeAppType.Excel:
				return (NavBarMainLinkID)28;
			case OfficeAppType.PowerPoint:
				return (NavBarMainLinkID)29;
			case OfficeAppType.OneNote:
				return (NavBarMainLinkID)30;
			case OfficeAppType.Visio:
				return (NavBarMainLinkID)60;
			default:
				Log.TraceTag(24651154u, (LogCategory)489, Log.Level.Warning, "Unexpected Document ApplicationId: " + result);
				return (NavBarMainLinkID)0;
			}
		}
		Log.TraceTag(25260233u, (LogCategory)489, Log.Level.Error, "Failed to parse parameter [officeAppType: {0}]", text);
		return (NavBarMainLinkID)0;
	}

	private string GetO365ShellServiceUrl()
	{
		return Config.GetClusterSpecificValue<string>("O365ShellServiceUrl", null);
	}

	private X509Certificate2 GetCertificate()
	{
		return CertificateManager.GetCertificate("WAC2O365Shell");
	}
}
