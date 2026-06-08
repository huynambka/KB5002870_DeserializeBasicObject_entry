using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class PluggableSocialSecurityTrimmerManager
{
	public static void RegisterPluggableSecurityTrimmer(Guid userProfileApplicationProxyId, int id, string fullyQualifiedTypeName, NameValueCollection properties)
	{
	}

	internal static void RegisterPluggableSecurityTrimmer(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfAppProxy, int id, string fullyQualifiedTypeName, NameValueCollection properties)
	{
	}

	public static string[] UnregisterPluggableSecurityTrimmer(Guid userProfileApplicationProxyId, int id)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Dictionary<int, KeyValuePair<string, NameValueCollection>> GetRegisteredInfo(Guid userProfileApplicationProxyId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static object[] GetPluggableSecurityTrimmers(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfAppProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static void SetTrimmerSettings(SPServiceContext serviceContext, bool enableTrimming)
	{
	}

	public static void SetTrimmerSettings(SPServiceContext serviceContext, string[] urlFoldersRequiringTrim, string[] urlFoldersToAlwaysAllow)
	{
	}

	public static string[] GetUrlFoldersRequiringTrim(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string[] GetUrlFoldersToAlwaysAllow(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
