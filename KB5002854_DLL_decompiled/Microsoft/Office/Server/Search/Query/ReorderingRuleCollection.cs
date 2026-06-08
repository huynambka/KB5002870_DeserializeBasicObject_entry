using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "ReorderingRuleCollection", ServerTypeId = "{B0522938-E1B7-4fc4-A6A8-BD3ED873E614}", CollectionChildItemType = typeof(ReorderingRule))]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReorderingRuleCollection : IEnumerable, ICloneable
{
	[DataMember]
	private List<ReorderingRule> m_elements;

	public int Count => m_elements.Count;

	public ReorderingRule this[int index] => m_elements[index];

	public ReorderingRuleCollection()
	{
		m_elements = new List<ReorderingRule>();
	}

	public IEnumerator GetEnumerator()
	{
		return m_elements.GetEnumerator();
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Add(ReorderingRuleMatchType matchType, string matchValue, int boost)
	{
		ReorderingRule reorderingRule = new ReorderingRule();
		reorderingRule.MatchType = matchType;
		reorderingRule.MatchValue = matchValue;
		reorderingRule.Boost = boost;
		m_elements.Add(reorderingRule);
	}

	public void Add(ReorderingRule rule)
	{
		m_elements.Add(rule);
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Clear()
	{
		m_elements.Clear();
	}

	public object Clone()
	{
		ReorderingRuleCollection reorderingRuleCollection = new ReorderingRuleCollection();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ReorderingRule reorderingRule = (ReorderingRule)enumerator.Current;
				reorderingRuleCollection.Add(reorderingRule.MatchType, reorderingRule.MatchValue, reorderingRule.Boost);
			}
			return reorderingRuleCollection;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ReorderingRule reorderingRule = (ReorderingRule)enumerator.Current;
				stringBuilder.AppendFormat("{0}:{1}:{2} ", reorderingRule.MatchType.ToString(), reorderingRule.MatchValue, reorderingRule.Boost);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return stringBuilder.ToString();
	}

	public void CopyTo(ReorderingRule[] array, int index)
	{
		m_elements.CopyTo(array, index);
	}
}
