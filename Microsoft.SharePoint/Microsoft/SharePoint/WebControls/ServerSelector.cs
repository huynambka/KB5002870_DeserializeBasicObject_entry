using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002393 RID: 9107
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ServerSelector : PersistedObjectContextSelector<SPServer>
	{
		// Token: 0x0601650E RID: 91406 RVA: 0x0088A884 File Offset: 0x00888A84
		public ServerSelector()
		{
			base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
			base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x17006A9D RID: 27293
		// (get) Token: 0x0601650F RID: 91407 RVA: 0x0088A8D7 File Offset: 0x00888AD7
		// (set) Token: 0x06016510 RID: 91408 RVA: 0x0088A8DF File Offset: 0x00888ADF
		internal bool DefaultSelectionIsAll
		{
			get
			{
				return this.m_DefaultSelectionIsAll;
			}
			set
			{
				this.m_DefaultSelectionIsAll = value;
			}
		}

		// Token: 0x17006A9E RID: 27294
		// (get) Token: 0x06016511 RID: 91409 RVA: 0x0088A8E8 File Offset: 0x00888AE8
		protected override string NavigateUrl
		{
			get
			{
				return "/_admin/SelectServer.aspx";
			}
		}

		// Token: 0x17006A9F RID: 27295
		// (get) Token: 0x06016512 RID: 91410 RVA: 0x0088A8EF File Offset: 0x00888AEF
		protected override string TypeName
		{
			get
			{
				return SPResource.GetString("ServerTypeName", new object[0]);
			}
		}

		// Token: 0x17006AA0 RID: 27296
		// (get) Token: 0x06016513 RID: 91411 RVA: 0x0088A901 File Offset: 0x00888B01
		protected override string Key
		{
			get
			{
				return "ServerId";
			}
		}

		// Token: 0x06016514 RID: 91412 RVA: 0x0088A908 File Offset: 0x00888B08
		protected override string DefaultSelectionId()
		{
			if (this.DefaultSelectionIsAll)
			{
				return string.Empty;
			}
			SPServer local = SPServer.Local;
			if (local == null)
			{
				return null;
			}
			return local.Id.ToString();
		}

		// Token: 0x0400E40C RID: 58380
		private bool m_DefaultSelectionIsAll;
	}
}
