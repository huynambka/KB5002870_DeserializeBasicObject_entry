using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TargetApplicationClaims
{
	private IList<SecureStoreServiceClaim> administratorClaims;

	private IList<SecureStoreServiceClaim> groupClaims;

	private IList<SecureStoreServiceClaim> ticketRedeemerClaims;

	public IList<SecureStoreServiceClaim> AdministratorClaims
	{
		get
		{
			if (administratorClaims == null)
			{
				administratorClaims = new List<SecureStoreServiceClaim>();
			}
			return administratorClaims;
		}
		set
		{
			administratorClaims = GetUniqueList(value);
		}
	}

	public IList<SecureStoreServiceClaim> GroupClaims
	{
		get
		{
			if (groupClaims == null)
			{
				groupClaims = new List<SecureStoreServiceClaim>();
			}
			return groupClaims;
		}
		set
		{
			groupClaims = GetUniqueList(value);
		}
	}

	public IList<SecureStoreServiceClaim> TicketRedeemerClaims
	{
		get
		{
			if (ticketRedeemerClaims == null)
			{
				ticketRedeemerClaims = new List<SecureStoreServiceClaim>();
			}
			return ticketRedeemerClaims;
		}
		set
		{
			ticketRedeemerClaims = GetUniqueList(value);
		}
	}

	public TargetApplicationClaims(IList<SecureStoreServiceClaim> administratorClaims, IList<SecureStoreServiceClaim> groupClaims, IList<SecureStoreServiceClaim> ticketRedeemerClaims)
	{
		this.administratorClaims = GetUniqueList(administratorClaims);
		this.groupClaims = GetUniqueList(groupClaims);
		this.ticketRedeemerClaims = GetUniqueList(ticketRedeemerClaims);
	}

	private IList<SecureStoreServiceClaim> GetUniqueList(IEnumerable<SecureStoreServiceClaim> claims)
	{
		if (claims == null)
		{
			return null;
		}
		IEnumerable<SecureStoreServiceClaim> collection = claims.Distinct(new SecureStoreServiceClaimEqualityComparer());
		return new List<SecureStoreServiceClaim>(collection);
	}
}
