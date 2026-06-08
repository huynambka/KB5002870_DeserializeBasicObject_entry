using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003308 RID: 13064
	[TargetSchemaVersion("15.0.3.0")]
	internal class VisualUpgradeAction15 : SPWebWssAction
	{
		// Token: 0x17009EA4 RID: 40612
		// (get) Token: 0x0601EB37 RID: 125751 RVA: 0x00A8BAF7 File Offset: 0x00A89CF7
		public override string Description
		{
			get
			{
				return "Provision new master pages for O15 onto all webs and perform Visual Upgrade.";
			}
		}

		// Token: 0x0601EB38 RID: 125752 RVA: 0x00A8BB00 File Offset: 0x00A89D00
		public override void Upgrade()
		{
			base.Log.InfoTag(2458638U, "Modifying UIVersion field choices on the master page gallery in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			this.UpdateMPLibUIVersionField(this.Web);
			base.Log.InfoTag(2458639U, "Provisioning seattle master page in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			this.ProvisionV15MasterPage(this.Web);
			base.Log.InfoTag(2458640U, "Updating masterpage in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			try
			{
				if (this.Web.WebTemplateId == 54 || this.Web.WebTemplateId == 21)
				{
					base.Log.InfoTag(2458641U, "Skipping updating masterpage in site: {0}\r\nSite Url: {1}.\r\nMySiteHost and MySitePersonalSite sites have their own master page upgrade action.", new object[]
					{
						this.Web.Name,
						this.Web.Url
					});
				}
				else
				{
					this.Web.ExecuteVisualUpgrade();
				}
			}
			catch (SPException)
			{
				base.Log.WarningTag(2458642U, "Visual Upgrade failed on site: {0}\r\nSite Url: {1}", new object[]
				{
					this.Web.Name,
					this.Web.Url
				});
			}
		}

		// Token: 0x0601EB39 RID: 125753 RVA: 0x00A8BC88 File Offset: 0x00A89E88
		private void UpdateMPLibUIVersionField(SPWeb web)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog != null)
			{
				SPFieldMultiChoice spfieldMultiChoice = catalog.Fields.TryGetFieldByStaticName("UIVersion") as SPFieldMultiChoice;
				if (spfieldMultiChoice != null)
				{
					try
					{
						if (!spfieldMultiChoice.Choices.Contains("15"))
						{
							spfieldMultiChoice.Choices.Add("15");
						}
						spfieldMultiChoice.DefaultValue = "15";
						spfieldMultiChoice.Update(true);
						return;
					}
					catch (SPException ex)
					{
						base.Log.ErrorTag(2458643U, "Unable to modify master page gallery UIVersion field. Error updating field.", ex);
						return;
					}
				}
				base.Log.ErrorTag(2458644U, "Unable to modify master page gallery UIVersion field. Could not find field.");
				return;
			}
			base.Log.ErrorTag(2458645U, "Unable to modify master page gallery UIVersion field. Could not find master page gallery.");
		}

		// Token: 0x0601EB3A RID: 125754 RVA: 0x00A8BD48 File Offset: 0x00A89F48
		private void ProvisionV15MasterPage(SPWeb web)
		{
			SPUtility.ProvisionMasterPage(web, "seattle.master", null, null, "seattle");
		}

		// Token: 0x04019395 RID: 103317
		internal const int MySiteHostWebTemplate = 54;

		// Token: 0x04019396 RID: 103318
		internal const int MySitePersonalWebTemplate = 21;
	}
}
