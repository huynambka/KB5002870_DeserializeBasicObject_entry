using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPIdentityProofToken : SecurityToken
{
	private SecurityToken m_IdentityToken;

	private SecurityToken m_ProofToken;

	private string m_Id;

	private DateTime m_ValidFrom;

	private DateTime m_ValidTo;

	public override string Id => m_Id;

	internal SecurityToken IdentityToken => m_IdentityToken;

	internal SecurityToken ProofToken => m_ProofToken;

	public override ReadOnlyCollection<SecurityKey> SecurityKeys => new ReadOnlyCollection<SecurityKey>(new List<SecurityKey>());

	public override DateTime ValidFrom => m_ValidFrom;

	public override DateTime ValidTo => m_ValidTo;

	internal SPIdentityProofToken(SecurityToken identityToken, SecurityToken proofToken)
	{
		m_IdentityToken = identityToken;
		m_ProofToken = proofToken;
		m_Id = identityToken.Id;
		m_ValidFrom = Minimum(identityToken.ValidFrom, proofToken.ValidFrom);
		m_ValidTo = Minimum(identityToken.ValidTo, proofToken.ValidTo);
	}

	private DateTime Minimum(DateTime dateTime1, DateTime dateTime2)
	{
		if (dateTime1 < dateTime2)
		{
			return dateTime1;
		}
		return dateTime2;
	}
}
