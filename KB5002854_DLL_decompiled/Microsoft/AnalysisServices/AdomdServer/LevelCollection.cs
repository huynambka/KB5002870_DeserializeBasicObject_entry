using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class LevelCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public Level Current => m_mpInternalEnumerator.Current as Level;

		protected sealed void Finalize()
		{
		}

		public sealed void Reset()
		{
			m_mpInternalEnumerator.Reset();
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			return m_mpInternalEnumerator.MoveNext();
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal Hierarchy m_mpParentHierarchy;

	internal PXMGDOMCollection m_mpInternalCollection;

	public sealed override object SyncRoot => ((ICollection)m_mpInternalCollection).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_mpInternalCollection).IsSynchronized;
		}
	}

	public sealed override int Count => m_mpInternalCollection.Count;

	public Level this[string name] => m_mpInternalCollection.GetItem(name) as Level;

	public Level this[int index] => m_mpInternalCollection.GetItem(index) as Level;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMCollection mpInternalCollection = m_mpInternalCollection;
			if (null != mpInternalCollection)
			{
				mpInternalCollection.Dispose(fDestruction: false);
				m_mpInternalCollection = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Level Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as Level;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array, index);
	}

	public void CopyTo(Level[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe LevelCollection(CubeDef parentCube, string levelUniqueName)
	{
		//IL_007c: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00f1: Expected I, but got I8
		//IL_0151: Expected I, but got I8
		//IL_0192: Expected I, but got I8
		//IL_01ff: Expected I, but got I8
		//IL_0280: Expected I, but got I8
		if (parentCube != null && levelUniqueName != null)
		{
			m_mpInternalCollection = new PXMGDOMCollection();
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDDiscoverLevels_003E pFComPtr_003CMDDiscoverLevels_003E);
			try
			{
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
				try
				{
					PXMGDOMUtils.CreateRestrictionsObject(ptr, 7, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 0L, &pFVariant);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 2L, &pFVariant);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						PXMGDOMUtils.StringToVar(ptr, levelUniqueName, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 6L, &pFVariant);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						global::_003CModule_003E.PFComPtr_003CMDDiscoverLevels_003E_002E_007Bctor_007D(&pFComPtr_003CMDDiscoverLevels_003E);
						try
						{
							PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), (PCDiscoverRowset**)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_0026((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
							int num4 = global::_003CModule_003E.MDDiscoverMetadata_002EStart((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
							if (num4 < 0)
							{
								throw new AdomdException(num4, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverLevels_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverLevels_003E* intPtr = ptr5;
							int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 448)))((nint)intPtr);
							if (num5 < 0)
							{
								goto IL_0288;
							}
							while (0 == num5)
							{
								long num6 = global::_003CModule_003E.MDDiscoverLevels_002EGetCurrentDim((MDDiscoverLevels*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
								MDContext* ptr6 = global::_003CModule_003E.MDDiscoverMetadata_002EGetContext((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
								PFString* ptr7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFString*>)(*(ulong*)(*(long*)ptr6 + 424)))((nint)ptr6, num6);
								ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr7)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr7));
								Dimension dimension = parentCube.Dimensions.m_mpInternalCollection.GetItemByUniqueName(new string((char*)value)) as Dimension;
								long num7 = global::_003CModule_003E.MDDiscoverLevels_002EGetCurrentHier((MDDiscoverLevels*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
								MDContext* ptr8 = global::_003CModule_003E.MDDiscoverMetadata_002EGetContext((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
								PFString* ptr9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFString*>)(*(ulong*)(*(long*)ptr8 + 432)))((nint)ptr8, num7);
								ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr9)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr9));
								m_mpParentHierarchy = dimension.Hierarchies.m_mpInternalCollection.GetItemByUniqueName(new string((char*)value2)) as Hierarchy;
								Level value3 = new Level(m_mpParentHierarchy, (PCDiscoverRowset*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002EPEAVMDDiscoverLevels_0040_0040((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E)));
								m_mpInternalCollection.GetInnerList().Add(value3);
								ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverLevels_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverLevels_003E*)(&pFComPtr_003CMDDiscoverLevels_003E));
								_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverLevels_003E* intPtr2 = ptr5;
								num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
								if (num5 >= 0)
								{
									continue;
								}
								goto IL_0288;
							}
							goto end_IL_0109;
							IL_0288:
							throw new AdomdException(num5, revertToErrorCount);
							end_IL_0109:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverLevels_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverLevels_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverLevels_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDDiscoverLevels_003E_002E_007Bdtor_007D(&pFComPtr_003CMDDiscoverLevels_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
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
					try
					{
						try
						{
							return;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverLevels_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverLevels_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverLevels_003E);
							throw;
						}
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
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
		throw new ArgumentException();
	}

	internal unsafe LevelCollection(Hierarchy parentHierarchy)
	{
		//IL_0091: Expected I, but got I8
		//IL_00cf: Expected I, but got I8
		//IL_010d: Expected I, but got I8
		//IL_014f: Expected I, but got I8
		//IL_0191: Expected I, but got I8
		//IL_01b9: Expected I, but got I8
		//IL_0203: Expected I, but got I8
		if (parentHierarchy == null)
		{
			throw new ArgumentException();
		}
		m_mpInternalCollection = new PXMGDOMCollection();
		m_mpParentHierarchy = parentHierarchy;
		Dimension parentDimension = parentHierarchy.ParentDimension;
		CubeDef parentCube = parentDimension.ParentCube;
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCDiscoverRowset_003E pFComPtr_003CPCDiscoverRowset_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 7, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
				try
				{
					PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 0L, &pFVariant);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 2L, &pFVariant);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentDimension.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 3L, &pFVariant);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, m_mpParentHierarchy.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 432)))((nint)ptr5, 4L, &pFVariant);
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
					try
					{
						PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_0026((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr2 = ptr6;
						int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
						if (num6 < 0)
						{
							goto IL_0208;
						}
						while (0 == num6)
						{
							Level value = new Level(m_mpParentHierarchy, global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002EPEAVPCDiscoverRowset_0040_0040((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
							m_mpInternalCollection.GetInnerList().Add(value);
							ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr3 = ptr6;
							num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
							if (num6 >= 0)
							{
								continue;
							}
							goto IL_0208;
						}
						goto end_IL_0167;
						IL_0208:
						throw new AdomdException(num6, revertToErrorCount);
						end_IL_0167:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDiscoverRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDiscoverRowset_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
					throw;
				}
				global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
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
				try
				{
					try
					{
						return;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDiscoverRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDiscoverRowset_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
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

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
