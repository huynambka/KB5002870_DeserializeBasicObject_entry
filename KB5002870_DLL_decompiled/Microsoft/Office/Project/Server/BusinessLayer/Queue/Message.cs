using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class Message
{
	private int _messageId;

	private byte[] _messageBytes;

	private object _messageBody;

	private Type _bodyType;

	public int MessageId => _messageId;

	public byte[] MessageBytes
	{
		get
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			if (_messageBytes != null)
			{
				return _messageBytes;
			}
			if (_messageBody != null)
			{
				if (_bodyType == typeof(byte[]))
				{
					_messageBytes = (byte[])_messageBody;
					return _messageBytes;
				}
				SPMonitoredScope val = new SPMonitoredScope($"[QUEUE] Message Serializing {_bodyType.FullName}", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					using MemoryStream memoryStream = new MemoryStream();
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
					binaryFormatter.Serialize(memoryStream, _messageBody);
					_messageBytes = memoryStream.ToArray();
					return _messageBytes;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return null;
		}
	}

	public object MessageBody
	{
		get
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected O, but got Unknown
			if (_messageBody != null)
			{
				return _messageBody;
			}
			if (_messageBytes != null)
			{
				if (_bodyType == typeof(byte[]))
				{
					_messageBody = _messageBytes;
					return _messageBody;
				}
				SPMonitoredScope val = new SPMonitoredScope($"[QUEUE] Message Deserializing {_bodyType.FullName}", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					using MemoryStream serializationStream = new MemoryStream(_messageBytes, writable: false);
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
					string text = "Class: Message Method: MessageBody.get";
					SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)QueueBlobObject.ExpectedQueueMessageTypes, true, true, text);
					binaryFormatter.Binder = (SerializationBinder)(object)binder;
					if (binaryFormatter.SurrogateSelector != null)
					{
						string text2 = "Found unexpected surogate selector for binary deserialization";
						ULS.SendTraceTag(540160930u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Unexpected, text2);
						throw new QueueException(text2);
					}
					binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
					_messageBody = binaryFormatter.Deserialize(serializationStream);
					return _messageBody;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return null;
		}
	}

	public Type BodyType => _bodyType;

	public Message(int messageId, object messageBody)
	{
		_messageId = messageId;
		_messageBody = messageBody;
		_bodyType = messageBody.GetType();
	}

	public Message(int messageId, Type bodyType, byte[] messageBytes)
	{
		_messageId = messageId;
		_messageBytes = messageBytes;
		_bodyType = bodyType;
	}
}
