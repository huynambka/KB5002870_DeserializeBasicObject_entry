using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002228 RID: 8744
	[Designer(typeof(SPVersionedPlaceHolderDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class VersionedPlaceHolder : PlaceHolder
	{
		// Token: 0x17006600 RID: 26112
		// (get) Token: 0x06015767 RID: 87911 RVA: 0x00840185 File Offset: 0x0083E385
		// (set) Token: 0x06015768 RID: 87912 RVA: 0x0084018D File Offset: 0x0083E38D
		public string UIVersion
		{
			get
			{
				return this.m_verUI;
			}
			set
			{
				this.m_verUI = value;
			}
		}

		// Token: 0x17006601 RID: 26113
		// (get) Token: 0x06015769 RID: 87913 RVA: 0x00840198 File Offset: 0x0083E398
		// (set) Token: 0x0601576A RID: 87914 RVA: 0x008401D4 File Offset: 0x0083E3D4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				bool flag = base.Visible;
				if (flag)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					if (contextWeb != null && !SPUtility.UIVersionsAreCompatible(contextWeb.UIVersion, this.UIVersion))
					{
						flag = false;
					}
				}
				return flag;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0400DE60 RID: 56928
		private string m_verUI = "3";
	}
}
