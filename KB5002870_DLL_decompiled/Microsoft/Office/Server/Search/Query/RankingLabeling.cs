using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "RankingLabeling", ServerTypeId = "{E2533389-4387-4EBE-8DF7-11AF5568AED5}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RankingLabeling
{
	[ClientCallable]
	public RankingLabeling()
	{
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true)]
	public Dictionary<string, int> GetJudgementsForQuery(string query)
	{
		SPWeb val = null;
		if (SPContext.Current != null)
		{
			val = SPContext.Current.Web;
		}
		DataVerification.ThrowIfNull(val, "SPContext.Current.Web");
		SPSite site = val.Site;
		DataVerification.ThrowIfNull(site, "SPContext.Current.Site");
		SPServiceContext context = SPServiceContext.GetContext(site);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		SearchServiceApplicationProxy proxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
		RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(proxy, RankerTuningUtils.SearchObjectOwner);
		List<JudgedDocument> judgementsForQuery = remoteRankingTuner.GetJudgementsForQuery(query);
		foreach (JudgedDocument item in judgementsForQuery)
		{
			if (!dictionary.ContainsKey(item.Url))
			{
				dictionary.Add(item.Url, (int)item.LabelId);
			}
			else
			{
				dictionary[item.Url] = Math.Max((int)item.LabelId, dictionary[item.Url]);
			}
		}
		return dictionary;
	}

	[ClientCallableMethod]
	public void AddJudgment(string userQuery, string url, short labelId)
	{
		SPWeb val = null;
		if (SPContext.Current != null)
		{
			val = SPContext.Current.Web;
		}
		DataVerification.ThrowIfNull(val, "SPContext.Current.Web");
		SPSite site = val.Site;
		DataVerification.ThrowIfNull(site, "SPContext.Current.Site");
		SPServiceContext context = SPServiceContext.GetContext(site);
		SearchServiceApplicationProxy proxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
		RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(proxy, RankerTuningUtils.SearchObjectOwner);
		remoteRankingTuner.AddSingleJudgementForQuery(userQuery, JudgedDocument.NormalizeUrl ? NormalizeUrl(url) : url, labelId);
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true)]
	public string NormalizeResultUrl(string url)
	{
		return NormalizeUrl(url);
	}

	private string NormalizeUrl(string url)
	{
		string result = url;
		try
		{
			result = UrlNormalizationUtils.NormalizeUrl(url);
		}
		catch (UriFormatException)
		{
		}
		return result;
	}
}
