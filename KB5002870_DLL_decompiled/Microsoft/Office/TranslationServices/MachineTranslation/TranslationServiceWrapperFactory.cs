using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class TranslationServiceWrapperFactory
{
	public unsafe static IntPtr CreateTranslationServiceWrapper(IViewerServerCallBack callback)
	{
		//IL_0008: Expected I8, but got I
		//IL_008b: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		//IL_0062: Expected I, but got I8
		//IL_0021: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			TranslationServiceWrapper* ptr = (TranslationServiceWrapper*)global::_003CModule_003E.@new(32uL);
			TranslationServiceWrapper* ptr2;
			try
			{
				ptr2 = ((ptr == null) ? null : global::_003CModule_003E.TranslationServiceWrapper_002E_007Bctor_007D(ptr, (ITranslation)(object)callback));
				TranslationServiceWrapper* ptr3 = ptr2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr);
				throw;
			}
			return new IntPtr(ptr2);
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new OutOfMemoryException();
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out IntPtr result);
				return result;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	public unsafe static void ReleaseTranslationServiceWrapper(IntPtr service)
	{
		TranslationServiceWrapper* ptr = (TranslationServiceWrapper*)service.ToPointer();
		if (ptr != null)
		{
			global::_003CModule_003E.TranslationServiceWrapper_002E_007Bdtor_007D(ptr);
			global::_003CModule_003E.delete(ptr);
		}
	}
}
