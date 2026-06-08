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

namespace Microsoft.SharePoint
{
	// Token: 0x02001380 RID: 4992
	[SubsetCallableType]
	[ClientCallableType(Name = "EventReceiverDefinition", ServerTypeId = "{A8D3515C-1135-4fff-95A6-4E5E5FFF4ADC}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectUrlPathPropertyName = "ObjectUrlPath", SampleUrl = "{apiroot}/web/eventreceivers({eventreceiverid})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPEventReceiverDefinition : SPAutoSerializingObject
	{
		// Token: 0x0600C78E RID: 51086 RVA: 0x00503360 File Offset: 0x00501560
		internal SPEventReceiverDefinition()
		{
		}

		// Token: 0x0600C78F RID: 51087 RVA: 0x005033F8 File Offset: 0x005015F8
		[SaveXml]
		internal void Save(XmlTextWriter xwtr)
		{
			XmlDocument stateXml = base.GetStateXml();
			stateXml.WriteTo(xwtr);
		}

		// Token: 0x0600C790 RID: 51088 RVA: 0x00503414 File Offset: 0x00501614
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xrdr);
			base.SetStateXml(xmlDocument);
		}

		// Token: 0x0600C791 RID: 51089 RVA: 0x00503438 File Offset: 0x00501638
		internal SPEventReceiverDefinition(SPEventReceiverDefinitionCollection eventReceivers, int index)
		{
			if (index < 0 || index >= eventReceivers.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_eventReceivers = eventReceivers;
			this.m_index = index;
			this.SetEventReceiverFields();
		}

		// Token: 0x0600C792 RID: 51090 RVA: 0x005034F8 File Offset: 0x005016F8
		internal SPEventReceiverDefinition(Guid Id, SPEventReceiverDefinitionCollection eventReceivers)
		{
			this.m_eventReceivers = eventReceivers;
			this.m_index = -1;
			this.SetEventReceiverFieldsDefault(Id);
		}

		// Token: 0x0600C793 RID: 51091 RVA: 0x005035A4 File Offset: 0x005017A4
		private void SetEventReceiverFields()
		{
			byte[] array = (byte[])this[SPEventReceiverField.Id];
			this.m_id = ((array != null) ? new Guid(array) : Guid.Empty);
			this.m_name = (string)this[SPEventReceiverField.Name];
			array = (byte[])this[SPEventReceiverField.SiteId];
			this.m_siteId = ((array != null) ? new Guid(array) : this.m_eventReceivers.Site.ID);
			array = (byte[])this[SPEventReceiverField.WebId];
			this.m_webId = ((array != null) ? new Guid(array) : this.m_eventReceivers.Web.ID);
			array = (byte[])this[SPEventReceiverField.HostId];
			this.m_hostId = ((array != null) ? new Guid(array) : this.m_eventReceivers.HostId);
			this.m_hostType = (SPEventHostType)this[SPEventReceiverField.HostType];
			this.m_synchronization = (SPEventReceiverSynchronization)this[SPEventReceiverField.Synchronization];
			this.m_type = (SPEventReceiverType)this[SPEventReceiverField.Type];
			this.m_sequenceNumber = (int)this[SPEventReceiverField.SequenceNumber];
			SPEventManager.ParseUrlAppIdentifier(null, (string)this[SPEventReceiverField.Url], out this.m_url, out this.m_appIdentifier);
			this.m_assembly = (string)this[SPEventReceiverField.Assembly];
			this.m_class = (string)this[SPEventReceiverField.Class];
			array = (byte[])this[SPEventReceiverField.SolutionIdInWsp];
			if (array != null)
			{
				this.m_solutionIdInWsp = new Guid(array);
			}
			this.m_data = (string)this[SPEventReceiverField.Data];
			this.m_urlUse = ((this[SPEventReceiverField.UrlUse] == null) ? SPEventReceiverUrlUse.Default : ((SPEventReceiverUrlUse)this[SPEventReceiverField.UrlUse]));
			this.m_filter = (string)this[SPEventReceiverField.Filter];
			this.m_sourceId = (byte[])this[SPEventReceiverField.SourceId];
			object obj = this[SPEventReceiverField.SourceType];
			this.m_sourceType = ((obj == null) ? SPEventReceiverSource.Generic : ((SPEventReceiverSource)obj));
			this.m_credential = (int)this[SPEventReceiverField.Credential];
			array = (byte[])this[SPEventReceiverField.ContextType];
			if (array != null)
			{
				this.m_contextType = new Guid(array);
			}
			array = (byte[])this[SPEventReceiverField.ContextEventType];
			if (array != null)
			{
				this.m_contextEventType = new Guid(array);
			}
			array = (byte[])this[SPEventReceiverField.ContextId];
			if (array != null)
			{
				this.m_contextId = new Guid(array);
			}
			array = (byte[])this[SPEventReceiverField.ContextObjectId];
			if (array != null)
			{
				this.m_contextObjectId = new Guid(array);
			}
			array = (byte[])this[SPEventReceiverField.ContextCollectionId];
			if (array != null)
			{
				this.m_contextCollectionId = new Guid(array);
			}
			this.m_solutionHash = (string)this[SPEventReceiverField.SolutionHash];
			this.m_solutionValidatorsHash = (string)this[SPEventReceiverField.SolutionValidatorsHash];
			this.m_solutionValidationErrorUrl = (string)this[SPEventReceiverField.SolutionValidationErrorUrl];
			this.m_solutionValidationErrorMessage = (string)this[SPEventReceiverField.SolutionValidationErrorMessage];
			if (this[SPEventReceiverField.SolutionId] != null)
			{
				this.m_solutionId = (Guid)this[SPEventReceiverField.SolutionId];
			}
		}

		// Token: 0x0600C794 RID: 51092 RVA: 0x0050389C File Offset: 0x00501A9C
		private void SetEventReceiverFieldsDefault(Guid Id)
		{
			this.m_id = Id;
			this.m_name = "";
			this.m_siteId = this.m_eventReceivers.Site.ID;
			this.m_webId = this.m_eventReceivers.Web.ID;
			this.m_hostId = this.m_eventReceivers.HostId;
			this.m_hostType = this.m_eventReceivers.HostType;
			this.m_synchronization = SPEventReceiverSynchronization.Default;
			this.m_type = SPEventReceiverType.InvalidReceiver;
			this.m_sequenceNumber = 10000;
			this.m_assembly = null;
			this.m_class = null;
			this.m_data = null;
			this.m_filter = null;
			this.m_credential = 0;
			this.m_solutionHash = null;
			this.m_solutionValidatorsHash = null;
			this.m_solutionValidationErrorUrl = null;
			this.m_solutionValidationErrorMessage = null;
			this.m_appIdentifier = null;
			this.m_url = null;
			this.m_urlUse = SPEventReceiverUrlUse.Default;
		}

		// Token: 0x17003C53 RID: 15443
		// (get) Token: 0x0600C795 RID: 51093 RVA: 0x00503976 File Offset: 0x00501B76
		internal int Index
		{
			get
			{
				return this.m_index;
			}
		}

		// Token: 0x17003C54 RID: 15444
		internal object this[SPEventReceiverField field]
		{
			get
			{
				return this.m_eventReceivers.GetEventReceiverField(this.m_index, field);
			}
		}

		// Token: 0x17003C55 RID: 15445
		// (get) Token: 0x0600C797 RID: 51095 RVA: 0x00503992 File Offset: 0x00501B92
		[ClientCallableProperty(Name = "ReceiverId", SetProperty = false)]
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17003C56 RID: 15446
		// (get) Token: 0x0600C798 RID: 51096 RVA: 0x0050399A File Offset: 0x00501B9A
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetEventReceiverCanonicalId(this, this.m_eventReceivers.HostType, this.m_eventReceivers.Host);
			}
		}

