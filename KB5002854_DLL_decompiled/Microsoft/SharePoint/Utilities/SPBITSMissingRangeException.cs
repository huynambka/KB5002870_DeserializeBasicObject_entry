using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPBITSMissingRangeException : SPException
{
	public long LastValidByte { get; private set; }

	public SPBITSMissingRangeException(long lastValidByte)
	{
		LastValidByte = lastValidByte;
	}

	protected SPBITSMissingRangeException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	[SecurityCritical]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
	}
}
