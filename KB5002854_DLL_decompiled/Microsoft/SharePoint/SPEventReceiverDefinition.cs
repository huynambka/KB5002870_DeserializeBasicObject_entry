using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "EventReceiverDefinition", ServerTypeId = "{A8D3515C-1135-4fff-95A6-4E5E5FFF4ADC}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectUrlPathPropertyName = "ObjectUrlPath", SampleUrl = "{apiroot}/web/eventreceivers({eventreceiverid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPEventReceiverDefinition : SPAutoSerializingObject
{
	private enum Operation
	{
		Insert,
		Update,
		Delete
	}

	private const int m_newEventReceiverIndex = -1;

	private const int m_sequenceNumberMinimum = 0;

	private const int m_sequenceNumberMaximum = 65535;

	private const int m_sequenceNumberDefault = 10000;

	private SPEventReceiverDefinitionCollection m_eventReceivers;

	private int m_index;

	private Guid m_id = Guid.Empty;

	[Persisted]
	internal string m_name;

	private Guid m_siteId = Guid.Empty;

	private Guid m_webId = Guid.Empty;

	private Guid m_hostId = Guid.Empty;

	private SPEventHostType m_hostType;

	[Persisted]
	internal SPEventReceiverSynchronization m_synchronization;

	[Persisted]
	internal SPEventReceiverType m_type;

	[Persisted]
	internal int m_sequenceNumber;

	[Persisted]
	private string m_url;

	[Persisted]
	internal string m_assembly;

	[Persisted]
	internal string m_class;

	private Guid m_solutionIdInWsp = Guid.Empty;

	[Persisted]
	internal string m_data;

	[Persisted]
	internal string m_filter;

	[Persisted]
	private SPEventReceiverUrlUse m_urlUse;

	private byte[] m_sourceId;

	private SPEventReceiverSource m_sourceType;

	private int m_credential;

	private Guid m_parentHostId = Guid.Empty;

	private SPEventHostType m_parentHostType;

	private Guid m_contextType = Guid.Empty;

	private Guid m_contextEventType = Guid.Empty;

	private Guid m_contextId = Guid.Empty;

	private int m_contextItemId;

	private string m_contextItemUrl;

	private Guid m_contextObjectId = Guid.Empty;

	private Guid m_contextCollectionId = Guid.Empty;

	private string m_solutionHash;

	private string m_solutionValidatorsHash;

	private string m_solutionValidationErrorUrl;

	private string m_solutionValidationErrorMessage;

	private Guid m_solutionId = Guid.Empty;

	private string m_appIdentifier;

	internal int Index => m_index;

	internal object this[SPEventReceiverField field] => m_eventReceivers.GetEventReceiverField(m_index, field);

	[ClientCallableProperty(Name = "ReceiverId", SetProperty = false)]
	public Guid Id => m_id;

	internal string CanonicalId => SPObjectFactory.GetEventReceiverCanonicalId(this, m_eventReceivers.HostType, m_eventReceivers.Host);

	internal Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(this, m_eventReceivers.HostType, m_eventReceivers.Host);

	internal Guid NonEmptyId
	{
		get
		{
			if (m_id == Guid.Empty)
			{
				m_id = Guid.NewGuid();
			}
			return m_id;
		}
	}

	[ClientCallableProperty(Name = "ReceiverName", SetProperty = false)]
	public string Name
	{
		get
		{
			return m_name;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_name = value;
		}
	}

	public Guid SiteId => m_siteId;

	public Guid WebId => m_webId;

	public Guid HostId
	{
		get
		{
			return m_hostId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_hostId = value;
		}
	}

	public SPEventHostType HostType
	{
		get
		{
			return m_hostType;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_hostType = value;
		}
	}

	public Guid ParentHostId
	{
		get
		{
			return m_parentHostId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_parentHostId = value;
		}
	}

	internal object Host => m_eventReceivers.Host;

	public SPEventHostType ParentHostType
	{
		get
		{
			return m_parentHostType;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_parentHostType = value;
		}
	}

	internal SPEventReceiverUrlUse UrlUse
	{
		get
		{
			return m_urlUse;
		}
		set
		{
			m_urlUse = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public SPEventReceiverSynchronization Synchronization
	{
		get
		{
			return EffectiveSynchronization(m_synchronization, m_type);
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_synchronization = value;
		}
	}

	[ClientCallableProperty(Name = "EventType", SetProperty = false)]
	public SPEventReceiverType Type
	{
		get
		{
			return m_type;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (-1 == m_index && (SPEventHostType.ListItem != HostType || (SPEventReceiverType.ItemAdding != value && SPEventReceiverType.ItemAdded != value)))
			{
				m_type = value;
				return;
			}
			throw new InvalidOperationException();
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public int SequenceNumber
	{
		get
		{
			return m_sequenceNumber;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (0 <= value && value <= 65535)
			{
				m_sequenceNumber = value;
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	[ClientCallableProperty(Name = "ReceiverAssembly", SetProperty = false)]
	public string Assembly
	{
		get
		{
			return m_assembly;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_assembly = value;
		}
	}

	[ClientCallableProperty(Name = "ReceiverClass", SetProperty = false)]
	public string Class
	{
		get
		{
			return m_class;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_class = value;
		}
	}

	internal Guid SolutionIdInWsp
	{
		get
		{
			return m_solutionIdInWsp;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_solutionIdInWsp = value;
		}
	}

	public string Data
	{
		get
		{
			return m_data;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_data = value;
		}
	}

	public string Filter
	{
		get
		{
			return m_filter;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_filter = value;
		}
	}

	internal byte[] SourceId => m_sourceId;

	internal SPEventReceiverSource SourceType => m_sourceType;

	public int Credential
	{
		get
		{
			return m_credential;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_credential = value;
		}
	}

	public int ContextItemId
	{
		get
		{
			return m_contextItemId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextItemId = value;
		}
	}

	public string ContextItemUrl
	{
		get
		{
			return m_contextItemUrl;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextItemUrl = value;
		}
	}

	public Guid ContextType
	{
		get
		{
			return m_contextType;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextType = value;
		}
	}

	public Guid ContextEventType
	{
		get
		{
			return m_contextEventType;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextEventType = value;
		}
	}

	public Guid ContextId
	{
		get
		{
			return m_contextId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextId = value;
		}
	}

	public Guid ContextObjectId
	{
		get
		{
			return m_contextObjectId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextObjectId = value;
		}
	}

	public Guid ContextCollectionId
	{
		get
		{
			return m_contextCollectionId;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_contextCollectionId = value;
		}
	}

	internal string SolutionHash => m_solutionHash;

	internal string SolutionValidatorsHash => m_solutionValidatorsHash;

	internal string SolutionValidationErrorUrl => m_solutionValidationErrorUrl;

	internal string SolutionValidationErrorMessage => m_solutionValidationErrorMessage;

	internal Guid SolutionId => m_solutionId;

	internal string AppIdentifier
	{
		get
		{
			if (string.IsNullOrEmpty(m_appIdentifier) && m_eventReceivers.Web.IsAppWeb)
			{
				m_appIdentifier = m_eventReceivers.Web.OAuthAppId;
			}
			return m_appIdentifier;
		}
		set
		{
			m_appIdentifier = value;
		}
	}

	[ClientCallableProperty(Name = "ReceiverUrl", SetProperty = false)]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	internal string UrlWithAppIdentifier
	{
		get
		{
			string result = Url;
			if (!string.IsNullOrEmpty(Url) && !string.IsNullOrEmpty(AppIdentifier))
			{
				SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue();
				sPFieldUrlValue.Url = Url;
				sPFieldUrlValue.Description = AppIdentifier;
				result = sPFieldUrlValue.ToString();
			}
			return result;
		}
	}

	internal SPWeb ParentWeb => m_eventReceivers.Web;

	internal SPEventReceiverDefinition()
	{
	}

	[SaveXml]
	internal void Save(XmlTextWriter xwtr)
	{
		XmlDocument stateXml = GetStateXml();
		stateXml.WriteTo(xwtr);
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xrdr);
		SetStateXml(xmlDocument);
	}

	internal SPEventReceiverDefinition(SPEventReceiverDefinitionCollection eventReceivers, int index)
	{
		if (index < 0 || index >= eventReceivers.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		m_eventReceivers = eventReceivers;
		m_index = index;
		SetEventReceiverFields();
	}

	internal SPEventReceiverDefinition(Guid Id, SPEventReceiverDefinitionCollection eventReceivers)
	{
		m_eventReceivers = eventReceivers;
		m_index = -1;
		SetEventReceiverFieldsDefault(Id);
	}

	private void SetEventReceiverFields()
	{
		byte[] array = (byte[])this[SPEventReceiverField.Id];
		m_id = ((array != null) ? new Guid(array) : Guid.Empty);
		m_name = (string)this[SPEventReceiverField.Name];
		array = (byte[])this[SPEventReceiverField.SiteId];
		m_siteId = ((array != null) ? new Guid(array) : m_eventReceivers.Site.ID);
		array = (byte[])this[SPEventReceiverField.WebId];
		m_webId = ((array != null) ? new Guid(array) : m_eventReceivers.Web.ID);
		array = (byte[])this[SPEventReceiverField.HostId];
		m_hostId = ((array != null) ? new Guid(array) : m_eventReceivers.HostId);
		m_hostType = (SPEventHostType)this[SPEventReceiverField.HostType];
		m_synchronization = (SPEventReceiverSynchronization)this[SPEventReceiverField.Synchronization];
		m_type = (SPEventReceiverType)this[SPEventReceiverField.Type];
		m_sequenceNumber = (int)this[SPEventReceiverField.SequenceNumber];
		SPEventManager.ParseUrlAppIdentifier(null, (string)this[SPEventReceiverField.Url], out m_url, out m_appIdentifier);
		m_assembly = (string)this[SPEventReceiverField.Assembly];
		m_class = (string)this[SPEventReceiverField.Class];
		array = (byte[])this[SPEventReceiverField.SolutionIdInWsp];
		if (array != null)
		{
			m_solutionIdInWsp = new Guid(array);
		}
		m_data = (string)this[SPEventReceiverField.Data];
		m_urlUse = ((this[SPEventReceiverField.UrlUse] != null) ? ((SPEventReceiverUrlUse)this[SPEventReceiverField.UrlUse]) : SPEventReceiverUrlUse.Default);
		m_filter = (string)this[SPEventReceiverField.Filter];
		m_sourceId = (byte[])this[SPEventReceiverField.SourceId];
		object obj = this[SPEventReceiverField.SourceType];
		m_sourceType = ((obj != null) ? ((SPEventReceiverSource)obj) : SPEventReceiverSource.Generic);
		m_credential = (int)this[SPEventReceiverField.Credential];
		array = (byte[])this[SPEventReceiverField.ContextType];
		if (array != null)
		{
			m_contextType = new Guid(array);
		}
		array = (byte[])this[SPEventReceiverField.ContextEventType];
		if (array != null)
		{
			m_contextEventType = new Guid(array);
		}
		array = (byte[])this[SPEventReceiverField.ContextId];
		if (array != null)
		{
			m_contextId = new Guid(array);
		}
		array = (byte[])this[SPEventReceiverField.ContextObjectId];
		if (array != null)
		{
			m_contextObjectId = new Guid(array);
		}
		array = (byte[])this[SPEventReceiverField.ContextCollectionId];
		if (array != null)
		{
			m_contextCollectionId = new Guid(array);
		}
		m_solutionHash = (string)this[SPEventReceiverField.SolutionHash];
		m_solutionValidatorsHash = (string)this[SPEventReceiverField.SolutionValidatorsHash];
		m_solutionValidationErrorUrl = (string)this[SPEventReceiverField.SolutionValidationErrorUrl];
		m_solutionValidationErrorMessage = (string)this[SPEventReceiverField.SolutionValidationErrorMessage];
		if (this[SPEventReceiverField.SolutionId] != null)
		{
			m_solutionId = (Guid)this[SPEventReceiverField.SolutionId];
		}
	}

	private void SetEventReceiverFieldsDefault(Guid Id)
	{
		m_id = Id;
		m_name = "";
		m_siteId = m_eventReceivers.Site.ID;
		m_webId = m_eventReceivers.Web.ID;
		m_hostId = m_eventReceivers.HostId;
		m_hostType = m_eventReceivers.HostType;
		m_synchronization = SPEventReceiverSynchronization.Default;
		m_type = SPEventReceiverType.InvalidReceiver;
		m_sequenceNumber = 10000;
		m_assembly = null;
		m_class = null;
		m_data = null;
		m_filter = null;
		m_credential = 0;
		m_solutionHash = null;
		m_solutionValidatorsHash = null;
		m_solutionValidationErrorUrl = null;
		m_solutionValidationErrorMessage = null;
		m_appIdentifier = null;
		m_url = null;
		m_urlUse = SPEventReceiverUrlUse.Default;
	}

	internal static SPEventReceiverSynchronization EffectiveSynchronization(SPEventReceiverSynchronization synchronization, SPEventReceiverType type)
	{
		if (synchronization == SPEventReceiverSynchronization.Default)
		{
			synchronization = ((type < SPEventReceiverType.ItemAdded) ? SPEventReceiverSynchronization.Synchronous : SPEventReceiverSynchronization.Asynchronous);
		}
		return synchronization;
	}

	internal void InvalidateCache(bool isMigration)
	{
		m_eventReceivers.SetDirty();
		switch (m_hostType)
		{
		case SPEventHostType.Web:
		{
			SPWeb sPWeb = m_eventReceivers.Host as SPWeb;
			if (!isMigration)
			{
				sPWeb.Webs.SetWebsDataAsDirty();
			}
			break;
		}
		case SPEventHostType.List:
		{
			SPList sPList = m_eventReceivers.Host as SPList;
			if (!isMigration)
			{
				sPList.Lists.SetListsStateAsDirty();
			}
			break;
		}
		default:
			if (m_eventReceivers.Host is ISPEventReceiversHost iSPEventReceiversHost)
			{
				iSPEventReceiversHost.DirtyEventReceivers();
			}
			break;
		}
	}

	private bool ValidSynchronization()
	{
		bool result = true;
		if (Type < SPEventReceiverType.ItemAdded && Synchronization == SPEventReceiverSynchronization.Asynchronous)
		{
			result = false;
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAsyncBeforeInvalid");
			throw new InvalidOperationException(message);
		}
		return result;
	}

	private bool ValidType()
	{
		bool flag = true;
		flag = SPEventReceiverType.InvalidReceiver != Type;
		if (IsExternalListEventReceiver())
		{
			flag = flag && SPExternalListSubscription.IsEventTypeSupported(Type);
		}
		if (!flag)
		{
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeInvalid");
			throw new InvalidOperationException(message);
		}
		return flag;
	}

	private bool ValidReceiver()
	{
		if (!ValidRemoteReceiver())
		{
			return ValidLocalReceiver();
		}
		return true;
	}

	private bool ValidRemoteReceiver()
	{
		return !string.IsNullOrEmpty(Url);
	}

	private bool ValidLocalReceiver()
	{
		bool flag = true;
		string error = string.Empty;
		if (Assembly == null)
		{
			flag = false;
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAssemblyNameNull");
		}
		else if (Class == null)
		{
			flag = false;
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverClassNameNull");
		}
		else if (Guid.Empty == SolutionIdInWsp)
		{
			flag = SPEventManager.ValidAssemblyForEvent(Type, Assembly, Class, out error);
		}
		else if (Type == SPEventReceiverType.EmailReceived || Type == SPEventReceiverType.ContextEvent)
		{
			flag = false;
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAssemblyNotInGAC");
		}
		if (!flag)
		{
			throw new InvalidOperationException(error);
		}
		return flag;
	}

	private bool ValidContext()
	{
		bool flag = true;
		if (m_parentHostId != Guid.Empty && m_contextObjectId == Guid.Empty)
		{
			flag = false;
		}
		if (!flag)
		{
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverWorkflowContextInvalid");
			throw new InvalidOperationException(message);
		}
		return flag;
	}

	internal bool IsExternalListEventReceiver()
	{
		if (HostType == SPEventHostType.List)
		{
			SPList sPList = Host as SPList;
			if (sPList.HasExternalDataSource)
			{
				return sPList.DataSource != null;
			}
		}
		return false;
	}

	internal bool ValidReceiverFields()
	{
		if (ValidType() && ValidSynchronization() && ValidReceiver())
		{
			return ValidContext();
		}
		return false;
	}

	private void RegisterForSiteOrWebOrList(Operation operation, bool isMigration)
	{
		SPWeb web = m_eventReceivers.Web;
		SPList sPList = m_eventReceivers.Host as SPList;
		if (operation == Operation.Insert && m_parentHostId != Guid.Empty)
		{
			web.Request.RegisterContextEventReceiver(web.Url, sPList?.InternalName, NonEmptyId, m_name, m_siteId, m_webId, m_parentHostId, (int)m_parentHostType, (int)Synchronization, (int)m_type, m_sequenceNumber, m_assembly, m_class, m_data, m_filter, m_credential, (int)m_hostType, m_contextItemId, m_contextItemUrl, m_contextObjectId, m_contextType, m_contextEventType, m_contextId, m_contextCollectionId);
		}
		else
		{
			web.Request.RegisterEventReceiver(web.Url, sPList?.InternalName, (EventReceiverOperation)operation, NonEmptyId, m_name, m_siteId, (m_hostType == SPEventHostType.Site) ? Guid.Empty : m_webId, m_hostId, (int)m_hostType, (int)Synchronization, (int)m_type, m_sequenceNumber, UrlWithAppIdentifier, m_assembly, m_class, m_solutionIdInWsp, m_data, m_filter, m_credential, m_contextObjectId, m_contextType, m_contextEventType, m_contextId, m_contextCollectionId, (int)m_urlUse);
		}
		InvalidateCache(isMigration);
	}

	private void RegisterForDoc(Operation operation)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = m_eventReceivers.Web;
		SPFile sPFile = m_eventReceivers.Host as SPFile;
		StorePath bstrPath = SPResourcePath.ToStorePath(web.Path);
		web.Request.RegisterDocEventReceiver(bstrPath, SPResourcePath.ToStorePath(sPFile.Path), (EventReceiverOperation)operation, NonEmptyId, m_name, m_siteId, m_webId, (int)Synchronization, (int)m_type, m_sequenceNumber, m_assembly, m_class, m_solutionIdInWsp, m_data, m_filter, m_credential);
	}

	private void RegisterForContentType(Operation operation)
	{
		switch (operation)
		{
		case Operation.Insert:
			m_eventReceivers.InsertContentTypeEventReceiver(this);
			break;
		case Operation.Update:
			m_eventReceivers.UpdateContentTypeEventReceiver(this);
			break;
		case Operation.Delete:
			m_eventReceivers.DeleteContentTypeEventReceiver(this);
			break;
		}
	}

	private void Register(Operation operation, bool isMigration)
	{
		PreRegister(operation);
		switch (m_hostType)
		{
		case SPEventHostType.Site:
		case SPEventHostType.Web:
		case SPEventHostType.List:
		case SPEventHostType.Workflow:
			RegisterForSiteOrWebOrList(operation, isMigration);
			break;
		case SPEventHostType.ListItem:
			RegisterForDoc(operation);
			break;
		case SPEventHostType.ContentType:
			RegisterForContentType(operation);
			break;
		}
		PostRegister(operation, isMigration);
	}

	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Update()
	{
		UpdateInternal(isMigration: false);
	}

	internal void UpdateInternal(bool isMigration)
	{
		if (ValidReceiverFields())
		{
			Operation operation = ((-1 != m_index) ? Operation.Update : Operation.Insert);
			Register(operation, isMigration);
			return;
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Delete_Client()
	{
		string text = ((SPAppRequestContext.Current == null) ? null : SPAppRequestContext.Current.AppIdentifier);
		if (text != m_appIdentifier)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Attempted to delete an event receiver that has a mismatched app identifier. The current request app identifier is {0}. The event receiver app identifier is {1}", new object[2]
			{
				string.IsNullOrEmpty(text) ? "<null>" : text,
				string.IsNullOrEmpty(m_appIdentifier) ? "<null>" : m_appIdentifier
			});
			ULS.SendTraceTag(1107681u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, output);
			throw new UnauthorizedAccessException();
		}
		Delete();
	}

	public void Delete()
	{
		Register(Operation.Delete, isMigration: false);
	}

	public void FireContextEvent(SPSite site)
	{
		using SPItemEventProperties properties = new SPItemEventProperties(site);
		SPEventContext context = new SPEventContext(Id, ContextType, ContextEventType, ContextId, ContextObjectId, ContextCollectionId);
		SPEventManager.RunItemEventReceiverDirect(Assembly, Class, SolutionIdInWsp, properties, context, Data, SolutionHash, SolutionValidatorsHash, SolutionValidationErrorUrl, SolutionValidationErrorMessage);
	}

	internal static SPEventReceiverSynchronization ParseEventReceiverSynchronization(string strSynchronization)
	{
		if (string.IsNullOrEmpty(strSynchronization))
		{
			return SPEventReceiverSynchronization.Default;
		}
		if (char.IsDigit(strSynchronization, 0))
		{
			return (SPEventReceiverSynchronization)int.Parse(strSynchronization, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}
		return (SPEventReceiverSynchronization)Enum.Parse(typeof(SPEventReceiverSynchronization), strSynchronization);
	}

	internal static SPSqlCommand GetSqlCommandToAddEventReceivers(IList<SPEventReceiverDefinition> erds, bool dbSupportsUrlUse)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery("DECLARE @Ret int;");
		foreach (SPEventReceiverDefinition erd in erds)
		{
			if (erd == null || erd.Index >= 0 || !erd.ValidReceiverFields())
			{
				throw new ArgumentException();
			}
			sPSqlCommand.AppendQuery("\nEXEC @Ret = proc_InsertContextEventReceiver ");
			sPSqlCommand.AppendGuid(erd.NonEmptyId, bAddComma: true);
			sPSqlCommand.AppendLiteral(erd.Name, bAddComma: true);
			sPSqlCommand.AppendGuid(erd.SiteId, bAddComma: true);
			sPSqlCommand.AppendGuid(erd.WebId, bAddComma: true);
			sPSqlCommand.AppendGuid(erd.ParentHostId, bAddComma: true);
			sPSqlCommand.AppendInt((int)erd.ParentHostType, bAddComma: true);
			sPSqlCommand.AppendInt((int)erd.Synchronization, bAddComma: true);
			sPSqlCommand.AppendInt((int)erd.Type, bAddComma: true);
			sPSqlCommand.AppendInt(erd.SequenceNumber, bAddComma: true);
			sPSqlCommand.AppendLiteral(erd.Assembly, bAddComma: true);
			sPSqlCommand.AppendLiteral(erd.Class, bAddComma: true);
			sPSqlCommand.AppendLiteral(erd.Data, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendLiteral(erd.Filter, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendInt(erd.Credential, bAddComma: true);
			sPSqlCommand.AppendInt((int)erd.HostType, bAddComma: true);
			sPSqlCommand.AppendInt(erd.ContextItemId, bAddComma: true, bAddNULLIfZero: true, bAddNULLIfNegative: false);
			sPSqlCommand.AppendLiteral(erd.ContextItemUrl, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendGuid(erd.ContextType, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendGuid(erd.ContextEventType, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendGuid(erd.ContextId, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendGuid(erd.ContextObjectId, bAddComma: true, bAddNULLIfEmpty: true);
			sPSqlCommand.AppendGuid(erd.ContextCollectionId, dbSupportsUrlUse, bAddNULLIfEmpty: true);
			if (dbSupportsUrlUse)
			{
				sPSqlCommand.AppendInt((int)erd.UrlUse, bAddComma: false, bAddNULLIfZero: true, bAddNULLIfNegative: false);
			}
			sPSqlCommand.AppendQuery("\nIF (@Ret <> 0) BEGIN GOTO CLEANUP; END");
		}
		sPSqlCommand.AppendQuery("\nSET @Ret = 0\nCLEANUP:\nSELECT @Ret\n");
		return sPSqlCommand;
	}

	private void PreRegister(Operation operation)
	{
		if (HostType != SPEventHostType.List || !(m_eventReceivers.Host is SPList sPList) || !IsExternalListEventReceiver())
		{
			return;
		}
		switch (operation)
		{
		case Operation.Update:
		{
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalListEventReceiverUpdateNotSupported");
			ULS.SendTraceTag(832962u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Update operation is not supported.");
			throw new InvalidOperationException(message);
		}
		case Operation.Delete:
			if (!sPList.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				ULS.SendTraceTag(832963u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have enough permissions to perform deletion.");
				throw new UnauthorizedAccessException();
			}
			SPExternalListSubscription.Unsubscribe(sPList, Id, SPExternalListSubscriberType.EventReceiver);
			break;
		}
	}

	private void PostRegister(Operation operation, bool isMigration)
	{
		if (HostType != SPEventHostType.List || !(m_eventReceivers.Host is SPList sPList) || !IsExternalListEventReceiver() || operation != Operation.Insert)
		{
			return;
		}
		SPList sPList2 = sPList.Lists[sPList.ID];
		if (sPList2.EventReceivers[Id] != null && !isMigration)
		{
			try
			{
				SPExternalListSubscription.Subscribe(sPList, NonEmptyId, SPExternalListSubscriberType.EventReceiver, Type);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(832964u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscribe to external system failed. Exception = {0}", ex.ToString());
				RegisterForSiteOrWebOrList(Operation.Delete, isMigration);
				throw;
			}
		}
	}
}
