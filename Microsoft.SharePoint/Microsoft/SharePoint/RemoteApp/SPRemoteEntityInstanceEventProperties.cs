using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138E RID: 5006
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RemoteEntityEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteEntityInstanceEventProperties
	{
		// Token: 0x17003CCD RID: 15565
		// (get) Token: 0x0600C8D0 RID: 51408 RVA: 0x00506599 File Offset: 0x00504799
		// (set) Token: 0x0600C8D1 RID: 51409 RVA: 0x005065A1 File Offset: 0x005047A1
		[DataMember]
		public string EntityName
		{
			get
			{
				return this.EntityNameField;
			}
			internal set
			{
				this.EntityNameField = value;
			}
		}

		// Token: 0x17003CCE RID: 15566
		// (get) Token: 0x0600C8D2 RID: 51410 RVA: 0x005065AA File Offset: 0x005047AA
		// (set) Token: 0x0600C8D3 RID: 51411 RVA: 0x005065B2 File Offset: 0x005047B2
		[DataMember]
		public string EntityNamespace
		{
			get
			{
				return this.EntityNamespaceField;
			}
			internal set
			{
				this.EntityNamespaceField = value;
			}
		}

		// Token: 0x17003CCF RID: 15567
		// (get) Token: 0x0600C8D4 RID: 51412 RVA: 0x005065BB File Offset: 0x005047BB
		// (set) Token: 0x0600C8D5 RID: 51413 RVA: 0x005065C3 File Offset: 0x005047C3
		[DataMember]
		public string NotificationContext
		{
			get
			{
				return this.NotificationContextField;
			}
			internal set
			{
				this.NotificationContextField = value;
			}
		}

		// Token: 0x17003CD0 RID: 15568
		// (get) Token: 0x0600C8D6 RID: 51414 RVA: 0x005065CC File Offset: 0x005047CC
		// (set) Token: 0x0600C8D7 RID: 51415 RVA: 0x005065D4 File Offset: 0x005047D4
		[DataMember]
		public string LobSystemInstanceName
		{
			get
			{
				return this.LobSystemInstanceNameField;
			}
			internal set
			{
				this.LobSystemInstanceNameField = value;
			}
		}

		// Token: 0x17003CD1 RID: 15569
		// (get) Token: 0x0600C8D8 RID: 51416 RVA: 0x005065DD File Offset: 0x005047DD
		// (set) Token: 0x0600C8D9 RID: 51417 RVA: 0x005065E5 File Offset: 0x005047E5
		[DataMember]
		public byte[] NotificationMessage
		{
			get
			{
				return this.NotificationMessageField;
			}
			internal set
			{
				this.NotificationMessageField = value;
			}
		}

		// Token: 0x040081CC RID: 33228
		private string EntityNameField;

		// Token: 0x040081CD RID: 33229
		private string EntityNamespaceField;

		// Token: 0x040081CE RID: 33230
		private string NotificationContextField;

		// Token: 0x040081CF RID: 33231
		private string LobSystemInstanceNameField;

		// Token: 0x040081D0 RID: 33232
		private byte[] NotificationMessageField;
	}
}
