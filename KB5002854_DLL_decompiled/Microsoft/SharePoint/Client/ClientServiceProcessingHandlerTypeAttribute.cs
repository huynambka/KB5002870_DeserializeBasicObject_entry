using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class ClientServiceProcessingHandlerTypeAttribute : Attribute
{
	private Type m_processingHandlerType;

	public Type ProcessingHandlerType => m_processingHandlerType;

	public ClientServiceProcessingHandlerTypeAttribute(Type processingHandlerType)
	{
		m_processingHandlerType = processingHandlerType;
	}
}
