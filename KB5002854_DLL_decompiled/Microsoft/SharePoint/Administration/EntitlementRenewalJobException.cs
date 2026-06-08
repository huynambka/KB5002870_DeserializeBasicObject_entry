using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[Serializable]
internal class EntitlementRenewalJobException : SPException
{
	internal EntitlementRenewalJobException(string strMessage)
		: base(strMessage)
	{
	}

	internal EntitlementRenewalJobException(string strMessage, int errorCode)
		: base(strMessage, errorCode)
	{
	}

	protected EntitlementRenewalJobException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
