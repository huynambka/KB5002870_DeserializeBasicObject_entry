using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003314 RID: 13076
	[TargetSchemaVersion("15.0.29.0")]
	internal class UpdateMasterPageNamesInComposedLooksList : SPWebWssAction
	{
		// Token: 0x17009EB0 RID: 40624
		// (get) Token: 0x0601EB5D RID: 125789 RVA: 0x00A8C8BD File Offset: 0x00A8AABD
		public override string Description
		{
			get
			{
				return "Upgrade action that updates the composed looks list with new master page file names.";
			}
		}

		// Token: 0x0601EB5E RID: 125790 RVA: 0x00A8C8C4 File Offset: 0x00A8AAC4
		public override void Upgrade()
		{
			base.Log.InfoTag(2458708U, "Get composed looks list");
			this.m_composedLooksList = this.Web.GetCatalog(SPListTemplateType.DesignCatalog);
			if (this.m_composedLooksList != null)
			{
				this.ReplaceMasterPageInLooks("overlay.master", "seattle.master");
				this.ReplaceMasterPageInLooks("v15.master", "seattle.master");
				this.ReplaceMasterPageInLooks("belltown.master", "oslo.master");
				return;
			}
			base.Log.WarningTag(2458709U, "Could not find composed looks list on this web.");
		}

		// Token: 0x0601EB5F RID: 125791 RVA: 0x00A8C948 File Offset: 0x00A8AB48
		private void ReplaceMasterPageInLooks(string oldMasterPageFileName, string newMasterPageFileName)
		{
			SPListItemCollection looksWithMasterPage = this.GetLooksWithMasterPage(oldMasterPageFileName);
			foreach (object obj in looksWithMasterPage)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text = splistItem["MasterPageUrl"] as string;
				if (text != null)
				{
					try
					{
						splistItem["MasterPageUrl"] = text.Replace(oldMasterPageFileName, newMasterPageFileName);
						splistItem.Update();
					}
					catch (SPException ex)
					{
						base.Log.WarningTag(2458710U, "Failed to update one composed look to use '{0}' instead of '{1}'", ex, new object[] { newMasterPageFileName, oldMasterPageFileName });
					}
				}
			}
		}

		// Token: 0x0601EB60 RID: 125792 RVA: 0x00A8CA0C File Offset: 0x00A8AC0C
		private SPListItemCollection GetLooksWithMasterPage(string masterPageFileName)
		{
			if (this.m_composedLooksList == null)
			{
				throw new InvalidOperationException("m_composedLooksList is null");
			}
			if (string.IsNullOrEmpty(masterPageFileName))
			{
				throw new ArgumentNullException("masterPageFileName");
			}
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>                   \r\n                    <Contains>\r\n                        <FieldRef Name='MasterPageUrl'/><Value Type='URL'>{0}</Value>\r\n                    </Contains>\r\n                </Where>", new object[] { masterPageFileName });
			spquery.RowLimit = 0U;
			return this.m_composedLooksList.GetItems(spquery);
		}

		// Token: 0x04019397 RID: 103319
		private SPList m_composedLooksList;
	}
}
