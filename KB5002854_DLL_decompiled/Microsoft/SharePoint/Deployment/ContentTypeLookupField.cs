using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ContentTypeLookupField : DeploymentLookupField
{
	private Guid m_listId;

	private XmlNode m_fieldSchema;

	private SPContentTypeId m_contentTypeId;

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

	internal SPContentTypeId ContentTypeId
	{
		get
		{
			return m_contentTypeId;
		}
		set
		{
			m_contentTypeId = value;
		}
	}

	internal ContentTypeLookupField(Guid webId, Guid listId, SPContentTypeId contentTypeId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
		: base(webId, sourceLookupListId, fieldInternalName)
	{
		ListId = listId;
		FieldSchema = fieldSchema;
		ContentTypeId = contentTypeId;
	}

	internal ContentTypeLookupField(Guid webId, Guid listId, SPContentTypeId contentTypeId)
		: base(webId, listId, contentTypeId.ToString())
	{
		ListId = listId;
		ContentTypeId = contentTypeId;
	}
}
