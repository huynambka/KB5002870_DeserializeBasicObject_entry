using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D5 RID: 6101
	internal abstract class SqlBatchImport : SqlBatchDeployment
	{
		// Token: 0x0600FD13 RID: 64787 RVA: 0x006398CB File Offset: 0x00637ACB
		public SqlBatchImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, bool bComplexElement, int iBatchSize, string strCollection, string strElement)
			: base(site, bComplexElement, iBatchSize)
		{
			this.m_context = context;
			this.m_web = web;
			this.m_xr = xr;
			this.m_strCollection = strCollection;
			this.m_strElement = strElement;
		}

		// Token: 0x17004DB1 RID: 19889
		// (get) Token: 0x0600FD14 RID: 64788 RVA: 0x006398FE File Offset: 0x00637AFE
		// (set) Token: 0x0600FD15 RID: 64789 RVA: 0x00639906 File Offset: 0x00637B06
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			internal set
			{
				this.m_web = value;
			}
		}

		// Token: 0x0600FD16 RID: 64790 RVA: 0x00639910 File Offset: 0x00637B10
		public void Run()
		{
			if (this.m_xr.IsEmptyElement)
			{
				this.m_xr.Read();
				return;
			}
			if (!(this.m_xr.Name == this.m_strCollection))
			{
				this.m_xr.Read();
				return;
			}
			if (this.ShouldRun(this.m_context.Settings, this.m_context))
			{
				SqlSession sqlSession = base.Site.SqlSession;
				using (SqlCommand sqlCommand = new SqlCommand(""))
				{
					int num = 0;
					if (!this.m_xr.IsEmptyElement)
					{
						this.ProcessAttributes(this.m_context, this.m_xr);
						this.m_xr.Read();
						while (this.m_xr.Name == this.m_strElement)
						{
							if (base.IsComplexElement)
							{
								this.ProcessComplexElement(this.m_context, this.m_xr, sqlSession);
							}
							else
							{
								this.ProcessSimpleElement(this.m_context, this.m_xr, sqlSession, sqlCommand, num);
								if (num == base.BatchSize && sqlCommand.CommandText.Length > 0)
								{
									sqlSession.ExecuteNonQuery(sqlCommand);
									sqlCommand.CommandText = string.Empty;
									num = 0;
								}
								num++;
							}
							this.m_xr.Read();
						}
						if (num > 0 && sqlCommand.CommandText.Length > 0)
						{
							sqlSession.ExecuteNonQuery(sqlCommand);
						}
					}
				}
				this.m_xr.Read();
				return;
			}
			this.m_xr.Skip();
		}

		// Token: 0x0600FD17 RID: 64791 RVA: 0x00639A9C File Offset: 0x00637C9C
		public virtual void ProcessAttributes(ImportStreamingContext context, XmlReader xr)
		{
		}

		// Token: 0x0600FD18 RID: 64792 RVA: 0x00639A9E File Offset: 0x00637C9E
		public virtual void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
		{
		}

		// Token: 0x0600FD19 RID: 64793 RVA: 0x00639AA0 File Offset: 0x00637CA0
		public virtual void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
		}

		// Token: 0x04009BD6 RID: 39894
		private ImportStreamingContext m_context;

		// Token: 0x04009BD7 RID: 39895
		private XmlReader m_xr;

		// Token: 0x04009BD8 RID: 39896
		private SPWeb m_web;

		// Token: 0x04009BD9 RID: 39897
		private string m_strCollection;

		// Token: 0x04009BDA RID: 39898
		protected string m_strElement;
	}
}
