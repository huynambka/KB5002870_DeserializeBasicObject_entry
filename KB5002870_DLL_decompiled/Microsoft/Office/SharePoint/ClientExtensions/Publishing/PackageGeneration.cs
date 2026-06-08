using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Configuration;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

public class PackageGeneration : LayoutsPageBase
{
	private const int DATAID_BCSCLIENTOUTLOOKSYNC = 10437;

	private const int DATAID_BCSCLIENTINTEROPSP15O14 = 10439;

	protected override bool AllowAnonymousAccess => true;

	protected override void OnLoad(EventArgs e)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		SPLongOperation val = null;
		try
		{
			if (((Control)(object)this).Page.IsPostBack)
			{
				Version result = null;
				if (((Page)this).Request.QueryString["ClientVersion"] != null)
				{
					if (!Version.TryParse(((Page)this).Request.QueryString["ClientVersion"], out result))
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("InvalidQueryStringInPackageGeneration"));
					}
					try
					{
						LobiClientUtility.GetOfficeClientInfo(result);
					}
					catch
					{
						throw new ArgumentException(Resources.ResourceManager.GetString("InvalidQueryStringInPackageGeneration"));
					}
				}
				if (((Page)this).Request.QueryString["ListId"] == null)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("InvalidQueryStringInPackageGeneration"));
				}
				Guid guid = new Guid(((Page)this).Request.QueryString["ListId"]);
				SPList list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid, false);
				if (list == null)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("InvalidQueryStringInPackageGeneration"));
				}
				val = new SPLongOperation((Page)(object)this);
				val.LeadingHTML = Resources.ResourceManager.GetString("PackageGenerationLeadingText");
				val.Begin();
				if (!Publisher.IsEntitySetWithOutlookItemType(list))
				{
					throw new PublishException(Resources.ResourceManager.GetString("PublishingInvalidOutlookItemType"));
				}
				SQM.DpIncrementOne(SQMDP.DATAID_BCSCLIENTOUTLOOKSYNC);
				Publisher publisher = new Publisher(result);
				PackageInfo packageInfo = publisher.PublishSimpleSolution(((UnsecuredLayoutsPageBase)this).Web.Url, guid, null);
				string url = packageInfo.Url;
				bool isCookieBasedAuthentication = SPSecurity.AuthenticationMode != AuthenticationMode.Windows;
				string text = Resources.ResourceManager.GetString("InstallClrPromptText");
				string text2 = "https://go.microsoft.com/fwlink/?LinkId=257792";
				LobiClientInfo officeClientInfo = LobiClientUtility.GetOfficeClientInfo(result);
				if (!LobiClientUtility.IsOfficeClientVersion14(officeClientInfo))
				{
					text = string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("InstallBcsClientPreRequisitePromptText"), new object[1] { text2 });
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_BCSCLIENTINTEROPSP15O14);
				}
				string text3 = BuildClientScript(SPHttpUtility.EcmaScriptStringLiteralEncode(url.ToLowerInvariant()), isCookieBasedAuthentication, SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetVersionedString15("InstallBcsPromptText")), SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.ResourceManager.GetString("LaunchBcsInstallerErrorText")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.ResourceManager.GetString("CannotInstallOrUpdateExternalListOnClientErrorText")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.ResourceManager.GetString("CannotRunFromInternetZoneErrorText")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.ResourceManager.GetString("ClientCacheNotUpgradedErrorText")));
				if (val != null)
				{
					val.EndScript(text3);
				}
			}
			((LayoutsPageBase)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			SPUtility.TransferToErrorPage(ex.Message);
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private static string BuildClientScript(string publishedUrl, bool isCookieBasedAuthentication, string installBcsMessage, string installClrMessage, string launchBcsError, string cannotInstallNow, string cannotRunFromInternetZone, string cacheNotUpgradedError)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetJsStringFromResource());
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\nLaunchBcs('{0}', {1}, '{2}', '{3}', '{4}','{5}','{6}','{7}');", publishedUrl, isCookieBasedAuthentication.ToString().ToLower(CultureInfo.InvariantCulture), installBcsMessage, installClrMessage, launchBcsError, cannotInstallNow, cannotRunFromInternetZone, cacheNotUpgradedError));
		stringBuilder.Append("\nwindow.history.go(-2);");
		return stringBuilder.ToString();
	}

	private static string GetJsStringFromResource()
	{
		string result = string.Empty;
		Assembly assembly = typeof(PackageGeneration).Assembly;
		Stream manifestResourceStream = assembly.GetManifestResourceStream("Microsoft.Office.SharePoint.ClientExtensions.PackageGeneration.js");
		if (manifestResourceStream != null)
		{
			using StreamReader streamReader = new StreamReader(manifestResourceStream);
			result = streamReader.ReadToEnd();
		}
		else
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Could not find resource 'Microsoft.Office.SharePoint.ClientExtensions.PackageGeneration.js'");
		}
		return result;
	}
}
