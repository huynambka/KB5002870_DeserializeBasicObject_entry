using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningServiceCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningService Current => m_mpInternalEnumerator.Current as MiningService;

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

	public MiningService this[string name] => m_parent.GetItemIgnoreCase(name) as MiningService;

	public MiningService this[int index] => m_parent.GetItem(index) as MiningService;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningService Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningService;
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

	public void CopyTo(MiningService[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningServiceCollection()
	{
		//IL_003c: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00f7: Expected I, but got I8
		//IL_0126: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_017c: Expected I, but got I8
		//IL_01ab: Expected I, but got I8
		//IL_01d2: Expected I, but got I8
		//IL_0204: Expected I, but got I8
		//IL_022b: Expected I, but got I8
		//IL_025a: Expected I, but got I8
		//IL_0283: Expected I4, but got I8
		//IL_02a1: Expected I, but got I8
		//IL_0319: Expected I, but got I8
		//IL_034d: Expected I, but got I8
		//IL_03ac: Expected I, but got I8
		//IL_0482: Expected I, but got I8
		//IL_03d8: Expected I, but got I8
		//IL_0405: Expected I, but got I8
		//IL_0558: Expected I, but got I8
		//IL_04ae: Expected I, but got I8
		//IL_041e: Expected I, but got I8
		//IL_04db: Expected I, but got I8
		//IL_066f: Expected I, but got I8
		//IL_0584: Expected I, but got I8
		//IL_04f4: Expected I, but got I8
		//IL_06a4: Expected I, but got I8
		//IL_06dc: Expected I, but got I8
		//IL_05f1: Expected I, but got I8
		//IL_05cd: Expected I, but got I8
		//IL_0714: Expected I, but got I8
		//IL_060a: Expected I, but got I8
		//IL_074c: Expected I, but got I8
		//IL_0784: Expected I, but got I8
		//IL_07c7: Expected I, but got I8
		//IL_080a: Expected I, but got I8
		//IL_0852: Expected I, but got I8
		//IL_0895: Expected I, but got I8
		//IL_090e: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDiscoverSvcBase_003E pFComPtr_003CDMDiscoverSvcBase_003E);
		long revertToErrorCount;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithmMetadata_003E pFComPtr_003CIDMAlgorithmMetadata_003E);
		int num;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		int num2;
		int num3;
		int num4;
		int num5;
		int num6;
		int num7;
		int num8;
		int num9;
		int num10;
		int num11;
		int num12;
		int num15;
		int num17;
		int num19;
		int num21;
		int num23;
		int num24;
		int num25;
		int num26;
		int num27;
		int num29;
		int num30;
		int num31;
		int num33;
		int num34;
		int num35;
		int num36;
		int num37;
		int num39;
		int num40;
		int num42;
		int num45;
		int num46;
		int num48;
		try
		{
			PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
			DMObjectUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			try
			{
				PXMGDOMUtils.CreateRestrictionsObject(ptr, 19, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
				global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bctor_007D(&pFComPtr_003CDMDiscoverSvcBase_003E);
				try
				{
					PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), (PCDiscoverRowset**)global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_0026((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E)));
					revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
					num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr2 = ptr4;
					num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
					if (num < 0)
					{
						goto IL_0918;
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out global::_GUID gUID);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint* ptr6);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num13);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint* ptr7);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num16);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort* ptr8);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out long num20);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort* ptr9);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out long num38);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out int* ptr10);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num41);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort* ptr11);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out long num47);
					while (0 == num)
					{
						global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
						try
						{
							ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
							num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMAlgorithmMetadata**, int>)(*(ulong*)(*(long*)ptr4 + 704)))((nint)ptr4, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E)));
							if (num >= 0)
							{
								MiningService miningService = new MiningService();
								global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
								try
								{
									num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), null);
									uint num14;
									_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr5;
									if (num2 >= 0)
									{
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr5 + 32)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
										if (num3 < 0)
										{
											goto IL_0a10;
										}
										miningService.name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										num4 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										if (num4 < 0)
										{
											goto IL_0a6a;
										}
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr5 + 56)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
										if (num5 < 0)
										{
											goto IL_0ac4;
										}
										miningService.description = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										num6 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										if (num6 < 0)
										{
											goto IL_0b1e;
										}
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr5 + 168)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
										if (num7 < 0)
										{
											goto IL_0b78;
										}
										miningService.viewerType = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										num8 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										if (num8 < 0)
										{
											goto IL_0bd2;
										}
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr5 + 40)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
										if (num9 < 0)
										{
											goto IL_0c2c;
										}
										miningService.displayName = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										// IL initblk instruction
										System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ref gUID, 0, 16);
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, global::_GUID*, int>)(*(ulong*)(*(long*)ptr5 + 48)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &gUID);
										if (num10 < 0)
										{
											goto IL_0c86;
										}
										Guid guid = new Guid(*(uint*)(&gUID), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 4)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, ushort>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 6)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 8)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 9)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 10)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 11)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 12)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 13)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 14)), System.Runtime.CompilerServices.Unsafe.As<global::_GUID, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref gUID, 15)));
										miningService.guid = guid;
										int predictionLimit = 0;
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num11 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 64)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &predictionLimit);
										if (num11 < 0)
										{
											goto IL_0ce0;
										}
										miningService.predictionLimit = predictionLimit;
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint**, uint*, int>)(*(ulong*)(*(long*)ptr5 + 72)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &ptr6, &num13);
										if (num12 < 0)
										{
											goto IL_0d3a;
										}
										miningService.rgDistributionFlags = new MiningColumnDistribution[num13];
										num14 = 0u;
										if (0 < num13)
										{
											do
											{
												ref MiningColumnDistribution reference = ref miningService.rgDistributionFlags[num14];
												reference = *(MiningColumnDistribution*)((long)num14 * 4L + (nint)ptr6);
												num14++;
											}
											while (num14 < num13);
										}
										ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
										num15 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint**, uint*, int>)(*(ulong*)(*(long*)ptr5 + 80)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &ptr7, &num16);
										if (num15 < 0)
										{
											goto IL_0d94;
										}
										miningService.rgInputContentTypes = new string[num16];
										num14 = 0u;
										if (0 >= num16)
										{
											goto IL_0462;
										}
										while (true)
										{
											num17 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
											if (num17 < 0)
											{
												break;
											}
											int num18 = *(int*)((long)num14 * 4L + (nint)ptr7);
											num19 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr3 + 72)))((nint)ptr3, num18, &ptr8, &num20);
											if (num19 < 0)
											{
												goto IL_0e48;
											}
											num21 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr8, num20, null);
											if (num21 < 0)
											{
												goto IL_0ea2;
											}
											ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
											miningService.rgInputContentTypes[num14] = new string((char*)value);
											num14++;
											if (num14 < num16)
											{
												continue;
											}
											goto IL_0462;
										}
										goto IL_0dee;
									}
									goto end_IL_0111;
									IL_064e:
									int num22 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num23 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 112)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num22);
									if (num23 < 0)
									{
										goto IL_1226;
									}
									miningService.trainingComplexity = (MiningServiceTrainingComplexity)num22;
									num22 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num24 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 120)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num22);
									if (num24 < 0)
									{
										goto IL_1280;
									}
									miningService.predictionComplexity = (MiningServicePredictionComplexity)num22;
									num22 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num25 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 128)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num22);
									if (num25 < 0)
									{
										goto IL_12da;
									}
									miningService.expectedQuality = (MiningServiceExpectedQuality)num22;
									num22 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num26 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 136)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num22);
									if (num26 < 0)
									{
										goto IL_1334;
									}
									miningService.scaling = (MiningServiceScaling)num22;
									num22 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num27 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 160)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num22);
									if (num27 < 0)
									{
										goto IL_138e;
									}
									miningService.control = (MiningServiceControl)num22;
									int num28 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num29 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 144)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num28);
									if (num29 < 0)
									{
										goto IL_13e8;
									}
									bool fAllowIncrementalInsert = ((num28 != 0) ? true : false);
									miningService.fAllowIncrementalInsert = fAllowIncrementalInsert;
									num28 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num30 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 152)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num28);
									if (num30 < 0)
									{
										goto IL_1442;
									}
									fAllowIncrementalInsert = ((num28 != 0) ? true : false);
									miningService.fAllowDuplicateKey = fAllowIncrementalInsert;
									num28 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num31 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 176)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num28);
									if (num31 < 0)
									{
										goto IL_149c;
									}
									fAllowIncrementalInsert = ((num28 != 0) ? true : false);
									miningService.fSupportsDMDimensions = fAllowIncrementalInsert;
									num28 = 0;
									int num32 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num33 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int*, int>)(*(ulong*)(*(long*)ptr5 + 184)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num28, &num32);
									if (num33 < 0)
									{
										goto IL_14f6;
									}
									fAllowIncrementalInsert = ((num28 != 0) ? true : false);
									miningService.fSupportsDrillThrough = fAllowIncrementalInsert;
									num28 = 0;
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num34 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int*, int>)(*(ulong*)(*(long*)ptr5 + 304)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num28);
									if (num34 < 0)
									{
										goto IL_1550;
									}
									fAllowIncrementalInsert = ((num28 != 0) ? true : false);
									miningService.fAllowPMMLInitialization = fAllowIncrementalInsert;
									m_parent.GetInnerList().Add(miningService);
									goto IL_08d6;
									IL_0462:
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num35 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint**, uint*, int>)(*(ulong*)(*(long*)ptr5 + 88)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &ptr7, &num16);
									if (num35 < 0)
									{
										goto IL_0efc;
									}
									miningService.rgOutputContentTypes = new string[num16];
									num14 = 0u;
									if (0 >= num16)
									{
										goto IL_0538;
									}
									while (true)
									{
										num36 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										if (num36 < 0)
										{
											break;
										}
										int num18 = *(int*)((long)num14 * 4L + (nint)ptr7);
										num37 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr3 + 72)))((nint)ptr3, num18, &ptr9, &num38);
										if (num37 < 0)
										{
											goto IL_0fb0;
										}
										num39 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr9, num38, null);
										if (num39 < 0)
										{
											goto IL_100a;
										}
										ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										miningService.rgOutputContentTypes[num14] = new string((char*)value);
										num14++;
										if (num14 < num16)
										{
											continue;
										}
										goto IL_0538;
									}
									goto IL_0f56;
									IL_0538:
									ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
									num40 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int**, uint*, int>)(*(ulong*)(*(long*)ptr5 + 96)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), &ptr10, &num41);
									if (num40 < 0)
									{
										goto IL_1064;
									}
									miningService.rgModelingFlags = new string[num16];
									num14 = 0u;
									if (0 >= num41)
									{
										goto IL_064e;
									}
									while (true)
									{
										num42 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										if (num42 < 0)
										{
											break;
										}
										uint num43 = *(uint*)((long)num14 * 4L + (nint)ptr10);
										uint num44 = num43;
										if (10000 <= (int)num43)
										{
											ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
											num45 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, int, long*, int>)(*(ulong*)(*(long*)ptr5 + 104)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), (int)num44, global::_003CModule_003E.PFToDMStringPtr(&pFString));
											if (num45 < 0)
											{
												goto IL_1118;
											}
										}
										else
										{
											num46 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr3 + 72)))((nint)ptr3, num44, &ptr11, &num47);
											if (num46 < 0)
											{
												goto IL_1172;
											}
											num48 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr11, num47, null);
											if (num48 < 0)
											{
												goto IL_11cc;
											}
										}
										ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
										miningService.rgModelingFlags[num14] = new string((char*)value2);
										num14++;
										if (num14 < num41)
										{
											continue;
										}
										goto IL_064e;
									}
									goto IL_10be;
									end_IL_0111:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
								goto IL_09b6;
							}
							goto end_IL_00d5;
							IL_08d6:
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
							goto IL_08ed;
							end_IL_00d5:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
							throw;
						}
						goto end_IL_0046;
						IL_08ed:
						global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
						ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
						_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr3 = ptr4;
						num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
						if (num >= 0)
						{
							continue;
						}
						goto IL_0918;
					}
					goto end_IL_005e;
					IL_0918:
					throw new AdomdException(num, revertToErrorCount);
					end_IL_005e:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDiscoverSvcBase_003E);
				goto IL_0948;
				end_IL_0046:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
			goto end_IL_0022;
			IL_0948:
			global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
			goto IL_095f;
			end_IL_0022:;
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
					try
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_11cc:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num48, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1172:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num46, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1550:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num34, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_14f6:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num33, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_149c:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num31, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1442:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num30, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_13e8:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num29, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_138e:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num27, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1334:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num26, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_12da:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num25, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1280:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num24, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1226:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num23, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1118:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num45, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_10be:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num42, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_1064:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num40, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_100a:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num39, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0fb0:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num37, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0f56:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num36, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0efc:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num35, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0ea2:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num21, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0e48:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num19, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0dee:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num17, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0d94:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num15, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0d3a:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num12, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0ce0:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num11, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0c86:
		try
		{
			try
			{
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0c2c:
		try
		{
			try
			{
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0bd2:
		try
		{
			try
			{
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0b78:
		try
		{
			try
			{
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0b1e:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num6, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0ac4:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0a6a:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_0a10:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_09b6:
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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
		IL_095f:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		try
		{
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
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

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
