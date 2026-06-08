using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.SiteProvisioning;

[Serializable]
internal class SiteProvisioningException : Exception
{
	internal Microsoft.Office.Server.SiteProvisioning.SiteProvisioningExceptionType ExceptionType;

	internal bool IsRetryable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SiteProvisioningException(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningExceptionType exceptionType = Microsoft.Office.Server.SiteProvisioning.SiteProvisioningExceptionType.Unknown, Exception innerException = null, string message = null, bool isRetryable = true)
	{
	}

	protected SiteProvisioningException(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
