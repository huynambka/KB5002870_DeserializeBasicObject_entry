using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WindowsAccessControlEntry : IndividualAccessControlEntry
{
	private string cachedSddlForm;

	public string Sddl
	{
		get
		{
			if (cachedSddlForm == null)
			{
				NTAccount nTAccount = new NTAccount(base.IdentityName);
				SecurityIdentifier securityIdentifier = null;
				try
				{
					securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
				}
				catch (IdentityNotMappedException innerException)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8689), new object[1] { base.IdentityName }), innerException);
				}
				cachedSddlForm = securityIdentifier.ToString();
			}
			return cachedSddlForm;
		}
	}

	public WindowsAccessControlEntry(string identityName)
		: base(identityName)
	{
	}

	public WindowsAccessControlEntry(string identityName, BdcRights rights)
		: base(identityName, rights)
	{
	}

	public WindowsAccessControlEntry(string identityName, string displayName, BdcRights rights)
		: base(identityName, displayName, rights)
	{
	}
}
