using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment;

internal sealed class AppSerializer : IAppSerializer
{
	public void LogAppInstances(DeploymentLogger logger, SPWeb web)
	{
		IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(web);
		foreach (SPAppInstance item in appInstances)
		{
			Guid iD = web.ID;
			string text = Convert.ToBase64String(item.App.GetFingerprint());
			string serverRelativeUrl = web.ServerRelativeUrl;
			string text2 = item.App.Source.ToString();
			string text3 = item.App.AssetId ?? "";
			string text4 = item.App.ContentMarket ?? "";
			string text5 = FormatAsCSV(iD.ToString(), text, serverRelativeUrl, text2, text3, text4);
			string message = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SkippingAppAndLoggingCSV"), new object[1] { text5 });
			logger.Log(DeploymentLogSeverity.Important, message);
			logger.LogAppInfoCSV(text5);
		}
	}

	private static string FormatAsCSV(params string[] strings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(strings[0]);
		for (int i = 1; i < strings.Length; i++)
		{
			string value = strings[i];
			stringBuilder.Append(", ");
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}
}
