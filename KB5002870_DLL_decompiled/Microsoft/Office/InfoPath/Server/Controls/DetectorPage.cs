using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DetectorPage : ProcessRequestPageBase, IHttpHandler, IRequiresCultureInfo
{
	bool IHttpHandler.IsReusable => false;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	protected internal override void ProcessRequestInternal(HttpContext context)
	{
		bool flag = false;
		bool flag2 = context.Request.QueryString["IsFormServerEnabled"] != null;
		bool flag3 = context.Request.QueryString["FormServerVersion"] != null;
		if (flag2 || flag3)
		{
			FormsService local = FormsService.GetLocal();
			if (local.Enabled)
			{
				SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
				SPServiceContext context2 = SPServiceContext.GetContext(val);
				if (local.IsUserFormBrowserEnablingAllowed(context2, val.SiteSubscription))
				{
					bool flag4;
					try
					{
						flag4 = InstalledSolutions.IsSupportFeaturePresent(val);
					}
					catch (InfoPathException)
					{
						flag4 = false;
					}
					if (flag4)
					{
						context.Response.Clear();
						bool flag5 = SiteAndWebCache.Fetch().IsUserLicensedForIPFS();
						if (flag2)
						{
							if (!flag5)
							{
								context.Response.Write("<server IsFormServerEnabled = 'true' IsUserLicensed = 'false' />");
							}
							else
							{
								context.Response.Write("<server IsFormServerEnabled = 'true' />");
							}
						}
						else
						{
							int num = 16;
							context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<server FormServerVersion = '{0}' {1}/>", new object[2]
							{
								num,
								flag5 ? string.Empty : "IsUserLicensed = 'false' "
							}));
						}
						flag = true;
					}
				}
			}
		}
		else
		{
			FormServerPageQueryParameters formServerPageQueryParameters;
			try
			{
				formServerPageQueryParameters = new FormServerPageQueryParameters(context.Request);
			}
			catch (InfoPathLocalizedException ex2)
			{
				ULS.SendTraceTag(1831874675u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Handled an error when rendering DetectorPage: {0}", ex2.Message);
				context.Response.Clear();
				context.Response.StatusCode = 204;
				return;
			}
			SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
			using (new RoundTripTimeMonitoredScope(RoundTripType.FormLoad))
			{
				FormInvocation formInvocation = new FormInvocation();
				using (new GlobalStorageSingleContext())
				{
					bool isClientOnlyCrossServer = false;
					if (formInvocation.TryFetchMetaInformation(contextSite, formServerPageQueryParameters.XmlLocation, formServerPageQueryParameters.XsnLocation, formServerPageQueryParameters.SaveLocation, null, out var _, out var solutionMetaInformation, out var _, out var _, out isClientOnlyCrossServer) && !isClientOnlyCrossServer && solutionMetaInformation.DeploymentModel != SolutionDeploymentModel.None)
					{
						context.Response.Write(RenderRedirection(formServerPageQueryParameters));
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			context.Response.Clear();
			context.Response.StatusCode = 204;
		}
	}

	private static string RenderRedirection(FormServerPageQueryParameters queryParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
		stringBuilder.Append("OpenInFormServer=");
		stringBuilder.Append(UrlManager.FirstRequestPage(contextSite));
		if (!string.IsNullOrEmpty(queryParameters.XmlLocation) && !string.IsNullOrEmpty(queryParameters.XsnLocation))
		{
			stringBuilder.Append("?XmlLocation=");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(queryParameters.XmlLocation, false, true));
			stringBuilder.Append("&XsnLocation=");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(queryParameters.XsnLocation, false, true));
		}
		else if (!string.IsNullOrEmpty(queryParameters.XmlLocation))
		{
			stringBuilder.Append("?XmlLocation=");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(queryParameters.XmlLocation, false, true));
		}
		else
		{
			stringBuilder.Append("?XsnLocation=");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(queryParameters.XsnLocation, false, true));
		}
		if (!string.IsNullOrEmpty(queryParameters.SaveLocation))
		{
			stringBuilder.Append("?SaveLocation=");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(queryParameters.SaveLocation, false, true));
		}
		stringBuilder.Append("&OpenIn=Browser");
		return stringBuilder.ToString();
	}
}
