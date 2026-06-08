using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

internal class InternalMetadataObject : InternalObject
{
	private PropertyCollection m_mpProperties;

	private List<int> m_mpListOfIndexAdjustments;

	private unsafe PCXMLASchema* m_pMetadataSchema;

	internal unsafe InternalMetadataObject(global::IUnknown* in_pObj)
	{
		//IL_000e: Expected I, but got I8
		//IL_001d: Expected I, but got I8
		m_pProxy = null;
		SetObjectPtr(in_pObj);
		try
		{
			m_pMetadataSchema = null;
			m_mpProperties = new PropertyCollection();
			m_mpListOfIndexAdjustments = new List<int>();
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	internal unsafe InternalMetadataObject()
	{
		//IL_000e: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		m_pProxy = null;
		try
		{
			m_pMetadataSchema = null;
			m_mpProperties = new PropertyCollection();
			m_mpListOfIndexAdjustments = new List<int>();
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	protected override void Finalize()
	{
		try
		{
			base.Dispose(fDestruction: true);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Dispose(fDestruction: true);
	}

	internal PropertyCollection GetProperties()
	{
		return m_mpProperties;
	}

	internal object GetProperty(int in_iMetadataColumnId)
	{
		int num = m_mpListOfIndexAdjustments[in_iMetadataColumnId];
		return ((num >= 0) ? (m_mpProperties.m_parent.GetItem(num) as Property) : null)?.value;
	}

	internal unsafe DateTime GetPropertyTime(int in_iMetadataColumnId)
	{
		//IL_001a->IL001a: Incompatible stack types: I8 vs Ref
		object property = GetProperty(in_iMetadataColumnId);
		return (property is DateTime ? ref (DateTime)property : ref *(DateTime*)null).ToLocalTime();
	}

	internal string GetPropertyString(int in_iMetadataColumnId)
	{
		return GetProperty(in_iMetadataColumnId) as string;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool GetPropertyBool(int in_iMetadataColumnId)
	{
		//IL_001a->IL001a: Incompatible stack types: I8 vs Ref
		object property = GetProperty(in_iMetadataColumnId);
		return property is bool ? ref (bool)property : ref *(bool*)null;
	}

	internal int GetPropertyInt(int in_iMetadataColumnId)
	{
		return Convert.ToInt32(GetProperty(in_iMetadataColumnId), CultureInfo.InvariantCulture);
	}

	internal long GetPropertyLong(int in_iMetadataColumnId)
	{
		return Convert.ToInt64(GetProperty(in_iMetadataColumnId), CultureInfo.InvariantCulture);
	}

	internal unsafe void PopulateProperties(PCDiscoverRowset* in_pDiscRowset)
	{
		//IL_004d: Expected I, but got I8
		//IL_0068: Expected I, but got I8
		//IL_00ba->IL00ba: Incompatible stack types: I8 vs Ref
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		try
		{
			m_pMetadataSchema = global::_003CModule_003E.PCDiscoverRowset_002EGetSchemaInfo(in_pDiscRowset);
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			long num = 0L;
			if (0 < *(long*)((ulong)(nint)m_pMetadataSchema + 16uL))
			{
				long num2 = 0L;
				do
				{
					PFDBColumnInfoBase* ptr2 = (PFDBColumnInfoBase*)(*(long*)((ulong)(nint)m_pMetadataSchema + 24uL) + num2);
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					int num3;
					try
					{
						num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDiscRowset + 536)))((nint)in_pDiscRowset, num, &pFVariant);
						if (num3 >= 0)
						{
							if (global::_003CModule_003E.PFVariantBase_002EIsEmpty((PFVariantBase*)(&pFVariant)) || global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
							{
								goto IL_00ea;
							}
							object value = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant);
							m_mpListOfIndexAdjustments.Add(m_mpProperties.Count);
							ulong num4 = *(ulong*)ptr2;
							ushort* value2 = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0 == num4 ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)num4);
							m_mpProperties.AddProperty(new string((char*)value2), value);
							goto IL_00e0;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					try
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					IL_010d:
					num++;
					num2 += 64;
					continue;
					IL_00e0:
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					goto IL_010d;
					IL_00ea:
					try
					{
						m_mpListOfIndexAdjustments.Add(-1);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					goto IL_010d;
				}
				while (num < *(long*)((ulong)(nint)m_pMetadataSchema + 16uL));
			}
			try
			{
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
