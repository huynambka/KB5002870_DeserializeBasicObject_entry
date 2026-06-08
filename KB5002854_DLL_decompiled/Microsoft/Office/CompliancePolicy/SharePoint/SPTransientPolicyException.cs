using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Serializable]
public class SPTransientPolicyException : SPPolicyException
{
	public SPTransientPolicyException()
	{
	}

	public SPTransientPolicyException(string message)
		: base(message)
	{
	}

	public SPTransientPolicyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
