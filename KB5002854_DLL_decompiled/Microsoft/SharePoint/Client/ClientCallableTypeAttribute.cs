using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
public class ClientCallableTypeAttribute : ClientCallableAttribute
{
	private bool m_valueObject;

	private string m_objectIdentityPropertyName;

	private Type m_factoryType;

	private string m_objectVersionPropertyName;

	private string m_serverTypeId;

	private Type m_collectionChildItemType;

	private string m_scriptClientNamespace;

	private string m_managedClientNamespace;

	private string m_expandoFieldsPropertyName;

	private string m_getExpandoFieldValueMethodName;

	private string m_onQueryingMethodName;

	public bool ValueObject
	{
		get
		{
			return m_valueObject;
		}
		set
		{
			m_valueObject = value;
		}
	}

	public string ObjectIdentityPropertyName
	{
		get
		{
			return m_objectIdentityPropertyName;
		}
		set
		{
			m_objectIdentityPropertyName = value;
		}
	}

	public string ObjectUrlPathPropertyName { get; set; }

	public Type FactoryType
	{
		get
		{
			return m_factoryType;
		}
		set
		{
			m_factoryType = value;
		}
	}

	public string ObjectVersionPropertyName
	{
		get
		{
			return m_objectVersionPropertyName;
		}
		set
		{
			m_objectVersionPropertyName = value;
		}
	}

	public string ServerTypeId
	{
		get
		{
			return m_serverTypeId;
		}
		set
		{
			m_serverTypeId = value;
		}
	}

	public Type CollectionChildItemType
	{
		get
		{
			return m_collectionChildItemType;
		}
		set
		{
			m_collectionChildItemType = value;
		}
	}

	public string CollectionIndexerMethodClientName { get; set; }

	public string CollectionCreateEntityMethodClientName { get; set; }

	public string PutUpdateMethodClientName { get; set; }

	public string PatchUpdateMethodClientName { get; set; }

	public string DeleteMethodClientName { get; set; }

	public string ReadStreamMethodClientName { get; set; }

	public string WriteStreamMethodClientName { get; set; }

	public string EntityKeyPropertyNames { get; set; }

	public string ETagPropertyName { get; set; }

	public string ChildItemsName { get; set; }

	public string OnChildItemEnumerated { get; set; }

	public string ScriptClientNamespace
	{
		get
		{
			return m_scriptClientNamespace;
		}
		set
		{
			m_scriptClientNamespace = value;
		}
	}

	public string ManagedClientNamespace
	{
		get
		{
			return m_managedClientNamespace;
		}
		set
		{
			m_managedClientNamespace = value;
		}
	}

	public string ServerStubNamespace { get; set; }

	public bool PublicServerStub { get; set; }

	public string ExpandoFieldsPropertyName
	{
		get
		{
			return m_expandoFieldsPropertyName;
		}
		set
		{
			m_expandoFieldsPropertyName = value;
		}
	}

	public string GetExpandoFieldValueMethodName
	{
		get
		{
			return m_getExpandoFieldValueMethodName;
		}
		set
		{
			m_getExpandoFieldValueMethodName = value;
		}
	}

	public string OnQueryingMethodName
	{
		get
		{
			return m_onQueryingMethodName;
		}
		set
		{
			m_onQueryingMethodName = value;
		}
	}

	public string OnRESTfulQueryingMethodName { get; set; }

	public string RESTfulQueryResultMethodName { get; set; }

	public string TypeAlias { get; set; }

	public string SampleUrl { get; set; }
}
