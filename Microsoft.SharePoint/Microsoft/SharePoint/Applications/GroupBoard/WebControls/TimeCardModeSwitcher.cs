using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358A RID: 13706
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TimeCardModeSwitcher : WebControl, INamingContainer
	{
		// Token: 0x1700A39F RID: 41887
		// (get) Token: 0x0601FDD8 RID: 130520 RVA: 0x00B0B96C File Offset: 0x00B09B6C
		// (set) Token: 0x0601FDD9 RID: 130521 RVA: 0x00B0B974 File Offset: 0x00B09B74
		public ITemplate SimpleTemplate
		{
			get
			{
				return this.simpleTemplate;
			}
			set
			{
				this.simpleTemplate = value;
			}
		}

		// Token: 0x1700A3A0 RID: 41888
		// (get) Token: 0x0601FDDA RID: 130522 RVA: 0x00B0B97D File Offset: 0x00B09B7D
		// (set) Token: 0x0601FDDB RID: 130523 RVA: 0x00B0B985 File Offset: 0x00B09B85
		public ITemplate DetailTemplate
		{
			get
			{
				return this.detailTemplate;
			}
			set
			{
				this.detailTemplate = value;
			}
		}

		// Token: 0x0601FDDC RID: 130524 RVA: 0x00B0B98E File Offset: 0x00B09B8E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.RenderContents(writer);
		}

		// Token: 0x0601FDDD RID: 130525 RVA: 0x00B0B998 File Offset: 0x00B09B98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			ITimeCardSettings timeCardSettings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
			ITemplate template;
			if (timeCardSettings.CalcDetails)
			{
				template = this.DetailTemplate;
			}
			else
			{
				template = this.SimpleTemplate;
			}
			template.InstantiateIn(this);
		}

		// Token: 0x04019FD5 RID: 106453
		private ITemplate simpleTemplate;

		// Token: 0x04019FD6 RID: 106454
		private ITemplate detailTemplate;
	}
}
