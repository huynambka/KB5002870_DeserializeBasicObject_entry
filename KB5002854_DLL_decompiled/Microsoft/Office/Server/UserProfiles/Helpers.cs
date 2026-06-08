using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class Helpers
{
	internal delegate void CodeToRunWithCorrelation();

	internal delegate void CodeToRun(SPWeb web);

	internal static void RunWithAllowUnsafeUpdates(SPWeb web, CodeToRun secureCode)
	{
	}

	internal static void RunWithUserProfileIdAsCorrelation(Guid userProfileId, CodeToRunWithCorrelation delegateToRunWithCorrelation)
	{
	}

	public static string GetSIDHexRepresentation(byte[] SID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static byte[] GetSIDFromHexRepresentation(string strSIDHex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool SIDEquals(byte[] sid1, byte[] sid2)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetLDAPOctetString(byte[] rgbyBin, bool fWithByteSeperator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string ConvertSidToString(byte[] bSID, bool isWindowsAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static byte[] ConvertStringToSid(string strSID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetUpaSidForWssUser(SPUser user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsSidInSidHistory(string strAccountName, byte[] bOldSid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsSidInSidHistory(ArrayList bSidHistoryArray, byte[] bOldSid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static ArrayList GetSidHistory(string strAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SplitAccountNameIntoDomainAndUsername(string strAccountName, out string strDomain, out string strUserName)
	{
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static bool IsGroup(string strGroupName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static bool IsGroup(string strGroupName, out string distinguishedName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SerializeHashTableToXml(Hashtable htData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static XmlDocument LoadXmlDocument(string xml)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool DeactivateOrderByIdApiChanges()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
