using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleConditionCollection : CollectionBase, ICollection<EcmDocumentRouterRuleCondition>, IEnumerable<EcmDocumentRouterRuleCondition>, IEnumerable
{
	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public static bool IsSynchronized => false;

	public EcmDocumentRouterRuleCondition this[int index]
	{
		get
		{
			return (EcmDocumentRouterRuleCondition)((IList)this)[index];
		}
		set
		{
			((IList)this)[index] = value;
		}
	}

	public static object SyncRoot => null;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public new IEnumerator GetEnumerator()
	{
		return base.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(EcmDocumentRouterRuleCondition condition)
	{
		base.List.Add(condition);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Remove(int index)
	{
		if (index > base.Count - 1 || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		base.List.RemoveAt(index);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(EcmDocumentRouterRuleCondition condition)
	{
		for (int i = 0; i < base.Count; i++)
		{
			if (this[i] == condition)
			{
				Remove(i);
				return true;
			}
		}
		return false;
	}

	IEnumerator<EcmDocumentRouterRuleCondition> IEnumerable<EcmDocumentRouterRuleCondition>.GetEnumerator()
	{
		return GetEnumerator() as IEnumerator<EcmDocumentRouterRuleCondition>;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(EcmDocumentRouterRuleCondition value)
	{
		return ((IList)this).Contains((object)value);
	}

	public void Insert(int index, EcmDocumentRouterRuleCondition value)
	{
		((IList)this).Insert(index, (object)value);
	}

	public int IndexOf(EcmDocumentRouterRuleCondition value)
	{
		return ((IList)this).IndexOf((object)value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(EcmDocumentRouterRuleCondition[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}
}
