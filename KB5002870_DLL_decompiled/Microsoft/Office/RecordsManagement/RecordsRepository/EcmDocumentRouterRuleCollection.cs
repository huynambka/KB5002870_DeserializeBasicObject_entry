using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public class EcmDocumentRouterRuleCollection : ICollection<EcmDocumentRouterRule>, IEnumerable<EcmDocumentRouterRule>, IEnumerable
{
	private EcmDocumentRoutingWeb edrWeb;

	private bool forCaching;

	private bool rulesPopulated;

	private List<EcmDocumentRouterRule> rules = new List<EcmDocumentRouterRule>(1000);

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return forCaching;
		}
	}

	public EcmDocumentRouterRule this[int index]
	{
		get
		{
			EnsureRulesPopulated();
			return rules[index];
		}
		set
		{
			if (IsReadOnly)
			{
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			EnsureRulesPopulated();
			rules[index] = value;
		}
	}

	public int Count
	{
		get
		{
			EnsureRulesPopulated();
			return rules.Count;
		}
	}

	internal EcmDocumentRouterRuleCollection(EcmDocumentRoutingWeb edrWeb, bool forCaching)
	{
		if (edrWeb == null)
		{
			throw new ArgumentNullException("edrWeb");
		}
		this.edrWeb = edrWeb;
		this.forCaching = forCaching;
		if (forCaching)
		{
			EnsureRulesPopulated();
			this.edrWeb = null;
		}
	}

	private void EnsureRulesPopulated()
	{
		if (!rulesPopulated)
		{
			if (edrWeb == null)
			{
				throw new InvalidOperationException("edrWeb");
			}
			rules.Clear();
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(edrWeb.RoutingRuleList, delegate(SPListItem item)
			{
				EcmDocumentRouterRule item2 = new EcmDocumentRouterRule(item, forCaching);
				rules.Add(item2);
			}, (SPListItem item, Exception e) => false);
			rulesPopulated = true;
		}
	}

	public EcmDocumentRouterRule CreateRule()
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException();
		}
		EcmDocumentRouterRule ecmDocumentRouterRule = new EcmDocumentRouterRule(edrWeb.ContextWeb);
		ecmDocumentRouterRule.Update();
		Add(ecmDocumentRouterRule);
		return ecmDocumentRouterRule;
	}

	public EcmDocumentRouterRule CreateRuleCopy(EcmDocumentRouterRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (IsReadOnly)
		{
			throw new InvalidOperationException();
		}
		EcmDocumentRouterRule ecmDocumentRouterRule = rule.Copy();
		Add(ecmDocumentRouterRule);
		return ecmDocumentRouterRule;
	}

	public bool IsTargetLibrary(string libraryUrl)
	{
		using (IEnumerator<EcmDocumentRouterRule> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EcmDocumentRouterRule current = enumerator.Current;
				if (!current.RouteToExternalLocation && current.TargetPath.StartsWith(libraryUrl, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<EcmDocumentRouterRule>)this).GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(EcmDocumentRouterRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (IsReadOnly)
		{
			throw new InvalidOperationException();
		}
		if (rule.SPListItemID == 0)
		{
			rule.Update();
		}
		rules.Add(rule);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(EcmDocumentRouterRule rule)
	{
		EnsureRulesPopulated();
		return rules.Contains(rule);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(EcmDocumentRouterRule[] array, int index)
	{
		EnsureRulesPopulated();
		rules.CopyTo(array, index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<EcmDocumentRouterRule> GetEnumerator()
	{
		EnsureRulesPopulated();
		return rules.GetEnumerator();
	}

	public void RemoveAt(int index)
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException();
		}
		if (index > Count - 1 || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		EcmDocumentRouterRule ecmDocumentRouterRule = this[index];
		ecmDocumentRouterRule.Delete();
		rules.RemoveAt(index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(EcmDocumentRouterRule rule)
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException();
		}
		EnsureRulesPopulated();
		for (int i = 0; i < Count; i++)
		{
			if (this[i] == rule)
			{
				RemoveAt(i);
				return true;
			}
		}
		return false;
	}
}
