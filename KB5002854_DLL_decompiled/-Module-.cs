using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using _003CCppImplementationDetails_003E;
using _003CCrtImplementationDetails_003E;
using ARC;
using GEL;
using Gfx;
using Math;
using Microsoft.Office.Graphics;
using Mso;
using Mso.Graphics;
using Mso.Logging;
using Mso.Memory;
using Mso.Memory.NoThrow;
using Mso.Timing;
using Ofc;
using std;
using std.chrono;

internal class _003CModule_003E
{
	internal static _0024ArrayType_0024_0024_0024BY0BC_0040_0024_0024CBD _003F_003F_C_0040_0BC_0040EOODALEL_0040Unknown_003F5exception_003F_0024AA_0040/* Not supported: data(55 6E 6B 6E 6F 77 6E 20 65 78 63 65 70 74 69 6F 6E 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4CObject_0040Ofc_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 58 25 C2 00 10 7D AB 00 28 7D AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY08_0024_0024CB_W vwzMXVAttrRequires/* Not supported: data(52 00 65 00 71 00 75 00 69 00 72 00 65 00 73 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0_003FAVruntime_error_0040std_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 72 75 6E 74 69 6D 65 5F 65 72 72 6F 72 40 73 74 64 40 40 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4exception_0040std_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 80 28 C2 00 98 7C AB 00 B0 7C AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_32 _003F_003F_R2system_error_0040std_0040_00408/* Not supported: data(D8 7E AB 00 D0 7D AB 00 50 7D AB 00 60 7C AB 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040system_error_0040std_0040_00408/* Not supported: data(48 39 C2 00 03 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 28 7F AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_18 _003F_003F_R0_003FAVCObject_0040Ofc_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 43 4F 62 6A 65 63 74 40 4F 66 63 40 40 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4runtime_error_0040std_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 A8 28 C2 00 90 7D AB 00 A8 7D AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4_System_error_0040std_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 20 39 C2 00 18 7E AB 00 30 7E AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040bad_cast_0040std_0040_00408/* Not supported: data(80 3B C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 98 7E AB 00 00 00 00 00 00 00 00 00) */;

	internal static FixedBstrT_003C11_003E c_bstrRelAttrTargetMode_raw/* Not supported: data(00 00 00 00 14 00 00 00 54 00 61 00 72 00 67 00 65 00 74 00 4D 00 6F 00 64 00 65 00 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x758528ba_002EfailFast/*Field data (rva=0xc2a87e) could not be foundin any section!*/;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040runtime_error_0040std_0040_00408/* Not supported: data(A8 28 C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 90 7D AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0_003FAVInvalidCastException_0040ARC_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 49 6E 76 61 6C 69 64 43 61 73 74 45 78 63 65 70 74 69 6F 6E 40 41 52 43 40 40 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_24 _003F_003F_R2_System_error_0040std_0040_00408/* Not supported: data(D0 7D AB 00 50 7D AB 00 60 7C AB 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_23 _003F_003F_R0_003FAVsystem_error_0040std_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 73 79 73 74 65 6D 5F 65 72 72 6F 72 40 73 74 64 40 40 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7CObject_0040Ofc_0040_00406B_0040/* Not supported: data(C0 20 01 80 01 00 00 00 A8 7D AB 80 01 00 00 00) */;

	internal static FixedBstrT_003C4_003E c_bstrDefaultRelIDPrefix_raw/* Not supported: data(00 00 00 00 06 00 00 00 72 00 49 00 64 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040exception_0040std_0040_00408/* Not supported: data(80 28 C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 98 7C AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4system_error_0040std_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 48 39 C2 00 28 7F AB 00 40 7F AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY08_0024_0024CB_W vwzMXVElemFallback/* Not supported: data(46 00 61 00 6C 00 6C 00 62 00 61 00 63 00 6B 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3_System_error_0040std_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 03 00 00 00 F8 7D AB 00 00 00 00 00) */;

	internal static FixedBstrT_003C9_003E c_bstrRelAttrTargetModeExternal_raw/* Not supported: data(00 00 00 00 10 00 00 00 45 00 78 00 74 00 65 00 72 00 6E 00 61 00 6C 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY06_0024_0024CB_W vwzMXVElemChoice/* Not supported: data(43 00 68 00 6F 00 69 00 63 00 65 00 00 00) */;

	internal static int _003F_0024TSS0_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404HA/*Field data (rva=0xc6a808) could not be foundin any section!*/;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2bad_cast_0040std_0040_00408/* Not supported: data(58 7E AB 00 60 7C AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2exception_0040std_0040_00408/* Not supported: data(60 7C AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__ThrowInfo _TI1_003FAVInvalidCastException_0040ARC_0040_0040/* Not supported: data(00 00 00 00 30 D9 00 00 00 00 00 00 88 9A BB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02Q6AXXZ _003F_003F_7bad_cast_0040std_0040_00406B_0040/* Not supported: data(30 30 6C 80 01 00 00 00 60 EC 01 80 01 00 00 00 40 7F AB 80 01 00 00 00) */;

	internal static FixedBstrT_003C5_003E c_bstrRelAttrType_raw/* Not supported: data(00 00 00 00 08 00 00 00 54 00 79 00 70 00 65 00 00 00 00 00) */;

	internal static FixedBstrT_003C3_003E c_bstrRelAttrID_raw/* Not supported: data(00 00 00 00 04 00 00 00 49 00 64 00 00 00 00 00) */;

	internal static GEL.Matrix9A _003Fs_identityMatrix_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404U32_0040A/*Field data (rva=0xc6a7d8) could not be foundin any section!*/;

	internal static _0024ArrayType_0024_0024_0024BY0BB_0040_0024_0024CB_W vwzMXVElemAC/* Not supported: data(41 00 6C 00 74 00 65 00 72 00 6E 00 61 00 74 00 65 00 43 00 6F 00 6E 00 74 00 65 00 6E 00 74 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_19 _003F_003F_R0_003FAVbad_cast_0040std_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 62 61 64 5F 63 61 73 74 40 73 74 64 40 40 00) */;

	internal static FixedBstrT_003C65_003E c_bstrRecoveredRelType_raw/* Not supported: data(00 00 00 00 80 00 00 00 68 00 74 00 74 00 70 00 3A 00 2F 00 2F 00 73 00 63 00 68 00 65 00 6D 00 61 00 73 00 2E 00 6D 00 69 00 63 00 72 00 6F 00 73 00 6F 00 66 00 74 00 2E 00 63 00 6F 00 6D 00 2F 00 6F 00 66 00 66 00 69 00 63 00 65 00 2F 00 32 00 30 00 30 00 36 00 2F 00 72 00 65 00 6C 00 61 00 74 00 69 00 6F 00 6E 00 73 00 68 00 69 00 70 00 73 00 2F 00 72 00 65 00 63 00 6F 00 76 00 65 00 72 00 65 00 64 00 00 00 00 00) */;

	internal static _0024_s__CatchableTypeArray_0024_extraBytes_8 _CTA1_003FAVInvalidCastException_0040ARC_0040_0040/* Not supported: data(01 00 00 00 60 9A BB 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02Q6AXXZ _003F_003F_7exception_0040std_0040_00406B_0040/* Not supported: data(00 30 6C 80 01 00 00 00 60 EC 01 80 01 00 00 00 28 7D AB 80 01 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3exception_0040std_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 88 7C AB 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02Q6AXXZ _003F_003F_7runtime_error_0040std_0040_00406B_0040/* Not supported: data(10 30 6C 80 01 00 00 00 60 EC 01 80 01 00 00 00 30 7E AB 80 01 00 00 00) */;

	internal static FixedBstrT_003C9_003E c_bstrRelAttrTargetModeInternal_raw/* Not supported: data(00 00 00 00 10 00 00 00 49 00 6E 00 74 00 65 00 72 00 6E 00 61 00 6C 00 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3CObject_0040Ofc_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 00 7D AB 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02Q6AXXZ _003F_003F_7_System_error_0040std_0040_00406B_0040/* Not supported: data(20 30 6C 80 01 00 00 00 60 EC 01 80 01 00 00 00 B0 7E AB 80 01 00 00 00) */;

	internal static _s__CatchableType _CT_003F_003F_R0_003FAVInvalidCastException_0040ARC_0040_0040_004081/* Not supported: data(00 00 00 00 30 69 C2 00 00 00 00 00 FF FF FF FF 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040CObject_0040Ofc_0040_00408/* Not supported: data(58 25 C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 10 7D AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040_System_error_0040std_0040_00408/* Not supported: data(20 39 C2 00 02 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 18 7E AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3bad_cast_0040std_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 80 7E AB 00 00 00 00 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x758528ba_002EMarkingLeak/*Field data (rva=0xc2a87d) could not be foundin any section!*/;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4bad_cast_0040std_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 80 3B C2 00 98 7E AB 00 B0 7E AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02_0024_0024CB_W Ofc_002EPLACEHOLDER0/* Not supported: data(5E 00 30 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02_0024_0024CB_W Ofc_002EPLACEHOLDER1/* Not supported: data(5E 00 31 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2runtime_error_0040std_0040_00408/* Not supported: data(50 7D AB 00 60 7C AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static FixedBstrT_003C13_003E c_bstrRelElement_raw/* Not supported: data(00 00 00 00 18 00 00 00 52 00 65 00 6C 00 61 00 74 00 69 00 6F 00 6E 00 73 00 68 00 69 00 70 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0_003FAV_System_error_0040std_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 5F 53 79 73 74 65 6D 5F 65 72 72 6F 72 40 73 74 64 40 40 00) */;

	internal static FixedBstrT_003C5_003E c_bstrNullRelTarget_raw/* Not supported: data(00 00 00 00 08 00 00 00 4E 00 55 00 4C 00 4C 00 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3system_error_0040std_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 04 00 00 00 00 7F AB 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY05_0024_0024CBH msorgUPSupported/* Not supported: data(00 00 00 00 01 00 00 00 02 00 00 00 03 00 00 00 0F 00 00 00 10 00 00 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x758528ba_002EthrowNew/*Field data (rva=0xc2a87c) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0_003FAVexception_0040std_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 65 78 63 65 70 74 69 6F 6E 40 73 74 64 40 40 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2CObject_0040Ofc_0040_00408/* Not supported: data(D8 7C AB 00 00 00 00 00 00 00 00 00) */;

	internal static FixedBstrT_003C14_003E c_bstrRelsElement_raw/* Not supported: data(00 00 00 00 1A 00 00 00 52 00 65 00 6C 00 61 00 74 00 69 00 6F 00 6E 00 73 00 68 00 69 00 70 00 73 00 00 00) */;

	internal static FixedBstrT_003C7_003E c_bstrRelAttrTarget_raw/* Not supported: data(00 00 00 00 0C 00 00 00 54 00 61 00 72 00 67 00 65 00 74 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY02Q6AXXZ _003F_003F_7system_error_0040std_0040_00406B_0040/* Not supported: data(60 30 6C 80 01 00 00 00 60 EC 01 80 01 00 00 00 02 00 00 06 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3runtime_error_0040std_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 78 7D AB 00 00 00 00 00) */;

