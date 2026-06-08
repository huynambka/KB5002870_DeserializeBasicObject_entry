using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD3 RID: 3027
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPListInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600810D RID: 33037 RVA: 0x003A30E8 File Offset: 0x003A12E8
		internal SPListInfoUsageEntry()
		{
		}

		// Token: 0x0600810E RID: 33038 RVA: 0x003A30F0 File Offset: 0x003A12F0
		internal SPListInfoUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid>("WebId", out this.m_WebId);
			info.TryGetValue<Guid>("ListId", out this.m_ListId);
			info.TryGetValue<int>("BaseType", out this.m_BaseType);
			info.TryGetValue<int>("ServerTemplate", out this.m_ServerTemplate);
			info.TryGetValue<DateTime>("Created", out this.m_Created);
			info.TryGetValue<Guid>("ScopeId", out this.m_ScopeId);
			info.TryGetValue<DateTime>("Modified", out this.m_Modified);
			info.TryGetValue<int>("Version", out this.m_Version);
			info.TryGetValue<Guid>("Template", out this.m_Template);
			info.TryGetValue<int>("ItemCount", out this.m_ItemCount);
			info.TryGetValue<bool>("Followable", out this.m_Followable);
			info.TryGetValue<int>("SampleType", out this.m_SampleType);
			info.TryGetValue<double>("SamplePercentage", out this.m_SamplePercentage);
			info.TryGetValue<ulong>("Flags", out this.m_Flags);
			info.TryGetValue<bool>("IrmEnabled", out this.m_IrmEnabled);
			info.TryGetValue<bool>("IrmExpire", out this.m_IrmExpire);
			info.TryGetValue<bool>("IrmReject", out this.m_IrmReject);
			info.TryGetValue<Guid>("ContentDBId", out this.m_ContentDBId);
			info.TryGetValue<int>("ContentTypeCount", out this.m_ContentTypesCount);
			info.TryGetValue<int>("CustomFieldsCount", out this.m_CustomFieldsCount);
			info.TryGetValue<int>("RequiredFieldsCount", out this.m_RequiredFieldsCount);
			info.TryGetValue<int>("ViewsCount", out this.m_ViewsCount);
			info.TryGetValue<int>("DefaultItemOpenSetting", out this.m_DefaultItemOpenSetting);
			info.TryGetValue<int>("VersioningSetting", out this.m_VersioningSetting);
			info.TryGetValue<bool>("DefaultViewCustomized", out this.m_DefaultViewCustomized);
			info.TryGetValue<bool>("HasCustomDocumentTemplate", out this.m_HasCustomDocumentTemplate);
			info.TryGetValue<bool>("HasCustomSortField", out this.m_HasCustomSortField);
			info.TryGetValue<bool>("HasGroupByView", out this.m_HasGroupByView);
			info.TryGetValue<bool>("HasCustomSortFilter", out this.m_HasCustomFilter);
			info.TryGetValue<bool>("CheckInCheckOutRequired", out this.m_CheckInCheckOutRequired);
			info.TryGetValue<bool>("HasValidationFormulas", out this.m_HasValidationFormulas);
			info.TryGetValue<bool>("HasWorkflows", out this.m_HasWorkflows);
			info.TryGetValue<string>("FieldTypesString", out this.m_FieldTypesString);
			info.TryGetValue<bool>("SystemList", out this.m_SystemList);
			info.TryGetValue<int>("CustomFilterCount", out this.m_CustomFilterCount);
			info.TryGetValue<int>("CustomSortCount", out this.m_CustomSortCount);
			info.TryGetValue<int>("GroupByCount", out this.m_GroupByCount);
		}

		// Token: 0x0600810F RID: 33039 RVA: 0x003A33B0 File Offset: 0x003A15B0
		public SPListInfoUsageEntry(object[] value)
			: base(value)
		{
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount];
			this.m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_ListId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_BaseType = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_ServerTemplate = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_Created = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_ScopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_Modified = (DateTime)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_Version = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_Template = (Guid)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ItemCount = (int)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_Followable = (bool)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_SampleType = (int)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_SamplePercentage = (double)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_Flags = (ulong)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_IrmEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_IrmExpire = (bool)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_IrmReject = (bool)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_ContentDBId = (Guid)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_ContentTypesCount = (int)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_CustomFieldsCount = (int)value[SPUsageEntry.CommonColumnCount + 20];
			this.m_RequiredFieldsCount = (int)value[SPUsageEntry.CommonColumnCount + 21];
			this.m_ViewsCount = (int)value[SPUsageEntry.CommonColumnCount + 22];
			this.m_DefaultItemOpenSetting = (int)value[SPUsageEntry.CommonColumnCount + 23];
			this.m_VersioningSetting = (int)value[SPUsageEntry.CommonColumnCount + 24];
			this.m_DefaultViewCustomized = (bool)value[SPUsageEntry.CommonColumnCount + 25];
			this.m_HasCustomDocumentTemplate = (bool)value[SPUsageEntry.CommonColumnCount + 26];
			this.m_HasCustomSortField = (bool)value[SPUsageEntry.CommonColumnCount + 27];
			this.m_HasGroupByView = (bool)value[SPUsageEntry.CommonColumnCount + 28];
			this.m_HasCustomFilter = (bool)value[SPUsageEntry.CommonColumnCount + 29];
			this.m_CheckInCheckOutRequired = (bool)value[SPUsageEntry.CommonColumnCount + 30];
			this.m_HasValidationFormulas = (bool)value[SPUsageEntry.CommonColumnCount + 31];
			this.m_HasWorkflows = (bool)value[SPUsageEntry.CommonColumnCount + 32];
			this.m_FieldTypesString = (string)value[SPUsageEntry.CommonColumnCount + 33];
			this.m_SystemList = (bool)value[SPUsageEntry.CommonColumnCount + 34];
			this.m_CustomFilterCount = (int)value[SPUsageEntry.CommonColumnCount + 35];
			this.m_CustomSortCount = (int)value[SPUsageEntry.CommonColumnCount + 36];
			this.m_GroupByCount = (int)value[SPUsageEntry.CommonColumnCount + 37];
		}

		// Token: 0x170025F8 RID: 9720
		// (get) Token: 0x06008110 RID: 33040 RVA: 0x003A36D7 File Offset: 0x003A18D7
		public override Type ParentType
		{
			get
			{
				return typeof(SPListInfoUsageDefinition);
			}
		}

		// Token: 0x170025F9 RID: 9721
		// (get) Token: 0x06008111 RID: 33041 RVA: 0x003A36E3 File Offset: 0x003A18E3
		// (set) Token: 0x06008112 RID: 33042 RVA: 0x003A36EB File Offset: 0x003A18EB
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x170025FA RID: 9722
		// (get) Token: 0x06008113 RID: 33043 RVA: 0x003A36F4 File Offset: 0x003A18F4
		// (set) Token: 0x06008114 RID: 33044 RVA: 0x003A36FC File Offset: 0x003A18FC
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x170025FB RID: 9723
		// (get) Token: 0x06008115 RID: 33045 RVA: 0x003A3705 File Offset: 0x003A1905
		// (set) Token: 0x06008116 RID: 33046 RVA: 0x003A370D File Offset: 0x003A190D
		public Guid ListId
		{
			get
			{
				return this.m_ListId;
			}
			set
			{
				this.m_ListId = value;
			}
		}

		// Token: 0x170025FC RID: 9724
		// (get) Token: 0x06008117 RID: 33047 RVA: 0x003A3716 File Offset: 0x003A1916
		// (set) Token: 0x06008118 RID: 33048 RVA: 0x003A371E File Offset: 0x003A191E
		public int BaseType
		{
			get
			{
				return this.m_BaseType;
			}
			set
			{
				this.m_BaseType = value;
			}
		}

		// Token: 0x170025FD RID: 9725
		// (get) Token: 0x06008119 RID: 33049 RVA: 0x003A3727 File Offset: 0x003A1927
		// (set) Token: 0x0600811A RID: 33050 RVA: 0x003A372F File Offset: 0x003A192F
		public int ServerTemplate
		{
			get
			{
				return this.m_ServerTemplate;
			}
			set
			{
				this.m_ServerTemplate = value;
			}
		}

		// Token: 0x170025FE RID: 9726
		// (get) Token: 0x0600811B RID: 33051 RVA: 0x003A3738 File Offset: 0x003A1938
		// (set) Token: 0x0600811C RID: 33052 RVA: 0x003A3740 File Offset: 0x003A1940
		public DateTime Created
		{
			get
			{
				return this.m_Created;
			}
			set
			{
				this.m_Created = value;
			}
		}

		// Token: 0x170025FF RID: 9727
		// (get) Token: 0x0600811D RID: 33053 RVA: 0x003A3749 File Offset: 0x003A1949
		// (set) Token: 0x0600811E RID: 33054 RVA: 0x003A3751 File Offset: 0x003A1951
		public Guid ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
			set
			{
				this.m_ScopeId = value;
			}
		}

		// Token: 0x17002600 RID: 9728
		// (get) Token: 0x0600811F RID: 33055 RVA: 0x003A375A File Offset: 0x003A195A
		// (set) Token: 0x06008120 RID: 33056 RVA: 0x003A3762 File Offset: 0x003A1962
		public DateTime Modified
		{
			get
			{
				return this.m_Modified;
			}
			set
			{
				this.m_Modified = value;
			}
		}

		// Token: 0x17002601 RID: 9729
		// (get) Token: 0x06008121 RID: 33057 RVA: 0x003A376B File Offset: 0x003A196B
		// (set) Token: 0x06008122 RID: 33058 RVA: 0x003A3773 File Offset: 0x003A1973
		public int Version
		{
			get
			{
				return this.m_Version;
			}
			set
			{
				this.m_Version = value;
			}
		}

		// Token: 0x17002602 RID: 9730
		// (get) Token: 0x06008123 RID: 33059 RVA: 0x003A377C File Offset: 0x003A197C
		// (set) Token: 0x06008124 RID: 33060 RVA: 0x003A3784 File Offset: 0x003A1984
		public Guid Template
		{
			get
			{
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
			}
		}

		// Token: 0x17002603 RID: 9731
		// (get) Token: 0x06008125 RID: 33061 RVA: 0x003A378D File Offset: 0x003A198D
		// (set) Token: 0x06008126 RID: 33062 RVA: 0x003A3795 File Offset: 0x003A1995
		public int ItemCount
		{
			get
			{
				return this.m_ItemCount;
			}
			set
			{
				this.m_ItemCount = value;
			}
		}

		// Token: 0x17002604 RID: 9732
		// (get) Token: 0x06008127 RID: 33063 RVA: 0x003A379E File Offset: 0x003A199E
		// (set) Token: 0x06008128 RID: 33064 RVA: 0x003A37A6 File Offset: 0x003A19A6
		public bool Followable
		{
			get
			{
				return this.m_Followable;
			}
			set
			{
				this.m_Followable = value;
			}
		}

		// Token: 0x17002605 RID: 9733
		// (get) Token: 0x06008129 RID: 33065 RVA: 0x003A37AF File Offset: 0x003A19AF
		// (set) Token: 0x0600812A RID: 33066 RVA: 0x003A37B7 File Offset: 0x003A19B7
		public int SampleType
		{
			get
			{
				return this.m_SampleType;
			}
			set
			{
				this.m_SampleType = value;
			}
		}

		// Token: 0x17002606 RID: 9734
		// (get) Token: 0x0600812B RID: 33067 RVA: 0x003A37C0 File Offset: 0x003A19C0
		// (set) Token: 0x0600812C RID: 33068 RVA: 0x003A37C8 File Offset: 0x003A19C8
		public double SamplePercentage
		{
			get
			{
				return this.m_SamplePercentage;
			}
			set
			{
				this.m_SamplePercentage = value;
			}
		}

		// Token: 0x17002607 RID: 9735
		// (get) Token: 0x0600812D RID: 33069 RVA: 0x003A37D1 File Offset: 0x003A19D1
		// (set) Token: 0x0600812E RID: 33070 RVA: 0x003A37D9 File Offset: 0x003A19D9
		public ulong Flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x17002608 RID: 9736
		// (get) Token: 0x0600812F RID: 33071 RVA: 0x003A37E2 File Offset: 0x003A19E2
		// (set) Token: 0x06008130 RID: 33072 RVA: 0x003A37EA File Offset: 0x003A19EA
		public bool IrmEnabled
		{
			get
			{
				return this.m_IrmEnabled;
			}
			set
			{
				this.m_IrmEnabled = value;
			}
		}

		// Token: 0x17002609 RID: 9737
		// (get) Token: 0x06008131 RID: 33073 RVA: 0x003A37F3 File Offset: 0x003A19F3
		// (set) Token: 0x06008132 RID: 33074 RVA: 0x003A37FB File Offset: 0x003A19FB
		public bool IrmExpire
		{
			get
			{
				return this.m_IrmExpire;
			}
			set
			{
				this.m_IrmExpire = value;
			}
		}

		// Token: 0x1700260A RID: 9738
		// (get) Token: 0x06008133 RID: 33075 RVA: 0x003A3804 File Offset: 0x003A1A04
		// (set) Token: 0x06008134 RID: 33076 RVA: 0x003A380C File Offset: 0x003A1A0C
		public bool IrmReject
		{
			get
			{
				return this.m_IrmReject;
			}
			set
			{
				this.m_IrmReject = value;
			}
		}

		// Token: 0x1700260B RID: 9739
		// (get) Token: 0x06008135 RID: 33077 RVA: 0x003A3815 File Offset: 0x003A1A15
		// (set) Token: 0x06008136 RID: 33078 RVA: 0x003A381D File Offset: 0x003A1A1D
		public Guid ContentDBId
		{
			get
			{
				return this.m_ContentDBId;
			}
			set
			{
				this.m_ContentDBId = value;
			}
		}

		// Token: 0x1700260C RID: 9740
		// (get) Token: 0x06008137 RID: 33079 RVA: 0x003A3826 File Offset: 0x003A1A26
		// (set) Token: 0x06008138 RID: 33080 RVA: 0x003A382E File Offset: 0x003A1A2E
		public int ViewsCount
		{
			get
			{
				return this.m_ViewsCount;
			}
			set
			{
				this.m_ViewsCount = value;
			}
		}

		// Token: 0x1700260D RID: 9741
		// (get) Token: 0x06008139 RID: 33081 RVA: 0x003A3837 File Offset: 0x003A1A37
		// (set) Token: 0x0600813A RID: 33082 RVA: 0x003A383F File Offset: 0x003A1A3F
		public int ContentTypesCount
		{
			get
			{
				return this.m_ContentTypesCount;
			}
			set
			{
				this.m_ContentTypesCount = value;
			}
		}

		// Token: 0x1700260E RID: 9742
		// (get) Token: 0x0600813B RID: 33083 RVA: 0x003A3848 File Offset: 0x003A1A48
		// (set) Token: 0x0600813C RID: 33084 RVA: 0x003A3850 File Offset: 0x003A1A50
		public int RequiredFieldsCount
		{
			get
			{
				return this.m_RequiredFieldsCount;
			}
			set
			{
				this.m_RequiredFieldsCount = value;
			}
		}

		// Token: 0x1700260F RID: 9743
		// (get) Token: 0x0600813D RID: 33085 RVA: 0x003A3859 File Offset: 0x003A1A59
		// (set) Token: 0x0600813E RID: 33086 RVA: 0x003A3861 File Offset: 0x003A1A61
		public int CustomFieldsCount
		{
			get
			{
				return this.m_CustomFieldsCount;
			}
			set
			{
				this.m_CustomFieldsCount = value;
			}
		}

		// Token: 0x17002610 RID: 9744
		// (get) Token: 0x0600813F RID: 33087 RVA: 0x003A386A File Offset: 0x003A1A6A
		// (set) Token: 0x06008140 RID: 33088 RVA: 0x003A3872 File Offset: 0x003A1A72
		public int DefaultItemOpenSetting
		{
			get
			{
				return this.m_DefaultItemOpenSetting;
			}
			set
			{
				this.m_DefaultItemOpenSetting = value;
			}
		}

		// Token: 0x17002611 RID: 9745
		// (get) Token: 0x06008141 RID: 33089 RVA: 0x003A387B File Offset: 0x003A1A7B
		// (set) Token: 0x06008142 RID: 33090 RVA: 0x003A3883 File Offset: 0x003A1A83
		public int VersioningSetting
		{
			get
			{
				return this.m_VersioningSetting;
			}
			set
			{
				this.m_VersioningSetting = value;
			}
		}

		// Token: 0x17002612 RID: 9746
		// (get) Token: 0x06008143 RID: 33091 RVA: 0x003A388C File Offset: 0x003A1A8C
		// (set) Token: 0x06008144 RID: 33092 RVA: 0x003A3894 File Offset: 0x003A1A94
		public bool CheckInCheckOutRequired
		{
			get
			{
				return this.m_CheckInCheckOutRequired;
			}
			set
			{
				this.m_CheckInCheckOutRequired = value;
			}
		}

		// Token: 0x17002613 RID: 9747
		// (get) Token: 0x06008145 RID: 33093 RVA: 0x003A389D File Offset: 0x003A1A9D
		// (set) Token: 0x06008146 RID: 33094 RVA: 0x003A38A5 File Offset: 0x003A1AA5
		public bool DefaultViewCustomized
		{
			get
			{
				return this.m_DefaultViewCustomized;
			}
			set
			{
				this.m_DefaultViewCustomized = value;
			}
		}

		// Token: 0x17002614 RID: 9748
		// (get) Token: 0x06008147 RID: 33095 RVA: 0x003A38AE File Offset: 0x003A1AAE
		// (set) Token: 0x06008148 RID: 33096 RVA: 0x003A38B6 File Offset: 0x003A1AB6
		public bool HasCustomDocumentTemplate
		{
			get
			{
				return this.m_HasCustomDocumentTemplate;
			}
			set
			{
				this.m_HasCustomDocumentTemplate = value;
			}
		}

		// Token: 0x17002615 RID: 9749
		// (get) Token: 0x06008149 RID: 33097 RVA: 0x003A38BF File Offset: 0x003A1ABF
		// (set) Token: 0x0600814A RID: 33098 RVA: 0x003A38C7 File Offset: 0x003A1AC7
		public bool HasCustomSortField
		{
			get
			{
				return this.m_HasCustomSortField;
			}
			set
			{
				this.m_HasCustomSortField = value;
			}
		}

		// Token: 0x17002616 RID: 9750
		// (get) Token: 0x0600814B RID: 33099 RVA: 0x003A38D0 File Offset: 0x003A1AD0
		// (set) Token: 0x0600814C RID: 33100 RVA: 0x003A38D8 File Offset: 0x003A1AD8
		public bool HasGroupByView
		{
			get
			{
				return this.m_HasGroupByView;
			}
			set
			{
				this.m_HasGroupByView = value;
			}
		}

		// Token: 0x17002617 RID: 9751
		// (get) Token: 0x0600814D RID: 33101 RVA: 0x003A38E1 File Offset: 0x003A1AE1
		// (set) Token: 0x0600814E RID: 33102 RVA: 0x003A38E9 File Offset: 0x003A1AE9
		public bool HasCustomFilter
		{
			get
			{
				return this.m_HasCustomFilter;
			}
			set
			{
				this.m_HasCustomFilter = value;
			}
		}

		// Token: 0x17002618 RID: 9752
		// (get) Token: 0x0600814F RID: 33103 RVA: 0x003A38F2 File Offset: 0x003A1AF2
		// (set) Token: 0x06008150 RID: 33104 RVA: 0x003A38FA File Offset: 0x003A1AFA
		public bool HasValidationFormulas
		{
			get
			{
				return this.m_HasValidationFormulas;
			}
			set
			{
				this.m_HasValidationFormulas = value;
			}
		}

		// Token: 0x17002619 RID: 9753
		// (get) Token: 0x06008151 RID: 33105 RVA: 0x003A3903 File Offset: 0x003A1B03
		// (set) Token: 0x06008152 RID: 33106 RVA: 0x003A390B File Offset: 0x003A1B0B
		public bool HasWorkflows
		{
			get
			{
				return this.m_HasWorkflows;
			}
			set
			{
				this.m_HasWorkflows = value;
			}
		}

		// Token: 0x1700261A RID: 9754
		// (get) Token: 0x06008153 RID: 33107 RVA: 0x003A3914 File Offset: 0x003A1B14
		// (set) Token: 0x06008154 RID: 33108 RVA: 0x003A391C File Offset: 0x003A1B1C
		public string FieldTypesString
		{
			get
			{
				return this.m_FieldTypesString;
			}
			set
			{
				this.m_FieldTypesString = value;
			}
		}

		// Token: 0x1700261B RID: 9755
		// (get) Token: 0x06008155 RID: 33109 RVA: 0x003A3925 File Offset: 0x003A1B25
		// (set) Token: 0x06008156 RID: 33110 RVA: 0x003A392D File Offset: 0x003A1B2D
		public bool SystemList
		{
			get
			{
				return this.m_SystemList;
			}
			set
			{
				this.m_SystemList = value;
			}
		}

		// Token: 0x1700261C RID: 9756
		// (get) Token: 0x06008157 RID: 33111 RVA: 0x003A3936 File Offset: 0x003A1B36
		// (set) Token: 0x06008158 RID: 33112 RVA: 0x003A393E File Offset: 0x003A1B3E
		public int CustomFilterCount
		{
			get
			{
				return this.m_CustomFilterCount;
			}
			set
			{
				this.m_CustomFilterCount = value;
			}
		}

		// Token: 0x1700261D RID: 9757
		// (get) Token: 0x06008159 RID: 33113 RVA: 0x003A3947 File Offset: 0x003A1B47
		// (set) Token: 0x0600815A RID: 33114 RVA: 0x003A394F File Offset: 0x003A1B4F
		public int CustomSortCount
		{
			get
			{
				return this.m_CustomSortCount;
			}
			set
			{
				this.m_CustomSortCount = value;
			}
		}

		// Token: 0x1700261E RID: 9758
		// (get) Token: 0x0600815B RID: 33115 RVA: 0x003A3958 File Offset: 0x003A1B58
		// (set) Token: 0x0600815C RID: 33116 RVA: 0x003A3960 File Offset: 0x003A1B60
		public int GroupByCount
		{
			get
			{
				return this.m_GroupByCount;
			}
			set
			{
				this.m_GroupByCount = value;
			}
		}

		// Token: 0x0600815D RID: 33117 RVA: 0x003A396C File Offset: 0x003A1B6C
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("WebId", this.m_WebId);
			info.AddValue("ListId", this.m_ListId);
			info.AddValue("BaseType", this.m_BaseType);
			info.AddValue("ServerTemplate", this.m_ServerTemplate);
			info.AddValue("Created", this.m_Created);
			info.AddValue("ScopeId", this.m_ScopeId);
			info.AddValue("Modified", this.m_Modified);
			info.AddValue("Version", this.m_Version);
			info.AddValue("Template", this.m_Template);
			info.AddValue("ItemCount", this.m_ItemCount);
			info.AddValue("Followable", this.m_Followable);
			info.AddValue("SampleType", this.m_SampleType);
			info.AddValue("SamplePercentage", this.m_SamplePercentage);
			info.AddValue("Flags", this.m_Flags);
			info.AddValue("IrmEnabled", this.m_IrmEnabled);
			info.AddValue("IrmExpire", this.m_IrmExpire);
			info.AddValue("IrmReject", this.m_IrmReject);
			info.AddValue("ContentDBId", this.m_ContentDBId);
			info.AddValue("ContentTypeCount", this.m_ContentTypesCount);
			info.AddValue("CustomFieldsCount", this.m_CustomFieldsCount);
			info.AddValue("RequiredFieldsCount", this.m_RequiredFieldsCount);
			info.AddValue("ViewsCount", this.m_ViewsCount);
			info.AddValue("DefaultItemOpenSetting", this.m_DefaultItemOpenSetting);
			info.AddValue("VersioningSetting", this.m_VersioningSetting);
			info.AddValue("DefaultViewCustomized", this.m_DefaultViewCustomized);
			info.AddValue("HasCustomDocumentTemplate", this.m_HasCustomDocumentTemplate);
			info.AddValue("HasCustomSortField", this.m_HasCustomSortField);
			info.AddValue("HasGroupByView", this.m_HasGroupByView);
			info.AddValue("HasCustomSortFilter", this.m_HasCustomFilter);
			info.AddValue("CheckInCheckOutRequired", this.m_CheckInCheckOutRequired);
			info.AddValue("HasValidationFormulas", this.m_HasValidationFormulas);
			info.AddValue("HasWorkflows", this.m_HasWorkflows);
			info.AddValue("FieldTypesString", this.m_FieldTypesString);
			info.AddValue("SystemList", this.m_SystemList);
			info.AddValue("CustomFilterCount", this.m_CustomFilterCount);
			info.AddValue("CustomSortCount", this.m_CustomSortCount);
			info.AddValue("GroupByCount", this.m_GroupByCount);
		}

		// Token: 0x040048A7 RID: 18599
		private Guid m_SiteId;

		// Token: 0x040048A8 RID: 18600
		private Guid m_WebId;

		// Token: 0x040048A9 RID: 18601
		private Guid m_ListId;

		// Token: 0x040048AA RID: 18602
		private int m_BaseType;

		// Token: 0x040048AB RID: 18603
		private int m_ServerTemplate;

		// Token: 0x040048AC RID: 18604
		private DateTime m_Created;

		// Token: 0x040048AD RID: 18605
		private Guid m_ScopeId;

		// Token: 0x040048AE RID: 18606
		private DateTime m_Modified;

		// Token: 0x040048AF RID: 18607
		private int m_Version;

		// Token: 0x040048B0 RID: 18608
		private Guid m_Template;

		// Token: 0x040048B1 RID: 18609
		private int m_ItemCount;

		// Token: 0x040048B2 RID: 18610
		private bool m_Followable;

		// Token: 0x040048B3 RID: 18611
		private int m_SampleType;

		// Token: 0x040048B4 RID: 18612
		private double m_SamplePercentage;

		// Token: 0x040048B5 RID: 18613
		private ulong m_Flags;

		// Token: 0x040048B6 RID: 18614
		private bool m_IrmEnabled;

		// Token: 0x040048B7 RID: 18615
		private bool m_IrmExpire;

		// Token: 0x040048B8 RID: 18616
		private bool m_IrmReject;

		// Token: 0x040048B9 RID: 18617
		private Guid m_ContentDBId;

		// Token: 0x040048BA RID: 18618
		private int m_ContentTypesCount;

		// Token: 0x040048BB RID: 18619
		private int m_CustomFieldsCount;

		// Token: 0x040048BC RID: 18620
		private int m_RequiredFieldsCount;

		// Token: 0x040048BD RID: 18621
		private int m_ViewsCount;

		// Token: 0x040048BE RID: 18622
		private int m_DefaultItemOpenSetting;

		// Token: 0x040048BF RID: 18623
		private int m_VersioningSetting;

		// Token: 0x040048C0 RID: 18624
		private bool m_DefaultViewCustomized;

		// Token: 0x040048C1 RID: 18625
		private bool m_HasCustomDocumentTemplate;

		// Token: 0x040048C2 RID: 18626
		private bool m_HasCustomSortField;

		// Token: 0x040048C3 RID: 18627
		private bool m_HasGroupByView;

		// Token: 0x040048C4 RID: 18628
		private bool m_HasCustomFilter;

		// Token: 0x040048C5 RID: 18629
		private bool m_CheckInCheckOutRequired;

		// Token: 0x040048C6 RID: 18630
		private bool m_HasValidationFormulas;

		// Token: 0x040048C7 RID: 18631
		private bool m_HasWorkflows;

		// Token: 0x040048C8 RID: 18632
		private string m_FieldTypesString;

		// Token: 0x040048C9 RID: 18633
		private bool m_SystemList;

		// Token: 0x040048CA RID: 18634
		private int m_CustomFilterCount;

		// Token: 0x040048CB RID: 18635
		private int m_CustomSortCount;

		// Token: 0x040048CC RID: 18636
		private int m_GroupByCount;
	}
}
