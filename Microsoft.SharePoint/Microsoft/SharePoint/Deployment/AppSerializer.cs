using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001766 RID: 5990
	internal sealed class AppSerializer : IAppSerializer
	{
		// Token: 0x0600F82C RID: 63532 RVA: 0x0060E5E8 File Offset: 0x0060C7E8
		public void LogAppInstances(DeploymentLogger logger, SPWeb web)
		{
			IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(web);
			foreach (SPAppInstance spappInstance in appInstances)
			{
				Guid id = web.ID;
				string text = Convert.ToBase64String(spappInstance.App.GetFingerprint());
				string serverRelativeUrl = web.ServerRelativeUrl;
				string text2 = spappInstance.App.Source.ToString();
				string text3 = spappInstance.App.AssetId ?? "";
				string text4 = spappInstance.App.ContentMarket ?? "";
				string text5 = AppSerializer.FormatAsCSV(new string[]
				{
					id.ToString(),
					text,
					serverRelativeUrl,
					text2,
					text3,
					text4
				});
				string text6 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SkippingAppAndLoggingCSV", new object[0]), new object[] { text5 });
				logger.Log(DeploymentLogSeverity.Important, text6);
				logger.LogAppInfoCSV(text5);
			}
		}

		// Token: 0x0600F82D RID: 63533 RVA: 0x0060E71C File Offset: 0x0060C91C
		private static string FormatAsCSV(params string[] strings)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(strings[0]);
			for (int i = 1; i < strings.Length; i++)
			{
				string text = strings[i];
				stringBuilder.Append(", ");
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}
	}
}
