using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public sealed class SPServiceCallUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_ID;

	private string m_ParentID;

	private string m_Action;

	private int m_ClientDuration;

	private int m_ServerDuration;

	private string m_ServerName;

	public string ID
	{
		get
		{
			return m_ID;
		}
		set
		{
			m_ID = value;
		}
	}

	public string ParentID
	{
		get
		{
			return m_ParentID;
		}
		set
		{
			m_ParentID = value;
		}
	}

	public string Action
	{
		get
		{
			return m_Action;
		}
		set
		{
			m_Action = value;
		}
	}

	public int ClientDuration
	{
		get
		{
			return m_ClientDuration;
		}
		set
		{
			m_ClientDuration = value;
		}
	}

	public int ServerDuration
	{
		get
		{
			return m_ServerDuration;
		}
		set
		{
			m_ServerDuration = value;
		}
	}

	public string ServerName
	{
		get
		{
			return m_ServerName;
		}
		set
		{
			m_ServerName = value;
		}
	}

	public override Type ParentType => typeof(SPServiceCallUsageProvider);

	public static SPServiceCallUsageEntry Create(Message message)
	{
		if (message == null)
		{
			throw new ArgumentNullException("message");
		}
		SPServiceCallUsageEntry sPServiceCallUsageEntry = new SPServiceCallUsageEntry();
		if (message.Headers != null)
		{
			if (null != message.Headers.MessageId)
			{
				sPServiceCallUsageEntry.ID = message.Headers.MessageId.ToString();
			}
			sPServiceCallUsageEntry.Action = message.Headers.Action;
		}
		OperationContext current = OperationContext.Current;
		if (current != null && current.IncomingMessageHeaders != null && null != current.IncomingMessageHeaders.MessageId)
		{
			int num = current.IncomingMessageHeaders.FindHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext");
			if (num >= 0)
			{
				sPServiceCallUsageEntry.ParentID = current.IncomingMessageHeaders.MessageId.ToString();
			}
		}
		return sPServiceCallUsageEntry;
	}

	public SPServiceCallUsageEntry()
	{
	}

	internal SPServiceCallUsageEntry(SPKeyValuePairSerializationInfo serializationInfo)
		: base(serializationInfo)
	{
		if (serializationInfo == null)
		{
			throw new ArgumentNullException("serializationInfo");
		}
		serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ID.Name, out m_ID);
		serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ParentID.Name, out m_ParentID);
		serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.Action.Name, out m_Action);
		serializationInfo.TryGetValue<int>(SPServiceCallUsageFields.ClientDuration.Name, out m_ClientDuration);
		serializationInfo.TryGetValue<int>(SPServiceCallUsageFields.ServerDuration.Name, out m_ServerDuration);
		serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ServerName.Name, out m_ServerName);
	}

	public SPServiceCallUsageEntry(object[] value)
		: base(value)
	{
		m_ID = (string)value[SPServiceCallUsageFields.ID.ColumnIndex];
		m_ParentID = (string)value[SPServiceCallUsageFields.ParentID.ColumnIndex];
		m_Action = (string)value[SPServiceCallUsageFields.Action.ColumnIndex];
		m_ClientDuration = (int)value[SPServiceCallUsageFields.ClientDuration.ColumnIndex];
		m_ServerDuration = (int)value[SPServiceCallUsageFields.ServerDuration.ColumnIndex];
		m_ServerName = (string)value[SPServiceCallUsageFields.ServerName.ColumnIndex];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo serializationInfo)
	{
		if (serializationInfo == null)
		{
			throw new ArgumentNullException("serializationInfo");
		}
		serializationInfo.AddValue(SPServiceCallUsageFields.ID.Name, m_ID);
		serializationInfo.AddValue(SPServiceCallUsageFields.ParentID.Name, m_ParentID);
		serializationInfo.AddValue(SPServiceCallUsageFields.Action.Name, m_Action);
		serializationInfo.AddValue(SPServiceCallUsageFields.ClientDuration.Name, m_ClientDuration);
		serializationInfo.AddValue(SPServiceCallUsageFields.ServerDuration.Name, m_ServerDuration);
		serializationInfo.AddValue(SPServiceCallUsageFields.ServerName.Name, m_ServerName);
	}
}
