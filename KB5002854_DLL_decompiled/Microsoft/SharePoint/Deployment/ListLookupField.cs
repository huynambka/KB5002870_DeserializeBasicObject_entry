using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ListLookupField : DeploymentLookupField
{
	private Guid m_listId;

	private XmlNode m_fieldSchema;

	internal Guid ListId
	{
		get
		{
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	internal XmlNode FieldSchema
	{
		get
		{
			return m_fieldSchema;
		}
		set
		{
			m_fieldSchema = value;
		}
	}

	internal ListLookupField(Guid webId, Guid listId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
		: base(webId, sourceLookupListId, fieldInternalName)
	{
		ListId = listId;
		FieldSchema = fieldSchema;
	}
}
