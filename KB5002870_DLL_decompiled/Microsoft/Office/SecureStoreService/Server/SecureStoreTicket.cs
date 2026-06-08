using System;
using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
internal class SecureStoreTicket
{
	private IList<SecureStoreServiceClaim> claims;

	private SecureStoreServiceClaim identityClaim;

	private Guid? partitionId;

	private byte[] ticket;

	public IList<SecureStoreServiceClaim> Claims => claims;

	public SecureStoreServiceClaim IdentityClaim => identityClaim;

	public Guid? PartitionId => partitionId;

	public byte[] Ticket => ticket;

	public SecureStoreTicket(SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> claims, byte[] ticket, Guid? partitionId)
	{
		if (identityClaim == null)
		{
			throw new ArgumentNullException("identityClaim");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		if (ticket == null)
		{
			throw new ArgumentNullException("ticket");
		}
		this.identityClaim = identityClaim;
		this.claims = claims;
		this.ticket = ticket;
		this.partitionId = partitionId;
	}
}
