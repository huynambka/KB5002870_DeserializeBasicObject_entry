using System;

namespace Microsoft.Office.Access.Server;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class ResourceIdAttribute : Attribute
{
	private StringManager.StringId m_resourceId;

	internal StringManager.StringId ResourceId => m_resourceId;

	internal ResourceIdAttribute(StringManager.StringId resourceId)
	{
		m_resourceId = resourceId;
	}

	internal string GetString()
	{
		return StringManager.GetString(ResourceId, StringManager.EncodingType.NoEncoding);
	}
}
