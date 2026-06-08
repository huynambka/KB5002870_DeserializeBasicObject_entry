using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D8 RID: 6104
	internal abstract class SqlExport : SqlDeployment
	{
		// Token: 0x0600FD21 RID: 64801 RVA: 0x00639C26 File Offset: 0x00637E26
		public SqlExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw, string strTag)
			: base(site)
		{
			this.m_context = context;
			this.m_webid = webid;
			this.m_xw = xw;
			this.m_strTag = strTag;
			this.m_eo = eo;
		}

		// Token: 0x17004DB3 RID: 19891
		// (get) Token: 0x0600FD22 RID: 64802 RVA: 0x00639C55 File Offset: 0x00637E55
		public Guid WebId
		{
			get
			{
				return this.m_webid;
			}
		}

		// Token: 0x0600FD23 RID: 64803 RVA: 0x00639C60 File Offset: 0x00637E60
		public override void Run()
		{
			if (this.ShouldRun(this.m_context.Settings, this.m_context))
			{
				SqlSession sqlSession = this.m_context.ObjectManager.SqlSession;
				using (SPSqlCommand spsqlCommand = this.SetupSqlQuery(this.m_context, this.m_eo))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							this.m_xw.WriteStartElement(this.m_strTag, "urn:deployment-manifest-schema");
							this.ProcessElement(this.m_context, this.m_xw, sqlDataReader);
							this.m_xw.WriteEndElement();
						}
						sqlDataReader.Close();
					}
				}
			}
		}

		// Token: 0x0600FD24 RID: 64804 RVA: 0x00639D30 File Offset: 0x00637F30
		public virtual SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
		{
			return null;
		}

		// Token: 0x0600FD25 RID: 64805 RVA: 0x00639D33 File Offset: 0x00637F33
		public virtual void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
		}

		// Token: 0x04009BDC RID: 39900
		private ExportStreamingContext m_context;

		// Token: 0x04009BDD RID: 39901
		private string m_strTag;

		// Token: 0x04009BDE RID: 39902
		private XmlTextWriter m_xw;

		// Token: 0x04009BDF RID: 39903
		private Guid m_webid;

		// Token: 0x04009BE0 RID: 39904
		private ExportObject m_eo;
	}
}
