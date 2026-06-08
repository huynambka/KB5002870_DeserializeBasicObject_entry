using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001916 RID: 6422
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPAlert
	{
		// Token: 0x17004EB4 RID: 20148
		// (get) Token: 0x06010130 RID: 65840 RVA: 0x00653D3E File Offset: 0x00651F3E
		// (set) Token: 0x06010131 RID: 65841 RVA: 0x00653D46 File Offset: 0x00651F46
		public object Filter
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x17004EB5 RID: 20149
		// (get) Token: 0x06010132 RID: 65842 RVA: 0x00653D4F File Offset: 0x00651F4F
		// (set) Token: 0x06010133 RID: 65843 RVA: 0x00653D57 File Offset: 0x00651F57
		[XmlArrayItem("Property", IsNullable = false)]
		public DictionaryEntry[] Properties
		{
			get
			{
				return this.propertiesField;
			}
			set
			{
				this.propertiesField = value;
			}
		}

		// Token: 0x17004EB6 RID: 20150
		// (get) Token: 0x06010134 RID: 65844 RVA: 0x00653D60 File Offset: 0x00651F60
		// (set) Token: 0x06010135 RID: 65845 RVA: 0x00653D68 File Offset: 0x00651F68
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17004EB7 RID: 20151
		// (get) Token: 0x06010136 RID: 65846 RVA: 0x00653D71 File Offset: 0x00651F71
		// (set) Token: 0x06010137 RID: 65847 RVA: 0x00653D79 File Offset: 0x00651F79
		[XmlAttribute]
		public string Title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17004EB8 RID: 20152
		// (get) Token: 0x06010138 RID: 65848 RVA: 0x00653D82 File Offset: 0x00651F82
		// (set) Token: 0x06010139 RID: 65849 RVA: 0x00653D8A File Offset: 0x00651F8A
		[XmlAttribute]
		public SPAlertType AlertType
		{
			get
			{
				return this.alertTypeField;
			}
			set
			{
				this.alertTypeField = value;
			}
		}

		// Token: 0x17004EB9 RID: 20153
		// (get) Token: 0x0601013A RID: 65850 RVA: 0x00653D93 File Offset: 0x00651F93
		// (set) Token: 0x0601013B RID: 65851 RVA: 0x00653D9B File Offset: 0x00651F9B
		[XmlAttribute]
		public SPAlertEventType EventType
		{
			get
			{
				return this.eventTypeField;
			}
			set
			{
				this.eventTypeField = value;
			}
		}

		// Token: 0x17004EBA RID: 20154
		// (get) Token: 0x0601013C RID: 65852 RVA: 0x00653DA4 File Offset: 0x00651FA4
		// (set) Token: 0x0601013D RID: 65853 RVA: 0x00653DAC File Offset: 0x00651FAC
		[XmlAttribute]
		public string AlertTemplateName
		{
			get
			{
				return this.alertTemplateNameField;
			}
			set
			{
				this.alertTemplateNameField = value;
			}
		}

		// Token: 0x17004EBB RID: 20155
		// (get) Token: 0x0601013E RID: 65854 RVA: 0x00653DB5 File Offset: 0x00651FB5
		// (set) Token: 0x0601013F RID: 65855 RVA: 0x00653DBD File Offset: 0x00651FBD
		[XmlAttribute]
		public int UserId
		{
			get
			{
				return this.userIdField;
			}
			set
			{
				this.userIdField = value;
			}
		}

		// Token: 0x17004EBC RID: 20156
		// (get) Token: 0x06010140 RID: 65856 RVA: 0x00653DC6 File Offset: 0x00651FC6
		// (set) Token: 0x06010141 RID: 65857 RVA: 0x00653DCE File Offset: 0x00651FCE
		[XmlAttribute]
		public string WebId
		{
			get
			{
				return this.webIdField;
			}
			set
			{
				this.webIdField = value;
			}
		}

		// Token: 0x17004EBD RID: 20157
		// (get) Token: 0x06010142 RID: 65858 RVA: 0x00653DD7 File Offset: 0x00651FD7
		// (set) Token: 0x06010143 RID: 65859 RVA: 0x00653DDF File Offset: 0x00651FDF
		[XmlAttribute]
		public string ListId
		{
			get
			{
				return this.listIdField;
			}
			set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17004EBE RID: 20158
		// (get) Token: 0x06010144 RID: 65860 RVA: 0x00653DE8 File Offset: 0x00651FE8
		// (set) Token: 0x06010145 RID: 65861 RVA: 0x00653DF0 File Offset: 0x00651FF0
		[XmlAttribute]
		public string ParentId
		{
			get
			{
				return this.parentIdField;
			}
			set
			{
				this.parentIdField = value;
			}
		}

		// Token: 0x17004EBF RID: 20159
		// (get) Token: 0x06010146 RID: 65862 RVA: 0x00653DF9 File Offset: 0x00651FF9
		// (set) Token: 0x06010147 RID: 65863 RVA: 0x00653E01 File Offset: 0x00652001
		[XmlAttribute]
		public int ListItemIntId
		{
			get
			{
				return this.listItemIntIdField;
			}
			set
			{
				this.listItemIntIdField = value;
			}
		}

		// Token: 0x17004EC0 RID: 20160
		// (get) Token: 0x06010148 RID: 65864 RVA: 0x00653E0A File Offset: 0x0065200A
		// (set) Token: 0x06010149 RID: 65865 RVA: 0x00653E12 File Offset: 0x00652012
		[XmlIgnore]
		public bool ListItemIntIdSpecified
		{
			get
			{
				return this.listItemIntIdFieldSpecified;
			}
			set
			{
				this.listItemIntIdFieldSpecified = value;
			}
		}

		// Token: 0x17004EC1 RID: 20161
		// (get) Token: 0x0601014A RID: 65866 RVA: 0x00653E1B File Offset: 0x0065201B
		// (set) Token: 0x0601014B RID: 65867 RVA: 0x00653E23 File Offset: 0x00652023
		[XmlAttribute]
		public string DocId
		{
			get
			{
				return this.docIdField;
			}
			set
			{
				this.docIdField = value;
			}
		}

		// Token: 0x17004EC2 RID: 20162
		// (get) Token: 0x0601014C RID: 65868 RVA: 0x00653E2C File Offset: 0x0065202C
		// (set) Token: 0x0601014D RID: 65869 RVA: 0x00653E34 File Offset: 0x00652034
		[XmlAttribute]
		public string ListUrl
		{
			get
			{
				return this.listUrlField;
			}
			set
			{
				this.listUrlField = value;
			}
		}

		// Token: 0x17004EC3 RID: 20163
		// (get) Token: 0x0601014E RID: 65870 RVA: 0x00653E3D File Offset: 0x0065203D
		// (set) Token: 0x0601014F RID: 65871 RVA: 0x00653E45 File Offset: 0x00652045
		[XmlAttribute]
		public string ObjectUrl
		{
			get
			{
				return this.objectUrlField;
			}
			set
			{
				this.objectUrlField = value;
			}
		}

		// Token: 0x17004EC4 RID: 20164
		// (get) Token: 0x06010150 RID: 65872 RVA: 0x00653E4E File Offset: 0x0065204E
		// (set) Token: 0x06010151 RID: 65873 RVA: 0x00653E56 File Offset: 0x00652056
		[XmlAttribute]
		public bool AlwaysNotify
		{
			get
			{
				return this.alwaysNotifyField;
			}
			set
			{
				this.alwaysNotifyField = value;
			}
		}

		// Token: 0x17004EC5 RID: 20165
		// (get) Token: 0x06010152 RID: 65874 RVA: 0x00653E5F File Offset: 0x0065205F
		// (set) Token: 0x06010153 RID: 65875 RVA: 0x00653E67 File Offset: 0x00652067
		[XmlAttribute]
		public SPAlertFrequency NotifyFrequency
		{
			get
			{
				return this.notifyFrequencyField;
			}
			set
			{
				this.notifyFrequencyField = value;
			}
		}

		// Token: 0x17004EC6 RID: 20166
		// (get) Token: 0x06010154 RID: 65876 RVA: 0x00653E70 File Offset: 0x00652070
		// (set) Token: 0x06010155 RID: 65877 RVA: 0x00653E78 File Offset: 0x00652078
		[XmlAttribute]
		public DateTime NotifyTime
		{
			get
			{
				return this.notifyTimeField;
			}
			set
			{
				this.notifyTimeField = value;
			}
		}

		// Token: 0x17004EC7 RID: 20167
		// (get) Token: 0x06010156 RID: 65878 RVA: 0x00653E81 File Offset: 0x00652081
		// (set) Token: 0x06010157 RID: 65879 RVA: 0x00653E89 File Offset: 0x00652089
		[XmlIgnore]
		public bool NotifyTimeSpecified
		{
			get
			{
				return this.notifyTimeFieldSpecified;
			}
			set
			{
				this.notifyTimeFieldSpecified = value;
			}
		}

		// Token: 0x17004EC8 RID: 20168
		// (get) Token: 0x06010158 RID: 65880 RVA: 0x00653E92 File Offset: 0x00652092
		// (set) Token: 0x06010159 RID: 65881 RVA: 0x00653E9A File Offset: 0x0065209A
		[XmlAttribute]
		public SPAlertDeliveryChannels DeliveryChannel
		{
			get
			{
				return this.deliveryChannelField;
			}
			set
			{
				this.deliveryChannelField = value;
			}
		}

		// Token: 0x17004EC9 RID: 20169
		// (get) Token: 0x0601015A RID: 65882 RVA: 0x00653EA3 File Offset: 0x006520A3
		// (set) Token: 0x0601015B RID: 65883 RVA: 0x00653EAB File Offset: 0x006520AB
		[XmlIgnore]
		public bool DeliveryChannelSpecified
		{
			get
			{
				return this.deliveryChannelFieldSpecified;
			}
			set
			{
				this.deliveryChannelFieldSpecified = value;
			}
		}

		// Token: 0x17004ECA RID: 20170
		// (get) Token: 0x0601015C RID: 65884 RVA: 0x00653EB4 File Offset: 0x006520B4
		// (set) Token: 0x0601015D RID: 65885 RVA: 0x00653EBC File Offset: 0x006520BC
		[XmlAttribute]
		public SPAlertStatus Status
		{
			get
			{
				return this.statusField;
			}
			set
			{
				this.statusField = value;
			}
		}

		// Token: 0x0400A459 RID: 42073
		private object filterField;

		// Token: 0x0400A45A RID: 42074
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A45B RID: 42075
		private string idField;

		// Token: 0x0400A45C RID: 42076
		private string titleField;

		// Token: 0x0400A45D RID: 42077
		private SPAlertType alertTypeField;

		// Token: 0x0400A45E RID: 42078
		private SPAlertEventType eventTypeField;

		// Token: 0x0400A45F RID: 42079
		private string alertTemplateNameField;

		// Token: 0x0400A460 RID: 42080
		private int userIdField;

		// Token: 0x0400A461 RID: 42081
		private string webIdField;

		// Token: 0x0400A462 RID: 42082
		private string listIdField;

		// Token: 0x0400A463 RID: 42083
		private string parentIdField;

		// Token: 0x0400A464 RID: 42084
		private int listItemIntIdField;

		// Token: 0x0400A465 RID: 42085
		private bool listItemIntIdFieldSpecified;

		// Token: 0x0400A466 RID: 42086
		private string docIdField;

		// Token: 0x0400A467 RID: 42087
		private string listUrlField;

		// Token: 0x0400A468 RID: 42088
		private string objectUrlField;

		// Token: 0x0400A469 RID: 42089
		private bool alwaysNotifyField;

		// Token: 0x0400A46A RID: 42090
		private SPAlertFrequency notifyFrequencyField;

		// Token: 0x0400A46B RID: 42091
		private DateTime notifyTimeField;

		// Token: 0x0400A46C RID: 42092
		private bool notifyTimeFieldSpecified;

		// Token: 0x0400A46D RID: 42093
		private SPAlertDeliveryChannels deliveryChannelField;

		// Token: 0x0400A46E RID: 42094
		private bool deliveryChannelFieldSpecified;

		// Token: 0x0400A46F RID: 42095
		private SPAlertStatus statusField;
	}
}
