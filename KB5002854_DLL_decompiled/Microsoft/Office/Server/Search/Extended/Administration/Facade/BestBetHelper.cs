using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class BestBetHelper : KeywordHelper
{
	private BestBet _bestBet;

	private BestBet _bestBetObj;

	internal BestBetHelper(string siteID)
		: base(siteID)
	{
	}

	internal BestBetHelper()
	{
	}

	internal BestBetHelper(string SiteID, SPServiceContext ServiceContext)
		: base(SiteID, ServiceContext)
	{
	}

	internal bool CheckBestBetDuplicate(string keyword, string bestBetName)
	{
		BestBetCollection bestBets = GetKeyword(keyword).BestBets;
		try
		{
			if (bestBets.ContainsBestBet(bestBetName))
			{
				base.HelperExceptionMap = SearchAdminException.FSAdmin_Exception_BestBetExists;
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813665u, ULSCatBase.msoulscat_Unknown, ex);
			throw;
		}
	}

	private BestBet GetBestBet(string bestBetText)
	{
		if (_bestBet == null)
		{
			_bestBet = base.Key.BestBets.GetBestBet(bestBetText);
		}
		return _bestBet;
	}

	internal string GetBestBetTitle(string bestBetText)
	{
		return ((Describable)GetBestBet(bestBetText)).Name;
	}

	internal DateTime? BestBetStartDate()
	{
		if (_bestBetObj == null)
		{
			return null;
		}
		return ((SearchSetting)_bestBetObj).StartDate;
	}

	internal DateTime? BestBetEndDate()
	{
		if (_bestBetObj == null)
		{
			return null;
		}
		return ((SearchSetting)_bestBetObj).EndDate;
	}

	internal Dictionary<string, object> GetSingleBestBet(string keywordName, string bestBetName)
	{
		try
		{
			_bestBetObj = GetKeyword(keywordName).BestBets.GetBestBet(bestBetName);
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendTraceTag(1684813666u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No BestBet " + bestBetName + " was found for Keyword " + keywordName + ".");
			base.HelperExceptionMap = SearchAdminException.FSAdmin_Exception_FailedGetBestBet;
			throw;
		}
		if (_bestBetObj == null)
		{
			ULS.SendTraceTag(1684813667u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "BestBet " + bestBetName + " was returned as null.");
			base.HelperExceptionMap = SearchAdminException.FSAdmin_Exception_FailedGetBestBet;
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Title", ((Describable)_bestBetObj).Name);
		if (!string.IsNullOrEmpty(((Describable)_bestBetObj).Description))
		{
			dictionary.Add("Description", ((Describable)_bestBetObj).Description);
		}
		else
		{
			dictionary.Add("Description", "");
		}
		if (!string.IsNullOrEmpty(((ManagedResult)_bestBetObj).Uri.ToString()))
		{
			dictionary.Add("Url", ((ManagedResult)_bestBetObj).Uri.ToString());
		}
		else
		{
			dictionary.Add("Url", "");
		}
		dictionary.Add("StartDate", ((SearchSetting)_bestBetObj).StartDate.ToString());
		dictionary.Add("EndDate", ((SearchSetting)_bestBetObj).EndDate.ToString());
		List<string> list = new List<string>();
		foreach (Context item in (IEnumerable<Context>)((SearchSetting)_bestBetObj).Contexts)
		{
			list.Add(((Describable)item).Name);
		}
		dictionary.Add("UserContexts", list);
		return dictionary;
	}

	internal bool SaveBestBet(Mode AddNew, string keywordName, string bestBetNameURL, string bestBetName, string bestBetDesc, string url, DateTime? startDt, DateTime? endDt, string[] userCtxArr)
	{
		BestBet val = null;
		switch (AddNew)
		{
		case Mode.Add:
			if (GetKeyword(keywordName).BestBets.ContainsBestBet(bestBetName))
			{
				ULS.SendTraceTag(1684813668u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "BestBet " + bestBetName + " already exists for " + keywordName + ".");
				return false;
			}
			val = GetKeyword(keywordName).BestBets.AddBestBet(bestBetName);
			break;
		case Mode.Edit:
			if (!string.Equals(bestBetNameURL, bestBetName, StringComparison.OrdinalIgnoreCase) && GetKeyword(keywordName).BestBets.ContainsBestBet(bestBetName))
			{
				ULS.SendTraceTag(1731226680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "BestBet " + bestBetName + " does not exist for " + keywordName + ".");
				return false;
			}
			val = GetKeyword(keywordName).BestBets.GetBestBet(bestBetNameURL);
			((Describable)val).Name = bestBetName;
			break;
		}
		((Describable)val).Description = bestBetDesc;
		((ManagedResult)val).Uri = new Uri(url);
		((SearchSetting)val).StartDate = startDt;
		((SearchSetting)val).EndDate = endDt;
		((ICollection<Context>)((SearchSetting)val).Contexts).Clear();
		foreach (string text in userCtxArr)
		{
			Context context = _searchSettingsGroup.Contexts.GetContext(text);
			((SearchSetting)val).AttachContext(context);
		}
		return true;
	}
}
