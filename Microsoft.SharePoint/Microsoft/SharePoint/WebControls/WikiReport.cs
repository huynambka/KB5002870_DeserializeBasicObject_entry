using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002407 RID: 9223
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WikiReport : TemplateBasedControl
	{
		// Token: 0x17006CA8 RID: 27816
		// (get) Token: 0x06016AB6 RID: 92854 RVA: 0x008A8E45 File Offset: 0x008A7045
		protected override string DefaultTemplateName
		{
			get
			{
				return "WikiReport";
			}
		}

		// Token: 0x17006CA9 RID: 27817
		// (get) Token: 0x06016AB7 RID: 92855 RVA: 0x008A8E4C File Offset: 0x008A704C
		// (set) Token: 0x06016AB8 RID: 92856 RVA: 0x008A8E54 File Offset: 0x008A7054
		public string NumPages
		{
			get
			{
				return this.m_strNumPages;
			}
			set
			{
				this.m_strNumPages = value;
			}
		}

		// Token: 0x17006CAA RID: 27818
		// (get) Token: 0x06016AB9 RID: 92857 RVA: 0x008A8E5D File Offset: 0x008A705D
		// (set) Token: 0x06016ABA RID: 92858 RVA: 0x008A8E65 File Offset: 0x008A7065
		public string DataSource
		{
			get
			{
				return this.m_dataSource;
			}
			set
			{
				this.m_dataSource = value;
			}
		}

		// Token: 0x06016ABB RID: 92859 RVA: 0x008A8E70 File Offset: 0x008A7070
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			WikiReportIterator wikiReportIterator = (WikiReportIterator)this.TemplateContainer.FindControl("WikiReportIterator");
			if (wikiReportIterator != null)
			{
				wikiReportIterator.NumPages = this.NumPages;
				wikiReportIterator.DataSource = this.DataSource;
			}
		}

		// Token: 0x0400E802 RID: 59394
		private string m_strNumPages;

		// Token: 0x0400E803 RID: 59395
		private string m_dataSource;
	}
}
