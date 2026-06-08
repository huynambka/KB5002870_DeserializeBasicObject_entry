using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107F RID: 4223
	internal class SPClientSideComponentCapabilityManager
	{
		// Token: 0x0600AAD2 RID: 43730 RVA: 0x0044A566 File Offset: 0x00448766
		public SPClientSideComponentCapabilityManager(SPContext context)
		{
			if (context == null)
			{
				ULS.SendTraceTag(33576964U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The `context` argument is null in SPClientSideComponentCapabilityManager constructor.");
				throw new ArgumentNullException("context");
			}
			this.context = context;
		}

		// Token: 0x0600AAD3 RID: 43731 RVA: 0x0044A599 File Offset: 0x00448799
		public IEnumerable<SPClientSideComponentQueryResult> FilterComponents(IEnumerable<SPClientSideComponentQueryResult> components)
		{
			return components.Where<SPClientSideComponentQueryResult>(new Func<SPClientSideComponentQueryResult, bool>(this.CheckComponent));
		}

		// Token: 0x0600AAD4 RID: 43732 RVA: 0x0044A5B0 File Offset: 0x004487B0
		public bool CheckComponent(SPClientSideComponentQueryResult component)
		{
			if (component == null)
			{
				ULS.SendTraceTag(33576965U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The `component` argument is null in CheckComponent method call.");
				throw new ArgumentNullException("component");
			}
			SPClientSideWebPartManifest spclientSideWebPartManifest = component.ManifestObject as SPClientSideWebPartManifest;
			if (spclientSideWebPartManifest == null)
			{
				ULS.SendTraceTag(33576966U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format("The component {0} is not a web part component, we don't check on its capabilities.", component.Id));
				return true;
			}
			if (!spclientSideWebPartManifest.IsInternal)
			{
				ULS.SendTraceTag(33576967U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("The component {0} is not first-party web part, we don't check on its capabilities.", component.Id));
				return true;
			}
			if (spclientSideWebPartManifest.RequiredCapabilities == null)
			{
				ULS.SendTraceTag(35230529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format("The component {0} is skipped because it does not declare any required capabilities.", component.Id));
				return true;
			}
			if (!spclientSideWebPartManifest.RequiredCapabilities.CheckRequirements(this.context.Web))
			{
				ULS.SendTraceTag(34964232U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("The component {0} is skipped because the environment does not meet its capability requirements", component.Id));
				return false;
			}
			ULS.SendTraceTag(34964233U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format("The farm provides all capability requirements from the component {0}.", component.Id));
			return true;
		}

		// Token: 0x040061E3 RID: 25059
		private readonly SPContext context;
	}
}
