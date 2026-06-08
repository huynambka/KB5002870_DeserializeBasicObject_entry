using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200230D RID: 8973
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPClientSideAppLoader : SPControl
	{
		// Token: 0x06016060 RID: 90208 RVA: 0x0086BFD0 File Offset: 0x0086A1D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
		}

		// Token: 0x06016061 RID: 90209 RVA: 0x0086BFD9 File Offset: 0x0086A1D9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x17006913 RID: 26899
		// (get) Token: 0x06016062 RID: 90210 RVA: 0x0086BFE2 File Offset: 0x0086A1E2
		// (set) Token: 0x06016063 RID: 90211 RVA: 0x0086BFEA File Offset: 0x0086A1EA
		public string AppId { get; set; }

		// Token: 0x17006914 RID: 26900
		// (get) Token: 0x06016064 RID: 90212 RVA: 0x0086BFF3 File Offset: 0x0086A1F3
		// (set) Token: 0x06016065 RID: 90213 RVA: 0x0086BFFB File Offset: 0x0086A1FB
		public string ComponentIds { get; set; }

		// Token: 0x06016066 RID: 90214 RVA: 0x0086C014 File Offset: 0x0086A214
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Render SPClientSideAppLoader", TaggingUtilities.ReserveTag(20267426U), TaggingUtilities.ReserveTag(20267427U), TaggingUtilities.ReserveTag(20267456U), SPLogType.Diagnostic, null))
			{
				try
				{
					IClientSidePageGenerator clientSidePageGenerator = null;
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
					{
						clientSidePageGenerator = RacerUtility.Instantiate<IClientSidePageGenerator>(SPClientSideAppLoader.ClientSidePageGeneratorClassName, "SPClientSideAppLoader.Render");
					}
					else
					{
						clientSidePageGenerator = new ClientSidePageGenerator();
					}
					Guid empty = Guid.Empty;
					if (string.IsNullOrEmpty(this.AppId))
					{
						ULS.SendTraceTag(22290690U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] AppId is not defined", new object[] { this.AppId });
						throw new ArgumentNullException("AppId");
					}
					if (!Guid.TryParse(this.AppId, out empty))
					{
						ULS.SendTraceTag(22290689U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] AppId parameter couldn't be parsed. Input: '|0'", new object[] { this.AppId });
						throw new ArgumentException("AppId is not a Guid", "AppId");
					}
					Guid[] array = null;
					if (!string.IsNullOrEmpty(this.ComponentIds))
					{
						try
						{
							array = (from id in this.ComponentIds.Split(new char[] { ',' })
								select id.Trim() into id
								select new Guid(id)).ToArray<Guid>();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(22290691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] ComponentIds parameter couldn't be parsed. Input: '|0'", new object[] { this.ComponentIds });
							throw new ArgumentException("ComponentIds is not a comma-separated list of Guids", "ComponentIds", ex);
						}
					}
					SPUserEngagement.WriteLog("ClientSideAppLoaderControl", new Dictionary<string, object> { { "ConfiguredAppId", this.AppId } });
					clientSidePageGenerator.Initialize(empty, array, this.Context.Response, null);
					if (!SPKillSwitch.IsActivated(ClientSidePageBase.RenderingUsingWriterKillSwitch, "03/16/2017", "Use HtmlTextWriter to render."))
					{
						if (ClientSidePageBase.IsJsonRequest(this.Context.Request))
						{
							clientSidePageGenerator.RenderJson();
						}
						else
						{
							clientSidePageGenerator.Render(writer);
						}
					}
					else
					{
						writer.Write(clientSidePageGenerator.GetHtmlDocument());
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex2)
				{
					bool flag = false;
					ClientSideComponentException ex3 = ex2 as ClientSideComponentException;
					if (ex3 != null && (ex3.Error == ClientSideComponentException.ErrorType.ComponentIdNotFound || ex3.Error == ClientSideComponentException.ErrorType.BuildIdNotFound || ex3.Error == ClientSideComponentException.ErrorType.NoComponentId))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20267457U), ex2, new Dictionary<string, object>
						{
							{ "ComponentErrorType", ex3.Error },
							{ "ConfiguredAppId", this.AppId }
						});
						flag = true;
					}
					if (!flag)
					{
						spreliabilityMonitor.UnexpectedFailure(ex2, new Dictionary<string, object> { { "ConfiguredAppId", this.AppId } });
					}
					throw;
				}
			}
		}

		// Token: 0x0400E1E9 RID: 57833
		private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";
	}
}
