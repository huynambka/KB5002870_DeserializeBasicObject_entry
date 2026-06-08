using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002699 RID: 9881
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFilterStatusLabel : Label
	{
		// Token: 0x1700734E RID: 29518
		// (get) Token: 0x06017DFB RID: 97787 RVA: 0x00909DF4 File Offset: 0x00907FF4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !string.IsNullOrEmpty(this.FilterField) && !string.IsNullOrEmpty(this.FilterValue);
			}
		}

		// Token: 0x06017DFC RID: 97788 RVA: 0x00909E14 File Offset: 0x00908014
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string @string = SPResource.GetString("MobileViewFilterStatusLabel", new object[0]);
			base.Text = string.Format(invariantCulture, @string, new object[] { this.FilterField, this.FilterValue });
		}

		// Token: 0x1700734F RID: 29519
		// (get) Token: 0x06017DFD RID: 97789 RVA: 0x00909E68 File Offset: 0x00908068
		private SPList ContextList
		{
			get
			{
				SPContext context = SPContext.GetContext(this.Context);
				if (context == null)
				{
					return null;
				}
				return context.List;
			}
		}

		// Token: 0x17007350 RID: 29520
		// (get) Token: 0x06017DFE RID: 97790 RVA: 0x00909E8C File Offset: 0x0090808C
		private string FilterField
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_filterField) && this.ContextList != null)
				{
					string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
					if (!string.IsNullOrEmpty(filterFieldQueryString))
					{
						SPField fieldByInternalName = this.ContextList.Fields.GetFieldByInternalName(filterFieldQueryString);
						this.m_filterField = fieldByInternalName.Title;
					}
				}
				return this.m_filterField;
			}
		}

		// Token: 0x17007351 RID: 29521
		// (get) Token: 0x06017DFF RID: 97791 RVA: 0x00909EE0 File Offset: 0x009080E0
		private string FilterValue
		{
			get
			{
				return SPMobileUtility.GetFilterValueQueryString();
			}
		}

		// Token: 0x0400F337 RID: 62263
		private string m_filterField;
	}
}
