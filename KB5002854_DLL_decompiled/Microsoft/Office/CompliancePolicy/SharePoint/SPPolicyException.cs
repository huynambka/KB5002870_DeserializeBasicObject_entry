using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Serializable]
public class SPPolicyException : SPException
{
	public SPPolicyException()
	{
	}

	public SPPolicyException(string message)
		: base(message)
	{
	}

	public SPPolicyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
