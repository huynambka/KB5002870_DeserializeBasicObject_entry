using System;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030DF RID: 12511
	internal abstract class BdcDatabaseExtensionUpgradeAction : SPContentDatabaseExtensionUpgradeAction
	{
		// Token: 0x0601E448 RID: 123976 RVA: 0x00A786C4 File Offset: 0x00A768C4
		protected void ExecuteScriptFromResource(string resourceName)
		{
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
			{
				using (StreamReader streamReader = new StreamReader(manifestResourceStream, Encoding.UTF8, true, 1024, true))
				{
					base.ExecuteSql(streamReader, 0);
				}
			}
		}
	}
}
