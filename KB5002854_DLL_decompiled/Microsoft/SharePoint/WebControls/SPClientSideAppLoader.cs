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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPClientSideAppLoader : SPControl
{
	private static readonly string ClientSidePageGeneratorClassName = "ClientSidePageGenerator";

	public string AppId { get; set; }

	public string ComponentIds { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Render SPClientSideAppLoader", TaggingUtilities.ReserveTag(20267426u), TaggingUtilities.ReserveTag(20267427u), TaggingUtilities.ReserveTag(20267456u), SPLogType.Diagnostic);
		try
		{
			IClientSidePageGenerator clientSidePageGenerator = null;
			clientSidePageGenerator = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new ClientSidePageGenerator() : RacerUtility.Instantiate<IClientSidePageGenerator>(ClientSidePageGeneratorClassName, "SPClientSideAppLoader.Render"));
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(AppId))
			{
				if (!Guid.TryParse(AppId, out result))
				{
					ULS.SendTraceTag(22290689u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] AppId parameter couldn't be parsed. Input: '|0'", AppId);
					throw new ArgumentException("AppId is not a Guid", "AppId");
				}
				Guid[] componentIds = null;
				if (!string.IsNullOrEmpty(ComponentIds))
				{
					try
					{
						componentIds = (from id in ComponentIds.Split(',')
							select id.Trim() into id
							select new Guid(id)).ToArray();
					}
					catch (Exception innerException)
					{
						ULS.SendTraceTag(22290691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] ComponentIds parameter couldn't be parsed. Input: '|0'", ComponentIds);
						throw new ArgumentException("ComponentIds is not a comma-separated list of Guids", "ComponentIds", innerException);
					}
				}
				SPUserEngagement.WriteLog("ClientSideAppLoaderControl", new Dictionary<string, object> { { "ConfiguredAppId", AppId } });
				clientSidePageGenerator.Initialize(result, componentIds, Context.Response);
				if (!SPKillSwitch.IsActivated(ClientSidePageBase.RenderingUsingWriterKillSwitch, "03/16/2017", "Use HtmlTextWriter to render."))
				{
					if (ClientSidePageBase.IsJsonRequest(Context.Request))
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
				sPReliabilityMonitor.Success();
				return;
			}
			ULS.SendTraceTag(22290690u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "[SPClientSideAppLoader.Render] AppId is not defined", AppId);
			throw new ArgumentNullException("AppId");
		}
		catch (Exception ex)
		{
			bool flag = false;
			if (ex is ClientSideComponentException ex2 && (ex2.Error == ClientSideComponentException.ErrorType.ComponentIdNotFound || ex2.Error == ClientSideComponentException.ErrorType.BuildIdNotFound || ex2.Error == ClientSideComponentException.ErrorType.NoComponentId))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20267457u), ex, new Dictionary<string, object>
				{
					{ "ComponentErrorType", ex2.Error },
					{ "ConfiguredAppId", AppId }
				});
				flag = true;
			}
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex, new Dictionary<string, object> { { "ConfiguredAppId", AppId } });
			}
			throw;
		}
	}
}
