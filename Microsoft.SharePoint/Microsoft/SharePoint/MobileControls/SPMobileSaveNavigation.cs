using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002669 RID: 9833
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSaveNavigation : SPMobileCancelNavigation
	{
		// Token: 0x06017D26 RID: 97574 RVA: 0x009076AD File Offset: 0x009058AD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnClick(object sender, EventArgs e)
		{
			base.MobilePage.Validate();
			if (!base.MobilePage.IsValid)
			{
				return;
			}
			if (this.TrySaveItem())
			{
				SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x06017D27 RID: 97575 RVA: 0x009076E4 File Offset: 0x009058E4
		public virtual bool TrySaveItem()
		{
			uint num = 0U;
			foreach (object obj in this.FieldControlCollection)
			{
				SPMobileBaseFieldControl spmobileBaseFieldControl = (SPMobileBaseFieldControl)obj;
				num += 1U;
				spmobileBaseFieldControl.TrySaveFieldValue();
			}
			if (this.PageType == PAGETYPE.PAGE_EDITFORM)
			{
				if (num >= 0U && num <= 10U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS00TO10);
				}
				else if (num >= 11U && num <= 20U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS11TO20);
				}
				else if (num >= 21U && num <= 30U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS21TO30);
				}
				else if (num >= 31U && num <= 40U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS31TO40);
				}
				else if (num >= 41U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS41UP);
				}
			}
			return SaveButton.SaveItem(this.SharePointContext, false, string.Empty);
		}

		// Token: 0x06017D28 RID: 97576 RVA: 0x009077C4 File Offset: 0x009059C4
		[Obsolete("Use TrySaveItem() instead.")]
		public virtual void SaveItem(SPMobileContext mobilecontext)
		{
			uint num = 0U;
			foreach (object obj in this.FieldControlCollection)
			{
				SPMobileBaseFieldControl spmobileBaseFieldControl = (SPMobileBaseFieldControl)obj;
				num += 1U;
				spmobileBaseFieldControl.TrySaveFieldValue();
			}
			SaveButton.SaveItem(this.SharePointContext, false, string.Empty);
			if (this.PageType == PAGETYPE.PAGE_EDITFORM)
			{
				if (num >= 0U && num <= 10U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS00TO10);
					return;
				}
				if (num >= 11U && num <= 20U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS11TO20);
					return;
				}
				if (num >= 21U && num <= 30U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS21TO30);
					return;
				}
				if (num >= 31U && num <= 40U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS31TO40);
					return;
				}
				if (num >= 41U)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_MOBILEEDITFIELDS41UP);
				}
			}
		}
	}
}
