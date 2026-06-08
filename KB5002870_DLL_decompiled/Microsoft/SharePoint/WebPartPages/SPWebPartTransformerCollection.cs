using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebPartTransformerCollection : CollectionBase
{
	private bool _readOnly;

	public bool IsReadOnly => _readOnly;

	public WebPartTransformer this[int index]
	{
		get
		{
			return (WebPartTransformer)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public int Add(WebPartTransformer transformer)
	{
		return base.List.Add(transformer);
	}

	private void CheckReadOnly()
	{
		if (_readOnly)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartTransformerCollection_ReadOnly"));
		}
	}

	public bool Contains(WebPartTransformer transformer)
	{
		return base.List.Contains(transformer);
	}

	public void CopyTo(WebPartTransformer[] array, int index)
	{
		base.List.CopyTo(array, index);
	}

	public int IndexOf(WebPartTransformer transformer)
	{
		return base.List.IndexOf(transformer);
	}

	public void Insert(int index, WebPartTransformer transformer)
	{
		base.List.Insert(index, transformer);
	}

	protected override void OnClear()
	{
		CheckReadOnly();
		base.OnClear();
	}

	protected override void OnInsert(int index, object value)
	{
		CheckReadOnly();
		if (base.List.Count > 0)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartTransformerCollection_NotEmpty"));
		}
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
		base.OnSet(index, oldValue, newValue);
	}

	protected override void OnValidate(object value)
	{
		base.OnValidate(value);
		if (value == null)
		{
			throw new ArgumentNullException("value", WebPartPageResource.GetString("Collection_CantAddNull"));
		}
		if (!(value is WebPartTransformer))
		{
			throw new ArgumentException(WebPartPageResource.GetString("Collection_InvalidType", "WebPartTransformer"), "value");
		}
	}

	public void Remove(WebPartTransformer transformer)
	{
		base.List.Remove(transformer);
	}

	internal void SetReadOnly()
	{
		_readOnly = true;
	}
}
