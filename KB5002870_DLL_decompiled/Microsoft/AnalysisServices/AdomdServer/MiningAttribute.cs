using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
public sealed class MiningAttribute : IDisposable, IMetadataObject
{
	internal int attributeID;

	internal string name;

	internal string shortName;

	internal MiningModelColumn valueColumn;

	internal MiningModelColumn keyColumn;

	internal bool isFSInput;

	internal bool isFSPredictable;

	internal InternalObject m_parent;

	internal MiningModel parentModel;

	private bool flagsPopulated;

	public unsafe MiningFeatureSelection FeatureSelection
	{
		get
		{
			//Discarded unreachable code: IL_00d7
			//IL_005d: Expected I, but got I8
			MiningFeatureSelection miningFeatureSelection = MiningFeatureSelection.NotSelected;
			if (!flagsPopulated && attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, uint*, int>)(*(ulong*)(*(long*)ptr + 488)))((nint)ptr, attributeID, &num2);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					flagsPopulated = true;
					bool flag = (byte)((num2 >> 9) & 1) != 0;
					isFSInput = flag;
					bool flag2 = (byte)((num2 >> 10) & 1) != 0;
					isFSPredictable = flag2;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			}
			bool flag3 = isFSInput;
			if (flag3 && isFSPredictable)
			{
				return MiningFeatureSelection.InputAndOutput;
			}
			if (flag3)
			{
				return MiningFeatureSelection.Input;
			}
			return isFSPredictable ? MiningFeatureSelection.Output : miningFeatureSelection;
		}
	}

	public unsafe bool IsPredictable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//Discarded unreachable code: IL_007b
			//IL_004a: Expected I, but got I8
			if (attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				bool result;
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, uint*, int>)(*(ulong*)(*(long*)ptr + 480)))((nint)ptr, attributeID, &num2);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					result = (byte)((num2 >> 10) & 1) != 0;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				return result;
			}
			return false;
		}
	}

	public unsafe bool IsInput
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//Discarded unreachable code: IL_007b
			//IL_004a: Expected I, but got I8
			if (attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				bool result;
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, uint*, int>)(*(ulong*)(*(long*)ptr + 480)))((nint)ptr, attributeID, &num2);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					result = (byte)((num2 >> 9) & 1) != 0;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				return result;
			}
			return false;
		}
	}

	public unsafe MiningModelColumn KeyColumn
	{
		get
		{
			//Discarded unreachable code: IL_022e
			//IL_0065: Expected I, but got I8
			//IL_011f: Expected I, but got I8
			//IL_0121: Expected I8, but got I
			//IL_0134: Expected I, but got I8
			//IL_0134: Expected I, but got I8
			//IL_00ae: Expected I, but got I8
			//IL_0151: Expected I, but got I8
			//IL_0160: Expected I, but got I8
			//IL_00cb: Expected I, but got I8
			//IL_01ab: Expected I, but got I8
			//IL_01c8: Expected I, but got I8
			//IL_0167->IL016c: Incompatible stack types: I vs Ref
			//IL_00d2->IL00d7: Incompatible stack types: I vs Ref
			//IL_01cf->IL01d4: Incompatible stack types: I vs Ref
			if (keyColumn == null && attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PCMiningModelColumn**, int>)(*(ulong*)(*(long*)ptr + 472)))((nint)ptr, attributeID, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						if (global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)) != null)
						{
							if (global::_003CModule_003E.PCMiningModelColumn_002EIsCase((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr2 + 144)))((nint)ptr2)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									reference = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr + 144)))((nint)intPtr));
								}
								else
								{
									reference = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
								MiningModelColumn miningModelColumn = parentModel.Columns.m_parent.GetItemIgnoreCase(text) as MiningModelColumn;
								keyColumn = miningModelColumn;
							}
							else
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)intPtr2 + 408)))((nint)intPtr2);
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference2;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)num2 + 144)))((nint)num2)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									PFMetadataObjectRoot* intPtr4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)intPtr3 + 408)))((nint)intPtr3);
									reference2 = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr4 + 144)))((nint)intPtr4));
								}
								else
								{
									reference2 = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text2 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
								MiningModelColumn obj = parentModel.Columns.m_parent.GetItemIgnoreCase(text2) as MiningModelColumn;
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference3;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr3 + 144)))((nint)ptr3)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									reference3 = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr5 + 144)))((nint)intPtr5));
								}
								else
								{
									reference3 = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text3 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3));
								MiningModelColumn miningModelColumn2 = obj.Columns.m_parent.GetItemIgnoreCase(text3) as MiningModelColumn;
								keyColumn = miningModelColumn2;
							}
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			}
			return keyColumn;
		}
	}

	public unsafe MiningModelColumn ValueColumn
	{
		get
		{
			//Discarded unreachable code: IL_0246
			//IL_0065: Expected I, but got I8
			//IL_008a: Expected I, but got I8
			//IL_0137: Expected I, but got I8
			//IL_0139: Expected I8, but got I
			//IL_014c: Expected I, but got I8
			//IL_014c: Expected I, but got I8
			//IL_00c6: Expected I, but got I8
			//IL_0169: Expected I, but got I8
			//IL_0178: Expected I, but got I8
			//IL_00e3: Expected I, but got I8
			//IL_01c3: Expected I, but got I8
			//IL_01e0: Expected I, but got I8
			//IL_017f->IL0184: Incompatible stack types: I vs Ref
			//IL_00ea->IL00ef: Incompatible stack types: I vs Ref
			//IL_01e7->IL01ec: Incompatible stack types: I vs Ref
			if (valueColumn == null && attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PCMiningModelColumn**, int>)(*(ulong*)(*(long*)ptr + 464)))((nint)ptr, attributeID, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						if (global::_003CModule_003E.PCMiningModelColumn_002EIsKey((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
						{
							global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_003D(&pFComPtr_003CPCMiningModelColumn_003E, null);
						}
						if (global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)) != null)
						{
							if (global::_003CModule_003E.PCMiningModelColumn_002EIsCase((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr2 + 144)))((nint)ptr2)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									reference = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr + 144)))((nint)intPtr));
								}
								else
								{
									reference = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
								MiningModelColumn miningModelColumn = parentModel.Columns.m_parent.GetItemIgnoreCase(text) as MiningModelColumn;
								valueColumn = miningModelColumn;
							}
							else
							{
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)intPtr2 + 408)))((nint)intPtr2);
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference2;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)num2 + 144)))((nint)num2)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									PFMetadataObjectRoot* intPtr4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)intPtr3 + 408)))((nint)intPtr3);
									reference2 = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr4 + 144)))((nint)intPtr4));
								}
								else
								{
									reference2 = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text2 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2));
								MiningModelColumn obj = parentModel.Columns.m_parent.GetItemIgnoreCase(text2) as MiningModelColumn;
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference3;
								if (0L != (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr3 + 144)))((nint)ptr3)))
								{
									_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
									reference3 = ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr5 + 144)))((nint)intPtr5));
								}
								else
								{
									reference3 = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
								}
								string text3 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3));
								MiningModelColumn miningModelColumn2 = obj.Columns.m_parent.GetItemIgnoreCase(text3) as MiningModelColumn;
								valueColumn = miningModelColumn2;
							}
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			}
			return valueColumn;
		}
	}

	public unsafe string ShortName
	{
		get
		{
			//Discarded unreachable code: IL_0119
			//IL_00a0: Expected I, but got I8
			if (shortName == null && attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
						try
						{
							int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), global::_003CModule_003E.PFGetBinaryCollation());
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PFString*, int>)(*(ulong*)(*(long*)ptr3 + 456)))((nint)ptr3, attributeID, &pFString);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							shortName = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			}
			string text = shortName;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public sealed override string UniqueName => Name;

	public unsafe sealed override string Name
	{
		get
		{
			//Discarded unreachable code: IL_0119
			//IL_00a0: Expected I, but got I8
			if (name == null && attributeID != -1)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
						try
						{
							int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), global::_003CModule_003E.PFGetBinaryCollation());
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PFString*, int>)(*(ulong*)(*(long*)ptr3 + 448)))((nint)ptr3, attributeID, &pFString);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
			}
			string text = name;
			return (text == null) ? null : string.Copy(text);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1706:ShortAcronymsShouldBeUppercase")]
	public int AttributeID => attributeID;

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
			parentModel = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningAttribute(int attrID, uint fsFlags)
	{
		attributeID = attrID;
		name = null;
		shortName = null;
		valueColumn = null;
		keyColumn = null;
		bool flag = (byte)((fsFlags >> 9) & 1) != 0;
		isFSInput = flag;
		bool flag2 = (byte)((fsFlags >> 10) & 1) != 0;
		isFSPredictable = flag2;
		flagsPopulated = true;
		parentModel = null;
		m_parent = new InternalObject();
	}

	internal MiningAttribute(int attrID)
	{
		attributeID = attrID;
		name = null;
		shortName = null;
		valueColumn = null;
		keyColumn = null;
		flagsPopulated = false;
		isFSInput = false;
		isFSPredictable = false;
		parentModel = null;
		m_parent = new InternalObject();
	}

	internal MiningAttribute(string name)
	{
		attributeID = -1;
		this.name = name;
		shortName = null;
		valueColumn = null;
		keyColumn = null;
		flagsPopulated = false;
		isFSInput = false;
		isFSPredictable = false;
		parentModel = null;
		m_parent = new InternalObject();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
