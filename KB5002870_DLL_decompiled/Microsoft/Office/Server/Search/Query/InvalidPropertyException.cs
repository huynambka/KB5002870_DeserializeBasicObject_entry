using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidPropertyException : SearchQueryException, ISerializable
{
	private string m_strProperty;

	public string Property => m_strProperty;

	internal InvalidPropertyException(string strProperty)
		: this(strProperty, StringResourceManager.GetString(LocStringId.SearchResults_InvalidPropertyExceptionMsg_Error))
	{
	}

	internal InvalidPropertyException(string strProperty, Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_InvalidPropertyExceptionMsg_Error), innerEx)
	{
		m_strProperty = strProperty;
	}

	internal InvalidPropertyException(string strProperty, string strMessage)
		: base(strMessage)
	{
		m_strProperty = strProperty;
	}

	internal InvalidPropertyException(string strProperty, string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
		m_strProperty = strProperty;
	}

	private InvalidPropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_strProperty = (string)info.GetValue("property", typeof(string));
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("property", m_strProperty);
		base.GetObjectData(info, context);
	}

	public override string ToString()
	{
		if (m_strProperty == null)
		{
			return base.ToString();
		}
		return m_strProperty;
	}
}
