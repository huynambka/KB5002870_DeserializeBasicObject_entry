using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IndividualAccessControlEntry : IAccessControlEntry
{
	private string identityName;

	private string displayName;

	private BdcRights rightsMask;

	public string IdentityName => identityName;

	public string DisplayName => displayName;

	public BdcRights Rights => rightsMask;

	public IndividualAccessControlEntry(string identityName)
	{
		if (identityName == null)
		{
			throw new ArgumentNullException("identityName");
		}
		this.identityName = identityName;
	}

	public IndividualAccessControlEntry(string identityName, BdcRights rights)
	{
		if (identityName == null)
		{
			throw new ArgumentNullException("identityName");
		}
		this.identityName = identityName;
		rightsMask = rights;
	}

	public IndividualAccessControlEntry(string identityName, string displayName, BdcRights rights)
	{
		if (identityName == null)
		{
			throw new ArgumentNullException("identityName");
		}
		if (displayName == null)
		{
			throw new ArgumentNullException("displayName");
		}
		this.identityName = identityName;
		this.displayName = displayName;
		rightsMask = rights;
	}
}
