using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F7A RID: 3962
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSchemaElement
	{
		// Token: 0x0600A15F RID: 41311 RVA: 0x004168FF File Offset: 0x00414AFF
		private SPSchemaElement()
		{
			this.m_Name = string.Empty;
			this.m_DisplayName = string.Empty;
			this.m_Type = SPSchemaElementType.None;
		}

		// Token: 0x0600A160 RID: 41312 RVA: 0x00416924 File Offset: 0x00414B24
		public SPSchemaElement(string name, string displayName, SPSchemaElementType type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			this.m_Name = name;
			this.m_DisplayName = displayName;
			this.m_Type = type;
		}

		// Token: 0x1700313D RID: 12605
		// (get) Token: 0x0600A161 RID: 41313 RVA: 0x0041695D File Offset: 0x00414B5D
		// (set) Token: 0x0600A162 RID: 41314 RVA: 0x00416965 File Offset: 0x00414B65
		[DataMember]
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Name = value;
			}
		}

		// Token: 0x1700313E RID: 12606
		// (get) Token: 0x0600A163 RID: 41315 RVA: 0x0041697C File Offset: 0x00414B7C
		// (set) Token: 0x0600A164 RID: 41316 RVA: 0x00416984 File Offset: 0x00414B84
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x1700313F RID: 12607
		// (get) Token: 0x0600A165 RID: 41317 RVA: 0x0041699B File Offset: 0x00414B9B
		// (set) Token: 0x0600A166 RID: 41318 RVA: 0x004169A3 File Offset: 0x00414BA3
		[DataMember]
		public SPSchemaElementType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x04005CD5 RID: 23765
		private string m_Name;

		// Token: 0x04005CD6 RID: 23766
		private string m_DisplayName;

		// Token: 0x04005CD7 RID: 23767
		private SPSchemaElementType m_Type;
	}
}
