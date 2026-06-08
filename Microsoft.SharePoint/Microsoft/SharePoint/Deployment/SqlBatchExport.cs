using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D2 RID: 6098
	internal abstract class SqlBatchExport : SqlBatchDeployment
	{
		// Token: 0x0600FD08 RID: 64776 RVA: 0x0063944D File Offset: 0x0063764D
		public SqlBatchExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, bool bComplexElement, int iBatchSize, string strRootTag, string strNameSpace)
			: base(site, bComplexElement, iBatchSize)
		{
			this.m_context = context;
			this.m_webid = webid;
			this.m_xw = xw;
			this.m_strRootTag = strRootTag;
			this.m_strNameSpace = strNameSpace;
		}

		// Token: 0x17004DAF RID: 19887
		// (get) Token: 0x0600FD09 RID: 64777 RVA: 0x00639480 File Offset: 0x00637680
		public Guid WebId
		{
			get
			{
				return this.m_webid;
			}
		}

		// Token: 0x17004DB0 RID: 19888
		// (get) Token: 0x0600FD0A RID: 64778 RVA: 0x00639488 File Offset: 0x00637688
		public string NameSpace
		{
			get
			{
				return this.m_strNameSpace;
			}
		}

		// Token: 0x0600FD0B RID: 64779 RVA: 0x00639490 File Offset: 0x00637690
		public void Run()
		{
			if (this.ShouldRun(this.m_context.Settings, this.m_context))
			{
				this.m_xw.WriteStartElement(this.m_strRootTag, this.NameSpace);
				bool flag = false;
				SqlSession sqlSession = this.m_context.ObjectManager.SqlSession;
				while (!flag)
				{
					int num = 0;
					using (SPSqlCommand spsqlCommand = this.SetupNextBatch(this.m_context))
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							if (base.IsComplexElement)
							{
								if (this.ProcessComplexElement(this.m_context, this.m_xw, sqlDataReader))
								{
									num++;
								}
							}
							else
							{
								while (sqlDataReader.Read())
								{
									this.ProcessSimpleElement(this.m_context, this.m_xw, sqlDataReader);
									num++;
								}
								sqlDataReader.Close();
							}
							if (num == 0 || num < base.BatchSize)
							{
								flag = true;
							}
						}
					}
				}
				this.m_xw.WriteEndElement();
			}
		}

		// Token: 0x0600FD0C RID: 64780 RVA: 0x006395A8 File Offset: 0x006377A8
		public virtual SPSqlCommand SetupNextBatch(ExportStreamingContext context)
		{
			return null;
		}

		// Token: 0x0600FD0D RID: 64781 RVA: 0x006395AB File Offset: 0x006377AB
		public virtual void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
		}

		// Token: 0x0600FD0E RID: 64782 RVA: 0x006395AD File Offset: 0x006377AD
		public virtual bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
		{
			return true;
		}

		// Token: 0x04009BC3 RID: 39875
		private ExportStreamingContext m_context;

		// Token: 0x04009BC4 RID: 39876
		private XmlTextWriter m_xw;

		// Token: 0x04009BC5 RID: 39877
		private Guid m_webid;

		// Token: 0x04009BC6 RID: 39878
		private string m_strRootTag;

		// Token: 0x04009BC7 RID: 39879
		private string m_strNameSpace;
	}
}
