using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class AudienceUIGlobal
{
	public static Hashtable GetLeftContentList(AudienceManager AudMgr)
	{
		ArrayList audienceLeftContentList = AudMgr.AudienceLeftContentList;
		Hashtable hashtable = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		for (int i = 0; i < audienceLeftContentList.Count; i = checked(i + 1))
		{
			AudienceLeftContent audienceLeftContent = (AudienceLeftContent)audienceLeftContentList[i];
			hashtable.Add(audienceLeftContent.Name, audienceLeftContent);
		}
		return hashtable;
	}

	public static Hashtable GetOperatorList(AudienceManager AudMgr)
	{
		ArrayList audienceOperatorList = AudMgr.AudienceOperatorList;
		Hashtable hashtable = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		for (int i = 0; i < audienceOperatorList.Count; i = checked(i + 1))
		{
			AudienceOperator audienceOperator = (AudienceOperator)audienceOperatorList[i];
			hashtable.Add(audienceOperator.OperatorName, audienceOperator.OperatorDisplayName);
		}
		return hashtable;
	}

	public static int GetUnCompiledCount(AudienceCollection AudColl)
	{
		return checked(AudColl.Count - AudColl.AudienceCompiledSofar);
	}

	public static bool IsAudienceNewOrChanged(object LastAudienceUpdate, object LastRuleUpdate)
	{
		if (!AdminUIGlobal.IsDateTimeValid(LastAudienceUpdate))
		{
			return true;
		}
		if (AdminUIGlobal.IsDateTimeValid(LastRuleUpdate) && (DateTime)LastRuleUpdate >= (DateTime)LastAudienceUpdate)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsEditable(Microsoft.Office.Server.Audience.Audience Aud)
	{
		if (AudienceGroupOperation.AUDIENCE_MIX_OPERATION != Aud.GroupOperation)
		{
			return !IsAllPortalUserAudience(Aud.AudienceID);
		}
		return false;
	}

	public static bool CheckIsEditable(Microsoft.Office.Server.Audience.Audience Aud, PageLevelError ErrorControl, Control CtlToHide)
	{
		bool flag = true;
		if (AudienceGroupOperation.AUDIENCE_MIX_OPERATION == Aud.GroupOperation)
		{
			flag = false;
			if (ErrorControl != null)
			{
				ErrorControl.ErrorTextLocId = (LocStringId)2819;
			}
		}
		else if (IsAllPortalUserAudience(Aud.AudienceID))
		{
			flag = false;
			if (ErrorControl != null)
			{
				ErrorControl.ErrorTextLocId = (LocStringId)2820;
			}
		}
		else
		{
			ArrayList audienceRules = Aud.AudienceRules;
			int num = 0;
			if (audienceRules != null)
			{
				num = checked(audienceRules.Count + 1) / 2;
			}
			if (num > 25)
			{
				flag = false;
				if (ErrorControl != null)
				{
					ErrorControl.ErrorText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2821), new object[1] { 25 });
				}
			}
		}
		if (!flag && CtlToHide != null)
		{
			CtlToHide.Visible = false;
		}
		return flag;
	}

	public static string GetDateStringValue(string Type, DateTime dtUTC)
	{
		string text = "";
		SiteInfo siteInfo = SiteInfo.GetSiteInfo();
		try
		{
			return Type switch
			{
				"date" => siteInfo.FormatDateTimeValue(dtUTC, (SPDateFormat)1), 
				"date time" => siteInfo.FormatDateTimeValue(dtUTC, (SPDateFormat)0), 
				_ => siteInfo.FormatDateTimeValue(dtUTC, (SPDateFormat)0), 
			};
		}
		catch
		{
			return "#VALUE";
		}
	}

	public static bool IsAllPortalUserAudience(Guid GUID)
	{
		return AudienceManager.GUID_AllPortalUser == GUID;
	}
}
