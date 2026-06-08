using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EntitySet<TEntity> : IList<TEntity>, ICollection<TEntity>, IOrderedQueryable<TEntity>, IQueryable<TEntity>, IEnumerable<TEntity>, IOrderedQueryable, IQueryable, IList, ICollection, IEnumerable, IBaseEntitySet, ICloneable where TEntity : class
{
	[DataMember]
	internal bool Loaded { get; private set; }

	[DataMember]
	private List<TEntity> entities { get; set; }

	internal Func<IEnumerable<TEntity>> Func { get; set; }

	public int Count => Load().Count;

	bool ICollection<TEntity>.IsReadOnly
	{
		get
		{
			ULS.SendTraceTag(6875205u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported EntitySet<TEntity>.IsReadOnly");
			throw new NotImplementedException();
		}
	}

	bool IList.IsReadOnly
	{
		get
		{
			ULS.SendTraceTag(6875206u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported EntitySet<TEntity>.IsReadOnly");
			throw new NotImplementedException();
		}
	}

	Type IQueryable.ElementType => typeof(TEntity);

	Expression IQueryable.Expression
	{
		get
		{
			Expression<Func<IQueryable<TEntity>>> expression = () => Load().AsQueryable();
			return expression.Body;
		}
	}

	IQueryProvider IQueryable.Provider => SPLinqProvider.Singleton;

	public TEntity this[int index]
	{
		get
		{
			return Load()[index];
		}
		set
		{
			if (value == null || !Load().Contains(value))
			{
				RemoveAt(index);
				Insert(index, value);
			}
		}
	}

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			this[index] = (TEntity)value;
		}
	}

	bool IList.IsFixedSize
	{
		get
		{
			ULS.SendTraceTag(6875209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported EntitySety<TEntity>.IsFixedSize");
			throw new NotImplementedException();
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			ULS.SendTraceTag(6875210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported EntitySet<TEntity>.IsSynchronized");
			throw new NotImplementedException();
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			ULS.SendTraceTag(6875211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not supported EntitySet<TEntity>.SyncRoot");
			throw new NotImplementedException();
		}
	}

	bool IBaseEntitySet.Loaded => Loaded;

	public event EventHandler OnChanged;

	public event EventHandler OnChanging;

	public event EventHandler<AssociationChangedEventArgs<TEntity>> OnSync;

	private List<TEntity> Load()
	{
		if (!Loaded)
		{
			if (Func == null)
			{
				entities = new List<TEntity>();
			}
			else
			{
				entities = new List<TEntity>(Func());
			}
			Loaded = true;
		}
		return entities;
	}

	public void Assign(IEnumerable<TEntity> entities)
	{
		Assign(entities, fireEvents: true);
	}

	internal void Assign(IEnumerable<TEntity> entities, bool fireEvents)
	{
		bool flag = false;
		List<TEntity> list = ((entities == null) ? new List<TEntity>() : new List<TEntity>(entities));
		List<TEntity> list2 = null;
		List<TEntity> list3 = null;
		TEntity[] array = Load().ToArray();
		foreach (TEntity val in array)
		{
			if (list.Contains(val))
			{
				continue;
			}
			try
			{
				if (fireEvents && !flag && this.OnChanging != null)
				{
					flag = true;
					this.OnChanging(this, null);
				}
				Remove(val, fireEvents: false);
				if (list3 == null)
				{
					list3 = new List<TEntity>();
				}
				list3.Add(val);
			}
			catch (Exception ex)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875201u), ex);
				foreach (TEntity item in list3)
				{
					Add(item, fireEvents: false);
				}
				throw;
			}
		}
		foreach (TEntity item2 in list)
		{
			if (Load().Contains(item2))
			{
				continue;
			}
			try
			{
				if (fireEvents && !flag && this.OnChanging != null)
				{
					flag = true;
					this.OnChanging(this, null);
				}
				Add(item2, fireEvents: false);
				if (list2 == null)
				{
					list2 = new List<TEntity>();
				}
				list2.Add(item2);
			}
			catch (Exception ex2)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875202u), ex2);
				foreach (TEntity item3 in list2)
				{
					Remove(item3, fireEvents: false);
				}
				throw;
			}
		}
		if (fireEvents && flag && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public void Add(TEntity entity)
	{
		Add(entity, fireEvents: true);
	}

	int IList.Add(object value)
	{
		ULS.SendTraceTag(6875203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Add is not supported");
		throw new NotImplementedException();
	}

	internal void Add(TEntity entity, bool fireEvents)
	{
		Insert(Load().Count(), entity, fireEvents);
	}

	public void Clear()
	{
		bool flag = false;
		List<TEntity> list = null;
		TEntity[] array = Load().ToArray();
		foreach (TEntity val in array)
		{
			try
			{
				if (!flag && this.OnChanging != null)
				{
					flag = true;
					this.OnChanging(this, null);
				}
				Remove(val, fireEvents: false);
				if (list == null)
				{
					list = new List<TEntity>();
				}
				list.Add(val);
			}
			catch (Exception ex)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875204u), ex);
				foreach (TEntity item in list)
				{
					Add(item, fireEvents: false);
				}
				throw;
			}
		}
		if (flag && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public bool Contains(TEntity entity)
	{
		return Load().Contains(entity);
	}

	public bool Contains(object value)
	{
		return Contains((TEntity)value);
	}

	public void CopyTo(TEntity[] array, int arrayIndex)
	{
		Load().CopyTo(array, arrayIndex);
	}

	public void CopyTo(Array array, int index)
	{
		Load().ToArray().CopyTo(array, index);
	}

	public bool Remove(TEntity entity)
	{
		return Remove(entity, fireEvents: true);
	}

	public void Remove(object value)
	{
		Remove((TEntity)value);
	}

	internal bool Remove(TEntity entity, bool fireEvents)
	{
		int num = IndexOf(entity);
		if (-1 == num)
		{
			return false;
		}
		RemoveAt(num, fireEvents);
		return true;
	}

	public IEnumerator<TEntity> GetEnumerator()
	{
		return Load().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Load().GetEnumerator();
	}

	public int IndexOf(TEntity entity)
	{
		return Load().IndexOf(entity);
	}

	public int IndexOf(object value)
	{
		return IndexOf((TEntity)value);
	}

	public void Insert(int index, TEntity item)
	{
		Insert(index, item, fireEvents: true);
	}

	void IList.Insert(int index, object item)
	{
		Insert(index, (TEntity)item, fireEvents: true);
	}

	internal void Insert(int index, TEntity entity, bool fireEvents)
	{
		if (entity != null && Load().Contains(entity))
		{
			return;
		}
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		Load().Insert(index, entity);
		if (entity != null && this.OnSync != null)
		{
			try
			{
				this.OnSync(this, new AssociationChangedEventArgs<TEntity>(entity, AssociationChangedState.Added));
			}
			catch (Exception ex)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875207u), ex);
				Load().RemoveAt(index);
				throw;
			}
		}
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	public void RemoveAt(int index)
	{
		RemoveAt(index, fireEvents: true);
	}

	internal void RemoveAt(int index, bool fireEvents)
	{
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		TEntity val = Load()[index];
		Load().RemoveAt(index);
		if (val != null && this.OnSync != null)
		{
			try
			{
				this.OnSync(this, new AssociationChangedEventArgs<TEntity>(val, AssociationChangedState.Removed));
			}
			catch (Exception ex)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875208u), ex);
				Load().Insert(index, val);
				throw;
			}
		}
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext context)
	{
		Load();
	}

	IEnumerable<object> IBaseEntitySet.GetUntypedEntities()
	{
		return Load().AsEnumerable<object>();
	}

	void IBaseEntitySet.SetUntypedEntities(IEnumerable<object> entities, bool fireEvents)
	{
		Assign(entities?.Cast<TEntity>(), fireEvents);
	}

	bool IBaseEntitySet.RemoveUntypedEntity(object entity, bool fireEvents)
	{
		return Remove((TEntity)entity, fireEvents);
	}

	void IBaseEntitySet.AddUntypedEntity(object entity, bool fireEvents)
	{
		Add((TEntity)entity, fireEvents);
	}

	public object Clone()
	{
		EntitySet<TEntity> entitySet = new EntitySet<TEntity>();
		if (Loaded)
		{
			entitySet.entities = new List<TEntity>(entities);
		}
		entitySet.Loaded = Loaded;
		entitySet.Func = Func;
		return entitySet;
	}
}
