using System;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Serializable]
internal class SPWorkflowEvent : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_eventId;

	[NonSerialized]
	private SPWorkItem m_workItem;

	[Persisted]
	private int m_updatedTaskId = -1;

	[Persisted]
	private bool m_isActivation;

	[Persisted]
	private bool m_isAutostart;

	[Persisted]
	private Guid m_typeGuid;

	[Persisted]
	private string m_eventName;

	[Persisted]
	private object[] m_eventData;

	[Persisted]
	private int m_runAsUserId;

	public Guid Id => m_eventId;

	public SPWorkItem WorkItem
	{
		get
		{
			return m_workItem;
		}
		set
		{
			m_workItem = value;
		}
	}

	internal int UpdatedTaskId
	{
		get
		{
			return m_updatedTaskId;
		}
		set
		{
			m_updatedTaskId = value;
		}
	}

	public bool IsActivation
	{
		get
		{
			return m_isActivation;
		}
		set
		{
			m_isActivation = value;
		}
	}

	internal bool IsAutostart
	{
		get
		{
			return m_isAutostart;
		}
		set
		{
			m_isAutostart = value;
		}
	}

	public Guid EventType
	{
		get
		{
			return m_typeGuid;
		}
		set
		{
			m_typeGuid = value;
		}
	}

	public string EventName
	{
		get
		{
			return m_eventName;
		}
		set
		{
			m_eventName = value;
		}
	}

	public object[] EventData
	{
		get
		{
			return m_eventData;
		}
		set
		{
			m_eventData = value;
		}
	}

	public int RunAsUserId
	{
		get
		{
			return m_runAsUserId;
		}
		set
		{
			m_runAsUserId = value;
		}
	}

	public SPWorkflowEvent()
	{
		Init(Guid.Empty, "", typeof(SPWorkflowEvent), null, isActivation: false);
	}

	public SPWorkflowEvent(Guid eventId)
	{
		Init(eventId, "", typeof(SPWorkflowEvent), null, isActivation: false);
	}

	public SPWorkflowEvent(string eventName, Type eventType, object[] eventParameters, bool isActivation)
	{
		Init(Guid.Empty, eventName, eventType, eventParameters, isActivation);
	}

	public SPWorkflowEvent(Guid eventId, string eventName, Type eventType, object[] eventParameters, bool isActivation)
	{
		Init(eventId, eventName, eventType, eventParameters, isActivation);
	}

	private void Init(Guid Id, string eventName, Type eventType, object[] eventParameters, bool isActivation)
	{
		m_eventId = Id;
		m_eventName = eventName;
		m_typeGuid = eventType.GUID;
		m_eventData = eventParameters;
		m_isActivation = isActivation;
	}
}
