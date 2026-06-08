using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Level : IDisposable, IMetadataObject
{
	private Hierarchy m_mpParentHierarchy;

	private InternalMetadataObject m_mpInternalMetadataObject;

	private LevelPropertyCollection m_mpLevelPropertyCollection;

	private MemberCollection m_mpMemberCollection;

	public LevelPropertyCollection LevelProperties
	{
		get
		{
			if (null == m_mpLevelPropertyCollection)
			{
				m_mpLevelPropertyCollection = new LevelPropertyCollection(this);
			}
			return m_mpLevelPropertyCollection;
		}
	}

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public Hierarchy ParentHierarchy => m_mpParentHierarchy;

	public int LevelNumber => m_mpInternalMetadataObject.GetPropertyInt(9);

	public long MemberCount => m_mpInternalMetadataObject.GetPropertyLong(23);

	public LevelTypeEnum LevelType => (LevelTypeEnum)m_mpInternalMetadataObject.GetPropertyInt(11);

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(8);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(12);

	public sealed override string UniqueName => m_mpInternalMetadataObject.GetPropertyString(6);

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(5);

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
			m_mpParentHierarchy = null;
			m_mpLevelPropertyCollection = null;
			m_mpMemberCollection = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public MemberCollection GetMembers()
	{
		if (null == m_mpMemberCollection)
		{
			m_mpMemberCollection = new MemberCollection(MDX.GetLevelMembersSet(this, fCalculatedMembers: true));
		}
		return m_mpMemberCollection;
	}

	internal unsafe Level(Hierarchy parentHierarchy, PCDiscoverRowset* in_pDiscRowset)
	{
		//IL_0031: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		if (parentHierarchy != null && in_pDiscRowset != null)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFLevel_003E pFComPtr_003CMDFLevel_003E);
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				MDContext* ptr3 = global::_003CModule_003E.MDDiscoverMetadata_002EGetContext((MDDiscoverMetadata*)in_pDiscRowset);
				long num = global::_003CModule_003E.MDDiscoverLevels_002EGetCurrentLevel((MDDiscoverLevels*)in_pDiscRowset);
				if (global::_003CModule_003E.MDContext_002EIsCubeSet(ptr) && global::_003CModule_003E.MDContext_002EIsCubeSet(ptr3) && global::_003CModule_003E.MDInfo_002ECheckSameObjectUsed(global::_003CModule_003E.MDContext_002EGetCubeInfo(ptr), global::_003CModule_003E.MDContext_002EGetCubeInfo(ptr3)))
				{
					global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bctor_007D(&pFComPtr_003CMDFLevel_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long, MDFLevel**, int>)(*(ulong*)(*(long*)ptr2 + 232)))((nint)ptr2, ptr, num, global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_0026((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						m_mpInternalMetadataObject = new InternalMetadataObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_002A((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
				}
				else
				{
					m_mpInternalMetadataObject = new InternalMetadataObject();
				}
				m_mpInternalMetadataObject.PopulateProperties(in_pDiscRowset);
				m_mpParentHierarchy = parentHierarchy;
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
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
