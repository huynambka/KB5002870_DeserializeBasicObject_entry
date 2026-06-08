using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
public class ActiveDirectoryGroup
{
	public Guid Guid { get; set; }

	public string DisplayName { get; set; }

	public string EncodedClaim { get; set; }

	public string DistinguishedName { get; set; }
}
