using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class FeaturedContentHelper : KeywordHelper
{
	private Keyword _keyword;

	private FeaturedContent _featuredContent;

	internal string FeaturedContentTitle
	{
		get
		{
			if (_featuredContent == null)
			{
				return "";
			}
			return ((Describable)_featuredContent).Name;
		}
	}

	internal string FeaturedContentUrl
	{
		get
		{
			if (_featuredContent == null)
			{
				return "";
			}
			return ((ManagedResult)_featuredContent).Uri.ToString();
		}
	}

	internal DateTime? FeaturedContentStartDate
	{
		get
		{
			if (_featuredContent == null)
			{
				return null;
			}
			return ((SearchSetting)_featuredContent).StartDate;
		}
	}

	internal DateTime? FeaturedContentEndDate
	{
		get
		{
			if (_featuredContent == null)
			{
				return null;
			}
			return ((SearchSetting)_featuredContent).EndDate;
		}
	}

	internal string FeaturedContentStartDateString
	{
		get
		{
			if (_featuredContent == null)
			{
				return "";
			}
			return ((SearchSetting)_featuredContent).StartDate.ToString();
		}
	}

	internal string FeaturedContentEndDateString
	{
		get
		{
			if (_featuredContent == null)
			{
				return "";
			}
			return ((SearchSetting)_featuredContent).EndDate.ToString();
		}
	}

	internal string FeaturedContentKeywordTerm
	{
		get
		{
			if (_featuredContent != null)
			{
				return ((SearchSetting)_featuredContent).Keyword.Term;
			}
			return "";
		}
	}

	internal ArrayList UserConexts
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			if (_featuredContent != null)
			{
				foreach (Context item in (IEnumerable<Context>)((SearchSetting)_featuredContent).Contexts)
				{
					arrayList.Add(((Describable)item).Name);
				}
			}
			return arrayList;
		}
	}

	internal FeaturedContentHelper(string siteID)
		: base(siteID)
	{
	}

	internal FeaturedContentHelper(string SiteID, SPServiceContext ServiceContext)
		: base(SiteID, ServiceContext)
	{
	}

	internal bool InitFeaturedContentHelper(string keyWordTerm, string featuredContentName)
	{
		bool result = false;
		_featuredContent = null;
		try
		{
			base.Title = keyWordTerm;
			if (_keyword == null)
			{
				_keyword = GetKeyword(keyWordTerm);
			}
			if (_keyword != null && !string.IsNullOrEmpty(featuredContentName))
			{
				_featuredContent = _keyword.FeaturedContent.GetFeaturedContent(featuredContentName);
				result = true;
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = ex.Message;
			ULS.SendExceptionTag(1684813685u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return result;
	}

	internal bool KeywordExists(string keyWordTerm)
	{
		_keyword = GetKeyword(keyWordTerm);
		if (_keyword != null && _keyword.Term.Equals(keyWordTerm))
		{
			return true;
		}
		return false;
	}

	internal bool FeaturedContentExists(string featuredContentName)
	{
		if (!string.IsNullOrEmpty(featuredContentName) && _keyword.FeaturedContent.GetFeaturedContent(featuredContentName) != null)
		{
			return true;
		}
		return false;
	}

	internal ArrayList GetFeaturedContentNames(string keyWordTerm)
	{
		ArrayList arrayList = new ArrayList();
		_keyword = GetKeyword(keyWordTerm);
		try
		{
			IEnumerator<FeaturedContent> enumerator = ((IEnumerable<FeaturedContent>)_keyword.FeaturedContent).GetEnumerator();
			enumerator.Reset();
			enumerator.MoveNext();
			while (enumerator.Current != null)
			{
				arrayList.Add(((Describable)enumerator.Current).Name);
				enumerator.MoveNext();
			}
			return arrayList;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = ex.Message;
			ULS.SendExceptionTag(1684813686u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	internal bool AddFeaturedConent(string keyWordTerm, string title, string url, ArrayList userContexts, DateTime? startDate, DateTime? endDate)
	{
		bool result = true;
		try
		{
			_keyword = GetKeyword(keyWordTerm);
			FeaturedContent val = _keyword.AddFeaturedContent(title);
			if (val != null)
			{
				((ManagedResult)val).Uri = new Uri(url);
				if (startDate.HasValue)
				{
					((SearchSetting)val).StartDate = startDate;
				}
				if (endDate.HasValue)
				{
					((SearchSetting)val).EndDate = endDate;
				}
				AttachContexts(val, userContexts);
				ULS.SendTraceTag(1684813687u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Added new featured content '<PII title>', for keyword '<PII keyWordTerm>'");
			}
			else
			{
				result = false;
				ULS.SendTraceTag(1684813688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Adding new featured content '<PII title>', for keyword '<PII keyWordTerm>' failed");
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = ex.Message;
			ULS.SendTraceTag(1684813689u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Concat("Exception adding featuredcontent: ", ex.GetType(), "-", ex.StackTrace));
			ULS.SendExceptionTag(1684813690u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return result;
	}

	internal bool ModifyFeaturedConent(string keyWordTerm, string featuredContentName, string newName, string url, ArrayList contexts, DateTime? startDate, DateTime? endDate)
	{
		bool result = true;
		if (InitFeaturedContentHelper(keyWordTerm, featuredContentName))
		{
			if (_featuredContent == null)
			{
				ULS.SendTraceTag(1684813872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Attempt to modify featured content '<PII featuredContentName>' has failed. Creating a new featured content with the same name.");
				result = AddFeaturedConent(keyWordTerm, newName, url, contexts, startDate, endDate);
			}
			else
			{
				try
				{
					((Describable)_featuredContent).Name = newName;
					((ManagedResult)_featuredContent).Uri = new Uri(url);
					((SearchSetting)_featuredContent).StartDate = startDate;
					((SearchSetting)_featuredContent).EndDate = endDate;
					AttachContexts(_featuredContent, contexts);
					ULS.SendTraceTag(1684813873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Modifie featured content '<PII featuredContentName>' for keyword '<PII keyWordTerm>'.");
				}
				catch (Exception ex)
				{
					if (ex is AdminException)
					{
						throw;
					}
					result = false;
					_lastError = ex.Message;
					ULS.SendTraceTag(1684813874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Modify featured content '<PII featuredContentName>' failed. exception was thrown updating the featued content.");
					ULS.SendExceptionTag(1684813875u, ULSCat.msoulscat_SEARCH_Admin, ex);
					throw;
				}
			}
		}
		else
		{
			result = false;
			_lastError = "Could not load featuredContent: " + featuredContentName;
			ULS.SendTraceTag(1684813876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Modify featured content '<PII featuredContentName>' failed.");
		}
		return result;
	}

	internal bool DeleteFeaturedContent(string featuredContentName)
	{
		return DeleteKeywordChild(ChildType.FeaturedContent, featuredContentName);
	}

	private void AttachContexts(FeaturedContent fc, ArrayList contexts)
	{
		((ICollection<Context>)((SearchSetting)fc).Contexts).Clear();
		foreach (string context in contexts)
		{
			Context val = _searchSettingsGroup.Contexts[context];
			if (!((SearchSetting)fc).Contexts.ContainsContext(context))
			{
				((SearchSetting)fc).AttachContext(val);
			}
		}
	}
}
