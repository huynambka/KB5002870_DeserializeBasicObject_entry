using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001796 RID: 6038
	[XmlType("Requirement")]
	internal class SPRequirementObject
	{
		// Token: 0x0600FAD4 RID: 64212 RVA: 0x00629794 File Offset: 0x00627994
		public SPRequirementObject(SPRequirementObjectType type, string id, string name, string data)
		{
			this.m_RequirementType = type;
			this.m_Id = id;
			this.m_Name = name;
			this.m_Data = data;
		}

		// Token: 0x0600FAD5 RID: 64213 RVA: 0x006297B9 File Offset: 0x006279B9
		public SPRequirementObject(SPRequirementObjectType type, string id, string name)
			: this(type, id, name, null)
		{
		}

		// Token: 0x17004D31 RID: 19761
		// (get) Token: 0x0600FAD6 RID: 64214 RVA: 0x006297C5 File Offset: 0x006279C5
		// (set) Token: 0x0600FAD7 RID: 64215 RVA: 0x006297CD File Offset: 0x006279CD
		[XmlAttribute(AttributeName = "Type")]
		public SPRequirementObjectType RequirementType
		{
			get
			{
				return this.m_RequirementType;
			}
			set
			{
				this.m_RequirementType = value;
			}
		}

		// Token: 0x17004D32 RID: 19762
		// (get) Token: 0x0600FAD8 RID: 64216 RVA: 0x006297D6 File Offset: 0x006279D6
		// (set) Token: 0x0600FAD9 RID: 64217 RVA: 0x006297DE File Offset: 0x006279DE
		[XmlAttribute(AttributeName = "Name", DataType = "string")]
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17004D33 RID: 19763
		// (get) Token: 0x0600FADA RID: 64218 RVA: 0x006297E7 File Offset: 0x006279E7
		// (set) Token: 0x0600FADB RID: 64219 RVA: 0x006297EF File Offset: 0x006279EF
		[XmlAttribute(AttributeName = "Id", DataType = "string")]
		public string Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17004D34 RID: 19764
		// (get) Token: 0x0600FADC RID: 64220 RVA: 0x006297F8 File Offset: 0x006279F8
		// (set) Token: 0x0600FADD RID: 64221 RVA: 0x00629800 File Offset: 0x00627A00
		[XmlAttribute(AttributeName = "Data", DataType = "string")]
		public string Data
		{
			get
			{
				return this.m_Data;
			}
			set
			{
				this.m_Data = value;
			}
		}

		// Token: 0x04009B06 RID: 39686
		private SPRequirementObjectType m_RequirementType;

		// Token: 0x04009B07 RID: 39687
		private string m_Name;

		// Token: 0x04009B08 RID: 39688
		private string m_Id;

		// Token: 0x04009B09 RID: 39689
		private string m_Data;
	}
}
