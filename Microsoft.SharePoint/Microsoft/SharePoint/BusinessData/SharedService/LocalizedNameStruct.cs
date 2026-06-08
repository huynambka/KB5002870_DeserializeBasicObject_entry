using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200374A RID: 14154
	[DataContract(Name = "LocalizedNameStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LocalizedNameStruct
	{
		// Token: 0x06020BF1 RID: 134129 RVA: 0x00B5B1C2 File Offset: 0x00B593C2
		public LocalizedNameStruct(uint metadataObjectId, uint LCID, string vlue, string settingId)
		{
			this.MetadataObjectId = metadataObjectId;
			this.LCID = LCID;
			this.Value = vlue;
			this.SettingId = settingId;
		}

		// Token: 0x1700A6DF RID: 42719
		// (get) Token: 0x06020BF2 RID: 134130 RVA: 0x00B5B1E7 File Offset: 0x00B593E7
		// (set) Token: 0x06020BF3 RID: 134131 RVA: 0x00B5B1EF File Offset: 0x00B593EF
		public uint MetadataObjectId
		{
			get
			{
				return this.metadataObjectId;
			}
			set
			{
				this.metadataObjectId = value;
			}
		}

		// Token: 0x1700A6E0 RID: 42720
		// (get) Token: 0x06020BF4 RID: 134132 RVA: 0x00B5B1F8 File Offset: 0x00B593F8
		// (set) Token: 0x06020BF5 RID: 134133 RVA: 0x00B5B200 File Offset: 0x00B59400
		public uint LCID
		{
			get
			{
				return this.lcid;
			}
			set
			{
				this.lcid = value;
			}
		}

		// Token: 0x1700A6E1 RID: 42721
		// (get) Token: 0x06020BF6 RID: 134134 RVA: 0x00B5B209 File Offset: 0x00B59409
		// (set) Token: 0x06020BF7 RID: 134135 RVA: 0x00B5B211 File Offset: 0x00B59411
		public string Value
		{
			get
			{
				return this.vlue;
			}
			set
			{
				this.vlue = value;
			}
		}

		// Token: 0x1700A6E2 RID: 42722
		// (get) Token: 0x06020BF8 RID: 134136 RVA: 0x00B5B21A File Offset: 0x00B5941A
		// (set) Token: 0x06020BF9 RID: 134137 RVA: 0x00B5B222 File Offset: 0x00B59422
		public string SettingId
		{
			get
			{
				return this.settingId;
			}
			set
			{
				this.settingId = value;
			}
		}

		// Token: 0x0401AA95 RID: 109205
		[DataMember]
		private uint metadataObjectId;

		// Token: 0x0401AA96 RID: 109206
		[DataMember]
		private uint lcid;

		// Token: 0x0401AA97 RID: 109207
		[DataMember]
		private string vlue;

		// Token: 0x0401AA98 RID: 109208
		[DataMember]
		private string settingId;
	}
}
