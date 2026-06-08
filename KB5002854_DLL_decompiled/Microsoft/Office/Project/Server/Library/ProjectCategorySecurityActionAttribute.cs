using System;

namespace Microsoft.Office.Project.Server.Library;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class ProjectCategorySecurityActionAttribute : Attribute
{
	public string TokenName { get; private set; }

	public bool IsProjectCategoryPerm { get; set; }

	public ProjectCategorySecurityActionAttribute(string tokenName)
	{
		TokenName = tokenName;
	}
}
