using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ResultItemTypeManager
{
	private ISearchSiteAdministrationServiceApplication _SearchApp;

	private ISearchObjectAccessChecker _AccessChecker;

	public ResultItemTypeManager(ISearchSiteAdministrationServiceApplication searchApp)
	{
		if (searchApp == null)
		{
			throw new ArgumentNullException("searchApp");
		}
		_SearchApp = searchApp;
		_AccessChecker = new SearchObjectAccessChecker();
	}

	public ResultItemType GetResultItemTypeByID(int id, SearchObjectOwner owner)
	{
		ICollection<ResultItemType> resultItemTypes = GetResultItemTypes(id, null, owner, IncludeHigherLevel: false);
		ResultItemType result = null;
		if (resultItemTypes.Count == 1)
		{
			result = resultItemTypes.ElementAt(0);
		}
		return result;
	}

	public ResultItemType GetResultItemTypeByInternalID(Guid internalID, SearchObjectOwner owner)
	{
		ICollection<ResultItemType> resultItemTypes = GetResultItemTypes(null, internalID, owner, IncludeHigherLevel: false);
		ResultItemType result = null;
		if (resultItemTypes.Count == 1)
		{
			result = resultItemTypes.ElementAt(0);
		}
		return result;
	}

	public ICollection<ResultItemType> GetResultItemTypes(SearchObjectOwner owner, bool includeHigherLevel)
	{
		return GetResultItemTypes(null, null, owner, includeHigherLevel);
	}

	public ResultItemType AddResultItemType(ResultItemType type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		CheckWriteAccess(type.Owner);
		ResultItemType resultItemType = _SearchApp.AddResultItemType(type);
		RecordResultItemTypeUsage("new", resultItemType);
		return resultItemType;
	}

	public ResultItemType UpdateResultItemType(ResultItemType type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		CheckWriteAccess(type.Owner);
		ResultItemType resultItemType = _SearchApp.UpdateResultItemType(type);
		RecordResultItemTypeUsage("update", resultItemType);
		return resultItemType;
	}

	public void DeleteResultItemType(ResultItemType type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		CheckWriteAccess(type.Owner);
		_SearchApp.DeleteResultItemType(type);
		RecordResultItemTypeUsage("delete", type);
	}

	internal ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? InternalID, SearchObjectOwner owner, bool IncludeHigherLevel)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		CheckReadAccess(owner);
		ICollection<ResultItemType> resultItemTypes = _SearchApp.GetResultItemTypes(id, InternalID, owner, IncludeHigherLevel);
		foreach (ResultItemType item in resultItemTypes)
		{
			item.Owner.GetContextFrom(owner);
		}
		return resultItemTypes;
	}

	private void CheckReadAccess(SearchObjectOwner owner)
	{
		_AccessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
	}

	private void CheckWriteAccess(SearchObjectOwner owner)
	{
		_AccessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
	}

	private static void RecordResultItemTypeUsage(string action, ResultItemType type)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ResultItemTypeId", type.InternalID);
		dictionary.Add("Action", action);
		dictionary.Add("ResultItemTypeName", type.Name);
		dictionary.Add("WebId", type.Owner.SPWebId);
		dictionary.Add("SiteId", type.Owner.SPSiteId);
		dictionary.Add("Rules", type.Rules.ToXml());
		dictionary.Add("RulePriority", type.RulePriority);
		dictionary.Add("DisplayProperties", type.DisplayProperties);
		dictionary.Add("DisplayTemplateUrl", type.DisplayTemplateUrl);
		dictionary.Add("SourceId", type.SourceID);
		dictionary.Add("OptimizeForFrequentUse", type.OptimizeForFrequentUse);
		Dictionary<string, object> dictionary2 = dictionary;
		SPSimpleUsageEventLog.WriteLog("SearchResultItemType", dictionary2);
	}
}
