using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class ExceptionHelper : IExceptionHelper, ISerializable
{
	private static IExceptionHelper instance = (IExceptionHelper)(object)new ExceptionHelper();

	public static IExceptionHelper Instance => instance;

	private ExceptionHelper()
	{
	}

	internal ExceptionHelper(SerializationInfo info, StreamingContext context)
	{
	}

	public string GetLocalizedMessage(StandardExceptionMessageTags tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		return (int)tag switch
		{
			0 => Resources.ResourceManager.GetString("ApplicationRegistry_BdcException_GenericError"), 
			1 => Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_DefaultMessage"), 
			2 => Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataObjectException_DefaultMessage"), 
			3 => Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateMetadataObjectException_DefaultMessage"), 
			4 => Resources.ResourceManager.GetString("ApplicationRegistry_ExceededMetadataObjectLimitException_DefaultMessage"), 
			5 => Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage"), 
			6 => Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectNotFoundException_DefaultMessage"), 
			7 => Resources.ResourceManager.GetString("ApplicationRegistry_AccessDeniedException_Message"), 
			8 => Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), 
			9 => Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"), 
			_ => null, 
		};
	}

	public void LogEvent(string message)
	{
	}

	public void TraceMessage(string traceMessage)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
