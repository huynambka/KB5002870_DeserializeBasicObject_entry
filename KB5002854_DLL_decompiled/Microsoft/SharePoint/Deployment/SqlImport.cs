using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlImport : SqlDeployment
{
	private ImportStreamingContext m_context;

	private XmlReader m_xr;

	private SPWeb m_web;

	private string m_strTag;

	public SPWeb Web => m_web;

	public SqlImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, string strTag)
		: base(site)
	{
		m_context = context;
		m_web = web;
		m_xr = xr;
		m_strTag = strTag;
	}

	public override void Run()
	{
		if (m_xr.Name == m_strTag)
		{
			if (ShouldRun(m_context.Settings, m_context))
			{
				SqlSession sqlSession = base.Site.SqlSession;
				ProcessElement(m_context, m_xr, sqlSession);
				_ = m_xr.IsEmptyElement;
				m_xr.Read();
			}
			else
			{
				m_xr.ReadToNextSibling(m_strTag);
			}
		}
		else
		{
			m_xr.Read();
		}
	}

	public virtual void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
	}
}
