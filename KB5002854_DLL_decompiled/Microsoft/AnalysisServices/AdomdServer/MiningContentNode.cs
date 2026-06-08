using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningContentNode : IDisposable, IMetadataObject
{
	internal string name;

	internal string uniqueName;

	internal MiningNodeType type;

	internal double probability;

	internal double marginalProbability;

	internal double support;

	internal double score;

	internal string description;

	internal string nodeRule;

	internal string marginalRule;

	internal string caption;

	internal string parentuniquename;

	internal string shortCaption;

	internal PropertyCollection properties;

	internal MiningDistributionCollection distributions;

	internal long nodeID;

	internal MiningContentNodeCollection ancestors;

	internal MiningContentNodeCollection children;

	internal MiningContentNodeCollection siblings;

	internal MiningContentNodeCollection descendants;

	internal MiningContentNode parent;

	internal MiningModel parentModel;

	internal MiningAttribute attribute;

	internal InternalObject m_parent;

	private bool distributionPopulated;

	private bool scorePopulated;

	public PropertyCollection Properties => properties;

	public MiningModel ParentMiningModel => parentModel;

	public unsafe MiningDistributionCollection Distribution
	{
		get
		{
			//Discarded unreachable code: IL_01ba
			//IL_0076: Expected I, but got I8
			//IL_00a7: Expected I, but got I8
			//IL_00e1: Expected I, but got I8
			//IL_0112: Expected I, but got I8
			//IL_0148: Expected I, but got I8
			if (!distributionPopulated)
			{
				distributionPopulated = true;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDistributionHelper_003E pFComPtr_003CDMDistributionHelper_003E);
							global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMDistributionHelper_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMDistributionHelper**, int>)(*(ulong*)(*(long*)ptr5 + 464)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_0026((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E)));
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, DMDistributionHelper*, int>)(*(ulong*)(*(long*)ptr6 + 528)))((nint)ptr6, ptr2, global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002EPEAVDMDistributionHelper_0040_0040((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E)));
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								distributions.BuildCollection(global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002EPEAVDMDistributionHelper_0040_0040((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E)), this);
								_PFNoAddRefReleaseOnPFComPtr_003CDMDistributionHelper_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E));
								int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 432)))((nint)intPtr);
								if (num5 < 0)
								{
									throw new AdomdException(num5, revertToErrorCount);
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDistributionHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDistributionHelper_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDistributionHelper_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return distributions;
		}
	}

	public unsafe MiningContentNodeCollection Descendants
	{
		get
		{
			if (descendants == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					descendants = new MiningContentNodeCollection(parentModel, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), nodeID, 16uL);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return descendants;
		}
	}

	public unsafe MiningContentNodeCollection Siblings
	{
		get
		{
			if (siblings == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					siblings = new MiningContentNodeCollection(parentModel, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), nodeID, 2uL);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return siblings;
		}
	}

	public unsafe MiningContentNodeCollection Children
	{
		get
		{
			if (children == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					children = new MiningContentNodeCollection(parentModel, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), nodeID, 1uL);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return children;
		}
	}

	public unsafe MiningContentNodeCollection Ancestors
	{
		get
		{
			if (ancestors == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					ancestors = new MiningContentNodeCollection(parentModel, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), nodeID, 32uL);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return ancestors;
		}
	}

	public unsafe string ShortCaption
	{
		get
		{
			//Discarded unreachable code: IL_016f
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d9: Expected I, but got I8
			if (shortCaption == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 472)))((nint)ptr5, ptr2, 5644u, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									shortCaption = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = shortCaption;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe string Caption
	{
		get
		{
			//Discarded unreachable code: IL_016a
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d4: Expected I, but got I8
			if (caption == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 512)))((nint)ptr5, ptr2, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									caption = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = caption;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe string ParentUniqueName
	{
		get
		{
			//Discarded unreachable code: IL_016a
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d4: Expected I, but got I8
			if (parentuniquename == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 520)))((nint)ptr5, ptr2, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									parentuniquename = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = parentuniquename;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe MiningContentNode ParentNode
	{
		get
		{
			if (parent == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MiningContentNodeCollection miningContentNodeCollection = new MiningContentNodeCollection(parentModel, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), nodeID, 4uL);
					if (miningContentNodeCollection.m_parent.Count > 0)
					{
						MiningContentNode miningContentNode = miningContentNodeCollection.m_parent.GetItem(0) as MiningContentNode;
						parent = miningContentNode;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return parent;
		}
	}

	public unsafe string MarginalRule
	{
		get
		{
			//Discarded unreachable code: IL_016f
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d9: Expected I, but got I8
			if (marginalRule == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 472)))((nint)ptr5, ptr2, 5635u, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									marginalRule = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = marginalRule;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe string NodeRule
	{
		get
		{
			//Discarded unreachable code: IL_016f
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d9: Expected I, but got I8
			if (nodeRule == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 472)))((nint)ptr5, ptr2, 5636u, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									nodeRule = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = nodeRule;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe string Description
	{
		get
		{
			//Discarded unreachable code: IL_016f
			//IL_006c: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_00d9: Expected I, but got I8
			if (description == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 472)))((nint)ptr5, ptr2, 5642u, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								if (global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)(&pFVariant)))
								{
									description = PXMGDOMUtils.VarToString(ptr, &pFVariant);
								}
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = description;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe double Score
	{
		get
		{
			//Discarded unreachable code: IL_0174
			//IL_007e: Expected I, but got I8
			//IL_00af: Expected I, but got I8
			//IL_00e0: Expected I, but got I8
			if (!scorePopulated)
			{
				scorePopulated = true;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
						MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
						global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
						try
						{
							PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
							global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
							try
							{
								_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
								int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, uint, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 472)))((nint)ptr5, ptr2, 5643u, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								double num4 = ((!global::_003CModule_003E.PFVariantBase_002EIsR8((PFVariantBase*)(&pFVariant))) ? 0.0 : global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant)));
								score = num4;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return score;
		}
	}

	public double Support => support;

	public double MarginalProbability => marginalProbability;

	public double Probability => probability;

	public MiningNodeType Type => type;

	public unsafe MiningAttribute Attribute
	{
		get
		{
			//Discarded unreachable code: IL_01fa
			//IL_0079: Expected I, but got I8
			//IL_00aa: Expected I, but got I8
			//IL_00d8: Expected I, but got I8
			//IL_0153: Expected I, but got I8
			//IL_0174->IL0179: Incompatible stack types: I vs Ref
			if (attribute == null && parentModel != null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMSimpleContentNavigator_003E pFComPtr_003CDMSimpleContentNavigator_003E);
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bctor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMSimpleContentNavigator**, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_0026((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 480)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out int num4);
							int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, int*, int>)(*(ulong*)(*(long*)ptr5 + 504)))((nint)ptr5, ptr2, &num4);
							if (num3 < 0)
							{
								throw new AdomdException(num3, revertToErrorCount);
							}
							if (num4 != -1)
							{
								attribute = parentModel.FindAttribute(num4);
							}
							else
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
								global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
								try
								{
									int num5 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), global::_003CModule_003E.PCExecutionContext_002EGetCollation(ptr2));
									if (num5 < 0)
									{
										throw new AdomdException(num5, revertToErrorCount);
									}
									_PFNoAddRefReleaseOnPFComPtr_003CDMSimpleContentNavigator_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CDMSimpleContentNavigator_003E_002E_002D_003E((PFComPtrWithParent_003CDMSimpleContentNavigator_003E*)(&pFComPtr_003CDMSimpleContentNavigator_003E));
									int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PFString*, int>)(*(ulong*)(*(long*)ptr6 + 496)))((nint)ptr6, ptr2, &pFString);
									if (num6 < 0)
									{
										throw new AdomdException(num6, revertToErrorCount);
									}
									(attribute = new MiningAttribute(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)))))).parentModel = parentModel;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
								global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMSimpleContentNavigator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D), &pFComPtr_003CDMSimpleContentNavigator_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMSimpleContentNavigator_003E_002E_007Bdtor_007D(&pFComPtr_003CDMSimpleContentNavigator_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			return attribute;
		}
	}

	public sealed override string UniqueName
	{
		get
		{
			if (uniqueName == null)
			{
				uniqueName = string.Copy(Name);
			}
			string text = uniqueName;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public unsafe sealed override string Name
	{
		get
		{
			//Discarded unreachable code: IL_0192
			//IL_006f: Expected I, but got I8
			//IL_009d: Expected I, but got I8
			//IL_0103: Expected I, but got I8
			if (name == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithmNavigation_003E pFComPtr_003CIDMAlgorithmNavigation_003E);
						global::_003CModule_003E.PFComPtr_003CIDMAlgorithmNavigation_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithmNavigation_003E);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMAlgorithmNavigation**, int>)(*(ulong*)(*(long*)ptr3 + 448)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmNavigation_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithmNavigation_003E*)(&pFComPtr_003CIDMAlgorithmNavigation_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmNavigation_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmNavigation_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmNavigation_003E*)(&pFComPtr_003CIDMAlgorithmNavigation_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, int>)(*(ulong*)(*(long*)ptr4 + 40)))((nint)ptr4, nodeID);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
							try
							{
								int num3 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), global::_003CModule_003E.PFGetBinaryCollation());
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmNavigation_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmNavigation_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmNavigation_003E*)(&pFComPtr_003CIDMAlgorithmNavigation_003E));
								int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr5 + 144)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmNavigation_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmNavigation_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmNavigation_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CIDMAlgorithmNavigation_003E_002E_007Bdtor_007D(&pFComPtr_003CIDMAlgorithmNavigation_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			string text = name;
			return (text == null) ? null : string.Copy(text);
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
			InternalObject internalObject = m_parent;
			if (null != internalObject)
			{
				internalObject.Dispose(fDestruction: false);
				m_parent = null;
			}
			MiningContentNode miningContentNode = parent;
			if (null != miningContentNode)
			{
				miningContentNode.Dispose(fDestruction: false);
				parent = null;
			}
			MiningContentNodeCollection miningContentNodeCollection = descendants;
			if (null != miningContentNodeCollection)
			{
				miningContentNodeCollection.Dispose(fDestruction: false);
				descendants = null;
			}
			MiningContentNodeCollection miningContentNodeCollection2 = siblings;
			if (null != miningContentNodeCollection2)
			{
				miningContentNodeCollection2.Dispose(fDestruction: false);
				siblings = null;
			}
			MiningContentNodeCollection miningContentNodeCollection3 = children;
			if (null != miningContentNodeCollection3)
			{
				miningContentNodeCollection3.Dispose(fDestruction: false);
				children = null;
			}
			MiningContentNodeCollection miningContentNodeCollection4 = ancestors;
			if (null != miningContentNodeCollection4)
			{
				miningContentNodeCollection4.Dispose(fDestruction: false);
				ancestors = null;
			}
			MiningDistributionCollection miningDistributionCollection = distributions;
			if (null != miningDistributionCollection)
			{
				miningDistributionCollection.Dispose(fDestruction: false);
				distributions = null;
			}
			PropertyCollection propertyCollection = properties;
			if (null != propertyCollection)
			{
				propertyCollection.Dispose(fDestruction: false);
				properties = null;
			}
			parentModel = null;
			MiningAttribute miningAttribute = attribute;
			if (miningAttribute != null)
			{
				miningAttribute.Dispose(fDestruction: false);
				attribute = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningContentNode(MiningModel parentModel)
	{
		type = MiningNodeType.CustomBase;
		probability = 0.0;
		marginalProbability = 0.0;
		support = 0.0;
		score = 0.0;
		scorePopulated = false;
		distributions = new MiningDistributionCollection(parentModel);
		distributionPopulated = false;
		properties = new PropertyCollection();
		m_parent = new InternalObject();
		this.parentModel = parentModel;
		attribute = null;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
