using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C3 RID: 9155
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClusteredImage : Image
	{
		// Token: 0x17006BC1 RID: 27585
		// (get) Token: 0x060167D7 RID: 92119 RVA: 0x0089B6A8 File Offset: 0x008998A8
		// (set) Token: 0x060167D8 RID: 92120 RVA: 0x0089B6D1 File Offset: 0x008998D1
		public virtual int OffsetX
		{
			get
			{
				object obj = this.ViewState["OffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["OffsetX"] = value;
			}
		}

		// Token: 0x17006BC2 RID: 27586
		// (get) Token: 0x060167D9 RID: 92121 RVA: 0x0089B6EC File Offset: 0x008998EC
		// (set) Token: 0x060167DA RID: 92122 RVA: 0x0089B715 File Offset: 0x00899915
		public virtual int OffsetY
		{
			get
			{
				object obj = this.ViewState["OffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["OffsetY"] = value;
			}
		}

		// Token: 0x17006BC3 RID: 27587
		// (get) Token: 0x060167DB RID: 92123 RVA: 0x0089B730 File Offset: 0x00899930
		// (set) Token: 0x060167DC RID: 92124 RVA: 0x0089B75D File Offset: 0x0089995D
		public override Unit Width
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				object obj = this.ViewState["Width"];
				if (obj == null)
				{
					return Unit.Empty;
				}
				return (Unit)obj;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState["Width"] = value;
			}
		}

		// Token: 0x17006BC4 RID: 27588
		// (get) Token: 0x060167DD RID: 92125 RVA: 0x0089B778 File Offset: 0x00899978
		// (set) Token: 0x060167DE RID: 92126 RVA: 0x0089B7A5 File Offset: 0x008999A5
		public override Unit Height
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				object obj = this.ViewState["Height"];
				if (obj == null)
				{
					return Unit.Empty;
				}
				return (Unit)obj;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState["Height"] = value;
			}
		}

		// Token: 0x17006BC5 RID: 27589
		// (get) Token: 0x060167DF RID: 92127 RVA: 0x0089B7C0 File Offset: 0x008999C0
		// (set) Token: 0x060167E0 RID: 92128 RVA: 0x0089B7ED File Offset: 0x008999ED
		public virtual string Float
		{
			get
			{
				object obj = this.ViewState["Float"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Float"] = value;
			}
		}

		// Token: 0x17006BC6 RID: 27590
		// (get) Token: 0x060167E1 RID: 92129 RVA: 0x0089B800 File Offset: 0x00899A00
		// (set) Token: 0x060167E2 RID: 92130 RVA: 0x0089B82D File Offset: 0x00899A2D
		public virtual string ClassName
		{
			get
			{
				object obj = this.ViewState["ClassName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ClassName"] = value;
			}
		}

		// Token: 0x17006BC7 RID: 27591
		// (get) Token: 0x060167E3 RID: 92131 RVA: 0x0089B840 File Offset: 0x00899A40
		// (set) Token: 0x060167E4 RID: 92132 RVA: 0x0089B869 File Offset: 0x00899A69
		internal bool UseImportantRule
		{
			get
			{
				object obj = this.ViewState["UseImportantRule"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["UseImportantRule"] = value;
			}
		}

		// Token: 0x17006BC8 RID: 27592
		// (get) Token: 0x060167E5 RID: 92133 RVA: 0x0089B881 File Offset: 0x00899A81
		// (set) Token: 0x060167E6 RID: 92134 RVA: 0x0089B898 File Offset: 0x00899A98
		public string ThemeKey
		{
			get
			{
				return this.ViewState["ThemeKey"] as string;
			}
			set
			{
				this.ViewState["ThemeKey"] = value;
			}
		}

		// Token: 0x060167E7 RID: 92135 RVA: 0x0089B8AC File Offset: 0x00899AAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string @float = this.Float;
			string className = this.ClassName;
			base.Style["position"] = "absolute";
			base.Style["left"] = string.Format(CultureInfo.InvariantCulture, this.UseImportantRule ? "-{0}px !important" : "-{0}px", new object[] { this.OffsetX });
			base.Style["top"] = string.Format(CultureInfo.InvariantCulture, this.UseImportantRule ? "-{0}px !important" : "-{0}px", new object[] { this.OffsetY });
			string text = this.ImageUrl;
			if (!string.IsNullOrEmpty(this.ThemeKey))
			{
				text = SPUtility.GetThemedImageUrl(text, this.ThemeKey);
			}
			text = SPHttpUtility.HtmlEncode(text);
			output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"height:{0}px;width:{1}px;position:relative;display:inline-block;overflow:hidden;{2}{3}\"{4}{5}>", new object[]
			{
				Convert.ToInt32(this.Height.Value),
				Convert.ToInt32(this.Width.Value),
				(!string.IsNullOrEmpty(@float)) ? "float:" : string.Empty,
				@float,
				string.IsNullOrEmpty(className) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " class=\"s4-clust {0}\"", new object[] { className }),
				string.IsNullOrEmpty(this.ID) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " id=\"{0}\"", new object[] { this.ID })
			}));
			base.Render(output);
			output.Write("</span>");
		}
	}
}
