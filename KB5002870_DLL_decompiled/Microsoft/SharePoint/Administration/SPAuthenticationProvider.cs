using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAuthenticationProvider : SPAutoSerializingObject
{
	internal abstract class SPAuthenticationProviderCheck : IEqualityComparer<SPAuthenticationProvider>
	{
		public virtual bool Equals(SPAuthenticationProvider x, SPAuthenticationProvider y)
		{
			if (x == null || y == null)
			{
				if (y == x)
				{
					return true;
				}
				return false;
			}
			if (y == x)
			{
				return true;
			}
			return false;
		}

		public int GetHashCode(SPAuthenticationProvider provider)
		{
			return provider.GetHashCode();
		}
	}

	internal abstract string Name { get; }

	internal abstract object MarshalForAdminService { get; }

	internal abstract IEqualityComparer<SPAuthenticationProvider> EqualityComparer { get; }

	public abstract string DisplayName { get; }

	public abstract string ClaimProviderName { get; set; }

	public abstract Uri AuthenticationRedirectionUrl { get; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal SPAuthenticationProvider()
	{
	}
}
