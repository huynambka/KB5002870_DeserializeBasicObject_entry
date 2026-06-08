using System;

namespace Microsoft.Office.Project.Server.Library;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class ResourceCategorySecurityActionAttribute : Attribute
{
	public string TokenName { get; private set; }

	public ResourceCategorySecurityActionAttribute(string tokenName)
	{
		TokenName = tokenName;
	}
}
