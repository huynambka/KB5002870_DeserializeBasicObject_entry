using System;
using System.Security;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public static class AdminUtil
{
	public static string EnsureStringLength(string input, int maxLength, bool truncate)
	{
		if (input == null)
		{
			return string.Empty;
		}
		if (input.Length > maxLength)
		{
			if (truncate)
			{
				return input.Substring(0, maxLength);
			}
			throw new ArgumentException();
		}
		return input;
	}

	internal static string GetStatusDisplayName(SPObjectStatus status)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return SPResource.GetString("Status" + ((object)status).ToString(), new object[0]);
	}

	internal static SPPolicyCollection GetZonePolicyCollection(string zoneName, SPWebApplication application)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return zoneName.Equals("All") ? application.Policies : application.ZonePolicies((SPUrlZone)Enum.Parse(typeof(SPUrlZone), zoneName));
	}

	internal static string GetResource(string resourceId, params object[] values)
	{
		string text = (string)HttpContext.GetGlobalResourceObject("spadmin", resourceId);
		return SPUtility.SubstituteArgumentValues(text, values);
	}

	internal static bool IsValidUserLogon(string username, SecureString password)
	{
		try
		{
			SPFarm.ValidateLogonAccount(ref username, password);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
