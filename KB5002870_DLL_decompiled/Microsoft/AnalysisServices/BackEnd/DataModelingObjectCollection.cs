using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingObjectCollection<T> : Collection<T>, IDataModelingObjectCollection<T>, ICollection<T>, IEnumerable<T>, IEnumerable where T : class, IDataModelingObject
{
	private DataModelingSandbox sandbox;

	private EventHandler<PropertyValueChangedEventArgs> propertyChangedEventHandler;

	private int suspendedUpdateNestedCalls;

	private bool pendingWriteToServer;

	private bool loading;

	public T this[string name]
	{
		get
		{
			try
			{
				return this.First((T item) => string.CompareOrdinal(item.Name, name) == 0);
			}
			catch (InvalidOperationException)
			{
				return null;
			}
		}
	}

	public DataModelingSandbox Sandbox => sandbox;

	protected DataModelingObjectCollection(DataModelingSandbox inputSandbox)
	{
		sandbox = inputSandbox;
		propertyChangedEventHandler = object_PropertyChanged;
	}

	public virtual void SuspendUpdate()
	{
		suspendedUpdateNestedCalls++;
	}

	public virtual void ResumeUpdate()
	{
		ResumeUpdateInternal();
	}

	public bool Contains(string name)
	{
		return this.Any((T item) => string.CompareOrdinal(item.Name, name) == 0);
	}

	public bool TryGetObject(string name, out T dataModelingObject)
	{
		dataModelingObject = this.FirstOrDefault((T item) => string.CompareOrdinal(item.Name, name) == 0);
		return dataModelingObject != null;
	}

	public bool Remove(string name)
	{
		if (TryGetObject(name, out var dataModelingObject))
		{
			return Remove(dataModelingObject);
		}
		return false;
	}

	public void ResumeUpdate(SandboxUpdateOptions updateOptions)
	{
		if (suspendedUpdateNestedCalls == 0)
		{
			throw new InvalidOperationException();
		}
		suspendedUpdateNestedCalls--;
		if (suspendedUpdateNestedCalls == 0 && pendingWriteToServer)
		{
			pendingWriteToServer = false;
			WriteToServer(updateOptions == SandboxUpdateOptions.Default);
		}
	}

	internal void ResumeUpdateInternal()
	{
		if (suspendedUpdateNestedCalls == 0)
		{
			throw new InvalidOperationException();
		}
		suspendedUpdateNestedCalls--;
		if (suspendedUpdateNestedCalls == 0 && pendingWriteToServer)
		{
			pendingWriteToServer = false;
			WriteToServer(updateAmo: true);
		}
	}

	protected void Load()
	{
		loading = true;
		suspendedUpdateNestedCalls = 1;
		Clear();
		foreach (T item in ReadFromServer())
		{
			Add(item);
		}
		suspendedUpdateNestedCalls = 0;
		pendingWriteToServer = false;
		loading = false;
	}

	protected virtual void OnItemAdded(T newItem)
	{
	}

	protected virtual void OnItemRenamed(T item, PropertyValueChangedEventArgs e)
	{
	}

	protected virtual void OnItemRemoved(T item)
	{
	}

	protected virtual void OnItemPropertyChanged(T item, PropertyValueChangedEventArgs e)
	{
	}

	protected override void ClearItems()
	{
		List<T> list = new List<T>(this);
		foreach (T item in base.Items)
		{
			item.PropertyChanged -= propertyChangedEventHandler;
		}
		base.ClearItems();
		UpdateServer();
		foreach (T item2 in list)
		{
			OnItemRemoved(item2);
		}
	}

	protected override void InsertItem(int index, T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		item.PropertyChanged += propertyChangedEventHandler;
		base.InsertItem(index, item);
		UpdateServer();
		if (!loading)
		{
			OnItemAdded(item);
		}
	}

	protected override void RemoveItem(int index)
	{
		T val = base[index];
		val.PropertyChanged -= propertyChangedEventHandler;
		base.RemoveItem(index);
		UpdateServer();
		OnItemRemoved(val);
	}

	protected override void SetItem(int index, T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		T val = null;
		if (base.Count > index && index >= 0)
		{
			val = base[index];
			val.PropertyChanged -= propertyChangedEventHandler;
		}
		item.PropertyChanged += propertyChangedEventHandler;
		base.SetItem(index, item);
		UpdateServer();
		OnItemRemoved(val);
		OnItemAdded(item);
	}

	protected abstract void WriteToServer(bool updateAmo);

	protected abstract IEnumerable<T> ReadFromServer();

	private void object_PropertyChanged(object source, PropertyValueChangedEventArgs e)
	{
		UpdateServer();
		T tSource = (T)source;
		OnItemPropertyChanged(tSource, e);
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => tSource.Name))) == 0)
		{
			FixReferences_Hack(source, (string)e.OldValue, tSource.Name);
		}
	}

	private void FixReferences_Hack(object source, string oldName, string newName)
	{
		if (sandbox == null)
		{
			return;
		}
		IDataModelingObjectReference dataModelingObjectReference = null;
		IDataModelingObjectReference dataModelingObjectReference2 = null;
		if (source is DataModelingMeasure dataModelingMeasure)
		{
			dataModelingObjectReference = new MeasureRef(dataModelingMeasure.Table, oldName);
			dataModelingObjectReference2 = new MeasureRef(dataModelingMeasure.Table, newName);
		}
		else if (source is DataModelingHierarchy dataModelingHierarchy)
		{
			dataModelingObjectReference = new HierarchyRef(dataModelingHierarchy.TableName, oldName);
			dataModelingObjectReference2 = new HierarchyRef(dataModelingHierarchy.TableName, newName);
		}
		if (dataModelingObjectReference == null || dataModelingObjectReference2 == null)
		{
			return;
		}
		sandbox.Perspectives.SuspendUpdate();
		foreach (DataModelingPerspective perspective in sandbox.Perspectives)
		{
			if (perspective.Contains(dataModelingObjectReference))
			{
				try
				{
					sandbox.SuspendImpact();
					perspective.Remove(dataModelingObjectReference);
					perspective.Add(dataModelingObjectReference2);
				}
				finally
				{
					sandbox.ResumeImpact();
				}
			}
		}
		sandbox.Perspectives.ResumeUpdate();
	}

	protected void UpdateServer()
	{
		if (suspendedUpdateNestedCalls == 0)
		{
			WriteToServer(updateAmo: true);
		}
		else
		{
			pendingWriteToServer = true;
		}
	}

	public virtual void UpdateNowOrLater()
	{
		UpdateServer();
	}
}
