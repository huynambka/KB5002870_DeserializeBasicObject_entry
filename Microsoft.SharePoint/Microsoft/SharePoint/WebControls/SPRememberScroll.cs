using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A8 RID: 9128
	[ParseChildren(ChildrenAsProperties = false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRememberScroll : Panel
	{
		// Token: 0x0601663B RID: 91707 RVA: 0x008937E8 File Offset: 0x008919E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			SPPageContentManager.RegisterHiddenField(this.Page, this.ClientID + "ScrollTop", "0");
			SPPageContentManager.RegisterHiddenField(this.Page, this.ClientID + "ScrollLeft", "0");
		}

		// Token: 0x0601663C RID: 91708 RVA: 0x0089383C File Offset: 0x00891A3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.Visible)
			{
				return;
			}
			this.m_scrollTop = HttpContext.Current.Request.Params[this.ClientID + "ScrollTop"];
			this.m_scrollLeft = HttpContext.Current.Request.Params[this.ClientID + "ScrollLeft"];
			this.RegisterOnScrollFunction();
			this.RegisterRestoreScrollFunction();
			this.RegisterRestoreCall();
			if (this.m_scrollTop != null && this.m_scrollTop.Length != 0 && this.m_scrollLeft != null)
			{
				int length = this.m_scrollLeft.Length;
			}
		}

		// Token: 0x0601663D RID: 91709 RVA: 0x008938E8 File Offset: 0x00891AE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.Attributes["onscroll"] = this.OnScroll;
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0601663E RID: 91710 RVA: 0x00893908 File Offset: 0x00891B08
		private void RegisterOnScrollFunction()
		{
			if (SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SPRememberScroll), "divonscroll"))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(2000);
			stringBuilder.Append("function ");
			stringBuilder.Append(this.OnScrollFunction);
			stringBuilder.Append("(div){\n");
			stringBuilder.Append("var form = document.forms.");
			stringBuilder.Append(this.Page.Form.ClientID);
			stringBuilder.Append(";\n");
			stringBuilder.Append("var name = div.id;\n");
			stringBuilder.Append("var scrollTop = form[name + 'ScrollTop'];\n");
			stringBuilder.Append("var scrollLeft = form[name + 'ScrollLeft'];\n");
			stringBuilder.Append("scrollTop.value = div.scrollTop;\n");
			stringBuilder.Append("scrollLeft.value = div.scrollLeft;\n");
			stringBuilder.Append("}");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPRememberScroll), "divonscroll", stringBuilder.ToString());
		}

		// Token: 0x0601663F RID: 91711 RVA: 0x008939FC File Offset: 0x00891BFC
		private void RegisterRestoreScrollFunction()
		{
			if (SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SPRememberScroll), "divrestorescroll"))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(300);
			stringBuilder.Append("function ");
			stringBuilder.Append(this.RestoreFunction);
			stringBuilder.Append("(div, scrollTop, scrollLeft){\n");
			stringBuilder.Append("div.scrollTop = scrollTop;\n");
			stringBuilder.Append("div.scrollLeft = scrollLeft;\n");
			stringBuilder.Append("}\n");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPRememberScroll), "divrestorescroll", stringBuilder.ToString());
		}

		// Token: 0x06016640 RID: 91712 RVA: 0x00893A9C File Offset: 0x00891C9C
		private void RegisterRestoreCall()
		{
			string text = this.ID + "callrestorescroll";
			if (SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SPRememberScroll), text))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(400);
			stringBuilder.Append("function ");
			stringBuilder.Append("_spRestoreScrollForDiv_");
			stringBuilder.Append(this.ID);
			stringBuilder.Append("(){\n");
			if (!this.Page.IsPostBack)
			{
				stringBuilder.Append("return;");
			}
			stringBuilder.Append("var div = document.getElementById(\"");
			stringBuilder.Append(this.ClientID);
			stringBuilder.Append("\");");
			stringBuilder.Append(this.RestoreFunction);
			stringBuilder.Append("(div,");
			stringBuilder.Append(SPEncode.ScriptEncode(this.ScrollTop));
			stringBuilder.Append(",");
			stringBuilder.Append(SPEncode.ScriptEncode(this.ScrollLeft));
			stringBuilder.Append(");}");
			stringBuilder.Append("\n_spBodyOnLoadFunctionNames.push(\"");
			stringBuilder.Append("_spRestoreScrollForDiv_");
			stringBuilder.Append(this.ID);
			stringBuilder.Append("\");");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPRememberScroll), text, stringBuilder.ToString());
		}

		// Token: 0x17006B14 RID: 27412
		// (get) Token: 0x06016641 RID: 91713 RVA: 0x00893BEF File Offset: 0x00891DEF
		private string RestoreFunction
		{
			get
			{
				return "_spRestoreDivScrollBars";
			}
		}

		// Token: 0x17006B15 RID: 27413
		// (get) Token: 0x06016642 RID: 91714 RVA: 0x00893BF6 File Offset: 0x00891DF6
		private string OnScroll
		{
			get
			{
				return "javascript:" + this.OnScrollFunction + "(this);return false;";
			}
		}

		// Token: 0x17006B16 RID: 27414
		// (get) Token: 0x06016643 RID: 91715 RVA: 0x00893C0D File Offset: 0x00891E0D
		private string OnScrollFunction
		{
			get
			{
				return "_spOnScroll";
			}
		}

		// Token: 0x17006B17 RID: 27415
		// (get) Token: 0x06016644 RID: 91716 RVA: 0x00893C14 File Offset: 0x00891E14
		// (set) Token: 0x06016645 RID: 91717 RVA: 0x00893C38 File Offset: 0x00891E38
		public string ScrollTop
		{
			get
			{
				if (this.m_scrollTop == null || this.m_scrollTop.Length == 0)
				{
					return "0";
				}
				return this.m_scrollTop;
			}
			set
			{
				int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				if (num < 0)
				{
					throw new ArgumentException();
				}
				this.m_scrollTop = value;
			}
		}

		// Token: 0x17006B18 RID: 27416
		// (get) Token: 0x06016646 RID: 91718 RVA: 0x00893C62 File Offset: 0x00891E62
		// (set) Token: 0x06016647 RID: 91719 RVA: 0x00893C88 File Offset: 0x00891E88
		public string ScrollLeft
		{
			get
			{
				if (this.m_scrollLeft == null || this.m_scrollLeft.Length == 0)
				{
					return "0";
				}
				return this.m_scrollLeft;
			}
			set
			{
				int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				if (num < 0)
				{
					throw new ArgumentException();
				}
				this.m_scrollLeft = value;
			}
		}

		// Token: 0x0400E546 RID: 58694
		private string m_scrollTop;

		// Token: 0x0400E547 RID: 58695
		private string m_scrollLeft;
	}
}
