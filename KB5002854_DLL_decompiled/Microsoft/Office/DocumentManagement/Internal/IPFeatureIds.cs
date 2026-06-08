using System;

namespace Microsoft.Office.DocumentManagement.Internal;

internal class IPFeatureIds
{
	public static readonly Guid SiteLevelPolicy = new Guid("E2A233FB-641D-44FB-8995-AD65F3228E73");

	public static readonly Guid SiteLevelPolicyAdmin = new Guid("4E850F78-2E31-422A-AB8B-7E0F6FBD48C1");

	public static readonly Guid UnifiedCompliancePolicy = new Guid("EFEBF929-4E27-4454-ADA8-2DAB082012ED");

	protected IPFeatureIds()
	{
	}
}
