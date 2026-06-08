using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlExport : SqlDeployment
{
	private ExportStreamingContext m_context;

	private string m_strTag;

	private XmlTextWriter m_xw;

	private Guid m_webid;

	private ExportObject m_eo;

	public Guid WebId => m_webid;

	public SqlExport(ExportStreamingContext context, ExportObject eo, SPSite site, Guid webid, XmlTextWriter xw, string strTag)
		: base(site)
	{
		m_context = context;
		m_webid = webid;
		m_xw = xw;
		m_strTag = strTag;
		m_eo = eo;
	}

	public override void Run()
	{
		if (!ShouldRun(m_context.Settings, m_context))
		{
			return;
		}
		SqlSession sqlSession = m_context.ObjectManager.SqlSession;
		using SPSqlCommand sPSqlCommand = SetupSqlQuery(m_context, m_eo);
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
		if (sqlDataReader.Read())
		{
			m_xw.WriteStartElement(m_strTag, "urn:deployment-manifest-schema");
			ProcessElement(m_context, m_xw, sqlDataReader);
			m_xw.WriteEndElement();
		}
		sqlDataReader.Close();
	}

	public virtual SPSqlCommand SetupSqlQuery(ExportStreamingContext context, ExportObject eo)
	{
		return null;
	}

	public virtual void ProcessElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
	}
}
