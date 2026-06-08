using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138B RID: 5003
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[DataContract(Name = "RemoteSecurityEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteSecurityEventProperties
	{
		// Token: 0x0600C8A0 RID: 51360 RVA: 0x005062F8 File Offset: 0x005044F8
		public SPRemoteSecurityEventProperties(SPSecurityEventProperties properties)
		{
			this.UserDisplayName = properties.UserDisplayName;
			this.UserLoginName = properties.UserLoginName;
			this.WebId = properties.WebId;
			this.WebFullUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebFullPath);
			this.GroupName = properties.GroupName;
			this.GroupId = properties.GroupId;
			this.GroupOwnerId = properties.GroupOwnerId;
			this.GroupNewOwnerId = properties.GroupNewOwnerId;
			this.GroupUserId = properties.GroupUserId;
			this.GroupUserLoginName = properties.GroupUserLoginName;
			this.RoleDefinitionName = properties.RoleDefinitionName;
			this.RoleDefinitionPermissions = (ulong)properties.RoleDefinitionPermissions;
			this.RoleDefinitionId = properties.RoleDefinitionId;
			this.ObjectType = (int)properties.ObjectType;
			this.ScopeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.ScopePath);
			this.PrincipalId = properties.PrincipalId;
		}

		// Token: 0x17003CB6 RID: 15542
		// (get) Token: 0x0600C8A1 RID: 51361 RVA: 0x005063D5 File Offset: 0x005045D5
		// (set) Token: 0x0600C8A2 RID: 51362 RVA: 0x005063DD File Offset: 0x005045DD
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

		// Token: 0x17003CB7 RID: 15543
		// (get) Token: 0x0600C8A3 RID: 51363 RVA: 0x005063E6 File Offset: 0x005045E6
		// (set) Token: 0x0600C8A4 RID: 51364 RVA: 0x005063EE File Offset: 0x005045EE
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

		// Token: 0x17003CB8 RID: 15544
		// (get) Token: 0x0600C8A5 RID: 51365 RVA: 0x005063F7 File Offset: 0x005045F7
		// (set) Token: 0x0600C8A6 RID: 51366 RVA: 0x005063FF File Offset: 0x005045FF
		[DataMember]
		public Guid WebId
		{
			get
			{
				return this.webIdField;
			}
			internal set
			{
				this.webIdField = value;
			}
		}

		// Token: 0x17003CB9 RID: 15545
		// (get) Token: 0x0600C8A7 RID: 51367 RVA: 0x00506408 File Offset: 0x00504608
		// (set) Token: 0x0600C8A8 RID: 51368 RVA: 0x00506410 File Offset: 0x00504610
		[DataMember]
		public string WebFullUrl
		{
			get
			{
				return this.webFullUrlField;
			}
			internal set
			{
				this.webFullUrlField = value;
			}
		}

		// Token: 0x17003CBA RID: 15546
		// (get) Token: 0x0600C8A9 RID: 51369 RVA: 0x00506419 File Offset: 0x00504619
		// (set) Token: 0x0600C8AA RID: 51370 RVA: 0x00506421 File Offset: 0x00504621
		[DataMember]
		public string GroupName
		{
			get
			{
				return this.groupNameField;
			}
			internal set
			{
				this.groupNameField = value;
			}
		}

		// Token: 0x17003CBB RID: 15547
		// (get) Token: 0x0600C8AB RID: 51371 RVA: 0x0050642A File Offset: 0x0050462A
		// (set) Token: 0x0600C8AC RID: 51372 RVA: 0x00506432 File Offset: 0x00504632
		[DataMember]
		public int GroupId
		{
			get
			{
				return this.groupIdField;
			}
			internal set
			{
				this.groupIdField = value;
			}
		}

		// Token: 0x17003CBC RID: 15548
		// (get) Token: 0x0600C8AD RID: 51373 RVA: 0x0050643B File Offset: 0x0050463B
		// (set) Token: 0x0600C8AE RID: 51374 RVA: 0x00506443 File Offset: 0x00504643
		[DataMember]
		public int GroupOwnerId
		{
			get
			{
				return this.groupOwnerIdField;
			}
			internal set
			{
				this.groupOwnerIdField = value;
			}
		}

		// Token: 0x17003CBD RID: 15549
		// (get) Token: 0x0600C8AF RID: 51375 RVA: 0x0050644C File Offset: 0x0050464C
		// (set) Token: 0x0600C8B0 RID: 51376 RVA: 0x00506454 File Offset: 0x00504654
		[DataMember]
		public int GroupNewOwnerId
		{
			get
			{
				return this.groupNewOwnerIdField;
			}
			internal set
			{
				this.groupNewOwnerIdField = value;
			}
		}

		// Token: 0x17003CBE RID: 15550
		// (get) Token: 0x0600C8B1 RID: 51377 RVA: 0x0050645D File Offset: 0x0050465D
		// (set) Token: 0x0600C8B2 RID: 51378 RVA: 0x00506465 File Offset: 0x00504665
		[DataMember]
		public int GroupUserId
		{
			get
			{
				return this.groupUserIdField;
			}
			internal set
			{
				this.groupUserIdField = value;
			}
		}

		// Token: 0x17003CBF RID: 15551
		// (get) Token: 0x0600C8B3 RID: 51379 RVA: 0x0050646E File Offset: 0x0050466E
		// (set) Token: 0x0600C8B4 RID: 51380 RVA: 0x00506476 File Offset: 0x00504676
		[DataMember]
		public string GroupUserLoginName
		{
			get
			{
				return this.groupUserLoginNameField;
			}
			internal set
			{
				this.groupUserLoginNameField = value;
			}
		}

		// Token: 0x17003CC0 RID: 15552
		// (get) Token: 0x0600C8B5 RID: 51381 RVA: 0x0050647F File Offset: 0x0050467F
		// (set) Token: 0x0600C8B6 RID: 51382 RVA: 0x00506487 File Offset: 0x00504687
		[DataMember]
		public string RoleDefinitionName
		{
			get
			{
				return this.roleDefinitionNameField;
			}
			internal set
			{
				this.roleDefinitionNameField = value;
			}
		}

		// Token: 0x17003CC1 RID: 15553
		// (get) Token: 0x0600C8B7 RID: 51383 RVA: 0x00506490 File Offset: 0x00504690
		// (set) Token: 0x0600C8B8 RID: 51384 RVA: 0x00506498 File Offset: 0x00504698
		[DataMember]
		public ulong RoleDefinitionPermissions
		{
			get
			{
				return this.roleDefinitionPermissionsField;
			}
			internal set
			{
				this.roleDefinitionPermissionsField = value;
			}
		}

		// Token: 0x17003CC2 RID: 15554
		// (get) Token: 0x0600C8B9 RID: 51385 RVA: 0x005064A1 File Offset: 0x005046A1
		// (set) Token: 0x0600C8BA RID: 51386 RVA: 0x005064A9 File Offset: 0x005046A9
		[DataMember]
		public int RoleDefinitionId
		{
			get
			{
				return this.roleDefinitionIdField;
			}
			internal set
			{
				this.roleDefinitionIdField = value;
			}
		}

		// Token: 0x17003CC3 RID: 15555
		// (get) Token: 0x0600C8BB RID: 51387 RVA: 0x005064B2 File Offset: 0x005046B2
		// (set) Token: 0x0600C8BC RID: 51388 RVA: 0x005064BA File Offset: 0x005046BA
		[DataMember]
		public int ObjectType
		{
			get
			{
				return this.objectTypeField;
			}
			internal set
			{
				this.objectTypeField = value;
			}
		}

		// Token: 0x17003CC4 RID: 15556
		// (get) Token: 0x0600C8BD RID: 51389 RVA: 0x005064C3 File Offset: 0x005046C3
		// (set) Token: 0x0600C8BE RID: 51390 RVA: 0x005064CB File Offset: 0x005046CB
		[DataMember]
		public string ScopeUrl
		{
			get
			{
				return this.scopeUrlField;
			}
			internal set
			{
				this.scopeUrlField = value;
			}
		}

		// Token: 0x17003CC5 RID: 15557
		// (get) Token: 0x0600C8BF RID: 51391 RVA: 0x005064D4 File Offset: 0x005046D4
		// (set) Token: 0x0600C8C0 RID: 51392 RVA: 0x005064DC File Offset: 0x005046DC
		[DataMember]
		public int PrincipalId
		{
			get
			{
				return this.principalIdField;
			}
			internal set
			{
				this.principalIdField = value;
			}
		}

		// Token: 0x0400816E RID: 33134
		private string userDisplayNameField;

		// Token: 0x0400816F RID: 33135
		private string userLoginNameField;

		// Token: 0x04008170 RID: 33136
		private Guid webIdField;

		// Token: 0x04008171 RID: 33137
		private string webFullUrlField;

		// Token: 0x04008172 RID: 33138
		private string groupNameField;

		// Token: 0x04008173 RID: 33139
		private int groupIdField;

		// Token: 0x04008174 RID: 33140
		private int groupOwnerIdField;

		// Token: 0x04008175 RID: 33141
		private int groupNewOwnerIdField;

		// Token: 0x04008176 RID: 33142
		private int groupUserIdField;

		// Token: 0x04008177 RID: 33143
		private string groupUserLoginNameField;

		// Token: 0x04008178 RID: 33144
		private string roleDefinitionNameField;

		// Token: 0x04008179 RID: 33145
		private ulong roleDefinitionPermissionsField;

		// Token: 0x0400817A RID: 33146
		private int roleDefinitionIdField;

		// Token: 0x0400817B RID: 33147
		private int objectTypeField;

		// Token: 0x0400817C RID: 33148
		private string scopeUrlField;

		// Token: 0x0400817D RID: 33149
		private int principalIdField;
	}
}
