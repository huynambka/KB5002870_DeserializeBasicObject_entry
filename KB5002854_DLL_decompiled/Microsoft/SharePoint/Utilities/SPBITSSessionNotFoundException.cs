using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities;

[Serializable]
internal class SPBITSSessionNotFoundException : SPException
{
	public SPBITSSessionNotFoundException()
	{
	}

	protected SPBITSSessionNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	[SecurityCritical]
	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
	}
}
