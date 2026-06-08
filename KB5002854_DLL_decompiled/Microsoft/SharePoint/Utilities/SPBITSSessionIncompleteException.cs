using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPBITSSessionIncompleteException : SPException
{
	public SPBITSSessionIncompleteException()
		: base(SPResource.GetString("SPBITSSessionIncompleteExceptionMessage"), -2130575135)
	{
	}

	protected SPBITSSessionIncompleteException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	[SecurityCritical]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
	}
}
