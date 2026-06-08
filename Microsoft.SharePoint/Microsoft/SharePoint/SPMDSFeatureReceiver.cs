using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D0 RID: 4560
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMDSFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600B64C RID: 46668 RVA: 0x00492CE4 File Offset: 0x00490EE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			bool flag = true;
			int num = 0;
			do
			{
				try
				{
					spweb.EnableMinimalDownload = true;
					spweb.Update();
					flag = true;
				}
				catch (SPException)
				{
					spweb = new SPWeb(spweb.Site, spweb.Url);
					num++;
					flag = false;
				}
			}
			while (!flag && num < 3);
		}

		// Token: 0x0600B64D RID: 46669 RVA: 0x00492D68 File Offset: 0x00490F68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			bool flag = true;
			int num = 0;
			do
			{
				try
				{
					spweb.EnableMinimalDownload = false;
					spweb.Update();
					flag = true;
				}
				catch (SPException)
				{
					spweb = new SPWeb(spweb.Site, spweb.Url);
					num++;
					flag = false;
				}
			}
			while (!flag && num < 3);
		}

		// Token: 0x0600B64E RID: 46670 RVA: 0x00492DEC File Offset: 0x00490FEC
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			if (!(properties.Feature.Parent is SPWeb))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			base.FeatureUpgrading(properties, upgradeActionName, parameters);
		}

		// Token: 0x04006B0A RID: 27402
		private const string MDSFeatureGuid = "87294C72-F260-42f3-A41B-981A2FFCE37A";
	}
}