	public unsafe static delegate*<exception*, uint, void*> __m2mep_0040_003F_003F_Eexception_0040std_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(02 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<bad_cast*, uint, void*> __m2mep_0040_003F_003F_Ebad_cast_0040std_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(03 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<runtime_error*, uint, void*> __m2mep_0040_003F_003F_Eruntime_error_0040std_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(07 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<_System_error*, uint, void*> __m2mep_0040_003F_003F_E_System_error_0040std_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(0D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<system_error*, uint, void*> __m2mep_0040_003F_003F_Esystem_error_0040std_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(0F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<byte*, byte*, uint, void> __m2mep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(34 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<byte*, uint, void> __m2mep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(35 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<byte*, byte*, uint, void> __m2mep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040URect_0040GEL_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(38 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(40 30 6C 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040N_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(60 07 01 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040N_002400_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(B4 FE 49 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040URect_0040GEL_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(50 30 6C 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(70 30 6C 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040URect_0040GEL_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(CC FE 49 80 01 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x0ff4ffac_002EfailFast/*Field data (rva=0xc2aefa) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x0ff4ffac_002EMarkingLeak/*Field data (rva=0xc2aef9) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x0ff4ffac_002EthrowNew/*Field data (rva=0xc2aef8) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0_003FAVException_0040ARC_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 45 78 63 65 70 74 69 6F 6E 40 41 52 43 40 40 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 08 80 AB 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 00 1B C2 00 A0 7F AB 00 B8 7F AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 88 80 AB 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 1B C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 A0 7F AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(90 30 6C 80 01 00 00 00 B8 80 AB 80 01 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x8a65417e_002EfailFast/*Field data (rva=0xc2b326) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_41 _003F_003F_R0_003FAVFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 46 69 6C 74 65 72 31 44 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(68 7F AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(60 80 AB 00 68 7F AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 40 1B C2 00 20 80 AB 00 38 80 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 90 7F AB 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_48 _003F_003F_R0_003FAVSharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 53 68 61 72 70 65 6E 46 69 6C 74 65 72 31 44 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x8a65417e_002EMarkingLeak/*Field data (rva=0xc2b325) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_45 _003F_003F_R0_003FAVBlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 42 6C 75 72 46 69 6C 74 65 72 31 44 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(80 1B C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 A0 80 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(80 30 6C 80 01 00 00 00 38 80 AB 80 01 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(A0 30 6C 80 01 00 00 00 54 00 00 06 00 00 00 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x8a65417e_002EthrowNew/*Field data (rva=0xc2b324) could not be foundin any section!*/;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(E0 7F AB 00 68 7F AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(40 1B C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 20 80 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 80 1B C2 00 A0 80 AB 00 B8 80 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	public unsafe static delegate*<Filter1D*, uint, void*> __m2mep_0040_003F_003F_EFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(54 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<BlurFilter1D*, uint, void*> __m2mep_0040_003F_003F_EBlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(57 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<SharpenFilter1D*, uint, void*> __m2mep_0040_003F_003F_ESharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(5A 00 00 06 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(B0 30 6C 80 01 00 00 00 B0 81 AB 80 01 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 08 81 AB 00 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0xbb8d5be3_002EfailFast/*Field data (rva=0xc2b752) could not be foundin any section!*/;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(E0 80 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(C0 30 6C 80 01 00 00 00 60 00 00 06 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(C0 1B C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 18 81 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(10 1C C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 98 81 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 C0 1B C2 00 18 81 AB 00 30 81 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0xbb8d5be3_002EMarkingLeak/*Field data (rva=0xc2b751) could not be foundin any section!*/;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 10 1C C2 00 98 81 AB 00 B0 81 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_50 _003F_003F_R0_003FAVImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 49 6D 61 67 65 4E 65 69 67 68 62 6F 72 68 6F 6F 64 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(58 81 AB 00 E0 80 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0xbb8d5be3_002EthrowNew/*Field data (rva=0xc2b750) could not be foundin any section!*/;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 80 81 AB 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_52 _003F_003F_R0_003FAVMedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 4D 65 64 69 61 6E 46 69 6C 74 65 72 33 78 33 50 6C 75 73 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	public unsafe static delegate*<ImageNeighborhood*, uint, void*> __m2mep_0040_003F_003F_EImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(60 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<MedianFilter3x3Plus*, uint, void*> __m2mep_0040_003F_003F_EMedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(65 00 00 06 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x9c5301fd_002EfailFast/*Field data (rva=0xc2bbbe) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x9c5301fd_002EMarkingLeak/*Field data (rva=0xc2bbbd) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x9c5301fd_002EthrowNew/*Field data (rva=0xc2bbbc) could not be foundin any section!*/;

	internal static _0024ArrayType_0024_0024_0024BY0BA_0040_0024_0024CBD _003F_003F_C_0040_0BA_0040NMFGOKJN_0040AddDllDirectory_003F_0024AA_0040/* Not supported: data(41 64 64 44 6C 6C 44 69 72 65 63 74 6F 72 79 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0N_0040_0024_0024CB_W _003F_003F_C_0040_1BK_0040MGMFAEKH_0040_003F_0024AAk_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAe_003F_0024AAl_003F_0024AA3_003F_0024AA2_003F_0024AA_003F4_003F_0024AAd_003F_0024AAl_003F_0024AAl_003F_0024AA_003F_0024AA_0040/* Not supported: data(6B 00 65 00 72 00 6E 00 65 00 6C 00 33 00 32 00 2E 00 64 00 6C 00 6C 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00_0024_0024CB_W _003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040/* Not supported: data(00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0BD_0040_0024_0024CB_W _003F_003F_C_0040_1CG_0040MIDPOAJM_0040_003F_0024AAS_003F_0024AAh_003F_0024AAa_003F_0024AAp_003F_0024AAe_003F_0024AAB_003F_0024AAu_003F_0024AAi_003F_0024AAl_003F_0024AAd_003F_0024AAe_003F_0024AAr_003F_0024AAD_003F_0024AAo_003F_0024AAt_003F_0024AAN_003F_0024AAe_003F_0024AAt_003F_0024AA_003F_0024AA_0040/* Not supported: data(53 00 68 00 61 00 70 00 65 00 42 00 75 00 69 00 6C 00 64 00 65 00 72 00 44 00 6F 00 74 00 4E 00 65 00 74 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0M_0040_0024_0024CB_W _003F_003F_C_0040_1BI_0040BNAEGHBJ_0040_003F_0024AAg_003F_0024AAd_003F_0024AAi_003F_0024AAp_003F_0024AAl_003F_0024AAu_003F_0024AAs_003F_0024AA_003F4_003F_0024AAd_003F_0024AAl_003F_0024AAl_003F_0024AA_003F_0024AA_0040/* Not supported: data(67 00 64 00 69 00 70 00 6C 00 75 00 73 00 2E 00 64 00 6C 00 6C 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0P_0040_0024_0024CBD _003F_003F_C_0040_0P_0040NIGHOHPH_0040GdiplusStartup_003F_0024AA_0040/* Not supported: data(47 64 69 70 6C 75 73 53 74 61 72 74 75 70 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0BA_0040_0024_0024CBD _003F_003F_C_0040_0BA_0040OMKIAPCJ_0040GdiplusShutdown_003F_0024AA_0040/* Not supported: data(47 64 69 70 6C 75 73 53 68 75 74 64 6F 77 6E 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_26 _003F_003F_R0PEBUITextureTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 54 65 78 74 75 72 65 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_25 _003F_003F_R0PEBUIMetafilePlus_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4D 65 74 61 66 69 6C 65 50 6C 75 73 40 47 45 4C 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_15 _003F_003F_R0PEBUIDC_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 44 43 40 47 45 4C 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_26 _003F_003F_R0PEBVD2DPrinterInfo_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 56 44 32 44 50 72 69 6E 74 65 72 49 6E 66 6F 40 47 66 78 40 40 00) */;

	internal static TPtr_003CARC_003A_003AIFactory_003E Mso_002EGraphics_002Eg_pPublicFactory/*Field data (rva=0xc2bf78) could not be foundin any section!*/;

	internal unsafe static delegate*<void> Mso_002EGraphics_002E_003FA0x41d0ed77_002Eg_pPublicFactory_0024initializer_0024/* Not supported: data(73 00 00 06 00 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIScene2D_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(38 92 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_25 _003F_003F_R0PEBUIBitmapTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 42 69 74 6D 61 70 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_26 _003F_003F_R0PEBUITextPrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 54 65 78 74 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBVD2DPrinterInfo_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(E8 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUILineBender_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A8 1C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x41d0ed77_002EfailFast/*Field data (rva=0xc2bf6a) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0PEBUIFigureStyle_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 46 69 67 75 72 65 53 74 79 6C 65 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_41 _003F_003F_R0PEBUIAirSpaceVirtualTextureTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 41 69 72 53 70 61 63 65 56 69 72 74 75 61 6C 54 65 78 74 75 72 65 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0PEBUISingleWindowTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 53 69 6E 67 6C 65 57 69 6E 64 6F 77 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0PEBUIPrinter_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 72 69 6E 74 65 72 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_25 _003F_003F_R0PEBUIWindowTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 57 69 6E 64 6F 77 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_34 _003F_003F_R0PEBUIAirSpaceTextureTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 41 69 72 53 70 61 63 65 54 65 78 74 75 72 65 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIScene3D_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(60 92 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIBitmapTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(D8 6B C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUICommandListTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(D0 1C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_26 _003F_003F_R0PEBUIPathPrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 61 74 68 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMultiFigurePrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(58 77 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPrinter_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(C0 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0PEBUIPrinterInfo_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 72 69 6E 74 65 72 49 6E 66 6F 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUID2DTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(28 1D C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_21 _003F_003F_R0PEBUIDCTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 44 43 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIGlyphsPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(98 76 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIGroupShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A8 6F C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIImagePrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(F8 76 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPrinterTile_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(98 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_27 _003F_003F_R0PEBUIImagePrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 49 6D 61 67 65 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIFigurePrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(D8 75 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIWindowTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(68 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIGraphicsDev_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(F8 93 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIWindow_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A0 93 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPrinter_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A0 6A C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIDCTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(00 1D C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_30 _003F_003F_R0PEBUIMultiWindowTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4D 75 6C 74 69 57 69 6E 64 6F 77 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_28 _003F_003F_R0PEBUIInkShapeBuilder_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 49 6E 6B 53 68 61 70 65 42 75 69 6C 64 65 72 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_22 _003F_003F_R0PEBUIOffscreen_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4F 66 66 73 63 72 65 65 6E 40 47 45 4C 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_26 _003F_003F_R0PEBUIPlaneGeometry_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 6C 61 6E 65 47 65 6F 6D 65 74 72 79 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0PEBUIMarkupShapeBuilder_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4D 61 72 6B 75 70 53 68 61 70 65 42 75 69 6C 64 65 72 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_30 _003F_003F_R0PEBUICommandListTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 43 6F 6D 6D 61 6E 64 4C 69 73 74 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0PEBUIScene2D_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 53 63 65 6E 65 32 44 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIViewScale_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(80 1C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_23 _003F_003F_R0PEBUILineBender_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4C 69 6E 65 42 65 6E 64 65 72 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIDC_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(78 94 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIDevice_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(C8 6A C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPathPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(28 77 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUITextPrimitive_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(C8 76 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUITarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(40 6D C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0PEBUIPrinter_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 72 69 6E 74 65 72 40 47 45 4C 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIFigureStyle_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(58 1C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMarkupShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(10 6F C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMarkupMetafilePlus_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(C8 93 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPlaneGeometry_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A0 8C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TPtr_003CARC_003A_003AIFactory_003E Mso_002EGraphics_002Eg_p2DFactory/*Field data (rva=0xc2bf70) could not be foundin any section!*/;

	internal unsafe static delegate*<void> Mso_002EGraphics_002E_003FA0x41d0ed77_002Eg_p2DFactory_0024initializer_0024/* Not supported: data(75 00 00 06 00 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMetafilePlus_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(20 94 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIAirSpaceVirtualTextureTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(F0 6A C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_25 _003F_003F_R0PEBUIShapeBuilder_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 53 68 61 70 65 42 75 69 6C 64 65 72 40 47 66 78 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUISpriteTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A0 91 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0PEBUIFigureShapeBuilder_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 46 69 67 75 72 65 53 68 61 70 65 42 75 69 6C 64 65 72 40 47 66 78 40 40 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x41d0ed77_002EMarkingLeak/*Field data (rva=0xc2bf69) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_19 _003F_003F_R0PEBUITarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_28 _003F_003F_R0PEBUIFigurePrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 46 69 67 75 72 65 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_19 _003F_003F_R0PEBUIDevice_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 44 65 76 69 63 65 40 47 45 4C 40 40 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIInkShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(40 6F C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_30 _003F_003F_R0PEBUIGroupShapeBuilder_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 47 72 6F 75 70 53 68 61 70 65 42 75 69 6C 64 65 72 40 47 66 78 40 40 00) */;

	internal static ulong _003FA0x41d0ed77_002Eg_gdiplusToken/*Field data (rva=0xc2bd48) could not be foundin any section!*/;

	internal static int _003Fs_moduleTag_0040TypeInfo_0040Ofc_0040_00402HB/* Not supported: data(00 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUISingleWindowTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(38 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIOffscreen_0040GEL_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(50 94 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIFigureShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(08 70 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIMultiWindowTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(08 6C C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIAirSpaceTextureTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(70 6B C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUITextureTarget_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(A8 6B C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIPrinterInfo_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(18 6D C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static TypeInfo _003Fc_typeInfo_0040_003F_0024TypeInfoImpl_0040PEBUIShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_00402VTypeInfo_00402_0040B/* Not supported: data(38 70 C2 80 01 00 00 00 D0 0A 74 80 01 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_25 _003F_003F_R0PEBUISpriteTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 53 70 72 69 74 65 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0PEBUIPrinterTile_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 50 72 69 6E 74 65 72 54 69 6C 65 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_22 _003F_003F_R0PEBUID2DTarget_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 44 32 44 54 61 72 67 65 74 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_20 _003F_003F_R0PEBUIScene3D_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 53 63 65 6E 65 33 44 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_22 _003F_003F_R0PEBUIViewScale_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 56 69 65 77 53 63 61 6C 65 40 47 66 78 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_33 _003F_003F_R0PEBUIMultiFigurePrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4D 75 6C 74 69 46 69 67 75 72 65 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x41d0ed77_002EthrowNew/*Field data (rva=0xc2bf68) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0PEBUIMarkupMetafilePlus_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 4D 61 72 6B 75 70 4D 65 74 61 66 69 6C 65 50 6C 75 73 40 47 45 4C 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_28 _003F_003F_R0PEBUIGlyphsPrimitive_0040Gfx_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 47 6C 79 70 68 73 50 72 69 6D 69 74 69 76 65 40 47 66 78 40 40 00) */;

	internal unsafe static HINSTANCE__* g_hModuleGdiplus/*Field data (rva=0xc2bbc0) could not be foundin any section!*/;

	internal static _0024_TypeDescriptor_0024_extraBytes_24 _003F_003F_R0PEBUIGraphicsDev_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 47 72 61 70 68 69 63 73 44 65 76 40 47 45 4C 40 40 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_19 _003F_003F_R0PEBUIWindow_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 50 45 42 55 49 57 69 6E 64 6F 77 40 47 45 4C 40 40 00) */;

	public unsafe static delegate*<IFactory*> __m2mep_0040_003FGetPublicFactory_0040Graphics_0040Mso_0040_0040_0024_0024FYAAEAUIFactory_0040ARC_0040_0040XZ/* Not supported: data(7C 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<FactoryUsage, IFactory*> __m2mep_0040_003FGetPublicFactory_0040Graphics_0040Mso_0040_0040_0024_0024FYAAEAUIFactory_0040ARC_0040_0040W4FactoryUsage_004012_0040_0040Z/* Not supported: data(7D 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<FactoryOptions*, IFactory**, char*, bool> __m2mep_0040_003FCreatePrivateFactory_0040Graphics_0040Mso_0040_0040_0024_0024FYA_NAEBUFactoryOptions_004012_0040PEAPEAUIFactory_0040ARC_0040_0040PEB_W_0040Z/* Not supported: data(7E 00 00 06 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x7fb3735f_002EfailFast/*Field data (rva=0xc2c412) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x7fb3735f_002EMarkingLeak/*Field data (rva=0xc2c411) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x7fb3735f_002EthrowNew/*Field data (rva=0xc2c410) could not be foundin any section!*/;

	internal static _0024ArrayType_0024_0024_0024BY05_0024_0024CB_W _003F_003F_C_0040_1M_0040EDFCMCJD_0040_003F_0024AAF_003F_0024AAF_003F_0024AA_003F4_003F_0024AAF_003F_0024AAF_003F_0024AA_003F_0024AA_0040/* Not supported: data(46 00 46 00 2E 00 46 00 46 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY03_0024_0024CB_W _003F_003F_C_0040_17NCJNOPAM_0040_003F_0024AA0_003F_0024AA_003F4_003F_0024AA0_003F_0024AA_003F_0024AA_0040/* Not supported: data(30 00 2E 00 30 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_35 _003F_003F_R0_003FAUIStructuredTrace_0040Logging_0040Mso_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 55 49 53 74 72 75 63 74 75 72 65 64 54 72 61 63 65 40 4C 6F 67 67 69 6E 67 40 4D 73 6F 40 40 00) */;

	internal static _0024ArrayType_0024_0024_0024BY03Q6AXXZ _003F_003F_7StructuredHr_0040Logging_0040Mso_0040_00406B_0040/* Not supported: data(34 3C 03 80 01 00 00 00 00 31 6C 80 01 00 00 00 34 46 01 80 01 00 00 00 84 00 00 06 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040IStructuredTrace_0040Logging_0040Mso_0040_00408/* Not supported: data(80 1D C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 10 82 AB 00 00 00 00 00 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x8f149b64_002EfailFast/*Field data (rva=0xc2cab6) could not be foundin any section!*/;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3IStructuredTrace_0040Logging_0040Mso_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 00 82 AB 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2StructuredHr_0040Logging_0040Mso_0040_00408/* Not supported: data(D8 81 AB 00 28 82 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_31 _003F_003F_R0_003FAUStructuredHr_0040Logging_0040Mso_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 55 53 74 72 75 63 74 75 72 65 64 48 72 40 4C 6F 67 67 69 6E 67 40 4D 73 6F 40 40 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3StructuredHr_0040Logging_0040Mso_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 50 82 AB 00 00 00 00 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x8f149b64_002EMarkingLeak/*Field data (rva=0xc2cab5) could not be foundin any section!*/;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040StructuredHr_0040Logging_0040Mso_0040_00408/* Not supported: data(50 1D C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 68 82 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2IStructuredTrace_0040Logging_0040Mso_0040_00408/* Not supported: data(28 82 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4StructuredHr_0040Logging_0040Mso_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 50 1D C2 00 68 82 AB 00 80 82 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal unsafe static char* Mso_002EFontService_002EClient_002EwzCatalogVersionFailed/* Not supported: data(20 43 79 80 01 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY04_0024_0024CBI Mso_002EFontService_002EClient_002EretryIntervals/* Not supported: data(B8 0B 00 00 58 1B 00 00 20 4E 00 00 D8 D6 00 00 20 42 02 00) */;

	internal unsafe static char* Mso_002EFontService_002EClient_002EwzCatalogVersionBRS/* Not supported: data(18 43 79 80 01 00 00 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x8f149b64_002EthrowNew/*Field data (rva=0xc2cab4) could not be foundin any section!*/;

	public unsafe static delegate*<StructuredHr*, uint, void*> __m2mep_0040_003F_003F_EStructuredHr_0040Logging_0040Mso_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(84 00 00 06 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x035138b1_002EfailFast/*Field data (rva=0xc2cdba) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x035138b1_002EMarkingLeak/*Field data (rva=0xc2cdb9) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x035138b1_002EthrowNew/*Field data (rva=0xc2cdb8) could not be foundin any section!*/;

	public unsafe static delegate*<ulong, void*> __m2mep_0040_003FMalloc_0040Ofc_0040_0040_0024_0024FYAPEAX_K_0040Z/* Not supported: data(8E 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, void> __m2mep_0040_003FFree_0040Ofc_0040_0040_0024_0024FYAXPEAX_0040Z/* Not supported: data(8F 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, int*, char*, delegate* unmanaged[Cdecl, Cdecl]<HDC__*, int*, int>, int> __m2mep_0040_003FMsoIsTTEmbeddingEnabledEx_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040PEAHPEB_WP6AJ01_0040Z_0040Z/* Not supported: data(90 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, int, int, uint, tagRECT*, char*, uint, int*, uint, _FLCS*, int> __m2mep_0040_003FMsoExtTextOutWEx_0040_0040_0024_0024J0YAHPEAUHDC___0040_0040HHIPEBUtagRECT_0040_0040PEB_WIPEBHIPEAU_FLCS_0040_0040_0040Z/* Not supported: data(91 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<char*, void**, _PRINTER_DEFAULTSW*, int> __m2mep_0040_003FMsoOpenPrinterW_0040_0040_0024_0024J0YAHPEB_WPEAPEAXPEAU_PRINTER_DEFAULTSW_0040_0040_0040Z/* Not supported: data(92 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, int> __m2mep_0040_003FMsoClosePrinter_0040_0040_0024_0024J0YAHPEAX_0040Z/* Not supported: data(93 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, char*, int, tagSIZE*, uint, uint, _FLCS*, int> __m2mep_0040_003FMsoGetTextExtentPointWEx_0040_0040_0024_0024J0YAHPEAUHDC___0040_0040PEB_WHPEAUtagSIZE_0040_0040IIPEAU_FLCS_0040_0040_0040Z/* Not supported: data(94 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, int, int, int, _MsoDocexStructNode*, int> __m2mep_0040_003FMsoHrBeginStructNodeInEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040HHHPEBU_MsoDocexStructNode_0040_0040_0040Z/* Not supported: data(95 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, int> __m2mep_0040_003FMsoHrEndStructContentNodeInEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040_0040Z/* Not supported: data(96 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, uint, ushort*, char*, int, int> __m2mep_0040_003FMsoHrBeginTextRunInEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040KPEBGPEB_WH_0040Z/* Not supported: data(97 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, int> __m2mep_0040_003FMsoHrEndTextRunInEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040_0040Z/* Not supported: data(98 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, char*, tagRECT*, int> __m2mep_0040_003FMsoHrEmitExternalHyperlinkToEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040PEB_WPEBUtagRECT_0040_0040_0040Z/* Not supported: data(99 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, uint, float, float, float, tagRECT*, int> __m2mep_0040_003FMsoHrEmitInternalHyperlinkToEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040KMMMPEBUtagRECT_0040_0040_0040Z/* Not supported: data(9A 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HDC__*, char*, int> __m2mep_0040_003FMsoHrEmitPageNameToEmf_0040_0040_0024_0024J0YAJPEAUHDC___0040_0040PEB_W_0040Z/* Not supported: data(9B 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<char*, uint, _MSOABORT*, char*, int, IMsoBlip*> __m2mep_0040_003FMsoPibFromWzOptions_0040_0040_0024_0024J0YAPEAUIMsoBlip_0040_0040PEB_WKPEAU_MSOABORT_0040_00400H_0040Z/* Not supported: data(9C 00 00 06 00 00 00 00) */;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3_003F_0024IPolygonSink_0040UPoint_0040GEL_0040_0040_0040GEL_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 01 00 00 00 D0 82 AB 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(C0 1D C2 00 01 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 38 83 AB 00 00 00 00 00 00 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0x7e817253_002EfailFast/*Field data (rva=0xc2d746) could not be foundin any section!*/;

	internal static _s__RTTIClassHierarchyDescriptor _003F_003F_R3HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(00 00 00 00 00 00 00 00 02 00 00 00 20 83 AB 00 00 00 00 00) */;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_16 _003F_003F_R2HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00408/* Not supported: data(A8 82 AB 00 F8 82 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_38 _003F_003F_R0_003FAU_003F_0024IPolygonSink_0040UPoint_0040GEL_0040_0040_0040GEL_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 55 3F 24 49 50 6F 6C 79 67 6F 6E 53 69 6E 6B 40 55 50 6F 69 6E 74 40 47 45 4C 40 40 40 47 45 4C 40 40 00) */;

	internal static _s__RTTICompleteObjectLocator2 _003F_003F_R4HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(01 00 00 00 00 00 00 00 00 00 00 00 C0 1D C2 00 38 83 AB 00 50 83 AB 00 00 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _s__RTTIBaseClassDescriptor2 _003F_003F_R1A_0040_003F0A_0040EA_0040_003F_0024IPolygonSink_0040UPoint_0040GEL_0040_0040_0040GEL_0040_00408/* Not supported: data(10 1E C2 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 40 00 00 00 E0 82 AB 00 00 00 00 00 00 00 00 00) */;

	internal static _0024_TypeDescriptor_0024_extraBytes_58 _003F_003F_R0_003FAVHitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_0040_00408/* Not supported: data(C0 D3 6F 80 01 00 00 00 00 00 00 00 00 00 00 00 2E 3F 41 56 48 69 74 54 65 73 74 50 6F 6C 79 67 6F 6E 41 63 63 75 6D 75 6C 61 74 6F 72 40 47 72 61 70 68 69 63 73 40 4F 66 66 69 63 65 40 4D 69 63 72 6F 73 6F 66 74 40 40 00) */;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x7e817253_002EMarkingLeak/*Field data (rva=0xc2d745) could not be foundin any section!*/;

	internal static _0024_s__RTTIBaseClassArray_0024_extraBytes_8 _003F_003F_R2_003F_0024IPolygonSink_0040UPoint_0040GEL_0040_0040_0040GEL_0040_00408/* Not supported: data(F8 82 AB 00 00 00 00 00 00 00 00 00) */;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x7e817253_002EthrowNew/*Field data (rva=0xc2d744) could not be foundin any section!*/;

	internal static _0024ArrayType_0024_0024_0024BY04Q6AXXZ _003F_003F_7HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040/* Not supported: data(00 32 6C 80 01 00 00 00 10 32 6C 80 01 00 00 00 20 32 6C 80 01 00 00 00 30 32 6C 80 01 00 00 00 A0 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HitTestPolygonAccumulator*, Point*, void> __m2mep_0040_003FBegin_0040HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAXAEBUPoint_0040GEL_0040_0040_0040Z/* Not supported: data(A0 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HitTestPolygonAccumulator*, Point*, void> __m2mep_0040_003FLineTo_0040HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAXAEBUPoint_0040GEL_0040_0040_0040Z/* Not supported: data(A1 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HitTestPolygonAccumulator*, bool, void> __m2mep_0040_003FEnd_0040HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAX_N_0040Z/* Not supported: data(A2 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<HitTestPolygonAccumulator*, uint, void*> __m2mep_0040_003F_003F_EHitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_0040_0024_0024FUEAAPEAXI_0040Z/* Not supported: data(A3 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040H_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(0C DA 00 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040H_002400_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(2C DA 00 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040V_003F_0024TCntPtr_0040UIShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(60 07 01 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040V_003F_0024TCntPtr_0040UIShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(20 CA 4B 80 01 00 00 00) */;

	internal static failFast_t Mso_002EMemory_002E_003FA0xe2ba8d91_002EfailFast/*Field data (rva=0xc2d9b2) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0xe2ba8d91_002EMarkingLeak/*Field data (rva=0xc2d9b1) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0xe2ba8d91_002EthrowNew/*Field data (rva=0xc2d9b0) could not be foundin any section!*/;

	internal static failFast_t Mso_002EMemory_002E_003FA0x7f1fd738_002EfailFast/*Field data (rva=0xc2e306) could not be foundin any section!*/;

	internal static MarkingLeak_t Mso_002EMemory_002ENoThrow_002E_003FA0x7f1fd738_002EMarkingLeak/*Field data (rva=0xc2e305) could not be foundin any section!*/;

	internal static throwNew_t Mso_002EMemory_002E_003FA0x7f1fd738_002EthrowNew/*Field data (rva=0xc2e304) could not be foundin any section!*/;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040UGradientStop_0040GEL_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z/* Not supported: data(0C 17 4C 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040UGradientStop_0040GEL_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z/* Not supported: data(C4 10 4C 80 01 00 00 00) */;

	internal static __s_GUID _GUID_cb2f6723_ab3a_11d2_9c40_00c04fa30a3e/* Not supported: data(23 67 2F CB 3A AB D2 11 9C 40 00 C0 4F A3 0A 3E) */;

	internal static __s_GUID _GUID_cb2f6722_ab3a_11d2_9c40_00c04fa30a3e/* Not supported: data(22 67 2F CB 3A AB D2 11 9C 40 00 C0 4F A3 0A 3E) */;

	[FixedAddressValueType]
	internal static int _003FUninitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FUninitialized_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DB 00 00 06 00 00 00 00) */;

	[FixedAddressValueType]
	internal static Progress _003FInitializedNative_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FInitializedNative_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DE 00 00 06 00 00 00 00) */;

	internal static __s_GUID _GUID_90f1a06c_7712_4762_86b5_7a5eba6bdb02/* Not supported: data(6C A0 F1 90 12 77 62 47 86 B5 7A 5E BA 6B DB 02) */;

	internal static __s_GUID _GUID_90f1a06e_7712_4762_86b5_7a5eba6bdb02/* Not supported: data(6E A0 F1 90 12 77 62 47 86 B5 7A 5E BA 6B DB 02) */;

	[FixedAddressValueType]
	internal static Progress _003FInitializedPerAppDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A;

	internal static bool _003FEntered_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA/*Field data (rva=0xc2e30c) could not be foundin any section!*/;

	internal static TriBool _003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A/* Not supported: data() */;

	internal static bool _003FInitializedPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA/*Field data (rva=0xc2e30f) could not be foundin any section!*/;

	internal static int _003FCount_0040AllDomains_0040_003CCrtImplementationDetails_003E_0040_00402HA/*Field data (rva=0xc2e308) could not be foundin any section!*/;

	[FixedAddressValueType]
	internal static int _003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA;

	internal static bool _003FInitializedNativeFromCCTOR_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA/*Field data (rva=0xc2e30e) could not be foundin any section!*/;

	[FixedAddressValueType]
	internal static bool _003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA;

	[FixedAddressValueType]
	internal static Progress _003FInitializedVtables_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A;

	internal static bool _003FInitializedNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA/*Field data (rva=0xc2e30d) could not be foundin any section!*/;

	[FixedAddressValueType]
	internal static Progress _003FInitializedPerProcess_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A;

	internal static TriBool _003FhasPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A/* Not supported: data() */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xc_mp_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xi_vt_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FInitializedPerProcess_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DF 00 00 06 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xc_ma_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xc_ma_z/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FInitializedPerAppDomain_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(E0 00 00 06 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xi_vt_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FInitialized_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DA 00 00 06 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY00Q6MPEBXXZ __xc_mp_a/* Not supported: data(00 00 00 00 00 00 00 00) */;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FInitializedVtables_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DD 00 00 06 00 00 00 00) */;

	internal unsafe static delegate*<void> _003FA0xa8b5d21a_002E_003FIsDefaultDomain_0024initializer_0024_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2P6MXXZEA/* Not supported: data(DC 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, int> __m2mep_0040_003FDoNothing_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z/* Not supported: data(D4 00 00 06 00 00 00 00) */;

	public unsafe static delegate*<void*, int> __m2mep_0040_003F_UninitializeDefaultDomain_0040LanguageSupport_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z/* Not supported: data(E9 00 00 06 00 00 00 00) */;

	public unsafe static int** __unep_0040_003FDoNothing_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z/* Not supported: data(40 32 6C 80 01 00 00 00) */;

	public unsafe static int** __unep_0040_003F_UninitializeDefaultDomain_0040LanguageSupport_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z/* Not supported: data(50 32 6C 80 01 00 00 00) */;

	internal unsafe static delegate*<void>* _003FA0x9cc85e3d_002E__onexitbegin_m/*Field data (rva=0xc2e448) could not be foundin any section!*/;

	internal static ulong _003FA0x9cc85e3d_002E__exit_list_size/*Field data (rva=0xc2e458) could not be foundin any section!*/;

	[FixedAddressValueType]
	internal unsafe static delegate*<void>* __onexitend_app_domain;

	[FixedAddressValueType]
	internal unsafe static void* _003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA;

	[FixedAddressValueType]
	internal static int _003F_ref_count_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0HA;

	internal unsafe static delegate*<void>* _003FA0x9cc85e3d_002E__onexitend_m/*Field data (rva=0xc2e450) could not be foundin any section!*/;

	[FixedAddressValueType]
	internal static ulong __exit_list_size_app_domain;

	[FixedAddressValueType]
	internal unsafe static delegate*<void>* __onexitbegin_app_domain;

	internal static _0024ArrayType_0024_0024_0024BY01Q6AXXZ _003F_003F_7type_info_0040_00406B_0040/* Not supported: data(C4 68 66 80 01 00 00 00 00 00 00 00 00 00 00 00) */;

	internal static _0024ArrayType_0024_0024_0024BY0A_0040P6AHXZ __xi_z/* Not supported: data(00) */;

	internal static __scrt_native_startup_state __scrt_current_native_startup_state/* Not supported: data() */;

	internal unsafe static void* __scrt_native_startup_lock/*Field data (rva=0xc2e5b8) could not be foundin any section!*/;

	internal static _0024ArrayType_0024_0024_0024BY0A_0040P6AXXZ __xc_a/* Not supported: data(00) */;

	internal static _0024ArrayType_0024_0024_0024BY0A_0040P6AHXZ __xi_a/* Not supported: data(00) */;

	internal static uint __scrt_native_dllmain_reason/* Not supported: data(FF FF FF FF) */;

	internal static _0024ArrayType_0024_0024_0024BY0A_0040P6AXXZ __xc_z/* Not supported: data(00) */;

	internal static int _Init_global_epoch/* Not supported: data(00 00 00 80) */;

	internal unsafe static void std_002Eexception_002E_007Bdtor_007D(exception* P_0)
	{
		//IL_0010: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
	}

	internal unsafe static void* std_002Eexception_002E__vecDelDtor(exception* P_0, uint A_0)
	{
		//IL_0038: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			exception* ptr = (exception*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 24uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<exception*, void>)(&std_002Eexception_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void* std_002Ebad_cast_002E__vecDelDtor(bad_cast* P_0, uint A_0)
	{
		//IL_0038: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			bad_cast* ptr = (bad_cast*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 24uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<bad_cast*, void>)(&std_002Ebad_cast_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void std_002Ebad_cast_002E_007Bdtor_007D(bad_cast* P_0)
	{
		//IL_0010: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
	}

	internal unsafe static void delete(void* p, OperatorNewDistinguisher* __unnamed001)
	{
		Ofc_002EFree(p);
	}

	internal unsafe static CArrayImpl* Ofc_002ECArrayImpl_002E_007Bctor_007D(CArrayImpl* P_0)
	{
		*(long*)P_0 = 0L;
		try
		{
			*(int*)((ulong)(nint)P_0 + 8uL) = 0;
			*(int*)((ulong)(nint)P_0 + 12uL) = int.MinValue;
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArrOwnerPtr_003Cunsigned_0020char_003E*, void>)(&Ofc_002ETArrOwnerPtr_003Cunsigned_0020char_003E_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	internal unsafe static void* std_002Eruntime_error_002E__vecDelDtor(runtime_error* P_0, uint A_0)
	{
		//IL_0038: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			runtime_error* ptr = (runtime_error*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 24uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<runtime_error*, void>)(&std_002Eruntime_error_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void std_002Eruntime_error_002E_007Bdtor_007D(runtime_error* P_0)
	{
		//IL_0010: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
	}

	internal unsafe static GEL.Matrix9A* GEL_002EMatrix9A_002EIdentity(GEL.Matrix9A* P_0)
	{
		*(double*)P_0 = 1.0;
		*(double*)((ulong)(nint)P_0 + 8uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 16uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 24uL) = 1.0;
		*(double*)((ulong)(nint)P_0 + 32uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 40uL) = 0.0;
		return P_0;
	}

	internal unsafe static GEL.Matrix9A* GEL_002EGetIdentityMatrix()
	{
		_Init_thread_header_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_0024TSS0_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404HA));
		if (_003F_0024TSS0_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404HA == -1)
		{
			try
			{
				GEL_002EMatrix9A_002EIdentity((GEL.Matrix9A*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003Fs_identityMatrix_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404U32_0040A));
			}
			catch
			{
				//try-fault
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<int*, void>)(&_Init_thread_abort_m), System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_0024TSS0_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404HA));
				throw;
			}
			_Init_thread_footer_m((int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_0024TSS0_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404HA));
		}
		return (GEL.Matrix9A*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003Fs_identityMatrix_0040_003F1_003F_003FGetIdentityMatrix_0040GEL_0040_0040YAAEBUMatrix9A_00402_0040XZ_00404U32_0040A);
	}

	internal unsafe static Point* GEL_002EPoint_002E_002A_003D(Point* P_0, GEL.Matrix9A* m)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point, P_0, 16);
		*(double*)P_0 = *(double*)((ulong)(nint)m + 16uL) * System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)) + *(double*)m * *(double*)(&point) + *(double*)((ulong)(nint)m + 32uL);
		*(double*)((ulong)(nint)P_0 + 8uL) = *(double*)((ulong)(nint)m + 24uL) * System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)) + *(double*)((ulong)(nint)m + 8uL) * *(double*)(&point) + *(double*)((ulong)(nint)m + 40uL);
		return P_0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool GEL_002EGetBoundsOfVertices(Point* pVertices, int cVertices, GEL.Rect* gelRect)
	{
		//IL_0041: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		if (pVertices != null && cVertices > 0)
		{
			*(double*)gelRect = (*(double*)((ulong)(nint)gelRect + 16uL) = *(double*)pVertices);
			double num = (*(double*)((ulong)(nint)gelRect + 8uL) = (*(double*)((ulong)(nint)gelRect + 24uL) = *(double*)((ulong)(nint)pVertices + 8uL)));
			if (1 < cVertices)
			{
				double num2 = num;
				Point* ptr = (Point*)((ulong)(nint)pVertices + 24uL);
				int num3 = cVertices - 1;
				do
				{
					double num4 = *(double*)((ulong)(nint)ptr - 8uL);
					if (*(double*)gelRect > num4)
					{
						*(double*)gelRect = num4;
					}
					else if (*(double*)((ulong)(nint)gelRect + 16uL) < num4)
					{
						*(double*)((ulong)(nint)gelRect + 16uL) = num4;
					}
					double num5 = *(double*)ptr;
					if (num2 > num5)
					{
						num2 = (*(double*)((ulong)(nint)gelRect + 8uL) = num5);
					}
					else if (*(double*)((ulong)(nint)gelRect + 24uL) < num5)
					{
						*(double*)((ulong)(nint)gelRect + 24uL) = num5;
					}
					ptr = (Point*)((ulong)(nint)ptr + 16uL);
					num3 += -1;
				}
				while (num3 != 0);
			}
			return true;
		}
		return false;
	}

	internal unsafe static void* std_002E_System_error_002E__vecDelDtor(_System_error* P_0, uint A_0)
	{
		//IL_0038: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			_System_error* ptr = (_System_error*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<_System_error*, void>)(&std_002E_System_error_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void std_002E_System_error_002E_007Bdtor_007D(_System_error* P_0)
	{
		//IL_0010: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
	}

	internal unsafe static void* std_002Esystem_error_002E__vecDelDtor(system_error* P_0, uint A_0)
	{
		//IL_0038: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			system_error* ptr = (system_error*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<system_error*, void>)(&std_002Esystem_error_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void std_002Esystem_error_002E_007Bdtor_007D(system_error* P_0)
	{
		//IL_0010: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7exception_0040std_0040_00406B_0040);
		__std_exception_destroy((__std_exception_data*)((ulong)(nint)P_0 + 8uL));
	}

	internal unsafe static Vector3D* Gfx_002E_002D(Vector3D* P_0, Gfx.Point3D* q1, Gfx.Point3D* q2)
	{
		*(float*)P_0 = (float)((double)(*(float*)q1) - (double)(*(float*)q2));
		*(float*)((ulong)(nint)P_0 + 4uL) = (float)((double)(*(float*)((ulong)(nint)q1 + 4uL)) - (double)(*(float*)((ulong)(nint)q2 + 4uL)));
		*(float*)((ulong)(nint)P_0 + 8uL) = (float)((double)(*(float*)((ulong)(nint)q1 + 8uL)) - (double)(*(float*)((ulong)(nint)q2 + 8uL)));
		return P_0;
	}

	internal unsafe static float Gfx_002E_002A(Vector3D* v1, Vector3D* v2)
	{
		return (float)((double)(*(float*)((ulong)(nint)v1 + 4uL)) * (double)(*(float*)((ulong)(nint)v2 + 4uL)) + (double)(*(float*)v1) * (double)(*(float*)v2) + (double)(*(float*)((ulong)(nint)v1 + 8uL)) * (double)(*(float*)((ulong)(nint)v2 + 8uL)));
	}

	internal unsafe static Vector3D* Gfx_002EVector3D_002ECross(Vector3D* P_0, Vector3D* P_1, Vector3D* v)
	{
		float num = *(float*)((ulong)(nint)v + 8uL);
		float num2 = *(float*)((ulong)(nint)P_0 + 4uL);
		float num3 = *(float*)((ulong)(nint)v + 4uL);
		float num4 = *(float*)((ulong)(nint)P_0 + 8uL);
		*(float*)P_1 = (float)((double)num2 * (double)num - (double)num4 * (double)num3);
		float num5 = *(float*)v;
		float num6 = *(float*)P_0;
		*(float*)((ulong)(nint)P_1 + 4uL) = (float)((double)num5 * (double)num4 - (double)num6 * (double)num);
		*(float*)((ulong)(nint)P_1 + 8uL) = (float)((double)num6 * (double)num3 - (double)num5 * (double)num2);
		return P_1;
	}

	internal unsafe static void Gfx_002EVector3D_002ENormalize(Vector3D* P_0)
	{
		double num = System.Math.Sqrt(Gfx_002E_002A(P_0, P_0));
		if (num > 1E-15)
		{
			*(float*)P_0 = (float)((double)(*(float*)P_0) / num);
			*(float*)((ulong)(nint)P_0 + 4uL) = (float)((double)(*(float*)((ulong)(nint)P_0 + 4uL)) / num);
			*(float*)((ulong)(nint)P_0 + 8uL) = (float)((double)(*(float*)((ulong)(nint)P_0 + 8uL)) / num);
		}
	}

	internal unsafe static Vector3D* Gfx_002EVector3D_002E_002A_003D(Vector3D* P_0, Gfx.Matrix16* M)
	{
		float num = *(float*)((ulong)(nint)P_0 + 4uL);
		float num2 = *(float*)P_0;
		float num3 = *(float*)((ulong)(nint)P_0 + 8uL);
		float num4 = (float)((double)(*(float*)((ulong)(nint)M + 12uL)) * (double)num2 + (double)(*(float*)((ulong)(nint)M + 28uL)) * (double)num + (double)(*(float*)((ulong)(nint)M + 44uL)) * (double)num3 + (double)(*(float*)((ulong)(nint)M + 60uL)));
		float num5 = (float)(((double)(*(float*)((ulong)(nint)M + 4uL)) * (double)num2 + (double)(*(float*)((ulong)(nint)M + 20uL)) * (double)num + (double)(*(float*)((ulong)(nint)M + 36uL)) * (double)num3) / (double)num4);
		float num6 = (float)(((double)(*(float*)((ulong)(nint)M + 8uL)) * (double)num2 + (double)(*(float*)((ulong)(nint)M + 24uL)) * (double)num + (double)(*(float*)((ulong)(nint)M + 40uL)) * (double)num3) / (double)num4);
		*(float*)P_0 = (float)(((double)(*(float*)((ulong)(nint)M + 16uL)) * (double)num + (double)num2 * (double)(*(float*)M) + (double)(*(float*)((ulong)(nint)M + 32uL)) * (double)num3) / (double)num4);
		*(float*)((ulong)(nint)P_0 + 4uL) = num5;
		*(float*)((ulong)(nint)P_0 + 8uL) = num6;
		return P_0;
	}

	internal unsafe static Gfx.Matrix16* Gfx_002EMatrix16_002ERotateAboutZ(Gfx.Matrix16* P_0, float angle)
	{
		float num = cosf(angle);
		float num2 = sinf(angle);
		*(float*)((ulong)(nint)P_0 + 60uL) = 1f;
		*(float*)((ulong)(nint)P_0 + 40uL) = 1f;
		*(float*)((ulong)(nint)P_0 + 20uL) = num;
		*(float*)P_0 = num;
		*(float*)((ulong)(nint)P_0 + 4uL) = num2;
		*(float*)((ulong)(nint)P_0 + 16uL) = 0f - num2;
		*(float*)((ulong)(nint)P_0 + 56uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 52uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 48uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 44uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 36uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 32uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 28uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 24uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 12uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 8uL) = 0f;
		return P_0;
	}

	internal unsafe static Gfx.Matrix16* Gfx_002EMatrix16_002EViewTransform(Gfx.Matrix16* P_0, Gfx.Point3D* position, Gfx.Point3D* lookAt, Vector3D* up)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D);
		Gfx_002E_002D(&vector3D, lookAt, position);
		Gfx_002EVector3D_002ENormalize(&vector3D);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D2);
		*(float*)(&vector3D2) = *(float*)up;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 4)) = *(float*)((ulong)(nint)up + 4uL);
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 8)) = *(float*)((ulong)(nint)up + 8uL);
		Gfx_002EVector3D_002ENormalize(&vector3D2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D3);
		Gfx_002EVector3D_002ECross(&vector3D, &vector3D3, &vector3D2);
		Gfx_002EVector3D_002ENormalize(&vector3D3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D4);
		Vector3D* ptr = Gfx_002EVector3D_002ECross(&vector3D3, &vector3D4, &vector3D);
		*(float*)(&vector3D2) = *(float*)ptr;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 4)) = *(float*)((ulong)(nint)ptr + 4uL);
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 8)) = *(float*)((ulong)(nint)ptr + 8uL);
		Gfx_002EVector3D_002ENormalize(&vector3D2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D);
		*(float*)(&point3D) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 4)) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 8)) = 0f;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D5);
		Gfx_002E_002D(&vector3D5, position, &point3D);
		*(float*)P_0 = *(float*)(&vector3D3);
		*(float*)((ulong)(nint)P_0 + 16uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D3, 4));
		*(float*)((ulong)(nint)P_0 + 32uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D3, 8));
		*(float*)((ulong)(nint)P_0 + 4uL) = *(float*)(&vector3D2);
		*(float*)((ulong)(nint)P_0 + 20uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 4));
		*(float*)((ulong)(nint)P_0 + 36uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 8));
		*(float*)((ulong)(nint)P_0 + 8uL) = *(float*)(&vector3D);
		*(float*)((ulong)(nint)P_0 + 24uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 4));
		*(float*)((ulong)(nint)P_0 + 40uL) = System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8));
		*(float*)((ulong)(nint)P_0 + 12uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 28uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 44uL) = 0f;
		*(float*)((ulong)(nint)P_0 + 48uL) = 0f - Gfx_002E_002A(&vector3D3, &vector3D5);
		*(float*)((ulong)(nint)P_0 + 52uL) = 0f - Gfx_002E_002A(&vector3D2, &vector3D5);
		*(float*)((ulong)(nint)P_0 + 56uL) = 0f - Gfx_002E_002A(&vector3D, &vector3D5);
		*(float*)((ulong)(nint)P_0 + 60uL) = 1f;
		return P_0;
	}

	internal unsafe static Gfx.Matrix16* Gfx_002EMatrix16_002E_002A_003D(Gfx.Matrix16* P_0, Gfx.Matrix16* M)
	{
		//IL_0007: Expected I, but got I8
		//IL_000d: Expected I, but got I8
		//IL_0014: Expected I, but got I8
		//IL_001b: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0036: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_0060: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_012b: Expected I, but got I8
		Gfx.Matrix16* ptr = (Gfx.Matrix16*)((ulong)(nint)M + 20uL);
		Gfx.Matrix16* ptr2 = (Gfx.Matrix16*)((ulong)(nint)M + 4uL);
		Gfx.Matrix16* ptr3 = (Gfx.Matrix16*)((ulong)(nint)M + 36uL);
		Gfx.Matrix16* ptr4 = (Gfx.Matrix16*)((ulong)(nint)M + 52uL);
		Gfx.Matrix16* ptr5 = (Gfx.Matrix16*)((ulong)(nint)M + 24uL);
		Gfx.Matrix16* ptr6 = (Gfx.Matrix16*)((ulong)(nint)M + 8uL);
		Gfx.Matrix16* ptr7 = (Gfx.Matrix16*)((ulong)(nint)M + 40uL);
		Gfx.Matrix16* ptr8 = (Gfx.Matrix16*)((ulong)(nint)M + 56uL);
		Gfx.Matrix16* ptr9 = (Gfx.Matrix16*)((ulong)(nint)M + 28uL);
		Gfx.Matrix16* ptr10 = (Gfx.Matrix16*)((ulong)(nint)M + 12uL);
		Gfx.Matrix16* ptr11 = (Gfx.Matrix16*)((ulong)(nint)M + 44uL);
		Gfx.Matrix16* ptr12 = (Gfx.Matrix16*)((ulong)(nint)M + 60uL);
		Gfx.Matrix16* ptr13 = (Gfx.Matrix16*)((ulong)(nint)M + 16uL);
		Gfx.Matrix16* ptr14 = (Gfx.Matrix16*)((ulong)(nint)M + 32uL);
		Gfx.Matrix16* ptr15 = (Gfx.Matrix16*)((ulong)(nint)M + 48uL);
		Gfx.Matrix16* ptr16 = (Gfx.Matrix16*)((ulong)(nint)P_0 + 8uL);
		uint num = 4u;
		do
		{
			float num2 = *(float*)((ulong)(nint)ptr16 - 4uL);
			float num3 = *(float*)((ulong)(nint)ptr16 - 8uL);
			float num4 = *(float*)ptr16;
			float num5 = *(float*)((ulong)(nint)ptr16 + 4uL);
			float num6 = (float)((double)num2 * (double)(*(float*)ptr) + (double)num3 * (double)(*(float*)ptr2) + (double)num4 * (double)(*(float*)ptr3) + (double)num5 * (double)(*(float*)ptr4));
			float num7 = (float)((double)num2 * (double)(*(float*)ptr5) + (double)num3 * (double)(*(float*)ptr6) + (double)num4 * (double)(*(float*)ptr7) + (double)num5 * (double)(*(float*)ptr8));
			float num8 = (float)((double)num2 * (double)(*(float*)ptr9) + (double)num3 * (double)(*(float*)ptr10) + (double)num4 * (double)(*(float*)ptr11) + (double)num5 * (double)(*(float*)ptr12));
			*(float*)((ulong)(nint)ptr16 - 8uL) = (float)((double)num2 * (double)(*(float*)ptr13) + (double)num3 * (double)(*(float*)M) + (double)num4 * (double)(*(float*)ptr14) + (double)num5 * (double)(*(float*)ptr15));
			*(float*)((ulong)(nint)ptr16 - 4uL) = num6;
			*(float*)ptr16 = num7;
			*(float*)((ulong)(nint)ptr16 + 4uL) = num8;
			ptr16 = (Gfx.Matrix16*)((ulong)(nint)ptr16 + 16uL);
			num += uint.MaxValue;
		}
		while (num != 0);
		return P_0;
	}

	internal unsafe static float Gfx_002ESphereCoords_002ENormalizeAngle(float angle)
	{
		if (!Gfx_002ECmp_003Cfloat_003E_002EFSnap(&angle, 0f) && !Gfx_002ECmp_003Cfloat_003E_002EFSnap(&angle, 1.5707963f) && !Gfx_002ECmp_003Cfloat_003E_002EFSnap(&angle, 3.1415925f) && !Gfx_002ECmp_003Cfloat_003E_002EFSnap(&angle, 4.712389f))
		{
			Gfx_002ECmp_003Cfloat_003E_002EFSnap(&angle, 6.283185f);
		}
		float num;
		if (angle >= 0f)
		{
			num = (float)(double)fmodf(angle, 6.283185f);
		}
		else
		{
			float num2 = 0f - angle;
			num = (float)(6.283185005187988 - (double)fmodf(num2, 6.283185f));
		}
		return num;
	}

	internal unsafe static void Gfx_002ESphereCoords_002EBuildWorldToSpherePosTransform(Gfx.SphereCoords* P_0, Gfx.Matrix16* view)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D);
		*(float*)(&point3D) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 4)) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D, 8)) = 0f;
		Gfx_002ESphereCoords_002EGetPosition(P_0, &point3D);
		float num = *(float*)P_0;
		float num2 = (float)(1.570796251296997 - (double)(*(float*)((ulong)(nint)P_0 + 4uL)));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D2);
		*(float*)(&point3D2) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D2, 4)) = 0f;
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D2, 8)) = 0f;
		float num3 = num + 0.7853981f;
		float num4 = sqrtf(2f);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Point3D point3D3);
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D3, 4)) = (float)((double)sinf(num3) * (double)num4);
		float num5 = (float)((double)cosf(num3) * (double)num4);
		*(float*)(&point3D3) = (float)((double)cosf(num2) * (double)num5);
		System.Runtime.CompilerServices.Unsafe.As<Gfx.Point3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point3D3, 8)) = (float)((double)sinf(num2) * (double)num5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D);
		Gfx_002E_002D(&vector3D, &point3D3, &point3D);
		Gfx_002EVector3D_002ENormalize(&vector3D);
		Gfx_002EMatrix16_002EViewTransform(view, &point3D, &point3D2, &vector3D);
		float angle = *(float*)((ulong)(nint)P_0 + 8uL) + 1.5707963f;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Matrix16 matrix);
		Gfx_002EMatrix16_002E_002A_003D(view, Gfx_002EMatrix16_002ERotateAboutZ(&matrix, angle));
	}

	internal unsafe static void Gfx_002ESphereCoords_002ESetLatitudeAndLongitude(Gfx.SphereCoords* P_0, Gfx.Point3D* position, Gfx.Point3D* referencePole)
	{
		float num = *(float*)((ulong)(nint)position + 8uL);
		float num2 = *(float*)((ulong)(nint)position + 4uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D);
		*(float*)(&vector3D) = *(float*)position;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 4)) = num2;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8)) = num;
		Gfx_002EVector3D_002ENormalize(&vector3D);
		*(float*)P_0 = Gfx_002ESphereCoords_002ENormalizeAngle(asinf(System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 4))));
		int num3 = ((*(float*)(&vector3D) <= 1E-05f && *(float*)(&vector3D) >= -1E-05f) ? 1 : 0);
		if ((byte)num3 != 0)
		{
			int num4 = ((System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8)) <= 1E-05f && System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8)) >= -1E-05f) ? 1 : 0);
			if ((byte)num4 != 0)
			{
				goto IL_009c;
			}
		}
		*(float*)((ulong)(nint)P_0 + 4uL) = Gfx_002ESphereCoords_002ENormalizeAngle((float)(1.570796251296997 - (double)atan2f(System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D, 8)), *(float*)(&vector3D))));
		goto IL_009c;
		IL_009c:
		float num5 = *(float*)((ulong)(nint)position + 8uL);
		float num6 = *(float*)((ulong)(nint)position + 4uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D2);
		*(float*)(&vector3D2) = *(float*)position;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 4)) = num6;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D2, 8)) = num5;
		float num7 = *(float*)((ulong)(nint)referencePole + 8uL);
		float num8 = *(float*)((ulong)(nint)referencePole + 4uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D3);
		*(float*)(&vector3D3) = *(float*)referencePole;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D3, 4)) = num8;
		System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D3, 8)) = num7;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D4);
		Gfx_002EVector3D_002ECross(&vector3D2, &vector3D4, &vector3D3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector3D vector3D5);
		Gfx_002EVector3D_002ECross(&vector3D4, &vector3D5, &vector3D2);
		*(float*)((ulong)(nint)P_0 + 8uL) = 0f;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Gfx.Matrix16 matrix);
		Gfx_002ESphereCoords_002EBuildWorldToSpherePosTransform(P_0, &matrix);
		Gfx_002EVector3D_002E_002A_003D(&vector3D5, &matrix);
		Gfx_002EVector3D_002ENormalize(&vector3D5);
		*(float*)((ulong)(nint)P_0 + 8uL) = Gfx_002ESphereCoords_002ENormalizeAngle(atan2f(*(float*)(&vector3D5), System.Runtime.CompilerServices.Unsafe.As<Vector3D, float>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector3D5, 4))) + 1.5707963f);
	}

	internal unsafe static void Gfx_002ESphereCoords_002EGetPosition(Gfx.SphereCoords* P_0, Gfx.Point3D* position)
	{
		float num = *(float*)P_0;
		float num2 = (float)(1.570796251296997 - (double)(*(float*)((ulong)(nint)P_0 + 4uL)));
		float num3 = cosf(num);
		*(float*)position = (float)((double)cosf(num2) * (double)num3);
		*(float*)((ulong)(nint)position + 4uL) = sinf(num);
		*(float*)((ulong)(nint)position + 8uL) = (float)((double)sinf(num2) * (double)num3);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Gfx_002ESphereCoords_002E_003D_003D(Gfx.SphereCoords* P_0, Gfx.SphereCoords* other)
	{
		int num = (((double)(*(float*)P_0) == (double)(*(float*)other) && (double)(*(float*)((ulong)(nint)P_0 + 4uL)) == (double)(*(float*)((ulong)(nint)other + 4uL)) && (double)(*(float*)((ulong)(nint)P_0 + 8uL)) == (double)(*(float*)((ulong)(nint)other + 8uL))) ? 1 : 0);
		return (byte)num != 0;
	}

	internal unsafe static void Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E_002E_007Bdtor_007D(TArray_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_0020_003E* P_0)
	{
		//IL_000c: Expected I, but got I8
		try
		{
			Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo((byte*)(*(ulong*)P_0), *(uint*)((ulong)(nint)P_0 + 8uL));
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&Ofc_002ECArrayImpl_002E_007Bdtor_007D), P_0);
			throw;
		}
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	internal unsafe static void Ofc_002ETArray_003CGEL_003A_003ARect_003E_002E_007Bdtor_007D(TArray_003CGEL_003A_003ARect_003E* P_0)
	{
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D(TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETArray_003Cdouble_003E_002E_007Bdtor_007D(TArray_003Cdouble_003E* P_0)
	{
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Gfx_002ECmp_003Cfloat_003E_002EFSnap(float* left, float right)
	{
		float num = (float)((double)(*left) - (double)right);
		int num2 = ((num <= 1E-06f && num >= -1E-06f) ? 1 : 0);
		if ((byte)num2 != 0)
		{
			*left = right;
			return true;
		}
		return false;
	}

	internal unsafe static TCntPtr_003CGEL_003A_003AIImage_003E* Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_003D(TCntPtr_003CGEL_003A_003AIImage_003E* P_0, IImage* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static TCntPtr_003CGEL_003A_003AIPath_003E* Ofc_002ETCntPtr_003CGEL_003A_003AIPath_003E_002E_003D(TCntPtr_003CGEL_003A_003AIPath_003E* P_0, IPath* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static TCntPtr_003CGEL_003A_003AIFigure_003E* Ofc_002ETCntPtr_003CGEL_003A_003AIFigure_003E_002E_003D(TCntPtr_003CGEL_003A_003AIFigure_003E* P_0, IFigure* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AILineBender_003E* Ofc_002ETCntPtr_003CGfx_003A_003AILineBender_003E_002E_003D(TCntPtr_003CGfx_003A_003AILineBender_003E* P_0, ILineBender* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AILineBender_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AILineBender_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIEffectParams_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIEffectParams_003E_002E_003D(TCntPtr_003CGfx_003A_003AIEffectParams_003E* P_0, IEffectParams* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIEffectParams_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIEffectParams_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_003D(TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* P_0, IWarpingEnvelope* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIPathingLine_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIPathingLine_003E_002E_003D(TCntPtr_003CGfx_003A_003AIPathingLine_003E* P_0, IPathingLine* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIPathingLine_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIPathingLine_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETArrOwnerPtr_003Cunsigned_0020char_003E_002E_007Bdtor_007D(TArrOwnerPtr_003Cunsigned_0020char_003E* P_0)
	{
		//IL_0007: Expected I, but got I8
		delete_005B_005D((void*)(*(ulong*)P_0));
	}

	internal unsafe static TAffine3x3_003Cdouble_003E* Math_002ETAffine3x3_003Cdouble_003E_002E_007Bctor_007D(TAffine3x3_003Cdouble_003E* P_0, double _11_, double _12_, double _21_, double _22_, double _31_, double _32_)
	{
		*(double*)P_0 = _11_;
		*(double*)((ulong)(nint)P_0 + 8uL) = _12_;
		*(double*)((ulong)(nint)P_0 + 16uL) = _21_;
		*(double*)((ulong)(nint)P_0 + 24uL) = _22_;
		*(double*)((ulong)(nint)P_0 + 32uL) = _31_;
		*(double*)((ulong)(nint)P_0 + 40uL) = _32_;
		return P_0;
	}

	internal unsafe static void Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo(byte* pBuffer, uint howMany)
	{
		//IL_0008: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)((long)howMany * 8L + (nint)pBuffer);
		if (pBuffer >= ptr)
		{
			return;
		}
		do
		{
			ptr = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)((ulong)(nint)ptr - 8uL);
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
		}
		while (ptr > pBuffer);
	}

	internal unsafe static void Ofc_002ETArray_003CGEL_003A_003ARect_003E_002EAdd_003Cstruct_0020GEL_003A_003ARect_003E(TArray_003CGEL_003A_003ARect_003E* P_0, GEL.Rect* rVal)
	{
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 32u, rVal))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect, rVal, 32);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003ARect_003E((CArrayImpl*)P_0), ref rect, 32);
		}
		else
		{
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003ARect_003E((CArrayImpl*)P_0), rVal, 32);
		}
	}

	internal unsafe static void Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cdouble_003E(TArray_003Cdouble_003E* P_0, double* rVal)
	{
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 8u, rVal))
		{
			double num = *rVal;
			*Ofc_002ECArrayImpl_002ENewTop_003Cdouble_003E((CArrayImpl*)P_0) = num;
		}
		else
		{
			*Ofc_002ECArrayImpl_002ENewTop_003Cdouble_003E((CArrayImpl*)P_0) = *rVal;
		}
	}

	internal unsafe static TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020GEL_003A_003AIPath_0020const_0020_003E_0020_003E(CArrayImpl* P_0)
	{
		//IL_001e: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)((long)num * 8L + *(long*)P_0);
			*(long*)ptr = 0L;
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)Ofc_002ECArrayImpl_002ENewTop(P_0, 8u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040V_003F_0024TCntPtr_0040_0024_0024CBUIPath_0040GEL_0040_0040_0040Ofc_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal unsafe static void Ofc_002ETMoveConstructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C1_003E_002EDo(byte* pFromBuffer, byte* pToBuffer, uint howMany)
	{
		//IL_000c: Expected I4, but got I8
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(pToBuffer, pFromBuffer, (long)howMany * 8L);
	}

	internal unsafe static void Ofc_002ETDefaultConstructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo(byte* pBuffer, uint howMany)
	{
		//IL_0008: Expected I8, but got I
		//IL_0087: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		//IL_0015: Expected I, but got I8
		//IL_0025: Expected I, but got I8
		long num = (nint)stackalloc byte[__CxxQueryExceptionSize()];
		TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)pBuffer;
		try
		{
			TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr2 = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)((long)howMany * 8L + (nint)pBuffer);
			while (ptr < ptr2)
			{
				TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E* ptr3 = ptr;
				*(long*)ptr = 0L;
				ptr = (TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*)((ulong)(nint)ptr + 8uL);
			}
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002C0_003E_002EDo(pBuffer, (uint)((nint)((byte*)ptr - (nuint)pBuffer) >> 3));
					_CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	internal unsafe static GEL.Rect* Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003ARect_003E(CArrayImpl* P_0)
	{
		//IL_001f: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			GEL.Rect* ptr = (GEL.Rect*)((long)num * 32L + *(long*)P_0);
			*(double*)ptr = 0.0;
			*(double*)((ulong)(nint)ptr + 8uL) = 0.0;
			*(double*)((ulong)(nint)ptr + 16uL) = 0.0;
			*(double*)((ulong)(nint)ptr + 24uL) = 0.0;
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (GEL.Rect*)Ofc_002ECArrayImpl_002ENewTop(P_0, 32u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040URect_0040GEL_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040URect_0040GEL_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal unsafe static double* Ofc_002ECArrayImpl_002ENewTop_003Cdouble_003E(CArrayImpl* P_0)
	{
		//IL_001e: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			double* ptr = (double*)((long)num * 8L + *(long*)P_0);
			Ofc_002ETPlacementNew_003Cdouble_003E(ptr);
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (double*)Ofc_002ECArrayImpl_002ENewTop(P_0, 8u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040N_002400_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040N_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal unsafe static void Ofc_002ETMoveConstructRange_003CGEL_003A_003ARect_002C1_003E_002EDo(byte* pFromBuffer, byte* pToBuffer, uint howMany)
	{
		//IL_000d: Expected I4, but got I8
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(pToBuffer, pFromBuffer, (long)howMany * 32L);
	}

	internal unsafe static double* Ofc_002ETPlacementNew_003Cdouble_003E(void* pv)
	{
		//IL_0009: Expected I4, but got I8
		//IL_000f: Expected I, but got I8
		//IL_000c->IL000e: Incompatible stack types: I vs I8
		long num;
		if (pv != null)
		{
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(pv, 0, 8);
			num = (nint)pv;
		}
		else
		{
			num = 0L;
		}
		return (double*)num;
	}

	internal unsafe static time_point_003Cstd_003A_003Achrono_003A_003Asteady_clock_002Cstd_003A_003Achrono_003A_003Aduration_003C__int64_002Cstd_003A_003Aratio_003C1_002C1000000000_003E_0020_003E_0020_003E* std_002Echrono_002Esteady_clock_002Enow(time_point_003Cstd_003A_003Achrono_003A_003Asteady_clock_002Cstd_003A_003Achrono_003A_003Aduration_003C__int64_002Cstd_003A_003Aratio_003C1_002C1000000000_003E_0020_003E_0020_003E* P_0)
	{
		long num = _Query_perf_frequency();
		long num2 = _Query_perf_counter();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out duration_003C__int64_002Cstd_003A_003Aratio_003C1_002C1000000000_003E_0020_003E obj);
		*(long*)(&obj) = num2 % num * 1000000000 / num + num2 / num * 1000000000;
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(P_0, ref obj, 8);
		return P_0;
	}

	internal unsafe static TConvertibleDPI2_003Cfloat_003E* Gfx_002EToConvertibleDPI2F(TConvertibleDPI2_003Cfloat_003E* P_0, Vector* dpi)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E obj);
		TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* ptr = Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cfloat_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002Cclass_0020Math_003A_003ATUnits_003Cdouble_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002C0_003E(&obj, (TVector2_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E*)dpi);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ptr, 4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, (long)(nint)ptr + 4L, 4);
		return P_0;
	}

	internal unsafe static ITarget.Transaction* Gfx_002EITarget_002ETransaction_002E_007Bctor_007D(ITarget.Transaction* P_0, ITarget* target, IAbortSignal* pAbortSignal)
	{
		//IL_0003: Expected I8, but got I
		//IL_000c: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_0044: Expected I8, but got I
		*(long*)P_0 = (nint)target;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)target)))((nint)target);
		try
		{
			Mso.Timing.Stopwatch* ptr = (Mso.Timing.Stopwatch*)((ulong)(nint)P_0 + 8uL);
			*(long*)ptr = 0L;
			std_002Echrono_002Esteady_clock_002Enow((time_point_003Cstd_003A_003Achrono_003A_003Asteady_clock_002Cstd_003A_003Achrono_003A_003Aduration_003C__int64_002Cstd_003A_003Aratio_003C1_002C1000000000_003E_0020_003E_0020_003E*)((ulong)(nint)ptr + 8uL));
			*(sbyte*)((ulong)(nint)ptr + 16uL) = 1;
			*(long*)((ulong)(nint)P_0 + 32uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 40uL) = 0L;
			*(sbyte*)((ulong)(nint)P_0 + 48uL) = 0;
			*(long*)((ulong)(nint)P_0 + 56uL) = (nint)pAbortSignal;
			*(int*)((ulong)(nint)P_0 + 64uL) = -1;
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntRef_003CGfx_003A_003AITarget_003E*, void>)(&Ofc_002ETCntRef_003CGfx_003A_003AITarget_003E_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	internal unsafe static ITarget.Frame* Gfx_002EITarget_002EFrame_002E_007Bctor_007D(ITarget.Frame* P_0, ITarget* target, IRegionAccumulator* pAccumulator, IAbortSignal* pAbortSignal)
	{
		//IL_0022: Expected I, but got I8
		//IL_0063: Expected I, but got I8
		//IL_0063: Expected I, but got I8
		Gfx_002EITarget_002ETransaction_002E_007Bctor_007D((ITarget.Transaction*)P_0, target, pAbortSignal);
		try
		{
			*(long*)((ulong)(nint)P_0 + 72uL) = 0L;
			*(sbyte*)((ulong)(nint)P_0 + 80uL) = 0;
			GEL_002EMatrix9A_002EIdentity((GEL.Matrix9A*)((ulong)(nint)P_0 + 88uL));
			*(long*)((ulong)(nint)P_0 + 136uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 144uL) = 0L;
			*(long*)((ulong)(nint)P_0 + 152uL) = 0L;
			*(sbyte*)((ulong)(nint)P_0 + 160uL) = 0;
			long num = *(long*)P_0;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Frame*, IRegionAccumulator*, void>)(*(ulong*)(*(long*)num + 296)))((nint)num, P_0, pAccumulator);
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Transaction*, void>)(&Gfx_002EITarget_002ETransaction_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	internal unsafe static void Gfx_002EITarget_002ETransaction_002E_007Bdtor_007D(ITarget.Transaction* P_0)
	{
		//IL_000d: Expected I, but got I8
		//IL_000d: Expected I, but got I8
		long num = *(long*)P_0;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
	}

	internal unsafe static void Gfx_002EITarget_002EFrame_002E_007Bdtor_007D(ITarget.Frame* P_0)
	{
		//IL_0011: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		//IL_002d: Expected I, but got I8
		//IL_002d: Expected I, but got I8
		try
		{
			long num = *(long*)P_0;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 312)))((nint)num);
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ITarget.Transaction*, void>)(&Gfx_002EITarget_002ETransaction_002E_007Bdtor_007D), P_0);
			throw;
		}
		long num2 = *(long*)P_0;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
	}

	internal unsafe static ITarget.Clip* Gfx_002EITarget_002EClip_002E_007Bctor_007D(ITarget.Clip* P_0, ITarget.Frame* frame)
	{
		//IL_0003: Expected I8, but got I
		//IL_001f: Expected I, but got I8
		//IL_00f9: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_00bb: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		*(long*)P_0 = (nint)frame;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		*(long*)((ulong)(nint)P_0 + 16uL) = 0L;
		*(int*)((ulong)(nint)P_0 + 24uL) = 1;
		TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E* ptr = (TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E*)((ulong)(nint)P_0 + 32uL);
		*(double*)ptr = 1.0;
		*(double*)((ulong)(nint)ptr + 8uL) = 1.0;
		*(double*)((ulong)(nint)ptr + 16uL) = 0.0;
		*(double*)((ulong)(nint)ptr + 24uL) = 0.0;
		*(long*)((ulong)(nint)P_0 + 64uL) = 0L;
		try
		{
			long num = *(long*)frame;
			TConvertibleDPI2_003Cfloat_003E* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleDPI2_003Cfloat_003E*>)(*(ulong*)(*(long*)num + 24)))((nint)num);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, (long)(nint)ptr2 + 4L, 4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E obj2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj2, ptr2, 4);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 4), ref obj, 4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj3);
			*(int*)(&obj3) = int.MinValue;
			System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 4)) = int.MinValue;
			System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) = int.MaxValue;
			System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 12)) = int.MaxValue;
			TConvertibleRectPx_003Cint_003E* ptr3 = (TConvertibleRectPx_003Cint_003E*)((ulong)(nint)P_0 + 120uL);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ptr3, ref obj3, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)ptr3 + 16L, ref obj2, 8);
			long num2 = *(long*)(*(ulong*)P_0);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Clip*, void>)(*(ulong*)(*(long*)num2 + 432)))((nint)num2, P_0);
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), (void*)((ulong)(nint)P_0 + 64uL));
			throw;
		}
	}

	internal unsafe static ITarget.Clip* Gfx_002EITarget_002EClip_002E_007Bctor_007D(ITarget.Clip* P_0, ITarget.Frame* frame, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* clipRect)
	{
		//IL_0003: Expected I8, but got I
		//IL_0019: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		//IL_0112: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_006a: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_0099: Expected I8, but got I
		//IL_0100: Expected I, but got I8
		//IL_0100: Expected I, but got I8
		*(long*)P_0 = (nint)frame;
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		*(long*)((ulong)(nint)P_0 + 16uL) = 0L;
		ITarget.Clip* ptr = (ITarget.Clip*)((ulong)(nint)P_0 + 24uL);
		*(int*)ptr = 2;
		Math_002ETRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E_002E_007Bctor_007D_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E((TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E*)((ulong)(nint)P_0 + 32uL), clipRect);
		*(long*)((ulong)(nint)P_0 + 64uL) = 0L;
		try
		{
			long num = *(long*)frame;
			TConvertibleDPI2_003Cfloat_003E* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleDPI2_003Cfloat_003E*>)(*(ulong*)(*(long*)num + 24)))((nint)num);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, (long)(nint)ptr2 + 4L, 4);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E obj2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj2, ptr2, 4);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 4), ref obj, 4);
			ITarget.Clip* ptr3 = (ITarget.Clip*)((ulong)(nint)P_0 + 120uL);
			TConvertibleRectPx_003Cint_003E* ptr4 = (TConvertibleRectPx_003Cint_003E*)ptr3;
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ptr4, clipRect, 16);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)ptr4 + 16L, ref obj2, 8);
			long num2 = *(long*)frame;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E);
			long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cint_003E*, TConvertibleRectPx_003Cint_003E*>)(*(ulong*)(*(long*)num2 + 288)))((nint)num2, &tConvertibleRectPx_003Cint_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref tConvertibleRectPx_003Cint_003E2, num3, 24);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj3);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref obj3, ref tConvertibleRectPx_003Cint_003E2, 16);
			if (Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EContains_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(clipRect, &obj3))
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj4);
				*(int*)(&obj4) = int.MinValue;
				System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 4)) = int.MinValue;
				System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)) = int.MaxValue;
				System.Runtime.CompilerServices.Unsafe.As<TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 12)) = int.MaxValue;
				// IL cpblk instruction
				System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ptr3, ref obj4, 16);
				*(int*)ptr = 1;
			}
			long num4 = *(long*)(*(ulong*)P_0);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Clip*, void>)(*(ulong*)(*(long*)num4 + 432)))((nint)num4, P_0);
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), (void*)((ulong)(nint)P_0 + 64uL));
			throw;
		}
	}

	internal unsafe static void Gfx_002EITarget_002EClip_002E_007Bdtor_007D(ITarget.Clip* P_0)
	{
		//IL_0018: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		try
		{
			Gfx_002EITarget_002EClip_002ERevoke(P_0);
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E*, void>)(&Ofc_002ETCntPtr_003CGEL_003A_003AIPath_0020const_0020_003E_002E_007Bdtor_007D), (void*)((ulong)(nint)P_0 + 64uL));
			throw;
		}
		ulong num = *(ulong*)((ulong)(nint)P_0 + 64uL);
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Gfx_002EITarget_002EClip_002ERevoke(ITarget.Clip* P_0)
	{
		//IL_001d: Expected I, but got I8
		//IL_001d: Expected I, but got I8
		if (*(int*)((ulong)(nint)P_0 + 24uL) != 0)
		{
			long num = *(long*)(*(ulong*)P_0);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ITarget.Clip*, void>)(*(ulong*)(*(long*)num + 440)))((nint)num, P_0);
		}
	}

	internal unsafe static void Ofc_002ETCntRef_003CGfx_003A_003AITarget_003E_002E_007Bdtor_007D(TCntRef_003CGfx_003A_003AITarget_003E* P_0)
	{
		//IL_000d: Expected I, but got I8
		//IL_000d: Expected I, but got I8
		long num = *(long*)P_0;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGEL_003A_003AIImage_003E_002E_007Bdtor_007D(TCntPtr_003CGEL_003A_003AIImage_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_003D(TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* P_0, IBitmapTarget* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EGetSize(TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0, TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* P_1)
	{
		TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* ptr;
		if (!Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate(P_0))
		{
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 4uL);
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 12uL);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3);
			*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3) = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2) - *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E);
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)P_0;
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E5 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 8uL);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
			*(int*)(&obj) = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E5) - *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 4), ref tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3, 4);
			ptr = &obj;
		}
		else
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj2);
			*(int*)(&obj2) = 0;
			System.Runtime.CompilerServices.Unsafe.As<TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 4)) = 0;
			ptr = &obj2;
		}
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_1, ptr, 8);
		return P_1;
	}

	internal unsafe static TBGRA_003Cunsigned_0020char_002C1_003E* ARC_002ETBGRA_003Cunsigned_0020char_002C1_003E_002EFromBGRAs(TBGRA_003Cunsigned_0020char_002C1_003E* P_0, byte _b, byte _g, byte _r, byte _a)
	{
		*(sbyte*)P_0 = (sbyte)((uint)(_b * _a + 127) / 255u);
		*(sbyte*)((ulong)(nint)P_0 + 1uL) = (sbyte)((uint)(_g * _a + 127) / 255u);
		*(sbyte*)((ulong)(nint)P_0 + 2uL) = (sbyte)((uint)(_r * _a + 127) / 255u);
		*(byte*)((ulong)(nint)P_0 + 3uL) = _a;
		return P_0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate(TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0)
	{
		TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 8uL);
		TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)P_0;
		int num;
		if (!(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2) > *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E)))
		{
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 12uL);
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 4uL);
			if (!(*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4) > *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3)))
			{
				num = 0;
				goto IL_0046;
			}
		}
		num = 1;
		goto IL_0046;
		IL_0046:
		return (byte)num != 0;
	}

	internal unsafe static TSize_003CMath_003A_003ATUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E_0020_003E* Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cunsigned_0020int_002Cstruct_0020Math_003A_003ADevicePixels_003E_002Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(TSize_003CMath_003A_003ATUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0, TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* src)
	{
		TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)src + 4uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E obj);
		*(int*)(&obj) = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E);
		TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)src;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E obj2);
		*(int*)(&obj2) = *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ref obj2, 4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, ref obj, 4);
		return P_0;
	}

	internal unsafe static TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cfloat_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002Cclass_0020Math_003A_003ATUnits_003Cdouble_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002C0_003E(TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* P_0, TVector2_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* src)
	{
		TUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj = *(TUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E*)((ulong)(nint)src + 8uL);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj2);
		*(float*)(&obj2) = (float)(*(double*)(&obj));
		TUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj3 = *(TUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E*)src;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E obj4);
		*(float*)(&obj4) = (float)(*(double*)(&obj3));
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(P_0, ref obj4, 4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)P_0 + 4L, ref obj2, 4);
		return P_0;
	}

	internal unsafe static TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E* Math_002ETRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E_002E_007Bctor_007D_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* src)
	{
		*(double*)P_0 = *(int*)src;
		*(double*)((ulong)(nint)P_0 + 8uL) = *(int*)((ulong)(nint)src + 4uL);
		*(double*)((ulong)(nint)P_0 + 16uL) = *(int*)((ulong)(nint)src + 8uL);
		*(double*)((ulong)(nint)P_0 + 24uL) = *(int*)((ulong)(nint)src + 12uL);
		return P_0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EContains_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* r)
	{
		int num;
		if (!Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate(P_0) && !Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate(r))
		{
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)r;
			TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)P_0;
			if ((byte)((*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E2) <= *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E)) ? 1u : 0u) != 0)
			{
				TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 8uL);
				TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)r + 8uL);
				if ((byte)((*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E4) <= *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E3)) ? 1u : 0u) != 0)
				{
					TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E5 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)r + 4uL);
					TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E6 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 4uL);
					if ((byte)((*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E6) <= *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E5)) ? 1u : 0u) != 0)
					{
						TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E7 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 12uL);
						TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tUnits_003Cint_002CMath_003A_003ADevicePixels_003E8 = *(TUnits_003Cint_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)r + 12uL);
						if ((byte)((*(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E8) <= *(int*)(&tUnits_003Cint_002CMath_003A_003ADevicePixels_003E7)) ? 1u : 0u) != 0)
						{
							num = 1;
							goto IL_00af;
						}
					}
				}
			}
		}
		num = 0;
		goto IL_00af;
		IL_00af:
		return (byte)num != 0;
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* Gfx_002EIBitmapTarget_002ECreate_003Cstruct_0020Math_003A_003ATSize_003Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_0020_003E_002Cstruct_0020GEL_003A_003AVector_003E(TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* P_0, TSize_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* sizeType, Vector* dpiType, ARC.AlphaMode alphaMode, uint supportedMethods)
	{
		uint num = 0u;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E obj);
		TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* ptr = Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cfloat_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002Cclass_0020Math_003A_003ATUnits_003Cdouble_002Cstruct_0020Math_003A_003ATUnitsRatioTag_003Cstruct_0020Math_003A_003ADevicePixels_002Cstruct_0020Math_003A_003AInches_003E_0020_003E_002C0_003E(&obj, (TVector2_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E*)dpiType);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleDPI2_003Cfloat_003E tConvertibleDPI2_003Cfloat_003E);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref tConvertibleDPI2_003Cfloat_003E, ptr, 4);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tConvertibleDPI2_003Cfloat_003E, 4), (long)(nint)ptr + 4L, 4);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TSize_003CMath_003A_003ATUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E_0020_003E obj2);
		Math_002Enumeric_cast_003Cclass_0020Math_003A_003ATUnits_003Cunsigned_0020int_002Cstruct_0020Math_003A_003ADevicePixels_003E_002Cclass_0020Math_003A_003ATUnits_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E_002C0_003E(&obj2, sizeType);
		Gfx_002EIBitmapTarget_002ECreate(P_0, &obj2, &tConvertibleDPI2_003Cfloat_003E, alphaMode, supportedMethods);
		try
		{
			num = 1u;
			return P_0;
		}
		catch
		{
			//try-fault
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIBitmapTarget_003E*, void>)(&Ofc_002ETCntPtr_003CGfx_003A_003AIBitmapTarget_003E_002E_007Bdtor_007D), P_0);
			}
			throw;
		}
	}

	internal unsafe static void Gfx_002EITarget_002EFrame_002EFill_003Cstruct_0020ARC_003A_003ATBGRA_003Cunsigned_0020char_002C1_003E_0020_003E(ITarget.Frame* P_0, TBGRA_003Cunsigned_0020char_002C1_003E color)
	{
		//IL_0015: Expected I, but got I8
		//IL_0015: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		//IL_0045: Expected I, but got I8
		long num = *(long*)P_0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E);
		TConvertibleRectPx_003Cint_003E* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cint_003E*, TConvertibleRectPx_003Cint_003E*>)(*(ulong*)(*(long*)num + 288)))((nint)num, &tConvertibleRectPx_003Cint_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, ptr, 16);
		long num2 = *(long*)P_0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TBGRA_003Cunsigned_0020char_002C2_003E obj2);
		ARC_002ETPixelConversion_003CARC_003A_003ATBGRA_003Cunsigned_0020char_002C2_003E_002CARC_003A_003ATBGRA_003Cunsigned_0020char_002C1_003E_002Cvoid_003E_002EConvert(&obj2, &color);
		Pixel32 pixel = (Pixel32)obj2;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Pixel32, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*, uint, void>)(*(ulong*)(*(long*)num2 + 400)))((nint)num2, pixel, &obj, 1u);
	}

	internal unsafe static TBGRA_003Cunsigned_0020char_002C2_003E* ARC_002ETPixelConversion_003CARC_003A_003ATBGRA_003Cunsigned_0020char_002C2_003E_002CARC_003A_003ATBGRA_003Cunsigned_0020char_002C1_003E_002Cvoid_003E_002EConvert(TBGRA_003Cunsigned_0020char_002C2_003E* P_0, TBGRA_003Cunsigned_0020char_002C1_003E* src)
	{
		byte b = *(byte*)((ulong)(nint)src + 3uL);
		byte b2 = b;
		byte alpha = b;
		byte value = *(byte*)src;
		byte b3 = ARC_002ETComponentTraits_003Cunsigned_0020char_002Cvoid_003E_002ETComponentHelper_003Cunsigned_0020char_002Cvoid_003E_002EUnpremultiplyAlpha(value, alpha);
		byte alpha2 = *(byte*)((ulong)(nint)src + 3uL);
		byte value2 = *(byte*)((ulong)(nint)src + 1uL);
		byte b4 = ARC_002ETComponentTraits_003Cunsigned_0020char_002Cvoid_003E_002ETComponentHelper_003Cunsigned_0020char_002Cvoid_003E_002EUnpremultiplyAlpha(value2, alpha2);
		byte alpha3 = *(byte*)((ulong)(nint)src + 3uL);
		byte value3 = *(byte*)((ulong)(nint)src + 2uL);
		byte b5 = ARC_002ETComponentTraits_003Cunsigned_0020char_002Cvoid_003E_002ETComponentHelper_003Cunsigned_0020char_002Cvoid_003E_002EUnpremultiplyAlpha(value3, alpha3);
		*(byte*)P_0 = b3;
		*(byte*)((ulong)(nint)P_0 + 1uL) = b4;
		*(byte*)((ulong)(nint)P_0 + 2uL) = b5;
		*(byte*)((ulong)(nint)P_0 + 3uL) = b2;
		return P_0;
	}

	internal static byte ARC_002ETComponentTraits_003Cunsigned_0020char_002Cvoid_003E_002ETComponentHelper_003Cunsigned_0020char_002Cvoid_003E_002EUnpremultiplyAlpha(byte value, byte alpha)
	{
		if (alpha != 0)
		{
			return (byte)((uint)(((uint)alpha < (uint)value ? ref alpha : ref value) * 255 + (alpha >>> 1)) / (uint)alpha);
		}
		return 0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D(Filter1D* P_0)
	{
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EFilter1D_002E__vecDelDtor(Filter1D* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			Filter1D* ptr = (Filter1D*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<Filter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal static double Microsoft_002EOffice_002EGraphics_002EGaussian(double x, double r, double c)
	{
		if (System.Math.Abs(r) < 9.999999717180685E-10)
		{
			r = 1E-06;
		}
		double num = x - c;
		double num2 = num * num / (r * 2.0 * r);
		if (num2 > 256.0)
		{
			num2 = 256.0;
		}
		return 1.0 / System.Math.Exp(num2);
	}

	internal unsafe static Filter1D* Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bctor_007D(Filter1D* P_0)
	{
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		*(long*)((ulong)(nint)P_0 + 8uL) = 0L;
		*(int*)((ulong)(nint)P_0 + 16uL) = 0;
		*(int*)((ulong)(nint)P_0 + 20uL) = 0;
		*(int*)((ulong)(nint)P_0 + 24uL) = 0;
		*(int*)((ulong)(nint)P_0 + 28uL) = 0;
		*(int*)((ulong)(nint)P_0 + 32uL) = 0;
		*(int*)((ulong)(nint)P_0 + 36uL) = 0;
		return P_0;
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E__vecDelDtor(BlurFilter1D* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			BlurFilter1D* ptr = (BlurFilter1D*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<BlurFilter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E_007Bdtor_007D(P_0);
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static BlurFilter1D* Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E_007Bctor_007D(BlurFilter1D* P_0, double perBlur)
	{
		//IL_001e: Expected I, but got I8
		//IL_0023: Expected I8, but got I
		//IL_0030: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bctor_007D((Filter1D*)P_0);
		try
		{
			*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
			void* ptr = Ofc_002EMalloc(68uL);
			BlurFilter1D* ptr2 = (BlurFilter1D*)((ulong)(nint)P_0 + 8uL);
			*(long*)ptr2 = (nint)ptr;
			*(int*)((ulong)(nint)P_0 + 36uL) = 1;
			BlurFilter1D* ptr3 = (BlurFilter1D*)((ulong)(nint)P_0 + 16uL);
			*(int*)ptr3 = 17;
			BlurFilter1D* ptr4 = (BlurFilter1D*)((ulong)(nint)P_0 + 32uL);
			*(int*)ptr4 = 0;
			double num = 100.0 - perBlur;
			double r = (100.0 - num) * 8.0 / 100.0;
			double num2 = (num + 4.0) * 0.25;
			int num3 = 0;
			int num4 = 0;
			BlurFilter1D* ptr5 = (BlurFilter1D*)((ulong)(nint)P_0 + 20uL);
			double num5 = *(int*)ptr5;
			long num6 = 0L;
			do
			{
				int num7 = (int)(Microsoft_002EOffice_002EGraphics_002EGaussian(num5, r, 0.0) * num2 + 0.5);
				*(int*)(*(long*)ptr2 + num6) = num7;
				if (num7 > 0)
				{
					num6 += 4;
				}
				else
				{
					num3++;
				}
				num4++;
				num5 += 1.0;
			}
			while (num4 < *(int*)ptr3);
			*(int*)ptr3 -= num3;
			*(int*)((ulong)(nint)P_0 + 28uL) = 0;
			int num8 = *(int*)ptr3;
			*(int*)((ulong)(nint)P_0 + 24uL) = num8 / 2;
			*(int*)ptr5 = num8 / -2;
			if (0 < num8)
			{
				int num9 = *(int*)ptr4;
				long num10 = *(long*)ptr2;
				uint num11 = (uint)num8;
				do
				{
					num9 = (*(int*)ptr4 = num9 + *(int*)num10);
					num10 += 4;
					num11 += uint.MaxValue;
				}
				while (num11 != 0);
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Filter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D), P_0);
			throw;
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EBlurFilter1D_002E_007Bdtor_007D(BlurFilter1D* P_0)
	{
		//IL_000c: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7BlurFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		try
		{
			BlurFilter1D* ptr = (BlurFilter1D*)((ulong)(nint)P_0 + 8uL);
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				delete_005B_005D((void*)num);
				*(long*)ptr = 0L;
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Filter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D), P_0);
			throw;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E__vecDelDtor(SharpenFilter1D* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			SharpenFilter1D* ptr = (SharpenFilter1D*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<SharpenFilter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E_007Bdtor_007D(P_0);
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static SharpenFilter1D* Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E_007Bctor_007D(SharpenFilter1D* P_0, double perSharpen)
	{
		//IL_008b: Expected I, but got I8
		//IL_0090: Expected I8, but got I
		//IL_009d: Expected I, but got I8
		//IL_00a7: Expected I, but got I8
		//IL_0128: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bctor_007D((Filter1D*)P_0);
		try
		{
			*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY06H _0024ArrayType_0024_0024_0024BY06H);
			*(int*)(&_0024ArrayType_0024_0024_0024BY06H) = 0;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 4)) = -1;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 8)) = -2;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 12)) = 21;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 16)) = -2;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 20)) = -1;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H, 24)) = 0;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY06H _0024ArrayType_0024_0024_0024BY06H2);
			*(int*)(&_0024ArrayType_0024_0024_0024BY06H2) = -1;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 4)) = -2;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 8)) = -6;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 12)) = 21;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 16)) = -6;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 20)) = -2;
			System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY06H, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _0024ArrayType_0024_0024_0024BY06H2, 24)) = -1;
			double num = perSharpen / 100.0;
			void* ptr = Ofc_002EMalloc(28uL);
			SharpenFilter1D* ptr2 = (SharpenFilter1D*)((ulong)(nint)P_0 + 8uL);
			*(long*)ptr2 = (nint)ptr;
			*(int*)((ulong)(nint)P_0 + 36uL) = 2;
			SharpenFilter1D* ptr3 = (SharpenFilter1D*)((ulong)(nint)P_0 + 16uL);
			*(int*)ptr3 = 7;
			SharpenFilter1D* ptr4 = (SharpenFilter1D*)((ulong)(nint)P_0 + 32uL);
			*(int*)ptr4 = 0;
			int num2 = 0;
			int num3 = 0;
			long num4 = 0L;
			_0024ArrayType_0024_0024_0024BY06H* ptr5 = &_0024ArrayType_0024_0024_0024BY06H2;
			_0024ArrayType_0024_0024_0024BY06H* ptr6 = &_0024ArrayType_0024_0024_0024BY06H;
			do
			{
				double num5 = *(int*)ptr6;
				double num6 = ((double)(*(int*)ptr5) - num5) * num + num5;
				int num7 = ((!(num6 < 0.0)) ? ((int)(num6 + 0.5)) : ((int)(num6 - 0.5)));
				*(int*)(*(long*)ptr2 + num4) = num7;
				if (num7 != 0)
				{
					num4 += 4;
				}
				else
				{
					num2++;
				}
				num3++;
				ptr6 = (_0024ArrayType_0024_0024_0024BY06H*)((ulong)(nint)ptr6 + 4uL);
				ptr5 = (_0024ArrayType_0024_0024_0024BY06H*)((ulong)(nint)ptr5 + 4uL);
			}
			while (num3 < *(int*)ptr3);
			*(int*)ptr3 -= num2;
			*(int*)((ulong)(nint)P_0 + 28uL) = 0;
			int num8 = *(int*)ptr3;
			*(int*)((ulong)(nint)P_0 + 24uL) = num8 / 2;
			*(int*)((ulong)(nint)P_0 + 20uL) = num8 / -2;
			if (0 < num8)
			{
				int num9 = *(int*)ptr4;
				long num10 = *(long*)ptr2;
				uint num11 = (uint)num8;
				do
				{
					num9 = (*(int*)ptr4 = num9 + *(int*)num10);
					num10 += 4;
					num11 += uint.MaxValue;
				}
				while (num11 != 0);
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Filter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D), P_0);
			throw;
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002ESharpenFilter1D_002E_007Bdtor_007D(SharpenFilter1D* P_0)
	{
		//IL_000c: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7SharpenFilter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		try
		{
			SharpenFilter1D* ptr = (SharpenFilter1D*)((ulong)(nint)P_0 + 8uL);
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				delete_005B_005D((void*)num);
				*(long*)ptr = 0L;
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<Filter1D*, void>)(&Microsoft_002EOffice_002EGraphics_002EFilter1D_002E_007Bdtor_007D), P_0);
			throw;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7Filter1D_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
	}

	internal unsafe static byte Microsoft_002EOffice_002EGraphics_002EMedian3x3(byte* b1, byte* b2, byte* b3)
	{
		//IL_000a: Expected I, but got I8
		//IL_001c: Expected I, but got I8
		//IL_00c0: Expected I, but got I8
		//IL_013f: Expected I, but got I8
		byte b4 = *b1;
		b1 = (byte*)((ulong)(nint)b1 + 1uL);
		byte b5 = *b1;
		byte b6 = *(byte*)((ulong)(nint)b1 + 1uL);
		byte b7 = *b2;
		b2 = (byte*)((ulong)(nint)b2 + 1uL);
		byte b8 = *b2;
		byte b9 = *(byte*)((ulong)(nint)b2 + 1uL);
		int num = b7 - b4;
		if (num < 0)
		{
			b4 = (byte)(b4 + num);
			b7 = (byte)(b7 - num);
		}
		int num2 = b8 - b5;
		if (num2 < 0)
		{
			b5 = (byte)(b5 + num2);
			b8 = (byte)(b8 - num2);
		}
		int num3 = b9 - b6;
		if (num3 < 0)
		{
			b6 = (byte)(b6 + num3);
			b9 = (byte)(b9 - num3);
		}
		int num4 = b5 - b4;
		if (num4 < 0)
		{
			b4 = (byte)(b4 + num4);
			b5 = (byte)(b5 - num4);
		}
		int num5 = b6 - b4;
		if (num5 < 0)
		{
			b6 = (byte)(b6 - num5);
		}
		int num6 = b9 - b8;
		if (num6 < 0)
		{
			b8 = (byte)(b8 + num6);
			b9 = (byte)(b9 - num6);
		}
		int num7 = b9 - b7;
		if (num7 < 0)
		{
			b7 = (byte)(b7 + num7);
		}
		byte b10 = *b3;
		b3 = (byte*)((ulong)(nint)b3 + 1uL);
		int num8 = b5 - b10;
		if (num8 < 0)
		{
			b10 = (byte)(b10 + num8);
			b5 = (byte)(b5 - num8);
		}
		int num9 = b7 - b6;
		if (num9 < 0)
		{
			b6 = (byte)(b6 + num9);
			b7 = (byte)(b7 - num9);
		}
		int num10 = b6 - b10;
		if (num10 < 0)
		{
			b10 = (byte)(b10 + num10);
			b6 = (byte)(b6 - num10);
		}
		int num11 = b8 - b10;
		if (num11 < 0)
		{
			b8 = (byte)(b8 - num11);
		}
		int num12 = b8 - b7;
		if (num12 < 0)
		{
			b7 = (byte)(b7 + num12);
			b8 = (byte)(b8 - num12);
		}
		int num13 = b8 - b5;
		if (num13 < 0)
		{
			b5 = (byte)(b5 + num13);
		}
		byte b11 = *b3;
		b3 = (byte*)((ulong)(nint)b3 + 1uL);
		int num14 = b5 - b11;
		if (num14 < 0)
		{
			b11 = (byte)(b11 + num14);
			b5 = (byte)(b5 - num14);
		}
		int num15 = b7 - b6;
		if (num15 < 0)
		{
			b6 = (byte)(b6 + num15);
			b7 = (byte)(b7 - num15);
		}
		int num16 = b6 - b11;
		if (num16 < 0)
		{
			b6 = (byte)(b6 - num16);
		}
		int num17 = b7 - b5;
		if (num17 < 0)
		{
			b5 = (byte)(b5 + num17);
		}
		byte b12 = *b3;
		int num18 = b6 - b5;
		if (num18 < 0)
		{
			b5 = (byte)(b5 + num18);
			b6 = (byte)(b6 - num18);
		}
		int num19 = b6 - b12;
		if (num19 < 0)
		{
			b12 = (byte)(b12 + num19);
		}
		int num20 = b5 - b12;
		if (num20 < 0)
		{
			b5 = (byte)(b5 - num20);
		}
		return b5;
	}

	internal unsafe static byte** Microsoft_002EOffice_002EGraphics_002ECreateByteMatrix(int iWidth, int iHeight)
	{
		//IL_00ab: Expected I, but got I8
		//IL_00a8: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_0079: Expected I8, but got I
		if (iWidth >= 0 && iHeight >= 0)
		{
			ulong num = (uint)iWidth;
			if (num <= 4294967295L)
			{
				int num2 = (int)num;
				ulong num3 = (uint)iHeight;
				ulong num4 = (uint)num2 * num3;
				if (num4 <= 4294967295L)
				{
					void* ptr = Ofc_002EMalloc((uint)num4);
					ulong num5 = num3 * 8;
					if (num5 <= 4294967295L)
					{
						uint num6 = (uint)num5;
						void* ptr2 = Ofc_002EMalloc(num6);
						*(long*)ptr2 = (nint)ptr;
						long num7 = 1L;
						long num8 = iHeight;
						if (num7 < num8)
						{
							long num9 = iWidth;
							do
							{
								long num10 = num7 * 8;
								*(long*)(num10 + (nint)ptr2) = *(long*)((nint)ptr2 + num10 - 8) + num9;
								num7++;
							}
							while (num7 < num8);
						}
						return (byte**)ptr2;
					}
					delete_005B_005D(ptr);
					return null;
				}
			}
			return null;
		}
		return null;
	}

	internal unsafe static int Microsoft_002EOffice_002EGraphics_002EDestroyByteMatrix(byte** matrix)
	{
		//IL_0011: Expected I, but got I8
		int result = 0;
		if (matrix != null)
		{
			ulong num = *(ulong*)matrix;
			if (num != 0L)
			{
				delete_005B_005D((void*)num);
			}
			delete_005B_005D(matrix);
			result = 1;
		}
		return result;
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E__vecDelDtor(ImageNeighborhood* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			ImageNeighborhood* ptr = (ImageNeighborhood*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<ImageNeighborhood*, void>)(&Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D(P_0);
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static ImageNeighborhood* Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bctor_007D(ImageNeighborhood* P_0, int width, int height)
	{
		//IL_0014: Expected I8, but got I
		//IL_0021: Expected I8, but got I
		//IL_0030: Expected I8, but got I
		//IL_005c: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		*(long*)((ulong)(nint)P_0 + 16uL) = (nint)Microsoft_002EOffice_002EGraphics_002ECreateByteMatrix(width, height);
		*(long*)((ulong)(nint)P_0 + 24uL) = (nint)Microsoft_002EOffice_002EGraphics_002ECreateByteMatrix(width, height);
		byte** ptr = Microsoft_002EOffice_002EGraphics_002ECreateByteMatrix(width, height);
		*(long*)((ulong)(nint)P_0 + 32uL) = (nint)ptr;
		if (*(long*)((ulong)(nint)P_0 + 16uL) != 0L && *(long*)((ulong)(nint)P_0 + 24uL) != 0L && ptr != null)
		{
			*(int*)((ulong)(nint)P_0 + 8uL) = width;
			*(int*)((ulong)(nint)P_0 + 12uL) = height;
		}
		else
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)P_0)))((nint)P_0, 1u);
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D(ImageNeighborhood* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7ImageNeighborhood_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		Microsoft_002EOffice_002EGraphics_002EDestroyByteMatrix((byte**)(*(ulong*)((ulong)(nint)P_0 + 16uL)));
		Microsoft_002EOffice_002EGraphics_002EDestroyByteMatrix((byte**)(*(ulong*)((ulong)(nint)P_0 + 24uL)));
		Microsoft_002EOffice_002EGraphics_002EDestroyByteMatrix((byte**)(*(ulong*)((ulong)(nint)P_0 + 32uL)));
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002ESetNeighbor(ImageNeighborhood* P_0, int y, int x, Microsoft.Office.Graphics.Color c)
	{
		long num = (long)y * 8L;
		long num2 = x;
		*(byte*)(*(long*)(*(long*)((ulong)(nint)P_0 + 16uL) + num) + num2) = c.R;
		*(byte*)(*(long*)(*(long*)((ulong)(nint)P_0 + 24uL) + num) + num2) = c.G;
		*(byte*)(*(long*)(*(long*)((ulong)(nint)P_0 + 32uL) + num) + num2) = c.B;
	}

	internal unsafe static MedianFilter3x3Plus* Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002E_007Bctor_007D(MedianFilter3x3Plus* P_0)
	{
		Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bctor_007D((ImageNeighborhood*)P_0, 3, 3);
		try
		{
			*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<ImageNeighborhood*, void>)(&Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002E__vecDelDtor(MedianFilter3x3Plus* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			MedianFilter3x3Plus* ptr = (MedianFilter3x3Plus*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 40uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<MedianFilter3x3Plus*, void>)(&Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D((ImageNeighborhood*)P_0);
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002E_007Bdtor_007D(MedianFilter3x3Plus* P_0)
	{
		*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7MedianFilter3x3Plus_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
		Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002E_007Bdtor_007D((ImageNeighborhood*)P_0);
	}

	internal unsafe static Microsoft.Office.Graphics.Color Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002EMedianSort(MedianFilter3x3Plus* P_0)
	{
		//IL_0019: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_003f: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		//IL_005f: Expected I, but got I8
		long num = *(long*)((ulong)(nint)P_0 + 16uL);
		byte r = Microsoft_002EOffice_002EGraphics_002EMedian3x3((byte*)(*(ulong*)num), (byte*)(*(ulong*)(num + 8)), (byte*)(*(ulong*)(num + 16)));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Microsoft.Office.Graphics.Color result);
		result.R = r;
		long num2 = *(long*)((ulong)(nint)P_0 + 24uL);
		result.G = Microsoft_002EOffice_002EGraphics_002EMedian3x3((byte*)(*(ulong*)num2), (byte*)(*(ulong*)(num2 + 8)), (byte*)(*(ulong*)(num2 + 16)));
		long num3 = *(long*)((ulong)(nint)P_0 + 32uL);
		result.B = Microsoft_002EOffice_002EGraphics_002EMedian3x3((byte*)(*(ulong*)num3), (byte*)(*(ulong*)(num3 + 8)), (byte*)(*(ulong*)(num3 + 16)));
		result.A = 0;
		return result;
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EPixels_002E__delDtor(Pixels* P_0, uint A_0)
	{
		//IL_0014: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L && *(bool*)((ulong)(nint)P_0 + 28uL))
		{
			delete_005B_005D((void*)num);
			*(long*)P_0 = 0L;
		}
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EPixels_002ESetPixel(Pixels* P_0, int y, int x, Microsoft.Office.Graphics.Color color)
	{
		if (x < 0 || y < 0 || x >= *(int*)((ulong)(nint)P_0 + 8uL) || y >= *(int*)((ulong)(nint)P_0 + 12uL))
		{
			return;
		}
		int num = *(byte*)((ulong)(nint)P_0 + 20uL) * x + *(int*)((ulong)(nint)P_0 + 16uL) * y;
		if (*(int*)((ulong)(nint)P_0 + 24uL) != 925707)
		{
			*(byte*)(num + *(long*)P_0) = color.B;
			*(byte*)(num + 1 + *(long*)P_0) = color.G;
			*(byte*)(num + 2 + *(long*)P_0) = color.R;
			if (*(byte*)((ulong)(nint)P_0 + 20uL) == 4)
			{
				*(byte*)(num + 3 + *(long*)P_0) = color.A;
			}
		}
		else
		{
			byte a = color.A;
			double num2 = (double)a / 255.0;
			*(sbyte*)(num + *(long*)P_0) = (sbyte)((uint)((double)color.B * num2) & 0xFF);
			*(sbyte*)(num + 1 + *(long*)P_0) = (sbyte)((uint)((double)color.G * num2) & 0xFF);
			*(sbyte*)(num + 2 + *(long*)P_0) = (sbyte)((uint)((double)color.R * num2) & 0xFF);
			*(byte*)(num + 3 + *(long*)P_0) = a;
		}
	}

	internal unsafe static Microsoft.Office.Graphics.Color Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(Pixels* P_0, int y, int x)
	{
		Microsoft.Office.Graphics.Color result = default(Microsoft.Office.Graphics.Color);
		if (x >= 0 && y >= 0 && x < *(int*)((ulong)(nint)P_0 + 8uL) && y < *(int*)((ulong)(nint)P_0 + 12uL))
		{
			byte b = *(byte*)((ulong)(nint)P_0 + 20uL);
			int num = b * x + *(int*)((ulong)(nint)P_0 + 16uL) * y;
			if (*(int*)((ulong)(nint)P_0 + 24uL) != 925707)
			{
				long num2 = *(long*)P_0;
				result.B = *(byte*)(num + num2);
				result.G = *(byte*)(num + 1 + num2);
				result.R = *(byte*)(num + 2 + num2);
				if (b == 4)
				{
					result.A = *(byte*)(num + 3 + num2);
				}
			}
			else
			{
				double num3 = 255.0 / (double)result.A;
				long num2 = *(long*)P_0;
				result.B = (byte)((uint)((double)(*(byte*)(num + num2)) * num3) & 0xFF);
				result.G = (byte)((uint)((double)(*(byte*)(num + 1 + num2)) * num3) & 0xFF);
				result.R = (byte)((uint)((double)(*(byte*)(num + 2 + num2)) * num3) & 0xFF);
				result.A = *(byte*)(num + 3 + num2);
			}
			return result;
		}
		return result;
	}

	internal unsafe static Microsoft.Office.Graphics.Color Microsoft_002EOffice_002EGraphics_002EPixels_002EGetSymmetricPixel(Pixels* P_0, int y, int x)
	{
		int num = *(int*)((ulong)(nint)P_0 + 8uL) - 1;
		int num2 = *(int*)((ulong)(nint)P_0 + 12uL) - 1;
		if (x < 0)
		{
			x = -x;
		}
		else if (x > num)
		{
			x = num * 2 - x;
		}
		if (y < 0)
		{
			y = -y;
		}
		else if (y > num2)
		{
			y = num2 * 2 - y;
		}
		return Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x);
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(Filter1D* pFilter, int filterIndex, Microsoft.Office.Graphics.Color color, int* red, int* green, int* blue)
	{
		int num = *(int*)((long)filterIndex * 4L + *(long*)((ulong)(nint)pFilter + 8uL));
		*red += color.R * num;
		*green += color.G * num;
		*blue += color.B * num;
	}

	internal unsafe static Microsoft.Office.Graphics.Color Microsoft_002EOffice_002EGraphics_002EPixels_002EConvolvePixelInX(Pixels* P_0, int y, int x, Filter1D* pFilter)
	{
		//IL_00de: Expected I, but got I8
		int num = *(int*)((ulong)(nint)pFilter + 20uL);
		int num2 = *(int*)((ulong)(nint)pFilter + 24uL);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		if (num + x >= 0 && num2 + x < *(int*)((ulong)(nint)P_0 + 8uL))
		{
			if (num <= num2)
			{
				int num6 = 0;
				int num7 = num2 - num + 1;
				do
				{
					Microsoft.Office.Graphics.Color color = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, num6 + (num + x));
					Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num6, color, &num3, &num4, &num5);
					num6++;
					num7 += -1;
				}
				while (num7 != 0);
			}
		}
		else if (num + x < 0)
		{
			if (num <= num2)
			{
				int num8 = num + x;
				int num9 = -(num + x);
				int num10 = num9;
				int num11 = num2 - num + 1;
				do
				{
					int x2 = ((num8 > 0) ? num8 : num10);
					Microsoft.Office.Graphics.Color color2 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x2);
					Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num9 + num8, color2, &num3, &num4, &num5);
					num8++;
					num10 += -1;
					num11 += -1;
				}
				while (num11 != 0);
			}
		}
		else if (num <= num2)
		{
			Pixels* ptr = (Pixels*)((ulong)(nint)P_0 + 8uL);
			int num12 = num + x;
			int num13 = -(num + x);
			int num14 = num2 - num + 1;
			do
			{
				int num15 = *(int*)ptr;
				int x3 = ((num12 >= num15) ? (num15 * 2 - num12 - 2) : num12);
				Microsoft.Office.Graphics.Color color3 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x3);
				Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num12 + num13, color3, &num3, &num4, &num5);
				num12++;
				num14 += -1;
			}
			while (num14 != 0);
		}
		int num16 = *(int*)((ulong)(nint)pFilter + 32uL);
		if (num16 != 0 && num16 != 1)
		{
			num3 /= num16;
			num4 /= num16;
			num5 /= num16;
		}
		Microsoft.Office.Graphics.Color color4 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x);
		int num17 = num5;
		num17 = ((num5 <= 255) ? ((num5 >= 0) ? num17 : 0) : 255);
		int num18 = num4;
		num18 = ((num4 <= 255) ? ((num4 >= 0) ? num18 : 0) : 255);
		int num19 = num3;
		num19 = ((num3 <= 255) ? ((num3 >= 0) ? num19 : 0) : 255);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Microsoft.Office.Graphics.Color result);
		result.R = (byte)num19;
		result.G = (byte)num18;
		result.B = (byte)num17;
		result.A = color4.A;
		return result;
	}

	internal unsafe static Microsoft.Office.Graphics.Color Microsoft_002EOffice_002EGraphics_002EPixels_002EConvolvePixelInY(Pixels* P_0, int y, int x, Filter1D* pFilter)
	{
		//IL_00e0: Expected I, but got I8
		int num = *(int*)((ulong)(nint)pFilter + 20uL);
		int num2 = *(int*)((ulong)(nint)pFilter + 24uL);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		if (num + y >= 0 && num2 + y < *(int*)((ulong)(nint)P_0 + 12uL))
		{
			if (num <= num2)
			{
				int num6 = 0;
				int num7 = num2 - num + 1;
				do
				{
					Microsoft.Office.Graphics.Color color = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, num6 + (num + y), x);
					Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num6, color, &num3, &num4, &num5);
					num6++;
					num7 += -1;
				}
				while (num7 != 0);
			}
		}
		else if (num + y < 0)
		{
			if (num <= num2)
			{
				int num8 = num + y;
				int num9 = -(num + y);
				int num10 = num9;
				int num11 = num2 - num + 1;
				do
				{
					int y2 = ((num8 > 0) ? num8 : num10);
					Microsoft.Office.Graphics.Color color2 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y2, x);
					Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num9 + num8, color2, &num3, &num4, &num5);
					num8++;
					num10 += -1;
					num11 += -1;
				}
				while (num11 != 0);
			}
		}
		else if (num <= num2)
		{
			Pixels* ptr = (Pixels*)((ulong)(nint)P_0 + 12uL);
			int num12 = num + y;
			int num13 = -(num + y);
			int num14 = num2 - num + 1;
			do
			{
				int num15 = *(int*)ptr;
				int y3 = ((num12 >= num15) ? (num15 * 2 - num12 - 2) : num12);
				Microsoft.Office.Graphics.Color color3 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y3, x);
				Microsoft_002EOffice_002EGraphics_002EPixels_002EUpdateColorByFilter(pFilter, num12 + num13, color3, &num3, &num4, &num5);
				num12++;
				num14 += -1;
			}
			while (num14 != 0);
		}
		int num16 = *(int*)((ulong)(nint)pFilter + 32uL);
		if (num16 != 0 && num16 != 1)
		{
			num3 /= num16;
			num4 /= num16;
			num5 /= num16;
		}
		Microsoft.Office.Graphics.Color color4 = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x);
		int num17 = num5;
		num17 = ((num5 <= 255) ? ((num5 >= 0) ? num17 : 0) : 255);
		int num18 = num4;
		num18 = ((num4 <= 255) ? ((num4 >= 0) ? num18 : 0) : 255);
		int num19 = num3;
		num19 = ((num3 <= 255) ? ((num3 >= 0) ? num19 : 0) : 255);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Microsoft.Office.Graphics.Color result);
		result.R = (byte)num19;
		result.G = (byte)num18;
		result.B = (byte)num17;
		result.A = color4.A;
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoise(Pixels* P_0, double deNoisePercentage)
	{
		//IL_002f: Expected I, but got I8
		//IL_01c9: Expected I, but got I8
		if (deNoisePercentage <= 0.0)
		{
			return true;
		}
		void* ptr = Ofc_002EMalloc(40uL);
		MedianFilter3x3Plus* p = (MedianFilter3x3Plus*)ptr;
		MedianFilter3x3Plus* ptr2;
		try
		{
			ptr2 = Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002E_007Bctor_007D((MedianFilter3x3Plus*)ptr);
		}
		catch
		{
			//try-fault
			delete(p, null);
			throw;
		}
		bool result = false;
		if (ptr2 != null)
		{
			if (*(int*)((ulong)(nint)P_0 + 12uL) >= 3)
			{
				int num = *(int*)((ulong)(nint)P_0 + 8uL);
				if (num >= 3)
				{
					int num2 = *(int*)((ulong)(nint)ptr2 + 8uL) >> 1;
					int num3 = *(int*)((ulong)(nint)ptr2 + 12uL) >> 1;
					int num4 = 0;
					if (0 < num3)
					{
						do
						{
							int num5 = 0;
							if (0 < num)
							{
								do
								{
									Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(P_0, num4, num5, ptr2, false);
									num5++;
									num = *(int*)((ulong)(nint)P_0 + 8uL);
								}
								while (num5 < num);
							}
							num4++;
						}
						while (num4 < num3);
					}
					int num6 = *(int*)((ulong)(nint)P_0 + 12uL);
					int num7 = num6 - num3;
					if (num7 < num6)
					{
						num = *(int*)((ulong)(nint)P_0 + 8uL);
						do
						{
							int num8 = 0;
							if (0 < num)
							{
								do
								{
									Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(P_0, num7, num8, ptr2, false);
									num8++;
									num = *(int*)((ulong)(nint)P_0 + 8uL);
								}
								while (num8 < num);
							}
							num7++;
						}
						while (num7 < *(int*)((ulong)(nint)P_0 + 12uL));
					}
					int num9 = 0;
					if (0 < *(int*)((ulong)(nint)P_0 + 12uL))
					{
						do
						{
							int num10 = 0;
							if (0 < num2)
							{
								do
								{
									Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(P_0, num9, num10, ptr2, false);
									num10++;
								}
								while (num10 < num2);
							}
							num9++;
						}
						while (num9 < *(int*)((ulong)(nint)P_0 + 12uL));
					}
					int num11 = 0;
					if (0 < *(int*)((ulong)(nint)P_0 + 12uL))
					{
						num = *(int*)((ulong)(nint)P_0 + 8uL);
						do
						{
							int num12 = num - num2;
							if (num12 < num)
							{
								do
								{
									Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(P_0, num11, num12, ptr2, false);
									num12++;
									num = *(int*)((ulong)(nint)P_0 + 8uL);
								}
								while (num12 < num);
							}
							num11++;
						}
						while (num11 < *(int*)((ulong)(nint)P_0 + 12uL));
					}
					int num13 = num3;
					if (num3 < *(int*)((ulong)(nint)P_0 + 12uL) - num3)
					{
						int num14 = *(int*)((ulong)(nint)P_0 + 8uL) - num2;
						do
						{
							int num15 = num2;
							if (num2 < num14)
							{
								do
								{
									Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(P_0, num13, num15, ptr2, true);
									num15++;
									num14 = *(int*)((ulong)(nint)P_0 + 8uL) - num2;
								}
								while (num15 < num14);
							}
							num13++;
						}
						while (num13 < *(int*)((ulong)(nint)P_0 + 12uL) - num3);
					}
					result = true;
				}
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, void*>)(*(ulong*)(*(ulong*)ptr2)))((nint)ptr2, 1u);
		}
		return result;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EPixels_002EPointOp(Pixels* P_0, byte* lut)
	{
		//IL_000e: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		int num = *(int*)((ulong)(nint)P_0 + 12uL);
		long num2 = *(long*)P_0;
		byte* ptr = (byte*)num2;
		byte* ptr2 = (byte*)num2;
		if (num == 0)
		{
			return;
		}
		do
		{
			num += -1;
			int num3 = *(int*)((ulong)(nint)P_0 + 16uL);
			if (num3 != 0)
			{
				do
				{
					num3 += -1;
					byte* intPtr = ptr;
					*intPtr = *(byte*)((ulong)(*intPtr) + (ulong)(nint)lut);
					ptr = (byte*)((ulong)(nint)ptr + 1uL);
				}
				while (num3 != 0);
			}
			ptr2 = (byte*)((ulong)(*(int*)((ulong)(nint)P_0 + 16uL)) + (ulong)(nint)ptr2);
			ptr = ptr2;
		}
		while (num != 0);
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EPixels_002EDeNoiseOnePixel(Pixels* P_0, int y, int x, MedianFilter3x3Plus* mFilt, [MarshalAs(UnmanagedType.U1)] bool bInterior)
	{
		Microsoft_002EOffice_002EGraphics_002EPixels_002EGetNeighborhood(P_0, y, x, (ImageNeighborhood*)mFilt, bInterior);
		Microsoft.Office.Graphics.Color color = Microsoft_002EOffice_002EGraphics_002EMedianFilter3x3Plus_002EMedianSort(mFilt);
		color.A = Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, x).A;
		Microsoft_002EOffice_002EGraphics_002EPixels_002ESetPixel(P_0, y, x, color);
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EPixels_002EGetNeighborhood(Pixels* P_0, int yLoc, int xLoc, ImageNeighborhood* nHood, [MarshalAs(UnmanagedType.U1)] bool bInterior)
	{
		int num = *(int*)((ulong)(nint)nHood + 8uL);
		int num2 = num >> 1;
		int num3 = *(int*)((ulong)(nint)nHood + 12uL);
		int num4 = num3 >> 1;
		int num5 = 0;
		if (0 >= num3)
		{
			return;
		}
		int num6 = yLoc - num4;
		do
		{
			int num7 = 0;
			if (0 < num)
			{
				int y = num6 + num5;
				int num8 = xLoc - num2;
				do
				{
					Microsoft.Office.Graphics.Color color = default(Microsoft.Office.Graphics.Color);
					color = ((!bInterior) ? Microsoft_002EOffice_002EGraphics_002EPixels_002EGetSymmetricPixel(P_0, y, num8 + num7) : Microsoft_002EOffice_002EGraphics_002EPixels_002EGetPixel(P_0, y, num8 + num7));
					Microsoft_002EOffice_002EGraphics_002EImageNeighborhood_002ESetNeighbor(nHood, num5, num7, color);
					num7++;
					num = *(int*)((ulong)(nint)nHood + 8uL);
				}
				while (num7 < num);
			}
			num5++;
		}
		while (num5 < *(int*)((ulong)(nint)nHood + 12uL));
	}

	internal unsafe static void _003FA0x41d0ed77_002E_003F_003F__Eg_pPublicFactory_0040Graphics_0040Mso_0040_0040YMXXZ()
	{
		_atexit_m((delegate*<void>)(&_003FA0x41d0ed77_002E_003F_003F__Fg_pPublicFactory_0040Graphics_0040Mso_0040_0040YMXXZ));
	}

	internal unsafe static void _003FA0x41d0ed77_002E_003F_003F__Fg_pPublicFactory_0040Graphics_0040Mso_0040_0040YMXXZ()
	{
		ARC_002ETPtr_003CARC_003A_003AIFactory_003E_002E_007Bdtor_007D((TPtr_003CARC_003A_003AIFactory_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Mso_002EGraphics_002Eg_pPublicFactory));
	}

	internal unsafe static void _003FA0x41d0ed77_002E_003F_003F__Eg_p2DFactory_0040Graphics_0040Mso_0040_0040YMXXZ()
	{
		_atexit_m((delegate*<void>)(&_003FA0x41d0ed77_002E_003F_003F__Fg_p2DFactory_0040Graphics_0040Mso_0040_0040YMXXZ));
	}

	internal unsafe static void _003FA0x41d0ed77_002E_003F_003F__Fg_p2DFactory_0040Graphics_0040Mso_0040_0040YMXXZ()
	{
		ARC_002ETPtr_003CARC_003A_003AIFactory_003E_002E_007Bdtor_007D((TPtr_003CARC_003A_003AIFactory_003E*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Mso_002EGraphics_002Eg_p2DFactory));
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Mso_002EGraphics_002ECreatePublicFactory()
	{
		//IL_0049: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_005a: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_0084: Expected I8, but got I
		//IL_007c: Expected I, but got I8
		//IL_007c: Expected I, but got I8
		//IL_00a9: Expected I, but got I8
		//IL_00a9: Expected I, but got I8
		//IL_0107: Expected I, but got I8
		//IL_0107: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TPtr_003CARC_003A_003AIDomain2D_003E tPtr_003CARC_003A_003AIDomain2D_003E);
		ARC_002ECreateDomain2D(&tPtr_003CARC_003A_003AIDomain2D_003E, (Domain2DType)0u, true);
		byte result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TPtr_003CARC_003A_003AIDomain3D_003E tPtr_003CARC_003A_003AIDomain3D_003E);
			ARC_002ECreateDomain3D(&tPtr_003CARC_003A_003AIDomain3D_003E, (Domain3DType)0u, true);
			try
			{
				if (*(long*)(&tPtr_003CARC_003A_003AIDomain2D_003E) != 0L && *(long*)(&tPtr_003CARC_003A_003AIDomain3D_003E) != 0L)
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out StaticConfig staticConfig);
					ARC_002EStaticConfig_002E_007Bctor_007D(&staticConfig);
					System.Runtime.CompilerServices.Unsafe.As<StaticConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref staticConfig, 20)) = 0;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out TPtr_003CARC_003A_003AIFactory_003E tPtr_003CARC_003A_003AIFactory_003E);
					TPtr_003CARC_003A_003AIFactory_003E* ptr = ARC_002ECreateFactory(&tPtr_003CARC_003A_003AIFactory_003E, (IDomain2D*)(*(ulong*)(&tPtr_003CARC_003A_003AIDomain2D_003E)), (IDomain3D*)(*(ulong*)(&tPtr_003CARC_003A_003AIDomain3D_003E)), &staticConfig, null, (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040));
					try
					{
						ulong num = *(ulong*)ptr;
						if (System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) != (long)num)
						{
							IFactory* ptr2 = (IFactory*)num;
							*(long*)ptr = 0L;
							if (System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) != 0L)
							{
								((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_pPublicFactory) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory));
							}
							System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) = (nint)ptr2;
						}
					}
					catch
					{
						//try-fault
						___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TPtr_003CARC_003A_003AIFactory_003E*, void>)(&ARC_002ETPtr_003CARC_003A_003AIFactory_003E_002E_007Bdtor_007D), &tPtr_003CARC_003A_003AIFactory_003E);
						throw;
					}
					if (*(long*)(&tPtr_003CARC_003A_003AIFactory_003E) != 0L)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)(*(ulong*)(&tPtr_003CARC_003A_003AIFactory_003E)) + 8)))((nint)(*(long*)(&tPtr_003CARC_003A_003AIFactory_003E)));
					}
				}
				result = (byte)((System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) != 0) ? 1u : 0u);
			}
			catch
			{
				//try-fault
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TPtr_003CARC_003A_003AIDomain3D_003E*, void>)(&ARC_002ETPtr_003CARC_003A_003AIDomain3D_003E_002E_007Bdtor_007D), &tPtr_003CARC_003A_003AIDomain3D_003E);
				throw;
			}
			if (*(long*)(&tPtr_003CARC_003A_003AIDomain3D_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)(*(ulong*)(&tPtr_003CARC_003A_003AIDomain3D_003E)) + 8)))((nint)(*(long*)(&tPtr_003CARC_003A_003AIDomain3D_003E)));
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TPtr_003CARC_003A_003AIDomain2D_003E*, void>)(&ARC_002ETPtr_003CARC_003A_003AIDomain2D_003E_002E_007Bdtor_007D), &tPtr_003CARC_003A_003AIDomain2D_003E);
			throw;
		}
		if (*(long*)(&tPtr_003CARC_003A_003AIDomain2D_003E) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)(*(ulong*)(&tPtr_003CARC_003A_003AIDomain2D_003E)) + 8)))((nint)(*(long*)(&tPtr_003CARC_003A_003AIDomain2D_003E)));
		}
		return result != 0;
	}

	internal unsafe static StaticConfig* ARC_002EStaticConfig_002E_007Bctor_007D(StaticConfig* P_0)
	{
		*(int*)P_0 = 5;
		*(int*)((ulong)(nint)P_0 + 4uL) = 1;
		*(int*)((ulong)(nint)P_0 + 8uL) = 1;
		*(int*)((ulong)(nint)P_0 + 12uL) = 0;
		*(int*)((ulong)(nint)P_0 + 16uL) = 0;
		*(sbyte*)((ulong)(nint)P_0 + 20uL) = 1;
		*(sbyte*)((ulong)(nint)P_0 + 21uL) = 1;
		*(sbyte*)((ulong)(nint)P_0 + 22uL) = 1;
		*(sbyte*)((ulong)(nint)P_0 + 23uL) = 0;
		*(sbyte*)((ulong)(nint)P_0 + 24uL) = 0;
		*(sbyte*)((ulong)(nint)P_0 + 25uL) = 1;
		*(sbyte*)((ulong)(nint)P_0 + 26uL) = 0;
		*(sbyte*)((ulong)(nint)P_0 + 27uL) = 0;
		return P_0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Mso_002EGraphics_002ECreate2DFactory()
	{
		//IL_003d: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out FactoryOptions factoryOptions);
		*(int*)(&factoryOptions) = 0;
		System.Runtime.CompilerServices.Unsafe.As<FactoryOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref factoryOptions, 8)) = 0;
		System.Runtime.CompilerServices.Unsafe.As<FactoryOptions, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref factoryOptions, 16)) = 0L;
		System.Runtime.CompilerServices.Unsafe.As<FactoryOptions, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref factoryOptions, 24)) = 1;
		System.Runtime.CompilerServices.Unsafe.As<FactoryOptions, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref factoryOptions, 4)) = 1;
		if (System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_p2DFactory) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory));
		}
		System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory) = 0L;
		if (!Mso_002EGraphics_002ECreatePrivateFactory(&factoryOptions, (IFactory**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Mso_002EGraphics_002Eg_p2DFactory), (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_C_0040_1CG_0040MIDPOAJM_0040_003F_0024AAS_003F_0024AAh_003F_0024AAa_003F_0024AAp_003F_0024AAe_003F_0024AAB_003F_0024AAu_003F_0024AAi_003F_0024AAl_003F_0024AAd_003F_0024AAe_003F_0024AAr_003F_0024AAD_003F_0024AAo_003F_0024AAt_003F_0024AAN_003F_0024AAe_003F_0024AAt_003F_0024AA_003F_0024AA_0040)))
		{
			MsoShipAssertTagProc(0u);
		}
		return (byte)((System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory) != 0) ? 1u : 0u) != 0;
	}

	internal unsafe static void Mso_002EGraphics_002EDestroyPublicFactory()
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_pPublicFactory) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory));
		}
		System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory) = 0L;
	}

	internal unsafe static void Mso_002EGraphics_002EDestroy2DFactory()
	{
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory) != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_p2DFactory) + 8)))((nint)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory));
		}
		System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_p2DFactory) = 0L;
	}

	internal unsafe static IFactory* Mso_002EGraphics_002EGetPublicFactory()
	{
		//IL_0007: Expected I, but got I8
		return (IFactory*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_pPublicFactory);
	}

	internal unsafe static IFactory* Mso_002EGraphics_002EGetPublicFactory(FactoryUsage usage)
	{
		//IL_0036: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		switch (usage)
		{
		default:
			MsoShipAssertTagProc(0u);
			return (IFactory*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_pPublicFactory);
		case (FactoryUsage)3:
		case (FactoryUsage)4:
			return (IFactory*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_p2DFactory);
		case (FactoryUsage)2:
			CrashWithRecovery(0u, null);
			break;
		case (FactoryUsage)0:
		case (FactoryUsage)1:
			break;
		}
		return (IFactory*)System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, ulong>(ref Mso_002EGraphics_002Eg_pPublicFactory);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Mso_002EGraphics_002ECreatePrivateFactory(FactoryOptions* options, IFactory** ppFactory, char* wzFactoryUsage)
	{
		//IL_005b: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_007d: Expected I8, but got I
		//IL_00a4: Expected I, but got I8
		//IL_00a4: Expected I, but got I8
		if (*(int*)options == 0 && *(int*)((ulong)(nint)options + 4uL) == 1 && *(int*)((ulong)(nint)options + 8uL) == 0 && *(long*)((ulong)(nint)options + 16uL) == 0L && *(bool*)((ulong)(nint)options + 24uL))
		{
			*(long*)ppFactory = 0L;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out StaticConfig staticConfig);
			ARC_002EStaticConfig_002E_007Bctor_007D(&staticConfig);
			System.Runtime.CompilerServices.Unsafe.As<StaticConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref staticConfig, 20)) = 0;
			long mso_002EGraphics_002Eg_pPublicFactory = System.Runtime.CompilerServices.Unsafe.As<TPtr_003CARC_003A_003AIFactory_003E, long>(ref Mso_002EGraphics_002Eg_pPublicFactory);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TPtr_003CARC_003A_003AIFactory_003E tPtr_003CARC_003A_003AIFactory_003E);
			ARC_002ECreateFactory(&tPtr_003CARC_003A_003AIFactory_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDomain2D*>)(*(ulong*)(*(long*)mso_002EGraphics_002Eg_pPublicFactory + 104)))((nint)mso_002EGraphics_002Eg_pPublicFactory), null, &staticConfig, null, wzFactoryUsage);
			bool result;
			try
			{
				if (*(long*)(&tPtr_003CARC_003A_003AIFactory_003E) == 0L)
				{
					result = false;
				}
				else
				{
					IFactory* ptr = (IFactory*)(*(ulong*)(&tPtr_003CARC_003A_003AIFactory_003E));
					*(long*)(&tPtr_003CARC_003A_003AIFactory_003E) = 0L;
					*(long*)ppFactory = (nint)ptr;
					result = true;
				}
			}
			catch
			{
				//try-fault
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TPtr_003CARC_003A_003AIFactory_003E*, void>)(&ARC_002ETPtr_003CARC_003A_003AIFactory_003E_002E_007Bdtor_007D), &tPtr_003CARC_003A_003AIFactory_003E);
				throw;
			}
			if (*(long*)(&tPtr_003CARC_003A_003AIFactory_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)(*(ulong*)(&tPtr_003CARC_003A_003AIFactory_003E)) + 8)))((nint)(*(long*)(&tPtr_003CARC_003A_003AIFactory_003E)));
			}
			return result;
		}
		return false;
	}

	internal unsafe static void ARC_002ETPtr_003CARC_003A_003AIFactory_003E_002E_007Bdtor_007D(TPtr_003CARC_003A_003AIFactory_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void ARC_002ETPtr_003CARC_003A_003AIDomain3D_003E_002E_007Bdtor_007D(TPtr_003CARC_003A_003AIDomain3D_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void ARC_002ETPtr_003CARC_003A_003AIDomain2D_003E_002E_007Bdtor_007D(TPtr_003CARC_003A_003AIDomain2D_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool Microsoft_002EOffice_002EGraphics_002EFEqualTo(float left, float right)
	{
		return (float)System.Math.Abs((double)(float)((double)left - (double)right)) < 1E-09f;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGEL_003A_003AIPath_003E_002E_007Bdtor_007D(TCntPtr_003CGEL_003A_003AIPath_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void* Mso_002ELogging_002EStructuredHr_002E__vecDelDtor(StructuredHr* P_0, uint A_0)
	{
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			StructuredHr* ptr = (StructuredHr*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 24uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<StructuredHr*, void>)(&Mso_002ELogging_002EStructuredHr_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void Mso_002ELogging_002EStructuredHr_002E_007Bdtor_007D(StructuredHr* P_0)
	{
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGEL_003A_003AITypeface_003E_002E_007Bdtor_007D(TCntPtr_003CGEL_003A_003AITypeface_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AITextPrimitive_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AITextPrimitive_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIImagePrimitive_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIPathPrimitive_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIFigurePrimitive_003E_002E_003D(TCntPtr_003CGfx_003A_003AIFigurePrimitive_003E* P_0, IFigurePrimitive* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void* Mso_002EMemory_002EThrow_002EAllocate(ulong cb)
	{
		void* ptr = Mso_002EMemory_002EAllocateEx(cb, 1u);
		if (ptr == null)
		{
			ThrowOOM();
		}
		return ptr;
	}

	internal unsafe static void* Ofc_002EMalloc(ulong size)
	{
		return Mso_002EMemory_002EThrow_002EAllocate(size);
	}

	internal unsafe static void Ofc_002EFree(void* p)
	{
		Mso_002EMemory_002EFree(p);
	}

	internal unsafe static int MsoIsTTEmbeddingEnabledEx(HDC__* hdc, int* pfEnabled, char* wzFontFaceName, delegate* unmanaged[Cdecl, Cdecl]<HDC__*, int*, int> pfnTTIsEmbeddingEnabled)
	{
		return 0;
	}

	internal unsafe static int MsoExtTextOutWEx(HDC__* hdc, int xp, int yp, uint eto, tagRECT* lprect, char* lpwch, uint cLen, int* lpdxp, uint grfFlDc, _FLCS* pflcs)
	{
		return ExtTextOutW(hdc, xp, yp, eto & 0xBFFFFFFFu, lprect, lpwch, cLen, lpdxp);
	}

	internal unsafe static int MsoOpenPrinterW(char* wz, void** phprt, _PRINTER_DEFAULTSW* ppdef)
	{
		DebugBreak();
		return 0;
	}

	internal unsafe static int MsoClosePrinter(void* h)
	{
		DebugBreak();
		return 0;
	}

	internal unsafe static int MsoGetTextExtentPointWEx(HDC__* hdc, char* lpwch, int cch, tagSIZE* lpSize, uint eto, uint grfFlDc, _FLCS* pflcs)
	{
		return GetTextExtentPoint32W(hdc, lpwch, cch, lpSize);
	}

	internal unsafe static int MsoHrBeginStructNodeInEmf(HDC__* hdc, int idNodeParent, int iSortOrder, int fContentNode, _MsoDocexStructNode* pstructnode)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrEndStructContentNodeInEmf(HDC__* hdc)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrBeginTextRunInEmf(HDC__* hdc, uint lcid, ushort* rgwGlyphIndex, char* pwchActualText, int fRTL)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrEndTextRunInEmf(HDC__* hdc)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrEmitExternalHyperlinkToEmf(HDC__* hdc, char* wzLink, tagRECT* prcdvSrc)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrEmitInternalHyperlinkToEmf(HDC__* hdc, uint iTargetPage, float xtfvTarget, float ytfvTarget, float dytfTargetPage, tagRECT* prcdvSrc)
	{
		return -2147467259;
	}

	internal unsafe static int MsoHrEmitPageNameToEmf(HDC__* hdc, char* wzPageName)
	{
		return -2147467259;
	}

	internal unsafe static IMsoBlip* MsoPibFromWzOptions(char* wzFile, uint cp, _MSOABORT* pabort, char* pwzExt, int fOptions)
	{
		//IL_0003: Expected I, but got I8
		return null;
	}

	internal unsafe static Pixel32* ARC_002EPixel32_002E_007Bctor_007D(Pixel32* P_0, byte _b, byte _g, byte _r, byte _a)
	{
		*(byte*)P_0 = _b;
		*(byte*)((ulong)(nint)P_0 + 1uL) = _g;
		*(byte*)((ulong)(nint)P_0 + 2uL) = _r;
		*(byte*)((ulong)(nint)P_0 + 3uL) = _a;
		return P_0;
	}

	internal unsafe static double GEL_002EDistance(Point* p1, Point* p2)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref point, p2, 16);
		*(double*)(&point) -= *(double*)p1;
		System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)) -= *(double*)((ulong)(nint)p1 + 8uL);
		return System.Math.Sqrt(*(double*)(&point) * *(double*)(&point) + System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)) * System.Runtime.CompilerServices.Unsafe.As<Point, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref point, 8)));
	}

	internal unsafe static HitTestPolygonAccumulator* Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E_007Bctor_007D(HitTestPolygonAccumulator* P_0, IList<Point2D> points, float oneDHitTol)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_0044: Expected I, but got I8
		try
		{
			*(long*)P_0 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003F_003F_7HitTestPolygonAccumulator_0040Graphics_0040Office_0040Microsoft_0040_00406B_0040);
			HitTestPolygonAccumulator* ptr = (HitTestPolygonAccumulator*)((ulong)(nint)P_0 + 8uL);
			*(long*)ptr = (nint)((IntPtr)GCHandle.Alloc(points)).ToPointer();
			try
			{
				*(float*)((ulong)(nint)P_0 + 16uL) = oneDHitTol;
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Clear();
				return P_0;
			}
			catch
			{
				//try-fault
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*, void>)(&gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_007Bdtor_007D), (void*)((ulong)(nint)P_0 + 8uL));
				throw;
			}
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<IPolygonSink_003CGEL_003A_003APoint_003E*, void>)(&GEL_002EIPolygonSink_003CGEL_003A_003APoint_003E_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002EBegin(HitTestPolygonAccumulator* P_0, Point* p)
	{
		//IL_0015: Expected I, but got I8
		Point2D item = Point2D.MakeExternal(*p);
		gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)((ulong)(nint)P_0 + 8uL)).Add(item);
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002ELineTo(HitTestPolygonAccumulator* P_0, Point* p)
	{
		//IL_0015: Expected I, but got I8
		Point2D item = Point2D.MakeExternal(*p);
		gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)((ulong)(nint)P_0 + 8uL)).Add(item);
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002EEnd(HitTestPolygonAccumulator* P_0, [MarshalAs(UnmanagedType.U1)] bool fClosed)
	{
		//IL_0005: Expected I, but got I8
		HitTestPolygonAccumulator* ptr = (HitTestPolygonAccumulator*)((ulong)(nint)P_0 + 8uL);
		if (gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Count == 2)
		{
			Point2D point2D = gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr)[1];
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Point point2);
			if (GEL_002EDistance(gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr)[0].GetInternal(&point), point2D.GetInternal(&point2)) < 1.0)
			{
				Point2D point2D2 = gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr)[0];
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Clear();
				float x = point2D2.X;
				float num = *(float*)((ulong)(nint)P_0 + 16uL);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D item);
				item.X = (float)((double)x - (double)num);
				float y = point2D2.Y;
				item.Y = (float)((double)y - (double)num);
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Add(item);
				num = *(float*)((ulong)(nint)P_0 + 16uL);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D item2);
				item2.X = (float)((double)num + (double)x);
				item2.Y = (float)((double)y - (double)num);
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Add(item2);
				num = *(float*)((ulong)(nint)P_0 + 16uL);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D item3);
				item3.X = (float)((double)num + (double)x);
				item3.Y = (float)((double)y + (double)num);
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Add(item3);
				num = *(float*)((ulong)(nint)P_0 + 16uL);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Point2D item4);
				item4.X = (float)((double)x - (double)num);
				item4.Y = (float)((double)y + (double)num);
				gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Add(item4);
				return;
			}
		}
		if (fClosed)
		{
			Point2D item5 = gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr)[0];
			gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)ptr).Add(item5);
		}
	}

	internal unsafe static void* Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E__vecDelDtor(HitTestPolygonAccumulator* P_0, uint A_0)
	{
		//IL_0031: Expected I, but got I8
		//IL_000a: Expected I, but got I8
		if ((A_0 & 2) != 0)
		{
			HitTestPolygonAccumulator* ptr = (HitTestPolygonAccumulator*)((ulong)(nint)P_0 - 8uL);
			__ehvec_dtor(P_0, 24uL, *(ulong*)ptr, (delegate*<void*, void>)(delegate*<HitTestPolygonAccumulator*, void>)(&Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E_007Bdtor_007D));
			if ((A_0 & 1) != 0)
			{
				delete_005B_005D(ptr);
			}
			return ptr;
		}
		try
		{
			gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)((ulong)(nint)P_0 + 8uL));
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<IPolygonSink_003CGEL_003A_003APoint_003E*, void>)(&GEL_002EIPolygonSink_003CGEL_003A_003APoint_003E_002E_007Bdtor_007D), P_0);
			throw;
		}
		if ((A_0 & 1) != 0)
		{
			delete(P_0);
		}
		return P_0;
	}

	internal unsafe static void Microsoft_002EOffice_002EGraphics_002EHitTestPolygonAccumulator_002E_007Bdtor_007D(HitTestPolygonAccumulator* P_0)
	{
		//IL_0009: Expected I, but got I8
		try
		{
			gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E*)((ulong)(nint)P_0 + 8uL));
			return;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<IPolygonSink_003CGEL_003A_003APoint_003E*, void>)(&GEL_002EIPolygonSink_003CGEL_003A_003APoint_003E_002E_007Bdtor_007D), P_0);
			throw;
		}
	}

	[SecuritySafeCritical]
	internal unsafe static IList<Point2D> gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_002D_003E(gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E* P_0)
	{
		//IL_0009: Expected I, but got I8
		IntPtr intPtr = new IntPtr((void*)(*(ulong*)P_0));
		return (IList<Point2D>)((GCHandle)intPtr).Target;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E_002E_007Bdtor_007D(gcroot_003CSystem_003A_003ACollections_003A_003AGeneric_003A_003AIList_003CMicrosoft_003A_003AOffice_003A_003AGraphics_003A_003APoint2D_003E_0020_005E_003E* P_0)
	{
		//IL_0009: Expected I, but got I8
		IntPtr intPtr = new IntPtr((void*)(*(ulong*)P_0));
		((GCHandle)intPtr).Free();
		*(long*)P_0 = 0L;
	}

	internal unsafe static void Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E_002E_007Bdtor_007D(TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E* P_0)
	{
		//IL_000c: Expected I, but got I8
		try
		{
			Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002C0_003E_002EDo((byte*)(*(ulong*)P_0), *(uint*)((ulong)(nint)P_0 + 8uL));
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArrayImpl*, void>)(&Ofc_002ECArrayImpl_002E_007Bdtor_007D), P_0);
			throw;
		}
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	internal unsafe static void GEL_002EIPolygonSink_003CGEL_003A_003APoint_003E_002E_007Bdtor_007D(IPolygonSink_003CGEL_003A_003APoint_003E* P_0)
	{
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIViewScale_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIViewScale_003E_002E_003D(TCntPtr_003CGfx_003A_003AIViewScale_003E* P_0, IViewScale* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIViewScale_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIViewScale_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_003D(TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* P_0, IShapeBuilder* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static GEL.Rect* Gfx_002ETConvertibleRectPx_003Cdouble_003E_002E_002E_003FAURect_0040GEL_0040_0040(TConvertibleRectPx_003Cdouble_003E* P_0, GEL.Rect* P_1)
	{
		GEL.Rect* ptr;
		if (Math_002ETRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate((TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E*)P_0))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			*(double*)(&rect) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 8)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 16)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 24)) = 0.0;
			ptr = &rect;
		}
		else
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlock(ref rect2, P_0, 32);
			ptr = &rect2;
		}
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(P_1, ptr, 32);
		return P_1;
	}

	internal unsafe static GEL.Rect* Gfx_002ETConvertibleRectPx_003Cint_003E_002E_002E_003FAURect_0040GEL_0040_0040(TConvertibleRectPx_003Cint_003E* P_0, GEL.Rect* P_1)
	{
		GEL.Rect* ptr;
		if (Math_002ETRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate((TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*)P_0))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect);
			*(double*)(&rect) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 8)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 16)) = 0.0;
			System.Runtime.CompilerServices.Unsafe.As<GEL.Rect, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref rect, 24)) = 0.0;
			ptr = &rect;
		}
		else
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, P_0, 16);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GEL.Rect rect2);
			Math_002ETRect_003Cdouble_003E_002E_007Bctor_007D_003Cint_002C0_003E((TRect_003Cdouble_003E*)(&rect2), (TRect_003Cint_003E*)(&obj));
			ptr = &rect2;
		}
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(P_1, ptr, 32);
		return P_1;
	}

	internal unsafe static void Ofc_002ETArray_003Cint_003E_002E_007Bdtor_007D(TArray_003Cint_003E* P_0)
	{
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	internal unsafe static void Ofc_002ETDestructRange_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002C0_003E_002EDo(byte* pBuffer, uint howMany)
	{
		//IL_0008: Expected I, but got I8
		//IL_0011: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ptr = (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)((long)howMany * 8L + (nint)pBuffer);
		if (pBuffer >= ptr)
		{
			return;
		}
		do
		{
			ptr = (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)((ulong)(nint)ptr - 8uL);
			ulong num = *(ulong*)ptr;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
			}
		}
		while (ptr > pBuffer);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool Math_002ETRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E_002EIsDegenerate(TRect_003CMath_003A_003ATUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E_0020_003E* P_0)
	{
		TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E = *(TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 16uL);
		TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E2 = *(TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E*)P_0;
		int num;
		if ((byte)((*(double*)(&tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E2) > *(double*)(&tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E)) ? 1 : 0) == 0)
		{
			TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E3 = *(TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 24uL);
			TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E4 = *(TUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E*)((ulong)(nint)P_0 + 8uL);
			if ((byte)((*(double*)(&tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E4) > *(double*)(&tUnits_003Cdouble_002CMath_003A_003ADevicePixels_003E3)) ? 1 : 0) == 0)
			{
				num = 0;
				goto IL_004f;
			}
		}
		num = 1;
		goto IL_004f;
		IL_004f:
		return (byte)num != 0;
	}

	internal unsafe static void Ofc_002ETArray_003Cint_003E_002EAdd_003Cint_003E(TArray_003Cint_003E* P_0, int* rVal)
	{
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 4u, rVal))
		{
			int num = *rVal;
			*Ofc_002ECArrayImpl_002ENewTop_003Cint_003E((CArrayImpl*)P_0) = num;
		}
		else
		{
			*Ofc_002ECArrayImpl_002ENewTop_003Cint_003E((CArrayImpl*)P_0) = *rVal;
		}
	}

	internal unsafe static void Ofc_002ETArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E_002EAdd_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020Gfx_003A_003AIShapeBuilder_003E_0020_003E(TArray_003COfc_003A_003ATCntPtr_003CGfx_003A_003AIShapeBuilder_003E_0020_003E* P_0, TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* rVal)
	{
		//IL_007b: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_005c: Expected I8, but got I
		//IL_0059: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 8u, rVal))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CGfx_003A_003AIShapeBuilder_003E tCntPtr_003CGfx_003A_003AIShapeBuilder_003E);
			*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) = *(long*)rVal;
			if (*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)))))((nint)(*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E)));
			}
			try
			{
				TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ptr = Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020Gfx_003A_003AIShapeBuilder_003E_0020_003E((CArrayImpl*)P_0);
				IShapeBuilder* ptr2 = (IShapeBuilder*)(*(ulong*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E));
				*(long*)(&tCntPtr_003CGfx_003A_003AIShapeBuilder_003E) = 0L;
				ulong num = *(ulong*)ptr;
				if (num != 0L)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
				}
				*(long*)ptr = (nint)ptr2;
				return;
			}
			catch
			{
				//try-fault
				___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*, void>)(&Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_007Bdtor_007D), &tCntPtr_003CGfx_003A_003AIShapeBuilder_003E);
				throw;
			}
		}
		Ofc_002ETCntPtr_003CGfx_003A_003AIShapeBuilder_003E_002E_003D(Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020Gfx_003A_003AIShapeBuilder_003E_0020_003E((CArrayImpl*)P_0), (IShapeBuilder*)(*(ulong*)rVal));
	}

	internal unsafe static GEL.Matrix9A* GEL_002EMatrix9A_002ETranslation_003Cint_002Cstruct_0020Math_003A_003ADevicePixels_003E(GEL.Matrix9A* P_0, TUnits_003Cint_002CMath_003A_003ADevicePixels_003E tx, TUnits_003Cint_002CMath_003A_003ADevicePixels_003E ty)
	{
		*(double*)P_0 = 1.0;
		*(double*)((ulong)(nint)P_0 + 8uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 16uL) = 0.0;
		*(double*)((ulong)(nint)P_0 + 24uL) = 1.0;
		*(double*)((ulong)(nint)P_0 + 32uL) = *(int*)(&tx);
		*(double*)((ulong)(nint)P_0 + 40uL) = *(int*)(&ty);
		return P_0;
	}

	internal unsafe static void Gfx_002EITarget_002EFrame_002EFill_003Cstruct_0020ARC_003A_003APixel32_003E(ITarget.Frame* P_0, Pixel32 color)
	{
		//IL_0015: Expected I, but got I8
		//IL_0015: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		long num = *(long*)P_0;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TConvertibleRectPx_003Cint_003E tConvertibleRectPx_003Cint_003E);
		TConvertibleRectPx_003Cint_003E* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TConvertibleRectPx_003Cint_003E*, TConvertibleRectPx_003Cint_003E*>)(*(ulong*)(*(long*)num + 288)))((nint)num, &tConvertibleRectPx_003Cint_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E obj);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref obj, ptr, 16);
		long num2 = *(long*)P_0;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Pixel32, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E*, uint, void>)(*(ulong*)(*(long*)num2 + 400)))((nint)num2, color, &obj, 1u);
	}

	internal unsafe static int* Ofc_002ETPlacementNew_003Cint_003E(void* pv)
	{
		//IL_000c: Expected I4, but got I8
		//IL_0012: Expected I, but got I8
		//IL_000f->IL0011: Incompatible stack types: I vs I8
		long num;
		if (pv != null)
		{
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(pv, 0, 4);
			num = (nint)pv;
		}
		else
		{
			num = 0L;
		}
		return (int*)num;
	}

	internal unsafe static TRect_003Cdouble_003E* Math_002ETRect_003Cdouble_003E_002E_007Bctor_007D_003Cint_002C0_003E(TRect_003Cdouble_003E* P_0, TRect_003Cint_003E* src)
	{
		*(double*)P_0 = *(int*)src;
		*(double*)((ulong)(nint)P_0 + 8uL) = *(int*)((ulong)(nint)src + 4uL);
		*(double*)((ulong)(nint)P_0 + 16uL) = *(int*)((ulong)(nint)src + 8uL);
		*(double*)((ulong)(nint)P_0 + 24uL) = *(int*)((ulong)(nint)src + 12uL);
		return P_0;
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* Ofc_002ECArrayImpl_002ENewTop_003Cclass_0020Ofc_003A_003ATCntPtr_003Cstruct_0020Gfx_003A_003AIShapeBuilder_003E_0020_003E(CArrayImpl* P_0)
	{
		//IL_001e: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			TCntPtr_003CGfx_003A_003AIShapeBuilder_003E* ptr = (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)((long)num * 8L + *(long*)P_0);
			*(long*)ptr = 0L;
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (TCntPtr_003CGfx_003A_003AIShapeBuilder_003E*)Ofc_002ECArrayImpl_002ENewTop(P_0, 8u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040V_003F_0024TCntPtr_0040UIShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040V_003F_0024TCntPtr_0040UIShapeBuilder_0040Gfx_0040_0040_0040Ofc_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal unsafe static int* Ofc_002ECArrayImpl_002ENewTop_003Cint_003E(CArrayImpl* P_0)
	{
		//IL_001e: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			int* ptr = (int*)((long)num * 4L + *(long*)P_0);
			Ofc_002ETPlacementNew_003Cint_003E(ptr);
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (int*)Ofc_002ECArrayImpl_002ENewTop(P_0, 4u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040H_002400_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040H_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal unsafe static GEL.Color* GEL_002EColor_002E_007Bctor_007D(GEL.Color* P_0, uint dwARGB)
	{
		*(float*)P_0 = (float)((double)(int)(byte)dwARGB / 255.0);
		*(float*)((ulong)(nint)P_0 + 4uL) = (float)((double)(int)(byte)((ushort)dwARGB >>> 8) / 255.0);
		*(float*)((ulong)(nint)P_0 + 8uL) = (float)((double)(int)(byte)(dwARGB >> 16) / 255.0);
		*(float*)((ulong)(nint)P_0 + 12uL) = 1f;
		return P_0;
	}

	internal unsafe static Gfx.FigureImageOptions* Gfx_002EFigureImageOptions_002E_007Bctor_007D(Gfx.FigureImageOptions* P_0)
	{
		//IL_0005: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		Gfx.FigureImageOptions* ptr = (Gfx.FigureImageOptions*)((ulong)(nint)P_0 + 8uL);
		Vector* ptr2 = (Vector*)ptr;
		*(double*)ptr2 = 0.0;
		*(double*)((ulong)(nint)ptr2 + 8uL) = 0.0;
		Gfx.FigureImageOptions* ptr3 = (Gfx.FigureImageOptions*)((ulong)(nint)P_0 + 32uL);
		Point* ptr4 = (Point*)ptr3;
		*(double*)ptr4 = 0.0;
		*(double*)((ulong)(nint)ptr4 + 8uL) = 0.0;
		*(long*)((ulong)(nint)P_0 + 64uL) = 0L;
		try
		{
			*(sbyte*)P_0 = 1;
			*(double*)ptr = 1.0;
			*(double*)((ulong)(nint)P_0 + 16uL) = 1.0;
			*(sbyte*)((ulong)(nint)P_0 + 24uL) = 1;
			*(double*)ptr3 = 0.0;
			*(double*)((ulong)(nint)P_0 + 40uL) = 0.0;
			*(sbyte*)((ulong)(nint)P_0 + 48uL) = 4;
			*(double*)((ulong)(nint)P_0 + 56uL) = 1.0;
			*(sbyte*)((ulong)(nint)P_0 + 72uL) = 0;
			*(sbyte*)((ulong)(nint)P_0 + 73uL) = 1;
			return P_0;
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CGEL_003A_003AIEffectCallback_0020const_0020_003E*, void>)(&Ofc_002ETCntPtr_003CGEL_003A_003AIEffectCallback_0020const_0020_003E_002E_007Bdtor_007D), (void*)((ulong)(nint)P_0 + 64uL));
			throw;
		}
	}

	internal unsafe static void Gfx_002EFigureImageOptions_002E_007Bdtor_007D(Gfx.FigureImageOptions* P_0)
	{
		//IL_0016: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		ulong num = *(ulong*)((ulong)(nint)P_0 + 64uL);
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static GEL.PatternInfo* GEL_002EPatternInfo_002E_007Bctor_007D(GEL.PatternInfo* P_0)
	{
		*(float*)((ulong)(nint)P_0 + 4uL) = 0f;
		*(float*)((long)(nint)P_0 + 4L + 4) = 0f;
		*(float*)((long)(nint)P_0 + 4L + 8) = 0f;
		*(float*)((long)(nint)P_0 + 4L + 12) = 0f;
		*(float*)((ulong)(nint)P_0 + 20uL) = 0f;
		*(float*)((long)(nint)P_0 + 20L + 4) = 0f;
		*(float*)((long)(nint)P_0 + 20L + 8) = 0f;
		*(float*)((long)(nint)P_0 + 20L + 12) = 0f;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGEL_003A_003AIEffectCallback_0020const_0020_003E_002E_007Bdtor_007D(TCntPtr_003CGEL_003A_003AIEffectCallback_0020const_0020_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static void Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002E_007Bdtor_007D(TArray_003CGEL_003A_003AGradientStop_003E* P_0)
	{
		Ofc_002ECArrayImpl_002E_007Bdtor_007D((CArrayImpl*)P_0);
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIFigureStyle_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_003D(TCntPtr_003CGfx_003A_003AIFigureStyle_003E* P_0, IFigureStyle* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIFigureStyle_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIFigureStyle_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGfx_003A_003AIColorTransform_003E* Ofc_002ETCntPtr_003CGfx_003A_003AIColorTransform_003E_002E_003D(TCntPtr_003CGfx_003A_003AIColorTransform_003E* P_0, IColorTransform* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETCntPtr_003CGfx_003A_003AIColorTransform_003E_002E_007Bdtor_007D(TCntPtr_003CGfx_003A_003AIColorTransform_003E* P_0)
	{
		//IL_0012: Expected I, but got I8
		//IL_0012: Expected I, but got I8
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
	}

	internal unsafe static TCntPtr_003CGEL_003A_003AIPen_003E* Ofc_002ETCntPtr_003CGEL_003A_003AIPen_003E_002E_003D(TCntPtr_003CGEL_003A_003AIPen_003E* P_0, IPen* pFrom)
	{
		//IL_000c: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_001e: Expected I, but got I8
		//IL_001e: Expected I, but got I8
		if (pFrom != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(ulong*)pFrom)))((nint)pFrom);
		}
		ulong num = *(ulong*)P_0;
		if (num != 0L)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num + 8)))((nint)num);
		}
		*(long*)P_0 = (nint)pFrom;
		return P_0;
	}

	internal unsafe static void Ofc_002ETArray_003Cdouble_003E_002EAdd_003Cfloat_003E(TArray_003Cdouble_003E* P_0, float* rVal)
	{
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 8u, rVal))
		{
			double num = *rVal;
			*Ofc_002ECArrayImpl_002ENewTop_003Cdouble_003E((CArrayImpl*)P_0) = num;
		}
		else
		{
			*Ofc_002ECArrayImpl_002ENewTop_003Cdouble_003E((CArrayImpl*)P_0) = *rVal;
		}
	}

	internal unsafe static void Ofc_002ETArray_003CGEL_003A_003AGradientStop_003E_002EAdd_003Cstruct_0020GEL_003A_003AGradientStop_003E(TArray_003CGEL_003A_003AGradientStop_003E* P_0, GradientStop* rVal)
	{
		if (!((uint)(*(int*)((ulong)(nint)P_0 + 8uL)) < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF)) && Ofc_002ECArrayImpl_002EFIsElementOfThis((CArrayImpl*)P_0, 20u, rVal))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out GradientStop gradientStop);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(ref gradientStop, rVal, 20);
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003AGradientStop_003E((CArrayImpl*)P_0), ref gradientStop, 20);
		}
		else
		{
			// IL cpblk instruction
			System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned(Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003AGradientStop_003E((CArrayImpl*)P_0), rVal, 20);
		}
	}

	internal unsafe static GradientStop* Ofc_002ECArrayImpl_002ENewTop_003Cstruct_0020GEL_003A_003AGradientStop_003E(CArrayImpl* P_0)
	{
		//IL_001f: Expected I, but got I8
		uint num = *(uint*)((ulong)(nint)P_0 + 8uL);
		if (num < (uint)(*(int*)((ulong)(nint)P_0 + 12uL) & 0x7FFFFFFF))
		{
			GradientStop* ptr = (GradientStop*)((long)num * 20L + *(long*)P_0);
			GEL_002EColor_002E_007Bctor_007D((GEL.Color*)ptr, 0u);
			*(float*)((ulong)(nint)ptr + 16uL) = 0f;
			(*(int*)((ulong)(nint)P_0 + 8uL))++;
			return ptr;
		}
		return (GradientStop*)Ofc_002ECArrayImpl_002ENewTop(P_0, 20u, (delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TDefaultConstructRange_0040UGradientStop_0040GEL_0040_0040_00240A_0040_0040Ofc_0040_0040_0024_0024FSAXPEAEK_0040Z, (delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void>)__unep_0040_003FDo_0040_003F_0024TMoveConstructRange_0040UGradientStop_0040GEL_0040_0040_002400_0040Ofc_0040_0040_0024_0024FSAXPEAE0K_0040Z);
	}

	internal static void _003CCrtImplementationDetails_003E_002EThrowNestedModuleLoadException(System.Exception innerException, System.Exception nestedException)
	{
		throw new ModuleLoadExceptionHandlerException("A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n", innerException, nestedException);
	}

	internal static void _003CCrtImplementationDetails_003E_002EThrowModuleLoadException(string errorMessage)
	{
		throw new ModuleLoadException(errorMessage);
	}

	internal static void _003CCrtImplementationDetails_003E_002EThrowModuleLoadException(string errorMessage, System.Exception innerException)
	{
		throw new ModuleLoadException(errorMessage, innerException);
	}

	internal static void _003CCrtImplementationDetails_003E_002ERegisterModuleUninitializer(EventHandler handler)
	{
		ModuleUninitializer._ModuleUninitializer.AddHandler(handler);
	}

	[SecuritySafeCritical]
	internal unsafe static Guid _003CCrtImplementationDetails_003E_002EFromGUID(_GUID* guid)
	{
		return new Guid(*(uint*)guid, *(ushort*)((ulong)(nint)guid + 4uL), *(ushort*)((ulong)(nint)guid + 6uL), *(byte*)((ulong)(nint)guid + 8uL), *(byte*)((ulong)(nint)guid + 9uL), *(byte*)((ulong)(nint)guid + 10uL), *(byte*)((ulong)(nint)guid + 11uL), *(byte*)((ulong)(nint)guid + 12uL), *(byte*)((ulong)(nint)guid + 13uL), *(byte*)((ulong)(nint)guid + 14uL), *(byte*)((ulong)(nint)guid + 15uL));
	}

	[SecurityCritical]
	internal unsafe static int __get_default_appdomain(IUnknown** ppUnk)
	{
		//IL_0003: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0051: Expected I, but got I8
		ICorRuntimeHost* ptr = null;
		int num;
		try
		{
			Guid riid = _003CCrtImplementationDetails_003E_002EFromGUID((_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _GUID_cb2f6722_ab3a_11d2_9c40_00c04fa30a3e));
			ptr = (ICorRuntimeHost*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(_003CCrtImplementationDetails_003E_002EFromGUID((_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _GUID_cb2f6723_ab3a_11d2_9c40_00c04fa30a3e)), riid).ToPointer();
		}
		catch (System.Exception e)
		{
			num = Marshal.GetHRForException(e);
			goto IL_0031;
		}
		goto IL_0035;
		IL_0031:
		if (num >= 0)
		{
			goto IL_0035;
		}
		goto IL_0052;
		IL_0035:
		num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IUnknown**, int>)(*(ulong*)(*(long*)ptr + 104)))((nint)ptr, ppUnk);
		ICorRuntimeHost* intPtr = ptr;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)intPtr + 16)))((nint)intPtr);
		goto IL_0052;
		IL_0052:
		return num;
	}

	internal unsafe static void __release_appdomain(IUnknown* ppUnk)
	{
		//IL_000d: Expected I, but got I8
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ppUnk + 16)))((nint)ppUnk);
	}

	[SecurityCritical]
	internal unsafe static AppDomain _003CCrtImplementationDetails_003E_002EGetDefaultDomain()
	{
		//IL_0003: Expected I, but got I8
		IUnknown* ptr = null;
		int num = __get_default_appdomain(&ptr);
		if (num >= 0)
		{
			try
			{
				IntPtr pUnk = new IntPtr(ptr);
				return (AppDomain)Marshal.GetObjectForIUnknown(pUnk);
			}
			finally
			{
				__release_appdomain(ptr);
			}
		}
		Marshal.ThrowExceptionForHR(num);
		return null;
	}

	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002EDoCallBackInDefaultDomain(delegate* unmanaged[Cdecl, Cdecl]<void*, int> function, void* cookie)
	{
		//IL_005a: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		Guid riid = _003CCrtImplementationDetails_003E_002EFromGUID((_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _GUID_90f1a06c_7712_4762_86b5_7a5eba6bdb02));
		ICLRRuntimeHost* ptr = (ICLRRuntimeHost*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(_003CCrtImplementationDetails_003E_002EFromGUID((_GUID*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _GUID_90f1a06e_7712_4762_86b5_7a5eba6bdb02)), riid).ToPointer();
		try
		{
			AppDomain appDomain = _003CCrtImplementationDetails_003E_002EGetDefaultDomain();
			int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, delegate* unmanaged[Cdecl, Cdecl]<void*, int>, void*, int>)(*(ulong*)(*(long*)ptr + 64)))((nint)ptr, (uint)appDomain.Id, function, cookie);
			if (num < 0)
			{
				Marshal.ThrowExceptionForHR(num);
			}
		}
		finally
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr + 16)))((nint)ptr);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool __scrt_is_safe_for_managed_code()
	{
		return __scrt_native_dllmain_reason > 1;
	}

	[SecuritySafeCritical]
	internal unsafe static int _003CCrtImplementationDetails_003E_002EDefaultDomain_002EDoNothing(void* cookie)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool _003CCrtImplementationDetails_003E_002EDefaultDomain_002EHasPerProcess()
	{
		//IL_0023: Expected I, but got I8
		if (_003FhasPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A == (TriBool)2)
		{
			void** ptr = (void**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_mp_a);
			if (System.Runtime.CompilerServices.Unsafe.IsAddressLessThan(ref __xc_mp_a, ref __xc_mp_z))
			{
				do
				{
					if (*(long*)ptr == 0L)
					{
						ptr = (void**)((ulong)(nint)ptr + 8uL);
						continue;
					}
					_003FhasPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A = (TriBool)(-1);
					return true;
				}
				while (ptr < System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_mp_z));
			}
			_003FhasPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A = (TriBool)0;
			return false;
		}
		return _003FhasPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A == (TriBool)(-1);
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool _003CCrtImplementationDetails_003E_002EDefaultDomain_002EHasNative()
	{
		//IL_0023: Expected I, but got I8
		//IL_0050: Expected I, but got I8
		if (_003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A == (TriBool)2)
		{
			void** ptr = (void**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_a);
			if (System.Runtime.CompilerServices.Unsafe.IsAddressLessThan(ref __xi_a, ref __xi_z))
			{
				do
				{
					if (*(long*)ptr == 0L)
					{
						ptr = (void**)((ulong)(nint)ptr + 8uL);
						continue;
					}
					_003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A = (TriBool)(-1);
					return true;
				}
				while (ptr < System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_z));
			}
			void** ptr2 = (void**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_a);
			if (System.Runtime.CompilerServices.Unsafe.IsAddressLessThan(ref __xc_a, ref __xc_z))
			{
				do
				{
					if (*(long*)ptr2 == 0L)
					{
						ptr2 = (void**)((ulong)(nint)ptr2 + 8uL);
						continue;
					}
					_003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A = (TriBool)(-1);
					return true;
				}
				while (ptr2 < System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_z));
			}
			_003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A = (TriBool)0;
			return false;
		}
		return _003FhasNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00400W4TriBool_00402_0040A == (TriBool)(-1);
	}

	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003CCrtImplementationDetails_003E_002EDefaultDomain_002ENeedsInitialization()
	{
		int num = (((_003CCrtImplementationDetails_003E_002EDefaultDomain_002EHasPerProcess() && !_003FInitializedPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA) || (_003CCrtImplementationDetails_003E_002EDefaultDomain_002EHasNative() && !_003FInitializedNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA && __scrt_current_native_startup_state == (__scrt_native_startup_state)0)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003CCrtImplementationDetails_003E_002EDefaultDomain_002ENeedsUninitialization()
	{
		return _003FEntered_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA;
	}

	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002EDefaultDomain_002EInitialize()
	{
		//IL_000c: Expected I, but got I8
		_003CCrtImplementationDetails_003E_002EDoCallBackInDefaultDomain((delegate* unmanaged[Cdecl, Cdecl]<void*, int>)__unep_0040_003FDoNothing_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z, null);
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA_0040_0040YMXXZ()
	{
		_003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA = 0;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FUninitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA_0040_0040YMXXZ()
	{
		_003FUninitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA = 0;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA_0040_0040YMXXZ()
	{
		_003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA = false;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FInitializedVtables_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A_0040_0040YMXXZ()
	{
		_003FInitializedVtables_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)0;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FInitializedNative_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A_0040_0040YMXXZ()
	{
		_003FInitializedNative_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)0;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FInitializedPerProcess_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A_0040_0040YMXXZ()
	{
		_003FInitializedPerProcess_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)0;
	}

	internal static void _003FA0xa8b5d21a_002E_003F_003F__E_003FInitializedPerAppDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A_0040_0040YMXXZ()
	{
		_003FInitializedPerAppDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)0;
	}

	[DebuggerStepThrough]
	[SecuritySafeCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeVtables(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load during vtable initialization.\n");
		_003FInitializedVtables_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)1;
		_initterm_m((delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_vt_a), (delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_vt_z));
		_003FInitializedVtables_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)2;
	}

	[SecuritySafeCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeDefaultAppDomain(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		_003CCrtImplementationDetails_003E_002EDefaultDomain_002EInitialize();
	}

	[DebuggerStepThrough]
	[SecuritySafeCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeNative(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load during native initialization.\n");
		__security_init_cookie();
		_003FInitializedNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = true;
		if (!__scrt_is_safe_for_managed_code())
		{
			abort();
		}
		if (__scrt_current_native_startup_state == (__scrt_native_startup_state)1)
		{
			abort();
		}
		if (__scrt_current_native_startup_state == (__scrt_native_startup_state)0)
		{
			_003FInitializedNative_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)1;
			__scrt_current_native_startup_state = (__scrt_native_startup_state)1;
			if (_initterm_e((delegate* unmanaged[Cdecl, Cdecl]<int>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_a), (delegate* unmanaged[Cdecl, Cdecl]<int>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xi_z)) != 0)
			{
				_003CCrtImplementationDetails_003E_002EThrowModuleLoadException(gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0));
			}
			_initterm((delegate* unmanaged[Cdecl, Cdecl]<void>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_a), (delegate* unmanaged[Cdecl, Cdecl]<void>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_z));
			__scrt_current_native_startup_state = (__scrt_native_startup_state)2;
			_003FInitializedNativeFromCCTOR_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = true;
			_003FInitializedNative_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)2;
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializePerProcess(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load during process initialization.\n");
		_003FInitializedPerProcess_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)1;
		_initatexit_m();
		_initterm_m((delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_mp_a), (delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_mp_z));
		_003FInitializedPerProcess_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)2;
		_003FInitializedPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = true;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializePerAppDomain(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load during appdomain initialization.\n");
		_003FInitializedPerAppDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)1;
		_initatexit_app_domain();
		_initterm_m((delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_ma_a), (delegate*<void*>*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref __xc_ma_z));
		_003FInitializedPerAppDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2W4Progress_00402_0040A = (Progress)2;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeUninitializer(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load during registration for the unload events.\n");
		_003CCrtImplementationDetails_003E_002ERegisterModuleUninitializer([PrePrepareMethod] [ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)] [SecurityCritical] (object A_0, EventArgs A_1) =>
		{
			if (_003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA != 0 && Interlocked.Exchange(ref _003FUninitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA, 1) == 0)
			{
				bool num = Interlocked.Decrement(ref _003FCount_0040AllDomains_0040_003CCrtImplementationDetails_003E_0040_00402HA) == 0;
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeAppDomain();
				if (num)
				{
					_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeDefaultDomain();
				}
			}
		});
	}

	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002E_Initialize(LanguageSupport* P_0)
	{
		//IL_0049: Expected I8, but got I
		//IL_004a: Expected I, but got I8
		_003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA = AppDomain.CurrentDomain.IsDefaultAppDomain();
		_003FEntered_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = _003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA || _003FEntered_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA;
		void* ptr = _getFiberPtrId();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = (void*)Interlocked.CompareExchange(ref System.Runtime.CompilerServices.Unsafe.As<void*, long>(ref __scrt_native_startup_lock), (nint)ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					Sleep(1000u);
				}
			}
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeVtables(P_0);
			if (_003FIsDefaultDomain_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2_NA)
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeNative(P_0);
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializePerProcess(P_0);
			}
			else
			{
				num3 = (_003CCrtImplementationDetails_003E_002EDefaultDomain_002ENeedsInitialization() ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref System.Runtime.CompilerServices.Unsafe.As<void*, long>(ref __scrt_native_startup_lock), 0L);
			}
		}
		if (num3 != 0)
		{
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeDefaultAppDomain(P_0);
		}
		_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializePerAppDomain(P_0);
		_003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA = 1;
		_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitializeUninitializer(P_0);
	}

	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeAppDomain()
	{
		_app_exit_callback();
	}

	[SecurityCritical]
	internal unsafe static int _003CCrtImplementationDetails_003E_002ELanguageSupport_002E_UninitializeDefaultDomain(void* cookie)
	{
		_exit_callback();
		_003FInitializedPerProcess_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = false;
		if (_003FInitializedNativeFromCCTOR_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA)
		{
			_cexit();
			__scrt_current_native_startup_state = (__scrt_native_startup_state)0;
			_003FInitializedNativeFromCCTOR_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = false;
		}
		_003FInitializedNative_0040DefaultDomain_0040_003CCrtImplementationDetails_003E_0040_00402_NA = false;
		return 0;
	}

	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeDefaultDomain()
	{
		//IL_0029: Expected I, but got I8
		//IL_001a: Expected I, but got I8
		if (_003CCrtImplementationDetails_003E_002EDefaultDomain_002ENeedsUninitialization())
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002E_UninitializeDefaultDomain(null);
			}
			else
			{
				_003CCrtImplementationDetails_003E_002EDoCallBackInDefaultDomain((delegate* unmanaged[Cdecl, Cdecl]<void*, int>)__unep_0040_003F_UninitializeDefaultDomain_0040LanguageSupport_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024FCAJPEAX_0040Z, null);
			}
		}
	}

	[PrePrepareMethod]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EDomainUnload(object A_0, EventArgs A_1)
	{
		if (_003FInitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA != 0 && Interlocked.Exchange(ref _003FUninitialized_0040CurrentDomain_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q2HA, 1) == 0)
		{
			bool num = Interlocked.Decrement(ref _003FCount_0040AllDomains_0040_003CCrtImplementationDetails_003E_0040_00402HA) == 0;
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeAppDomain();
			if (num)
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeDefaultDomain();
			}
		}
	}

	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002ECleanup(LanguageSupport* P_0, System.Exception innerException)
	{
		try
		{
			bool flag = Interlocked.Decrement(ref _003FCount_0040AllDomains_0040_003CCrtImplementationDetails_003E_0040_00402HA) == 0;
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeAppDomain();
			if (flag)
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002EUninitializeDefaultDomain();
			}
		}
		catch (System.Exception nestedException)
		{
			_003CCrtImplementationDetails_003E_002EThrowNestedModuleLoadException(innerException, nestedException);
		}
		catch
		{
			_003CCrtImplementationDetails_003E_002EThrowNestedModuleLoadException(innerException, null);
		}
	}

	[SecurityCritical]
	internal unsafe static LanguageSupport* _003CCrtImplementationDetails_003E_002ELanguageSupport_002E_007Bctor_007D(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0);
		return P_0;
	}

	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002E_007Bdtor_007D(LanguageSupport* P_0)
	{
		gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0);
	}

	[DebuggerStepThrough]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitialize(LanguageSupport* P_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref _003FCount_0040AllDomains_0040_003CCrtImplementationDetails_003E_0040_00402HA);
				flag = true;
			}
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002E_Initialize(P_0);
		}
		catch (System.Exception innerException)
		{
			if (flag)
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002ECleanup(P_0, innerException);
			}
			_003CCrtImplementationDetails_003E_002EThrowModuleLoadException(gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0), innerException);
		}
		catch
		{
			if (flag)
			{
				_003CCrtImplementationDetails_003E_002ELanguageSupport_002ECleanup(P_0, null);
			}
			_003CCrtImplementationDetails_003E_002EThrowModuleLoadException(gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040((gcroot_003CSystem_003A_003AString_0020_005E_003E*)P_0), null);
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	static unsafe _003CModule_003E()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out LanguageSupport languageSupport);
		_003CCrtImplementationDetails_003E_002ELanguageSupport_002E_007Bctor_007D(&languageSupport);
		try
		{
			_003CCrtImplementationDetails_003E_002ELanguageSupport_002EInitialize(&languageSupport);
		}
		catch
		{
			//try-fault
			___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<LanguageSupport*, void>)(&_003CCrtImplementationDetails_003E_002ELanguageSupport_002E_007Bdtor_007D), &languageSupport);
			throw;
		}
		_003CCrtImplementationDetails_003E_002ELanguageSupport_002E_007Bdtor_007D(&languageSupport);
	}

	[SecuritySafeCritical]
	internal unsafe static string gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_002EPE_0024AAVString_0040System_0040_0040(gcroot_003CSystem_003A_003AString_0020_005E_003E* P_0)
	{
		//IL_0009: Expected I, but got I8
		IntPtr intPtr = new IntPtr((void*)(*(ulong*)P_0));
		return (string)((GCHandle)intPtr).Target;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static gcroot_003CSystem_003A_003AString_0020_005E_003E* gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_003D(gcroot_003CSystem_003A_003AString_0020_005E_003E* P_0, string t)
	{
		//IL_0009: Expected I, but got I8
		IntPtr intPtr = new IntPtr((void*)(*(ulong*)P_0));
		GCHandle gCHandle = (GCHandle)intPtr;
		gCHandle.Target = t;
		return P_0;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bdtor_007D(gcroot_003CSystem_003A_003AString_0020_005E_003E* P_0)
	{
		//IL_0009: Expected I, but got I8
		IntPtr intPtr = new IntPtr((void*)(*(ulong*)P_0));
		((GCHandle)intPtr).Free();
		*(long*)P_0 = 0L;
	}

	[DebuggerStepThrough]
	[SecuritySafeCritical]
	internal unsafe static gcroot_003CSystem_003A_003AString_0020_005E_003E* gcroot_003CSystem_003A_003AString_0020_005E_003E_002E_007Bctor_007D(gcroot_003CSystem_003A_003AString_0020_005E_003E* P_0)
	{
		//IL_0015: Expected I8, but got I
		*(long*)P_0 = (nint)((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return P_0;
	}

	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void ___CxxCallUnwindDtor(delegate*<void*, void> pDtor, void* pThis)
	{
		try
		{
			pDtor(pThis);
		}
		catch when (__FrameUnwindFilter((_EXCEPTION_POINTERS*)Marshal.GetExceptionPointers()) != 0)
		{
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _Init_thread_header_m(int* pOnce)
	{
		if (*pOnce < -1)
		{
			return;
		}
		_Init_thread_lock();
		if (*pOnce == 0)
		{
			*pOnce = -1;
		}
		else if (*pOnce == -1)
		{
			do
			{
				_Init_thread_wait(100u);
				if (*pOnce == 0)
				{
					*pOnce = -1;
					_Init_thread_unlock();
					return;
				}
			}
			while (*pOnce == -1);
		}
		_Init_thread_unlock();
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _Init_thread_abort_m(int* pOnce)
	{
		_Init_thread_lock();
		*pOnce = 0;
		_Init_thread_notify();
		_Init_thread_unlock();
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _Init_thread_footer_m(int* pOnce)
	{
		_Init_thread_lock();
		_Init_global_epoch++;
		*pOnce = _Init_global_epoch;
		_Init_thread_notify();
		_Init_thread_unlock();
	}

	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void __ehvec_dtor(void* ptr, ulong size, ulong count, delegate*<void*, void> destructor)
	{
		//IL_0009: Expected I, but got I8
		//IL_0019: Expected I, but got I8
		bool flag = false;
		ptr = (void*)(size * count + (ulong)(nint)ptr);
		try
		{
			while (true)
			{
				ulong num = count;
				count--;
				if (num == 0)
				{
					break;
				}
				ptr = (void*)((ulong)(nint)ptr - size);
				destructor(ptr);
			}
			flag = true;
		}
		finally
		{
			if (!flag)
			{
				__ArrayUnwind(ptr, size, count, destructor);
			}
		}
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static int _003FA0xc20ca846_002EArrayUnwindFilter(_EXCEPTION_POINTERS* pExPtrs)
	{
		if (*(int*)(*(ulong*)pExPtrs) != -529697949)
		{
			return 0;
		}
		terminate();
		return 0;
	}

	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void __ArrayUnwind(void* ptr, ulong size, ulong count, delegate*<void*, void> destructor)
	{
		//IL_000c: Expected I, but got I8
		try
		{
			for (ulong num = 0uL; num != count; num++)
			{
				ptr = (void*)((ulong)(nint)ptr - size);
				destructor(ptr);
			}
		}
		catch when (_003FA0xc20ca846_002EArrayUnwindFilter((_EXCEPTION_POINTERS*)Marshal.GetExceptionPointers()) != 0)
		{
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static ValueType _003CCrtImplementationDetails_003E_002EAtExitLock_002E_handle()
	{
		if (_003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA != null)
		{
			IntPtr value = new IntPtr(_003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Construct(object value)
	{
		//IL_0007: Expected I, but got I8
		_003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA = null;
		_003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Set(value);
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Set(object value)
	{
		ValueType valueType = _003CCrtImplementationDetails_003E_002EAtExitLock_002E_handle();
		if (valueType == null)
		{
			valueType = GCHandle.Alloc(value);
			_003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA = GCHandle.ToIntPtr((GCHandle)valueType).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = value;
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static object _003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Get()
	{
		ValueType valueType = _003CCrtImplementationDetails_003E_002EAtExitLock_002E_handle();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Destruct()
	{
		//IL_001b: Expected I, but got I8
		ValueType valueType = _003CCrtImplementationDetails_003E_002EAtExitLock_002E_handle();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			_003F_lock_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0PEAXEA = null;
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003CCrtImplementationDetails_003E_002EAtExitLock_002EIsInitialized()
	{
		return _003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Get() != null;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002EAtExitLock_002EAddRef()
	{
		if (!_003CCrtImplementationDetails_003E_002EAtExitLock_002EIsInitialized())
		{
			_003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Construct(new object());
			_003F_ref_count_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0HA = 0;
		}
		_003F_ref_count_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0HA++;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002EAtExitLock_002ERemoveRef()
	{
		_003F_ref_count_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0HA += -1;
		if (_003F_ref_count_0040AtExitLock_0040_003CCrtImplementationDetails_003E_0040_0040_0024_0024Q0HA == 0)
		{
			_003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Destruct();
		}
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002EAtExitLock_002EEnter()
	{
		Monitor.Enter(_003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Get());
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _003CCrtImplementationDetails_003E_002EAtExitLock_002EExit()
	{
		Monitor.Exit(_003CCrtImplementationDetails_003E_002EAtExitLock_002E_lock_Get());
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003FA0x9cc85e3d_002E__global_lock()
	{
		bool result = false;
		if (_003CCrtImplementationDetails_003E_002EAtExitLock_002EIsInitialized())
		{
			_003CCrtImplementationDetails_003E_002EAtExitLock_002EEnter();
			result = true;
		}
		return result;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003FA0x9cc85e3d_002E__global_unlock()
	{
		bool result = false;
		if (_003CCrtImplementationDetails_003E_002EAtExitLock_002EIsInitialized())
		{
			_003CCrtImplementationDetails_003E_002EAtExitLock_002EExit();
			result = true;
		}
		return result;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool _003FA0x9cc85e3d_002E__alloc_global_lock()
	{
		_003CCrtImplementationDetails_003E_002EAtExitLock_002EAddRef();
		return _003CCrtImplementationDetails_003E_002EAtExitLock_002EIsInitialized();
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void _003FA0x9cc85e3d_002E__dealloc_global_lock()
	{
		_003CCrtImplementationDetails_003E_002EAtExitLock_002ERemoveRef();
	}

	[SecurityCritical]
	internal unsafe static int _atexit_helper(delegate*<void> func, ulong* __pexit_list_size, delegate*<void>** __ponexitend_e, delegate*<void>** __ponexitbegin_e)
	{
		//IL_0004: Expected I, but got I8
		//IL_00e7: Expected I8, but got I
		//IL_00ec: Expected I, but got I8
		//IL_00f7: Expected I8, but got I
		//IL_00ff: Expected I8, but got I
		//IL_001b: Expected I, but got I8
		//IL_0023: Expected I, but got I8
		//IL_0029: Expected I8, but got I
		//IL_007b: Expected I, but got I8
		delegate*<void> delegate_002A = null;
		if (func == (delegate*<void>)null)
		{
			return -1;
		}
		if (_003FA0x9cc85e3d_002E__global_lock())
		{
			try
			{
				delegate*<void>* ptr = (delegate*<void>*)DecodePointer((void*)(*(ulong*)__ponexitbegin_e));
				delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer((void*)(*(ulong*)__ponexitend_e));
				long num = (nint)((byte*)ptr2 - (nuint)ptr);
				if (*__pexit_list_size - 1 < (ulong)(num >>> 3))
				{
					try
					{
						ulong num2 = *__pexit_list_size * 8;
						ulong num3 = ((num2 < 4096) ? num2 : 4096);
						IntPtr cb = new IntPtr((int)(num2 + num3));
						IntPtr pv = new IntPtr(ptr);
						IntPtr intPtr = Marshal.ReAllocHGlobal(pv, cb);
						ptr2 = (delegate*<void>*)((nint)intPtr.ToPointer() + num);
						ptr = (delegate*<void>*)intPtr.ToPointer();
						ulong num4 = *__pexit_list_size;
						ulong num5 = ((512 < num4) ? 512 : num4);
						*__pexit_list_size = num4 + num5;
					}
					catch (OutOfMemoryException)
					{
						IntPtr cb2 = new IntPtr((int)(*__pexit_list_size * 8 + 12));
						IntPtr pv2 = new IntPtr(ptr);
						IntPtr intPtr2 = Marshal.ReAllocHGlobal(pv2, cb2);
						ptr2 = (delegate*<void>*)((byte*)intPtr2.ToPointer() - (nuint)ptr + (nuint)ptr2);
						ptr = (delegate*<void>*)intPtr2.ToPointer();
						*__pexit_list_size += 4uL;
					}
				}
				*(long*)ptr2 = (nint)func;
				ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 + 8uL);
				delegate_002A = func;
				*(long*)__ponexitbegin_e = (nint)EncodePointer(ptr);
				*(long*)__ponexitend_e = (nint)EncodePointer(ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				_003FA0x9cc85e3d_002E__global_unlock();
			}
			if (delegate_002A != (delegate*<void>)null)
			{
				return 0;
			}
		}
		return -1;
	}

	[SecurityCritical]
	internal unsafe static void _exit_callback()
	{
		//IL_003d: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_005c: Expected I8, but got I
		if (_003FA0x9cc85e3d_002E__exit_list_size == 0L)
		{
			return;
		}
		delegate*<void>* ptr = (delegate*<void>*)DecodePointer(_003FA0x9cc85e3d_002E__onexitbegin_m);
		delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer(_003FA0x9cc85e3d_002E__onexitend_m);
		if ((nint)ptr != -1L && ptr != null && ptr2 != null)
		{
			delegate*<void>* ptr3 = ptr;
			delegate*<void>* ptr4 = ptr2;
			while (true)
			{
				ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 - 8uL);
				if (ptr2 < ptr)
				{
					break;
				}
				if (*(long*)ptr2 != (nint)EncodePointer(null))
				{
					void* intPtr = DecodePointer((void*)(*(ulong*)ptr2));
					*(long*)ptr2 = (nint)EncodePointer(null);
					((delegate*<void>)intPtr)();
					delegate*<void>* ptr5 = (delegate*<void>*)DecodePointer(_003FA0x9cc85e3d_002E__onexitbegin_m);
					delegate*<void>* ptr6 = (delegate*<void>*)DecodePointer(_003FA0x9cc85e3d_002E__onexitend_m);
					if (ptr3 != ptr5 || ptr4 != ptr6)
					{
						ptr3 = ptr5;
						ptr = ptr5;
						ptr4 = ptr6;
						ptr2 = ptr6;
					}
				}
			}
			IntPtr hglobal = new IntPtr(ptr);
			Marshal.FreeHGlobal(hglobal);
		}
		_003FA0x9cc85e3d_002E__dealloc_global_lock();
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int _initatexit_m()
	{
		int result = 0;
		if (_003FA0x9cc85e3d_002E__alloc_global_lock())
		{
			_003FA0x9cc85e3d_002E__onexitbegin_m = (delegate*<void>*)EncodePointer(Marshal.AllocHGlobal(256).ToPointer());
			_003FA0x9cc85e3d_002E__onexitend_m = _003FA0x9cc85e3d_002E__onexitbegin_m;
			_003FA0x9cc85e3d_002E__exit_list_size = 32uL;
			result = 1;
		}
		return result;
	}

	[SecurityCritical]
	internal unsafe static int _atexit_m(delegate*<void> func)
	{
		return _atexit_helper((delegate*<void>)EncodePointer(func), (ulong*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003FA0x9cc85e3d_002E__exit_list_size), (delegate*<void>**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003FA0x9cc85e3d_002E__onexitend_m), (delegate*<void>**)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _003FA0x9cc85e3d_002E__onexitbegin_m));
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int _initatexit_app_domain()
	{
		if (_003FA0x9cc85e3d_002E__alloc_global_lock())
		{
			__onexitbegin_app_domain = (delegate*<void>*)EncodePointer(Marshal.AllocHGlobal(256).ToPointer());
			__onexitend_app_domain = __onexitbegin_app_domain;
			__exit_list_size_app_domain = 32uL;
		}
		return 1;
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	internal unsafe static void _app_exit_callback()
	{
		//IL_003c: Expected I, but got I8
		//IL_0046: Expected I, but got I8
		//IL_004a: Expected I, but got I8
		//IL_004f: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0076: Expected I8, but got I
		if (__exit_list_size_app_domain == 0L)
		{
			return;
		}
		delegate*<void>* ptr = (delegate*<void>*)DecodePointer(__onexitbegin_app_domain);
		delegate*<void>* ptr2 = (delegate*<void>*)DecodePointer(__onexitend_app_domain);
		try
		{
			if ((nint)ptr == -1L || ptr == null || ptr2 == null)
			{
				return;
			}
			delegate*<void> delegate_002A = null;
			delegate*<void>* ptr3 = ptr;
			delegate*<void>* ptr4 = ptr2;
			while (true)
			{
				delegate*<void>* ptr5 = null;
				delegate*<void>* ptr6 = null;
				do
				{
					ptr2 = (delegate*<void>*)((ulong)(nint)ptr2 - 8uL);
				}
				while (ptr2 >= ptr && *(long*)ptr2 == (nint)EncodePointer(null));
				if (ptr2 >= ptr)
				{
					delegate_002A = (delegate*<void>)DecodePointer((void*)(*(ulong*)ptr2));
					*(long*)ptr2 = (nint)EncodePointer(null);
					delegate_002A();
					delegate*<void>* ptr7 = (delegate*<void>*)DecodePointer(__onexitbegin_app_domain);
					delegate*<void>* ptr8 = (delegate*<void>*)DecodePointer(__onexitend_app_domain);
					if (ptr3 != ptr7 || ptr4 != ptr8)
					{
						ptr3 = ptr7;
						ptr = ptr7;
						ptr4 = ptr8;
						ptr2 = ptr8;
					}
					continue;
				}
				break;
			}
		}
		finally
		{
			IntPtr hglobal = new IntPtr(ptr);
			Marshal.FreeHGlobal(hglobal);
			_003FA0x9cc85e3d_002E__dealloc_global_lock();
		}
	}

	[DllImport("KERNEL32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	public unsafe static extern void* DecodePointer(void* _Ptr);

	[DllImport("KERNEL32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	public unsafe static extern void* EncodePointer(void* _Ptr);

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int _initterm_e(delegate* unmanaged[Cdecl, Cdecl]<int>* pfbegin, delegate* unmanaged[Cdecl, Cdecl]<int>* pfend)
	{
		//IL_001c: Expected I, but got I8
		//IL_0015: Expected I, but got I8
		int num = 0;
		if (pfbegin < pfend)
		{
			while (num == 0)
			{
				ulong num2 = *(ulong*)pfbegin;
				if (num2 != 0L)
				{
					num = ((delegate* unmanaged[Cdecl, Cdecl]<int>)num2)();
				}
				pfbegin = (delegate* unmanaged[Cdecl, Cdecl]<int>*)((ulong)(nint)pfbegin + 8uL);
				if (pfbegin >= pfend)
				{
					break;
				}
			}
		}
		return num;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void _initterm(delegate* unmanaged[Cdecl, Cdecl]<void>* pfbegin, delegate* unmanaged[Cdecl, Cdecl]<void>* pfend)
	{
		//IL_0016: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		if (pfbegin >= pfend)
		{
			return;
		}
		do
		{
			ulong num = *(ulong*)pfbegin;
			if (num != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<void>)num)();
			}
			pfbegin = (delegate* unmanaged[Cdecl, Cdecl]<void>*)((ulong)(nint)pfbegin + 8uL);
		}
		while (pfbegin < pfend);
	}

	[DebuggerStepThrough]
	internal static ModuleHandle _003CCrtImplementationDetails_003E_002EThisModule_002EHandle()
	{
		return typeof(ThisModule).Module.ModuleHandle;
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void _initterm_m(delegate*<void*>* pfbegin, delegate*<void*>* pfend)
	{
		//IL_001c: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		if (pfbegin >= pfend)
		{
			return;
		}
		do
		{
			ulong num = *(ulong*)pfbegin;
			if (num != 0L)
			{
				_003CCrtImplementationDetails_003E_002EThisModule_002EResolveMethod_003Cvoid_0020const_0020_002A_0020__clrcall_0028void_0029_003E((delegate*<void*>)num)();
			}
			pfbegin = (delegate*<void*>*)((ulong)(nint)pfbegin + 8uL);
		}
		while (pfbegin < pfend);
	}

	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static delegate*<void*> _003CCrtImplementationDetails_003E_002EThisModule_002EResolveMethod_003Cvoid_0020const_0020_002A_0020__clrcall_0028void_0029_003E(delegate*<void*> methodToken)
	{
		return (delegate*<void*>)_003CCrtImplementationDetails_003E_002EThisModule_002EHandle().ResolveMethodHandle((int)methodToken).GetFunctionPointer().ToPointer();
	}

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float sinf(float P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int __CxxQueryExceptionSize();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void _CxxThrowException(void* P_0, _s__ThrowInfo* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void MsoShipAssertTagProc(uint P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float cosf(float P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int __CxxDetectRethrow(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void __CxxUnregisterExceptionObject(void* P_0, int P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int __CxxExceptionFilter(void* P_0, void* P_1, int P_2, void* P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AILineBender_003E* Gfx_002EILineBender_002ECreate(TCntPtr_003CGfx_003A_003AILineBender_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* Gfx_002EIWarpingEnvelope_002ECreate(TCntPtr_003CGfx_003A_003AIWarpingEnvelope_003E* P_0, GEL.Rect* P_1, IPath* P_2, IPath* P_3, [MarshalAs(UnmanagedType.U1)] bool P_4, [MarshalAs(UnmanagedType.U1)] bool P_5);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIPathingLine_003E* Gfx_002EIPathingLine_002ECreate(TCntPtr_003CGfx_003A_003AIPathingLine_003E* P_0, GEL.Rect* P_1, IPath* P_2, [MarshalAs(UnmanagedType.U1)] bool P_3, double P_4, double P_5, double P_6);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIEffectParams_003E* Gfx_002EIEffectParams_002ECreate(TCntPtr_003CGfx_003A_003AIEffectParams_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern Gfx.SphereCoords* Gfx_002ESphereCoords_002E_007Bctor_007D(Gfx.SphereCoords* P_0, Vector3D* P_1, Vector3D* P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static extern bool Gfx_002ESphereCoords_002EFZero(Gfx.SphereCoords* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002ESphereCoords_002ERotateHorizontal(Gfx.SphereCoords* P_0, float P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002ESphereCoords_002ERotateVertical(Gfx.SphereCoords* P_0, float P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002ESphereCoords_002ERevolve(Gfx.SphereCoords* P_0, float P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002ESphereCoords_002ERotateSphereCoordsAroundZ(Gfx.SphereCoords* P_0, float P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002ESphereCoords_002EOffset(Gfx.SphereCoords* P_0, Gfx.SphereCoords* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float sqrtf(float P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void delete(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float fmodf(float P_0, float P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float atan2f(float P_0, float P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern float asinf(float P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern CArrayImpl* Ofc_002ECArrayImpl_002E_007Bctor_007D(CArrayImpl* P_0, CArrayImpl* P_1, uint P_2, delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void> P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Ofc_002ECArrayImpl_002E_007Bdtor_007D(CArrayImpl* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static extern bool Ofc_002ECArrayImpl_002EFIsElementOfThis(CArrayImpl* P_0, uint P_1, void* P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* Ofc_002ECArrayImpl_002ENewTop(CArrayImpl* P_0, uint P_1, delegate* unmanaged[Cdecl, Cdecl]<byte*, uint, void> P_2, delegate* unmanaged[Cdecl, Cdecl]<byte*, byte*, uint, void> P_3);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int __CxxRegisterExceptionObject(void* P_0, void* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void delete_005B_005D(void* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void __std_exception_destroy(__std_exception_data* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern long _Query_perf_counter();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIImage_003E* GEL_002EIImage_002ECreate(TCntPtr_003CGEL_003A_003AIImage_003E* P_0, void* P_1, uint P_2, uint P_3, int P_4, SurfaceFormat P_5, TVector2_003CMath_003A_003ATUnits_003Cfloat_002CMath_003A_003ATUnitsRatioTag_003CMath_003A_003ADevicePixels_002CMath_003A_003AInches_003E_0020_003E_0020_003E* P_6);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIImage_003E* GEL_002EIImage_002ECreate(TCntPtr_003CGEL_003A_003AIImage_003E* P_0, IStream* P_1, [MarshalAs(UnmanagedType.U1)] bool P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern SurfaceFormat Gfx_002EGELPixelFormatToSurfaceFormat(PixelFormat P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIImage_003E* Gfx_002ECreateImageFromHENHMETAFILE(TCntPtr_003CGEL_003A_003AIImage_003E* P_0, HENHMETAFILE__* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* Gfx_002EIBitmapTarget_002ECreate(TCntPtr_003CGfx_003A_003AIBitmapTarget_003E* P_0, TSize_003CMath_003A_003ATUnits_003Cunsigned_0020int_002CMath_003A_003ADevicePixels_003E_0020_003E* P_1, TConvertibleDPI2_003Cfloat_003E* P_2, ARC.AlphaMode P_3, uint P_4);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int CreateStreamOnHGlobal(void* P_0, int P_1, IStream** P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern ExceptionScope* ARC_002EExceptionScope_002E_007Bctor_007D(ExceptionScope* P_0, IFactory* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void ARC_002EExceptionScope_002E_007Bdtor_007D(ExceptionScope* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void ARC_002EExceptionScope_002ERethrow(ExceptionScope* P_0, ARC.Exception* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void ARC_002EExceptionScope_002ERethrowCachedException(ExceptionScope* P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern long _Query_perf_frequency();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TRect_003Cint_003E* Ofc_002ECRect_002E_002EAEBU_003F_0024TRect_0040H_0040Math_0040_0040(CRect* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern HINSTANCE__* Mso_002ESafeLoadLibrary(char* P_0, void* P_1, uint P_2);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern delegate* unmanaged[Cdecl, Cdecl]<long> GetProcAddress(HINSTANCE__* P_0, sbyte* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Gfx_002EInit(Config* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void Gfx_002EFini();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TPtr_003CARC_003A_003AIDomain3D_003E* ARC_002ECreateDomain3D(TPtr_003CARC_003A_003AIDomain3D_003E* P_0, Domain3DType P_1, [MarshalAs(UnmanagedType.U1)] bool P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TPtr_003CARC_003A_003AIDomain2D_003E* ARC_002ECreateDomain2D(TPtr_003CARC_003A_003AIDomain2D_003E* P_0, Domain2DType P_1, [MarshalAs(UnmanagedType.U1)] bool P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TPtr_003CARC_003A_003AIFactory_003E* ARC_002ECreateFactory(TPtr_003CARC_003A_003AIFactory_003E* P_0, IDomain2D* P_1, IDomain3D* P_2, StaticConfig* P_3, IHost* P_4, char* P_5);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void CrashWithRecovery(uint P_0, CrashContext* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIPath_003E* GEL_002EIPath_002ECreate(TCntPtr_003CGEL_003A_003AIPath_003E* P_0, TRect_003Cdouble_003E* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIPath_003E* GEL_002EIPath_002ECreate(TCntPtr_003CGEL_003A_003AIPath_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIFigure_003E* GEL_002EIFigure_002ECreate(TCntPtr_003CGEL_003A_003AIFigure_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AITypeface_003E* GEL_002EITypeface_002ERetrieve(TCntPtr_003CGEL_003A_003AITypeface_003E* P_0, char* P_1, byte P_2, byte P_3, tagPANOSE* P_4);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AITextPrimitive_003E* Gfx_002EITextPrimitive_002ECreate(TCntPtr_003CGfx_003A_003AITextPrimitive_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E* Gfx_002EIMultiFigurePrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIMultiFigurePrimitive_003E* P_0, [MarshalAs(UnmanagedType.U1)] bool P_1, [MarshalAs(UnmanagedType.U1)] bool P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E* Gfx_002EIGlyphsPrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIGlyphsPrimitive_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* Gfx_002EIPathPrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* P_0, IPath* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* Gfx_002EIPathPrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIPathPrimitive_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* Gfx_002EIImagePrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* P_0, IImage* P_1, GEL.Rect* P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* Gfx_002EIImagePrimitive_002ECreate(TCntPtr_003CGfx_003A_003AIImagePrimitive_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static extern bool Ofc_002ECObject_002EFIsKindOf(CObject* P_0, TypeInfo* P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void DebugBreak();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int GetTextExtentPoint32W(HDC__* P_0, char* P_1, int P_2, tagSIZE* P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void ThrowOOM();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* Mso_002EMemory_002EReallocate(void** P_0, ulong P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void Mso_002EMemory_002EFree(void* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* Mso_002EMemory_002EAllocateEx(ulong P_0, uint P_1);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int ExtTextOutW(HDC__* P_0, int P_1, int P_2, uint P_3, tagRECT* P_4, char* P_5, uint P_6, int* P_7);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static extern bool Gfx_002EDrawShapeBuilderToHDC(IShapeBuilder* P_0, HDC__* P_1, TRect_003CMath_003A_003ATUnits_003Cint_002CMath_003A_003ADevicePixels_003E_0020_003E* P_2, GEL.Matrix9A* P_3, [MarshalAs(UnmanagedType.U1)] bool P_4);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* Gfx_002EIFigureShapeBuilder_002ECreate(TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* P_0, IPath* P_1, IFigureStyle* P_2, IEffectParams* P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* Gfx_002EIFigureShapeBuilder_002ECreate(TCntPtr_003CGfx_003A_003AIFigureShapeBuilder_003E* P_0, IFigurePrimitive* P_1, IFigureStyle* P_2, IEffectParams* P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIViewScale_003E* Gfx_002EIViewScale_002ECreate(TCntPtr_003CGfx_003A_003AIViewScale_003E* P_0, float P_1, TScaling2_003Cdouble_003E* P_2, TConvertibleDPI2_003Cfloat_003E* P_3);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E* Gfx_002EIGroupShapeBuilder_002ECreate(TCntPtr_003CGfx_003A_003AIGroupShapeBuilder_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGEL_003A_003AIPen_003E* GEL_002EIPen_002ECreate(TCntPtr_003CGEL_003A_003AIPen_003E* P_0, double P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern Gfx.CameraParams* Gfx_002ECameraParams_002E_007Bctor_007D(Gfx.CameraParams* P_0, Gfx.CameraType P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern Gfx.CameraType Gfx_002ECameraParams_002EGetEquivalentCameraPreset(Gfx.CameraParams* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIFigureStyle_003E* Gfx_002EIFigureStyle_002ECreate(TCntPtr_003CGfx_003A_003AIFigureStyle_003E* P_0, float P_1, GEL.Color* P_2);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIFigureStyle_003E* Gfx_002EIFigureStyle_002ECreate(TCntPtr_003CGfx_003A_003AIFigureStyle_003E* P_0, GEL.Color* P_1);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIFigureStyle_003E* Gfx_002EIFigureStyle_002ECreate(TCntPtr_003CGfx_003A_003AIFigureStyle_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern Gfx.FigureMaterial* Gfx_002EFigureMaterial_002E_007Bctor_007D(Gfx.FigureMaterial* P_0, Gfx.MaterialPreset P_1, GEL.Color* P_2, GEL.Color* P_3, [MarshalAs(UnmanagedType.U1)] bool P_4);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern TCntPtr_003CGfx_003A_003AIColorTransform_003E* Gfx_002EIColorTransform_002ECreate(TCntPtr_003CGfx_003A_003AIColorTransform_003E* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern void* _getFiberPtrId();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void _cexit();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void Sleep(uint P_0);

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void abort();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void __security_init_cookie();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int __FrameUnwindFilter(_EXCEPTION_POINTERS* P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static extern bool _Init_thread_wait(uint P_0);

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void _Init_thread_notify();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void _Init_thread_unlock();

	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void _Init_thread_lock();

	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged, MethodCodeType = MethodCodeType.Native)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void terminate();
}
