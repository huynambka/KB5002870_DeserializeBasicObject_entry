using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("965D7B51-B026-48A2-8297-B3B4531FC87B")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPAzureBlobRuntimeConfigLocatorEx1 : SPAzureBlobRuntimeConfigLocatorBase
{
	[Persisted]
	public bool UpdateContentPoolsWithDelay;

	public SPAzureBlobRuntimeConfigLocatorEx1()
		: base(GetPersistedObjectName(), SPFarm.Local)
	{
	}

	protected override bool UpdateConfigNow()
	{
		return true;
	}

	protected override string GetLocatorRegValueName()
	{
		return "AzureBlobRuntimeConfigLocatorEx";
	}

	internal static string GetPersistedObjectName()
	{
		return "AzureBlobRuntimeConfigLocatorEx1";
	}
}
