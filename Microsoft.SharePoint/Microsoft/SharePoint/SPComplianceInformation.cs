using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014FC RID: 5372
	[ClientCallableType(Name = "ListItemComplianceInfo", ServerTypeId = "{10B4BDBF-7199-4371-A35F-63CBB4A0C7CE}", ValueObject = true, IsBeta = true)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPComplianceInformation
	{
		// Token: 0x0600DA4E RID: 55886 RVA: 0x0055AAA2 File Offset: 0x00558CA2
		public SPComplianceInformation(SPListItem item)
		{
			this.m_Item = item;
			this.InitProperties();
		}

		// Token: 0x0600DA4F RID: 55887 RVA: 0x0055AAC4 File Offset: 0x00558CC4
		private void InitProperties()
		{
			try
			{
				this.m_ComplianceTag = (string)this.m_Item["_ComplianceTag"];
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(22388936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to get the tag value. Site: {0}, Web: {1}, List: {2}, ListItem: {3}. Error: {4}", new object[]
				{
					this.m_Item.Web.Site.ID,
					this.m_Item.Web.ID,
					this.m_Item.ParentList.ID,
					this.m_Item.ID,
					ex.ToString()
				}));
				this.m_ComplianceTag = null;
				this.m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
				this.m_ComplianceInformationSet = false;
				return;
			}
			this.m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
			this.m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
			this.m_ComplianceInformationSet = false;
			this.m_ComplianceTagSet = false;
			string text = (string)this.m_Item["_ComplianceFlags"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (!Enum.TryParse<SPListItem.ComplianceFlags>(text, out this.m_ComplianceFlags))
				{
					ULS.SendTraceTag(18940306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceFlags[{1}]", new object[]
					{
						this.m_Item.UniqueId,
						text
					}));
					this.m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
				}
			}
			else
			{
				ULS.SendTraceTag(18940307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceFlags values.", new object[] { this.m_Item.UniqueId }));
			}
			this.m_ComplianceTagWrittenTimeSet = false;
			string text2 = (string)this.m_Item["_ComplianceTagWrittenTime"];
			if (!string.IsNullOrWhiteSpace(text2))
			{
				if (!DateTime.TryParse(text2, out this.m_ComplianceTagWrittenTime))
				{
					ULS.SendTraceTag(23953418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceTagWrittenTime[{1}]", new object[]
					{
						this.m_Item.UniqueId,
						text2
					}));
					this.m_ComplianceTagWrittenTime = DateTime.MinValue;
				}
			}
			else
			{
				ULS.SendTraceTag(23953419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceTagWrittenTime values.", new object[] { this.m_Item.UniqueId }));
			}
			this.m_ComplianceTagUserIdSet = false;
			string text3 = (string)this.m_Item["_ComplianceTagUserId"];
			if (!string.IsNullOrWhiteSpace(text3))
			{
				if (!int.TryParse(text3, out this.m_ComplianceTagUserId))
				{
					ULS.SendTraceTag(23953420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceTagUserId[{1}]", new object[]
					{
						this.m_Item.UniqueId,
						text3
					}));
					this.m_ComplianceTagUserId = 0;
				}
			}
			else
			{
				ULS.SendTraceTag(23953421U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceTagUserId values.", new object[] { this.m_Item.UniqueId }));
			}
			this.m_ComplianceFlagsToSet = 0;
			this.m_ComplianceFlagsToClear = 0;
			this.m_ComplianceInformationDirty = false;
		}

		// Token: 0x17004330 RID: 17200
		// (get) Token: 0x0600DA50 RID: 55888 RVA: 0x0055AE24 File Offset: 0x00559024
		internal SPListItem.ComplianceFlags ComplianceFlags
		{
			get
			{
				if (this.m_ComplianceInformationDirty)
				{
					this.InitProperties();
				}
				return this.m_ComplianceFlags;
			}
		}

		// Token: 0x17004331 RID: 17201
		// (get) Token: 0x0600DA51 RID: 55889 RVA: 0x0055AE3A File Offset: 0x0055903A
		// (set) Token: 0x0600DA52 RID: 55890 RVA: 0x0055AE50 File Offset: 0x00559050
		public string ComplianceTag
		{
			get
			{
				if (this.m_ComplianceInformationDirty)
				{
					this.InitProperties();
				}
				return this.m_ComplianceTag;
			}
			set
			{
				this.m_ComplianceTag = value;
				this.m_ComplianceInformationSet = true;
				this.m_ComplianceTagSet = true;
			}
		}

		// Token: 0x17004332 RID: 17202
		// (get) Token: 0x0600DA53 RID: 55891 RVA: 0x0055AE67 File Offset: 0x00559067
		// (set) Token: 0x0600DA54 RID: 55892 RVA: 0x0055AE70 File Offset: 0x00559070
		public bool TagPolicyHold
		{
			get
			{
				return this.IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyHold);
			}
			set
			{
				this.SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyHold);
			}
		}

		// Token: 0x17004333 RID: 17203
		// (get) Token: 0x0600DA55 RID: 55893 RVA: 0x0055AE7A File Offset: 0x0055907A
		// (set) Token: 0x0600DA56 RID: 55894 RVA: 0x0055AE83 File Offset: 0x00559083
		internal bool TagPolicyExplicit
		{
			get
			{
				return this.IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyExplicit);
			}
			private set
			{
				this.SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyExplicit);
			}
		}

		// Token: 0x17004334 RID: 17204
		// (get) Token: 0x0600DA57 RID: 55895 RVA: 0x0055AE8D File Offset: 0x0055908D
		// (set) Token: 0x0600DA58 RID: 55896 RVA: 0x0055AE90 File Offset: 0x00559090
		[Obsolete("This functionality is never implemented, we will reuse the bit")]
		public bool DlpRuntimeFlag
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17004335 RID: 17205
		// (get) Token: 0x0600DA59 RID: 55897 RVA: 0x0055AE92 File Offset: 0x00559092
		// (set) Token: 0x0600DA5A RID: 55898 RVA: 0x0055AE9B File Offset: 0x0055909B
		public bool TagPolicyRecord
		{
			get
			{
				return this.IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyRecord);
			}
			set
			{
				this.SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyRecord);
			}
		}

		// Token: 0x17004336 RID: 17206
		// (get) Token: 0x0600DA5B RID: 55899 RVA: 0x0055AEA5 File Offset: 0x005590A5
		// (set) Token: 0x0600DA5C RID: 55900 RVA: 0x0055AEAE File Offset: 0x005590AE
		public bool TagPolicyReviewing
		{
			get
			{
				return this.IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyReviewing);
			}
			set
			{
				this.SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyReviewing);
			}
		}

		// Token: 0x17004337 RID: 17207
		// (get) Token: 0x0600DA5D RID: 55901 RVA: 0x0055AEB8 File Offset: 0x005590B8
		// (set) Token: 0x0600DA5E RID: 55902 RVA: 0x0055AEC2 File Offset: 0x005590C2
		public bool TagPolicyReviewed
		{
			get
			{
				return this.IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyReviewed);
			}
			set
			{
				this.SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyReviewed);
			}
		}

		// Token: 0x17004338 RID: 17208
		// (get) Token: 0x0600DA5F RID: 55903 RVA: 0x0055AECD File Offset: 0x005590CD
		// (set) Token: 0x0600DA60 RID: 55904 RVA: 0x0055AED0 File Offset: 0x005590D0
		[Obsolete("This functionality is never implemented, we will reuse the bit")]
		public bool TagPolicyEventBased
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17004339 RID: 17209
		// (get) Token: 0x0600DA61 RID: 55905 RVA: 0x0055AED2 File Offset: 0x005590D2
		// (set) Token: 0x0600DA62 RID: 55906 RVA: 0x0055AEDA File Offset: 0x005590DA
		internal int ComplianceTagUserId
		{
			get
			{
				return this.m_ComplianceTagUserId;
			}
			set
			{
				this.m_ComplianceTagUserId = value;
				this.m_ComplianceTagUserIdSet = true;
			}
		}

		// Token: 0x1700433A RID: 17210
		// (get) Token: 0x0600DA63 RID: 55907 RVA: 0x0055AEEA File Offset: 0x005590EA
		// (set) Token: 0x0600DA64 RID: 55908 RVA: 0x0055AEF2 File Offset: 0x005590F2
		internal DateTime ComplianceTagWrittenTime
		{
			get
			{
				return this.m_ComplianceTagWrittenTime;
			}
			set
			{
				this.m_ComplianceTagWrittenTime = value;
				this.m_ComplianceTagWrittenTimeSet = true;
			}
		}

		// Token: 0x0600DA65 RID: 55909 RVA: 0x0055AF04 File Offset: 0x00559104
		public void Update()
		{
			if (this.m_ComplianceInformationSet)
			{
				DateTime? dateTime = null;
				if (this.m_ComplianceTagWrittenTimeSet)
				{
					dateTime = new DateTime?(this.ComplianceTagWrittenTime);
				}
				int num = 0;
				if (this.m_ComplianceTagUserIdSet)
				{
					num = this.m_ComplianceTagUserId;
				}
				this.m_Item.SetListItemComplianceTag(this.m_ComplianceTag, this.m_ComplianceFlagsToSet, this.m_ComplianceFlagsToClear, dateTime, num, !this.m_ComplianceTagSet);
			}
		}

		// Token: 0x0600DA66 RID: 55910 RVA: 0x0055AF6F File Offset: 0x0055916F
		internal bool IsComplianceFlagsBitOn(SPListItem.ComplianceFlags bitFlag)
		{
			return (this.m_ComplianceFlagsToSet & (int)bitFlag) == (int)bitFlag || ((this.m_ComplianceFlagsToClear & (int)bitFlag) != (int)bitFlag && (this.ComplianceFlags & bitFlag) == bitFlag);
		}

		// Token: 0x0600DA67 RID: 55911 RVA: 0x0055AF96 File Offset: 0x00559196
		internal void Dirty()
		{
			this.m_ComplianceInformationDirty = true;
			this.m_ComplianceInformationSet = false;
			this.m_ComplianceTagSet = false;
			this.m_ComplianceTagWrittenTimeSet = false;
			this.m_ComplianceTagUserIdSet = false;
			this.m_ComplianceFlagsToSet = 0;
			this.m_ComplianceFlagsToClear = 0;
		}

		// Token: 0x0600DA68 RID: 55912 RVA: 0x0055AFCC File Offset: 0x005591CC
		internal void SwitchComplianceFlagsBit(bool setBit, SPListItem.ComplianceFlags bitFlag)
		{
			if (setBit)
			{
				this.m_ComplianceFlagsToSet |= (int)bitFlag;
				this.m_ComplianceFlagsToClear &= (int)(~(int)bitFlag);
				this.m_ComplianceFlags |= bitFlag;
			}
			else
			{
				this.m_ComplianceFlagsToSet &= (int)(~(int)bitFlag);
				this.m_ComplianceFlagsToClear |= (int)bitFlag;
				this.m_ComplianceFlags &= ~bitFlag;
			}
			this.m_ComplianceInformationSet = true;
		}

		// Token: 0x04008A30 RID: 35376
		internal const string strComplianceTag = "_ComplianceTag";

		// Token: 0x04008A31 RID: 35377
		internal const string strComplianceFlags = "_ComplianceFlags";

		// Token: 0x04008A32 RID: 35378
		internal const string strComplianceTagWrittenTime = "_ComplianceTagWrittenTime";

		// Token: 0x04008A33 RID: 35379
		internal const string strComplianceTagUserId = "_ComplianceTagUserId";

		// Token: 0x04008A34 RID: 35380
		private SPListItem m_Item;

		// Token: 0x04008A35 RID: 35381
		private string m_ComplianceTag;

		// Token: 0x04008A36 RID: 35382
		private bool m_ComplianceInformationSet;

		// Token: 0x04008A37 RID: 35383
		private bool m_ComplianceTagSet;

		// Token: 0x04008A38 RID: 35384
		private bool m_ComplianceInformationDirty;

		// Token: 0x04008A39 RID: 35385
		private DateTime m_ComplianceTagWrittenTime = DateTime.MinValue;

		// Token: 0x04008A3A RID: 35386
		private bool m_ComplianceTagWrittenTimeSet;

		// Token: 0x04008A3B RID: 35387
		private int m_ComplianceTagUserId;

		// Token: 0x04008A3C RID: 35388
		private bool m_ComplianceTagUserIdSet;

		// Token: 0x04008A3D RID: 35389
		private SPListItem.ComplianceFlags m_ComplianceFlags;

		// Token: 0x04008A3E RID: 35390
		private int m_ComplianceFlagsToSet;

		// Token: 0x04008A3F RID: 35391
		private int m_ComplianceFlagsToClear;
	}
}
