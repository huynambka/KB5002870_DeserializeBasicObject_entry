using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class SSPIWrapper
{
	private SSPIWrapper()
	{
	}

	internal static SecurityPackageInfoClass[] EnumerateSecurityPackages()
	{
		int pkgnum = 0;
		IntPtr arrayptr = IntPtr.Zero;
		int num = UnsafeNclNativeMethods.NativeNTSSPI.EnumerateSecurityPackagesW(out pkgnum, out arrayptr);
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
		try
		{
			SecurityPackageInfoClass[] array = new SecurityPackageInfoClass[pkgnum];
			IntPtr intPtr = arrayptr;
			for (int i = 0; i < pkgnum; i++)
			{
				array[i] = new SecurityPackageInfoClass(intPtr);
				intPtr = IntPtrHelper.Add(intPtr, SecurityPackageInfo.Size);
			}
			return array;
		}
		finally
		{
			UnsafeNclNativeMethods.NativeNTSSPI.FreeContextBuffer(arrayptr);
		}
	}

	internal static int InitializeSecurityContext(ref SecurityHandle credential, ref SecurityHandle context, string targetName, int requirements, Endianness datarep, SecurityBufferClass inputBuffer, ref SecurityHandle newContext, SecurityBufferClass outputBuffer, ref int attributes, ref long timestamp)
	{
		SecurityBufferClass[] inputBuffers = null;
		SecurityBufferClass[] array = null;
		if (inputBuffer != null)
		{
			inputBuffers = new SecurityBufferClass[1] { inputBuffer };
		}
		if (outputBuffer != null)
		{
			array = new SecurityBufferClass[1] { outputBuffer };
		}
		int result = InitializeSecurityContext(ref credential, ref context, targetName, requirements, datarep, inputBuffers, ref newContext, array, ref attributes, ref timestamp);
		outputBuffer.type = array[0].type;
		outputBuffer.size = array[0].size;
		outputBuffer.token = array[0].token;
		return result;
	}

	private static int InitializeSecurityContext(ref SecurityHandle credential, ref SecurityHandle context, string targetName, int requirements, Endianness datarep, SecurityBufferClass[] inputBuffers, ref SecurityHandle newContext, SecurityBufferClass[] outputBuffers, ref int attributes, ref long timestamp)
	{
		GCHandle[] array = null;
		GCHandle[] array2 = null;
		int num = 0;
		try
		{
			if (outputBuffers != null)
			{
				array = PinBuffers(outputBuffers);
			}
			SecurityBufferDescriptor outputBuffer = new SecurityBufferDescriptor(outputBuffers);
			try
			{
				if (inputBuffers == null)
				{
					num = UnsafeNclNativeMethods.NativeNTSSPI.InitializeSecurityContextW(ref credential, IntPtr.Zero, targetName, requirements, 0, (int)datarep, IntPtr.Zero, 0, ref newContext, ref outputBuffer, ref attributes, ref timestamp);
				}
				else
				{
					array2 = PinBuffers(inputBuffers);
					SecurityBufferDescriptor inputBuffer = new SecurityBufferDescriptor(inputBuffers);
					try
					{
						num = UnsafeNclNativeMethods.NativeNTSSPI.InitializeSecurityContextW(ref credential, ref context, targetName, requirements, 0, (int)datarep, ref inputBuffer, 0, ref newContext, ref outputBuffer, ref attributes, ref timestamp);
					}
					finally
					{
						inputBuffer.FreeAllBuffers(0);
					}
				}
				if (num == 0 || num == 590610)
				{
					SecurityBufferClass[] array3 = outputBuffer.marshall();
					for (int i = 0; i < outputBuffers.Length; i++)
					{
						outputBuffers[i] = array3[i];
					}
				}
			}
			finally
			{
				outputBuffer.FreeAllBuffers(requirements);
			}
		}
		finally
		{
			if (array != null)
			{
				FreeGCHandles(array);
			}
			if (array2 != null)
			{
				FreeGCHandles(array2);
			}
		}
		return num;
	}

	public static int EncryptMessage(ref SecurityHandle context, SecurityBufferClass[] input, int sequenceNumber)
	{
		GCHandle[] gcHandles = PinBuffers(input);
		try
		{
			SecurityBufferDescriptor input2 = new SecurityBufferDescriptor(input);
			try
			{
				int result = UnsafeNclNativeMethods.NativeNTSSPI.EncryptMessage(ref context, 0, ref input2, sequenceNumber);
				SecurityBufferClass[] array = input2.marshall();
				for (int i = 0; i < input.Length; i++)
				{
					input[i] = array[i];
				}
				return result;
			}
			finally
			{
				input2.FreeAllBuffers(0);
			}
		}
		finally
		{
			FreeGCHandles(gcHandles);
		}
	}

	public static int DecryptMessage(ref SecurityHandle context, SecurityBufferClass[] input, int sequenceNumber)
	{
		int qualityOfProtection = 0;
		GCHandle[] gcHandles = PinBuffers(input);
		try
		{
			SecurityBufferDescriptor input2 = new SecurityBufferDescriptor(input);
			try
			{
				int num = UnsafeNclNativeMethods.NativeNTSSPI.DecryptMessage(ref context, ref input2, sequenceNumber, ref qualityOfProtection);
				if (num == 0)
				{
					SecurityBufferClass[] array = input2.marshall();
					for (int i = 0; i < input.Length; i++)
					{
						input[i] = array[i];
					}
				}
				return num;
			}
			finally
			{
				input2.FreeAllBuffers(0);
			}
		}
		finally
		{
			FreeGCHandles(gcHandles);
		}
	}

	public static object QueryContextAttributes(SecurityContext securityContext, ContextAttribute contextAttribute)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(contextAttribute switch
		{
			ContextAttribute.StreamSizes => 20, 
			ContextAttribute.Sizes => 16, 
			_ => throw new NotImplementedException(), 
		});
		try
		{
			int num = UnsafeNclNativeMethods.NativeNTSSPI.QueryContextAttributes(ref securityContext.Handle, (int)contextAttribute, intPtr);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			object result = null;
			switch (contextAttribute)
			{
			case ContextAttribute.StreamSizes:
				result = new StreamSizes(intPtr);
				break;
			case ContextAttribute.Sizes:
				result = new Sizes(intPtr);
				break;
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	internal static GCHandle[] PinBuffers(SecurityBufferClass[] securityBuffers)
	{
		GCHandle[] array = new GCHandle[securityBuffers.Length];
		for (int i = 0; i < securityBuffers.Length; i++)
		{
			if (securityBuffers[i] != null && securityBuffers[i].token != null)
			{
				ref GCHandle reference = ref array[i];
				reference = GCHandle.Alloc(securityBuffers[i].token, GCHandleType.Pinned);
			}
		}
		return array;
	}

	internal static void FreeGCHandles(GCHandle[] gcHandles)
	{
		if (gcHandles == null)
		{
			return;
		}
		for (int i = 0; i < gcHandles.Length; i++)
		{
			if (gcHandles[i].IsAllocated)
			{
				gcHandles[i].Free();
			}
		}
	}

	public static int MakeSignature(ref SecurityHandle context, int QOP, SecurityBufferClass[] input, int sequenceNumber)
	{
		GCHandle[] gcHandles = PinBuffers(input);
		try
		{
			SecurityBufferDescriptor input2 = new SecurityBufferDescriptor(input);
			try
			{
				int result = UnsafeNclNativeMethods.NativeNTSSPI.MakeSignature(ref context, QOP, ref input2, sequenceNumber);
				SecurityBufferClass[] array = input2.marshall();
				for (int i = 0; i < input.Length; i++)
				{
					input[i] = array[i];
				}
				return result;
			}
			finally
			{
				input2.FreeAllBuffers(0);
			}
		}
		finally
		{
			FreeGCHandles(gcHandles);
		}
	}

	public static int VerifySignature(ref SecurityHandle context, int QOP, SecurityBufferClass[] input, int sequenceNumber)
	{
		GCHandle[] gcHandles = PinBuffers(input);
		try
		{
			SecurityBufferDescriptor input2 = new SecurityBufferDescriptor(input);
			try
			{
				int result = UnsafeNclNativeMethods.NativeNTSSPI.VerifySignature(ref context, ref input2, sequenceNumber, QOP);
				SecurityBufferClass[] array = input2.marshall();
				for (int i = 0; i < input.Length; i++)
				{
					input[i] = array[i];
				}
				return result;
			}
			finally
			{
				input2.FreeAllBuffers(0);
			}
		}
		finally
		{
			FreeGCHandles(gcHandles);
		}
	}
}
