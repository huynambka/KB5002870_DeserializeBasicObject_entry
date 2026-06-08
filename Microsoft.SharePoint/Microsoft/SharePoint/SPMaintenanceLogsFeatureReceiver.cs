using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02003329 RID: 13097
	internal sealed class SPMaintenanceLogsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EC0E RID: 125966 RVA: 0x00A9637C File Offset: 0x00A9457C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			ULS.SendTraceTag(1454548U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: begin");
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			using (SPSite spsite = new SPSite(spweb.Site.ID, SPUserToken.SystemAccount))
			{
				using (SPWeb spweb2 = spsite.OpenWeb())
				{
					Guid definitionId = properties.Feature.DefinitionId;
					SPList splist = null;
					foreach (object obj in spweb2.Lists)
					{
						SPList splist2 = (SPList)obj;
						if (splist2.TemplateFeatureId == definitionId)
						{
							splist = splist2;
							break;
						}
					}
					splist.BreakRoleInheritance(false, true);
				}
				ULS.SendTraceTag(1454549U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: end");
			}
		}

		// Token: 0x0601EC0F RID: 125967 RVA: 0x00A964B0 File Offset: 0x00A946B0
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			base.FeatureDeactivating(properties);
			ULS.SendTraceTag(2146382U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureDeactivating: begin");
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			using (SPSite spsite = new SPSite(spweb.Site.ID, SPUserToken.SystemAccount))
			{
				using (SPWeb spweb2 = spsite.OpenWeb())
				{
					Guid definitionId = properties.Feature.DefinitionId;
					SPList splist = null;
					foreach (object obj in spweb2.Lists)
					{
						SPList splist2 = (SPList)obj;
						if (splist2.TemplateFeatureId == definitionId)
						{
							splist = splist2;
							break;
						}
					}
					if (splist != null)
					{
						splist.AllowDeletion = true;
						splist.Update();
						splist.Delete();
					}
				}
				ULS.SendTraceTag(2146383U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: end");
			}
		}
	}
}
