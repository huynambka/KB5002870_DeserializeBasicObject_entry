using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExperimentalFeatureException : SPException
{
	public SPExperimentalFeatureException(string strMessage)
		: base(strMessage)
	{
	}

	public SPExperimentalFeatureException()
		: this(SPResource.GetString("SPExperimentalFeatureExceptionMessage"))
	{
	}

	public SPExperimentalFeatureException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private SPExperimentalFeatureException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
