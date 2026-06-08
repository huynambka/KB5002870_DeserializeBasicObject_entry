using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032FC RID: 13052
	[TargetSchemaVersion("15.0.3.0")]
	internal class UpgradeAppCatalogSettings : SPSubscriptionSettingsDatabaseAction
	{
		// Token: 0x17009E9B RID: 40603
		// (get) Token: 0x0601EB1A RID: 125722 RVA: 0x00A8B94C File Offset: 0x00A89B4C
		public override string Description
		{
			get
			{
				return "Update app catalog settings";
			}
		}

		// Token: 0x0601EB1B RID: 125723 RVA: 0x00A8B953 File Offset: 0x00A89B53
		public override void Upgrade()
		{
			this.RenameProperty("__HostSiteId", "__AppCatSiteId");
			this.RenameProperty("__CorporateCatalogId", "__AppCatListId");
		}

		// Token: 0x0601EB1C RID: 125724 RVA: 0x00A8B978 File Offset: 0x00A89B78
		private void RenameProperty(string oldPropertyName, string newPropertyName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n            UPDATE \r\n                [dbo].[PropertySet] \r\n            SET \r\n                [Xml].modify(\r\n                    'replace value of (/entries/entry[@name=\"{0}\"]/@name)[1]\r\n                    with (\"{1}\")')", new object[] { oldPropertyName, newPropertyName });
			base.ExecuteDataDefinitionMethod(this.SqlSession, text);
			base.Log.DebugTag(2458579U, string.Format(CultureInfo.InvariantCulture, "Successfully changed property name from {0} to {1}.", new object[] { oldPropertyName, newPropertyName }));
		}

		// Token: 0x04019393 RID: 103315
		private const string AppCatalogSettingsQueryFormat = "\r\n            UPDATE \r\n                [dbo].[PropertySet] \r\n            SET \r\n                [Xml].modify(\r\n                    'replace value of (/entries/entry[@name=\"{0}\"]/@name)[1]\r\n                    with (\"{1}\")')";
	}
}
