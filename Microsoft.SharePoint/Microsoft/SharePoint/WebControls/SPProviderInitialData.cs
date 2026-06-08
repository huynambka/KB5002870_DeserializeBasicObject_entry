using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F7D RID: 3965
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProviderInitialData
	{
		// Token: 0x0600A171 RID: 41329 RVA: 0x00416A70 File Offset: 0x00414C70
		public SPProviderInitialData()
		{
			this.m_IsDetailedViewEnabled = false;
			this.m_IsHierarchialDisplayEnabled = false;
			this.m_IsResultTypeIsJson = false;
			this.m_resultDisplay = SPDefaultResultDisplayType.TableView;
		}

		// Token: 0x17003144 RID: 12612
		// (get) Token: 0x0600A172 RID: 41330 RVA: 0x00416A94 File Offset: 0x00414C94
		// (set) Token: 0x0600A173 RID: 41331 RVA: 0x00416A9C File Offset: 0x00414C9C
		[DataMember]
		public string EntityTypes
		{
			get
			{
				return this.m_EntityTypes;
			}
			set
			{
				this.m_EntityTypes = value;
			}
		}

		// Token: 0x17003145 RID: 12613
		// (get) Token: 0x0600A174 RID: 41332 RVA: 0x00416AA5 File Offset: 0x00414CA5
		// (set) Token: 0x0600A175 RID: 41333 RVA: 0x00416AAD File Offset: 0x00414CAD
		[DataMember]
		public string[] ResultTypes
		{
			get
			{
				return this.m_ResultTypes;
			}
			set
			{
				this.m_ResultTypes = value;
			}
		}

		// Token: 0x17003146 RID: 12614
		// (get) Token: 0x0600A176 RID: 41334 RVA: 0x00416AB6 File Offset: 0x00414CB6
		// (set) Token: 0x0600A177 RID: 41335 RVA: 0x00416ABE File Offset: 0x00414CBE
		[DataMember]
		public string Title
		{
			get
			{
				return this.m_Title;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Title = value;
			}
		}

		// Token: 0x17003147 RID: 12615
		// (get) Token: 0x0600A178 RID: 41336 RVA: 0x00416AD5 File Offset: 0x00414CD5
		// (set) Token: 0x0600A179 RID: 41337 RVA: 0x00416ADD File Offset: 0x00414CDD
		[DataMember]
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Description = value;
			}
		}

		// Token: 0x17003148 RID: 12616
		// (get) Token: 0x0600A17A RID: 41338 RVA: 0x00416AF4 File Offset: 0x00414CF4
		// (set) Token: 0x0600A17B RID: 41339 RVA: 0x00416AFC File Offset: 0x00414CFC
		[DataMember]
		public string ContextUrl
		{
			get
			{
				return this.m_contextUrl;
			}
			set
			{
				this.m_contextUrl = value;
			}
		}

		// Token: 0x17003149 RID: 12617
		// (get) Token: 0x0600A17C RID: 41340 RVA: 0x00416B05 File Offset: 0x00414D05
		// (set) Token: 0x0600A17D RID: 41341 RVA: 0x00416B0D File Offset: 0x00414D0D
		[DataMember]
		public string DefaultImageUrl
		{
			get
			{
				return this.m_DefaultImageUrl;
			}
			set
			{
				this.m_DefaultImageUrl = value;
			}
		}

		// Token: 0x1700314A RID: 12618
		// (get) Token: 0x0600A17E RID: 41342 RVA: 0x00416B16 File Offset: 0x00414D16
		// (set) Token: 0x0600A17F RID: 41343 RVA: 0x00416B1E File Offset: 0x00414D1E
		[DataMember]
		public string DefaultSipUrl
		{
			get
			{
				return this.m_DefaultSipUrl;
			}
			set
			{
				this.m_DefaultSipUrl = value;
			}
		}

		// Token: 0x1700314B RID: 12619
		// (get) Token: 0x0600A180 RID: 41344 RVA: 0x00416B27 File Offset: 0x00414D27
		// (set) Token: 0x0600A181 RID: 41345 RVA: 0x00416B2F File Offset: 0x00414D2F
		[DataMember]
		public bool DetailedViewEnabled
		{
			get
			{
				return this.m_IsDetailedViewEnabled;
			}
			set
			{
				this.m_IsDetailedViewEnabled = value;
			}
		}

		// Token: 0x1700314C RID: 12620
		// (get) Token: 0x0600A182 RID: 41346 RVA: 0x00416B38 File Offset: 0x00414D38
		// (set) Token: 0x0600A183 RID: 41347 RVA: 0x00416B40 File Offset: 0x00414D40
		[DataMember]
		public bool HierarchialDisplayEnabled
		{
			get
			{
				return this.m_IsHierarchialDisplayEnabled;
			}
			set
			{
				this.m_IsHierarchialDisplayEnabled = value;
			}
		}

		// Token: 0x1700314D RID: 12621
		// (get) Token: 0x0600A184 RID: 41348 RVA: 0x00416B49 File Offset: 0x00414D49
		// (set) Token: 0x0600A185 RID: 41349 RVA: 0x00416B51 File Offset: 0x00414D51
		[DataMember]
		public bool ResultTypeIsJson
		{
			get
			{
				return this.m_IsResultTypeIsJson;
			}
			set
			{
				this.m_IsResultTypeIsJson = value;
			}
		}

		// Token: 0x1700314E RID: 12622
		// (get) Token: 0x0600A186 RID: 41350 RVA: 0x00416B5A File Offset: 0x00414D5A
		// (set) Token: 0x0600A187 RID: 41351 RVA: 0x00416B62 File Offset: 0x00414D62
		[DataMember]
		public bool PickerEnabled
		{
			get
			{
				return this.m_IsPickerEnabled;
			}
			set
			{
				this.m_IsPickerEnabled = value;
			}
		}

		// Token: 0x1700314F RID: 12623
		// (get) Token: 0x0600A188 RID: 41352 RVA: 0x00416B6B File Offset: 0x00414D6B
		// (set) Token: 0x0600A189 RID: 41353 RVA: 0x00416B73 File Offset: 0x00414D73
		[DataMember]
		public SPDefaultResultDisplayType ResultDisplay
		{
			get
			{
				return this.m_resultDisplay;
			}
			set
			{
				this.m_resultDisplay = value;
			}
		}

		// Token: 0x17003150 RID: 12624
		// (get) Token: 0x0600A18A RID: 41354 RVA: 0x00416B7C File Offset: 0x00414D7C
		// (set) Token: 0x0600A18B RID: 41355 RVA: 0x00416B84 File Offset: 0x00414D84
		[DataMember]
		public string[] TableIndexer
		{
			get
			{
				return this.m_TableIndexer;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_TableIndexer = value;
			}
		}

		// Token: 0x17003151 RID: 12625
		// (get) Token: 0x0600A18C RID: 41356 RVA: 0x00416B9B File Offset: 0x00414D9B
		// (set) Token: 0x0600A18D RID: 41357 RVA: 0x00416BA3 File Offset: 0x00414DA3
		[DataMember]
		public Dictionary<string, string> TableViewColumns
		{
			get
			{
				return this.m_TableViewColumns;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_TableViewColumns = value;
			}
		}

		// Token: 0x17003152 RID: 12626
		// (get) Token: 0x0600A18E RID: 41358 RVA: 0x00416BBA File Offset: 0x00414DBA
		// (set) Token: 0x0600A18F RID: 41359 RVA: 0x00416BC2 File Offset: 0x00414DC2
		[DataMember]
		public SPProviderHierarchyTree[] InitialHierarchy
		{
			get
			{
				return this.m_Result;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Result = value;
			}
		}

		// Token: 0x17003153 RID: 12627
		// (get) Token: 0x0600A190 RID: 41360 RVA: 0x00416BD9 File Offset: 0x00414DD9
		// (set) Token: 0x0600A191 RID: 41361 RVA: 0x00416BE1 File Offset: 0x00414DE1
		[DataMember]
		public SPProviderSchema[] InitialSchema
		{
			get
			{
				return this.m_InitialClaimData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_InitialClaimData = value;
			}
		}

		// Token: 0x04005CDF RID: 23775
		private string m_Title;

		// Token: 0x04005CE0 RID: 23776
		private string m_Description;

		// Token: 0x04005CE1 RID: 23777
		private string m_DefaultImageUrl;

		// Token: 0x04005CE2 RID: 23778
		private string m_DefaultSipUrl;

		// Token: 0x04005CE3 RID: 23779
		private bool m_IsPickerEnabled;

		// Token: 0x04005CE4 RID: 23780
		private bool m_IsDetailedViewEnabled;

		// Token: 0x04005CE5 RID: 23781
		private bool m_IsHierarchialDisplayEnabled;

		// Token: 0x04005CE6 RID: 23782
		private bool m_IsResultTypeIsJson;

		// Token: 0x04005CE7 RID: 23783
		private SPDefaultResultDisplayType m_resultDisplay;

		// Token: 0x04005CE8 RID: 23784
		private string[] m_TableIndexer;

		// Token: 0x04005CE9 RID: 23785
		private Dictionary<string, string> m_TableViewColumns;

		// Token: 0x04005CEA RID: 23786
		private SPProviderHierarchyTree[] m_Result;

		// Token: 0x04005CEB RID: 23787
		private SPProviderSchema[] m_InitialClaimData;

		// Token: 0x04005CEC RID: 23788
		private string[] m_ResultTypes;

		// Token: 0x04005CED RID: 23789
		private string m_EntityTypes;

		// Token: 0x04005CEE RID: 23790
		private string m_contextUrl;
	}
}
