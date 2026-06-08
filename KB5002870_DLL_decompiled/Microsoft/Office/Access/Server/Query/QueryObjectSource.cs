using System;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectSource : QueryObjectElement
{
	private string m_name;

	private string m_alias;

	private QueryObjectSourceType m_type;

	private Guid m_id;

	internal string Name => m_name;

	internal string Alias
	{
		get
		{
			if (string.IsNullOrEmpty(m_alias))
			{
				return m_name;
			}
			return m_alias;
		}
	}

	internal QueryObjectSourceType Type => m_type;

	internal Guid ID => m_id;

	internal QueryObjectSource(IObjectMetaData metaData, string alias)
	{
		if (metaData == null)
		{
			throw new ArgumentNullException("metaData");
		}
		m_name = metaData.Name;
		if (metaData.ObjectType == AccessServerObjectType.Entity)
		{
			m_id = metaData.ObjectGuid;
		}
		m_alias = alias;
		switch (metaData.ObjectType)
		{
		case AccessServerObjectType.Entity:
			m_type = QueryObjectSourceType.Entity;
			break;
		case AccessServerObjectType.Query:
			m_type = QueryObjectSourceType.Query;
			break;
		default:
			throw new ArgumentException("metaData object type is not Entity or Query.");
		}
	}
}