		// Token: 0x17003C57 RID: 15447
		// (get) Token: 0x0600C799 RID: 51097 RVA: 0x005039B8 File Offset: 0x00501BB8
		internal Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this, this.m_eventReceivers.HostType, this.m_eventReceivers.Host);
			}
		}

		// Token: 0x17003C58 RID: 15448
		// (get) Token: 0x0600C79A RID: 51098 RVA: 0x005039D6 File Offset: 0x00501BD6
		internal Guid NonEmptyId
		{
			get
			{
				if (this.m_id == Guid.Empty)
				{
					this.m_id = Guid.NewGuid();
				}
				return this.m_id;
			}
		}

		// Token: 0x17003C59 RID: 15449
		// (get) Token: 0x0600C79B RID: 51099 RVA: 0x005039FB File Offset: 0x00501BFB
		// (set) Token: 0x0600C79C RID: 51100 RVA: 0x00503A03 File Offset: 0x00501C03
		[ClientCallableProperty(Name = "ReceiverName", SetProperty = false)]
		public string Name
		{
			get
			{
				return this.m_name;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17003C5A RID: 15450
		// (get) Token: 0x0600C79D RID: 51101 RVA: 0x00503A0C File Offset: 0x00501C0C
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17003C5B RID: 15451
		// (get) Token: 0x0600C79E RID: 51102 RVA: 0x00503A14 File Offset: 0x00501C14
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17003C5C RID: 15452
		// (get) Token: 0x0600C79F RID: 51103 RVA: 0x00503A1C File Offset: 0x00501C1C
		// (set) Token: 0x0600C7A0 RID: 51104 RVA: 0x00503A24 File Offset: 0x00501C24
		public Guid HostId
		{
			get
			{
				return this.m_hostId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_hostId = value;
			}
		}

		// Token: 0x17003C5D RID: 15453
		// (get) Token: 0x0600C7A1 RID: 51105 RVA: 0x00503A2D File Offset: 0x00501C2D
		// (set) Token: 0x0600C7A2 RID: 51106 RVA: 0x00503A35 File Offset: 0x00501C35
		public SPEventHostType HostType
		{
			get
			{
				return this.m_hostType;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_hostType = value;
			}
		}

		// Token: 0x17003C5E RID: 15454
		// (get) Token: 0x0600C7A3 RID: 51107 RVA: 0x00503A3E File Offset: 0x00501C3E
		// (set) Token: 0x0600C7A4 RID: 51108 RVA: 0x00503A46 File Offset: 0x00501C46
		public Guid ParentHostId
		{
			get
			{
				return this.m_parentHostId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_parentHostId = value;
			}
		}

		// Token: 0x17003C5F RID: 15455
		// (get) Token: 0x0600C7A5 RID: 51109 RVA: 0x00503A4F File Offset: 0x00501C4F
		internal object Host
		{
			get
			{
				return this.m_eventReceivers.Host;
			}
		}

		// Token: 0x17003C60 RID: 15456
		// (get) Token: 0x0600C7A6 RID: 51110 RVA: 0x00503A5C File Offset: 0x00501C5C
		// (set) Token: 0x0600C7A7 RID: 51111 RVA: 0x00503A64 File Offset: 0x00501C64
		public SPEventHostType ParentHostType
		{
			get
			{
				return this.m_parentHostType;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_parentHostType = value;
			}
		}

		// Token: 0x17003C61 RID: 15457
		// (get) Token: 0x0600C7A8 RID: 51112 RVA: 0x00503A6D File Offset: 0x00501C6D
		// (set) Token: 0x0600C7A9 RID: 51113 RVA: 0x00503A75 File Offset: 0x00501C75
		internal SPEventReceiverUrlUse UrlUse
		{
			get
			{
				return this.m_urlUse;
			}
			set
			{
				this.m_urlUse = value;
			}
		}

		// Token: 0x17003C62 RID: 15458
		// (get) Token: 0x0600C7AA RID: 51114 RVA: 0x00503A7E File Offset: 0x00501C7E
		// (set) Token: 0x0600C7AB RID: 51115 RVA: 0x00503A91 File Offset: 0x00501C91
		[ClientCallableProperty(SetProperty = false)]
		public SPEventReceiverSynchronization Synchronization
		{
			get
			{
				return SPEventReceiverDefinition.EffectiveSynchronization(this.m_synchronization, this.m_type);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_synchronization = value;
			}
		}

		// Token: 0x0600C7AC RID: 51116 RVA: 0x00503A9A File Offset: 0x00501C9A
		internal static SPEventReceiverSynchronization EffectiveSynchronization(SPEventReceiverSynchronization synchronization, SPEventReceiverType type)
		{
			if (synchronization == SPEventReceiverSynchronization.Default)
			{
				synchronization = ((type < SPEventReceiverType.ItemAdded) ? SPEventReceiverSynchronization.Synchronous : SPEventReceiverSynchronization.Asynchronous);
			}
			return synchronization;
		}

		// Token: 0x17003C63 RID: 15459
		// (get) Token: 0x0600C7AD RID: 51117 RVA: 0x00503AAE File Offset: 0x00501CAE
		// (set) Token: 0x0600C7AE RID: 51118 RVA: 0x00503AB6 File Offset: 0x00501CB6
		[ClientCallableProperty(Name = "EventType", SetProperty = false)]
		public SPEventReceiverType Type
		{
			get
			{
				return this.m_type;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (-1 == this.m_index && (SPEventHostType.ListItem != this.HostType || (SPEventReceiverType.ItemAdding != value && SPEventReceiverType.ItemAdded != value)))
				{
					this.m_type = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17003C64 RID: 15460
		// (get) Token: 0x0600C7AF RID: 51119 RVA: 0x00503AE3 File Offset: 0x00501CE3
		// (set) Token: 0x0600C7B0 RID: 51120 RVA: 0x00503AEB File Offset: 0x00501CEB
		[ClientCallableProperty(SetProperty = false)]
		public int SequenceNumber
		{
			get
			{
				return this.m_sequenceNumber;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (0 <= value && value <= 65535)
				{
					this.m_sequenceNumber = value;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17003C65 RID: 15461
		// (get) Token: 0x0600C7B1 RID: 51121 RVA: 0x00503B06 File Offset: 0x00501D06
		// (set) Token: 0x0600C7B2 RID: 51122 RVA: 0x00503B0E File Offset: 0x00501D0E
		[ClientCallableProperty(Name = "ReceiverAssembly", SetProperty = false)]
		public string Assembly
		{
			get
			{
				return this.m_assembly;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_assembly = value;
			}
		}

		// Token: 0x17003C66 RID: 15462
		// (get) Token: 0x0600C7B3 RID: 51123 RVA: 0x00503B17 File Offset: 0x00501D17
		// (set) Token: 0x0600C7B4 RID: 51124 RVA: 0x00503B1F File Offset: 0x00501D1F
		[ClientCallableProperty(Name = "ReceiverClass", SetProperty = false)]
		public string Class
		{
			get
			{
				return this.m_class;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_class = value;
			}
		}

		// Token: 0x17003C67 RID: 15463
		// (get) Token: 0x0600C7B5 RID: 51125 RVA: 0x00503B28 File Offset: 0x00501D28
		// (set) Token: 0x0600C7B6 RID: 51126 RVA: 0x00503B30 File Offset: 0x00501D30
		internal Guid SolutionIdInWsp
		{
			get
			{
				return this.m_solutionIdInWsp;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_solutionIdInWsp = value;
			}
		}

		// Token: 0x17003C68 RID: 15464
		// (get) Token: 0x0600C7B7 RID: 51127 RVA: 0x00503B39 File Offset: 0x00501D39
		// (set) Token: 0x0600C7B8 RID: 51128 RVA: 0x00503B41 File Offset: 0x00501D41
		public string Data
		{
			get
			{
				return this.m_data;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_data = value;
			}
		}

		// Token: 0x17003C69 RID: 15465
		// (get) Token: 0x0600C7B9 RID: 51129 RVA: 0x00503B4A File Offset: 0x00501D4A
		// (set) Token: 0x0600C7BA RID: 51130 RVA: 0x00503B52 File Offset: 0x00501D52
		public string Filter
		{
			get
			{
				return this.m_filter;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_filter = value;
			}
		}

		// Token: 0x17003C6A RID: 15466
		// (get) Token: 0x0600C7BB RID: 51131 RVA: 0x00503B5B File Offset: 0x00501D5B
		internal byte[] SourceId
		{
			get
			{
				return this.m_sourceId;
			}
		}

		// Token: 0x17003C6B RID: 15467
		// (get) Token: 0x0600C7BC RID: 51132 RVA: 0x00503B63 File Offset: 0x00501D63
		internal SPEventReceiverSource SourceType
		{
			get
			{
				return this.m_sourceType;
			}
		}

		// Token: 0x17003C6C RID: 15468
		// (get) Token: 0x0600C7BD RID: 51133 RVA: 0x00503B6B File Offset: 0x00501D6B
		// (set) Token: 0x0600C7BE RID: 51134 RVA: 0x00503B73 File Offset: 0x00501D73
		public int Credential
		{
			get
			{
				return this.m_credential;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_credential = value;
			}
		}

		// Token: 0x17003C6D RID: 15469
		// (get) Token: 0x0600C7BF RID: 51135 RVA: 0x00503B7C File Offset: 0x00501D7C
		// (set) Token: 0x0600C7C0 RID: 51136 RVA: 0x00503B84 File Offset: 0x00501D84
		public int ContextItemId
		{
			get
			{
				return this.m_contextItemId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextItemId = value;
			}
		}

		// Token: 0x17003C6E RID: 15470
		// (get) Token: 0x0600C7C1 RID: 51137 RVA: 0x00503B8D File Offset: 0x00501D8D
		// (set) Token: 0x0600C7C2 RID: 51138 RVA: 0x00503B95 File Offset: 0x00501D95
		public string ContextItemUrl
		{
			get
			{
				return this.m_contextItemUrl;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextItemUrl = value;
			}
		}

		// Token: 0x17003C6F RID: 15471
		// (get) Token: 0x0600C7C3 RID: 51139 RVA: 0x00503B9E File Offset: 0x00501D9E
		// (set) Token: 0x0600C7C4 RID: 51140 RVA: 0x00503BA6 File Offset: 0x00501DA6
		public Guid ContextType
		{
			get
			{
				return this.m_contextType;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextType = value;
			}
		}

		// Token: 0x17003C70 RID: 15472
		// (get) Token: 0x0600C7C5 RID: 51141 RVA: 0x00503BAF File Offset: 0x00501DAF
		// (set) Token: 0x0600C7C6 RID: 51142 RVA: 0x00503BB7 File Offset: 0x00501DB7
		public Guid ContextEventType
		{
			get
			{
				return this.m_contextEventType;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextEventType = value;
			}
		}

		// Token: 0x17003C71 RID: 15473
		// (get) Token: 0x0600C7C7 RID: 51143 RVA: 0x00503BC0 File Offset: 0x00501DC0
		// (set) Token: 0x0600C7C8 RID: 51144 RVA: 0x00503BC8 File Offset: 0x00501DC8
		public Guid ContextId
		{
			get
			{
				return this.m_contextId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextId = value;
			}
		}

		// Token: 0x17003C72 RID: 15474
		// (get) Token: 0x0600C7C9 RID: 51145 RVA: 0x00503BD1 File Offset: 0x00501DD1
		// (set) Token: 0x0600C7CA RID: 51146 RVA: 0x00503BD9 File Offset: 0x00501DD9
		public Guid ContextObjectId
		{
			get
			{
				return this.m_contextObjectId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextObjectId = value;
			}
		}

		// Token: 0x17003C73 RID: 15475
		// (get) Token: 0x0600C7CB RID: 51147 RVA: 0x00503BE2 File Offset: 0x00501DE2
		// (set) Token: 0x0600C7CC RID: 51148 RVA: 0x00503BEA File Offset: 0x00501DEA
		public Guid ContextCollectionId
		{
			get
			{
				return this.m_contextCollectionId;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_contextCollectionId = value;
			}
		}

		// Token: 0x17003C74 RID: 15476
		// (get) Token: 0x0600C7CD RID: 51149 RVA: 0x00503BF3 File Offset: 0x00501DF3
		internal string SolutionHash
		{
			get
			{
				return this.m_solutionHash;
			}
		}

		// Token: 0x17003C75 RID: 15477
		// (get) Token: 0x0600C7CE RID: 51150 RVA: 0x00503BFB File Offset: 0x00501DFB
		internal string SolutionValidatorsHash
		{
			get
			{
				return this.m_solutionValidatorsHash;
			}
		}

		// Token: 0x17003C76 RID: 15478
		// (get) Token: 0x0600C7CF RID: 51151 RVA: 0x00503C03 File Offset: 0x00501E03
		internal string SolutionValidationErrorUrl
		{
			get
			{
				return this.m_solutionValidationErrorUrl;
			}
		}

		// Token: 0x17003C77 RID: 15479
		// (get) Token: 0x0600C7D0 RID: 51152 RVA: 0x00503C0B File Offset: 0x00501E0B
		internal string SolutionValidationErrorMessage
		{
			get
			{
				return this.m_solutionValidationErrorMessage;
			}
		}

		// Token: 0x17003C78 RID: 15480
		// (get) Token: 0x0600C7D1 RID: 51153 RVA: 0x00503C13 File Offset: 0x00501E13
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17003C79 RID: 15481
		// (get) Token: 0x0600C7D2 RID: 51154 RVA: 0x00503C1B File Offset: 0x00501E1B
		// (set) Token: 0x0600C7D3 RID: 51155 RVA: 0x00503C58 File Offset: 0x00501E58
		internal string AppIdentifier
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_appIdentifier) && this.m_eventReceivers.Web.IsAppWeb)
				{
					this.m_appIdentifier = this.m_eventReceivers.Web.OAuthAppId;
				}
				return this.m_appIdentifier;
			}
			set
			{
				this.m_appIdentifier = value;
			}
		}

		// Token: 0x17003C7A RID: 15482
		// (get) Token: 0x0600C7D4 RID: 51156 RVA: 0x00503C61 File Offset: 0x00501E61
		// (set) Token: 0x0600C7D5 RID: 51157 RVA: 0x00503C69 File Offset: 0x00501E69
		[ClientCallableProperty(Name = "ReceiverUrl", SetProperty = false)]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17003C7B RID: 15483
		// (get) Token: 0x0600C7D6 RID: 51158 RVA: 0x00503C74 File Offset: 0x00501E74
		internal string UrlWithAppIdentifier
		{
			get
			{
				string text = this.Url;
				if (!string.IsNullOrEmpty(this.Url) && !string.IsNullOrEmpty(this.AppIdentifier))
				{
					text = new SPFieldUrlValue
					{
						Url = this.Url,
						Description = this.AppIdentifier
					}.ToString();
				}
				return text;
			}
		}

		// Token: 0x17003C7C RID: 15484
		// (get) Token: 0x0600C7D7 RID: 51159 RVA: 0x00503CC8 File Offset: 0x00501EC8
		internal SPWeb ParentWeb
		{
			get
			{
				return this.m_eventReceivers.Web;
			}
		}

		// Token: 0x0600C7D8 RID: 51160 RVA: 0x00503CD8 File Offset: 0x00501ED8
		internal void InvalidateCache(bool isMigration)
		{
			this.m_eventReceivers.SetDirty();
			switch (this.m_hostType)
			{
			case SPEventHostType.Web:
			{
				SPWeb spweb = this.m_eventReceivers.Host as SPWeb;
				if (!isMigration)
				{
					spweb.Webs.SetWebsDataAsDirty();
					return;
				}
				break;
			}
			case SPEventHostType.List:
			{
				SPList splist = this.m_eventReceivers.Host as SPList;
				if (!isMigration)
				{
					splist.Lists.SetListsStateAsDirty();
					return;
				}
				break;
			}
			default:
			{
				ISPEventReceiversHost ispeventReceiversHost = this.m_eventReceivers.Host as ISPEventReceiversHost;
				if (ispeventReceiversHost != null)
				{
					ispeventReceiversHost.DirtyEventReceivers();
				}
				break;
			}
			}
		}

		// Token: 0x0600C7D9 RID: 51161 RVA: 0x00503D64 File Offset: 0x00501F64
		private bool ValidSynchronization()
		{
			bool flag = true;
			if (this.Type < SPEventReceiverType.ItemAdded && this.Synchronization == SPEventReceiverSynchronization.Asynchronous)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAsyncBeforeInvalid", new object[0]);
				throw new InvalidOperationException(@string);
			}
			return flag;
		}

		// Token: 0x0600C7DA RID: 51162 RVA: 0x00503DAC File Offset: 0x00501FAC
		private bool ValidType()
		{
			bool flag = SPEventReceiverType.InvalidReceiver != this.Type;
			if (this.IsExternalListEventReceiver())
			{
				flag = flag && SPExternalListSubscription.IsEventTypeSupported(this.Type);
			}
			if (!flag)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeInvalid", new object[0]);
				throw new InvalidOperationException(@string);
			}
			return flag;
		}

		// Token: 0x0600C7DB RID: 51163 RVA: 0x00503E03 File Offset: 0x00502003
		private bool ValidReceiver()
		{
			return this.ValidRemoteReceiver() || this.ValidLocalReceiver();
		}

		// Token: 0x0600C7DC RID: 51164 RVA: 0x00503E18 File Offset: 0x00502018
		private bool ValidRemoteReceiver()
		{
			return !string.IsNullOrEmpty(this.Url);
		}

		// Token: 0x0600C7DD RID: 51165 RVA: 0x00503E38 File Offset: 0x00502038
		private bool ValidLocalReceiver()
		{
			bool flag = true;
			string text = string.Empty;
			if (this.Assembly == null)
			{
				flag = false;
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAssemblyNameNull", new object[0]);
			}
			else if (this.Class == null)
			{
				flag = false;
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverClassNameNull", new object[0]);
			}
			else if (Guid.Empty == this.SolutionIdInWsp)
			{
				flag = SPEventManager.ValidAssemblyForEvent(this.Type, this.Assembly, this.Class, out text);
			}
			else if (this.Type == SPEventReceiverType.EmailReceived || this.Type == SPEventReceiverType.ContextEvent)
			{
				flag = false;
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverAssemblyNotInGAC", new object[0]);
			}
			if (!flag)
			{
				throw new InvalidOperationException(text);
			}
			return flag;
		}

		// Token: 0x0600C7DE RID: 51166 RVA: 0x00503F00 File Offset: 0x00502100
		private bool ValidContext()
		{
			bool flag = true;
			if (this.m_parentHostId != Guid.Empty && this.m_contextObjectId == Guid.Empty)
			{
				flag = false;
			}
			if (!flag)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverWorkflowContextInvalid", new object[0]);
				throw new InvalidOperationException(@string);
			}
			return flag;
		}

		// Token: 0x0600C7DF RID: 51167 RVA: 0x00503F58 File Offset: 0x00502158
		internal bool IsExternalListEventReceiver()
		{
			if (this.HostType == SPEventHostType.List)
			{
				SPList splist = this.Host as SPList;
				if (splist.HasExternalDataSource)
				{
					return splist.DataSource != null;
				}
			}
			return false;
		}

		// Token: 0x0600C7E0 RID: 51168 RVA: 0x00503F90 File Offset: 0x00502190
		internal bool ValidReceiverFields()
		{
			return this.ValidType() && this.ValidSynchronization() && this.ValidReceiver() && this.ValidContext();
		}

		// Token: 0x0600C7E1 RID: 51169 RVA: 0x00503FB4 File Offset: 0x005021B4
		private void RegisterForSiteOrWebOrList(SPEventReceiverDefinition.Operation operation, bool isMigration)
		{
			SPWeb web = this.m_eventReceivers.Web;
			SPList splist = this.m_eventReceivers.Host as SPList;
			if (operation == SPEventReceiverDefinition.Operation.Insert && this.m_parentHostId != Guid.Empty)
			{
				web.Request.RegisterContextEventReceiver(web.Url, (splist != null) ? splist.InternalName : null, this.NonEmptyId, this.m_name, this.m_siteId, this.m_webId, this.m_parentHostId, (int)this.m_parentHostType, (int)this.Synchronization, (int)this.m_type, this.m_sequenceNumber, this.m_assembly, this.m_class, this.m_data, this.m_filter, this.m_credential, (int)this.m_hostType, this.m_contextItemId, this.m_contextItemUrl, this.m_contextObjectId, this.m_contextType, this.m_contextEventType, this.m_contextId, this.m_contextCollectionId);
			}
			else
			{
				web.Request.RegisterEventReceiver(web.Url, (splist != null) ? splist.InternalName : null, (EventReceiverOperation)operation, this.NonEmptyId, this.m_name, this.m_siteId, (this.m_hostType == SPEventHostType.Site) ? Guid.Empty : this.m_webId, this.m_hostId, (int)this.m_hostType, (int)this.Synchronization, (int)this.m_type, this.m_sequenceNumber, this.UrlWithAppIdentifier, this.m_assembly, this.m_class, this.m_solutionIdInWsp, this.m_data, this.m_filter, this.m_credential, this.m_contextObjectId, this.m_contextType, this.m_contextEventType, this.m_contextId, this.m_contextCollectionId, (int)this.m_urlUse);
			}
			this.InvalidateCache(isMigration);
		}

		// Token: 0x0600C7E2 RID: 51170 RVA: 0x00504158 File Offset: 0x00502358
		private void RegisterForDoc(SPEventReceiverDefinition.Operation operation)
		{
			SPWeb web = this.m_eventReceivers.Web;
			SPFile spfile = this.m_eventReceivers.Host as SPFile;
			StorePath storePath = SPResourcePath.ToStorePath(web.Path);
			web.Request.RegisterDocEventReceiver(storePath, SPResourcePath.ToStorePath(spfile.Path), (EventReceiverOperation)operation, this.NonEmptyId, this.m_name, this.m_siteId, this.m_webId, (int)this.Synchronization, (int)this.m_type, this.m_sequenceNumber, this.m_assembly, this.m_class, this.m_solutionIdInWsp, this.m_data, this.m_filter, this.m_credential);
		}

		// Token: 0x0600C7E3 RID: 51171 RVA: 0x005041F4 File Offset: 0x005023F4
		private void RegisterForContentType(SPEventReceiverDefinition.Operation operation)
		{
			switch (operation)
			{
			case SPEventReceiverDefinition.Operation.Insert:
				this.m_eventReceivers.InsertContentTypeEventReceiver(this);
				return;
			case SPEventReceiverDefinition.Operation.Update:
				this.m_eventReceivers.UpdateContentTypeEventReceiver(this);
				return;
			case SPEventReceiverDefinition.Operation.Delete:
				this.m_eventReceivers.DeleteContentTypeEventReceiver(this);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600C7E4 RID: 51172 RVA: 0x0050423C File Offset: 0x0050243C
		private void Register(SPEventReceiverDefinition.Operation operation, bool isMigration)
		{
			this.PreRegister(operation);
			switch (this.m_hostType)
			{
			case SPEventHostType.Site:
			case SPEventHostType.Web:
			case SPEventHostType.List:
			case SPEventHostType.Workflow:
				this.RegisterForSiteOrWebOrList(operation, isMigration);
				break;
			case SPEventHostType.ListItem:
				this.RegisterForDoc(operation);
				break;
			case SPEventHostType.ContentType:
				this.RegisterForContentType(operation);
				break;
			}
			this.PostRegister(operation, isMigration);
		}

		// Token: 0x0600C7E5 RID: 51173 RVA: 0x00504299 File Offset: 0x00502499
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod]
		public void Update()
		{
			this.UpdateInternal(false);
		}

		// Token: 0x0600C7E6 RID: 51174 RVA: 0x005042A4 File Offset: 0x005024A4
		internal void UpdateInternal(bool isMigration)
		{
			if (this.ValidReceiverFields())
			{
				SPEventReceiverDefinition.Operation operation = ((-1 == this.m_index) ? SPEventReceiverDefinition.Operation.Insert : SPEventReceiverDefinition.Operation.Update);
				this.Register(operation, isMigration);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600C7E7 RID: 51175 RVA: 0x005042D8 File Offset: 0x005024D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete_Client()
		{
			string text = ((SPAppRequestContext.Current == null) ? null : SPAppRequestContext.Current.AppIdentifier);
			if (text != this.m_appIdentifier)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Attempted to delete an event receiver that has a mismatched app identifier. The current request app identifier is {0}. The event receiver app identifier is {1}", new object[]
				{
					string.IsNullOrEmpty(text) ? "<null>" : text,
					string.IsNullOrEmpty(this.m_appIdentifier) ? "<null>" : this.m_appIdentifier
				});
				ULS.SendTraceTag(1107681U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, text2);
				throw new UnauthorizedAccessException();
			}
			this.Delete();
		}

		// Token: 0x0600C7E8 RID: 51176 RVA: 0x0050436E File Offset: 0x0050256E
		public void Delete()
		{
			this.Register(SPEventReceiverDefinition.Operation.Delete, false);
		}

		// Token: 0x0600C7E9 RID: 51177 RVA: 0x00504378 File Offset: 0x00502578
		public void FireContextEvent(SPSite site)
		{
			using (SPItemEventProperties spitemEventProperties = new SPItemEventProperties(site))
			{
				SPEventContext speventContext = new SPEventContext(this.Id, this.ContextType, this.ContextEventType, this.ContextId, this.ContextObjectId, this.ContextCollectionId);
				SPEventManager.RunItemEventReceiverDirect(this.Assembly, this.Class, this.SolutionIdInWsp, spitemEventProperties, speventContext, this.Data, this.SolutionHash, this.SolutionValidatorsHash, this.SolutionValidationErrorUrl, this.SolutionValidationErrorMessage);
			}
		}

		// Token: 0x0600C7EA RID: 51178 RVA: 0x0050440C File Offset: 0x0050260C
		internal static SPEventReceiverSynchronization ParseEventReceiverSynchronization(string strSynchronization)
		{
			SPEventReceiverSynchronization speventReceiverSynchronization;
			if (string.IsNullOrEmpty(strSynchronization))
			{
				speventReceiverSynchronization = SPEventReceiverSynchronization.Default;
			}
			else if (char.IsDigit(strSynchronization, 0))
			{
				speventReceiverSynchronization = (SPEventReceiverSynchronization)int.Parse(strSynchronization, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			else
			{
				speventReceiverSynchronization = (SPEventReceiverSynchronization)Enum.Parse(typeof(SPEventReceiverSynchronization), strSynchronization);
			}
			return speventReceiverSynchronization;
		}

		// Token: 0x0600C7EB RID: 51179 RVA: 0x00504454 File Offset: 0x00502654
		internal static SPSqlCommand GetSqlCommandToAddEventReceivers(IList<SPEventReceiverDefinition> erds, bool dbSupportsUrlUse)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			spsqlCommand.SetQuery("DECLARE @Ret int;");
			foreach (SPEventReceiverDefinition speventReceiverDefinition in erds)
			{
				if (speventReceiverDefinition == null || speventReceiverDefinition.Index >= 0 || !speventReceiverDefinition.ValidReceiverFields())
				{
					throw new ArgumentException();
				}
				spsqlCommand.AppendQuery("\nEXEC @Ret = proc_InsertContextEventReceiver ");
				spsqlCommand.AppendGuid(speventReceiverDefinition.NonEmptyId, true);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.Name, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.SiteId, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.WebId, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ParentHostId, true);
				spsqlCommand.AppendInt((int)speventReceiverDefinition.ParentHostType, true);
				spsqlCommand.AppendInt((int)speventReceiverDefinition.Synchronization, true);
				spsqlCommand.AppendInt((int)speventReceiverDefinition.Type, true);
				spsqlCommand.AppendInt(speventReceiverDefinition.SequenceNumber, true);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.Assembly, true);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.Class, true);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.Data, true, true);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.Filter, true, true);
				spsqlCommand.AppendInt(speventReceiverDefinition.Credential, true);
				spsqlCommand.AppendInt((int)speventReceiverDefinition.HostType, true);
				spsqlCommand.AppendInt(speventReceiverDefinition.ContextItemId, true, true, false);
				spsqlCommand.AppendLiteral(speventReceiverDefinition.ContextItemUrl, true, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ContextType, true, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ContextEventType, true, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ContextId, true, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ContextObjectId, true, true);
				spsqlCommand.AppendGuid(speventReceiverDefinition.ContextCollectionId, dbSupportsUrlUse, true);
				if (dbSupportsUrlUse)
				{
					spsqlCommand.AppendInt((int)speventReceiverDefinition.UrlUse, false, true, false);
				}
				spsqlCommand.AppendQuery("\nIF (@Ret <> 0) BEGIN GOTO CLEANUP; END");
			}
			spsqlCommand.AppendQuery("\nSET @Ret = 0\nCLEANUP:\nSELECT @Ret\n");
			return spsqlCommand;
		}

		// Token: 0x0600C7EC RID: 51180 RVA: 0x00504630 File Offset: 0x00502830
		private void PreRegister(SPEventReceiverDefinition.Operation operation)
		{
			if (this.HostType == SPEventHostType.List)
			{
				SPList splist = this.m_eventReceivers.Host as SPList;
				if (splist != null && this.IsExternalListEventReceiver())
				{
					if (operation == SPEventReceiverDefinition.Operation.Update)
					{
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalListEventReceiverUpdateNotSupported", new object[0]);
						ULS.SendTraceTag(832962U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Update operation is not supported.");
						throw new InvalidOperationException(@string);
					}
					if (operation == SPEventReceiverDefinition.Operation.Delete)
					{
						if (!splist.DoesUserHavePermissions(SPBasePermissions.ManageLists))
						{
							ULS.SendTraceTag(832963U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have enough permissions to perform deletion.");
							throw new UnauthorizedAccessException();
						}
						SPExternalListSubscription.Unsubscribe(splist, this.Id, SPExternalListSubscriberType.EventReceiver);
					}
				}
			}
		}

		// Token: 0x0600C7ED RID: 51181 RVA: 0x005046D8 File Offset: 0x005028D8
		private void PostRegister(SPEventReceiverDefinition.Operation operation, bool isMigration)
		{
			if (this.HostType == SPEventHostType.List)
			{
				SPList splist = this.m_eventReceivers.Host as SPList;
				if (splist != null && this.IsExternalListEventReceiver() && operation == SPEventReceiverDefinition.Operation.Insert)
				{
					SPList splist2 = splist.Lists[splist.ID];
					if (splist2.EventReceivers[this.Id] == null || isMigration)
					{
						return;
					}
					try
					{
						SPExternalListSubscription.Subscribe(splist, this.NonEmptyId, SPExternalListSubscriberType.EventReceiver, this.Type);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(832964U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Subscribe to external system failed. Exception = {0}", new object[] { ex.ToString() });
						this.RegisterForSiteOrWebOrList(SPEventReceiverDefinition.Operation.Delete, isMigration);
						throw;
					}
				}
			}
		}

		// Token: 0x04008105 RID: 33029
		private const int m_newEventReceiverIndex = -1;

		// Token: 0x04008106 RID: 33030
		private const int m_sequenceNumberMinimum = 0;

		// Token: 0x04008107 RID: 33031
		private const int m_sequenceNumberMaximum = 65535;

		// Token: 0x04008108 RID: 33032
		private const int m_sequenceNumberDefault = 10000;

		// Token: 0x04008109 RID: 33033
		private SPEventReceiverDefinitionCollection m_eventReceivers;

		// Token: 0x0400810A RID: 33034
		private int m_index;

		// Token: 0x0400810B RID: 33035
		private Guid m_id = Guid.Empty;

		// Token: 0x0400810C RID: 33036
		[Persisted]
		internal string m_name;

		// Token: 0x0400810D RID: 33037
		private Guid m_siteId = Guid.Empty;

		// Token: 0x0400810E RID: 33038
		private Guid m_webId = Guid.Empty;

		// Token: 0x0400810F RID: 33039
		private Guid m_hostId = Guid.Empty;

		// Token: 0x04008110 RID: 33040
		private SPEventHostType m_hostType;

		// Token: 0x04008111 RID: 33041
		[Persisted]
		internal SPEventReceiverSynchronization m_synchronization;

		// Token: 0x04008112 RID: 33042
		[Persisted]
		internal SPEventReceiverType m_type;

		// Token: 0x04008113 RID: 33043
		[Persisted]
		internal int m_sequenceNumber;

		// Token: 0x04008114 RID: 33044
		[Persisted]
		private string m_url;

		// Token: 0x04008115 RID: 33045
		[Persisted]
		internal string m_assembly;

		// Token: 0x04008116 RID: 33046
		[Persisted]
		internal string m_class;

		// Token: 0x04008117 RID: 33047
		private Guid m_solutionIdInWsp = Guid.Empty;

		// Token: 0x04008118 RID: 33048
		[Persisted]
		internal string m_data;

		// Token: 0x04008119 RID: 33049
		[Persisted]
		internal string m_filter;

		// Token: 0x0400811A RID: 33050
		[Persisted]
		private SPEventReceiverUrlUse m_urlUse;

		// Token: 0x0400811B RID: 33051
		private byte[] m_sourceId;

		// Token: 0x0400811C RID: 33052
		private SPEventReceiverSource m_sourceType;

		// Token: 0x0400811D RID: 33053
		private int m_credential;

		// Token: 0x0400811E RID: 33054
		private Guid m_parentHostId = Guid.Empty;

		// Token: 0x0400811F RID: 33055
		private SPEventHostType m_parentHostType;

		// Token: 0x04008120 RID: 33056
		private Guid m_contextType = Guid.Empty;

		// Token: 0x04008121 RID: 33057
		private Guid m_contextEventType = Guid.Empty;

		// Token: 0x04008122 RID: 33058
		private Guid m_contextId = Guid.Empty;

		// Token: 0x04008123 RID: 33059
		private int m_contextItemId;

		// Token: 0x04008124 RID: 33060
		private string m_contextItemUrl;

		// Token: 0x04008125 RID: 33061
		private Guid m_contextObjectId = Guid.Empty;

		// Token: 0x04008126 RID: 33062
		private Guid m_contextCollectionId = Guid.Empty;

		// Token: 0x04008127 RID: 33063
		private string m_solutionHash;

		// Token: 0x04008128 RID: 33064
		private string m_solutionValidatorsHash;

		// Token: 0x04008129 RID: 33065
		private string m_solutionValidationErrorUrl;

		// Token: 0x0400812A RID: 33066
		private string m_solutionValidationErrorMessage;

		// Token: 0x0400812B RID: 33067
		private Guid m_solutionId = Guid.Empty;

		// Token: 0x0400812C RID: 33068
		private string m_appIdentifier;

		// Token: 0x02001381 RID: 4993
		private enum Operation
		{
			// Token: 0x0400812E RID: 33070
			Insert,
			// Token: 0x0400812F RID: 33071
			Update,
			// Token: 0x04008130 RID: 33072
			Delete
		}
	}
}
