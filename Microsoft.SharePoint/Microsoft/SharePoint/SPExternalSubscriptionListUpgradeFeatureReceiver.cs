using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003321 RID: 13089
	internal sealed class SPExternalSubscriptionListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EBC3 RID: 125891 RVA: 0x00A932A8 File Offset: 0x00A914A8
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("RemoveView"))
			{
				this.EnsureViewsRemoval(spweb);
			}
		}

		// Token: 0x0601EBC4 RID: 125892 RVA: 0x00A932F8 File Offset: 0x00A914F8
		private void EnsureViewsRemoval(SPWeb web)
		{
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_private/ExtSubs/AllItems.aspx");
			SPFile file = web.GetFile(text);
			if (file.Exists)
			{
				file.Delete();
			}
		}
	}
}
