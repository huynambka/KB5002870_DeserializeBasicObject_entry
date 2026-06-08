using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x0200332D RID: 13101
	internal sealed class WacDeprecatedFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EC3 RID: 40643
		// (get) Token: 0x0601EC22 RID: 125986 RVA: 0x00A974CE File Offset: 0x00A956CE
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EC23 RID: 125987 RVA: 0x00A974F0 File Offset: 0x00A956F0
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPSite spsite = properties.Feature.Parent as SPSite;
			if (spsite == null)
			{
				this.Log.WarningTag(2459535U, "SPSite is null so not upgrading wcserver features.");
				return;
			}
			if (upgradeActionName.Equals("V2VUpgrade"))
			{
				this.Log.InfoTag(2459532U, string.Concat(new object[]
				{
					"Begin DoV2VUpgrade() for feature [FeatureId=",
					properties.Feature.DefinitionId,
					", SPSite Url=",
					spsite.ServerRelativeUrl,
					"]"
				}));
				this.DoV2VUpgrade(spsite);
				this.Log.InfoTag(2459533U, "End DoV2VUpgrade()");
				return;
			}
			this.Log.WarningTag(2459534U, "Try upgrading wcserver features but action is not V2VUpgrade.");
		}

		// Token: 0x0601EC24 RID: 125988 RVA: 0x00A975BC File Offset: 0x00A957BC
		private void DoV2VUpgrade(SPSite site)
		{
			if (site == null)
			{
				this.Log.ErrorTag(2459536U, "Wcserver feature upgrading: site should not be null.");
				return;
			}
			SPFeature feature = site.Features.GetFeature(new Guid("0c504a5c-bcea-4376-b05e-cbca5ced7b4f"));
			if (feature != null)
			{
				SPFeature feature2 = site.Features.GetFeature(new Guid("1663ee19-e6ab-4d47-be1b-adeb27cfd9d2"));
				if (feature2 != null)
				{
					this.Log.DebugTag(2459537U, "Deactivate help collection WDWAEndUser.");
					site.DeactivateHelpCollection("WDWAEndUser");
					this.Log.DebugTag(2459538U, "Deactivate and remove feature WordServerViewing {0}.", new object[] { "1663ee19-e6ab-4d47-be1b-adeb27cfd9d2" });
					feature2.Deactivate(site, null, true);
				}
				SPFeature feature3 = site.Features.GetFeature(new Guid("3d433d02-cf49-4975-81b4-aede31e16edf"));
				if (feature3 != null)
				{
					this.Log.DebugTag(2459539U, "Deactivate help collection ONWAEndUser.");
					site.DeactivateHelpCollection("ONWAEndUser");
					this.Log.DebugTag(2459540U, "Deactivate and remove feature OnenoteServerViewing {0}.", new object[] { "3d433d02-cf49-4975-81b4-aede31e16edf" });
					feature3.Deactivate(site, null, true);
				}
				SPFeature feature4 = site.Features.GetFeature(new Guid("b3da33d0-5e51-4694-99ce-705a3ac80dc5"));
				if (feature4 != null)
				{
					this.Log.DebugTag(2459541U, "Deactivate help collection XLWAEndUser.");
					site.DeactivateHelpCollection("XLWAEndUser");
					this.Log.DebugTag(2459542U, "Deactivate and remove feature ExcelServerEdit {0}.", new object[] { "b3da33d0-5e51-4694-99ce-705a3ac80dc5" });
					feature4.Deactivate(site, null, true);
				}
				this.Log.DebugTag(2459543U, "Deactivate help collection PPWAEndUser.");
				site.DeactivateHelpCollection("PPWAEndUser");
				this.Log.DebugTag(2459544U, "Deactivate and remove feature OfficeServerWebCompanions {0}.", new object[] { "0c504a5c-bcea-4376-b05e-cbca5ced7b4f" });
				feature.Deactivate(site, null, true);
				return;
			}
			this.Log.DebugTag(2459545U, "OfficeServerWebCompanions feature does not exist. Wcserver features must have been removed.");
		}

		// Token: 0x040193D2 RID: 103378
		private const string OfficeServerWebCompanionsSiteFeatureId = "0c504a5c-bcea-4376-b05e-cbca5ced7b4f";

		// Token: 0x040193D3 RID: 103379
		private const string WordServerViewingSiteFeatureId = "1663ee19-e6ab-4d47-be1b-adeb27cfd9d2";

		// Token: 0x040193D4 RID: 103380
		private const string OnenoteServerViewingSiteFeatureId = "3d433d02-cf49-4975-81b4-aede31e16edf";

		// Token: 0x040193D5 RID: 103381
		private const string ExcelServerEditFeatureId = "b3da33d0-5e51-4694-99ce-705a3ac80dc5";

		// Token: 0x040193D6 RID: 103382
		private SPLog m_log;
	}
}
