using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public abstract class ClientSidePageBase : Page
{
	internal const string UserEngagementSourceParam = "from";

	private static readonly Guid UserEngagementFromEmailKillSwitch = new Guid("bd9b9be9-4546-42df-b1f6-95cf99cc8469");

	internal static readonly Guid RenderingUsingWriterKillSwitch = new Guid("6B05B004-3665-4E56-BB2E-DD2BB893C2CA");

	private static readonly Guid RacerUtilityKillSwitch = new Guid("F9EEA37A-6178-424A-9E6B-1EAA2E7E56E8");

	private static readonly Guid ClosedConnectionKillSwitch = new Guid("5CDD3CA8-9EC4-4139-BE3C-2FEC012203FE");

	private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";

	[Obsolete("Use SPClientSideHtmlGenerator.PreloadEnabed")]
	internal static bool PreloadEnabled
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatScriptTags))
			{
				return !SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "omitScriptTags", SPRequestParameterSource.QueryStringValues);
			}
			return false;
		}
	}

	internal static bool IsJsonRequest(HttpRequest request)
	{
		return request.Headers["Accept"]?.StartsWith("application/json", StringComparison.Ordinal) ?? false;
	}

	internal ClientSidePageBase()
	{
		if (!SPClientSideFrameworkFlights.IsApplicationsAndWebPartsEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
	}

	public override void ProcessRequest(HttpContext context)
	{
		if (context != null && SPUtility.IsSearchRequest(context.Request))
		{
			context.Response.Write("<html></html>");
			return;
		}
		if (Controls.Count > 0)
		{
			ULS.SendTraceTag(17929423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientSideBasePage::ProcessRequest : No ASPX controls allowed on client side page.");
			throw new NotSupportedException("The ASPX page should not contain child controls for client side application.");
		}
		IClientSidePageGenerator clientSidePageGenerator = null;
		bool flag = true;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RenderClientSideBasePage", TaggingUtilities.ReserveTag(17929424u), TaggingUtilities.ReserveTag(17929425u), TaggingUtilities.ReserveTag(17929426u), SPComponentId.SPFX, SPFeatureId.SPFX_Server, SPOperationId.SPFX_Server_SPFxModernPageProcessRequest_beztq))
		{
			using (new SPMonitoredScope("Client side base page load", TraceSeverity.Medium))
			{
				string text = null;
				try
				{
					SPUserEngagement.WriteLog("RenderClientSideBasePage");
					if (!SPKillSwitch.IsActivated(SPRequestModule.InternalWorkloadAppTitleKillSwitchId, "5/9/2017", "InternalWorkloadAppTitleKillSwitchId") && SPGlobal.IsSPO)
					{
						SPUtility.SetRequestUsageSharePointWorkloadAppTitle("RenderClientSideBasePage");
					}
					if (!SPKillSwitch.IsActivated(UserEngagementFromEmailKillSwitch, "3/13/2017", "SOX_RichSharing_UserEngagementFromEmail"))
					{
						UserEngagementSource userEngagementSource = SPRequestParameterUtility.TryGetValue<UserEngagementSource>(context.Request, "from");
						if (userEngagementSource == UserEngagementSource.Email)
						{
							SPUserEngagement.WriteLog("RenderClientSideBasePageFromEmail");
						}
					}
					if (SPContext.Current == null)
					{
						throw new InvalidOperationException("Current SPContext is not set.");
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
					{
						if (SPKillSwitch.IsActivated(RacerUtilityKillSwitch, "5/15/2017", "Use RacerUtility instead of calling CompMgrRoot."))
						{
							clientSidePageGenerator = CompMgrRoot.CreateInstance("Microsoft.SharePoint.ClientSideFramework.ClientSidePageGenerator") as IClientSidePageGenerator;
							if (clientSidePageGenerator == null)
							{
								ULS.SendTraceTag(22427871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[ClientSidePageBase.ProcessRequest] Cannot instantiate ClientSidePageGenerator. Racer DLL not configured correctly.");
								throw new InvalidOperationException("Cannot instantiate ClientSidePageGenerator.");
							}
						}
						else
						{
							clientSidePageGenerator = RacerUtility.Instantiate<IClientSidePageGenerator>(ClientSidePageGeneratorClassName, "ClientSidePageBase.ProcessRequest");
						}
					}
					else
					{
						clientSidePageGenerator = new ClientSidePageGenerator();
					}
					using (new SPMonitoredScope("Initialize client side page", TraceSeverity.Medium))
					{
						clientSidePageGenerator.Initialize(Guid.Empty, null, context.Response);
					}
					if (!SPKillSwitch.IsActivated(RenderingUsingWriterKillSwitch, "03/16/2017", "Use HtmlTextWriter to render."))
					{
						using (new SPMonitoredScope("Render Client side page", TraceSeverity.Medium))
						{
							if (IsJsonRequest(context.Request))
							{
								clientSidePageGenerator.RenderJson();
								flag = false;
							}
							else
							{
								using HtmlTextWriter writer = new HtmlTextWriter(new StreamWriter(context.Response.OutputStream), null);
								clientSidePageGenerator.Render(writer);
							}
						}
					}
					else if (PreloadEnabled)
					{
						using (new SPMonitoredScope("Render Client side page", TraceSeverity.Medium))
						{
							clientSidePageGenerator.Render(context.Response);
						}
					}
					else
					{
						text = clientSidePageGenerator.GetHtmlDocument();
						context.Response.Write(text);
					}
					sPReliabilityMonitor.Success();
				}
				catch (HttpException ex)
				{
					if (SPKillSwitch.IsActivated(ClosedConnectionKillSwitch, "9/18/2017", "refining failure handling"))
					{
						throw;
					}
					ULS.SendExceptionTag(24975585u, ULSCat.msoulscat_WSS_General, ex, "ClientSideBasePage::PostProcessRequest : HttpException. Ex = {0}, HR = {1}", ex.Message, (uint)ex.HResult);
					if (ex.HResult != -2147024809)
					{
						throw;
					}
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24975586u), ex);
					ULS.SendTraceTag(24912708u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Connection closed by remote host");
					HttpContext.Current.Response.End();
				}
				catch (ClientSideComponentException ex2)
				{
					if (SPKillSwitch.IsActivated(ClosedConnectionKillSwitch, "9/18/2017", "refining failure handling"))
					{
						throw;
					}
					ULS.SendExceptionTag(24975587u, ULSCat.msoulscat_WSS_General, ex2, "ClientSideBasePage::PostProcessRequest : ClientSideComponentException. Ex = {0}", ex2.Message);
					if (ex2.Error != ClientSideComponentException.ErrorType.NoComponentId)
					{
						throw;
					}
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24977408u), ex2);
					flag = false;
					SPUtility.RedirectToErrorPage(ex2.Message, null, null, context);
				}
				catch (Exception ex3)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929428u), ex3);
					ULS.SendExceptionTag(17929429u, ULSCat.msoulscat_WSS_General, ex3, "ClientSideBasePage::ProcessRequest : Exception occurred. Ex = " + ex3.Message);
					flag = false;
					SPUtility.RedirectToErrorPage(ex3.Message, null, null, context);
				}
			}
		}
		if (flag)
		{
			PostProcessRequest(clientSidePageGenerator, context.Response);
		}
	}

	private void PostProcessRequest(IClientSidePageGenerator generator, HttpResponse response)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ClientSidePageBase.PostProcessRequest", TaggingUtilities.ReserveTag(20530977u), TaggingUtilities.ReserveTag(20530978u), TaggingUtilities.ReserveTag(20530979u));
		using (new SPMonitoredScope("Post process request", TraceSeverity.Medium))
		{
			try
			{
				if (generator != null && response != null)
				{
					response.Flush();
					generator.GetPrefetchedData(response);
					sPReliabilityMonitor.Success();
				}
				else
				{
					string text = "ClientSideBasePage::PostProcessRequest : generator and/or response is null.";
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20531008u), text);
					ULS.SendTraceTag(20531009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20531010u), ex);
				ULS.SendExceptionTag(20531011u, ULSCat.msoulscat_WSS_General, ex, "ClientSideBasePage::PostProcessRequest : Exception occurred. Ex = " + ex.Message);
			}
		}
	}
}
