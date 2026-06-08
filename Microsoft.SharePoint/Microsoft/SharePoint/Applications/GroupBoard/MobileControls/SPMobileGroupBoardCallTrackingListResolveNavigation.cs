using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034EB RID: 13547
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardCallTrackingListResolveNavigation : SPMobileCancelNavigation
	{
		// Token: 0x1700A287 RID: 41607
		// (get) Token: 0x0601F96F RID: 129391 RVA: 0x00AF70C4 File Offset: 0x00AF52C4
		protected string Command
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Command))
				{
					CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(this.ListItem);
					this.m_Command = calltrackConfirmFields.GetResolveCommand(this.Web.CurrentUser.ID);
				}
				return this.m_Command;
			}
		}

		// Token: 0x1700A288 RID: 41608
		// (get) Token: 0x0601F970 RID: 129392 RVA: 0x00AF710C File Offset: 0x00AF530C
		internal string UnresolveCmdString
		{
			get
			{
				return "Unresolve";
			}
		}

		// Token: 0x1700A289 RID: 41609
		// (get) Token: 0x0601F971 RID: 129393 RVA: 0x00AF7113 File Offset: 0x00AF5313
		public override string Text
		{
			get
			{
				if (!(this.Command == this.UnresolveCmdString))
				{
					return SPResource.GetString("CTToolbarButtonMarkAsResolved", new object[0]);
				}
				return SPResource.GetString("CTToolbarButtonMarkAsUnresolved", new object[0]);
			}
		}

		// Token: 0x1700A28A RID: 41610
		// (get) Token: 0x0601F972 RID: 129394 RVA: 0x00AF7149 File Offset: 0x00AF5349
		protected override bool DisplayNavigation
		{
			get
			{
				return !string.IsNullOrEmpty(this.Command) && this.AllowEdit(this.ListItem);
			}
		}

		// Token: 0x0601F973 RID: 129395 RVA: 0x00AF7168 File Offset: 0x00AF5368
		protected override void OnClick(object sender, EventArgs e)
		{
			if (this.Command == this.UnresolveCmdString)
			{
				this.UpdateResolution(false, string.Empty, null);
			}
			else if (this.Web != null)
			{
				this.UpdateResolution(true, this.Web.CurrentUser, DateTime.Now);
			}
			base.OnClick(sender, e);
		}

		// Token: 0x0601F974 RID: 129396 RVA: 0x00AF71C4 File Offset: 0x00AF53C4
		protected virtual void UpdateResolution(bool resolution, object user, object resolvedDate)
		{
			string text = "Resolved";
			string text2 = "ResolvedBy";
			string text3 = "ResolvedDate";
			if (SPMobileUtility.IsValidField(this.Item, text))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				bool flag = Convert.ToBoolean(this.Item[text], invariantCulture);
				if (flag != resolution)
				{
					this.Item[text] = resolution;
					this.Item[text2] = user;
					this.Item[text3] = resolvedDate;
				}
				this.Item.Update();
			}
		}

		// Token: 0x04019E0A RID: 105994
		private string m_Command = string.Empty;
	}
}
