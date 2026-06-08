using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class SqlBatchExport : SqlBatchDeployment
{
	private ExportStreamingContext m_context;

	private XmlTextWriter m_xw;

	private Guid m_webid;

	private string m_strRootTag;

	private string m_strNameSpace;

	public Guid WebId => m_webid;

	public string NameSpace => m_strNameSpace;

	public SqlBatchExport(ExportStreamingContext context, SPSite site, Guid webid, XmlTextWriter xw, bool bComplexElement, int iBatchSize, string strRootTag, string strNameSpace)
		: base(site, bComplexElement, iBatchSize)
	{
		m_context = context;
		m_webid = webid;
		m_xw = xw;
		m_strRootTag = strRootTag;
		m_strNameSpace = strNameSpace;
	}

	public void Run()
	{
		if (!ShouldRun(m_context.Settings, m_context))
		{
			return;
		}
		m_xw.WriteStartElement(m_strRootTag, NameSpace);
		bool flag = false;
		SqlSession sqlSession = m_context.ObjectManager.SqlSession;
		while (!flag)
		{
			int num = 0;
			using SPSqlCommand sPSqlCommand = SetupNextBatch(m_context);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			if (base.IsComplexElement)
			{
				if (ProcessComplexElement(m_context, m_xw, sqlDataReader))
				{
					num++;
				}
			}
			else
			{
				while (sqlDataReader.Read())
				{
					ProcessSimpleElement(m_context, m_xw, sqlDataReader);
					num++;
				}
				sqlDataReader.Close();
			}
			if (num == 0 || num < base.BatchSize)
			{
				flag = true;
			}
		}
		m_xw.WriteEndElement();
	}

	public virtual SPSqlCommand SetupNextBatch(ExportStreamingContext context)
	{
		return null;
	}

	public virtual void ProcessSimpleElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
	}

	public virtual bool ProcessComplexElement(ExportStreamingContext context, XmlTextWriter xw, SqlDataReader reader)
	{
		return true;
	}
}
