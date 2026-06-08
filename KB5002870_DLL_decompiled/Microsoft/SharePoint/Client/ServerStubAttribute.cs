using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ServerStubAttribute : Attribute
{
	private Type m_targetType;

	private string m_targetTypeId;

	public Type TargetType => m_targetType;

	public string TargetTypeId
	{
		get
		{
			return m_targetTypeId;
		}
		set
		{
			m_targetTypeId = value;
		}
	}

	public ServerStubAttribute(Type targetType)
	{
		m_targetType = targetType;
	}
}
