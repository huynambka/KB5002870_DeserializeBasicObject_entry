using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BestBetCollection : IEnumerable
{
	internal Dictionary<Uri, BestBet> bestBets;

	internal ArrayList bestBetIDs;

	private Keyword parentSpecialTerm;

	private Keywords parent;

	private bool isPopulated;

	private bool isOrderPopulated;

	private BestBetFilter filter;

	private string filterValue;

	public BestBet this[Uri url]
	{
		get
		{
			if (bestBets.ContainsKey(url))
			{
				return bestBets[url];
			}
			BestBet bestBet = null;
			bestBet = ((parentSpecialTerm == null) ? parent.searchAdminProxy.GetBestBet(url, parent.SiteID.ToString()) : parent.searchAdminProxy.GetBestBetForSpecialTerm(url, parentSpecialTerm, parent.SiteID.ToString()));
			if (bestBet != null)
			{
				bestBet.Parent = parent;
				bestBets.Add(url, bestBet);
			}
			return bestBet;
		}
	}

	public int Count
	{
		get
		{
			if (!isPopulated)
			{
				if (parentSpecialTerm != null)
				{
					return parent.searchAdminProxy.GetBestBetsCountForSpecialTerm(parentSpecialTerm);
				}
				return parent.searchAdminProxy.GetBestBetsCount(filter, filterValue, parent.SiteID.ToString());
			}
			return bestBets.Count;
		}
	}

	internal bool TryGetBestBet(Uri url, out BestBet value)
	{
		value = null;
		try
		{
			value = this[url];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1701327929u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "BestBetCollection:TryGetBestBet looked for a best bet with URL:[<name>{0}</name>], but could not find it.", url);
			return false;
		}
		return true;
	}

	public BestBet Create(string title, string description, Uri url)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		EnsureOrderPopulated();
		try
		{
			BestBet bestBet = parentSpecialTerm.parent.bestBets[url];
			parent.searchAdminProxy.AddBestBetLink(bestBet, parentSpecialTerm, bestBetIDs.Count + 1);
			bestBets.Add(bestBet.Url, bestBet);
			bestBetIDs.Add(bestBet.id);
			return bestBet;
		}
		catch (ArgumentException)
		{
			return AddNewBestBet(title, description, url);
		}
		catch (Exception ex2)
		{
			if (string.IsNullOrEmpty(ex2.Message) || !ex2.Message.Equals(StringResourceManager.GetString(LocStringId.BestBet_NotFound)))
			{
				throw;
			}
			return AddNewBestBet(title, description, url);
		}
	}

	private BestBet AddNewBestBet(string title, string description, Uri url)
	{
		BestBet bestBet = new BestBet(title, description, url, parentSpecialTerm, parentSpecialTerm.parent);
		string consumerGpId = parent.SiteID.ToString();
		parent.searchAdminProxy.AddNewBestBet(ref bestBet, parentSpecialTerm, bestBetIDs.Count + 1, consumerGpId);
		bestBets.Add(bestBet.Url, bestBet);
		bestBetIDs.Add(bestBet.id);
		ULS.SendTraceTag(1684878963u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New BestBet [{0}] created", bestBet.id);
		parentSpecialTerm.parent.bestBets.bestBets.Add(bestBet.url, bestBet);
		return bestBet;
	}

	public IEnumerator GetEnumerator()
	{
		return new BestBetsEnumerator(this);
	}

	public void Remove(BestBet bestBet)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		EnsureOrderPopulated();
		if (bestBet == null || bestBet.parentSpecialTerms == null)
		{
			throw new ArgumentNullException();
		}
		int count = bestBet.parentSpecialTerms.Count;
		parent.searchAdminProxy.RemoveBestBetLink(parentSpecialTerm, bestBet);
		bestBets.Remove(bestBet.Url);
		bestBetIDs.Remove(bestBet.id);
		parent.searchAdminProxy.UpdateBestBetsOrder(parentSpecialTerm, bestBetIDs);
		if (count == 1)
		{
			parentSpecialTerm.parent.bestBets.bestBets.Remove(bestBet.Url);
		}
	}

	public void SetPosition(BestBet bb, int position)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		EnsureOrderPopulated();
		DataVerification.ThrowIfOutOfRange(position, "position", 1, bestBetIDs.Count);
		if (bb != null && bestBetIDs.Contains(bb.id))
		{
			bestBetIDs.Remove(bb.id);
			bestBetIDs.Insert(position - 1, bb.id);
			parent.searchAdminProxy.UpdateBestBetsOrder(parentSpecialTerm, bestBetIDs);
			return;
		}
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
	}

	internal BestBetCollection(Keyword parentSpecialTerm)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		this.parentSpecialTerm = parentSpecialTerm;
		parent = parentSpecialTerm?.parent;
		bestBetIDs = new ArrayList();
		bestBets = new Dictionary<Uri, BestBet>();
		filter = BestBetFilter.None;
		filterValue = null;
	}

	internal BestBetCollection(Keywords parent)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		this.parent = parent;
		parentSpecialTerm = null;
		bestBetIDs = null;
		bestBets = new Dictionary<Uri, BestBet>();
		filter = BestBetFilter.None;
		filterValue = null;
	}

	internal BestBetCollection(Keywords parent, BestBetFilter filter, string value)
	{
		parentSpecialTerm = null;
		this.parent = parent;
		bestBetIDs = null;
		bestBets = new Dictionary<Uri, BestBet>();
		this.filter = filter;
		filterValue = value;
	}

	internal Dictionary<Uri, BestBet>.Enumerator GetEnumeratorInternal()
	{
		EnsurePopulated();
		return bestBets.GetEnumerator();
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		if (parentSpecialTerm != null)
		{
			bestBets = parent.searchAdminProxy.GetBestBetsInfoForSpecialTerm(parentSpecialTerm, ref bestBetIDs);
			isPopulated = true;
			isOrderPopulated = true;
		}
		else
		{
			bestBets = parent.searchAdminProxy.GetBestBetsInfo(filter, filterValue, parent.SiteID.ToString());
			isPopulated = true;
		}
		if (bestBets == null)
		{
			return;
		}
		foreach (BestBet value in bestBets.Values)
		{
			value.Parent = parent;
			if (value.parentSpecialTerms == null)
			{
				value.parentSpecialTerms = new KeywordCollection(value);
			}
		}
	}

	private void EnsureOrderPopulated()
	{
		if (!isOrderPopulated)
		{
			PopulateOrder();
		}
	}

	private void PopulateOrder()
	{
		bestBetIDs = parent.searchAdminProxy.GetBestBetsOrderInfoForSpecialTerm(parentSpecialTerm);
		isOrderPopulated = true;
	}
}
