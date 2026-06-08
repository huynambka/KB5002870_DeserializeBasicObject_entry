using System;
using System.Xml;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryManager : ISchemaProvider
{
	private ISchemaProvider m_schema;

	private IMSysAso m_msysAso;

	public QueryManager(SPWeb web, IMSysAso msysAso)
	{
		ULS.ShipAssertTag(1870230387u, ULSCat.msoulscat_ACCSRV14_Query, null != web, "QueryManager.QueryManager: WEB argument should be valid.");
		if (msysAso == null)
		{
			m_msysAso = new MSysAso(web);
		}
		else
		{
			m_msysAso = msysAso;
		}
		m_schema = new QuerySchema(web, m_msysAso);
	}

	internal QueryManager(ISchemaProvider schema, IMSysAso msysAso)
	{
		m_schema = schema;
		m_msysAso = msysAso;
	}

	public IObjectMetaData GetMetaData(string objectName, AccessServerObjectType objectType)
	{
		return m_schema.GetMetaData(objectName, objectType);
	}

	internal static void TestSchema(IObjectMetaData metaData, ExecutionPlan executionPlan)
	{
		QueryUtilities.FillInSchema(metaData, executionPlan);
	}

	internal static UniqueList<Dependency> GenerateQueryAxlDependencies(XmlReader xmlReader)
	{
		UniqueList<Dependency> uniqueList = null;
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		uniqueList = new UniqueList<Dependency>();
		while (xmlReader.Read())
		{
			if (xmlReader.IsStartElement() && !string.IsNullOrEmpty(xmlReader.LocalName) && string.Equals(xmlReader.LocalName, "Reference", StringComparison.Ordinal) && (string.IsNullOrEmpty(xmlReader.Prefix) || string.Equals(xmlReader.NamespaceURI, "http://schemas.microsoft.com/office/accessservices/2009/11/application", StringComparison.Ordinal)))
			{
				string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
				if (string.IsNullOrEmpty(axlAttribute))
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceSourceName);
				}
				Dependency dependency = new Dependency(axlAttribute, AccessServerObjectType.Query);
				if (!uniqueList.Contains(dependency))
				{
					uniqueList.Add(dependency);
				}
			}
		}
		return uniqueList;
	}

	internal void CompileItem(IMSysAsoItem item)
	{
		CompileItem(item, updateStorage: true);
	}

	internal void CompileItem(IMSysAsoItem item, bool updateStorage)
	{
		QueryStorage.CreateStoredExecutionPlan(m_schema, item.ServerObject, m_msysAso, item, updateStorage);
	}
}
