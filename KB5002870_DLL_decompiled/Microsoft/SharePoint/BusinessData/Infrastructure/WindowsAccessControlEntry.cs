using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WindowsAccessControlEntry : IndividualAccessControlEntry
{
	private string cachedSddlForm;

	private SecurityIdentifier sid;

	public SecurityIdentifier Sid
	{
		get
		{
			if (sid == null)
			{
				Initialize();
			}
			return sid;
		}
	}

	public string Sddl
	{
		get
		{
			if (cachedSddlForm == null)
			{
				Initialize();
			}
			return cachedSddlForm;
		}
	}

	public byte[] RawSid
	{
		get
		{
			byte[] array = new byte[Sid.BinaryLength];
			Sid.GetBinaryForm(array, 0);
			return array;
		}
	}

	public WindowsAccessControlEntry(string identityName)
		: base(InterceptWellKnownNames(identityName))
	{
	}

	public WindowsAccessControlEntry(string identityName, BdcRights rights)
		: base(InterceptWellKnownNames(identityName), rights)
	{
	}//IL_0007: Unknown result type (might be due to invalid IL or missing references)


	public WindowsAccessControlEntry(string identityName, string displayName, BdcRights rights)
		: base(InterceptWellKnownNames(identityName), displayName, rights)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	private static string InterceptWellKnownNames(string name)
	{
		if (name.Equals(BdcAccessControlList.DecodedNtAuthUsers, StringComparison.OrdinalIgnoreCase))
		{
			return BdcAccessControlList.LocalizedNtAuthUsers;
		}
		if (name.Equals("NT Authority\\Anonymous Logon", StringComparison.OrdinalIgnoreCase))
		{
			return BdcAccessControlList.LocalizedAnonymousUsers;
		}
		return name;
	}

	private void Initialize()
	{
		NTAccount nTAccount = new NTAccount(base.IdentityName);
		try
		{
			sid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		}
		catch (IdentityNotMappedException innerException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_IndividualAccessControlEntry_BadAce"), new object[1] { base.IdentityName }), innerException);
		}
		cachedSddlForm = sid.ToString();
	}
}
