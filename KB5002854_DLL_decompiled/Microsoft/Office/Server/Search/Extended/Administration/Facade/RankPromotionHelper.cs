using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class RankPromotionHelper : AdminOMHelperBase
{
	private SearchAdminException _promotionException = SearchAdminException.FSAdmin_Exception_NoException;

	internal SearchAdminException PromotionException => _promotionException;

	internal RankPromotionHelper(string siteID)
		: base(siteID)
	{
	}

	internal RankPromotionHelper(string SiteID, SPServiceContext ServiceContext)
		: base(SiteID, ServiceContext)
	{
	}

	internal Dictionary<string, object> GetPromotion(string promoName, string keyword, PromotionMode promoMode)
	{
		Promotion val = null;
		DateTime? dateTime = null;
		DateTime? dateTime2 = null;
		Dictionary<string, object> dictionary = null;
		try
		{
			if (string.IsNullOrEmpty(keyword))
			{
				val = _searchSettingsGroup.PromotionsWithoutKeyword.GetPromotion(promoName);
				if (val == null)
				{
					_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_FailedGetSiteBoost : SearchAdminException.FSAdmin_Exception_FailedGetSiteDemotion);
				}
			}
			else
			{
				if (_searchSettingsGroup.Keywords.GetKeyword(keyword) == null)
				{
					_promotionException = SearchAdminException.FSAdmin_Exception_FailedGetKeyword;
					return dictionary;
				}
				val = _searchSettingsGroup.Keywords.GetKeyword(keyword).Promotions[promoName];
				if (val == null)
				{
					_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_FailedGetKeywordBoost : SearchAdminException.FSAdmin_Exception_FailedGetKeywordDemotion);
				}
			}
			if (val != null)
			{
				dictionary = new Dictionary<string, object>();
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				dictionary.Add("Title", string.Empty);
				dictionary.Add("Urls", list);
				dictionary.Add("UserContexts", list2);
				dictionary.Add("StartDate", dateTime);
				dictionary.Add("EndDate", dateTime2);
				dictionary["Title"] = ((Describable)val).Name;
				if (string.IsNullOrEmpty(keyword))
				{
					IEnumerator<PromotedLocation> promotedLocationEnumerator = val.PromotedItems.GetPromotedLocationEnumerator();
					while (promotedLocationEnumerator.MoveNext())
					{
						list.Add(promotedLocationEnumerator.Current.Uri.ToString());
					}
				}
				else
				{
					IEnumerator<PromotedDocument> promotedDocumentEnumerator = val.PromotedItems.GetPromotedDocumentEnumerator();
					while (promotedDocumentEnumerator.MoveNext())
					{
						list.Add(promotedDocumentEnumerator.Current.DocumentId);
					}
				}
				foreach (Context item in (IEnumerable<Context>)((SearchSetting)val).Contexts)
				{
					list2.Add(((Describable)item).Name);
				}
				dictionary["StartDate"] = ((SearchSetting)val).StartDate;
				dictionary["EndDate"] = ((SearchSetting)val).EndDate;
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813934u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return dictionary;
	}

	internal bool SavePromotion(string newPromoName, string[] urlArr, string[] userCtxArr, DateTime? startDt, DateTime? endDt, string keyword, PromotionMode promoMode, string oldPromoName)
	{
		bool result = false;
		Promotion val = null;
		int boostValue = SearchAdminConstants.SITE_BOOST_VALUE;
		try
		{
			if (string.IsNullOrEmpty(keyword))
			{
				switch (promoMode)
				{
				case PromotionMode.B:
					boostValue = SearchAdminConstants.SITE_BOOST_VALUE;
					break;
				case PromotionMode.D:
					boostValue = SearchAdminConstants.SITE_DEMOTION_VALUE;
					break;
				}
				if (!string.IsNullOrEmpty(oldPromoName))
				{
					if (string.Compare(newPromoName, oldPromoName, ignoreCase: true, CultureInfo.CurrentCulture) != 0 && _searchSettingsGroup.PromotionsWithoutKeyword.ContainsPromotion(newPromoName))
					{
						_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_SiteBoost_Exists : SearchAdminException.FSAdmin_Exception_SiteDemotion_Exists);
						return false;
					}
					val = _searchSettingsGroup.PromotionsWithoutKeyword.GetPromotion(oldPromoName);
				}
				else
				{
					if (_searchSettingsGroup.PromotionsWithoutKeyword.ContainsPromotion(newPromoName))
					{
						_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_SiteBoost_Exists : SearchAdminException.FSAdmin_Exception_SiteDemotion_Exists);
						return false;
					}
					val = _searchSettingsGroup.PromotionsWithoutKeyword.AddPromotion(newPromoName);
				}
				if (val != null)
				{
					((Describable)val).Name = newPromoName;
					val.BoostValue = boostValue;
					((SearchSetting)val).StartDate = startDt;
					((SearchSetting)val).EndDate = endDt;
					((ICollection<PromotedItem>)val.PromotedItems).Clear();
					foreach (string uriString in urlArr)
					{
						Uri uri = new Uri(uriString);
						val.PromotedItems.AddPromotedLocation(uri);
					}
					((ICollection<Context>)((SearchSetting)val).Contexts).Clear();
					foreach (string text in userCtxArr)
					{
						Context context = _searchSettingsGroup.Contexts.GetContext(text);
						((SearchSetting)val).AttachContext(context);
					}
					result = true;
				}
			}
			else
			{
				switch (promoMode)
				{
				case PromotionMode.B:
					boostValue = SearchAdminConstants.KEYWORD_BOOST_VALUE;
					break;
				case PromotionMode.D:
					boostValue = SearchAdminConstants.KEYWORD_DEMOTION_VALUE;
					break;
				}
				if (_searchSettingsGroup.Keywords.GetKeyword(keyword) == null)
				{
					_promotionException = SearchAdminException.FSAdmin_Exception_FailedGetKeyword;
					return false;
				}
				if (!string.IsNullOrEmpty(oldPromoName))
				{
					if (string.Compare(newPromoName, oldPromoName, ignoreCase: true, CultureInfo.CurrentCulture) != 0 && _searchSettingsGroup.Keywords.GetKeyword(keyword).Promotions.ContainsPromotion(newPromoName))
					{
						_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_KeywordBoost_Exists : SearchAdminException.FSAdmin_Exception_KeywordDemotion_Exists);
						return false;
					}
					val = _searchSettingsGroup.Keywords.GetKeyword(keyword).Promotions[oldPromoName];
				}
				else
				{
					if (_searchSettingsGroup.Keywords[keyword].Promotions.ContainsPromotion(newPromoName))
					{
						_promotionException = ((promoMode == PromotionMode.B) ? SearchAdminException.FSAdmin_Exception_KeywordBoost_Exists : SearchAdminException.FSAdmin_Exception_KeywordDemotion_Exists);
						return false;
					}
					val = _searchSettingsGroup.Keywords[keyword].AddPromotion(newPromoName);
				}
				if (val != null)
				{
					((Describable)val).Name = newPromoName;
					val.BoostValue = boostValue;
					((SearchSetting)val).StartDate = startDt;
					((SearchSetting)val).EndDate = endDt;
					((ICollection<PromotedItem>)val.PromotedItems).Clear();
					val.PromotedItems.AddPromotedDocument(urlArr[0]);
					((ICollection<Context>)((SearchSetting)val).Contexts).Clear();
					foreach (string text2 in userCtxArr)
					{
						Context val2 = _searchSettingsGroup.Contexts[text2];
						((SearchSetting)val).AttachContext(val2);
					}
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813935u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return result;
	}

	internal bool KeywordExists(string keyWordTerm)
	{
		Keyword keyword = _searchSettingsGroup.Keywords.GetKeyword(keyWordTerm);
		if (keyword != null && keyword.Term.Equals(keyWordTerm))
		{
			return true;
		}
		return false;
	}

	internal DataTable GetGlobalPromotions(string searchValue, int offset, int pageSize, string sortExpr, ref int totalRecords, PromotionMode promoMode)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Title", typeof(string));
			dataTable.Columns.Add("TitleUrlEncoded", typeof(string));
			SortDirection val = (SortDirection)0;
			if (sortExpr.Trim().Length > 0)
			{
				string[] array = Regex.Split(sortExpr.Trim(), " ");
				if (array[1] != "asc")
				{
					val = (SortDirection)1;
				}
			}
			IEnumerator<Promotion> enumerator;
			if (promoMode == PromotionMode.B)
			{
				totalRecords = _searchSettingsGroup.GetPromotionsWithoutKeyword(searchValue).PromotionCount;
				enumerator = _searchSettingsGroup.GetPromotionsWithoutKeyword(searchValue).GetPromotionEnumerator((PromotionSortField)0, val, offset, pageSize);
			}
			else
			{
				totalRecords = _searchSettingsGroup.GetPromotionsWithoutKeyword(searchValue).DemotionCount;
				enumerator = _searchSettingsGroup.GetPromotionsWithoutKeyword(searchValue).GetDemotionEnumerator((PromotionSortField)0, val, offset, pageSize);
			}
			while (enumerator.MoveNext())
			{
				Promotion current = enumerator.Current;
				DataRow dataRow = dataTable.NewRow();
				dataRow["Title"] = ((Describable)current).Name;
				dataRow["TitleUrlEncoded"] = SPHttpUtility.UrlKeyValueEncode(((Describable)current).Name);
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813936u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	internal bool DeleteGlobalPromotion(string promoName)
	{
		bool flag = false;
		PromotionCollection val = null;
		try
		{
			val = _searchSettingsGroup.GetPromotionsWithoutKeyword(promoName);
			if (val != null && val.ContainsPromotion(promoName))
			{
				val.RemovePromotion(promoName);
				flag = true;
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813937u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return true;
	}
}
