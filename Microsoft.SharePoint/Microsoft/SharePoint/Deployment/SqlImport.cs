using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017DB RID: 6107
	internal abstract class SqlImport : SqlDeployment
	{
		// Token: 0x0600FD2A RID: 64810 RVA: 0x00639EB6 File Offset: 0x006380B6
		public SqlImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, string strTag)
			: base(site)
		{
			this.m_context = context;
			this.m_web = web;
			this.m_xr = xr;
			this.m_strTag = strTag;
		}

		// Token: 0x17004DB4 RID: 19892
		// (get) Token: 0x0600FD2B RID: 64811 RVA: 0x00639EDD File Offset: 0x006380DD
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600FD2C RID: 64812 RVA: 0x00639EE8 File Offset: 0x006380E8
		public override void Run()
		{
			if (!(this.m_xr.Name == this.m_strTag))
			{
				this.m_xr.Read();
				return;
			}
			if (this.ShouldRun(this.m_context.Settings, this.m_context))
			{
				SqlSession sqlSession = base.Site.SqlSession;
				this.ProcessElement(this.m_context, this.m_xr, sqlSession);
				bool isEmptyElement = this.m_xr.IsEmptyElement;
				this.m_xr.Read();
				return;
			}
			this.m_xr.ReadToNextSibling(this.m_strTag);
		}

		// Token: 0x0600FD2D RID: 64813 RVA: 0x00639F7D File Offset: 0x0063817D
		public virtual void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
		}

		// Token: 0x04009BED RID: 39917
		private ImportStreamingContext m_context;

		// Token: 0x04009BEE RID: 39918
		private XmlReader m_xr;

		// Token: 0x04009BEF RID: 39919
		private SPWeb m_web;

		// Token: 0x04009BF0 RID: 39920
		private string m_strTag;
	}
}
