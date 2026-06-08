using System;

namespace Microsoft.SharePoint;

internal class ProjectPolicyInfo : IComparable<ProjectPolicyInfo>
{
	private string name;

	private string description;

	private SPContentTypeId contentTypeId;

	public string Name => name;

	public string Description => description;

	public SPContentTypeId ContentTypeId => contentTypeId;

	internal ProjectPolicyInfo(string policyName, string policyDescription, SPContentTypeId policyId)
	{
		name = policyName;
		description = policyDescription;
		contentTypeId = policyId;
	}

	public int CompareTo(ProjectPolicyInfo other)
	{
		if (other == null)
		{
			return 1;
		}
		return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
	}
}
