using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPAdminConfigUtil
{
	internal static string TransitionToNextPage(Page page, bool redirect)
	{
		return TransitionToNextPage(page, redirect, GetConfigData(page));
	}

	internal static string TransitionToNextPage(Page page, bool redirect, SPAdminConfigData configData)
	{
		SPScenarioContext context = SPScenarioContext.GetContext(page, CultureInfo.CurrentCulture);
		if (context == null)
		{
			throw new SPException("Could not get scenario context.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(context.TransitionToNextPage(redirect: false));
		stringBuilder.Append("&instanceId=");
		stringBuilder.Append(configData.Id.ToString());
		string text = stringBuilder.ToString();
		if (redirect)
		{
			SPUtility.Redirect(text, SPRedirectFlags.Static, HttpContext.Current);
		}
		return text;
	}

	internal static SPAdminConfigData GetConfigData(Page page)
	{
		Guid empty = Guid.Empty;
		try
		{
			empty = SPRequestParameterUtility.GetValue<Guid?>(page.Request, "instanceId").Value;
		}
		catch
		{
			throw new SPException("The value provided for instanceId is not a valid GUID.");
		}
		SPAdminConfigData sPAdminConfigData = SPFarm.LocalOrThrow.GetObject(empty) as SPAdminConfigData;
		if (sPAdminConfigData == null)
		{
			throw new SPException("Could not load config data.");
		}
		return sPAdminConfigData;
	}

	internal static void DeleteAllExistingDataObjects()
	{
		SPAdminConfigDataCollection sPAdminConfigDataCollection = new SPAdminConfigDataCollection(SPTimerServiceInstance.Local);
		foreach (SPAdminConfigData item in sPAdminConfigDataCollection)
		{
			item.Delete();
		}
	}
}
