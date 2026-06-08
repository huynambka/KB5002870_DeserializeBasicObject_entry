using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteEventProperties
{
	private SPRemoteEventType eventTypeField;

	private Guid correlationIdField;

	private string contextTokenField;

	private int cultureLcidField;

	private int uiCultureLcidField;

	private string errorCodeField;

	private string errorMessageField;

	private SPRemoteItemEventProperties itemEventPropertiesField;

	private SPRemoteListEventProperties listEventPropertiesField;

	private SPRemoteWebEventProperties webEventPropertiesField;

	private SPRemoteSecurityEventProperties securityEventPropertiesField;

	private SPRemoteAppEventProperties appEventPropertiesField;

	private SPRemoteEntityInstanceEventProperties entityInstanceEventPropertiesField;

	[DataMember]
	public SPRemoteEventType EventType
	{
		get
		{
			return eventTypeField;
		}
		internal set
		{
			eventTypeField = value;
		}
	}

	[DataMember]
	public Guid CorrelationId
	{
		get
		{
			return correlationIdField;
		}
		internal set
		{
			correlationIdField = value;
		}
	}

	[DataMember]
	public string ContextToken
	{
		get
		{
			return contextTokenField;
		}
		internal set
		{
			contextTokenField = value;
		}
	}

	[DataMember]
	public int CultureLCID
	{
		get
		{
			return cultureLcidField;
		}
		internal set
		{
			cultureLcidField = value;
		}
	}

	[DataMember]
	public int UICultureLCID
	{
		get
		{
			return uiCultureLcidField;
		}
		internal set
		{
			uiCultureLcidField = value;
		}
	}

	[DataMember]
	public string ErrorCode
	{
		get
		{
			return errorCodeField;
		}
		internal set
		{
			errorCodeField = value;
		}
	}

	[DataMember]
	public string ErrorMessage
	{
		get
		{
			return errorMessageField;
		}
		internal set
		{
			errorMessageField = value;
		}
	}

	[DataMember]
	public SPRemoteItemEventProperties ItemEventProperties
	{
		get
		{
			return itemEventPropertiesField;
		}
		internal set
		{
			itemEventPropertiesField = value;
		}
	}

	[DataMember]
	public SPRemoteListEventProperties ListEventProperties
	{
		get
		{
			return listEventPropertiesField;
		}
		internal set
		{
			listEventPropertiesField = value;
		}
	}

	[DataMember]
	public SPRemoteWebEventProperties WebEventProperties
	{
		get
		{
			return webEventPropertiesField;
		}
		internal set
		{
			webEventPropertiesField = value;
		}
	}

	[DataMember]
	public SPRemoteSecurityEventProperties SecurityEventProperties
	{
		get
		{
			return securityEventPropertiesField;
		}
		internal set
		{
			securityEventPropertiesField = value;
		}
	}

	[DataMember]
	public SPRemoteAppEventProperties AppEventProperties
	{
		get
		{
			return appEventPropertiesField;
		}
		internal set
		{
			appEventPropertiesField = value;
		}
	}

	[DataMember]
	public SPRemoteEntityInstanceEventProperties EntityInstanceEventProperties
	{
		get
		{
			return entityInstanceEventPropertiesField;
		}
		set
		{
			entityInstanceEventPropertiesField = value;
		}
	}

	public SPRemoteEventProperties()
	{
		CorrelationId = SPMonitoredScope.Current?.Id ?? Guid.Empty;
		ContextToken = "";
		CultureLCID = Thread.CurrentThread.CurrentCulture.LCID;
		UICultureLCID = Thread.CurrentThread.CurrentUICulture.LCID;
		ErrorCode = "";
		ErrorMessage = "";
		ItemEventProperties = null;
		ListEventProperties = null;
		WebEventProperties = null;
		SecurityEventProperties = null;
		AppEventProperties = null;
		EntityInstanceEventProperties = null;
	}
}
