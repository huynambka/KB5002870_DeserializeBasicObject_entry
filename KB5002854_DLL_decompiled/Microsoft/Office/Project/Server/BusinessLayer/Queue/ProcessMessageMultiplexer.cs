using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class ProcessMessageMultiplexer : IProcessMessage
{
	protected class MessageTypeContainer
	{
		public Type Type { get; private set; }

		public QueueMsgProcessorAttribute MessageAttributes { get; private set; }

		public MessageTypeContainer(Type type, QueueMsgProcessorAttribute messageAttributes)
		{
			Type = type;
			MessageAttributes = messageAttributes;
		}
	}

	private const string IPROCESSMESSAGE_STRING = "IProcessMessage";

	protected static Dictionary<QueueConstants.QueueMsgType, MessageTypeContainer> _allMessageTypes = GetMessageTypes();

	protected IProcessMessage _processMessage;

	protected IPlatformContext _context;

	protected Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage> _messagesMap;

	protected ProcessMessageMultiplexer(IPlatformContext context, Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage> messagesMap)
	{
		_context = context;
		_messagesMap = messagesMap;
	}

	public void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (_processMessage != null)
		{
			_processMessage.HandleMessage(msg, messageGroup, jobTicket, mContext);
		}
	}

	public void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (_messagesMap.TryGetValue(messageGroup.MessageType, out var value))
		{
			_processMessage = value(_context);
			_processMessage.BeginMessageGroup(messageGroup, jobTicket, mContext);
			return;
		}
		ULS.ShipAssertTag(1717973363u, ULSCat.msoulscat_PS_ProjectServerQueue, false, "Invalid message type for this queue.");
		_context.Error.SendTraceTag(1717973364u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid message type for this queue: " + messageGroup.MessageType);
		mContext.ReturnValue = QueueProcReturnType.AbortGroup;
	}

	public void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (_processMessage != null)
		{
			_processMessage.EndMessageGroup(messageGroup, jobTicket, mContext, complete);
			_processMessage = null;
		}
	}

	protected static Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage> CreateMessagesMapForQueue(IEnumerable<MessageTypeContainer> allMessageTypes)
	{
		Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage> dictionary = new Dictionary<QueueConstants.QueueMsgType, CreateProcessMessage>();
		foreach (MessageTypeContainer allMessageType in allMessageTypes)
		{
			if (!dictionary.ContainsKey(allMessageType.MessageAttributes.MessageType))
			{
				dictionary.Add(allMessageType.MessageAttributes.MessageType, CreateProcessMessageDelegate(allMessageType.Type));
			}
		}
		return dictionary;
	}

	private static Dictionary<QueueConstants.QueueMsgType, MessageTypeContainer> GetMessageTypes()
	{
		Dictionary<QueueConstants.QueueMsgType, MessageTypeContainer> dictionary = new Dictionary<QueueConstants.QueueMsgType, MessageTypeContainer>();
		Type[] types;
		try
		{
			types = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			ULS.SendTraceTag(1717973367u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] Exceptions while obtaining loaded message types:");
			Exception[] loaderExceptions = ex.LoaderExceptions;
			foreach (Exception ex2 in loaderExceptions)
			{
				if (ex2 != null)
				{
					ULS.SendTraceTag(1717973368u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex2);
				}
			}
			types = ex.Types;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if (type == null || !(type.GetInterface("IProcessMessage") != null))
			{
				continue;
			}
			Attribute[] customAttributes = Attribute.GetCustomAttributes(type);
			Attribute[] array2 = customAttributes;
			foreach (Attribute attribute in array2)
			{
				if (attribute is QueueMsgProcessorAttribute queueMsgProcessorAttribute && !dictionary.ContainsKey(queueMsgProcessorAttribute.MessageType))
				{
					dictionary.Add(queueMsgProcessorAttribute.MessageType, new MessageTypeContainer(type, queueMsgProcessorAttribute));
				}
			}
		}
		return dictionary;
	}

	private static CreateProcessMessage CreateProcessMessageDelegate(Type t)
	{
		ConstructorInfo ci = t.GetConstructor(new Type[1] { typeof(IPlatformContext) });
		return (IPlatformContext context) => (IProcessMessage)ci.Invoke(new object[1] { context });
	}
}
