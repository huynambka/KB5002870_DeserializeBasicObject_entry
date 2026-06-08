using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidConfigurationException : Exception
{
	public InvalidConfigurationException()
	{
	}

	public InvalidConfigurationException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidConfig, message))
	{
	}

	public InvalidConfigurationException(string message, Exception inner)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidConfig, message), inner)
	{
	}

	public InvalidConfigurationException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
