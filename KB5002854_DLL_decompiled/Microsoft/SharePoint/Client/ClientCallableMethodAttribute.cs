using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false)]
public class ClientCallableMethodAttribute : ClientCallableMemberAttribute
{
	private bool m_setExpandoFieldValue;

	private bool m_cacheReturnValue;

	private bool m_caseInsensitiveCache;

	private bool m_returnObjectIdentity;

	private bool m_returnThisObjectIdentity;

	private bool m_returnThisObjectState;

	private bool m_checkObjectVersion;

	private bool m_addReturnValueToCollection;

	private bool m_removeThisObjectFromParentCollection;

	private int m_removeParameterFromCollection = -1;

	public bool SetExpandoFieldValue
	{
		get
		{
			return m_setExpandoFieldValue;
		}
		set
		{
			m_setExpandoFieldValue = value;
		}
	}

	public bool SetExpandoFieldValueIndexer { get; set; }

	public bool CacheReturnValue
	{
		get
		{
			return m_cacheReturnValue;
		}
		set
		{
			m_cacheReturnValue = value;
		}
	}

	public bool CaseInsensitiveCache
	{
		get
		{
			return m_caseInsensitiveCache;
		}
		set
		{
			m_caseInsensitiveCache = value;
		}
	}

	public bool ReturnObjectIdentity
	{
		get
		{
			return m_returnObjectIdentity;
		}
		set
		{
			m_returnObjectIdentity = value;
		}
	}

	public bool ReturnThisObjectIdentity
	{
		get
		{
			return m_returnThisObjectIdentity;
		}
		set
		{
			m_returnThisObjectIdentity = value;
		}
	}

	public bool ReturnThisObjectState
	{
		get
		{
			return m_returnThisObjectState;
		}
		set
		{
			m_returnThisObjectState = value;
		}
	}

	public bool CheckObjectVersion
	{
		get
		{
			return m_checkObjectVersion;
		}
		set
		{
			m_checkObjectVersion = value;
		}
	}

	public bool AddReturnValueToCollection
	{
		get
		{
			return m_addReturnValueToCollection;
		}
		set
		{
			m_addReturnValueToCollection = value;
		}
	}

	public bool RemoveThisObjectFromParentCollection
	{
		get
		{
			return m_removeThisObjectFromParentCollection;
		}
		set
		{
			m_removeThisObjectFromParentCollection = value;
		}
	}

	public int RemoveParameterFromCollection
	{
		get
		{
			return m_removeParameterFromCollection;
		}
		set
		{
			m_removeParameterFromCollection = value;
		}
	}

	public string DelegateMethodName { get; set; }

	public bool ScriptReturnJsonObject { get; set; }

	public string ClientMethodEndCodeSnippet { get; set; }

	public bool WildcardPath { get; set; }

	public OperationType OperationType { get; set; }

	public bool RESTfulExtensionMethod { get; set; }

	public ResourceUsageHints ResourceUsageHints { get; set; }
}
