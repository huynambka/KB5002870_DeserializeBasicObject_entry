using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Serializable]
public class SPPermanentPolicyException : SPPolicyException
{
	public SPPermanentPolicyException()
	{
	}

	public SPPermanentPolicyException(string message)
		: base(message)
	{
	}

	public SPPermanentPolicyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
