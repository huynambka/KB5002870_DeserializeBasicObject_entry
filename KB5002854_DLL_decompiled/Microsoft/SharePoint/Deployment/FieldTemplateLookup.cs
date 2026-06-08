using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class FieldTemplateLookup : DeploymentLookupField
{
	private Guid m_fieldId;

	private XmlNode m_fieldSchema;

	internal Guid FieldId
	{
		get
		{
			return m_fieldId;
		}
		set
		{
			m_fieldId = value;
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

	internal FieldTemplateLookup(Guid webId, Guid fieldId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
		: base(webId, sourceLookupListId, fieldInternalName)
	{
		FieldId = fieldId;
		FieldSchema = fieldSchema;
	}
}
