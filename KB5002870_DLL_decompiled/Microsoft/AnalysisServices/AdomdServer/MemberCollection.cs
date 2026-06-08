using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MemberCollection : IEnumerable, IDisposable, ICollection
{
	public sealed class Enumerator : IEnumerator, IDisposable
	{
		internal PXMGDOMSetBasedEnumerator m_mpSetEnumerator;

		internal IEnumerator m_mpVectorEnumerator;

		public Member Current => GetCurrent() as Member;

		protected sealed void Finalize()
		{
			Dispose(fDestruction: true);
		}

		public sealed void Reset()
		{
			PXMGDOMSetBasedEnumerator mpSetEnumerator = m_mpSetEnumerator;
			if (null != mpSetEnumerator)
			{
				mpSetEnumerator.Reset();
			}
			else
			{
				m_mpVectorEnumerator.Reset();
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			PXMGDOMSetBasedEnumerator mpSetEnumerator = m_mpSetEnumerator;
			if (null != mpSetEnumerator)
			{
				return mpSetEnumerator.MoveNext();
			}
			return m_mpVectorEnumerator.MoveNext();
		}

		internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
		{
			if (!fDestruction)
			{
				PXMGDOMSetBasedEnumerator mpSetEnumerator = m_mpSetEnumerator;
				if (null != mpSetEnumerator)
				{
					mpSetEnumerator.Dispose(fDestruction: false);
					m_mpSetEnumerator = null;
				}
				else
				{
					m_mpVectorEnumerator = null;
				}
				GC.SuppressFinalize(this);
			}
		}

		public sealed void Dispose()
		{
			Dispose(fDestruction: false);
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return GetCurrent();
		}

		internal Enumerator(MemberCollection parentCollection)
		{
			PXMGDOMSetBasedCollection mpSetCollection = parentCollection.m_mpSetCollection;
			if (null != mpSetCollection)
			{
				m_mpSetEnumerator = new PXMGDOMSetBasedEnumerator(mpSetCollection);
			}
			else
			{
				m_mpVectorEnumerator = parentCollection.m_mpVectorCollection.GetEnumerator();
			}
		}

		internal unsafe object GetCurrent()
		{
			//Discarded unreachable code: IL_01b0
			//IL_0080: Expected I, but got I8
			//IL_00d2: Expected I, but got I8
			//IL_0107: Expected I, but got I8
			IEnumerator mpVectorEnumerator = m_mpVectorEnumerator;
			if (null != mpVectorEnumerator)
			{
				return mpVectorEnumerator.Current;
			}
			if (m_mpSetEnumerator.m_fEndOfSet)
			{
				throw new IndexOutOfRangeException();
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleIterator_003E pFComPtr_003CMDITupleIterator_003E);
			global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleIterator_003E);
			object result;
			try
			{
				m_mpSetEnumerator.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleIterator_003E_002E_0026((PFComPtrWithParent_003CMDITupleIterator_003E*)(&pFComPtr_003CMDITupleIterator_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITuple_003E pFComPtr_003CMDITuple_003E);
				global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDITuple_003E);
				try
				{
					m_mpSetEnumerator.m_mpStaticTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_0026((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDITupleInfo_003E pFComPtr_003CMDITupleInfo_003E);
						global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bctor_007D(&pFComPtr_003CMDITupleInfo_003E);
						try
						{
							m_mpSetEnumerator.m_mpTupleInfo.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_0026((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)));
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
							global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
							try
							{
								int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDITuple*, MDITupleInfo*, MDFTuple**, int>)(*(ulong*)(*(long*)ptr2 + 88)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDITuple_003E_002E_002EPEAVMDITuple_0040_0040((PFComPtrWithParent_003CMDITuple_003E*)(&pFComPtr_003CMDITuple_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDITupleInfo_003E_002E_002EPEAVMDITupleInfo_0040_0040((PFComPtrWithParent_003CMDITupleInfo_003E*)(&pFComPtr_003CMDITupleInfo_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
								global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
								try
								{
									int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple*, MDMember**, int>)(*(ulong*)(*(long*)ptr2 + 216)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
									if (num2 < 0)
									{
										throw new AdomdException(num2, revertToErrorCount);
									}
									result = new Member(global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
									throw;
								}
								global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleInfo_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDITupleInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleInfo_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITuple_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDITuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITuple_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDITupleIterator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D), &pFComPtr_003CMDITupleIterator_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDITupleIterator_003E_002E_007Bdtor_007D(&pFComPtr_003CMDITupleIterator_003E);
			return result;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMSetBasedCollection m_mpSetCollection;

	internal PXMGDOMCollection m_mpVectorCollection;

	public sealed override object SyncRoot => null;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public sealed override int Count
	{
		get
		{
			PXMGDOMSetBasedCollection mpSetCollection = m_mpSetCollection;
			if (null != mpSetCollection)
			{
				return mpSetCollection.GetCount();
			}
			return m_mpVectorCollection.Count;
		}
	}

	public Member this[int index]
	{
		get
		{
			PXMGDOMSetBasedCollection mpSetCollection = m_mpSetCollection;
			if (null != mpSetCollection)
			{
				object item = mpSetCollection.GetItem(index);
				if (null == item)
				{
					return null;
				}
				if ((object)item.GetType() == typeof(Tuple))
				{
					return new Member(item as Tuple);
				}
				return item as Member;
			}
			return m_mpVectorCollection.GetItem(index) as Member;
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMSetBasedCollection mpSetCollection = m_mpSetCollection;
			if (null != mpSetCollection)
			{
				mpSetCollection.Dispose(fDestruction: false);
				m_mpSetCollection = null;
			}
			PXMGDOMCollection mpVectorCollection = m_mpVectorCollection;
			if (null != mpVectorCollection)
			{
				mpVectorCollection.Dispose(fDestruction: false);
				m_mpVectorCollection = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		Enumerator enumerator = new Enumerator(this);
		enumerator.Reset();
		int num = index;
		if (enumerator.MoveNext())
		{
			do
			{
				array.SetValue(enumerator.GetCurrent() as Member, num);
				num++;
			}
			while (enumerator.MoveNext());
		}
	}

	public void CopyTo(Member[] array, int index)
	{
		Enumerator enumerator = new Enumerator(this);
		enumerator.Reset();
		int num = index;
		if (enumerator.MoveNext())
		{
			do
			{
				array.SetValue(enumerator.GetCurrent() as Member, num);
				num++;
			}
			while (enumerator.MoveNext());
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	internal unsafe MemberCollection(Set in_mpSet)
	{
		//IL_0039: Expected I, but got I8
		m_mpSetCollection = new PXMGDOMSetBasedCollection();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
		global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
		try
		{
			in_mpSet.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
			m_mpSetCollection.SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CMDSet_003E)));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
	}

	internal unsafe MemberCollection(Tuple in_mpTuple)
	{
		//IL_0025: Expected I, but got I8
		//IL_0051: Expected I, but got I8
		//IL_008d: Expected I, but got I8
		//IL_00c9: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVectorRefPtr_003CMDMember_003E pFVectorRefPtr_003CMDMember_003E);
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
			try
			{
				in_mpTuple.m_MDFTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				global::_003CModule_003E.PFVectorRefPtr_003CMDMember_003E_002E_007Bctor_007D(&pFVectorRefPtr_003CMDMember_003E, null);
				try
				{
					int num = global::_003CModule_003E.PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E_002EInit((PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E*)(&pFVectorRefPtr_003CMDMember_003E), global::_003CModule_003E.MDContext_002EGetVectorAlloc(ptr));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple*, byte, PFVectorRefPtr_003CMDMember_003E*, int>)(*(ulong*)(*(long*)ptr2 + 208)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)), 1, &pFVectorRefPtr_003CMDMember_003E);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					ArrayList innerList = (m_mpVectorCollection = new PXMGDOMCollection()).GetInnerList();
					long num3 = 0L;
					if (0 < global::_003CModule_003E.PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E_002ECount((PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E*)(&pFVectorRefPtr_003CMDMember_003E)))
					{
						do
						{
							MDMember* in_pMember = (MDMember*)(*(ulong*)global::_003CModule_003E.PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E_002E_005B_005D((PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E*)(&pFVectorRefPtr_003CMDMember_003E), num3));
							innerList.Add(new Member(in_pMember));
							num3++;
						}
						while (num3 < global::_003CModule_003E.PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E_002ECount((PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E*)(&pFVectorRefPtr_003CMDMember_003E)));
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CMDMember_003E);
					throw;
				}
				global::_003CModule_003E.PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E_002E_007Bdtor_007D((PFVectorBase_003CMDMember_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CMDMember_003E_0020_003E*)(&pFVectorRefPtr_003CMDMember_003E));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CMDMember_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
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

	internal unsafe MemberCollection(Member in_mpParent)
	{
		//IL_001c: Expected I, but got I8
		//IL_00c7: Expected I, but got I8
		//IL_00e2: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			try
			{
				in_mpParent.m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				if (global::_003CModule_003E.MDMember_002EIsNull((MDMember*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E))))
				{
					m_mpVectorCollection = new PXMGDOMCollection();
					goto IL_006b;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			goto end_IL_0026;
			IL_006b:
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			goto IL_0082;
			end_IL_0026:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
		try
		{
			try
			{
				m_mpSetCollection = new PXMGDOMSetBasedCollection();
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
				try
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 224)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					m_mpSetCollection.SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CMDSet_003E)));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_0128;
		IL_0082:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_0128;
		IL_0128:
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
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
