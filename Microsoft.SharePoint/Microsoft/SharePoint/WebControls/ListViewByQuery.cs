using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E6 RID: 8934
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ListViewByQuery : WebControl
	{
		// Token: 0x1700684F RID: 26703
		// (get) Token: 0x06015E49 RID: 89673 RVA: 0x00861DA2 File Offset: 0x0085FFA2
		// (set) Token: 0x06015E4A RID: 89674 RVA: 0x00861DAA File Offset: 0x0085FFAA
		public SPList List
		{
			get
			{
				return this.m_list;
			}
			set
			{
				this.m_list = value;
			}
		}

		// Token: 0x17006850 RID: 26704
		// (get) Token: 0x06015E4B RID: 89675 RVA: 0x00861DB3 File Offset: 0x0085FFB3
		// (set) Token: 0x06015E4C RID: 89676 RVA: 0x00861DBB File Offset: 0x0085FFBB
		public SPQuery Query
		{
			get
			{
				return this.m_query;
			}
			set
			{
				this.m_query = value;
			}
		}

		// Token: 0x17006851 RID: 26705
		// (get) Token: 0x06015E4D RID: 89677 RVA: 0x00861DC4 File Offset: 0x0085FFC4
		// (set) Token: 0x06015E4E RID: 89678 RVA: 0x00861DCC File Offset: 0x0085FFCC
		public bool DisableSort
		{
			get
			{
				return this.m_fDisableSort;
			}
			set
			{
				this.m_fDisableSort = value;
			}
		}

		// Token: 0x17006852 RID: 26706
		// (get) Token: 0x06015E4F RID: 89679 RVA: 0x00861DD5 File Offset: 0x0085FFD5
		// (set) Token: 0x06015E50 RID: 89680 RVA: 0x00861DDD File Offset: 0x0085FFDD
		public bool DisableFilter
		{
			get
			{
				return this.m_fDisableFilter;
			}
			set
			{
				this.m_fDisableFilter = value;
			}
		}

		// Token: 0x17006853 RID: 26707
		// (get) Token: 0x06015E51 RID: 89681 RVA: 0x00861DE6 File Offset: 0x0085FFE6
		// (set) Token: 0x06015E52 RID: 89682 RVA: 0x00861DEE File Offset: 0x0085FFEE
		internal NameValueCollection CamlVariables
		{
			get
			{
				return this.m_camlVariables;
			}
			set
			{
				this.m_camlVariables = value;
			}
		}

		// Token: 0x06015E53 RID: 89683 RVA: 0x00861DF7 File Offset: 0x0085FFF7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x06015E54 RID: 89684 RVA: 0x00861E00 File Offset: 0x00860000
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
		}

		// Token: 0x06015E55 RID: 89685 RVA: 0x00861E14 File Offset: 0x00860014
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.DisableSort)
			{
				this.List.ParentWeb.Request.SetVar(this.List.ParentWeb.Url, "SortDisable", "TRUE");
			}
			if (this.DisableFilter)
			{
				this.List.ParentWeb.Request.SetVar(this.List.ParentWeb.Url, "FilterDisable", "TRUE");
			}
			this.List.ParentWeb.Request.SetVar(this.List.ParentWeb.Url, "MasterVersion", this.List.ParentWeb.UIVersion.ToString(CultureInfo.InvariantCulture));
			if (this.CamlVariables != null)
			{
				foreach (string text in this.CamlVariables.AllKeys)
				{
					this.List.ParentWeb.Request.SetVar(this.List.ParentWeb.Url, text, this.CamlVariables[text]);
				}
			}
			string text2 = this.List.RenderAsHtml(this.m_query);
			writer.Write(text2);
		}

		// Token: 0x0400E0B9 RID: 57529
		private SPList m_list;

		// Token: 0x0400E0BA RID: 57530
		private SPQuery m_query;

		// Token: 0x0400E0BB RID: 57531
		private bool m_fDisableSort;

		// Token: 0x0400E0BC RID: 57532
		private bool m_fDisableFilter;

		// Token: 0x0400E0BD RID: 57533
		private NameValueCollection m_camlVariables;
	}
}
