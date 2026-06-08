using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningDistribution : IDisposable, IMetadataObject
{
	internal string name;

	internal MiningValue value;

	internal double support;

	internal double probability;

	internal double variance;

	internal MiningValueType valueType;

	internal PropertyCollection properties;

	internal InternalObject m_parent;

	internal bool namePopulated;

	internal int dmAttribute;

	internal string dmNodeId;

	internal MiningModel parentModel;

	internal MiningAttribute attribute;

	internal MiningContentNode parentNode;

	public PropertyCollection Properties => properties;

	public MiningContentNode ParentNode => parentNode;

	public MiningModel ParentMiningModel => parentModel;

	public MiningValueType ValueType => valueType;

	public double Variance => variance;

	public double Probability => probability;

	public double Support => support;

	public MiningValue Value => value;

	public MiningAttribute Attribute
	{
		get
		{
			if (attribute == null)
			{
				MiningModel miningModel = parentModel;
				if (miningModel != null)
				{
					int num = dmAttribute;
					if (num != -1)
					{
						attribute = miningModel.FindAttribute(num);
					}
					else
					{
						(attribute = new MiningAttribute(Name)).parentModel = parentModel;
					}
				}
			}
			return attribute;
		}
	}

	public sealed override string UniqueName => Name;

	public unsafe sealed override string Name
	{
		get
		{
			//Discarded unreachable code: IL_01d8
			//IL_0054: Expected I, but got I8
			//IL_0078: Expected I, but got I8
			//IL_0109: Expected I, but got I8
			//IL_0143: Expected I, but got I8
			if (!namePopulated)
			{
				namePopulated = true;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDistributionHelper_003E pFComPtr_003CDMDistributionHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMDistributionHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_0026((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
						try
						{
							PFString* ptr2 = null;
							if (dmNodeId != null)
							{
								int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr))), null);
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								ref byte reference = ref *(byte*)dmNodeId;
								if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
								{
									reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
								}
								fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
								{
									try
									{
										int num2 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr3, dmNodeId.Length, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr))), global::_003CModule_003E.PCExecutionContext_002EGetCollation(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)));
										if (num2 < 0)
										{
											throw new AdomdException(num2, revertToErrorCount);
										}
										ptr2 = &pFString;
									}
									catch
									{
										//try-fault
										ptr3 = null;
										throw;
									}
								}
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
							try
							{
								int num3 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr))), null);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMDistributionHelper_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E));
								int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, long*, PFString*, int>)(*(ulong*)(*(long*)ptr4 + 464)))((nint)ptr4, dmAttribute, global::_003CModule_003E.PFToDMStringPtr(ptr2), &pFString2);
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString2)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
								throw;
							}
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDistributionHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDistributionHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDistributionHelper_003E);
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
			InternalObject parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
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

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningDistribution(MiningModel parentModel)
	{
		support = 0.0;
		probability = 0.0;
		variance = 0.0;
		valueType = MiningValueType.PreRenderedString;
		properties = new PropertyCollection();
		m_parent = new InternalObject();
		dmNodeId = null;
		dmAttribute = -1;
		this.parentModel = parentModel;
		attribute = null;
		parentNode = null;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
