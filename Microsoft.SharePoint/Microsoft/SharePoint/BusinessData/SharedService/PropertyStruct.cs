using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003752 RID: 14162
	[DataContract(Name = "PropertyStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PropertyStruct : ComplexValueStruct
	{
		// Token: 0x06020C2B RID: 134187 RVA: 0x00B5BAE6 File Offset: 0x00B59CE6
		internal PropertyStruct(uint metadataObjectId, string name, string typeName, object value, string settingId, bool fromDB)
			: base(value, fromDB)
		{
			this.MetadataObjectId = metadataObjectId;
			this.Name = name;
			this.TypeName = typeName;
			this.SettingId = settingId;
		}

		// Token: 0x06020C2C RID: 134188 RVA: 0x00B5BB0F File Offset: 0x00B59D0F
		public PropertyStruct(uint metadataObjectId, string name, string typeName, object value, string settingId)
			: this(metadataObjectId, name, typeName, value, settingId, false)
		{
		}

		// Token: 0x1700A6EF RID: 42735
		// (get) Token: 0x06020C2D RID: 134189 RVA: 0x00B5BB1F File Offset: 0x00B59D1F
		// (set) Token: 0x06020C2E RID: 134190 RVA: 0x00B5BB27 File Offset: 0x00B59D27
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

		// Token: 0x1700A6F0 RID: 42736
		// (get) Token: 0x06020C2F RID: 134191 RVA: 0x00B5BB30 File Offset: 0x00B59D30
		// (set) Token: 0x06020C30 RID: 134192 RVA: 0x00B5BB38 File Offset: 0x00B59D38
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x1700A6F1 RID: 42737
		// (get) Token: 0x06020C31 RID: 134193 RVA: 0x00B5BB41 File Offset: 0x00B59D41
		// (set) Token: 0x06020C32 RID: 134194 RVA: 0x00B5BB49 File Offset: 0x00B59D49
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x1700A6F2 RID: 42738
		// (get) Token: 0x06020C33 RID: 134195 RVA: 0x00B5BB52 File Offset: 0x00B59D52
		// (set) Token: 0x06020C34 RID: 134196 RVA: 0x00B5BB5A File Offset: 0x00B59D5A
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

		// Token: 0x0401AAA9 RID: 109225
		[DataMember]
		private uint metadataObjectId;

		// Token: 0x0401AAAA RID: 109226
		[DataMember]
		private string name;

		// Token: 0x0401AAAB RID: 109227
		[DataMember]
		private string typeName;

		// Token: 0x0401AAAC RID: 109228
		[DataMember]
		private string settingId;
	}
}
