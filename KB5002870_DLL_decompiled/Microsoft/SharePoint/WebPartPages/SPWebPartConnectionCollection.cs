using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class SPWebPartConnectionCollection : CollectionBase
{
	private bool _readOnly;

	private string _readOnlyExceptionMessageKey;

	private SPWebPartManager _manager;

	public bool IsReadOnly
	{
		get
		{
			return _readOnly;
		}
		internal set
		{
			_readOnly = value;
		}
	}

	public SPWebPartConnection this[int index]
	{
		get
		{
			return (SPWebPartConnection)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public SPWebPartConnection this[string id]
	{
		get
		{
			foreach (SPWebPartConnection item in base.List)
			{
				if (string.Equals(item.ID, id, StringComparison.InvariantCultureIgnoreCase))
				{
					return item;
				}
			}
			return null;
		}
	}

	public SPWebPartConnectionCollection()
	{
	}

	internal SPWebPartConnectionCollection(SPWebPartManager spwpm)
	{
		_manager = spwpm;
	}

	public int Add(SPWebPartConnection value)
	{
		return base.List.Add(value);
	}

	private void CheckReadOnly()
	{
		if (_readOnly)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_SPWebPartConnectionsReadOnly", _readOnlyExceptionMessageKey));
		}
	}

	public bool Contains(SPWebPartConnection value)
	{
		return base.List.Contains(value);
	}

	internal bool ContainsProvider(System.Web.UI.WebControls.WebParts.WebPart provider)
	{
		foreach (SPWebPartConnection item in base.List)
		{
			if (item.Provider == provider)
			{
				return true;
			}
		}
		return false;
	}

	public void CopyTo(SPWebPartConnection[] array, int index)
	{
		base.List.CopyTo(array, index);
	}

	public int IndexOf(SPWebPartConnection value)
	{
		return base.List.IndexOf(value);
	}

	public void Insert(int index, SPWebPartConnection value)
	{
		base.List.Insert(index, value);
	}

	protected override void OnClear()
	{
		CheckReadOnly();
		base.OnClear();
	}

	protected override void OnInsert(int index, object value)
	{
		CheckReadOnly();
		((SPWebPartConnection)value).SetWebPartManager(_manager);
		base.OnInsert(index, value);
	}

	protected override void OnRemove(int index, object value)
	{
		CheckReadOnly();
		base.OnRemove(index, value);
	}

	protected override void OnSet(int index, object oldValue, object newValue)
	{
		CheckReadOnly();
		((SPWebPartConnection)oldValue).SetWebPartManager(null);
		((SPWebPartConnection)newValue).SetWebPartManager(_manager);
		base.OnSet(index, oldValue, newValue);
	}

	protected override void OnValidate(object value)
	{
		base.OnValidate(value);
		if (value == null)
		{
			throw new ArgumentNullException("value", WebPartPageResource.GetString("Collection_CantAddNull"));
		}
		if (!(value is SPWebPartConnection))
		{
			throw new ArgumentException(WebPartPageResource.GetString("Collection_InvalidType", "SPWebPartConnection"), "value");
		}
	}

	public void Remove(SPWebPartConnection value)
	{
		base.List.Remove(value);
	}

	internal void SetReadOnlyExceptionKey(string exceptionMessageKey)
	{
		_readOnlyExceptionMessageKey = exceptionMessageKey;
		_readOnly = true;
	}

	internal void SetWebPartManager(SPWebPartManager manager)
	{
		_manager = manager;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPWebPartConnection value = (SPWebPartConnection)enumerator.Current;
				_manager.SPWebPartConnections.Add(value);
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
	}
}
