using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F6 RID: 4854
	[ClientCallableType(Name = "ClientWebPart", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{4FED2270-C9A3-4E64-BB3B-011C54A3784C}")]
	internal sealed class SPClientWebPartWrapper
	{
		// Token: 0x0600BFEA RID: 49130 RVA: 0x004D9F60 File Offset: 0x004D8160
		internal SPClientWebPartWrapper(WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item)
		{
			this.item = item;
		}

		// Token: 0x170039A7 RID: 14759
		// (get) Token: 0x0600BFEB RID: 49131 RVA: 0x004D9F6F File Offset: 0x004D816F
		[ClientCallable]
		internal Guid Id
		{
			get
			{
				return this.item.ComponentId;
			}
		}

		// Token: 0x170039A8 RID: 14760
		// (get) Token: 0x0600BFEC RID: 49132 RVA: 0x004D9F7C File Offset: 0x004D817C
		[ClientCallable]
		internal string Name
		{
			get
			{
				return this.item.Name;
			}
		}

		// Token: 0x0600BFED RID: 49133 RVA: 0x004D9F8C File Offset: 0x004D818C
		[ClientCallableMethod]
		internal string Render([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.QueryString)] Dictionary<string, string> properties)
		{
			string text;
			using (new SPMonitoredScope("Render ClientWebPart from API", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				SPWeb web = SPContext.Current.Web;
				ClientWebPart clientWebPart = this.item.StandaloneInstantiate();
				if (clientWebPart == null)
				{
					ULS.SendTraceTag(19752845U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartWrapper.Render] Item is not a Client Web Part");
					throw new InvalidOperationException("Item is not a Client Web Part");
				}
				clientWebPart.Web = web;
				IClientWebPartRenderer clientWebPartRenderer;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientWebPartRenderer = RacerUtility.Instantiate<IClientWebPartRenderer>(SPClientWebPartWrapper.ClientWebPartRendererClassName, "SPClientWebPartWrapper.Render");
				}
				else
				{
					clientWebPartRenderer = new SPClientWebPartRenderer();
				}
				text = clientWebPartRenderer.Render(clientWebPart, properties);
			}
			return text;
		}

		// Token: 0x0600BFEE RID: 49134 RVA: 0x004DA03C File Offset: 0x004D823C
		public override bool Equals(object obj)
		{
			SPClientWebPartWrapper spclientWebPartWrapper = obj as SPClientWebPartWrapper;
			return spclientWebPartWrapper != null && this.Id.Equals(spclientWebPartWrapper.Id);
		}

		// Token: 0x0600BFEF RID: 49135 RVA: 0x004DA06C File Offset: 0x004D826C
		public override int GetHashCode()
		{
			return this.Id.GetHashCode();
		}

		// Token: 0x04007123 RID: 28963
		private WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item;

		// Token: 0x04007124 RID: 28964
		private static readonly string ClientWebPartRendererClassName = "SPClientWebPartRenderer";
	}
}
