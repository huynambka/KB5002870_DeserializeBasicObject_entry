using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

public class DynamicCollection<T> : Collection<T>
{
	public event EventHandler<DynamicEventArgs<T>> ClearedItems;

	public event EventHandler<DynamicEventArgs<T>> ClearingItems;

	public event EventHandler<DynamicEventArgs<T>> InsertedItem;

	public event EventHandler<DynamicEventArgs<T>> InsertingItem;

	public event EventHandler<DynamicEventArgs<T>> RemovedItem;

	public event EventHandler<DynamicEventArgs<T>> RemovingItem;

	public event EventHandler<DynamicEventArgs<T>> UpdatedItem;

	public event EventHandler<DynamicEventArgs<T>> UpdatingItem;

	public DynamicCollection()
	{
	}

	public DynamicCollection(IList<T> list)
		: base(list)
	{
	}

	protected virtual void OnClearedItems(DynamicEventArgs<T> e)
	{
		this.ClearedItems?.Invoke(this, e);
	}

	protected virtual void OnClearingItems(DynamicEventArgs<T> e)
	{
		this.ClearingItems?.Invoke(this, e);
	}

	protected virtual void OnInsertedItem(DynamicEventArgs<T> e)
	{
		this.InsertedItem?.Invoke(this, e);
	}

	protected virtual void OnInsertingItem(DynamicEventArgs<T> e)
	{
		this.InsertingItem?.Invoke(this, e);
	}

	protected virtual void OnRemovedItem(DynamicEventArgs<T> e)
	{
		this.RemovedItem?.Invoke(this, e);
	}

	protected virtual void OnRemovingItem(DynamicEventArgs<T> e)
	{
		this.RemovingItem?.Invoke(this, e);
	}

	protected virtual void OnUpdatedItem(DynamicEventArgs<T> e)
	{
		this.UpdatedItem?.Invoke(this, e);
	}

	protected virtual void OnUpdatingItem(DynamicEventArgs<T> e)
	{
		this.UpdatingItem?.Invoke(this, e);
	}

	public new virtual void Add(T item)
	{
		InsertItem(base.Count, item);
	}

	protected override void ClearItems()
	{
		OnClearingItems(new DynamicEventArgs<T>());
		base.ClearItems();
		OnClearedItems(new DynamicEventArgs<T>());
	}

	protected override void InsertItem(int itemIndex, T item)
	{
		OnInsertingItem(new DynamicEventArgs<T>(itemIndex, item));
		base.InsertItem(itemIndex, item);
		OnInsertedItem(new DynamicEventArgs<T>(itemIndex, item));
	}

	protected override void RemoveItem(int itemIndex)
	{
		RemoveItem(itemIndex, base[itemIndex]);
	}

	protected virtual void RemoveItem(int itemIndex, T item)
	{
		OnRemovingItem(new DynamicEventArgs<T>(itemIndex, item));
		base.RemoveItem(itemIndex);
		OnRemovedItem(new DynamicEventArgs<T>(item));
	}

	protected override void SetItem(int itemIndex, T item)
	{
		OnUpdatingItem(new DynamicEventArgs<T>(itemIndex, item));
		base.SetItem(itemIndex, item);
		OnUpdatedItem(new DynamicEventArgs<T>(itemIndex, item));
	}
}
