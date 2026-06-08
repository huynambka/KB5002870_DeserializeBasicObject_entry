using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001386 RID: 4998
	[DataContract(Name = "RemoteEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteEventProperties
	{
		// Token: 0x0600C852 RID: 51282 RVA: 0x00505FC4 File Offset: 0x005041C4
		public SPRemoteEventProperties()
		{
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			this.CorrelationId = ((spmonitoredScope == null) ? Guid.Empty : spmonitoredScope.Id);
			this.ContextToken = "";
			this.CultureLCID = Thread.CurrentThread.CurrentCulture.LCID;
			this.UICultureLCID = Thread.CurrentThread.CurrentUICulture.LCID;
			this.ErrorCode = "";
			this.ErrorMessage = "";
			this.ItemEventProperties = null;
			this.ListEventProperties = null;
			this.WebEventProperties = null;
			this.SecurityEventProperties = null;
			this.AppEventProperties = null;
			this.EntityInstanceEventProperties = null;
		}

		// Token: 0x17003C91 RID: 15505
		// (get) Token: 0x0600C853 RID: 51283 RVA: 0x00506068 File Offset: 0x00504268
		// (set) Token: 0x0600C854 RID: 51284 RVA: 0x00506070 File Offset: 0x00504270
		[DataMember]
		public SPRemoteEventType EventType
		{
			get
			{
				return this.eventTypeField;
			}
			internal set
			{
				this.eventTypeField = value;
			}
		}

		// Token: 0x17003C92 RID: 15506
		// (get) Token: 0x0600C855 RID: 51285 RVA: 0x00506079 File Offset: 0x00504279
		// (set) Token: 0x0600C856 RID: 51286 RVA: 0x00506081 File Offset: 0x00504281
		[DataMember]
		public Guid CorrelationId
		{
			get
			{
				return this.correlationIdField;
			}
			internal set
			{
				this.correlationIdField = value;
			}
		}

		// Token: 0x17003C93 RID: 15507
		// (get) Token: 0x0600C857 RID: 51287 RVA: 0x0050608A File Offset: 0x0050428A
		// (set) Token: 0x0600C858 RID: 51288 RVA: 0x00506092 File Offset: 0x00504292
		[DataMember]
		public string ContextToken
		{
			get
			{
				return this.contextTokenField;
			}
			internal set
			{
				this.contextTokenField = value;
			}
		}

		// Token: 0x17003C94 RID: 15508
		// (get) Token: 0x0600C859 RID: 51289 RVA: 0x0050609B File Offset: 0x0050429B
		// (set) Token: 0x0600C85A RID: 51290 RVA: 0x005060A3 File Offset: 0x005042A3
		[DataMember]
		public int CultureLCID
		{
			get
			{
				return this.cultureLcidField;
			}
			internal set
			{
				this.cultureLcidField = value;
			}
		}

		// Token: 0x17003C95 RID: 15509
		// (get) Token: 0x0600C85B RID: 51291 RVA: 0x005060AC File Offset: 0x005042AC
		// (set) Token: 0x0600C85C RID: 51292 RVA: 0x005060B4 File Offset: 0x005042B4
		[DataMember]
		public int UICultureLCID
		{
			get
			{
				return this.uiCultureLcidField;
			}
			internal set
			{
				this.uiCultureLcidField = value;
			}
		}

		// Token: 0x17003C96 RID: 15510
		// (get) Token: 0x0600C85D RID: 51293 RVA: 0x005060BD File Offset: 0x005042BD
		// (set) Token: 0x0600C85E RID: 51294 RVA: 0x005060C5 File Offset: 0x005042C5
		[DataMember]
		public string ErrorCode
		{
			get
			{
				return this.errorCodeField;
			}
			internal set
			{
				this.errorCodeField = value;
			}
		}

		// Token: 0x17003C97 RID: 15511
		// (get) Token: 0x0600C85F RID: 51295 RVA: 0x005060CE File Offset: 0x005042CE
		// (set) Token: 0x0600C860 RID: 51296 RVA: 0x005060D6 File Offset: 0x005042D6
		[DataMember]
		public string ErrorMessage
		{
			get
			{
				return this.errorMessageField;
			}
			internal set
			{
				this.errorMessageField = value;
			}
		}

		// Token: 0x17003C98 RID: 15512
		// (get) Token: 0x0600C861 RID: 51297 RVA: 0x005060DF File Offset: 0x005042DF
		// (set) Token: 0x0600C862 RID: 51298 RVA: 0x005060E7 File Offset: 0x005042E7
		[DataMember]
		public SPRemoteItemEventProperties ItemEventProperties
		{
			get
			{
				return this.itemEventPropertiesField;
			}
			internal set
			{
				this.itemEventPropertiesField = value;
			}
		}

		// Token: 0x17003C99 RID: 15513
		// (get) Token: 0x0600C863 RID: 51299 RVA: 0x005060F0 File Offset: 0x005042F0
		// (set) Token: 0x0600C864 RID: 51300 RVA: 0x005060F8 File Offset: 0x005042F8
		[DataMember]
		public SPRemoteListEventProperties ListEventProperties
		{
			get
			{
				return this.listEventPropertiesField;
			}
			internal set
			{
				this.listEventPropertiesField = value;
			}
		}

		// Token: 0x17003C9A RID: 15514
		// (get) Token: 0x0600C865 RID: 51301 RVA: 0x00506101 File Offset: 0x00504301
		// (set) Token: 0x0600C866 RID: 51302 RVA: 0x00506109 File Offset: 0x00504309
		[DataMember]
		public SPRemoteWebEventProperties WebEventProperties
		{
			get
			{
				return this.webEventPropertiesField;
			}
			internal set
			{
				this.webEventPropertiesField = value;
			}
		}

		// Token: 0x17003C9B RID: 15515
		// (get) Token: 0x0600C867 RID: 51303 RVA: 0x00506112 File Offset: 0x00504312
		// (set) Token: 0x0600C868 RID: 51304 RVA: 0x0050611A File Offset: 0x0050431A
		[DataMember]
		public SPRemoteSecurityEventProperties SecurityEventProperties
		{
			get
			{
				return this.securityEventPropertiesField;
			}
			internal set
			{
				this.securityEventPropertiesField = value;
			}
		}

		// Token: 0x17003C9C RID: 15516
		// (get) Token: 0x0600C869 RID: 51305 RVA: 0x00506123 File Offset: 0x00504323
		// (set) Token: 0x0600C86A RID: 51306 RVA: 0x0050612B File Offset: 0x0050432B
		[DataMember]
		public SPRemoteAppEventProperties AppEventProperties
		{
			get
			{
				return this.appEventPropertiesField;
			}
			internal set
			{
				this.appEventPropertiesField = value;
			}
		}

		// Token: 0x17003C9D RID: 15517
		// (get) Token: 0x0600C86B RID: 51307 RVA: 0x00506134 File Offset: 0x00504334
		// (set) Token: 0x0600C86C RID: 51308 RVA: 0x0050613C File Offset: 0x0050433C
		[DataMember]
		public SPRemoteEntityInstanceEventProperties EntityInstanceEventProperties
		{
			get
			{
				return this.entityInstanceEventPropertiesField;
			}
			set
			{
				this.entityInstanceEventPropertiesField = value;
			}
		}

		// Token: 0x04008146 RID: 33094
		private SPRemoteEventType eventTypeField;

		// Token: 0x04008147 RID: 33095
		private Guid correlationIdField;

		// Token: 0x04008148 RID: 33096
		private string contextTokenField;

		// Token: 0x04008149 RID: 33097
		private int cultureLcidField;

		// Token: 0x0400814A RID: 33098
		private int uiCultureLcidField;

		// Token: 0x0400814B RID: 33099
		private string errorCodeField;

		// Token: 0x0400814C RID: 33100
		private string errorMessageField;

		// Token: 0x0400814D RID: 33101
		private SPRemoteItemEventProperties itemEventPropertiesField;

		// Token: 0x0400814E RID: 33102
		private SPRemoteListEventProperties listEventPropertiesField;

		// Token: 0x0400814F RID: 33103
		private SPRemoteWebEventProperties webEventPropertiesField;

		// Token: 0x04008150 RID: 33104
		private SPRemoteSecurityEventProperties securityEventPropertiesField;

		// Token: 0x04008151 RID: 33105
		private SPRemoteAppEventProperties appEventPropertiesField;

		// Token: 0x04008152 RID: 33106
		private SPRemoteEntityInstanceEventProperties entityInstanceEventPropertiesField;
	}
}
