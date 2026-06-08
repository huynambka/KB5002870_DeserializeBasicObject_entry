using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003316 RID: 13078
	[TargetSchemaVersion("16.0.1.0")]
	internal class RemoveAllMyWorkInOncePlaceFeatures : SPWebWssAction
	{
		// Token: 0x17009EB2 RID: 40626
		// (get) Token: 0x0601EB65 RID: 125797 RVA: 0x00A8CBF0 File Offset: 0x00A8ADF0
		public override string Description
		{
			get
			{
				return "SPWeb upgrade action to remove the All My Work In Once Place feature. Removes SPFeatures.";
			}
		}

		// Token: 0x0601EB66 RID: 125798 RVA: 0x00A8CBF8 File Offset: 0x00A8ADF8
		public override void Upgrade()
		{
			if (this.Web == null)
			{
				throw new SPUpgradeException("Web is null.");
			}
			base.Log.DebugTag(17102240U, "Starting RemoveAllMyWorkInOncePlace upgrade action. [WebId={0}]", new object[] { this.Web.ID });
			this.RemoveSPFeatures();
			base.Log.DebugTag(17102241U, "Finished RemoveAllMyWorkInOncePlace Upgrade. [WebId={0}]", new object[] { this.Web.ID });
		}

		// Token: 0x0601EB67 RID: 125799 RVA: 0x00A8CC80 File Offset: 0x00A8AE80
		private void RemoveSPFeatures()
		{
			try
			{
				base.Log.DebugTag(17102242U, "Start removing AWIOP web-level features. [WebId={0}]", new object[] { this.Web.ID });
				Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
				dictionary.Add(Guid.Parse("89D1184C-8191-4303-A430-7A24291531C9"), "MyTasksDashboardFeatureId");
				dictionary.Add(Guid.Parse("7CD95467-1777-4b6b-903E-89E253EDC1F7"), "ExchangeSyncSiteSubscription");
				int num = 0;
				int count = this.Web.Features.Count;
				foreach (Guid guid in dictionary.Keys)
				{
					base.Log.InfoTag(17102243U, "Attempting to get feature. [FeatureId={0}][Feature={1}]", new object[]
					{
						guid,
						dictionary[guid]
					});
					SPFeature feature = this.Web.Features.GetFeature(guid);
					if (feature != null)
					{
						base.Log.InfoTag(17102272U, "Feature found, removing. [FeatureId={0}][Feature={1}]", new object[]
						{
							guid,
							dictionary[guid]
						});
						this.Web.Features.Remove(guid);
						num++;
					}
				}
				int count2 = this.Web.Features.Count;
				base.Log.DebugTag(17102273U, "Finished removing AWIOP web-level features. [WebId={0}][RemovedCount={1}][BeforeCount={2}][AfterCount={3}]", new object[]
				{
					this.Web.ID,
					num,
					count,
					count2
				});
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(17102274U, "Failed removing AWIOP web-level features. [Exception={0}]", new object[] { ex.ToString() });
			}
		}
	}
}
