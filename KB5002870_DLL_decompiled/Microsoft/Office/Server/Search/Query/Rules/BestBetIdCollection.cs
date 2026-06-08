using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BestBetIdCollection : OrderedCollectionBase<Guid>
{
	private const int MaxBestBetsInCollection = 10;

	private AssignBestBetsAction _Parent;

	private QueryRule _ParentRule;

	internal QueryRule ParentRule
	{
		get
		{
			return _ParentRule;
		}
		set
		{
			_ParentRule = value;
		}
	}

	internal AssignBestBetsAction Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (_Parent != null)
			{
				_ParentRule = _Parent.Parent;
			}
		}
	}

	public override bool IsReadOnly
	{
		get
		{
			if (ParentRule != null)
			{
				return ParentRule.IsReadOnly;
			}
			return false;
		}
	}

	internal BestBetIdCollection(AssignBestBetsAction parent)
		: this()
	{
		_Parent = parent;
		if (_Parent != null)
		{
			_ParentRule = parent.Parent;
		}
	}

	internal BestBetIdCollection()
		: base(int.MaxValue)
	{
	}

	public override bool Contains(Guid bestBetId)
	{
		return _OrderedItems.Contains(bestBetId);
	}

	public IEnumerable<BestBet> GetBestBetsFromIds()
	{
		List<BestBet> list = new List<BestBet>();
		if (ParentRule != null && ParentRule.Manager != null)
		{
			BestBetCollection bestBets = ParentRule.Manager.GetBestBets(new SearchObjectFilter(ParentRule.Owner));
			bestBets.Owner.GetContextFrom(ParentRule.Owner);
			foreach (Guid orderedItem in _OrderedItems)
			{
				if (bestBets != null && bestBets.Contains(orderedItem))
				{
					BestBet bestBet = bestBets[orderedItem];
					bestBet.Consumer.GetContextFrom(ParentRule.Owner);
					bestBet.Owner.GetContextFrom(ParentRule.Owner);
					bestBet.Parent = bestBets;
					list.Add(bestBet);
				}
			}
		}
		return list;
	}

	public new void Add(Guid item)
	{
		OnPreChange();
		AddInternal(item);
		OnAfterChange();
	}

	protected override void OnPreChange()
	{
		if (ParentRule != null)
		{
			ParentRule.OnPreChange(GetType().Name);
		}
	}

	protected override void OnAfterChange()
	{
		if (ParentRule != null)
		{
			ParentRule.OnAfterChange();
		}
	}

	protected override void OnPreAddInternal(Guid item)
	{
		base.OnPreAddInternal(item);
		if (base.Count > 10)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.PromotedResults_CollectionIsFull), 10));
		}
	}
}
