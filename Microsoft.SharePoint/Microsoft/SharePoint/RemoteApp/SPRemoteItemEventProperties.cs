using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001388 RID: 5000
	[DataContract(Name = "RemoteItemEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteItemEventProperties
	{
		// Token: 0x17003C9E RID: 15518
		// (get) Token: 0x0600C86D RID: 51309 RVA: 0x00506145 File Offset: 0x00504345
		// (set) Token: 0x0600C86E RID: 51310 RVA: 0x0050614D File Offset: 0x0050434D
		[DataMember]
		public Dictionary<string, object> AfterProperties
		{
			get
			{
				return this.afterPropertiesField;
			}
			internal set
			{
				this.afterPropertiesField = value;
			}
		}

		// Token: 0x17003C9F RID: 15519
		// (get) Token: 0x0600C86F RID: 51311 RVA: 0x00506156 File Offset: 0x00504356
		// (set) Token: 0x0600C870 RID: 51312 RVA: 0x0050615E File Offset: 0x0050435E
		[DataMember]
		public Dictionary<string, object> BeforeProperties
		{
			get
			{
				return this.beforePropertiesField;
			}
			internal set
			{
				this.beforePropertiesField = value;
			}
		}

		// Token: 0x17003CA0 RID: 15520
		// (get) Token: 0x0600C871 RID: 51313 RVA: 0x00506167 File Offset: 0x00504367
		// (set) Token: 0x0600C872 RID: 51314 RVA: 0x0050616F File Offset: 0x0050436F
		[DataMember]
		public Guid ListId
		{
			get
			{
				return this.listIdField;
			}
			internal set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17003CA1 RID: 15521
		// (get) Token: 0x0600C873 RID: 51315 RVA: 0x00506178 File Offset: 0x00504378
		// (set) Token: 0x0600C874 RID: 51316 RVA: 0x00506180 File Offset: 0x00504380
		[DataMember]
		public int ListItemId
		{
			get
			{
				return this.listItemIdField;
			}
			internal set
			{
				this.listItemIdField = value;
			}
		}

		// Token: 0x17003CA2 RID: 15522
		// (get) Token: 0x0600C875 RID: 51317 RVA: 0x00506189 File Offset: 0x00504389
		// (set) Token: 0x0600C876 RID: 51318 RVA: 0x00506191 File Offset: 0x00504391
		[DataMember]
		public string ListTitle
		{
			get
			{
				return this.listTitleField;
			}
			internal set
			{
				this.listTitleField = value;
			}
		}

		// Token: 0x17003CA3 RID: 15523
		// (get) Token: 0x0600C877 RID: 51319 RVA: 0x0050619A File Offset: 0x0050439A
		// (set) Token: 0x0600C878 RID: 51320 RVA: 0x005061A2 File Offset: 0x005043A2
		[DataMember]
		public string WebUrl
		{
			get
			{
				return this.webUrlField;
			}
			internal set
			{
				this.webUrlField = value;
			}
		}

		// Token: 0x17003CA4 RID: 15524
		// (get) Token: 0x0600C879 RID: 51321 RVA: 0x005061AB File Offset: 0x005043AB
		// (set) Token: 0x0600C87A RID: 51322 RVA: 0x005061B3 File Offset: 0x005043B3
		[DataMember]
		public bool Versionless
		{
			get
			{
				return this.versionlessField;
			}
			internal set
			{
				this.versionlessField = value;
			}
		}

		// Token: 0x17003CA5 RID: 15525
		// (get) Token: 0x0600C87B RID: 51323 RVA: 0x005061BC File Offset: 0x005043BC
		// (set) Token: 0x0600C87C RID: 51324 RVA: 0x005061C4 File Offset: 0x005043C4
		[DataMember]
		public string UserDisplayName
		{
			get
			{
				return this.userDisplayNameField;
			}
			internal set
			{
				this.userDisplayNameField = value;
			}
		}

		// Token: 0x17003CA6 RID: 15526
		// (get) Token: 0x0600C87D RID: 51325 RVA: 0x005061CD File Offset: 0x005043CD
		// (set) Token: 0x0600C87E RID: 51326 RVA: 0x005061D5 File Offset: 0x005043D5
		[DataMember]
		public string UserLoginName
		{
			get
			{
				return this.userLoginNameField;
			}
			internal set
			{
				this.userLoginNameField = value;
			}
		}

		// Token: 0x17003CA7 RID: 15527
		// (get) Token: 0x0600C87F RID: 51327 RVA: 0x005061DE File Offset: 0x005043DE
		// (set) Token: 0x0600C880 RID: 51328 RVA: 0x005061E6 File Offset: 0x005043E6
		[DataMember]
		public bool IsBackgroundSave
		{
			get
			{
				return this.isBackgroundSaveField;
			}
			internal set
			{
				this.isBackgroundSaveField = value;
			}
		}

		// Token: 0x17003CA8 RID: 15528
		// (get) Token: 0x0600C881 RID: 51329 RVA: 0x005061EF File Offset: 0x005043EF
		// (set) Token: 0x0600C882 RID: 51330 RVA: 0x005061F7 File Offset: 0x005043F7
		[DataMember]
		public int CurrentUserId
		{
			get
			{
				return this.currentUserIdField;
			}
			internal set
			{
				this.currentUserIdField = value;
			}
		}

		// Token: 0x17003CA9 RID: 15529
		// (get) Token: 0x0600C883 RID: 51331 RVA: 0x00506200 File Offset: 0x00504400
		// (set) Token: 0x0600C884 RID: 51332 RVA: 0x00506208 File Offset: 0x00504408
		[DataMember]
		public string BeforeUrl
		{
			get
			{
				return this.beforeUrlField;
			}
			internal set
			{
				this.beforeUrlField = value;
			}
		}

		// Token: 0x17003CAA RID: 15530
		// (get) Token: 0x0600C885 RID: 51333 RVA: 0x00506211 File Offset: 0x00504411
		// (set) Token: 0x0600C886 RID: 51334 RVA: 0x00506219 File Offset: 0x00504419
		[DataMember]
		public string AfterUrl
		{
			get
			{
				return this.afterUrlField;
			}
			internal set
			{
				this.afterUrlField = value;
			}
		}

		// Token: 0x17003CAB RID: 15531
		// (get) Token: 0x0600C887 RID: 51335 RVA: 0x00506222 File Offset: 0x00504422
		// (set) Token: 0x0600C888 RID: 51336 RVA: 0x0050622A File Offset: 0x0050442A
		[DataMember]
		public byte[] ExternalNotificationMessage
		{
			get
			{
				return this.externalNotificationMessage;
			}
			internal set
			{
				this.externalNotificationMessage = value;
			}
		}

		// Token: 0x04008156 RID: 33110
		private Dictionary<string, object> afterPropertiesField;

		// Token: 0x04008157 RID: 33111
		private Dictionary<string, object> beforePropertiesField;

		// Token: 0x04008158 RID: 33112
		private Guid listIdField;

		// Token: 0x04008159 RID: 33113
		private int listItemIdField;

		// Token: 0x0400815A RID: 33114
		private string listTitleField;

		// Token: 0x0400815B RID: 33115
		private string webUrlField;

		// Token: 0x0400815C RID: 33116
		private bool versionlessField;

		// Token: 0x0400815D RID: 33117
		private string userDisplayNameField;

		// Token: 0x0400815E RID: 33118
		private string userLoginNameField;

		// Token: 0x0400815F RID: 33119
		private bool isBackgroundSaveField;

		// Token: 0x04008160 RID: 33120
		private int currentUserIdField;

		// Token: 0x04008161 RID: 33121
		private string beforeUrlField;

		// Token: 0x04008162 RID: 33122
		private string afterUrlField;

		// Token: 0x04008163 RID: 33123
		private byte[] externalNotificationMessage;
	}
}
