using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlBatchImport : SqlBatchDeployment
{
	private ImportStreamingContext m_context;

	private XmlReader m_xr;

	private SPWeb m_web;

	private string m_strCollection;

	protected string m_strElement;

	public SPWeb Web
	{
		get
		{
			return m_web;
		}
		internal set
		{
			m_web = value;
		}
	}

	public SqlBatchImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, bool bComplexElement, int iBatchSize, string strCollection, string strElement)
		: base(site, bComplexElement, iBatchSize)
	{
		m_context = context;
		m_web = web;
		m_xr = xr;
		m_strCollection = strCollection;
		m_strElement = strElement;
	}

	public void Run()
	{
		if (m_xr.IsEmptyElement)
		{
			m_xr.Read();
		}
		else if (m_xr.Name == m_strCollection)
		{
			if (ShouldRun(m_context.Settings, m_context))
			{
				SqlSession sqlSession = base.Site.SqlSession;
				using (SqlCommand sqlCommand = new SqlCommand(""))
				{
					int num = 0;
					if (!m_xr.IsEmptyElement)
					{
						ProcessAttributes(m_context, m_xr);
						m_xr.Read();
						while (m_xr.Name == m_strElement)
						{
							if (base.IsComplexElement)
							{
								ProcessComplexElement(m_context, m_xr, sqlSession);
							}
							else
							{
								ProcessSimpleElement(m_context, m_xr, sqlSession, sqlCommand, num);
								if (num == base.BatchSize && sqlCommand.CommandText.Length > 0)
								{
									sqlSession.ExecuteNonQuery(sqlCommand);
									sqlCommand.CommandText = string.Empty;
									num = 0;
								}
								num++;
							}
							m_xr.Read();
						}
						if (num > 0 && sqlCommand.CommandText.Length > 0)
						{
							sqlSession.ExecuteNonQuery(sqlCommand);
						}
					}
				}
				m_xr.Read();
			}
			else
			{
				m_xr.Skip();
			}
		}
		else
		{
			m_xr.Read();
		}
	}

	public virtual void ProcessAttributes(ImportStreamingContext context, XmlReader xr)
	{
	}

	public virtual void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
	{
	}

	public virtual void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
	}
}
