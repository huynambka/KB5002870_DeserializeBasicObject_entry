using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClaimProviderContext
{
	private bool m_isFullyAugmentedToken;

	[Obsolete("Please use IsFullyAugmentedToken instead.")]
	public bool IsFullWindowsToken
	{
		get
		{
			return m_isFullyAugmentedToken;
		}
		internal set
		{
			m_isFullyAugmentedToken = value;
		}
	}

	public bool IsFullyAugmentedToken
	{
		get
		{
			return m_isFullyAugmentedToken;
		}
		internal set
		{
			m_isFullyAugmentedToken = value;
		}
	}

	internal SPClaimProviderContext()
	{
	}
}
