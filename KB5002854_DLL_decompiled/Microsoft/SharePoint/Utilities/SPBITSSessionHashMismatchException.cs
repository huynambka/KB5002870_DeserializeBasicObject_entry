using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPBITSSessionHashMismatchException : SPException
{
	public SPBITSSessionHashMismatchException()
	{
	}

	protected SPBITSSessionHashMismatchException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	[SecurityCritical]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
	}
}
