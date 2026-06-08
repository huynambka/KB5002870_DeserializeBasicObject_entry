using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities;

internal class SandboxCommunicator : IDisposable
{
	private const int PIPEBUFFERSIZE = 8192;

	private const int PIPEMAXSERVERCOUNT = 1;

	private const int STREAMATTHISSIDEFLAG = int.MinValue;

	private const int MESSAGETYPEEND = int.MinValue;

	private const int MESSAGECALLFAILED = 1073741824;

	private bool wantMessage;

	private string pipeName;

	private string pipePath;

	private NamedPipeServerStream pipeStream;

	private BinaryWriter pipeWriter;

	private BinaryReader pipeReader;

	private IntPtr sandboxProcessHandle;

	private static IntPtr ourProcessHandle = (IntPtr)(-1);

	internal string PipePath => pipePath;

	internal SandboxCommunicator()
	{
		wantMessage = true;
		pipeName = Guid.NewGuid().ToString();
		pipePath = "\\\\.\\pipe\\" + pipeName;
		PipeSecurity pipeSecurity = new PipeSecurity();
		WellKnownSidType[] array = new WellKnownSidType[5]
		{
			WellKnownSidType.BuiltinUsersSid,
			WellKnownSidType.NetworkServiceSid,
			WellKnownSidType.NTAuthoritySid,
			WellKnownSidType.LocalServiceSid,
			WellKnownSidType.WorldSid
		};
		WellKnownSidType[] array2 = array;
		foreach (WellKnownSidType sidType in array2)
		{
			SecurityIdentifier identity = new SecurityIdentifier(sidType, null);
			pipeSecurity.AddAccessRule(new PipeAccessRule(identity, PipeAccessRights.FullControl, AccessControlType.Allow));
		}
		pipeStream = new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.None, 8192, 8192, pipeSecurity);
		pipeWriter = new BinaryWriter(pipeStream, Encoding.Unicode);
		pipeReader = new BinaryReader(pipeStream, Encoding.Unicode);
	}

	internal void WaitForConnection(int processId, IntPtr handle)
	{
		sandboxProcessHandle = handle;
		pipeStream.WaitForConnection();
		uint clientProcessId = 0u;
		SPKernel32.GetNamedPipeClientProcessId(pipeStream.SafePipeHandle, out clientProcessId);
		if (clientProcessId != processId)
		{
			ULS.SendTraceTag(873990u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox process is expected to connect to the pipe. But another process with PID {0} is connected instead.", clientProcessId);
			throw new InvalidOperationException();
		}
	}

	public void Dispose()
	{
		using (pipeReader)
		{
			using (pipeWriter)
			{
				using (pipeStream)
				{
				}
			}
		}
	}

	internal void StartSendMessage()
	{
		if (!wantMessage)
		{
			ULS.SendTraceTag(873991u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox cannot start send message.");
			throw new InvalidOperationException();
		}
		wantMessage = false;
	}

	internal void MarshalSandboxMessageTypeStart(SandboxMessageType messageType)
	{
		pipeWriter.Write((int)messageType);
	}

	internal void MarshalSandboxMessageTypeEnd(SandboxMessageType messageType, bool callFailed, uint callHR)
	{
		if (callFailed)
		{
			pipeWriter.Write((int)(messageType | (SandboxMessageType)(-2147483648) | (SandboxMessageType)1073741824));
			MarshalUInt32(callHR);
		}
		else
		{
			pipeWriter.Write((int)(messageType | (SandboxMessageType)(-2147483648)));
		}
	}

	internal void MarshalString(string str)
	{
		if (str == null)
		{
			MarshalBool(arg: false);
			return;
		}
		MarshalBool(arg: true);
		pipeWriter.Write(str);
	}

	internal void MarshalBool(bool arg)
	{
		pipeWriter.Write(arg);
	}

	internal void MarshalInt32(int arg)
	{
		pipeWriter.Write(arg);
	}

	internal void MarshalUInt32(uint arg)
	{
		pipeWriter.Write(arg);
	}

	internal void MarshalInt64(long arg)
	{
		pipeWriter.Write(arg);
	}

	internal void MarshalUInt64(ulong arg)
	{
		pipeWriter.Write(arg);
	}

	internal void MarshalIStreamBridge(IStreamBridge aBridge, List<IStreamBridge> streamList)
	{
		if (aBridge == null)
		{
			MarshalBool(arg: false);
			return;
		}
		MarshalBool(arg: true);
		if (!(aBridge is StreamBridgeProxyOnHost streamBridgeProxyOnHost))
		{
			if (streamList == null)
			{
				throw new ArgumentNullException("streamList");
			}
			streamList.Add(aBridge);
			int arg = streamList.Count - 1;
			MarshalInt32(arg);
		}
		else
		{
			MarshalInt32(int.MinValue | streamBridgeProxyOnHost.Id);
		}
	}

	internal void MarshalGuid(Guid guid)
	{
		pipeWriter.Write(guid.ToByteArray());
	}

	internal void MarshalGuidPtr(Guid guid)
	{
		MarshalBool(arg: true);
		MarshalGuid(guid);
	}

	internal void MarshalBytes(byte[] array, int offset, int count)
	{
		pipeWriter.Write(array, offset, count);
	}

	internal MessageType StartGetMessage()
	{
		if (wantMessage)
		{
			ULS.SendTraceTag(873992u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox cannot start get message.");
			throw new InvalidOperationException();
		}
		wantMessage = true;
		return UnmarshalSandboxMessageType();
	}

	internal MessageType UnmarshalSandboxMessageType()
	{
		int num = pipeReader.ReadInt32();
		bool aIsStart = (num & int.MinValue) != int.MinValue;
		num &= 0x7FFFFFFF;
		bool aIsCallFailed = (num & 0x40000000) == 1073741824;
		num &= -1073741825;
		return new MessageType((SandboxMessageType)num, aIsStart, aIsCallFailed);
	}

	internal int UnmarshalInt32()
	{
		return pipeReader.ReadInt32();
	}

	internal uint UnmarshalUInt32()
	{
		return pipeReader.ReadUInt32();
	}

	internal long UnmarshalInt64()
	{
		return pipeReader.ReadInt64();
	}

	internal ulong UnmarshalUInt64()
	{
		return pipeReader.ReadUInt64();
	}

	internal bool UnmarshalBool()
	{
		return pipeReader.ReadBoolean();
	}

	internal void UnmarshalIntPtr(IntPtr pv, uint cb)
	{
		byte[] source = pipeReader.ReadBytes((int)cb);
		Marshal.Copy(source, 0, pv, (int)cb);
	}

	internal Guid UnmarshalGuid()
	{
		if (!pipeReader.ReadBoolean())
		{
			return Guid.Empty;
		}
		return new Guid(pipeReader.ReadBytes(16));
	}

	internal string UnmarshalString()
	{
		if (!pipeReader.ReadBoolean())
		{
			return null;
		}
		return pipeReader.ReadString();
	}

	internal IStreamBridge UnmarshalIStreamBridgeIfItMustExist(SandboxServerBigBridge bigBridge)
	{
		int num = UnmarshalInt32();
		bool flag = (int.MinValue & num) == int.MinValue;
		num &= 0x7FFFFFFF;
		IStreamBridge val = null;
		if (!flag)
		{
			return bigBridge.StreamList[num];
		}
		return (IStreamBridge)(object)new StreamBridgeProxyOnHost(num, this, bigBridge);
	}

	internal IStreamBridge UnmarshalIStreamBridge(SandboxServerBigBridge bigBridge)
	{
		if (!UnmarshalBool())
		{
			return null;
		}
		return UnmarshalIStreamBridgeIfItMustExist(bigBridge);
	}

	public Stream UnmarshalStreamFromSandbox()
	{
		IntPtr hSourceHandle = new IntPtr(UnmarshalInt64());
		ulong num = UnmarshalUInt64();
		if (num > int.MaxValue)
		{
			throw new ErrorException(ErrorValue.UpgradeFailedFileTooLarge);
		}
		SPKernel32.DuplicateHandle(sandboxProcessHandle, hSourceHandle, ourProcessHandle, out var targetHandle, 0u, bInheritHandle: false, 2u);
		using SafeFileHandle safeFileHandle = new SafeFileHandle(targetHandle, ownsHandle: true);
		if (safeFileHandle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return new StreamOnMemoryMap(safeFileHandle, num);
	}
}
