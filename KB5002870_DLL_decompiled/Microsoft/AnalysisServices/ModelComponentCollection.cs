using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Guid("74BB3312-550A-4f1f-BECF-80422AC163C6")]
public abstract class ModelComponentCollection : IModelComponentCollection, IList, ICollection, IEnumerable, IOnDemandLoadableCollection
{
	private IModelComponent parent;

	private StringCollection keys = new StringCollection();

	private Hashtable values = new Hashtable();

	private bool loaded;

	private int blockCount;

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public IModelComponent Parent => parent;

	public int Count
	{
		get
		{
			EnsureLoaded();
			return keys.Count;
		}
	}

	protected abstract Type ItemsType { get; }

	public bool IsSynchronized
	{
		get
		{
			EnsureLoaded();
			if (keys.IsSynchronized)
			{
				return values.IsSynchronized;
			}
			return false;
		}
	}

	public object SyncRoot => this;

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	protected IModelComponent this[int index]
	{
		get
		{
			EnsureLoaded();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
			}
			object obj = values[keys[index]];
			IModelComponent modelComponent = ResolvePotentialLink(obj);
			if (obj != modelComponent)
			{
				object key = keys[index];
				values[key] = modelComponent;
			}
			return modelComponent;
		}
	}

	protected IHostOnDemandLoader DemandLoadingService => GetHostService(typeof(IHostOnDemandLoader)) as IHostOnDemandLoader;

	bool IOnDemandLoadableCollection.Loaded
	{
		get
		{
			if (Preloadable)
			{
				return loaded;
			}
			return true;
		}
		set
		{
			if (Preloadable)
			{
				loaded = value;
				return;
			}
			throw new InvalidOperationException();
		}
	}

	protected virtual bool Preloadable => false;

	public event CollectionChangeEventHandler CollectionChanging;

	public event CollectionChangeEventHandler CollectionChanged;

	int IList.Add(object value)
	{
		return Add(value as ModelComponent);
	}

	void IList.Clear()
	{
		Clear();
	}

	bool IList.Contains(object value)
	{
		return Contains(value as IModelComponent);
	}

	int IList.IndexOf(object value)
	{
		return IndexOf(value as IModelComponent);
	}

	void IList.Insert(int index, object value)
	{
		Insert(index, value as ModelComponent);
	}

	void IList.Remove(object value)
	{
		Remove(value as IModelComponent);
	}

	void IList.RemoveAt(int index)
	{
		RemoveAt(index);
	}

	protected ModelComponentCollection(IModelComponent parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		this.parent = parent;
	}

	internal virtual void OnItemAdding(IModelComponent item)
	{
	}

	internal virtual void OnItemAdded(IModelComponent item)
	{
	}

	protected IModelComponent GetItem(string key, bool throwIfNotFound, string keyPropertyName)
	{
		if (key == null)
		{
			if (throwIfNotFound)
			{
				throw Utils.CreateItemNotFoundException(key, keyPropertyName, ItemsType.Name);
			}
			return null;
		}
		EnsureLoaded();
		string text = key.ToLower(CultureInfo.InvariantCulture);
		object obj = values[text];
		if (obj == null)
		{
			if (throwIfNotFound)
			{
				throw Utils.CreateItemNotFoundException(key, keyPropertyName, ItemsType.Name);
			}
			return null;
		}
		IModelComponent modelComponent = ResolvePotentialLink(obj);
		if (obj != modelComponent)
		{
			keys.IndexOf(text);
			values[text] = modelComponent;
		}
		return modelComponent;
	}

	public virtual bool CanAdd(ModelComponent item, out string error)
	{
		if (item == null)
		{
			error = SR.Collections_CannotAddANullItem;
			return false;
		}
		if (!ItemsType.IsAssignableFrom(item.GetType()))
		{
			error = SR.Collections_AddingObjectOfInvalidType(item.GetType().Name);
			return false;
		}
		if (Contains(item))
		{
			error = SR.Collections_ItemAlreadyExists;
			return false;
		}
		if (item.KeyForCollection == null)
		{
			error = SR.Collections_KeyPropertyNotDefined;
			return false;
		}
		if (Contains(item.KeyForCollection))
		{
			error = SR.Collections_KeyIsNotUniqueException(item.KeyForCollection, ItemsType.Name);
			return false;
		}
		error = null;
		return true;
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	protected IModelComponent AddNew(string name, string key, Type type)
	{
		if (Contains(key))
		{
			throw new InvalidOperationException(SR.Collections_KeyIsNotUniqueException(key, ItemsType.Name));
		}
		IModelComponent modelComponent = (IModelComponent)Activator.CreateInstance(type, name, key);
		Add(modelComponent as ModelComponent);
		return modelComponent;
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	protected IModelComponent AddNew(string key, Type type)
	{
		return AddNew(key, key, type);
	}

	protected internal virtual int Add(ModelComponent item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return Add(item.KeyForCollection, item);
	}

	protected internal virtual int Add(ModelComponent item, bool updateDependents)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return Add(item.KeyForCollection, item, updateDependents);
	}

	protected int Add(string key, IModelComponent item, bool updateDependents)
	{
		Insert(item, key, Count, updateDependents);
		return Count - 1;
	}

	protected int Add(string key, IModelComponent item)
	{
		Insert(item, key, Count);
		return Count - 1;
	}

	protected internal virtual void Insert(int index, ModelComponent item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		Insert(item, item.KeyForCollection, index);
	}

	protected void Insert(IModelComponent item, string key, int index)
	{
		Insert(item, key, index, updateDependents: true);
	}

	protected void Insert(IModelComponent item, string key, int index, bool updateDependents)
	{
		EnsureLoaded();
		if (index < 0 || index > Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		string error = null;
		if (!CanAdd((ModelComponent)item, out error))
		{
			throw new InvalidOperationException(error);
		}
		_ = Count;
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		string text = key.ToLower(CultureInfo.InvariantCulture);
		if (Contains(text))
		{
			throw new InvalidOperationException(SR.Collections_KeyIsNotUniqueException(key, ItemsType.Name));
		}
		OnItemAdding(item);
		if (this.CollectionChanging != null)
		{
			this.CollectionChanging(this, new AddEventArgs(item, index));
		}
		IModelComponentCollection owningCollection = item.OwningCollection;
		if (item.OwningCollection != null)
		{
			item.OwningCollection.Remove(item);
		}
		item.OwningCollection = this;
		values.Add(text, item);
		keys.Insert(index, text);
		bool flag = true;
		IHostMaterializationService hostMaterializationService = (IHostMaterializationService)GetHostService(typeof(IHostMaterializationService));
		if (hostMaterializationService != null)
		{
			try
			{
				hostMaterializationService.MaterializeComponent(item, this);
				flag = !hostMaterializationService.SitingBlocked;
			}
			catch
			{
				values.Remove(text);
				keys.RemoveAt(index);
				item.OwningCollection = null;
				if (owningCollection != null && owningCollection is ModelComponentCollection && item is ModelComponent)
				{
					((ModelComponentCollection)owningCollection).Add((ModelComponent)item);
				}
				throw;
			}
		}
		IModelComponent modelComponent = item.Parent;
		if (flag && item.Site == null && modelComponent != null)
		{
			ISite site = modelComponent.Site;
			if (site != null && site.Container != null)
			{
				try
				{
					site.Container.Add(item);
				}
				catch
				{
					values.Remove(text);
					keys.RemoveAt(index);
					item.OwningCollection = null;
					if (owningCollection != null && owningCollection is ModelComponentCollection && item is ModelComponent)
					{
						((ModelComponentCollection)owningCollection).Add((ModelComponent)item);
					}
					throw;
				}
			}
		}
		if (updateDependents && item is ModelComponent modelComponent2)
		{
			modelComponent2.AfterInsert(index);
		}
		if (item.Site != null)
		{
			((ModelComponent)item).AddToContainer(item.Site.Container);
		}
		OnItemAdded(item);
		if (this.CollectionChanged != null)
		{
			this.CollectionChanged(this, new AddEventArgs(item, index));
		}
	}

	private IModelComponent ResolvePotentialLink(object obj)
	{
		return (IModelComponent)obj;
	}

	internal IModelComponent Move(int fromIndex, int toIndex)
	{
		EnsureLoaded();
		int count = Count;
		if (fromIndex < 0 || fromIndex >= count)
		{
			throw new ArgumentOutOfRangeException("fromIndex");
		}
		if (toIndex < 0 || toIndex >= count)
		{
			throw new ArgumentOutOfRangeException("toIndex");
		}
		object obj = values[keys[fromIndex]];
		if (fromIndex == toIndex)
		{
			return (IModelComponent)obj;
		}
		if (this.CollectionChanging != null)
		{
			this.CollectionChanging(this, new MoveEventArgs(obj, fromIndex, toIndex));
		}
		string value = keys[fromIndex];
		if (fromIndex < toIndex)
		{
			for (int i = fromIndex + 1; i <= toIndex; i++)
			{
				keys[i - 1] = keys[i];
			}
		}
		else
		{
			for (int num = fromIndex - 1; num >= toIndex; num--)
			{
				keys[num + 1] = keys[num];
			}
		}
		keys[toIndex] = value;
		if (obj is ModelComponent modelComponent)
		{
			modelComponent.AfterMove(fromIndex, toIndex);
		}
		if (this.CollectionChanged != null)
		{
			this.CollectionChanged(this, new MoveEventArgs(obj, fromIndex, toIndex));
		}
		return (IModelComponent)obj;
	}

	internal IModelComponent Move(string key, int toIndex)
	{
		EnsureLoaded();
		return Move(keys.IndexOf(key.ToLower(CultureInfo.InvariantCulture)), toIndex);
	}

	internal void Move(IModelComponent item, int toIndex)
	{
		EnsureLoaded();
		Move(IndexOf(item), toIndex);
	}

	public void RemoveAt(int index)
	{
		RemoveAt(index, cleanUp: true);
	}

	public void RemoveAt(int index, bool cleanUp)
	{
		EnsureLoaded();
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		string key = keys[index];
		object obj = values[key];
		if (this.CollectionChanging != null)
		{
			this.CollectionChanging(this, new RemoveEventArgs(obj, index));
		}
		ModelComponent modelComponent = obj as ModelComponent;
		modelComponent?.BeforeRemove(cleanUp);
		if (obj is IModelComponent)
		{
			IContainer container = ((IModelComponent)obj).Site?.Container;
			IContainer container2 = ((parent != null) ? parent.Site : null)?.Container;
			if (container != null && container == container2)
			{
				container.Remove((IComponent)obj);
			}
		}
		values.Remove(key);
		if (obj is IModelComponent)
		{
			((IModelComponent)obj).OwningCollection = null;
		}
		((IHostMaterializationService)GetHostService(typeof(IHostMaterializationService)))?.DematerializeComponent((IComponent)obj, this);
		keys.RemoveAt(index);
		if (cleanUp)
		{
			modelComponent?.AfterRemove(this);
		}
		if (this.CollectionChanged != null)
		{
			this.CollectionChanged(this, new RemoveEventArgs(obj, index));
		}
	}

	internal void Remove(string key, bool cleanUp)
	{
		string value = key.ToLower(CultureInfo.InvariantCulture);
		EnsureLoaded();
		int num = keys.IndexOf(value);
		if (num != -1)
		{
			RemoveAt(num, cleanUp);
		}
	}

	internal void Remove(string key, bool cleanUp, bool throwIfNotFound)
	{
		Remove(key, cleanUp);
	}

	internal void Remove(IModelComponent item, bool cleanUp)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		EnsureLoaded();
		int num = IndexOf(item);
		if (num != -1)
		{
			RemoveAt(num, cleanUp);
		}
	}

	protected internal void Remove(IModelComponent item)
	{
		Remove(item, cleanUp: true);
	}

	void IModelComponentCollection.Remove(IModelComponent item)
	{
		Remove(item);
	}

	void IModelComponentCollection.Remove(IModelComponent item, bool cleanUp)
	{
		Remove(item, cleanUp);
	}

	public void Clear()
	{
		Clear(cleanUp: true);
	}

	internal void Clear(bool cleanUp)
	{
		EnsureLoaded();
		for (int num = Count - 1; num >= 0; num--)
		{
			RemoveAt(num, cleanUp);
		}
	}

	protected int IndexOf(string key)
	{
		EnsureLoaded();
		return keys.IndexOf(key.ToLower(CultureInfo.InvariantCulture));
	}

	protected int IndexOf(IModelComponent item)
	{
		EnsureLoaded();
		foreach (DictionaryEntry value in values)
		{
			if (value.Value == item)
			{
				return keys.IndexOf((string)value.Key);
			}
		}
		return -1;
	}

	protected bool Contains(string key)
	{
		EnsureLoaded();
		if (key != null)
		{
			return values.Contains(key.ToLower(CultureInfo.InvariantCulture));
		}
		return false;
	}

	protected bool Contains(IModelComponent item)
	{
		EnsureLoaded();
		return values.ContainsValue(item);
	}

	bool IModelComponentCollection.Contains(IModelComponent item)
	{
		return Contains(item);
	}

	public IEnumerator GetEnumerator()
	{
		EnsureLoaded();
		return new ModelComponentEnumerator(keys, values);
	}

	protected internal void ChangeKey(string oldKey, string newKey)
	{
		EnsureLoaded();
		string text = oldKey.ToLower(CultureInfo.InvariantCulture);
		string text2 = newKey.ToLower(CultureInfo.InvariantCulture);
		int num = keys.IndexOf(text);
		object obj = values[text];
		object item = GetItem(newKey, throwIfNotFound: false, null);
		if (num == -1 || obj == null)
		{
			throw new ArgumentOutOfRangeException("oldKey");
		}
		if (item != null && item != obj)
		{
			throw new InvalidOperationException(SR.Collections_KeyIsNotUniqueException(newKey, ItemsType.Name));
		}
		keys[num] = text2;
		values.Remove(text);
		values.Add(text2, obj);
	}

	internal object GetHostService(Type serviceType)
	{
		object obj = null;
		for (IModelComponent modelComponent = Parent; modelComponent != null; modelComponent = modelComponent.Parent)
		{
			IHostableComponent hostableComponent = modelComponent as IHostableComponent;
			if (modelComponent != null)
			{
				IServiceProvider host = hostableComponent.Host;
				if (host != null)
				{
					obj = host.GetService(serviceType);
					if (obj != null)
					{
						break;
					}
				}
			}
		}
		if (obj == null)
		{
			return null;
		}
		return obj;
	}

	public void CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (array.Rank != 1 || Count > array.Length - index)
		{
			throw new ArgumentException(SR.Collections_InvalidIndex);
		}
		EnsureLoaded();
		int num = 0;
		int count = Count;
		while (num < count)
		{
			array.SetValue(this[num], index);
			num++;
			index++;
		}
	}

	internal void CopyTo(ModelComponentCollection dest)
	{
		EnsureLoaded();
		if (dest == null)
		{
			throw new ArgumentNullException("dest");
		}
		if (dest == this)
		{
			return;
		}
		if (dest.GetType() != GetType())
		{
			throw new InvalidOperationException();
		}
		dest.Clear(cleanUp: false);
		int i = 0;
		for (int count = Count; i < count; i++)
		{
			if (this[i] is ICloneable cloneable)
			{
				dest.Add(cloneable.Clone() as ModelComponent);
			}
		}
	}

	int IOnDemandLoadableCollection.BlockOnDemandLoad(bool block)
	{
		if (!block)
		{
			return --blockCount;
		}
		return ++blockCount;
	}

	protected void EnsureLoaded()
	{
		if (!((IOnDemandLoadableCollection)this).Loaded && blockCount == 0)
		{
			IHostOnDemandLoader demandLoadingService = DemandLoadingService;
			if (demandLoadingService != null)
			{
				demandLoadingService.LoadCollectionOnDemand(this, Parent);
			}
			else
			{
				loaded = true;
			}
		}
	}
}
