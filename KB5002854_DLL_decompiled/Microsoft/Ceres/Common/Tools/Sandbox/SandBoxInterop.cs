using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using Microsoft.Ceres.Common.Tools.Sandbox.Log;
using Microsoft.Win32.SafeHandles;
using Mso;
using SandBox;
using msclr;
using msclr.interop;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public sealed class SandBoxInterop
{
	private ILog _sandBoxLog;

	private static SandBoxInterop _sandBox = new SandBoxInterop();

	private static object lockObject = new object();

	public ILog Log => _sandBoxLog;

	public static SandBoxInterop Instance => _sandBox;

	public void Initialize(ILog sandBoxLog)
	{
		_sandBoxLog = sandBoxLog;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool CheckPrivilege(char* privilege)
	{
		//Discarded unreachable code: IL_00f2
		//IL_000a: Expected I, but got I8
		//IL_0017: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_0064: Expected I8, but got I
		//IL_0050: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _LUID lUID);
		if (global::_003CModule_003E.LookupPrivilegeValueW(null, privilege, &lUID) == 0)
		{
			throw new Win32Exception();
		}
		uint num = 0u;
		void* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TArrayHolder_003C_TOKEN_PRIVILEGES_003E tArrayHolder_003C_TOKEN_PRIVILEGES_003E);
		*(long*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E) = 0L;
		try
		{
			try
			{
				if (global::_003CModule_003E.OpenProcessToken(global::_003CModule_003E.GetCurrentProcess(), 8u, &ptr) == 0)
				{
					throw new Win32Exception();
				}
				global::_003CModule_003E.GetTokenInformation(ptr, (_TOKEN_INFORMATION_CLASS)3, null, num, &num);
				byte* ptr2 = (byte*)global::_003CModule_003E.new_005B_005D(num);
				if (*(long*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E) != 0L)
				{
					_TOKEN_PRIVILEGES* ptr3 = (_TOKEN_PRIVILEGES*)(*(ulong*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E));
					*(long*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E) = 0L;
					_TOKEN_PRIVILEGES* ptr4 = ptr3;
					global::_003CModule_003E.delete_005B_005D(ptr3);
				}
				*(long*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E) = (nint)ptr2;
				if (ptr2 == null)
				{
					throw new OutOfMemoryException();
				}
				_TOKEN_PRIVILEGES* ptr5 = (_TOKEN_PRIVILEGES*)ptr2;
				if (global::_003CModule_003E.GetTokenInformation(ptr, (_TOKEN_INFORMATION_CLASS)3, ptr2, num, &num) == 0)
				{
					throw new Win32Exception();
				}
			}
			finally
			{
				if (ptr != null)
				{
					global::_003CModule_003E.CloseHandle(ptr);
				}
			}
			uint num2 = 0u;
			uint num3 = *(uint*)(*(ulong*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E));
			if (0 < num3)
			{
				while (true)
				{
					long num4 = (long)num2 * 12L + *(long*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E);
					if (*(int*)(num4 + 4) == *(int*)(&lUID) && *(int*)(num4 + 8) == System.Runtime.CompilerServices.Unsafe.As<_LUID, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref lUID, 4)))
					{
						break;
					}
					num2++;
					if (num2 < num3)
					{
						continue;
					}
					goto end_IL_001c;
				}
				goto IL_00e0;
			}
			end_IL_001c:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArrayHolder_003C_TOKEN_PRIVILEGES_003E*, void>)(&global::_003CModule_003E.Mso_002ETArrayHolder_003C_TOKEN_PRIVILEGES_003E_002E_007Bdtor_007D), &tArrayHolder_003C_TOKEN_PRIVILEGES_003E);
			throw;
		}
		global::_003CModule_003E.Mso_002ETHolder_003C_TOKEN_PRIVILEGES_0020_002A_002CMso_003A_003ATArrayHelper_003C_TOKEN_PRIVILEGES_0020_002A_003E_0020_003E_002E_007Bdtor_007D((THolder_003C_TOKEN_PRIVILEGES_0020_002A_002CMso_003A_003ATArrayHelper_003C_TOKEN_PRIVILEGES_0020_002A_003E_0020_003E*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E));
		return false;
		IL_00e0:
		global::_003CModule_003E.Mso_002ETHolder_003C_TOKEN_PRIVILEGES_0020_002A_002CMso_003A_003ATArrayHelper_003C_TOKEN_PRIVILEGES_0020_002A_003E_0020_003E_002E_007Bdtor_007D((THolder_003C_TOKEN_PRIVILEGES_0020_002A_002CMso_003A_003ATArrayHelper_003C_TOKEN_PRIVILEGES_0020_002A_003E_0020_003E*)(&tArrayHolder_003C_TOKEN_PRIVILEGES_003E));
		return true;
	}

	public unsafe void StartProcess(SandBoxedProcessArguments sbpArgs, [MarshalAs(UnmanagedType.U1)] bool fSuspended, ProcessInformation* psandBoxProcessInfo)
	{
		//IL_0164: Expected I, but got I8
		//IL_02b9: Expected I8, but got I
		//IL_02c1: Expected I8, but got I
		//IL_02c9: Expected I8, but got I
		//IL_0324: Expected I8, but got I
		//IL_0331: Expected I8, but got I
		//IL_020b: Expected I, but got I8
		//IL_022a: Expected I8, but got I
		//IL_0215: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		//IL_01f6: Expected I, but got I8
		//IL_01ff: Expected I, but got I8
		//IL_027b: Expected I, but got I8
		marshal_context marshal_context = null;
		@lock obj = null;
		string text = null;
		string text2 = null;
		if (_sandBoxLog == null)
		{
			throw new InvalidOperationException("sandboxLog must be set");
		}
		if (sbpArgs == null)
		{
			throw new ArgumentNullException("sbpArgs");
		}
		if (sbpArgs.UserName == null)
		{
			throw new ArgumentNullException("userName is null. Call GetUserAndDomain() to get user name");
		}
		if (sbpArgs.Domain == null)
		{
			throw new ArgumentNullException("domain is null. Call GetUserAndDomain() to get domain");
		}
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		marshal_context marshal_context2 = new marshal_context();
		try
		{
			marshal_context = marshal_context2;
			@lock obj2 = new @lock(lockObject);
			try
			{
				obj = obj2;
				try
				{
					fixed (char* wzExe = &global::_003CModule_003E.PtrToStringChars(sbpArgs.ExeName))
					{
						fixed (char* wzExeArgs = &global::_003CModule_003E.PtrToStringChars(sbpArgs.ExeCommandLine))
						{
							fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(sbpArgs.UserName))
							{
								fixed (char* ptr2 = &global::_003CModule_003E.PtrToStringChars(sbpArgs.Domain))
								{
									fixed (char* ptr3 = &global::_003CModule_003E.PtrToStringChars(sbpArgs.TempFolderPath))
									{
										if (sbpArgs.EnabledUserSid != null)
										{
											byte[] array = new byte[sbpArgs.EnabledUserSid.BinaryLength];
											sbpArgs.EnabledUserSid.GetBinaryForm(array, 0);
											IntPtr intPtr4 = Marshal.AllocHGlobal(array.Length);
											intPtr2 = intPtr4;
											Marshal.Copy(array, 0, intPtr4, array.Length);
										}
										if (sbpArgs.UniqueSidToAllow != null)
										{
											byte[] array2 = new byte[sbpArgs.UniqueSidToAllow.BinaryLength];
											sbpArgs.UniqueSidToAllow.GetBinaryForm(array2, 0);
											IntPtr intPtr5 = Marshal.AllocHGlobal(array2.Length);
											intPtr3 = intPtr5;
											Marshal.Copy(array2, 0, intPtr5, array2.Length);
										}
										char* ptr4 = null;
										if (sbpArgs.Password != null)
										{
											intPtr = Marshal.SecureStringToGlobalAllocUnicode(sbpArgs.Password);
											ptr4 = (char*)intPtr.ToPointer();
										}
										System.Runtime.CompilerServices.Unsafe.SkipInit(out TArrayHolder_003CSandBox_003A_003AEnvNamePair_003E tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E);
										*(long*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E) = 0L;
										try
										{
											uint num = 0u;
											if (null != sbpArgs.EnvironmentArgs && (nint)sbpArgs.EnvironmentArgs.LongLength > 0)
											{
												num = (uint)sbpArgs.EnvironmentArgs.Length;
												ulong num2 = num;
												ulong num3 = num2;
												EnvNamePair* ptr5 = (EnvNamePair*)global::_003CModule_003E.new_005B_005D((num2 > 384307168202282325L) ? ulong.MaxValue : (num2 * 48));
												EnvNamePair* ptr7;
												if (ptr5 != null)
												{
													ulong num4 = num2;
													void* ptr6 = ptr5;
													while (true)
													{
														ulong num5 = num4;
														num4--;
														if (num5 == 0)
														{
															break;
														}
														global::_003CModule_003E.SandBox_002EEnvNamePair_002E_007Bctor_007D((EnvNamePair*)ptr6, null, null);
														ptr6 = (void*)((ulong)(nint)ptr6 + 48uL);
													}
													ptr7 = ptr5;
												}
												else
												{
													ptr7 = null;
												}
												if (*(long*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E) != 0L)
												{
													EnvNamePair* ptr8 = (EnvNamePair*)(*(ulong*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E));
													*(long*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E) = 0L;
													EnvNamePair* ptr9 = ptr8;
													global::_003CModule_003E.delete_005B_005D(ptr8);
												}
												*(long*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E) = (nint)ptr7;
												if (ptr7 == null)
												{
													throw new OutOfMemoryException();
												}
												System.Runtime.CompilerServices.Unsafe.SkipInit(out EnvNamePair envNamePair);
												for (uint num6 = 0u; num6 < num; num6++)
												{
													text = sbpArgs.EnvironmentArgs[num6].Name;
													char* ptr10 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
													text2 = sbpArgs.EnvironmentArgs[num6].Value;
													char* ptr11 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, marshal_context._clean_up_list);
													EnvNamePair* ptr12 = (EnvNamePair*)(*(ulong*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E));
													EnvNamePair* ptr13 = global::_003CModule_003E.SandBox_002EEnvNamePair_002E_007Bctor_007D(&envNamePair, ptr10, ptr11);
													// IL cpblk instruction
													System.Runtime.CompilerServices.Unsafe.CopyBlock((long)num6 * 48L + (nint)ptr12, ptr13, 48);
												}
											}
											System.Runtime.CompilerServices.Unsafe.SkipInit(out CreateProcessArgs createProcessArgs);
											global::_003CModule_003E.SandBox_002ECreateProcessArgs_002E_007Bctor_007D(&createProcessArgs, wzExe, wzExeArgs);
											char* ptr14 = ptr2;
											char* ptr15 = ptr;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 72)) = (nint)ptr15;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 80)) = (nint)ptr4;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 88)) = (nint)ptr14;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 40)) = *(long*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E);
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 48)) = num;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 57)) = sbpArgs.AllowIIS;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 52)) = fSuspended;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 53)) = 1;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 54)) = 1;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 60)) = 2;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 64)) = sbpArgs.MaxChildProcesses + 1;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 16)) = (nint)ptr3;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 24)) = (nint)(void*)intPtr2;
											System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 32)) = (nint)(void*)intPtr3;
											if (System.Runtime.CompilerServices.Unsafe.As<CreateProcessArgs, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref createProcessArgs, 54)) && !Environment.UserInteractive)
											{
												if (!CheckPrivilege((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DM_0040DFENMBKN_0040_003F_0024AAS_003F_0024AAe_003F_0024AAA_003F_0024AAs_003F_0024AAs_003F_0024AAi_003F_0024AAg_003F_0024AAn_003F_0024AAP_003F_0024AAr_003F_0024AAi_003F_0024AAm_003F_0024AAa_003F_0024AAr_003F_0024AAy_003F_0024AAT_003F_0024AAo_003F_0024AAk_003F_0024AAe_003F_0024AAn_003F_0024AAP_003F_0024AAr_003F_0024AAi_003F_0024AAv_003F_0024AAi_003F_0024AAl_003F_0024AAe_003F_0024AAg_003F_0024AAe_003F_0024AA_003F_0024AA_0040)))
												{
													throw new Win32Exception(1, "Process needs SeAssignPrimaryTokenPrivilege. Cannot continue.");
												}
												if (!CheckPrivilege((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DC_0040OJMEBNEI_0040_003F_0024AAS_003F_0024AAe_003F_0024AAI_003F_0024AAn_003F_0024AAc_003F_0024AAr_003F_0024AAe_003F_0024AAa_003F_0024AAs_003F_0024AAe_003F_0024AAQ_003F_0024AAu_003F_0024AAo_003F_0024AAt_003F_0024AAa_003F_0024AAP_003F_0024AAr_003F_0024AAi_003F_0024AAv_003F_0024AAi_003F_0024AAl_003F_0024AAe_003F_0024AAg_003F_0024AAe_003F_0024AA_003F_0024AA_0040)))
												{
													throw new Win32Exception(1, "Process needs SeIncreaseQuotaPrivilege. Cannot continue.");
												}
											}
											if (!global::_003CModule_003E.CreateSandBoxedProcess(&createProcessArgs, psandBoxProcessInfo))
											{
												throw new Win32Exception();
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TArrayHolder_003CSandBox_003A_003AEnvNamePair_003E*, void>)(&global::_003CModule_003E.Mso_002ETArrayHolder_003CSandBox_003A_003AEnvNamePair_003E_002E_007Bdtor_007D), &tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E);
											throw;
										}
										global::_003CModule_003E.Mso_002ETHolder_003CSandBox_003A_003AEnvNamePair_0020_002A_002CMso_003A_003ATArrayHelper_003CSandBox_003A_003AEnvNamePair_0020_002A_003E_0020_003E_002E_007Bdtor_007D((THolder_003CSandBox_003A_003AEnvNamePair_0020_002A_002CMso_003A_003ATArrayHelper_003CSandBox_003A_003AEnvNamePair_0020_002A_003E_0020_003E*)(&tArrayHolder_003CSandBox_003A_003AEnvNamePair_003E));
									}
								}
							}
						}
					}
				}
				finally
				{
					if (IntPtr.Zero != intPtr)
					{
						Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
					}
					if (IntPtr.Zero != intPtr2)
					{
						Marshal.FreeHGlobal(intPtr2);
					}
					if (IntPtr.Zero != intPtr3)
					{
						Marshal.FreeHGlobal(intPtr3);
					}
				}
			}
			catch
			{
				//try-fault
				((IDisposable)obj).Dispose();
				throw;
			}
			((IDisposable)obj).Dispose();
		}
		catch
		{
			//try-fault
			((IDisposable)marshal_context).Dispose();
			throw;
		}
		((IDisposable)marshal_context).Dispose();
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				((IDisposable)obj).Dispose();
				throw;
			}
		}
		catch
		{
			//try-fault
			((IDisposable)marshal_context).Dispose();
			throw;
		}
	}

	public unsafe void AssociateJobWithCompletionPort(ProcessInformation* pspi, SafeWaitHandle completionPort, IntPtr completionKey)
	{
		//IL_001a: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		if (pspi == null)
		{
			throw new ArgumentNullException("pspi");
		}
		void* ptr = (void*)(long)completionPort.DangerousGetHandle();
		void* ptr2 = (void*)(long)completionKey;
		if (!global::_003CModule_003E.SandBox_002EProcessInformation_002ESetJobCompletionPort(pspi, ptr, ptr2))
		{
			throw new Win32Exception(1, "Failed to SetJobCompletionPort()");
		}
	}

	public unsafe void SetJobWideRestrictions(ProcessInformation* pspi, JobRestrictions jobRestrictions)
	{
		//IL_0048: Expected I4, but got I8
		//IL_0058: Expected I, but got I8
		//IL_00cb: Expected I, but got I8
		if (pspi == null)
		{
			throw new ArgumentNullException("pspi");
		}
		if (*(long*)((ulong)(nint)pspi + 568uL) == 0L)
		{
			throw new ArgumentNullException("pspi->pJobObject");
		}
		if (jobRestrictions == null)
		{
			throw new ArgumentNullException("jobRestrictions");
		}
		if (jobRestrictions.IsAnyLimitSet())
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ExtendedLimitInformation extendedLimitInformation);
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(ref extendedLimitInformation, 0, 144);
			if (!global::_003CModule_003E.SandBox_002EJobObject_002EGetExtendedLimitInfo((JobObject*)(*(ulong*)((ulong)(nint)pspi + 568uL)), &extendedLimitInformation))
			{
				throw new Win32Exception(1, "Failed to GetExtendedLimitInfo in SetJobWideRestrictions()");
			}
			if (jobRestrictions.IsMemoryLimitSet())
			{
				UIntPtr memoryLimitInBytes = jobRestrictions.MemoryLimitInBytes;
				System.Runtime.CompilerServices.Unsafe.As<ExtendedLimitInformation, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref extendedLimitInformation, 120)) = (ulong)memoryLimitInBytes;
				System.Runtime.CompilerServices.Unsafe.As<ExtendedLimitInformation, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref extendedLimitInformation, 16)) |= 512;
			}
			if (jobRestrictions.IsUserTimeLimitSet())
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER timeLimit);
				*(ulong*)(&timeLimit) = jobRestrictions.UserTimeLimitInMilliSeconds * 10000;
				global::_003CModule_003E.SandBox_002EExtendedLimitInformation_002ESetPerJobUserTimeLimit(&extendedLimitInformation, timeLimit);
			}
			if ((byte)((global::_003CModule_003E.SetInformationJobObject((void*)(*(ulong*)(*(ulong*)((ulong)(nint)pspi + 568uL))), (_JOBOBJECTINFOCLASS)9, &extendedLimitInformation, 144u) != 0) ? 1 : 0) == 0)
			{
				throw new Win32Exception(1, "Failed to SetJobWideRestrictions()");
			}
		}
	}

	public unsafe static void GetUserAndDomain(ref string user, ref string domain)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0BAB_0040_W _0024ArrayType_0024_0024_0024BY0BAB_0040_W);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0IB_0040_W _0024ArrayType_0024_0024_0024BY0IB_0040_W);
		if (!global::_003CModule_003E.GetUserAndDomainNative((char*)(&_0024ArrayType_0024_0024_0024BY0BAB_0040_W), 257u, (char*)(&_0024ArrayType_0024_0024_0024BY0IB_0040_W), 129u))
		{
			throw new Win32Exception();
		}
		user = new string((char*)(&_0024ArrayType_0024_0024_0024BY0BAB_0040_W));
		domain = new string((char*)(&_0024ArrayType_0024_0024_0024BY0IB_0040_W));
	}
}
