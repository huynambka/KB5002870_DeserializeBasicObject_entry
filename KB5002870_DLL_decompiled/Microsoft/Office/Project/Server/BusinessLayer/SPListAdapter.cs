using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPListAdapter : IChangeCollection, IEnumerable<IChange>, IEnumerable
{
	private class ListItemWrapper : IChange
	{
		private readonly SPListItem item;

		private readonly SPChangeType type;

		public SPChangeType ChangeType => type;

		public SPListItem ListItem => item;

		public Guid UniqueId => item.UniqueId;

		internal ListItemWrapper(SPListItem item, SPChangeType type)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			this.item = item;
			this.type = type;
		}
	}

	private readonly SPList list;

	private readonly SPChangeType type = (SPChangeType)1;

	public int Count => list.ItemCount;

	public SPChangeToken LastChangeToken { get; private set; }

	public IChangeCollection NextChanges => SPChangeCollectionAdapter.GetInstanceWithValidatedToken(list, LastChangeToken);

	internal SPListAdapter(SPList list)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		this.list = list;
		LastChangeToken = list.CurrentChangeToken;
	}

	internal SPListAdapter(SPList list, SPChangeType type)
		: this(list)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		this.type = type;
	}

	public IEnumerator<IChange> GetEnumerator()
	{
		return (from item in ((IEnumerable)list.Items).OfType<SPListItem>()
			select new ListItemWrapper(item, type)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
