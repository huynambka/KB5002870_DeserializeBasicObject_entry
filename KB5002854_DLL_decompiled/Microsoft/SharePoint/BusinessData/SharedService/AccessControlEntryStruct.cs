using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AccessControlEntryStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessControlEntryStruct
{
	[DataMember]
	private string principalName;

	[DataMember]
	private string principalDisplayName;

	[DataMember]
	private byte[] principalBinaryForm;

	[DataMember]
	private ulong rights;

	public string PrincipalName
	{
		get
		{
			return principalName;
		}
		set
		{
			principalName = value;
		}
	}

	public string PrincipalDisplayName
	{
		get
		{
			return principalDisplayName;
		}
		set
		{
			principalDisplayName = value;
		}
	}

	public byte[] PrincipalBinaryForm
	{
		get
		{
			return principalBinaryForm;
		}
		set
		{
			principalBinaryForm = value;
		}
	}

	public ulong Rights
	{
		get
		{
			return rights;
		}
		set
		{
			rights = value;
		}
	}

	public AccessControlEntryStruct(string principalName, string principalDisplayName, byte[] principalBinaryForm, ulong rights)
	{
		if (principalName == null)
		{
			throw new ArgumentNullException("principalName");
		}
		PrincipalName = principalName;
		PrincipalDisplayName = principalDisplayName;
		PrincipalBinaryForm = principalBinaryForm;
		Rights = rights;
	}
}
