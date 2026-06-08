using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Security;

namespace System.IO.Compression;

[SuppressUnmanagedCodeSecurity]
internal abstract class ZStandardExternals
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr ZSTD_createCStreamDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_initCStreamDelegate(IntPtr context, int compressionLevel);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_freeCStreamDelegate(IntPtr context);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_freeDStreamDelegate(IntPtr context);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_CStreamInSizeDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_CStreamOutSizeDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_compressStreamDelegate(IntPtr context, ref DeflateStreamZStd.BufferIndexer outputBuffer, ref DeflateStreamZStd.BufferIndexer inputBuffer);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_flushStreamDelegate(IntPtr context, ref DeflateStreamZStd.BufferIndexer outputBuffer);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_endStreamDelegate(IntPtr context, ref DeflateStreamZStd.BufferIndexer outputBuffer);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate uint ZSTD_isErrorDelegate(UIntPtr code);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr ZSTD_getErrorNameDelegate(UIntPtr code);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr ZSTD_createDStreamDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_initDStreamDelegate(IntPtr context);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_decompressStreamDelegate(IntPtr context, ref DeflateStreamZStd.BufferIndexer outputBuffer, ref DeflateStreamZStd.BufferIndexer inputBuffer);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_DStreamInSizeDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate UIntPtr ZSTD_DStreamOutSizeDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate int ZSTD_versionNumberDelegate();

	public ZSTD_createCStreamDelegate ZSTD_createCStream;

	public ZSTD_initCStreamDelegate ZSTD_initCStream;

	public ZSTD_freeCStreamDelegate ZSTD_freeCStream;

	public ZSTD_freeDStreamDelegate ZSTD_freeDStream;

	public ZSTD_CStreamInSizeDelegate ZSTD_CStreamInSize;

	public ZSTD_CStreamOutSizeDelegate ZSTD_CStreamOutSize;

	public ZSTD_compressStreamDelegate ZSTD_compressStream;

	public ZSTD_flushStreamDelegate ZSTD_flushStream;

	public ZSTD_endStreamDelegate ZSTD_endStream;

	public ZSTD_isErrorDelegate ZSTD_isError;

	public ZSTD_getErrorNameDelegate ZSTD_getErrorName;

	public ZSTD_createDStreamDelegate ZSTD_createDStream;

	public ZSTD_initDStreamDelegate ZSTD_initDStream;

	public ZSTD_decompressStreamDelegate ZSTD_decompressStream;

	public ZSTD_DStreamInSizeDelegate ZSTD_DStreamInSize;

	public ZSTD_DStreamOutSizeDelegate ZSTD_DStreamOutSize;

	public ZSTD_versionNumberDelegate ZSTD_versionNumber;

	internal abstract string ZstandardLibraryName { get; set; }

	[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr LoadLibrary(string lpFileName);

	[DllImport("kernel32", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

	private static T getFastDelegate<T>(IntPtr pDll, string functionName) where T : class
	{
		IntPtr procAddress = GetProcAddress(pDll, functionName);
		Type typeFromHandle = typeof(T);
		MethodInfo method = typeFromHandle.GetMethod("Invoke");
		Type returnType = method.ReturnType;
		ParameterInfo[] parameters = method.GetParameters();
		Type[] array = new Type[parameters.Length];
		checked
		{
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("CalliInvoke", returnType, array, typeof(ZStandardExternals), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			if (array.Length > 0)
			{
				iLGenerator.Emit(OpCodes.Ldarg_0);
			}
			if (array.Length > 1)
			{
				iLGenerator.Emit(OpCodes.Ldarg_1);
			}
			if (array.Length > 2)
			{
				iLGenerator.Emit(OpCodes.Ldarg_2);
			}
			for (int j = 3; j < array.Length; j++)
			{
				iLGenerator.Emit(OpCodes.Ldarg, j);
			}
			switch (IntPtr.Size)
			{
			case 4:
				iLGenerator.Emit(OpCodes.Ldc_I4, procAddress.ToInt32());
				break;
			case 8:
				iLGenerator.Emit(OpCodes.Ldc_I8, procAddress.ToInt64());
				break;
			default:
				throw new PlatformNotSupportedException();
			}
			iLGenerator.EmitCalli(OpCodes.Calli, CallingConvention.Cdecl, returnType, array);
			iLGenerator.Emit(OpCodes.Ret);
			return dynamicMethod.CreateDelegate(typeFromHandle) as T;
		}
	}

	internal ZStandardExternals()
	{
		IntPtr intPtr = IntPtr.Size switch
		{
			4 => LoadLibrary(ZstandardLibraryName + "_x86"), 
			8 => LoadLibrary(ZstandardLibraryName), 
			_ => throw new PlatformNotSupportedException(), 
		};
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException("DLL could not be loaded");
		}
		ZSTD_createCStream = getFastDelegate<ZSTD_createCStreamDelegate>(intPtr, "ZSTD_createCStream");
		ZSTD_initCStream = getFastDelegate<ZSTD_initCStreamDelegate>(intPtr, "ZSTD_initCStream");
		ZSTD_freeCStream = getFastDelegate<ZSTD_freeCStreamDelegate>(intPtr, "ZSTD_freeCStream");
		ZSTD_freeDStream = getFastDelegate<ZSTD_freeDStreamDelegate>(intPtr, "ZSTD_freeDStream");
		ZSTD_CStreamInSize = getFastDelegate<ZSTD_CStreamInSizeDelegate>(intPtr, "ZSTD_CStreamInSize");
		ZSTD_CStreamOutSize = getFastDelegate<ZSTD_CStreamOutSizeDelegate>(intPtr, "ZSTD_CStreamOutSize");
		ZSTD_compressStream = getFastDelegate<ZSTD_compressStreamDelegate>(intPtr, "ZSTD_compressStream");
		ZSTD_flushStream = getFastDelegate<ZSTD_flushStreamDelegate>(intPtr, "ZSTD_flushStream");
		ZSTD_endStream = getFastDelegate<ZSTD_endStreamDelegate>(intPtr, "ZSTD_endStream");
		ZSTD_isError = getFastDelegate<ZSTD_isErrorDelegate>(intPtr, "ZSTD_isError");
		ZSTD_getErrorName = getFastDelegate<ZSTD_getErrorNameDelegate>(intPtr, "ZSTD_getErrorName");
		ZSTD_createDStream = getFastDelegate<ZSTD_createDStreamDelegate>(intPtr, "ZSTD_createDStream");
		ZSTD_initDStream = getFastDelegate<ZSTD_initDStreamDelegate>(intPtr, "ZSTD_initDStream");
		ZSTD_decompressStream = getFastDelegate<ZSTD_decompressStreamDelegate>(intPtr, "ZSTD_decompressStream");
		ZSTD_DStreamInSize = getFastDelegate<ZSTD_DStreamInSizeDelegate>(intPtr, "ZSTD_DStreamInSize");
		ZSTD_DStreamOutSize = getFastDelegate<ZSTD_DStreamOutSizeDelegate>(intPtr, "ZSTD_DStreamOutSize");
		ZSTD_versionNumber = getFastDelegate<ZSTD_versionNumberDelegate>(intPtr, "ZSTD_versionNumber");
	}
}
