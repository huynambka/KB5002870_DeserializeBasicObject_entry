using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002283 RID: 8835
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ThemedClusteredHoverImage : ClusteredHyperlink
	{
		// Token: 0x17006734 RID: 26420
		// (get) Token: 0x06015B51 RID: 88913 RVA: 0x008518C0 File Offset: 0x0084FAC0
		// (set) Token: 0x06015B52 RID: 88914 RVA: 0x008518E9 File Offset: 0x0084FAE9
		public virtual int HoverOffsetX
		{
			get
			{
				object obj = this.ViewState["HoverOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["HoverOffsetX"] = value;
			}
		}

		// Token: 0x17006735 RID: 26421
		// (get) Token: 0x06015B53 RID: 88915 RVA: 0x00851904 File Offset: 0x0084FB04
		// (set) Token: 0x06015B54 RID: 88916 RVA: 0x0085192D File Offset: 0x0084FB2D
		public virtual int HoverOffsetY
		{
			get
			{
				object obj = this.ViewState["HoverOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["HoverOffsetY"] = value;
			}
		}

		// Token: 0x17006736 RID: 26422
		// (get) Token: 0x06015B55 RID: 88917 RVA: 0x00851945 File Offset: 0x0084FB45
		protected override bool UseImportant
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015B56 RID: 88918 RVA: 0x00851948 File Offset: 0x0084FB48
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string text = "this.firstChild.style.left='-{0}px'; this.firstChild.style.top='-{1}px';";
			string text2 = "this.firstChild.style.left='-{0}px'; this.firstChild.style.top='-{1}px';";
			if (base.TouchMode)
			{
				text = "this.firstChild.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.firstChild.style.top='-{1}px';";
				text2 = "this.firstChild.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.firstChild.style.top='-{1}px';";
			}
			writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, text, new object[] { this.HoverOffsetX, this.HoverOffsetY }));
			writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, text2, new object[] { this.OffsetX, this.OffsetY }));
			base.AddAttributesToRender(writer);
		}
	}
}
