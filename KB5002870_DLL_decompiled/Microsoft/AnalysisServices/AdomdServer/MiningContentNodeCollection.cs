using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningContentNodeCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningContentNode Current => m_mpInternalEnumerator.Current as MiningContentNode;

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

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMCollection m_parent;

	internal MiningModel parentModel;

	public sealed override object SyncRoot => ((ICollection)m_parent).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_parent).IsSynchronized;
		}
	}

	public sealed override int Count => m_parent.Count;

	public MiningContentNode this[string name] => m_parent.GetItem(name) as MiningContentNode;

	public MiningContentNode this[int index] => m_parent.GetItem(index) as MiningContentNode;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningContentNode Find(string name)
	{
		return m_parent.GetItem(name) as MiningContentNode;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMCollection parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
			}
			parentModel = null;
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	public void CopyTo(MiningContentNode[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningContentNodeCollection(MiningModel parentModel, DMNavigationHelper* in_pHelper, long in_nodeID, ulong in_TreeOp)
	{
		m_parent = new PXMGDOMCollection();
		this.parentModel = parentModel;
		InternalBuildCollection(in_pHelper, in_nodeID, in_TreeOp, in_fTreeOnly: false, null);
	}

	internal unsafe MiningContentNodeCollection(MiningModel parentModel, DMNavigationHelper* in_pHelper, PCMiningModel* in_pModel, string in_strNodeUniqueName)
	{
		m_parent = new PXMGDOMCollection();
		this.parentModel = parentModel;
		InternalBuildCollection(in_pHelper, -1L, 1uL, in_fTreeOnly: true, in_strNodeUniqueName);
	}

	internal unsafe MiningContentNodeCollection(MiningModel parentModel, DMNavigationHelper* in_pHelper, PCMiningModel* in_pModel)
	{
		m_parent = new PXMGDOMCollection();
		this.parentModel = parentModel;
		InternalBuildCollection(in_pHelper, -1L, 1uL, in_fTreeOnly: true, null);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	private unsafe void InternalBuildCollection(DMNavigationHelper* in_pHelper, long in_nodeID, ulong in_TreeOp, [MarshalAs(UnmanagedType.U1)] bool in_fTreeOnly, string in_strNodeUniqueName)
	{
		//IL_003c: Expected I, but got I8
		//IL_0076: Expected I, but got I8
		//IL_01cc: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		//IL_00fe: Expected I, but got I8
		//IL_023c: Expected I, but got I8
		//IL_0271: Expected I, but got I8
		//IL_02ae: Expected I, but got I8
		//IL_0305: Expected I, but got I8
		//IL_035c: Expected I, but got I8
		//IL_03d2: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		PCExecutionContext* ptr2;
		long revertToErrorCount;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		try
		{
			ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
			revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)in_pHelper + 456)))((nint)in_pHelper, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if (in_strNodeUniqueName != null)
				{
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr))), null);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						ref byte reference = ref *(byte*)in_strNodeUniqueName;
						if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
						{
							reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
						}
						fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
						{
							try
							{
								int num3 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr3, in_strNodeUniqueName.Length, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr))), global::_003CModule_003E.PCExecutionContext_002EGetCollation(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)));
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PFString*, long*, int>)(*(ulong*)(*(long*)ptr4 + 488)))((nint)ptr4, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr), &pFString, &in_nodeID);
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								if (num4 != 0)
								{
									goto end_IL_009d;
								}
								goto end_IL_005d;
								end_IL_009d:;
							}
							catch
							{
								//try-fault
								ptr3 = null;
								throw;
							}
						}
						goto IL_012e;
						end_IL_005d:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
						throw;
					}
					goto IL_0169;
				}
				goto end_IL_0025;
				IL_012e:
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
				goto IL_0145;
				end_IL_0025:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
			goto end_IL_000f;
			IL_0145:
			global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
			goto IL_015c;
			end_IL_000f:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		goto IL_01af;
		IL_0169:
		try
		{
			try
			{
				try
				{
					try
					{
						in_TreeOp = 8uL;
					}
					catch
					{
						//try-fault
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		goto IL_01af;
		IL_01af:
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		int num7;
		int num8;
		int num9;
		int num10;
		try
		{
			try
			{
				_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
				int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ulong, long, int>)(*(ulong*)(*(long*)ptr5 + 456)))((nint)ptr5, in_TreeOp, in_nodeID);
				if (num5 < 0)
				{
					throw new AdomdException(num5, revertToErrorCount);
				}
				_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
				_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* intPtr = ptr6;
				int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 464)))((nint)intPtr);
				if (num6 < 0)
				{
					goto IL_03da;
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out long nodeID);
				while (0 == num6)
				{
					MiningContentNode miningContentNode = new MiningContentNode(parentModel);
					miningContentNode.m_parent.SetObjectPtr((global::IUnknown*)in_pHelper);
					_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr7 + 440)))((nint)ptr7, &nodeID);
					miningContentNode.nodeID = nodeID;
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr8 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
						num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr8 + 472)))((nint)ptr8, ptr2, 5634u, &pFVariant);
						if (num7 >= 0)
						{
							miningContentNode.type = (MiningNodeType)global::_003CModule_003E.PFVariantBase_002EGetI4((PFVariantBase*)(&pFVariant));
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr9 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr9 + 472)))((nint)ptr9, ptr2, 5637u, &pFVariant);
							if (num8 < 0)
							{
								goto IL_0450;
							}
							double probability = ((!global::_003CModule_003E.PFVariantBase_002EIsR8((PFVariantBase*)(&pFVariant))) ? 0.0 : global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant)));
							miningContentNode.probability = probability;
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr10 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr10 + 472)))((nint)ptr10, ptr2, 5638u, &pFVariant);
							if (num9 < 0)
							{
								goto IL_048a;
							}
							double marginalProbability = ((!global::_003CModule_003E.PFVariantBase_002EIsR8((PFVariantBase*)(&pFVariant))) ? 0.0 : global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant)));
							miningContentNode.marginalProbability = marginalProbability;
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr11 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr11 + 472)))((nint)ptr11, ptr2, 5640u, &pFVariant);
							if (num10 < 0)
							{
								goto IL_04c4;
							}
							double support = ((!global::_003CModule_003E.PFVariantBase_002EIsR8((PFVariantBase*)(&pFVariant))) ? 0.0 : global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant)));
							miningContentNode.support = support;
							goto IL_039f;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					goto end_IL_01af;
					IL_039f:
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					m_parent.GetInnerList().Add(miningContentNode);
					ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* intPtr2 = ptr6;
					num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 464)))((nint)intPtr2);
					if (num6 >= 0)
					{
						continue;
					}
					goto IL_03da;
				}
				goto end_IL_01af_2;
				IL_03da:
				throw new AdomdException(num6, revertToErrorCount);
				end_IL_01af_2:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
			goto IL_0409;
			end_IL_01af:;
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
					throw new AdomdException(num7, revertToErrorCount);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_04c4:
		try
		{
			try
			{
				try
				{
					throw new AdomdException(num10, revertToErrorCount);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_048a:
		try
		{
			try
			{
				try
				{
					throw new AdomdException(num9, revertToErrorCount);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0450:
		try
		{
			try
			{
				try
				{
					throw new AdomdException(num8, revertToErrorCount);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_04fe:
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0409:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_04fe;
		IL_015c:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_04fe;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
