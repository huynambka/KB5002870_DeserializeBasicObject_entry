using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Hierarchy : IDisposable, IMetadataObject
{
	private InternalMetadataObject m_mpInternalMetadataObject;

	private Dimension m_mpParentDimension;

	private LevelCollection m_mpLevels;

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public LevelCollection Levels
	{
		get
		{
			if (null == m_mpLevels)
			{
				m_mpLevels = new LevelCollection(this);
			}
			return m_mpLevels;
		}
	}

	public HierarchyOrigin HierarchyOrigin
	{
		get
		{
			int propertyInt = m_mpInternalMetadataObject.GetPropertyInt(22);
			if ((propertyInt & 3) == 3)
			{
				return HierarchyOrigin.ParentChildHierarchy;
			}
			if ((propertyInt & 2) != 0)
			{
				return HierarchyOrigin.AttributeHierarchy;
			}
			return HierarchyOrigin.UserHierarchy;
		}
	}

	public Dimension ParentDimension => m_mpParentDimension;

	public string DisplayFolder => m_mpInternalMetadataObject.GetPropertyString(23);

	public unsafe Member CurrentMember
	{
		get
		{
			//Discarded unreachable code: IL_012c
			//IL_001f: Expected I, but got I8
			//IL_007c: Expected I, but got I8
			//IL_00b1: Expected I, but got I8
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			Member result;
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFHier_003E pFComPtr_003CMDFHier_003E);
				global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bctor_007D(&pFComPtr_003CMDFHier_003E);
				try
				{
					global::IUnknown** ptr3 = (global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_0026((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E));
					m_mpInternalMetadataObject.GetObjectPtr(ptr3);
					if (*(long*)ptr3 == 0L)
					{
						throw new AdomdException(-1053884414);
					}
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue*, MDFormula**, int>)(*(ulong*)(*(long*)ptr2 + 144)))((nint)ptr2, ptr, (MDValue*)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_002EPEAVMDFHier_0040_0040((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
						try
						{
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFormula*, MDMember**, int>)(*(ulong*)(*(long*)ptr2 + 256)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public string DefaultMember => m_mpInternalMetadataObject.GetPropertyString(10);

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(7);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(12);

	public sealed override string UniqueName => m_mpInternalMetadataObject.GetPropertyString(5);

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(4);

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalMetadataObject mpInternalMetadataObject = m_mpInternalMetadataObject;
			if (null != mpInternalMetadataObject)
			{
				mpInternalMetadataObject.Dispose(fDestruction: false);
				m_mpInternalMetadataObject = null;
			}
			m_mpParentDimension = null;
			m_mpLevels = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe Hierarchy(Dimension parentDimension, PCDiscoverRowset* in_pDiscRowset)
	{
		//IL_0031: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		if (parentDimension != null && in_pDiscRowset != null)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFHier_003E pFComPtr_003CMDFHier_003E);
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				MDContext* ptr3 = global::_003CModule_003E.MDDiscoverMetadata_002EGetContext((MDDiscoverMetadata*)in_pDiscRowset);
				long num = global::_003CModule_003E.MDDiscoverHierarchies_002EGetCurrentHier((MDDiscoverHierarchies*)in_pDiscRowset);
				if (global::_003CModule_003E.MDContext_002EIsCubeSet(ptr) && global::_003CModule_003E.MDContext_002EIsCubeSet(ptr3) && global::_003CModule_003E.MDInfo_002ECheckSameObjectUsed(global::_003CModule_003E.MDContext_002EGetCubeInfo(ptr), global::_003CModule_003E.MDContext_002EGetCubeInfo(ptr3)))
				{
					global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bctor_007D(&pFComPtr_003CMDFHier_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long, MDFHier**, int>)(*(ulong*)(*(long*)ptr2 + 240)))((nint)ptr2, ptr, num, global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_0026((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						m_mpInternalMetadataObject = new InternalMetadataObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_002A((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
				}
				else
				{
					m_mpInternalMetadataObject = new InternalMetadataObject();
				}
				m_mpInternalMetadataObject.PopulateProperties(in_pDiscRowset);
				m_mpParentDimension = parentDimension;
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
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

	internal unsafe void GetObjectPtr(global::IUnknown** out_ppObj)
	{
		m_mpInternalMetadataObject.GetObjectPtr(out_ppObj);
		if (*(long*)out_ppObj == 0L)
		{
			throw new AdomdException(-1053884414);
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
