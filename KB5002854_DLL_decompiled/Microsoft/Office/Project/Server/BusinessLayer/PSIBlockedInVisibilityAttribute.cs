using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PSIBlockedInVisibilityAttribute : Attribute
{
	public string ProjUIDReference { get; private set; }

	public PSIBlockedInVisibilityAttribute(string projUIDReference)
	{
		ProjUIDReference = projUIDReference;
	}
}
