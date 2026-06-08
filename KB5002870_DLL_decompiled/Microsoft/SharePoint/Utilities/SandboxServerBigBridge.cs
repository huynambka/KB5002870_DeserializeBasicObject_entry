using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class SandboxServerBigBridge : IDisposable
{
	private IServerStorageBridge m_serverStorageBridge;

	private List<IStreamBridge> m_streamList;

	private byte[] m_ReadBufferSize;

	internal List<IStreamBridge> StreamList => m_streamList;

	internal SandboxServerBigBridge(SPFile spFile)
	{
		m_serverStorageBridge = (IServerStorageBridge)(object)new SPServerStorageBridge(spFile);
		m_streamList = new List<IStreamBridge>();
		m_ReadBufferSize = new byte[65536];
	}

	private void CallServerStorageBridge_GetFileAndMetaDataReadStreams(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		IStreamBridge aBridge = null;
		IStreamBridge aBridge2 = null;
		string str = null;
		string str2 = null;
		bool arg = false;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetFileAndMetaDataReadStreams(text, ref aBridge, ref aBridge2, ref str, ref str2, ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalIStreamBridge(aBridge, m_streamList);
		communicator.MarshalIStreamBridge(aBridge2, m_streamList);
		communicator.MarshalString(str);
		communicator.MarshalString(str2);
		communicator.MarshalBool(arg);
	}

	private void CallServerStorageBridge_PutStreams(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridge(this);
		IStreamBridge val2 = communicator.UnmarshalIStreamBridge(this);
		string text = communicator.UnmarshalString();
		bool flag = communicator.UnmarshalBool();
		ulong num = communicator.UnmarshalUInt64();
		string text2 = communicator.UnmarshalString();
		string text3 = communicator.UnmarshalString();
		string text4 = communicator.UnmarshalString();
		int num2 = communicator.UnmarshalInt32();
		string text5 = communicator.UnmarshalString();
		int num3 = communicator.UnmarshalInt32();
		bool flag2 = communicator.UnmarshalBool();
		bool flag3 = communicator.UnmarshalBool();
		bool flag4 = communicator.UnmarshalBool();
		string str = null;
		bool arg = false;
		string str2 = null;
		uint arg2 = 2147500037u;
		bool callFailed = true;
		uint num4 = 2147500037u;
		try
		{
			m_serverStorageBridge.PutStreams(val, val2, text, flag, num, text2, text3, text4, num2, text5, num3, flag2, flag3, flag4, ref str, ref arg, ref str2, ref arg2);
			callFailed = false;
			num4 = 0u;
		}
		catch (Exception e)
		{
			num4 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num4);
		communicator.MarshalString(str);
		communicator.MarshalBool(arg);
		communicator.MarshalString(str2);
		communicator.MarshalUInt32(arg2);
	}

	private void CallServerStorageBridge_PutMetaDataStream(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridge(this);
		string text = communicator.UnmarshalString();
		string text2 = communicator.UnmarshalString();
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.PutMetaDataStream(val, text, text2);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
	}

	private void CallServerStorageBridge_GetExpectedAccess(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		uint arg = 2147500037u;
		uint arg2 = 2147500037u;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetExpectedAccess(ref arg, ref arg2);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalUInt32(arg);
		communicator.MarshalUInt32(arg2);
	}

	private void CallServerStorageBridge_ReleaseSystemExclusiveLock(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		bool arg = false;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.ReleaseSystemExclusiveLock(text, ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalBool(arg);
	}

	private void CallServerStorageBridge_GetEtag(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string str = null;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetEtag(ref str);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalString(str);
	}

	private void CallServerStorageBridge_GetContentTagAndDirtyState(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string str = null;
		bool arg = false;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetContentTagAndDirtyState(ref str, ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalString(str);
		communicator.MarshalBool(arg);
	}

	private void CallServerStorageBridge_GetNextContentTag(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		string str = null;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetNextContentTag(text, ref str);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalString(str);
	}

	private void CallServerStorageBridge_CompareContentTags(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		string text2 = communicator.UnmarshalString();
		bool flag = communicator.UnmarshalBool();
		int arg = 0;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.CompareContentTags(text, text2, flag, ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalInt32(arg);
	}

	private void CallServerStorageBridge_CompareEtags(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		bool arg = false;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.CompareEtags(text, ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalBool(arg);
	}

	private void CallServerStorageBridge_GetMaximumFileSize(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		uint arg = 0u;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetMaximumFileSize(ref arg);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalUInt32(arg);
	}

	private void CallServerStorageBridge_GetFileID(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		Guid empty = Guid.Empty;
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.GetFileID(ref empty);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalGuid(empty);
	}

	private void CallServerStorageBridge_MarkFileDirty(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			m_serverStorageBridge.MarkFileDirty();
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
	}

	private void CallServerStorageBridge_ExecuteHotStorageRequest(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		IStreamBridge val = communicator.UnmarshalIStreamBridge(this);
		object[] array;
		if (!communicator.UnmarshalBool())
		{
			array = null;
		}
		else
		{
			int num = communicator.UnmarshalInt32();
			array = new object[num];
			if (num > 0)
			{
				ULS.SendTraceTag(36315586u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteHotStorageRequest has {0} safearray input parameters.", num);
			}
			for (int i = 0; i < num; i++)
			{
				array[i] = communicator.UnmarshalIStreamBridge(this);
			}
		}
		IStreamBridge aBridge = null;
		object[] array2 = null;
		bool callFailed = true;
		uint num2 = 2147500037u;
		try
		{
			m_serverStorageBridge.ExecuteHotStorageRequest(val, array, ref aBridge, ref array2);
			callFailed = false;
			num2 = 0u;
		}
		catch (Exception e)
		{
			num2 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num2);
		communicator.MarshalIStreamBridge(aBridge, m_streamList);
		if (array2 == null)
		{
			communicator.MarshalBool(arg: false);
			return;
		}
		communicator.MarshalBool(arg: true);
		communicator.MarshalInt32(array2.Length);
		if (array2.Length > 0)
		{
			ULS.SendTraceTag(36315587u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteHotStorageRequest has {0} safearray output parameters.", array2.Length);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			communicator.MarshalIStreamBridge((IStreamBridge)array2[j], m_streamList);
		}
	}

	private void CallServerStorageBridge_ExecuteColdStorageRequest(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		IStreamBridge val = communicator.UnmarshalIStreamBridge(this);
		object[] array;
		if (!communicator.UnmarshalBool())
		{
			array = null;
		}
		else
		{
			int num = communicator.UnmarshalInt32();
			array = new object[num];
			if (num > 0)
			{
				ULS.SendTraceTag(36315588u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteColdStorageRequest has {0} safearray input parameters.", num);
			}
			for (int i = 0; i < num; i++)
			{
				array[i] = communicator.UnmarshalIStreamBridge(this);
			}
		}
		string text = communicator.UnmarshalString();
		IStreamBridge aBridge = null;
		object[] array2 = null;
		bool callFailed = true;
		uint num2 = 2147500037u;
		try
		{
			m_serverStorageBridge.ExecuteColdStorageRequest(val, array, text, ref aBridge, ref array2);
			callFailed = false;
			num2 = 0u;
		}
		catch (Exception e)
		{
			num2 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num2);
		communicator.MarshalIStreamBridge(aBridge, m_streamList);
		if (array2 == null)
		{
			communicator.MarshalBool(arg: false);
			return;
		}
		communicator.MarshalBool(arg: true);
		communicator.MarshalInt32(array2.Length);
		if (array2.Length > 0)
		{
			ULS.SendTraceTag(36315589u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteColdStorageRequest  has {0} safearray output parameters.", array2.Length);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			communicator.MarshalIStreamBridge((IStreamBridge)array2[j], m_streamList);
		}
	}

	private unsafe void CallStreamBridge_Read(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		uint num = 0u;
		uint num2 = communicator.UnmarshalUInt32();
		ULS.SendTraceTag(874007u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox requested to read {0} bytes from a IStreamBridge.", num2);
		if (num2 > m_ReadBufferSize.Length)
		{
			throw new InvalidOperationException();
		}
		bool callFailed = true;
		uint num3 = 2147500037u;
		try
		{
			fixed (byte* readBufferSize = m_ReadBufferSize)
			{
				IntPtr intPtr = new IntPtr(readBufferSize);
				num = val.Read(intPtr, num2);
			}
			callFailed = false;
			num3 = 0u;
		}
		catch (Exception e)
		{
			num3 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num3);
		communicator.MarshalUInt32(num);
		communicator.MarshalBytes(m_ReadBufferSize, 0, (int)num);
	}

	private void CallStreamBridge_Size(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		bool callFailed = true;
		uint num = 2147500037u;
		ulong arg = 0uL;
		try
		{
			arg = val.Size();
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalUInt64(arg);
	}

	private void CallStreamBridge_CanSeek(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		bool callFailed = true;
		uint num = 2147500037u;
		bool arg = false;
		try
		{
			arg = val.CanSeek();
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
		communicator.MarshalBool(arg);
	}

	private void CallStreamBridge_Seek(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		long num = communicator.UnmarshalInt64();
		tagSeekOrigin val2 = (tagSeekOrigin)communicator.UnmarshalInt32();
		ulong arg = 0uL;
		bool callFailed = true;
		uint num2 = 2147500037u;
		try
		{
			arg = val.Seek(num, val2);
			callFailed = false;
			num2 = 0u;
		}
		catch (Exception e)
		{
			num2 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num2);
		communicator.MarshalUInt64(arg);
	}

	private void CallStreamBridge_PrefetchRange(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		long num = communicator.UnmarshalInt64();
		long num2 = communicator.UnmarshalInt64();
		bool callFailed = true;
		uint num3 = 2147500037u;
		try
		{
			val.PrefetchRange(num, num2);
			callFailed = false;
			num3 = 0u;
		}
		catch (Exception e)
		{
			num3 = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num3);
	}

	private void CallStreamBridge_Close(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		IStreamBridge val = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
		bool callFailed = true;
		uint num = 2147500037u;
		try
		{
			StreamBridgeProxyOnHost streamBridgeProxyOnHost = val as StreamBridgeProxyOnHost;
			streamBridgeProxyOnHost?.Close();
			CleanupHelper.CloseOrDispose(streamBridgeProxyOnHost, releaseComObject: false);
			callFailed = false;
			num = 0u;
		}
		catch (Exception e)
		{
			num = SPServerStorageBridge.hrResultFromException(e);
		}
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed, num);
	}

	private void CallSandboxLogVerbose(SandboxMessageType messageType, SandboxCommunicator communicator)
	{
		string text = communicator.UnmarshalString();
		ULS.SendTraceTag(874008u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox SandboxLogVerbose: {0}", text);
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeEnd(messageType, callFailed: false, 0u);
	}

	internal bool EventLoopFor(SandboxMessageType sandboxMessageType, SandboxCommunicator communicator)
	{
		while (true)
		{
			MessageType messageType = communicator.StartGetMessage();
			ULS.SendTraceTag(874009u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host executing message type {0}_{1}", messageType.type, messageType.isStart ? "Start" : "End");
			if (messageType.type == sandboxMessageType && !messageType.isStart)
			{
				return !messageType.isCallFailed;
			}
			if (!messageType.isStart)
			{
				break;
			}
			switch (messageType.type)
			{
			case SandboxMessageType.ServerStorageBridge_GetFileAndMetaDataReadStreams:
				CallServerStorageBridge_GetFileAndMetaDataReadStreams(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetExpectedAccess:
				CallServerStorageBridge_GetExpectedAccess(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_ReleaseSystemExclusiveLock:
				CallServerStorageBridge_ReleaseSystemExclusiveLock(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetEtag:
				CallServerStorageBridge_GetEtag(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetContentTagAndDirtyState:
				CallServerStorageBridge_GetContentTagAndDirtyState(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetNextContentTag:
				CallServerStorageBridge_GetNextContentTag(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_CompareContentTags:
				CallServerStorageBridge_CompareContentTags(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_CompareEtags:
				CallServerStorageBridge_CompareEtags(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetMaximumFileSize:
				CallServerStorageBridge_GetMaximumFileSize(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_GetFileID:
				CallServerStorageBridge_GetFileID(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_MarkFileDirty:
				CallServerStorageBridge_MarkFileDirty(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_ExecuteHotStorageRequest:
				CallServerStorageBridge_ExecuteHotStorageRequest(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_ExecuteColdStorageRequest:
				CallServerStorageBridge_ExecuteColdStorageRequest(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_Read:
				CallStreamBridge_Read(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_Size:
				CallStreamBridge_Size(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_CanSeek:
				CallStreamBridge_CanSeek(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_Seek:
				CallStreamBridge_Seek(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_PrefetchRange:
				CallStreamBridge_PrefetchRange(messageType.type, communicator);
				break;
			case SandboxMessageType.StreamBridge_Close:
				CallStreamBridge_Close(messageType.type, communicator);
				break;
			case SandboxMessageType.SandboxLogVerbose:
				CallSandboxLogVerbose(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_PutStreams:
				CallServerStorageBridge_PutStreams(messageType.type, communicator);
				break;
			case SandboxMessageType.ServerStorageBridge_PutMetaDataStream:
				CallServerStorageBridge_PutMetaDataStream(messageType.type, communicator);
				break;
			default:
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(874010u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host finished executing message type {0}", messageType.type);
		}
		throw new InvalidOperationException();
	}

	public void Dispose()
	{
		foreach (IStreamBridge stream in m_streamList)
		{
			CleanupHelper.CloseOrDispose(stream, releaseComObject: true);
		}
	}
}
