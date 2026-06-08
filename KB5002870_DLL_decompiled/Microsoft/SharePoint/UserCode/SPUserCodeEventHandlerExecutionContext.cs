using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeEventHandlerExecutionContext : SPUserCodeRemoteExecutionContext
{
	internal enum EventScope
	{
		Unknown,
		Item,
		List,
		Web
	}

	private byte[] eventPropertiesBuffer;

	private Guid tranLockId;

	private EventScope eventScope;

	internal EventScope Scope => eventScope;

	public Guid TranLockId
	{
		get
		{
			return tranLockId;
		}
		set
		{
			tranLockId = value;
		}
	}

	public SPEventPropertiesBase GetEventProperties()
	{
		using MemoryStream serializationStream = new MemoryStream(eventPropertiesBuffer);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		object obj = binaryFormatter.Deserialize(serializationStream);
		return obj as SPEventPropertiesBase;
	}

	public void SetEventProperties(SPEventPropertiesBase eventPropertiesBase)
	{
		if (eventPropertiesBase is SPItemEventProperties)
		{
			eventScope = EventScope.Item;
		}
		else if (eventPropertiesBase is SPListEventProperties)
		{
			eventScope = EventScope.List;
		}
		else if (eventPropertiesBase is SPWebEventProperties)
		{
			eventScope = EventScope.Web;
		}
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, eventPropertiesBase);
		eventPropertiesBuffer = memoryStream.GetBuffer();
	}
}
