using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPInvalidChangeTokenException : SPException
{
	private long m_minNumber;

	public long MinimumChangeNumber => m_minNumber;

	internal SPInvalidChangeTokenException(string strMessage, int errorCode, long minNumber)
		: base(strMessage, errorCode)
	{
		m_minNumber = minNumber;
	}

	private SPInvalidChangeTokenException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
