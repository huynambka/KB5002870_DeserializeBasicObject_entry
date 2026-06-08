using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class HierarchyCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public Hierarchy Current => m_mpInternalEnumerator.Current as Hierarchy;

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

	internal Dimension m_mpParentDimension;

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

	public Hierarchy this[string name] => m_mpInternalCollection.GetItem(name) as Hierarchy;

	public Hierarchy this[int index] => m_mpInternalCollection.GetItem(index) as Hierarchy;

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
			m_mpParentDimension = null;
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Hierarchy Find(string name)
	{
		return m_mpInternalCollection.GetItem(name) as Hierarchy;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array, index);
	}

	public void CopyTo(Hierarchy[] array, int index)
	{
		((ICollection)m_mpInternalCollection).CopyTo(array as Array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_mpInternalCollection.GetEnumerator());
	}

	internal unsafe HierarchyCollection(Set generatingSet)
	{
		//IL_0053: Expected I, but got I8
		//IL_0082: Expected I, but got I8
		//IL_0084: Expected I8, but got I
		//IL_00a0: Expected I, but got I8
		//IL_00a0: Expected I, but got I8
		//IL_00e6: Expected I, but got I8
		//IL_00e8: Expected I8, but got I
		//IL_00ff: Expected I, but got I8
		//IL_00ff: Expected I, but got I8
		//IL_0116: Expected I, but got I8
		//IL_0118: Expected I8, but got I
		//IL_012d: Expected I, but got I8
		//IL_012d: Expected I, but got I8
		if (generatingSet == null)
		{
			throw new ArgumentException();
		}
		m_mpInternalCollection = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E obj);
		try
		{
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
			try
			{
				generatingSet.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				global::_003CModule_003E.PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002E_007Bctor_007D(&obj, null);
				try
				{
					int num = global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002EInit((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)(&obj), global::_003CModule_003E.MDContext_002EGetVectorAlloc(ptr));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*, int>)(*(ulong*)(*(long*)num2 + 304)))((nint)num2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), &obj);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					CubeDef currentCube_Exception = Context.CurrentCube_Exception;
					long num4 = 0L;
					if (0 < global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002ECount((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)(&obj)))
					{
						do
						{
							long num5 = *global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002E_005B_005D((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)(&obj), num4);
							long num6 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
							ushort* value;
							if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long, PFString*>)(*(ulong*)(*(long*)num6 + 384)))((nint)num6, ptr, num5)))
							{
								long num7 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
								value = global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long, PFString*>)(*(ulong*)(*(long*)num7 + 384)))((nint)num7, ptr, num5));
							}
							else
							{
								value = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040);
							}
							if (currentCube_Exception.GetSchemaObject(SchemaObjectType.ObjectTypeHierarchy, new string((char*)value)) is Hierarchy value2)
							{
								m_mpInternalCollection.GetInnerList().Add(value2);
							}
							num4++;
						}
						while (num4 < global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002ECount((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)(&obj)));
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002E_007Bdtor_007D(&obj);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*, void>)(&global::_003CModule_003E.PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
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

	internal unsafe HierarchyCollection(CubeDef parentCube, string hierUniqueName)
	{
		//IL_0087: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_0100: Expected I, but got I8
		//IL_0138: Expected I, but got I8
		//IL_0198: Expected I, but got I8
		//IL_01d9: Expected I, but got I8
		//IL_0267: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDDiscoverHierarchies_003E pFComPtr_003CMDDiscoverHierarchies_003E);
		if (parentCube != null && hierUniqueName != null)
		{
			m_mpInternalCollection = new PXMGDOMCollection();
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			try
			{
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
				try
				{
					PXMGDOMUtils.CreateRestrictionsObject(ptr, 6, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						int num = global::_003CModule_003E.PFVariantBase_002ESetI4((PFVariantBase*)(&pFVariant), 3);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 8L, &pFVariant);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 0L, &pFVariant);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 2L, &pFVariant);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						PXMGDOMUtils.StringToVar(ptr, hierUniqueName, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 432)))((nint)ptr5, 5L, &pFVariant);
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						global::_003CModule_003E.PFComPtr_003CMDDiscoverHierarchies_003E_002E_007Bctor_007D(&pFComPtr_003CMDDiscoverHierarchies_003E);
						try
						{
							PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), (PCDiscoverRowset**)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_0026((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E)));
							int num6 = global::_003CModule_003E.MDDiscoverMetadata_002EStart((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E)));
							if (num6 < 0)
							{
								throw new AdomdException(num6, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverHierarchies_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverHierarchies_003E* intPtr = ptr6;
							int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 448)))((nint)intPtr);
							if (num7 < 0)
							{
								goto IL_026f;
							}
							while (0 == num7)
							{
								long num8 = global::_003CModule_003E.MDDiscoverHierarchies_002EGetCurrentDim((MDDiscoverHierarchies*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E)));
								MDContext* ptr7 = global::_003CModule_003E.MDDiscoverMetadata_002EGetContext((MDDiscoverMetadata*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E)));
								PFString* ptr8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFString*>)(*(ulong*)(*(long*)ptr7 + 424)))((nint)ptr7, num8);
								ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr8)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr8));
								if (null != (m_mpParentDimension = parentCube.Dimensions.m_mpInternalCollection.GetItemByUniqueName(new string((char*)value)) as Dimension))
								{
									Hierarchy value2 = new Hierarchy(m_mpParentDimension, (PCDiscoverRowset*)global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002EPEAVMDDiscoverHierarchies_0040_0040((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E)));
									m_mpInternalCollection.GetInnerList().Add(value2);
									ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CMDDiscoverHierarchies_003E_002E_002D_003E((PFComPtrWithParent_003CMDDiscoverHierarchies_003E*)(&pFComPtr_003CMDDiscoverHierarchies_003E));
									_PFNoAddRefReleaseOnPFComPtr_003CMDDiscoverHierarchies_003E* intPtr2 = ptr6;
									num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
									if (num7 >= 0)
									{
										continue;
									}
									goto IL_026f;
								}
								goto end_IL_0050;
							}
							goto end_IL_0150;
							IL_026f:
							throw new AdomdException(num7, revertToErrorCount);
							end_IL_0150:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverHierarchies_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverHierarchies_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverHierarchies_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDDiscoverHierarchies_003E_002E_007Bdtor_007D(&pFComPtr_003CMDDiscoverHierarchies_003E);
						goto IL_029e;
						end_IL_0050:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					goto end_IL_0034;
					IL_029e:
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					goto IL_02b5;
					end_IL_0034:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
					throw;
				}
				goto end_IL_002c;
				IL_02b5:
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
				goto IL_02cc;
				end_IL_002c:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			try
			{
				try
				{
					try
					{
						global::_003CModule_003E.PFComPtr_003CMDDiscoverHierarchies_003E_002E_007Bdtor_007D(&pFComPtr_003CMDDiscoverHierarchies_003E);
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
			goto IL_032b;
		}
		throw new ArgumentException();
		IL_02cc:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_032b;
		IL_032b:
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDDiscoverHierarchies_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDDiscoverHierarchies_003E_002E_007Bdtor_007D), &pFComPtr_003CMDDiscoverHierarchies_003E);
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

	internal unsafe HierarchyCollection(Dimension parentDimension, [MarshalAs(UnmanagedType.U1)] bool fIsAttrHier)
	{
		//IL_0093: Expected I, but got I8
		//IL_00cf: Expected I, but got I8
		//IL_010d: Expected I, but got I8
		//IL_014f: Expected I, but got I8
		//IL_0191: Expected I, but got I8
		//IL_01b9: Expected I, but got I8
		//IL_0203: Expected I, but got I8
		if (parentDimension == null)
		{
			throw new ArgumentException();
		}
		m_mpInternalCollection = new PXMGDOMCollection();
		m_mpParentDimension = parentDimension;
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
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 6, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
				try
				{
					int num = global::_003CModule_003E.PFVariantBase_002ESetI4((PFVariantBase*)(&pFVariant), 3);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, 8L, &pFVariant);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, Context.CurrentDatabaseName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 0L, &pFVariant);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, parentCube.Name, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 432)))((nint)ptr4, 2L, &pFVariant);
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount);
					}
					PXMGDOMUtils.StringToVar(ptr, m_mpParentDimension.UniqueName, &pFVariant);
					_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
					int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 432)))((nint)ptr5, 3L, &pFVariant);
					if (num5 < 0)
					{
						throw new AdomdException(num5, revertToErrorCount);
					}
					global::_003CModule_003E.PFComPtr_003CPCDiscoverRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDiscoverRowset_003E);
					try
					{
						PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_0026((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
						if (num6 < 0)
						{
							throw new AdomdException(num6, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr2 = ptr6;
						int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
						if (num7 < 0)
						{
							goto IL_0208;
						}
						while (0 == num7)
						{
							Hierarchy value = new Hierarchy(m_mpParentDimension, global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002EPEAVPCDiscoverRowset_0040_0040((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E)));
							m_mpInternalCollection.GetInnerList().Add(value);
							ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCDiscoverRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDiscoverRowset_003E*)(&pFComPtr_003CPCDiscoverRowset_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CPCDiscoverRowset_003E* intPtr3 = ptr6;
							num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
							if (num7 >= 0)
							{
								continue;
							}
							goto IL_0208;
						}
						goto end_IL_0167;
						IL_0208:
						throw new AdomdException(num7, revertToErrorCount);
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
