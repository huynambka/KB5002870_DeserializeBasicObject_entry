using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPUserCodePropertyCollection : CollectionBase
{
	private bool m_hasUnVerifiedProperties;

	public SPUserCodeProperty this[int index]
	{
		get
		{
			return base.List[index] as SPUserCodeProperty;
		}
		set
		{
			value?.ClearValidationFlag();
			base.List[index] = value;
		}
	}

	public SPUserCodeProperty this[string propertyName]
	{
		get
		{
			int num = FindPropertyIndexByName(propertyName);
			if (num < 0)
			{
				return null;
			}
			return this[num];
		}
	}

	public bool IsReadonly => false;

	internal bool HasUnVerifiedProperties => m_hasUnVerifiedProperties;

	internal SPUserCodePropertyCollection()
	{
	}

	public void CopyTo(SPUserCodeProperty[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		base.List.CopyTo(array, index);
	}

	public int IndexOf(SPUserCodeProperty userCodeProperty)
	{
		if (userCodeProperty == null)
		{
			throw new ArgumentNullException("userCodeProperty");
		}
		return base.List.IndexOf(userCodeProperty);
	}

	public void Add(SPUserCodeProperty userCodeProperty)
	{
		if (userCodeProperty == null)
		{
			throw new ArgumentNullException("userCodeProperty");
		}
		if (string.IsNullOrEmpty(userCodeProperty.Name))
		{
			throw new ArgumentException("userCodeProperty");
		}
		userCodeProperty.ClearValidationFlag();
		base.List.Add(userCodeProperty);
	}

	public void Insert(int index, SPUserCodeProperty userCodeProperty)
	{
		if (userCodeProperty == null)
		{
			throw new ArgumentNullException("userCodeProperty");
		}
		userCodeProperty.ClearValidationFlag();
		base.List.Insert(index, userCodeProperty);
	}

	public void Remove(SPUserCodeProperty userCodeProperty)
	{
		if (userCodeProperty == null)
		{
			throw new ArgumentNullException("userCodeProperty");
		}
		base.List.Remove(userCodeProperty);
	}

	public bool Contains(SPUserCodeProperty userCodeProperty)
	{
		if (userCodeProperty == null)
		{
			throw new ArgumentNullException("userCodeProperty");
		}
		return base.List.Contains(userCodeProperty);
	}

	internal void AddOrUpdateInternal(SPUserCodeProperty userCodeProperty)
	{
		int num = FindPropertyIndexByName(userCodeProperty.Name);
		if (num >= 0)
		{
			base.InnerList[num] = userCodeProperty;
		}
		else
		{
			base.InnerList.Add(userCodeProperty);
		}
	}

	internal void ApplyPropertyMetaDataFromCollection(SPUserCodePropertyCollection metaDataCollection)
	{
		bool hasUnVerifiedProperties = false;
		foreach (SPUserCodeProperty inner in base.InnerList)
		{
			if (!inner.Validated)
			{
				SPUserCodeProperty sPUserCodeProperty2 = metaDataCollection[inner.Name];
				if (sPUserCodeProperty2 != null && sPUserCodeProperty2.Validated)
				{
					inner.SetPropertyMetaData(sPUserCodeProperty2);
				}
				else
				{
					hasUnVerifiedProperties = true;
				}
			}
		}
		m_hasUnVerifiedProperties = hasUnVerifiedProperties;
	}

	private int FindPropertyIndexByName(string propertyName)
	{
		int count = base.List.Count;
		for (int i = 0; i < count; i++)
		{
			SPUserCodeProperty sPUserCodeProperty = base.List[i] as SPUserCodeProperty;
			if (string.Compare(sPUserCodeProperty.Name, propertyName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	protected override void OnClear()
	{
		m_hasUnVerifiedProperties = false;
		base.OnClear();
	}

	protected override void OnInsert(int index, object value)
	{
		m_hasUnVerifiedProperties = true;
		base.OnInsert(index, value);
	}

	protected override void OnSet(int index, object oldValue, object newValue)
	{
		m_hasUnVerifiedProperties = true;
		base.OnSet(index, oldValue, newValue);
	}
}
