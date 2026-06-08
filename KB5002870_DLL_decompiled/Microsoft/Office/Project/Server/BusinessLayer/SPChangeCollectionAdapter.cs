using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPChangeCollectionAdapter : IChangeCollection, IEnumerable<IChange>, IEnumerable
{
	private class ChangeItemWrapper : IChange
	{
		private readonly SPChangeItem _item;

		private readonly SPList _list;

		public SPChangeType ChangeType => ((SPChange)_item).ChangeType;

		public SPListItem ListItem
		{
			get
			{
				try
				{
					return _list.GetItemByUniqueId(_item.UniqueId);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
		}

		public Guid UniqueId => _item.UniqueId;

		internal ChangeItemWrapper(SPChangeItem item, SPList list)
		{
			_item = item;
			_list = list;
		}
	}

	private const int TP_E_CHANGE_TOKEN_INCORRECT_SCOPE = -2130575173;

	private const int TP_E_CHANGE_TOKEN_TOO_EARLY = -2130575172;

	private readonly SPChangeCollection _changes;

	private readonly SPList _list;

	public int Count => ((IEnumerable)_changes).OfType<SPChangeItem>().Count();

	public SPChangeToken LastChangeToken => _changes.LastChangeToken;

	public IChangeCollection NextChanges => GetInstanceWithValidatedToken(_list, LastChangeToken);

	public static IChangeCollection GetInstanceWithUnvalidatedToken(SPList list, SPChangeToken startToken)
	{
		//IL_0019: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		try
		{
			return GetInstanceWithValidatedToken(list, startToken);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575173)
			{
				return new SPChangeCollectionAdapter(list, list.GetChanges());
			}
			if (ex2.ErrorCode == -2130575172)
			{
				return new SPListAdapter(list, (SPChangeType)2);
			}
			throw;
		}
	}

	public static IChangeCollection GetInstanceWithValidatedToken(SPList list, SPChangeToken startToken)
	{
		return new SPChangeCollectionAdapter(list, list.GetChanges(startToken));
	}

	private SPChangeCollectionAdapter(SPList list, SPChangeCollection changes)
	{
		_changes = changes;
		_list = list;
	}

	public IEnumerator<IChange> GetEnumerator()
	{
		return (from item in ((IEnumerable)_changes).OfType<SPChangeItem>()
			select new ChangeItemWrapper(item, _list)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
