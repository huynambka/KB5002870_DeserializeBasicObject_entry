using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BF4 RID: 3060
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPTenantLogUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060083D5 RID: 33749 RVA: 0x003AEBA7 File Offset: 0x003ACDA7
		internal SPTenantLogUsageEntry()
		{
		}

		// Token: 0x060083D6 RID: 33750 RVA: 0x003AEBAF File Offset: 0x003ACDAF
		internal SPTenantLogUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<int>("CategoryId", out this.m_CategoryId);
			info.TryGetValue<string>("Message", out this.m_Message);
			info.TryGetValue<int>("Source", out this.m_Source);
		}

		// Token: 0x17002723 RID: 10019
		// (get) Token: 0x060083D7 RID: 33751 RVA: 0x003AEBEE File Offset: 0x003ACDEE
		public override Type ParentType
		{
			get
			{
				return typeof(SPTenantLogUsageDefinition);
			}
		}

		// Token: 0x17002724 RID: 10020
		// (get) Token: 0x060083D8 RID: 33752 RVA: 0x003AEBFA File Offset: 0x003ACDFA
		// (set) Token: 0x060083D9 RID: 33753 RVA: 0x003AEC02 File Offset: 0x003ACE02
		public int CategoryId
		{
			get
			{
				return this.m_CategoryId;
			}
			set
			{
				this.m_CategoryId = value;
			}
		}

		// Token: 0x17002725 RID: 10021
		// (get) Token: 0x060083DA RID: 33754 RVA: 0x003AEC0B File Offset: 0x003ACE0B
		// (set) Token: 0x060083DB RID: 33755 RVA: 0x003AEC13 File Offset: 0x003ACE13
		public string Message
		{
			get
			{
				return this.m_Message;
			}
			set
			{
				this.m_Message = value;
			}
		}

		// Token: 0x17002726 RID: 10022
		// (get) Token: 0x060083DC RID: 33756 RVA: 0x003AEC1C File Offset: 0x003ACE1C
		// (set) Token: 0x060083DD RID: 33757 RVA: 0x003AEC24 File Offset: 0x003ACE24
		public int Source
		{
			get
			{
				return this.m_Source;
			}
			set
			{
				this.m_Source = value;
			}
		}

		// Token: 0x060083DE RID: 33758 RVA: 0x003AEC30 File Offset: 0x003ACE30
		public SPTenantLogUsageEntry(object[] objArray)
			: base(objArray)
		{
			int commonColumnCount = SPUsageEntry.CommonColumnCount;
			this.m_CategoryId = (int)objArray[commonColumnCount];
			this.m_Message = (string)objArray[commonColumnCount + 1];
			this.m_Source = (int)objArray[commonColumnCount + 2];
		}

		// Token: 0x060083DF RID: 33759 RVA: 0x003AEC78 File Offset: 0x003ACE78
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("CategoryId", this.m_CategoryId);
			info.AddValue("Message", this.m_Message);
			info.AddValue("Source", this.m_Source);
		}

		// Token: 0x04004A0E RID: 18958
		private int m_CategoryId;

		// Token: 0x04004A0F RID: 18959
		private string m_Message;

		// Token: 0x04004A10 RID: 18960
		private int m_Source;
	}
}
