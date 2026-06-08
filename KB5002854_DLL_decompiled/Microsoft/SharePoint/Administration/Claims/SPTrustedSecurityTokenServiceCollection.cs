using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("845BCE9B-6940-464B-A65C-EC65C508F5A8")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedSecurityTokenServiceCollection : SPTrustedProviderCollection<SPTrustedSecurityTokenService>
{
	internal SPTrustedSecurityTokenServiceCollection(SPSecurityTokenServiceManager parent)
		: base(parent)
	{
	}

	internal SPTrustedSecurityTokenService GetProviderByNameId(string nameId)
	{
		if (nameId == null)
		{
			throw new ArgumentNullException("nameId");
		}
		SPTrustedSecurityTokenService result = null;
		using (IEnumerator<SPTrustedSecurityTokenService> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPTrustedSecurityTokenService current = enumerator.Current;
				if (current.IsSelfIssuer && SPTrustedNameIdComparer.Matches(current.NameId, nameId))
				{
					result = current;
					break;
				}
			}
		}
		return result;
	}

	public override SPTrustedSecurityTokenService Add(SPTrustedSecurityTokenService newObj)
	{
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPLoginProviderBase loginProviderByName = localOrThrow.GetLoginProviderByName(newObj.Name);
		if (null != loginProviderByName)
		{
			throw new ArgumentException(null, "newObj");
		}
		return base.Add(newObj);
	}
}
