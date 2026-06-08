using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class StreamBridgeProxyOnHost : IStreamBridge, IClose
{
	private int m_id;

	private SandboxCommunicator m_communicator;

	private SandboxMessageType m_messageType;

	private SandboxServerBigBridge m_bigBridge;

	internal int Id => m_id;

	private void MarshalMessageType(SandboxMessageType messageType)
	{
		m_messageType = messageType;
		ULS.SendTraceTag(874005u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host is sending {0} request to IStreamBridge living at sandbox", messageType);
		m_communicator.StartSendMessage();
		m_communicator.MarshalSandboxMessageTypeStart(messageType);
		m_communicator.MarshalInt32(m_id);
	}

	private void EndOfRequest()
	{
		ULS.SendTraceTag(874006u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox {0} succeeded", m_messageType);
	}

	internal StreamBridgeProxyOnHost(int id, SandboxCommunicator communicator, SandboxServerBigBridge bigBridge)
	{
		m_id = id;
		m_communicator = communicator;
		m_bigBridge = bigBridge;
	}

	public uint Read(IntPtr pv, uint cb)
	{
		MarshalMessageType(SandboxMessageType.StreamBridge_Read);
		m_communicator.MarshalUInt32(cb);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		uint num = m_communicator.UnmarshalUInt32();
		if (num > cb)
		{
			throw new InvalidOperationException();
		}
		m_communicator.UnmarshalIntPtr(pv, num);
		EndOfRequest();
		return num;
	}

	public ulong Size()
	{
		MarshalMessageType(SandboxMessageType.StreamBridge_Size);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		ulong result = m_communicator.UnmarshalUInt64();
		EndOfRequest();
		return result;
	}

	public bool CanSeek()
	{
		MarshalMessageType(SandboxMessageType.StreamBridge_CanSeek);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		bool result = m_communicator.UnmarshalBool();
		EndOfRequest();
		return result;
	}

	public ulong Seek(long cbDistance, tagSeekOrigin soOrigin)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		MarshalMessageType(SandboxMessageType.StreamBridge_Seek);
		m_communicator.MarshalInt64(cbDistance);
		m_communicator.MarshalInt32((int)soOrigin);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		ulong result = m_communicator.UnmarshalUInt64();
		EndOfRequest();
		return result;
	}

	public void PrefetchRange(long offset, long cb)
	{
		MarshalMessageType(SandboxMessageType.StreamBridge_PrefetchRange);
		m_communicator.MarshalInt64(offset);
		m_communicator.MarshalInt64(cb);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		EndOfRequest();
	}

	public void Close()
	{
		MarshalMessageType(SandboxMessageType.StreamBridge_Close);
		m_bigBridge.EventLoopFor(m_messageType, m_communicator);
		EndOfRequest();
	}
}
