using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[DataContract]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IndividualAccessControlEntry : IAccessControlEntry
{
	[DataMember]
	private string identityName;

	[DataMember]
	private string displayName;

	[DataMember]
	private BdcRights rightsMask;

	public string IdentityName => identityName;

	public string DisplayName
	{
		get
		{
			if (displayName == null)
			{
				if (IdentityName.Equals(BdcAccessControlList.EncodedAnonymousUsers, StringComparison.Ordinal))
				{
					displayName = BdcAccessControlList.LocalizedAnonymousUsers;
				}
				else
				{
					displayName = new SPAce<BdcRightsInternal>(IdentityName, null, SPIdentifierType.UserKey, new byte[0]).DisplayName;
				}
			}
			return displayName;
		}
	}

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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (identityName == null)
		{
			throw new ArgumentNullException("identityName");
		}
		this.identityName = identityName;
		rightsMask = rights;
	}

	public IndividualAccessControlEntry(string identityName, string displayName, BdcRights rights)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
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
