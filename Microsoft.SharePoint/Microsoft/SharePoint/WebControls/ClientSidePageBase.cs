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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020010B3 RID: 4275
	public abstract class ClientSidePageBase : Page
	{
		// Token: 0x1700341C RID: 13340
		// (get) Token: 0x0600AC51 RID: 44113 RVA: 0x00454D1C File Offset: 0x00452F1C
		[Obsolete("Use SPClientSideHtmlGenerator.PreloadEnabed")]
		internal static bool PreloadEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatScriptTags) && !SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "omitScriptTags", SPRequestParameterSource.QueryStringValues);
			}
		}

		// Token: 0x0600AC52 RID: 44114 RVA: 0x00454D4C File Offset: 0x00452F4C
		internal static bool IsJsonRequest(HttpRequest request)
		{
			string text = request.Headers["Accept"];
			return text != null && text.StartsWith("application/json", StringComparison.Ordinal);
		}

		// Token: 0x0600AC53 RID: 44115 RVA: 0x00454D7B File Offset: 0x00452F7B
		internal ClientSidePageBase()
		{
			if (!SPClientSideFrameworkFlights.IsApplicationsAndWebPartsEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
		}

		// Token: 0x0600AC54 RID: 44116 RVA: 0x00454D90 File Offset: 0x00452F90
		public override void ProcessRequest(HttpContext context)
		{
			if (context != null && SPUtility.IsSearchRequest(context.Request))
			{
				context.Response.Write("<html></html>");
				return;
			}
			if (this.Controls.Count > 0)
			{
				ULS.SendTraceTag(17929423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ClientSideBasePage::ProcessRequest : No ASPX controls allowed on client side page.");
				throw new NotSupportedException("The ASPX page should not contain child controls for client side application.");
			}
			IClientSidePageGenerator clientSidePageGenerator = null;
			bool flag = true;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RenderClientSideBasePage", TaggingUtilities.ReserveTag(17929424U), TaggingUtilities.ReserveTag(17929425U), TaggingUtilities.ReserveTag(17929426U), SPComponentId.SPFX, SPFeatureId.SPFX_Server, SPOperationId.SPFX_Server_SPFxModernPageProcessRequest_beztq, SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("Client side base page load", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					try
					{
						SPUserEngagement.WriteLog("RenderClientSideBasePage", null);
						if (!SPKillSwitch.IsActivated(SPRequestModule.InternalWorkloadAppTitleKillSwitchId, "5/9/2017", "InternalWorkloadAppTitleKillSwitchId") && SPGlobal.IsSPO)
						{
							SPUtility.SetRequestUsageSharePointWorkloadAppTitle("RenderClientSideBasePage");
						}
						if (!SPKillSwitch.IsActivated(ClientSidePageBase.UserEngagementFromEmailKillSwitch, "3/13/2017", "SOX_RichSharing_UserEngagementFromEmail"))
						{
							UserEngagementSource userEngagementSource = SPRequestParameterUtility.TryGetValue<UserEngagementSource>(context.Request, "from");
							if (userEngagementSource == UserEngagementSource.Email)
							{
								SPUserEngagement.WriteLog("RenderClientSideBasePageFromEmail", null);
							}
						}
						if (SPContext.Current == null)
						{
							throw new InvalidOperationException("Current SPContext is not set.");
						}
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
						{
							if (SPKillSwitch.IsActivated(ClientSidePageBase.RacerUtilityKillSwitch, "5/15/2017", "Use RacerUtility instead of calling CompMgrRoot."))
							{
								clientSidePageGenerator = CompMgrRoot.CreateInstance("Microsoft.SharePoint.ClientSideFramework.ClientSidePageGenerator") as IClientSidePageGenerator;
								if (clientSidePageGenerator == null)
								{
									ULS.SendTraceTag(22427871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[ClientSidePageBase.ProcessRequest] Cannot instantiate ClientSidePageGenerator. Racer DLL not configured correctly.");
									throw new InvalidOperationException("Cannot instantiate ClientSidePageGenerator.");
								}
							}
							else
							{
								clientSidePageGenerator = RacerUtility.Instantiate<IClientSidePageGenerator>(ClientSidePageBase.ClientSidePageGeneratorClassName, "ClientSidePageBase.ProcessRequest");
							}
						}
						else
						{
							clientSidePageGenerator = new ClientSidePageGenerator();
						}
						using (new SPMonitoredScope("Initialize client side page", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							clientSidePageGenerator.Initialize(Guid.Empty, null, context.Response, null);
						}
						if (!SPKillSwitch.IsActivated(ClientSidePageBase.RenderingUsingWriterKillSwitch, "03/16/2017", "Use HtmlTextWriter to render."))
						{
							using (new SPMonitoredScope("Render Client side page", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
							{
								if (ClientSidePageBase.IsJsonRequest(context.Request))
								{
									clientSidePageGenerator.RenderJson();
									flag = false;
								}
								else
								{
									using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StreamWriter(context.Response.OutputStream), null))
									{
										clientSidePageGenerator.Render(htmlTextWriter);
									}
								}
								goto IL_0298;
							}
						}
						if (ClientSidePageBase.PreloadEnabled)
						{
							using (new SPMonitoredScope("Render Client side page", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
							{
								clientSidePageGenerator.Render(context.Response);
								goto IL_0298;
							}
						}
						string htmlDocument = clientSidePageGenerator.GetHtmlDocument();
						context.Response.Write(htmlDocument);
						IL_0298:
						spreliabilityMonitor.Success(null);
					}
					catch (HttpException ex)
					{
						if (SPKillSwitch.IsActivated(ClientSidePageBase.ClosedConnectionKillSwitch, "9/18/2017", "refining failure handling"))
						{
							throw;
						}
						ULS.SendExceptionTag(24975585U, ULSCat.msoulscat_WSS_General, ex, "ClientSideBasePage::PostProcessRequest : HttpException. Ex = {0}, HR = {1}", new object[]
						{
							ex.Message,
							(uint)ex.HResult
						});
						if (ex.HResult != -2147024809)
						{
							throw;
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24975586U), ex, null);
						ULS.SendTraceTag(24912708U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Connection closed by remote host");
						HttpContext.Current.Response.End();
					}
					catch (ClientSideComponentException ex2)
					{
						if (SPKillSwitch.IsActivated(ClientSidePageBase.ClosedConnectionKillSwitch, "9/18/2017", "refining failure handling"))
						{
							throw;
						}
						ULS.SendExceptionTag(24975587U, ULSCat.msoulscat_WSS_General, ex2, "ClientSideBasePage::PostProcessRequest : ClientSideComponentException. Ex = {0}", new object[] { ex2.Message });
						if (ex2.Error != ClientSideComponentException.ErrorType.NoComponentId)
						{
							throw;
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24977408U), ex2, null);
						flag = false;
						SPUtility.RedirectToErrorPage(ex2.Message, null, null, context);
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17929428U), ex3, null);
						ULS.SendExceptionTag(17929429U, ULSCat.msoulscat_WSS_General, ex3, "ClientSideBasePage::ProcessRequest : Exception occurred. Ex = " + ex3.Message, new object[0]);
						flag = false;
						SPUtility.RedirectToErrorPage(ex3.Message, null, null, context);
					}
				}
			}
			if (flag)
			{
				this.PostProcessRequest(clientSidePageGenerator, context.Response);
			}
		}

		// Token: 0x0600AC55 RID: 44117 RVA: 0x004552B8 File Offset: 0x004534B8
		private void PostProcessRequest(IClientSidePageGenerator generator, HttpResponse response)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatClientSidePageDataPrefetching))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientSidePageBase.PostProcessRequest", TaggingUtilities.ReserveTag(20530977U), TaggingUtilities.ReserveTag(20530978U), TaggingUtilities.ReserveTag(20530979U), SPLogType.Engagement, null))
				{
					using (new SPMonitoredScope("Post process request", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						try
						{
							if (generator != null && response != null)
							{
								response.Flush();
								generator.GetPrefetchedData(response);
								spreliabilityMonitor.Success(null);
							}
							else
							{
								string text = "ClientSideBasePage::PostProcessRequest : generator and/or response is null.";
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20531008U), text, null);
								ULS.SendTraceTag(20531009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20531010U), ex, null);
							ULS.SendExceptionTag(20531011U, ULSCat.msoulscat_WSS_General, ex, "ClientSideBasePage::PostProcessRequest : Exception occurred. Ex = " + ex.Message, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x040062E8 RID: 25320
		internal const string UserEngagementSourceParam = "from";

		// Token: 0x040062E9 RID: 25321
		private static readonly Guid UserEngagementFromEmailKillSwitch = new Guid("bd9b9be9-4546-42df-b1f6-95cf99cc8469");

		// Token: 0x040062EA RID: 25322
		internal static readonly Guid RenderingUsingWriterKillSwitch = new Guid("6B05B004-3665-4E56-BB2E-DD2BB893C2CA");

		// Token: 0x040062EB RID: 25323
		private static readonly Guid RacerUtilityKillSwitch = new Guid("F9EEA37A-6178-424A-9E6B-1EAA2E7E56E8");

		// Token: 0x040062EC RID: 25324
		private static readonly Guid ClosedConnectionKillSwitch = new Guid("5CDD3CA8-9EC4-4139-BE3C-2FEC012203FE");

		// Token: 0x040062ED RID: 25325
		private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";
	}
}
