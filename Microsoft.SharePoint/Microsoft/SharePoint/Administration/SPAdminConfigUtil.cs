using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000713 RID: 1811
	internal static class SPAdminConfigUtil
	{
		// Token: 0x06004684 RID: 18052 RVA: 0x0022E154 File Offset: 0x0022C354
		internal static string TransitionToNextPage(Page page, bool redirect)
		{
			return SPAdminConfigUtil.TransitionToNextPage(page, redirect, SPAdminConfigUtil.GetConfigData(page));
		}

		// Token: 0x06004685 RID: 18053 RVA: 0x0022E164 File Offset: 0x0022C364
		internal static string TransitionToNextPage(Page page, bool redirect, SPAdminConfigData configData)
		{
			SPScenarioContext context = SPScenarioContext.GetContext(page, CultureInfo.CurrentCulture);
			if (context == null)
			{
				throw new SPException("Could not get scenario context.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(context.TransitionToNextPage(false));
			stringBuilder.Append("&instanceId=");
			stringBuilder.Append(configData.Id.ToString());
			string text = stringBuilder.ToString();
			if (redirect)
			{
				SPUtility.Redirect(text, SPRedirectFlags.Static, HttpContext.Current);
			}
			return text;
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x0022E1E0 File Offset: 0x0022C3E0
		internal static SPAdminConfigData GetConfigData(Page page)
		{
			Guid guid = Guid.Empty;
			try
			{
				guid = SPRequestParameterUtility.GetValue<Guid?>(page.Request, "instanceId").Value;
			}
			catch
			{
				throw new SPException("The value provided for instanceId is not a valid GUID.");
			}
			SPAdminConfigData spadminConfigData = SPFarm.LocalOrThrow.GetObject(guid) as SPAdminConfigData;
			if (spadminConfigData == null)
			{
				throw new SPException("Could not load config data.");
			}
			return spadminConfigData;
		}

		// Token: 0x06004687 RID: 18055 RVA: 0x0022E250 File Offset: 0x0022C450
		internal static void DeleteAllExistingDataObjects()
		{
			SPAdminConfigDataCollection spadminConfigDataCollection = new SPAdminConfigDataCollection(SPTimerServiceInstance.Local);
			foreach (SPAdminConfigData spadminConfigData in spadminConfigDataCollection)
			{
				spadminConfigData.Delete();
			}
		}
	}
}
