using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002642 RID: 9794
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileControlContainer : Panel
	{
		// Token: 0x170072AF RID: 29359
		// (get) Token: 0x06017C79 RID: 97401 RVA: 0x00905088 File Offset: 0x00903288
		public override int VisibleWeight
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				int num = 0;
				if (!this.Weightless)
				{
					SPContext context = SPContext.GetContext(HttpContext.Current);
					if (context != null)
					{
						string text = "mobile_paginationweight";
						num = SPMobileUtility.GetMobileConfigValueAsInt(context.Web, text);
					}
				}
				return num;
			}
		}

		// Token: 0x170072B0 RID: 29360
		// (get) Token: 0x06017C7A RID: 97402 RVA: 0x009050C1 File Offset: 0x009032C1
		// (set) Token: 0x06017C7B RID: 97403 RVA: 0x009050C9 File Offset: 0x009032C9
		public bool Weightless
		{
			get
			{
				return this.m_WeightLess;
			}
			set
			{
				this.m_WeightLess = value;
			}
		}

		// Token: 0x06017C7C RID: 97404 RVA: 0x009050D2 File Offset: 0x009032D2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x170072B1 RID: 29361
		// (get) Token: 0x06017C7D RID: 97405 RVA: 0x009050E1 File Offset: 0x009032E1
		// (set) Token: 0x06017C7E RID: 97406 RVA: 0x009050E9 File Offset: 0x009032E9
		public SPMobileTextDirection Direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value;
			}
		}

		// Token: 0x0400F2EF RID: 62191
		private bool m_WeightLess;

		// Token: 0x0400F2F0 RID: 62192
		private SPMobileTextDirection m_Direction;
	}
}
