using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyFeatureNotEnabledException : Exception
{
	public PolicyFeatureNotEnabledException()
	{
	}

	public PolicyFeatureNotEnabledException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionPolicyFeatureNA, message))
	{
	}

	public PolicyFeatureNotEnabledException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
