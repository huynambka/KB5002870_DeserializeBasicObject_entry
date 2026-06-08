#define DEBUG
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class AdomdParameterCollection : MarshalByRefObject, IDataParameterCollection
{
	internal ArrayList items;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public unsafe AdomdParameter this[string parameterName]
	{
		get
		{
			if (null == parameterName)
			{
				throw new ArgumentNullException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05FKHKFDID_0040index_003F_0024AA_0040)));
			}
			int num = items.IndexOf(parameterName);
			if (-1 == num)
			{
				throw new ArgumentException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040)), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05FKHKFDID_0040index_003F_0024AA_0040)));
			}
			return items[num] as AdomdParameter;
		}
		set
		{
			ValidateType(value);
			int index2 = items.IndexOf(index);
			this[index2] = value as AdomdParameter;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public AdomdParameter this[int index]
	{
		get
		{
			RangeCheck(index);
			return items[index] as AdomdParameter;
		}
		set
		{
			RangeCheck(index);
			ValidateType(value);
			Replace(index, value as AdomdParameter);
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public sealed override int Count => items.Count;

	public void CopyTo(AdomdParameter[] destinationArray, int index)
	{
		items.CopyTo(destinationArray, index);
	}

	public sealed void Clear()
	{
		items.Clear();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public sealed bool Contains(string A_0)
	{
		return (byte)((-1 != IndexOf(A_0)) ? 1u : 0u) != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Contains(AdomdParameter A_0)
	{
		ValidateType(A_0);
		return (byte)((-1 != IndexOf(A_0)) ? 1u : 0u) != 0;
	}

	public sealed int IndexOf(string A_0)
	{
		int count = items.Count;
		int num = 0;
		if (0 < count)
		{
			do
			{
				AdomdParameter adomdParameter = items[num] as AdomdParameter;
				if (0 != string.Compare(A_0, adomdParameter.ParameterName, StringComparison.OrdinalIgnoreCase))
				{
					num++;
					continue;
				}
				return num;
			}
			while (num < count);
		}
		return -1;
	}

	public int IndexOf(AdomdParameter A_0)
	{
		ValidateType(A_0);
		return items.IndexOf(A_0);
	}

	public void Insert(int index, AdomdParameter parameter)
	{
		ValidateType(parameter);
		Validate(-1, parameter as AdomdParameter);
		items.Insert(index, parameter);
	}

	public unsafe void Remove(AdomdParameter A_0)
	{
		ValidateType(A_0);
		int num = IndexOf(A_0);
		if (-1 != num)
		{
			RemoveIndex(num);
			return;
		}
		throw new ArgumentException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040)), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05LJDNNBIK_0040param_003F_0024AA_0040)));
	}

	public sealed void RemoveAt(string A_0)
	{
		int in_nIndex = RangeCheck(A_0);
		RemoveIndex(in_nIndex);
	}

	public sealed void RemoveAt(int A_0)
	{
		RangeCheck(A_0);
		RemoveIndex(A_0);
	}

	public unsafe AdomdParameter Find(string parameterName)
	{
		if (null == parameterName)
		{
			throw new ArgumentNullException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0O_0040PHCKMKCD_0040parameterName_003F_0024AA_0040)));
		}
		int num = items.IndexOf(parameterName);
		if (-1 == num)
		{
			return null;
		}
		return items[num] as AdomdParameter;
	}

	public AdomdParameter Add(string parameterName, object value)
	{
		return Add(new AdomdParameter(parameterName, value));
	}

	public AdomdParameter Add(AdomdParameter A_0)
	{
		Validate(-1, A_0);
		items.Add(A_0);
		return A_0;
	}

	internal AdomdParameterCollection()
	{
		items = new ArrayList();
	}

	internal void ValidateType(object pObj)
	{
		if (pObj == null)
		{
			throw new ArgumentNullException();
		}
		if (!typeof(AdomdParameter).IsInstanceOfType(pObj))
		{
			throw new InvalidCastException(pObj.ToString());
		}
	}

	internal unsafe void Validate(int in_nIndex, AdomdParameter pParam)
	{
		if (pParam == null)
		{
			throw new ArgumentNullException();
		}
		string parameterName = pParam.ParameterName;
		if (parameterName != null && 0 != parameterName.Length)
		{
			if (in_nIndex != IndexOf(parameterName))
			{
				throw new ArgumentOutOfRangeException();
			}
			return;
		}
		throw new ArgumentException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040)), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_06HOFHHKEK_0040pParam_003F_0024AA_0040)));
	}

	internal unsafe int RangeCheck(string parameterName)
	{
		int num = IndexOf(parameterName);
		if (num < 0)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0O_0040PHCKMKCD_0040parameterName_003F_0024AA_0040)));
		}
		return num;
	}

	internal unsafe void RangeCheck(int iIndex)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_09OBECDMDO_0040in_nIndex_003F_0024AA_0040)));
		}
	}

	internal void Replace(int in_nIndex, object @object)
	{
		byte condition = (byte)((null != items && 0 <= in_nIndex && in_nIndex < Count) ? 1 : 0);
		Debug.Assert(condition != 0);
		ValidateType(@object);
		Validate(in_nIndex, @object as AdomdParameter);
		items[in_nIndex] = @object;
	}

	internal void RemoveIndex(int in_nIndex)
	{
		byte condition = (byte)((null != items && 0 <= in_nIndex && in_nIndex < Count) ? 1 : 0);
		Debug.Assert(condition != 0);
		items.RemoveAt(in_nIndex);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	[SpecialName]
	[return: MarshalAs(UnmanagedType.U1)]
	bool IList.get_IsFixedSize()
	{
		return false;
	}

	[SpecialName]
	[return: MarshalAs(UnmanagedType.U1)]
	bool IList.get_IsReadOnly()
	{
		return false;
	}

	[SpecialName]
	[return: MarshalAs(UnmanagedType.U1)]
	bool ICollection.get_IsSynchronized()
	{
		return false;
	}

	[SpecialName]
	object ICollection.get_SyncRoot()
	{
		return this;
	}

	[SpecialName]
	object IDataParameterCollection.get_Item(string in_str)
	{
		return this[in_str];
	}

	[SpecialName]
	object IList.get_Item(int nIndex)
	{
		return this[nIndex];
	}

	[SpecialName]
	void IDataParameterCollection.set_Item(string in_str, object pObj)
	{
		ValidateType(pObj);
		this[in_str] = pObj as AdomdParameter;
	}

	[SpecialName]
	void IList.set_Item(int nIndex, object pObj)
	{
		ValidateType(pObj);
		this[nIndex] = pObj as AdomdParameter;
	}

	void IList.Remove(object pObj)
	{
		ValidateType(pObj);
		Remove(pObj as AdomdParameter);
	}

	void IList.Insert(int nIndex, object pObj)
	{
		ValidateType(pObj);
		Insert(nIndex, pObj as AdomdParameter);
	}

	int IList.IndexOf(object pObj)
	{
		ValidateType(pObj);
		return IndexOf(pObj as AdomdParameter);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	bool IList.Contains(object pObj)
	{
		if (pObj != null && typeof(AdomdParameter).IsInstanceOfType(pObj))
		{
			return Contains(pObj as AdomdParameter);
		}
		return false;
	}

	int IList.Add(object pObj)
	{
		ValidateType(pObj);
		Add(pObj as AdomdParameter);
		return Count - 1;
	}

	void ICollection.CopyTo(Array destArray, int index)
	{
		items.CopyTo(destArray, index);
	}
}
