using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialException instead", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MicrofeedException : SPException
{
	public string CorrelationID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string ErrDateTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Error
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string ExceptionMessage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedStatusCode Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MicrofeedException(SPMicrofeedStatusCode error)
	{
	}

	public MicrofeedException(SPMicrofeedStatusCode error, string errorMessage)
	{
	}

	public MicrofeedException(SPMicrofeedStatusCode error, Exception excp)
	{
	}

	public MicrofeedException(SPMicrofeedStatusCode error, string errorMessage, Exception excp)
	{
	}
}
