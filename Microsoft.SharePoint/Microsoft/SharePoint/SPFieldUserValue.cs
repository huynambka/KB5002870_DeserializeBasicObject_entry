using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141F RID: 5151
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldUserValue", ServerTypeId = "c956ab54-16bd-4c18-89d2-996f57282a6f", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldUserValue : SPFieldLookupValue
	{
		// Token: 0x0600CECA RID: 52938 RVA: 0x00529605 File Offset: 0x00527805
		public SPFieldUserValue()
		{
		}

		// Token: 0x0600CECB RID: 52939 RVA: 0x0052960D File Offset: 0x0052780D
		public SPFieldUserValue(SPWeb web)
		{
			this.m_web = web;
		}

		// Token: 0x0600CECC RID: 52940 RVA: 0x0052961C File Offset: 0x0052781C
		public SPFieldUserValue(SPWeb web, string fieldValue)
			: base(fieldValue)
		{
			this.m_web = web;
		}

		// Token: 0x0600CECD RID: 52941 RVA: 0x0052962C File Offset: 0x0052782C
		public SPFieldUserValue(SPWeb web, int lookupId, string lookupValue)
			: base(lookupId, lookupValue)
		{
			this.m_web = web;
		}

		// Token: 0x17003EB0 RID: 16048
		// (get) Token: 0x0600CECE RID: 52942 RVA: 0x0052963D File Offset: 0x0052783D
		[ClientCallable]
		public override string LookupValue
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return "***";
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return base.LookupValue;
			}
		}

		// Token: 0x17003EB1 RID: 16049
		// (get) Token: 0x0600CECF RID: 52943 RVA: 0x00529661 File Offset: 0x00527861
		public SPUser User
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (this.m_user == null && base.LookupId != 0)
				{
					this.m_user = this.m_web.SiteUsers.GetByIDNoThrow(base.LookupId);
				}
				return this.m_user;
			}
		}

		// Token: 0x17003EB2 RID: 16050
		// (get) Token: 0x0600CED0 RID: 52944 RVA: 0x0052969F File Offset: 0x0052789F
		public string SipAddress
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_sip;
			}
		}

		// Token: 0x17003EB3 RID: 16051
		// (get) Token: 0x0600CED1 RID: 52945 RVA: 0x005296BF File Offset: 0x005278BF
		public string Title
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_title;
			}
		}

		// Token: 0x17003EB4 RID: 16052
		// (get) Token: 0x0600CED2 RID: 52946 RVA: 0x005296E0 File Offset: 0x005278E0
		internal string Email
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				if (this.m_email != null)
				{
					return this.m_email;
				}
				try
				{
					SPUser user = this.User;
					if (user != null)
					{
						this.m_email = user.Email;
					}
				}
				catch (Exception)
				{
				}
				return this.m_email;
			}
		}

		// Token: 0x17003EB5 RID: 16053
		// (get) Token: 0x0600CED3 RID: 52947 RVA: 0x00529748 File Offset: 0x00527948
		[ClientCallable(Name = "Email")]
		internal string Email_Client
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_email;
			}
		}

		// Token: 0x17003EB6 RID: 16054
		// (get) Token: 0x0600CED4 RID: 52948 RVA: 0x00529768 File Offset: 0x00527968
		internal string Picture
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_picture;
			}
		}

		// Token: 0x17003EB7 RID: 16055
		// (get) Token: 0x0600CED5 RID: 52949 RVA: 0x00529788 File Offset: 0x00527988
		internal string Department
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_department;
			}
		}

		// Token: 0x17003EB8 RID: 16056
		// (get) Token: 0x0600CED6 RID: 52950 RVA: 0x005297A8 File Offset: 0x005279A8
		internal string JobTitle
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_jobTitle;
			}
		}

		// Token: 0x17003EB9 RID: 16057
		// (get) Token: 0x0600CED7 RID: 52951 RVA: 0x005297C8 File Offset: 0x005279C8
		public string LoginName
		{
			get
			{
				if (base.IsSecretFieldValue)
				{
					return null;
				}
				if (!this.m_fMultiInitialized)
				{
					this.initExpandedUserFieldsFromMultiColumnValue();
				}
				return this.m_name;
			}
		}

		// Token: 0x0600CED8 RID: 52952 RVA: 0x005297E8 File Offset: 0x005279E8
		private void initExpandedUserFieldsFromMultiColumnValue()
		{
			if (this.m_fMultiInitialized)
			{
				return;
			}
			List<string> list = null;
			if (SPFieldMultiColumnValue.TryParseMultiColumnValue(base.LookupValue, SPGlobal.DelimiterType.InternalSub, false, out list) && list.Count >= 5)
			{
				base.LookupValue = list[0];
				this.m_name = list[1];
				this.m_email = list[2];
				this.m_sip = list[3];
				this.m_title = list[4];
				if (list.Count >= 6)
				{
					this.m_picture = list[5];
					if (list.Count >= 7)
					{
						this.m_department = list[6];
						if (list.Count >= 8)
						{
							this.m_jobTitle = list[7];
						}
					}
				}
			}
			this.m_fMultiInitialized = true;
		}

		// Token: 0x0600CED9 RID: 52953 RVA: 0x005298AC File Offset: 0x00527AAC
		internal PickerEntity ConvertToPickerEntity()
		{
			if (!this.m_fMultiInitialized)
			{
				this.initExpandedUserFieldsFromMultiColumnValue();
			}
			SPPrincipalInfo spprincipalInfo;
			if (!SPKillSwitch.IsActivated(SPFieldUserValue.s_guidReturnCorrectPrincipalType, "03/12/2018", "Return the correct user PrincipalType instead of hard coded value"))
			{
				spprincipalInfo = new SPPrincipalInfo(MatchType.AccountName, (this.User != null) ? this.User.PrincipalType : SPPrincipalType.User, this.m_name, base.LookupId, this.m_email, this.m_sip, string.Empty, this.m_title, this.m_department, this.m_jobTitle);
			}
			else
			{
				spprincipalInfo = new SPPrincipalInfo(MatchType.AccountName, SPPrincipalType.User, this.m_name, base.LookupId, this.m_email, this.m_sip, string.Empty, this.m_title, this.m_department, this.m_jobTitle);
			}
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x04008433 RID: 33843
		private static Guid s_guidReturnCorrectPrincipalType = new Guid("58852B2C-3FEB-4D0A-A7A9-530BFFE61AE1");

		// Token: 0x04008434 RID: 33844
		private SPWeb m_web;

		// Token: 0x04008435 RID: 33845
		private SPUser m_user;

		// Token: 0x04008436 RID: 33846
		private string m_sip;

		// Token: 0x04008437 RID: 33847
		private string m_title;

		// Token: 0x04008438 RID: 33848
		private string m_email;

		// Token: 0x04008439 RID: 33849
		private string m_picture;

		// Token: 0x0400843A RID: 33850
		private string m_department;

		// Token: 0x0400843B RID: 33851
		private string m_jobTitle;

		// Token: 0x0400843C RID: 33852
		private string m_name;

		// Token: 0x0400843D RID: 33853
		private bool m_fMultiInitialized;
	}
}
