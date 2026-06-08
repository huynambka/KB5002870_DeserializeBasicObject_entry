using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPBITSSessionInProgressException : SPException
{
	public SPBITSSessionInProgressException()
		: base(SPResource.GetString("SPBITSSessionInProgressExceptionMessage"), -2130575142)
	{
	}

	protected SPBITSSessionInProgressException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	[SecurityCritical]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
	}
}
