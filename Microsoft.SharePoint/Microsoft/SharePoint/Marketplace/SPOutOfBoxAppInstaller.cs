using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF7 RID: 7415
	internal class SPOutOfBoxAppInstaller
	{
		// Token: 0x06012544 RID: 75076 RVA: 0x00708F9B File Offset: 0x0070719B
		internal SPOutOfBoxAppInstaller(SPWeb web)
		{
			this.web = web;
		}

		// Token: 0x06012545 RID: 75077 RVA: 0x00708FAC File Offset: 0x007071AC
		internal void InstallFeatureApp(Guid featureId, SPFeatureDefinitionScope featureDefinitionScope)
		{
			if (this.web.Features[featureId] == null)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					this.web.Features.Add(featureId, this.web.Site.CompatibilityLevel, false, featureDefinitionScope);
				}
			}
		}

		// Token: 0x06012546 RID: 75078 RVA: 0x00709018 File Offset: 0x00707218
		internal static string GetListCreationPageUrl(SPWeb web, string queryString)
		{
			string text = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(web), "new.aspx");
			return SPOutOfBoxAppInstaller.AppendQueryString(text, queryString);
		}

		// Token: 0x06012547 RID: 75079 RVA: 0x00709040 File Offset: 0x00707240
		internal static string AppendQueryString(string pageUrl, string queryString)
		{
			bool flag = pageUrl.IndexOf('?') != -1;
			return string.Format(CultureInfo.CurrentUICulture, flag ? "{0}&{1}" : "{0}?{1}", new object[] { pageUrl, queryString });
		}

		// Token: 0x0400C171 RID: 49521
		private const string ListCreationPageName = "new.aspx";

		// Token: 0x0400C172 RID: 49522
		private SPWeb web;
	}
}
