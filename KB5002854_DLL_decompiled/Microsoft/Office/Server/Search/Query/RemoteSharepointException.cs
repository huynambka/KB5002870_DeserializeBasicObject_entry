using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RemoteSharepointException : SearchQueryException
{
	public enum RemoteSharePointExceptionType
	{
		UnknownException,
		WebException,
		CertException,
		FeatureNotSupported,
		QueryFrameworkError,
		SearchProviderGuidParseError
	}

	public class RemoteSharePointExceptionInfo
	{
		public RemoteSharePointExceptionType exType;

		public string exMessage;
	}

	internal static readonly string RemoteSharePointExceptionInfoSeparator = string.Concat('¾');

	public static string RemoteSharepointExceptionMessage(RemoteSharePointExceptionType exType, string exMessage)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((int)exType);
		stringBuilder.Append(RemoteSharePointExceptionInfoSeparator);
		stringBuilder.Append(exMessage);
		return stringBuilder.ToString();
	}

	public static RemoteSharePointExceptionInfo GetDetails(string exMessage)
	{
		RemoteSharePointExceptionInfo remoteSharePointExceptionInfo = new RemoteSharePointExceptionInfo();
		try
		{
			string[] array = Regex.Split(exMessage, RemoteSharePointExceptionInfoSeparator);
			remoteSharePointExceptionInfo.exType = (RemoteSharePointExceptionType)int.Parse(array[0]);
			remoteSharePointExceptionInfo.exMessage = array[1];
		}
		catch (Exception)
		{
			remoteSharePointExceptionInfo.exType = RemoteSharePointExceptionType.UnknownException;
			remoteSharePointExceptionInfo.exMessage = StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceExceptionMsg_Error);
		}
		return remoteSharePointExceptionInfo;
	}

	internal RemoteSharepointException()
		: base(StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceExceptionMsg_Error))
	{
	}

	internal RemoteSharepointException(Exception innerEx)
		: base(StringResourceManager.GetString(LocStringId.SearchResults_RemoteSharepointSourceExceptionMsg_Error), innerEx)
	{
	}

	internal RemoteSharepointException(string strMessage)
		: base(strMessage)
	{
	}

	internal RemoteSharepointException(string strMessage, Exception innerEx)
		: base(strMessage, innerEx)
	{
	}

	private RemoteSharepointException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
