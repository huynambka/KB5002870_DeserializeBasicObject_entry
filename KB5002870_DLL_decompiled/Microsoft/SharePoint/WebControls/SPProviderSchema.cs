using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProviderSchema
{
	private string m_DisplayName;

	private string m_ProviderName;

	private List<SPSchemaElement> m_ProviderSchema;

	private bool m_SupportsHierarchy;

	[DataMember]
	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_DisplayName = value;
		}
	}

	[DataMember]
	public string ProviderName
	{
		get
		{
			return m_ProviderName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_ProviderName = value;
		}
	}

	[DataMember]
	public SPSchemaElement[] ProviderSchema
	{
		get
		{
			return m_ProviderSchema.ToArray();
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_ProviderSchema = new List<SPSchemaElement>(value);
		}
	}

	[DataMember]
	public bool SupportsHierarchy
	{
		get
		{
			return m_SupportsHierarchy;
		}
		set
		{
			m_SupportsHierarchy = value;
		}
	}

	public SPProviderSchema()
	{
		m_ProviderName = string.Empty;
		m_ProviderSchema = new List<SPSchemaElement>();
		m_SupportsHierarchy = false;
		m_DisplayName = string.Empty;
	}

	public void AddSchemaElement(SPSchemaElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		m_ProviderSchema.Add(element);
	}
}
