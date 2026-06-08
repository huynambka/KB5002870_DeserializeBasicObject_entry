using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC1 RID: 7617
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class PhoneNotificationsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06012D1F RID: 77087 RVA: 0x007385E0 File Offset: 0x007367E0
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			SQM.DpIncrementOne(SQMDP.DATAID_NOSITESNOTIFICATIONACTIVATED);
		}

		// Token: 0x06012D20 RID: 77088 RVA: 0x007385F4 File Offset: 0x007367F4
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
			}
			ULS.SendTraceTag(889889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Upgrading PhonePNSubscriber feature at {0}. Current version: {1}, Target version: {2}", new object[]
			{
				spweb.Url,
				feature.Version,
				feature.Definition.Version
			});
			ULS.SendTraceTag(889921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully upgraded PhonePNSubscriber feature at {0}.", new object[] { spweb.Url });
		}
	}
}
