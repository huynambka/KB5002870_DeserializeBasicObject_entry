using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Security.SandboxLogging;
using Mso;
using Mso.Security;
using msclr.interop;

namespace Microsoft.SharePoint.Security;

public sealed class Sandbox : IDisposable
{
	private static ILog s_log;

	private unsafe ISandbox* m_pSandbox;

	private Process m_runningProcess;

	public unsafe SecurityIdentifier SandboxSid
	{
		get
		{
			//IL_0012: Expected I, but got I8
			ISandbox* pSandbox = m_pSandbox;
			return GetManagedSid(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, TStackSid_003C14_003E*>)(*(ulong*)(*(long*)pSandbox + 32)))((nint)pSandbox));
		}
	}

	public unsafe string TempFolder
	{
		get
		{
			//IL_0012: Expected I, but got I8
			ISandbox* pSandbox = m_pSandbox;
			return new string(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*>)(*(ulong*)(*(long*)pSandbox + 16)))((nint)pSandbox));
		}
	}

	public Process RunningProcess => m_runningProcess;

	public static ILog Log
	{
		get
		{
			return s_log;
		}
		set
		{
			s_log = value;
		}
	}

	private static string GetSandboxHash(string sandboxName)
	{
		if (string.IsNullOrEmpty(sandboxName))
		{
			return null;
		}
		SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		byte[] bytes = Encoding.UTF8.GetBytes(sandboxName);
		string text = Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
		text = "abcd_" + text.ToLowerInvariant().Substring(0, 13);
		char[] array = text.ToCharArray();
		int num = 0;
		if (0 < text.Length)
		{
			do
			{
				char c = array[num];
				if (c == 'e' || c == 'i' || c == 'o' || c == 'u' || c == 'l' || c == '+' || c == '/' || c == '=')
				{
					array[num] = 'x';
				}
				num++;
			}
			while (num < text.Length);
		}
		return new string(array);
	}

	public unsafe Sandbox(SandboxConfig config)
	{
		//IL_0052: Expected I4, but got I8
		//IL_0112: Expected I8, but got I
		//IL_0127: Expected I8, but got I
		//IL_014f: Expected I8, but got I
		//IL_016e: Expected I, but got I8
		//IL_01a4: Expected I, but got I8
		//IL_01a4: Expected I, but got I8
		//IL_009b->IL009d: Incompatible stack types: I8 vs Ref
		marshal_context marshal_context = null;
		string text = null;
		base._002Ector();
		LoggerRegistration.IncUsage();
		if (s_log == null)
		{
			throw new InvalidOperationException("Sandbox::Log must be set");
		}
		if (config == null)
		{
			throw new ArgumentNullException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
		*(long*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E) = 0L;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E);
		try
		{
			GetNativeCapabilityList(config.CapabilityList, &memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TStackSid_003C14_003E tStackSid_003C14_003E);
			GetNativeSid(config.EnabledUserSid, &tStackSid_003C14_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out Mso.Security.SandboxConfig sandboxConfig);
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(ref sandboxConfig, 0, 80);
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 24)) = 1;
			if (config.CapabilityList != null)
			{
				*(long*)(&sandboxConfig) = *(long*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 8)) = config.CapabilityList.Length;
			}
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, WellKnownCapability>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 12)) = config.WellKnownCapabilities;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 16)) = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref config.EnabledUserSid != null ? ref *(_003F*)(&tStackSid_003C14_003E) : ref *(_003F*)System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 16)));
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 64)) = 1;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 65)) = 1;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 67)) = 1;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 68)) = 1;
			int num = ((!config.EnableAppContainer) ? 1 : 0);
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, byte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 69)) = (byte)num;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, bool>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 70)) = config.AppContainerUsesCreateProcess;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 48)) = config.MemoryLimitInBytes;
			System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 56)) = config.TimeLimitInMsec;
			if (config.CompletionPort != null)
			{
				IntPtr intPtr = config.CompletionPort.DangerousGetHandle();
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 32)) = (nint)(void*)intPtr;
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 40)) = (nint)config.CompletionKey.ToPointer();
			}
			marshal_context marshal_context2 = new marshal_context();
			try
			{
				marshal_context = marshal_context2;
				text = GetSandboxHash(config.SandboxName);
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxConfig, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxConfig, 72)) = (nint)marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
				*(long*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E) = 0L;
				try
				{
					if (!global::_003CModule_003E.Mso_002ESecurity_002ECreateSandbox(&sandboxConfig, &tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E))
					{
						throw new InvalidOperationException("Failed to create sandbox");
					}
					ISandbox* pSandbox = (ISandbox*)(*(ulong*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E));
					*(long*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E) = 0L;
					m_pSandbox = pSandbox;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E);
					throw;
				}
				if (*(long*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E) != 0L)
				{
					long num2 = *(long*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E);
					*(long*)(&tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E) = 0L;
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)num2 + 8)))((nint)num2);
				}
			}
			catch
			{
				//try-fault
				((IDisposable)marshal_context).Dispose();
				throw;
			}
			((IDisposable)marshal_context).Dispose();
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
			throw;
		}
		global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E_002EEmptySafe((THolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E));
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003ASecurity_003A_003AISandbox_003E);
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
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
			throw;
		}
	}

	private void _007ESandbox()
	{
		_0021Sandbox();
		LoggerRegistration.DecUsage();
	}

	private unsafe void _0021Sandbox()
	{
		//IL_001e: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		ISandbox* pSandbox = m_pSandbox;
		if (pSandbox != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)pSandbox + 8)))((nint)pSandbox);
		}
		m_pSandbox = null;
	}

	public unsafe void CreateSandboxedProcess(SandboxedProcessArgs args)
	{
		//IL_0076: Expected I4, but got I8
		//IL_007b: Expected I8, but got I
		//IL_0082: Expected I8, but got I
		//IL_00bc: Expected I, but got I8
		//IL_00dd: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		marshal_context marshal_context = null;
		string text = null;
		string text2 = null;
		if (s_log == null)
		{
			throw new InvalidOperationException("Sandbox::Log must be set");
		}
		if (args == null)
		{
			throw new ArgumentNullException();
		}
		marshal_context marshal_context2 = new marshal_context();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
		try
		{
			marshal_context = marshal_context2;
			text = args.ExeName;
			char* ptr = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, marshal_context._clean_up_list);
			text2 = args.ExeCommandLine;
			char* ptr2 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, marshal_context._clean_up_list);
			*(long*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E) = 0L;
			try
			{
				GetNativeEnvPairs(marshal_context, args.EnvironmentArgs, &memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Mso.Security.SandboxedProcessArgs sandboxedProcessArgs);
				// IL initblk instruction
				System.Runtime.CompilerServices.Unsafe.InitBlock(ref sandboxedProcessArgs, 0, 32);
				*(long*)(&sandboxedProcessArgs) = (nint)ptr;
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxedProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxedProcessArgs, 8)) = (nint)ptr2;
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxedProcessArgs, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxedProcessArgs, 16)) = *(long*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
				int num = ((args.EnvironmentArgs != null) ? args.EnvironmentArgs.Length : 0);
				System.Runtime.CompilerServices.Unsafe.As<Mso.Security.SandboxedProcessArgs, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sandboxedProcessArgs, 24)) = num;
				ISandbox* pSandbox = m_pSandbox;
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Mso.Security.SandboxedProcessArgs*, byte>)(*(ulong*)(*(long*)pSandbox + 80)))((nint)pSandbox, &sandboxedProcessArgs) == 0)
				{
					throw new Win32Exception("Failed to launch sandbox process");
				}
				pSandbox = m_pSandbox;
				ISandbox* intPtr = pSandbox;
				if ((m_runningProcess = Process.GetProcessById((int)global::_003CModule_003E.GetProcessId((void*)(*(ulong*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _PROCESS_INFORMATION*>)(*(ulong*)(*(long*)intPtr + 48)))((nint)intPtr))))).Handle == IntPtr.Zero)
				{
					throw new InvalidOperationException("Sandbox process unexpectedly terminated");
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
				throw;
			}
			global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E_002EEmptySafe((THolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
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

	public unsafe void ResumeProcess()
	{
		global::_003CModule_003E.Mso_002ESecurity_002EISandbox_002EResumeProcess(m_pSandbox);
	}

	public unsafe static SecurityIdentifier CreateCustomCap(uint rid1, uint rid2)
	{
		//IL_0027: Expected I4, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TStackSid_003C14_003E tStackSid_003C14_003E);
		// IL cpblk instruction
		System.Runtime.CompilerServices.Unsafe.CopyBlock(ref tStackSid_003C14_003E, ref global::_003CModule_003E.Mso_002ESecurity_002E_003FA0xa582b958_002EvCustomCapBaseSid, 12);
		System.Runtime.CompilerServices.Unsafe.As<TStackSid_003C14_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tStackSid_003C14_003E, 12)) = rid1;
		System.Runtime.CompilerServices.Unsafe.As<TStackSid_003C14_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tStackSid_003C14_003E, 16)) = rid2;
		// IL initblk instruction
		System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tStackSid_003C14_003E, 20), 0, 48);
		return GetManagedSid(&tStackSid_003C14_003E);
	}

	public static string GetSandboxClientNameFromServiceName(string serviceName)
	{
		string sandboxHash = GetSandboxHash(serviceName);
		if (string.IsNullOrEmpty(sandboxHash))
		{
			return null;
		}
		return sandboxHash.Insert(5, "1.0.0.0_x86__");
	}

	private unsafe static void GetNativeSid(SecurityIdentifier pSid, TStackSid_003C14_003E* stackSid)
	{
		//IL_000a: Expected I4, but got I8
		// IL initblk instruction
		System.Runtime.CompilerServices.Unsafe.InitBlockUnaligned(stackSid, 0, 68);
		if (!(pSid != null))
		{
			return;
		}
		byte[] array = new byte[pSid.BinaryLength];
		pSid.GetBinaryForm(array, 0);
		fixed (byte* ptr = &array[0])
		{
			if (global::_003CModule_003E.CopySid(68u, stackSid, ptr) == 0)
			{
				throw new InvalidOperationException("Failed to copy custom SID");
			}
		}
	}

	private unsafe static SecurityIdentifier GetManagedSid(TStackSid_003C14_003E* sid)
	{
		byte[] array = new byte[global::_003CModule_003E.GetLengthSid(sid)];
		fixed (byte* ptr = &array[0])
		{
			if (global::_003CModule_003E.CopySid((uint)array.Length, ptr, sid) == 0)
			{
				throw new InvalidOperationException("Failed to copy SID");
			}
			return new SecurityIdentifier(array, 0);
		}
	}

	private unsafe static void GetNativeCapabilityList(SecurityIdentifier[] capabilityList, MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E* pCapabilityListOut)
	{
		//IL_0070: Expected I, but got I8
		//IL_007e: Expected I8, but got I
		//IL_0052: Expected I, but got I8
		global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E_002EClear((THolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E*)pCapabilityListOut);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
		if (capabilityList != null && (nint)capabilityList.LongLength > 0)
		{
			*(long*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E) = 0L;
			try
			{
				ulong cb = (ulong)(capabilityList.LongLength * 68);
				if (!global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E_002EAllocBytes(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E, cb))
				{
					throw new OutOfMemoryException();
				}
				int num = 0;
				if (0 < (nint)capabilityList.LongLength)
				{
					do
					{
						if (!(capabilityList[num] == null))
						{
							TStackSid_003C14_003E* stackSid = (TStackSid_003C14_003E*)((long)num * 68L + *(long*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E));
							GetNativeSid(capabilityList[num], stackSid);
							num++;
							continue;
						}
						throw new ArgumentNullException();
					}
					while (num < (nint)capabilityList.LongLength);
				}
				TStackSid_003C14_003E* ptr = (TStackSid_003C14_003E*)(*(ulong*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E));
				*(long*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E) = 0L;
				global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E_002EClear((THolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E*)pCapabilityListOut);
				*(long*)pCapabilityListOut = (nint)ptr;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
				throw;
			}
			global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E_002EEmptySafe((THolder_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003ATStackSid_003C14_003E_0020_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003ATStackSid_003C14_003E_0020_002A_003E_0020_003E*)(&memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E));
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003ATStackSid_003C14_003E_002C0_003E);
			throw;
		}
	}

	private unsafe static void GetNativeEnvPairs(marshal_context context, EnvironmentArg[] pEnvArgs, MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E* rgEnvPairsOut)
	{
		//IL_00a2: Expected I, but got I8
		//IL_00b0: Expected I8, but got I
		string text = null;
		string text2 = null;
		global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E_002EClear((THolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E*)rgEnvPairsOut);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
		if (pEnvArgs != null && (nint)pEnvArgs.LongLength > 0)
		{
			*(long*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E) = 0L;
			try
			{
				ulong cb = (ulong)(pEnvArgs.LongLength * 48);
				if (!global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E_002EAllocBytes(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E, cb))
				{
					throw new OutOfMemoryException();
				}
				int num = 0;
				if (0 < (nint)pEnvArgs.LongLength)
				{
					long num2 = 0L;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out EnvNamePair envNamePair);
					do
					{
						text = pEnvArgs[num].Name;
						char* ptr = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text, context._clean_up_list);
						text2 = pEnvArgs[num].Value;
						char* ptr2 = marshal_context.internal_marshaler_003Cwchar_t_0020const_0020_002A_002CSystem_003A_003AString_0020_005E_002C1_003E.marshal_as(&text2, context._clean_up_list);
						long num3 = num2 + *(long*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
						EnvNamePair* ptr3 = global::_003CModule_003E.Mso_002EEnvNamePair_002E_007Bctor_007D(&envNamePair, ptr, ptr2);
						// IL cpblk instruction
						System.Runtime.CompilerServices.Unsafe.CopyBlock(num3, ptr3, 48);
						num++;
						num2 += 48;
					}
					while (num < (nint)pEnvArgs.LongLength);
				}
				EnvNamePair* ptr4 = (EnvNamePair*)(*(ulong*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E));
				*(long*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E) = 0L;
				global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E_002EClear((THolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E*)rgEnvPairsOut);
				*(long*)rgEnvPairsOut = (nint)ptr4;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
				throw;
			}
			global::_003CModule_003E.Mso_002ETHolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E_002EEmptySafe((THolder_003CMso_003A_003AEnvNamePair_0020_002A_002CMso_003A_003AMemoryPtrHelper_003CMso_003A_003AEnvNamePair_003E_002CMso_003A_003AEmptyTraits_003CMso_003A_003AEnvNamePair_0020_002A_003E_0020_003E*)(&memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E));
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E*, void>)(&global::_003CModule_003E.Mso_002EMemoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E_002E_007Bdtor_007D), &memoryPtr_003CMso_003A_003AEnvNamePair_002C0_003E);
			throw;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ESandbox();
			return;
		}
		try
		{
			_0021Sandbox();
		}
		finally
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~Sandbox()
	{
		Dispose(A_0: false);
	}
}
