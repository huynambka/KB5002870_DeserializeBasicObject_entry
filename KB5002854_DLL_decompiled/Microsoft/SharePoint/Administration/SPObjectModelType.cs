using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPObjectModelType : SPAutoSerializingObject
{
	[Persisted]
	private string m_typeFullName;

	[Persisted]
	private List<string> m_methods;

	[Persisted]
	private List<string> m_getProperties;

	[Persisted]
	private List<string> m_setProperties;

	private ReadOnlyCollection<string> m_methodsWrapper;

	private ReadOnlyCollection<string> m_getPropertiesWrapper;

	private ReadOnlyCollection<string> m_setPropertiesWrapper;

	public string FullName
	{
		get
		{
			return m_typeFullName;
		}
		internal set
		{
			m_typeFullName = value;
		}
	}

	internal List<string> Methods
	{
		get
		{
			List<string> list = m_methods;
			if (list == null)
			{
				list = (m_methods = new List<string>());
			}
			return list;
		}
	}

	internal List<string> GetProperties
	{
		get
		{
			List<string> list = m_getProperties;
			if (list == null)
			{
				list = (m_getProperties = new List<string>());
			}
			return list;
		}
	}

	internal List<string> SetProperties
	{
		get
		{
			List<string> list = m_setProperties;
			if (list == null)
			{
				list = (m_setProperties = new List<string>());
			}
			return list;
		}
	}

	public ReadOnlyCollection<string> MethodNames
	{
		get
		{
			ReadOnlyCollection<string> readOnlyCollection = m_methodsWrapper;
			if (readOnlyCollection == null)
			{
				List<string> methods = Methods;
				readOnlyCollection = (m_methodsWrapper = new ReadOnlyCollection<string>(methods));
			}
			return readOnlyCollection;
		}
	}

	public ReadOnlyCollection<string> GetPropertyNames
	{
		get
		{
			ReadOnlyCollection<string> readOnlyCollection = m_getPropertiesWrapper;
			if (readOnlyCollection == null)
			{
				List<string> getProperties = GetProperties;
				readOnlyCollection = (m_getPropertiesWrapper = new ReadOnlyCollection<string>(getProperties));
			}
			return readOnlyCollection;
		}
	}

	public ReadOnlyCollection<string> SetPropertyNames
	{
		get
		{
			ReadOnlyCollection<string> readOnlyCollection = m_setPropertiesWrapper;
			if (readOnlyCollection == null)
			{
				List<string> setProperties = SetProperties;
				readOnlyCollection = (m_setPropertiesWrapper = new ReadOnlyCollection<string>(setProperties));
			}
			return readOnlyCollection;
		}
	}
}
