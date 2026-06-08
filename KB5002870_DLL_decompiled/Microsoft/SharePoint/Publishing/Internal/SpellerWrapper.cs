using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class SpellerWrapper : IDisposable
{
	internal delegate uint SpellerInitDelegate(out IntPtr pid, ref ProofParams pxpar);

	internal delegate uint SpellerTerminateDelegate(IntPtr id, uint force);

	internal delegate uint SpellerOpenLexDelegate(IntPtr id, ref ProofLexIn plxin, ref ProofLexOut plxout);

	internal delegate uint SpellerSetOptionsDelegate(IntPtr id, SpellerOptionSelect optionSelect, SpellerOptionBit value);

	internal delegate uint SpellerGetOptionsDelegate(IntPtr id, SpellerOptionSelect optionSelect, ref SpellerOptionBit value);

	internal delegate uint SpellerCloseLexDelegate(IntPtr id, IntPtr lex, uint force);

	internal delegate uint SpellerCheckDelegate(IntPtr sid, SpellerCommand scmd, ref SpellerInputBuffer psib, ref SpellerReturnBuffer psrb);

	private IntPtr dllHandle;

	private string pathToDll;

	private IntPtr spellerInitAddress;

	private IntPtr spellerTerminateAddress;

	private IntPtr spellerOpenLexAddress;

	private IntPtr spellerSetOptionsAddress;

	private IntPtr spellerGetOptionsAddress;

	private IntPtr spellerCloseLexAddress;

	private IntPtr spellerCheckAddress;

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public SpellerWrapper(string dllName)
	{
		pathToDll = dllName;
		dllHandle = SecureLibrary.Load(dllName);
		if (dllHandle == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			string formattedString = Resources.GetFormattedString("SpellCheckerLoadLibraryFailed", dllName, lastWin32Error);
			ULS.SendTraceTag(913846634u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
			throw new SpellCheckerException(formattedString);
		}
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public uint SpellerInit(out IntPtr pid, ref ProofParams pxpar)
	{
		if (spellerInitAddress == IntPtr.Zero)
		{
			spellerInitAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerInit");
			if (spellerInitAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerInit", pathToDll, lastWin32Error);
				ULS.SendTraceTag(913846635u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerInitDelegate spellerInitDelegate = (SpellerInitDelegate)Marshal.GetDelegateForFunctionPointer(spellerInitAddress, typeof(SpellerInitDelegate));
		return spellerInitDelegate(out pid, ref pxpar);
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public uint SpellerTerminate(IntPtr id, uint force)
	{
		if (spellerTerminateAddress == IntPtr.Zero)
		{
			spellerTerminateAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerTerminate");
			if (spellerTerminateAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerTerminate", pathToDll, lastWin32Error);
				ULS.SendTraceTag(913846636u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerTerminateDelegate spellerTerminateDelegate = (SpellerTerminateDelegate)Marshal.GetDelegateForFunctionPointer(spellerTerminateAddress, typeof(SpellerTerminateDelegate));
		return spellerTerminateDelegate(id, force);
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public uint SpellerOpenLex(IntPtr id, ref ProofLexIn plxin, ref ProofLexOut plxout)
	{
		if (spellerOpenLexAddress == IntPtr.Zero)
		{
			spellerOpenLexAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerOpenLex");
			if (spellerOpenLexAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerOpenLex", pathToDll, lastWin32Error);
				ULS.SendTraceTag(913846637u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerOpenLexDelegate spellerOpenLexDelegate = (SpellerOpenLexDelegate)Marshal.GetDelegateForFunctionPointer(spellerOpenLexAddress, typeof(SpellerOpenLexDelegate));
		return spellerOpenLexDelegate(id, ref plxin, ref plxout);
	}

	public uint SpellerSetOptions(IntPtr sid, SpellerOptionSelect optionSelect, SpellerOptionBit value)
	{
		if (spellerSetOptionsAddress == IntPtr.Zero)
		{
			spellerSetOptionsAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerSetOptions");
			if (spellerSetOptionsAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerSetOptions", pathToDll, lastWin32Error);
				ULS.SendTraceTag(2200523u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerSetOptionsDelegate spellerSetOptionsDelegate = (SpellerSetOptionsDelegate)Marshal.GetDelegateForFunctionPointer(spellerSetOptionsAddress, typeof(SpellerSetOptionsDelegate));
		return spellerSetOptionsDelegate(sid, optionSelect, value);
	}

	public uint SpellerGetOptions(IntPtr sid, SpellerOptionSelect optionSelect, ref SpellerOptionBit value)
	{
		if (spellerGetOptionsAddress == IntPtr.Zero)
		{
			spellerGetOptionsAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerGetOptions");
			if (spellerGetOptionsAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerGetOptions", pathToDll, lastWin32Error);
				ULS.SendTraceTag(2200524u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerGetOptionsDelegate spellerGetOptionsDelegate = (SpellerGetOptionsDelegate)Marshal.GetDelegateForFunctionPointer(spellerGetOptionsAddress, typeof(SpellerGetOptionsDelegate));
		return spellerGetOptionsDelegate(sid, optionSelect, ref value);
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public uint SpellerCloseLex(IntPtr id, IntPtr lex, uint force)
	{
		if (spellerCloseLexAddress == IntPtr.Zero)
		{
			spellerCloseLexAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerCloseLex");
			if (spellerCloseLexAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerCloseLex", pathToDll, lastWin32Error);
				ULS.SendTraceTag(913846638u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerCloseLexDelegate spellerCloseLexDelegate = (SpellerCloseLexDelegate)Marshal.GetDelegateForFunctionPointer(spellerCloseLexAddress, typeof(SpellerCloseLexDelegate));
		return spellerCloseLexDelegate(id, lex, force);
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public uint SpellerCheck(IntPtr sid, SpellerCommand scmd, ref SpellerInputBuffer psib, ref SpellerReturnBuffer psrb)
	{
		if (spellerCheckAddress == IntPtr.Zero)
		{
			spellerCheckAddress = NativeMethods.GetProcAddress(dllHandle, "SpellerCheck");
			if (spellerCheckAddress == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				string formattedString = Resources.GetFormattedString("SpellCheckerGetProcAddressFailed", "SpellerCheck", pathToDll, lastWin32Error);
				ULS.SendTraceTag(913846639u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, formattedString);
				throw new SpellCheckerException(formattedString);
			}
		}
		SpellerCheckDelegate spellerCheckDelegate = (SpellerCheckDelegate)Marshal.GetDelegateForFunctionPointer(spellerCheckAddress, typeof(SpellerCheckDelegate));
		return spellerCheckDelegate(sid, scmd, ref psib, ref psrb);
	}

	public static ProofParams ConstructProofParams()
	{
		return new ProofParams
		{
			versionAPI = 50331648u
		};
	}

	public static ProofLexIn ConstructProofLexIn(string lexname, ushort lid, ProofLexType lexType)
	{
		return new ProofLexIn
		{
			pwszLex = lexname,
			create = 0,
			lxt = lexType,
			lidExpected = lid
		};
	}

	public static ProofLexOut ConstructProofLexOut()
	{
		return new ProofLexOut
		{
			pwszCopyright = new string('\0', 256),
			lex = IntPtr.Zero,
			cchCopyright = 256u,
			version = 0u,
			readOnly = 0,
			lid = 0
		};
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public static SpellerInputBuffer ConstructSpellerInputBuffer(ProofLexOut[] rglxout)
	{
		checked
		{
			SpellerInputBuffer result = new SpellerInputBuffer
			{
				pwsz = null,
				prglex = Marshal.AllocCoTaskMem(rglxout.Length * Marshal.SizeOf(typeof(IntPtr)))
			};
			IntPtr intPtr = result.prglex;
			for (int i = 0; i < rglxout.Length; i++)
			{
				Marshal.StructureToPtr((object)unchecked((nint)rglxout[i].lex), intPtr, fDeleteOld: false);
				intPtr = IntPtr.Add(intPtr, Marshal.SizeOf(typeof(IntPtr)));
			}
			result.Cch = 0u;
			result.Clex = (uint)rglxout.Length;
			result.sstate = 0u;
			result.ichStart = 0u;
			result.CchUse = 0u;
			return result;
		}
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public static SpellerReturnBuffer ConstructSpellerReturnBuffer()
	{
		return checked(new SpellerReturnBuffer
		{
			pwsz = Marshal.AllocCoTaskMem(1024 * Marshal.SizeOf(typeof(char))),
			prgsugg = Marshal.AllocCoTaskMem(20 * Marshal.SizeOf(typeof(SpellerSuggestion))),
			ichError = 0u,
			cchError = 0u,
			ichProcess = 0u,
			cchProcess = 0u,
			sstat = SpellerStatus.NoErrors,
			csz = 0u,
			cszAlloc = 20u,
			cchMax = 0u,
			cchAlloc = 1024u
		});
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public static SpellerSuggestion[] UnmarshalSpellerReturnBuffer(SpellerReturnBuffer srb)
	{
		SpellerSuggestion[] array = new SpellerSuggestion[srb.csz];
		IntPtr intPtr = srb.prgsugg;
		for (int i = 0; i < srb.csz; i = checked(i + 1))
		{
			array[i] = (SpellerSuggestion)Marshal.PtrToStructure(intPtr, typeof(SpellerSuggestion));
			intPtr = IntPtr.Add(intPtr, Marshal.SizeOf((object)array[i]));
		}
		return array;
	}

	public void Dispose()
	{
		if (dllHandle != IntPtr.Zero)
		{
			NativeMethods.FreeLibrary(dllHandle);
			dllHandle = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	~SpellerWrapper()
	{
		if (dllHandle != IntPtr.Zero)
		{
			NativeMethods.FreeLibrary(dllHandle);
			dllHandle = IntPtr.Zero;
		}
	}
}
