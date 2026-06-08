using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client.Social;

namespace Microsoft.Office.Server.Social;

[Serializable]
public class SPSocialException : SPException
{
	public int InternalErrorCode
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string InternalMessage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string InternalStackTrace
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string InternalTypeName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialStatusCode Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialException()
	{
	}

	public SPSocialException(string message)
	{
	}

	public SPSocialException(string message, Exception innerException)
	{
	}

	internal SPSocialException(string message, SPSocialStatusCode status)
	{
	}

	internal SPSocialException(SPSocialStatusCode status)
	{
	}

	internal SPSocialException(SocialExceptionDetails details)
	{
	}

	internal SPSocialException(MicrofeedException mfException)
	{
	}

	internal SPSocialException(SPMicrofeedStatusCode mfStatus, string message, string stackTrace)
	{
	}

	internal SPSocialException(FollowedContentException fcException)
	{
	}

	internal SPSocialException(FollowedContentExceptionCode fcStatus, string message, string stackTrace)
	{
	}

	internal SPSocialException(Microsoft.Office.Server.UserProfiles.SocialDataStoreException sdsException)
	{
	}

	internal SPSocialException(SocialDataStoreExceptionCode fcStatus, string message, string stackTrace)
	{
	}

	protected SPSocialException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal static SPSocialStatusCode TranslateStatusCode(SPMicrofeedStatusCode mfStatus)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPSocialStatusCode TranslateStatusCode(FollowedContentExceptionCode fcStatus)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPSocialStatusCode TranslateStatusCode(SocialDataStoreExceptionCode sdsStatus)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
