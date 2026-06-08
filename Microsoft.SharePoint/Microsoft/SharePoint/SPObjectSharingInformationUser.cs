using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E88 RID: 7816
	[ClientCallableType(ServerTypeId = "F7B7FE66-58A7-4843-882D-99AF0D97992B", Name = "ObjectSharingInformationUser")]
	public class SPObjectSharingInformationUser
	{
		// Token: 0x060134E6 RID: 79078 RVA: 0x00767920 File Offset: 0x00765B20
		public SPObjectSharingInformationUser()
		{
		}

		// Token: 0x060134E7 RID: 79079 RVA: 0x00767928 File Offset: 0x00765B28
		internal SPObjectSharingInformationUser(SPUser user)
		{
			this.User = user;
			this.Principal = user;
			this.ID = user.ID;
			this.Name = user.Name;
			this.Email = user.Email;
			this.LoginName = user.LoginName;
			this.Picture = string.Empty;
			this.JobTitle = string.Empty;
			this.Department = string.Empty;
			this.SipAddress = string.Empty;
			this.HasEditPermission = false;
			this.HasReviewPermission = false;
			this.HasViewPermission = false;
			this.CustomRoleNames = string.Empty;
			this.IsSiteAdmin = false;
			this.IsDomainGroup = false;
			this.IsExternalUser = this.User.IsShareByEmailGuestUser;
		}

		// Token: 0x060134E8 RID: 79080 RVA: 0x007679E4 File Offset: 0x00765BE4
		internal SPObjectSharingInformationUser(SPPrincipal principal)
		{
			this.User = principal as SPUser;
			this.Principal = principal;
			this.ID = principal.ID;
			this.Name = principal.Name;
			this.Email = ((this.User == null) ? string.Empty : this.User.Email);
			this.LoginName = principal.LoginName;
			this.Picture = string.Empty;
			this.JobTitle = string.Empty;
			this.Department = string.Empty;
			this.SipAddress = string.Empty;
			this.HasEditPermission = false;
			this.HasViewPermission = false;
			this.CustomRoleNames = string.Empty;
			this.IsSiteAdmin = false;
			this.IsDomainGroup = false;
			this.IsExternalUser = this.User != null && this.User.IsShareByEmailGuestUser;
		}

		// Token: 0x17005DAE RID: 23982
		// (get) Token: 0x060134E9 RID: 79081 RVA: 0x00767ABD File Offset: 0x00765CBD
		// (set) Token: 0x060134EA RID: 79082 RVA: 0x00767AC5 File Offset: 0x00765CC5
		[ClientCallableProperty(SetProperty = false)]
		public SPUser User { get; internal set; }

		// Token: 0x17005DAF RID: 23983
		// (get) Token: 0x060134EB RID: 79083 RVA: 0x00767ACE File Offset: 0x00765CCE
		// (set) Token: 0x060134EC RID: 79084 RVA: 0x00767AD6 File Offset: 0x00765CD6
		[ClientCallableProperty(SetProperty = false)]
		public SPPrincipal Principal { get; internal set; }

		// Token: 0x17005DB0 RID: 23984
		// (get) Token: 0x060134ED RID: 79085 RVA: 0x00767ADF File Offset: 0x00765CDF
		// (set) Token: 0x060134EE RID: 79086 RVA: 0x00767AE7 File Offset: 0x00765CE7
		[ClientCallableProperty(SetProperty = false, Name = "Id")]
		public int ID { get; internal set; }

		// Token: 0x17005DB1 RID: 23985
		// (get) Token: 0x060134EF RID: 79087 RVA: 0x00767AF0 File Offset: 0x00765CF0
		// (set) Token: 0x060134F0 RID: 79088 RVA: 0x00767AF8 File Offset: 0x00765CF8
		[ClientCallableProperty(SetProperty = false)]
		public string Name { get; internal set; }

		// Token: 0x17005DB2 RID: 23986
		// (get) Token: 0x060134F1 RID: 79089 RVA: 0x00767B01 File Offset: 0x00765D01
		// (set) Token: 0x060134F2 RID: 79090 RVA: 0x00767B09 File Offset: 0x00765D09
		[ClientCallableProperty(SetProperty = false)]
		public string Email { get; internal set; }

		// Token: 0x17005DB3 RID: 23987
		// (get) Token: 0x060134F3 RID: 79091 RVA: 0x00767B12 File Offset: 0x00765D12
		// (set) Token: 0x060134F4 RID: 79092 RVA: 0x00767B1A File Offset: 0x00765D1A
		[ClientCallableProperty(SetProperty = false)]
		public string LoginName { get; internal set; }

		// Token: 0x17005DB4 RID: 23988
		// (get) Token: 0x060134F5 RID: 79093 RVA: 0x00767B23 File Offset: 0x00765D23
		// (set) Token: 0x060134F6 RID: 79094 RVA: 0x00767B2B File Offset: 0x00765D2B
		[ClientCallableProperty(SetProperty = false)]
		public string Picture { get; internal set; }

		// Token: 0x17005DB5 RID: 23989
		// (get) Token: 0x060134F7 RID: 79095 RVA: 0x00767B34 File Offset: 0x00765D34
		// (set) Token: 0x060134F8 RID: 79096 RVA: 0x00767B3C File Offset: 0x00765D3C
		[ClientCallableProperty(SetProperty = false)]
		public string JobTitle { get; internal set; }

		// Token: 0x17005DB6 RID: 23990
		// (get) Token: 0x060134F9 RID: 79097 RVA: 0x00767B45 File Offset: 0x00765D45
		// (set) Token: 0x060134FA RID: 79098 RVA: 0x00767B4D File Offset: 0x00765D4D
		[ClientCallableProperty(SetProperty = false)]
		public string Department { get; internal set; }

		// Token: 0x17005DB7 RID: 23991
		// (get) Token: 0x060134FB RID: 79099 RVA: 0x00767B56 File Offset: 0x00765D56
		// (set) Token: 0x060134FC RID: 79100 RVA: 0x00767B5E File Offset: 0x00765D5E
		[ClientCallableProperty(SetProperty = false)]
		public string SipAddress { get; internal set; }

		// Token: 0x17005DB8 RID: 23992
		// (get) Token: 0x060134FD RID: 79101 RVA: 0x00767B67 File Offset: 0x00765D67
		// (set) Token: 0x060134FE RID: 79102 RVA: 0x00767B6F File Offset: 0x00765D6F
		[ClientCallableProperty(SetProperty = false)]
		public bool HasEditPermission { get; internal set; }

		// Token: 0x17005DB9 RID: 23993
		// (get) Token: 0x060134FF RID: 79103 RVA: 0x00767B78 File Offset: 0x00765D78
		// (set) Token: 0x06013500 RID: 79104 RVA: 0x00767B80 File Offset: 0x00765D80
		[ClientCallableProperty(SetProperty = false)]
		public bool HasReviewPermission { get; internal set; }

		// Token: 0x17005DBA RID: 23994
		// (get) Token: 0x06013501 RID: 79105 RVA: 0x00767B89 File Offset: 0x00765D89
		// (set) Token: 0x06013502 RID: 79106 RVA: 0x00767B91 File Offset: 0x00765D91
		[ClientCallableProperty(SetProperty = false)]
		public bool HasViewPermission { get; internal set; }

		// Token: 0x17005DBB RID: 23995
		// (get) Token: 0x06013503 RID: 79107 RVA: 0x00767B9A File Offset: 0x00765D9A
		// (set) Token: 0x06013504 RID: 79108 RVA: 0x00767BA2 File Offset: 0x00765DA2
		[ClientCallableProperty(SetProperty = false)]
		public string CustomRoleNames { get; internal set; }

		// Token: 0x17005DBC RID: 23996
		// (get) Token: 0x06013505 RID: 79109 RVA: 0x00767BAB File Offset: 0x00765DAB
		// (set) Token: 0x06013506 RID: 79110 RVA: 0x00767BB3 File Offset: 0x00765DB3
		[ClientCallableProperty(SetProperty = false)]
		public bool IsSiteAdmin { get; internal set; }

		// Token: 0x17005DBD RID: 23997
		// (get) Token: 0x06013507 RID: 79111 RVA: 0x00767BBC File Offset: 0x00765DBC
		// (set) Token: 0x06013508 RID: 79112 RVA: 0x00767BC4 File Offset: 0x00765DC4
		[ClientCallableProperty(SetProperty = false)]
		public bool IsDomainGroup { get; internal set; }

		// Token: 0x17005DBE RID: 23998
		// (get) Token: 0x06013509 RID: 79113 RVA: 0x00767BCD File Offset: 0x00765DCD
		// (set) Token: 0x0601350A RID: 79114 RVA: 0x00767BD5 File Offset: 0x00765DD5
		[ClientCallableProperty(SetProperty = false)]
		public bool IsMemberOfGroup { get; internal set; }

		// Token: 0x17005DBF RID: 23999
		// (get) Token: 0x0601350B RID: 79115 RVA: 0x00767BDE File Offset: 0x00765DDE
		// (set) Token: 0x0601350C RID: 79116 RVA: 0x00767BE6 File Offset: 0x00765DE6
		[ClientCallableProperty(SetProperty = false)]
		public bool IsExternalUser { get; internal set; }
	}
}
