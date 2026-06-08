using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BestBetCollection : IEnumerable<BestBet>, IEnumerable
{
	private class UriComparer : EqualityComparer<Uri>
	{
		public override bool Equals(Uri x, Uri y)
		{
			return x.ToString().Equals(y.ToString(), StringComparison.OrdinalIgnoreCase);
		}

		public override int GetHashCode(Uri obj)
		{
			return obj.ToString().ToLowerInvariant().GetHashCode();
		}
	}

	private List<BestBet> _BestBets;

	private Dictionary<Uri, BestBet> _BestBetsUrls;

	private Dictionary<Guid, BestBet> _BestBetsIds;

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal SearchObjectOwner Owner { get; set; }

	public int Count => _BestBets.Count;

	public BestBet this[Uri url]
	{
		get
		{
			if (_BestBetsUrls.ContainsKey(url))
			{
				return _BestBetsUrls[url];
			}
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
		}
	}

	public BestBet this[int index] => _BestBets[index];

	public BestBet this[Guid id]
	{
		get
		{
			if (_BestBetsIds.ContainsKey(id))
			{
				return _BestBetsIds[id];
			}
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.BestBet_NotFound));
		}
	}

	public bool IsReadOnly { get; internal set; }

	[DataMember]
	private List<BestBet> BestBets
	{
		get
		{
			return _BestBets;
		}
		set
		{
			_BestBetsIds = new Dictionary<Guid, BestBet>();
			_BestBetsUrls = new Dictionary<Uri, BestBet>(new UriComparer());
			if (value == null)
			{
				_BestBets = new List<BestBet>();
				return;
			}
			_BestBets = value;
			foreach (BestBet bestBet in _BestBets)
			{
				_BestBetsIds.Add(bestBet.Id, bestBet);
				if (bestBet.Url != null)
				{
					_BestBetsUrls.Add(bestBet.Url, bestBet);
				}
			}
		}
	}

	internal BestBetCollection(IQueryRuleOperations searchApplicationOrProxy, SearchObjectOwner owner)
	{
		Manager = searchApplicationOrProxy;
		_BestBets = new List<BestBet>();
		_BestBetsIds = new Dictionary<Guid, BestBet>();
		_BestBetsUrls = new Dictionary<Uri, BestBet>(new UriComparer());
		Owner = owner;
	}

	public BestBet CreateBestBet(string title, Uri url, string description, bool isVisualBestBet, bool deleteIfUnused = false)
	{
		ThrowIfReadOnly();
		BestBet bestBet = new BestBet(Manager, Owner, IsReadOnly);
		bestBet.Id = Guid.NewGuid();
		bestBet.Url = url;
		bestBet.Title = title;
		bestBet.Description = description;
		bestBet.IsVisualBestBet = isVisualBestBet;
		bestBet.DeleteIfUnused = deleteIfUnused;
		bestBet.Owner = Owner;
		bestBet.Parent = this;
		BestBet bestBet2 = bestBet;
		OnPreAddInternal(bestBet2);
		bestBet2.Update();
		return bestBet2;
	}

	public void RemoveBestBet(BestBet bestBet)
	{
		ThrowIfReadOnly();
		DataVerification.ThrowIfNull(bestBet, "bestBet");
		bestBet.ThrowIfReadonly(bestBet.GetType().Name);
		bestBet.ThrowIfNotEditable();
		bestBet.Manager.RemoveBestBet(bestBet);
		RemoveInternal(bestBet);
		bestBet.MarkAsDeleted();
	}

	public bool Contains(Guid id)
	{
		return _BestBetsIds.ContainsKey(id);
	}

	public bool Contains(Uri url)
	{
		return _BestBetsUrls.ContainsKey(url);
	}

	public int IndexOf(BestBet bestBet)
	{
		if (bestBet == null)
		{
			throw new ArgumentNullException("bestBet");
		}
		return _BestBets.FindIndex((BestBet currItem) => object.ReferenceEquals(currItem, bestBet));
	}

	public IEnumerator<BestBet> GetEnumerator()
	{
		return _BestBets.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _BestBets.GetEnumerator();
	}

	internal void OnPreAddInternal(BestBet bestBet)
	{
		if (_BestBetsIds.ContainsKey(bestBet.Id))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection_Parameterized), "Id", bestBet.Id.ToString()));
		}
		if (bestBet.Url != null && _BestBetsUrls.ContainsKey(bestBet.Url))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection_Parameterized), "Url", bestBet.Url.ToString()));
		}
	}

	internal void OnAfterUpdate(BestBet bestBet)
	{
		if (bestBet != null)
		{
			BestBet bestBet2 = null;
			if (_BestBetsIds.ContainsKey(bestBet.Id))
			{
				bestBet2 = _BestBetsIds[bestBet.Id];
				_BestBetsIds.Remove(bestBet.Id);
			}
			if (bestBet.Url != null && _BestBetsUrls.ContainsKey(bestBet.Url))
			{
				_BestBetsUrls.Remove(bestBet.Url);
			}
			int num = -1;
			if (bestBet2 != null)
			{
				num = IndexOf(bestBet2);
			}
			if (num > -1)
			{
				_BestBets[num] = bestBet;
			}
			else
			{
				_BestBets.Add(bestBet);
			}
			_BestBetsIds.Add(bestBet.Id, bestBet);
			if (bestBet.Url != null)
			{
				_BestBetsUrls.Add(bestBet.Url, bestBet);
			}
		}
	}

	internal void AddInternal(BestBet bestBet)
	{
		_BestBets.Add(bestBet);
		_BestBetsIds.Add(bestBet.Id, bestBet);
		if (bestBet.Url != null)
		{
			_BestBetsUrls.Add(bestBet.Url, bestBet);
		}
	}

	internal void RemoveInternal(BestBet bestBet)
	{
		int index = IndexOf(bestBet);
		_BestBets.RemoveAt(index);
		_BestBetsIds.Remove(bestBet.Id);
		if (bestBet.Url != null)
		{
			_BestBetsUrls.Remove(bestBet.Url);
		}
	}

	private void ThrowIfReadOnly()
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, GetType().Name);
	}
}
