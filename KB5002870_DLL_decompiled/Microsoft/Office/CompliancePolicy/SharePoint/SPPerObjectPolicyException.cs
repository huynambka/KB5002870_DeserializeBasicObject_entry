using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Serializable]
public class SPPerObjectPolicyException : SPPolicyException
{
	public SPPerObjectPolicyException()
	{
	}

	public SPPerObjectPolicyException(string message)
		: base(message)
	{
	}

	public SPPerObjectPolicyException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
