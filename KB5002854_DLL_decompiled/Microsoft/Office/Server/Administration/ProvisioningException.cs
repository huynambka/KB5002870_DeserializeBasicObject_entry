using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class ProvisioningException : Exception, ISerializable
{
	private string m_DetailedMessage;

	public string DetailedMessage => m_DetailedMessage;

	internal ProvisioningException()
	{
	}

	internal ProvisioningException(string message)
		: base(message)
	{
	}

	internal ProvisioningException(string message, string detailedMessage)
		: base(message)
	{
		m_DetailedMessage = detailedMessage;
	}

	internal ProvisioningException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private ProvisioningException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_DetailedMessage = (string)info.GetValue("detailedMessage", typeof(string));
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("detailedMessage", m_DetailedMessage);
		base.GetObjectData(info, context);
	}

	public override string ToString()
	{
		if (m_DetailedMessage == null)
		{
			return base.ToString();
		}
		return m_DetailedMessage;
	}
}
