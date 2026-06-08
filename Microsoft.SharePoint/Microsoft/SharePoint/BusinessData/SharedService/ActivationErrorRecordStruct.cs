using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003739 RID: 14137
	[DataContract(Name = "ActivationErrorRecordStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ActivationErrorRecordStruct
	{
		// Token: 0x06020B0C RID: 133900 RVA: 0x00B597A4 File Offset: 0x00B579A4
		internal ActivationErrorRecordStruct(IDataRecord record)
		{
			this.errorCode = Convert.ToInt32(record["ErrorCode"], CultureInfo.InvariantCulture);
			this.containingEntityName = (string)record["ContainingEntityName"];
			this.containingEntityNamespace = (string)record["ContainingEntityNamespace"];
			this.containingEntityVersion = (string)record["ContainingEntityVersion"];
			this.containingMethodName = ((record["ContainingMethodName"] != DBNull.Value) ? ((string)record["ContainingMethodName"]) : null);
			this.containingParameterName = ((record["ContainingParameterName"] != DBNull.Value) ? ((string)record["ContainingParameterName"]) : null);
			this.containingTypeDescriptorName = ((record["ContainingTypeDescriptorName"] != DBNull.Value) ? ((string)record["ContainingTypeDescriptorName"]) : null);
			this.containingTypeDescriptorId = ((record["ContainingTypeDescriptorId"] != DBNull.Value) ? Convert.ToUInt32(record["ContainingTypeDescriptorId"], CultureInfo.InvariantCulture) : 0U);
			this.containingAssociationGroupName = ((record["ContainingAssociationGroupName"] != DBNull.Value) ? ((string)record["ContainingAssociationGroupName"]) : null);
			this.tDIDReferenceName = ((record["TDIDReferenceName"] != DBNull.Value) ? ((string)record["TDIDReferenceName"]) : null);
			this.tDIDReferenceTypeName = ((record["TDIDReferenceTypeName"] != DBNull.Value) ? ((string)record["TDIDReferenceTypeName"]) : null);
			this.tDIDEntityReferenceName = ((record["TDIDEntityReferenceName"] != DBNull.Value) ? ((string)record["TDIDEntityReferenceName"]) : null);
			this.tDIDEntityReferenceNamespace = ((record["TDIDEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["TDIDEntityReferenceNamespace"]) : null);
			this.tDAssociationReferenceName = ((record["TDAssociationReferenceName"] != DBNull.Value) ? ((string)record["TDAssociationReferenceName"]) : null);
			this.tDAssociationEntityReferenceName = ((record["TDAssociationEntityReferenceName"] != DBNull.Value) ? ((string)record["TDAssociationEntityReferenceName"]) : null);
			this.tDAssociationEntityReferenceNamespace = ((record["TDAssociationEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["TDAssociationEntityReferenceNamespace"]) : null);
			this.aGAssociationReferenceName = ((record["AGAssociationReferenceName"] != DBNull.Value) ? ((string)record["AGAssociationReferenceName"]) : null);
			this.aGAssociationEntityReferenceName = ((record["AGAssociationEntityReferenceName"] != DBNull.Value) ? ((string)record["AGAssociationEntityReferenceName"]) : null);
			this.aGAssociationEntityReferenceNamespace = ((record["AGAssociationEntityReferenceNamespace"] != DBNull.Value) ? ((string)record["AGAssociationEntityReferenceNamespace"]) : null);
		}

		// Token: 0x1700A682 RID: 42626
		// (get) Token: 0x06020B0D RID: 133901 RVA: 0x00B59A9E File Offset: 0x00B57C9E
		// (set) Token: 0x06020B0E RID: 133902 RVA: 0x00B59AA6 File Offset: 0x00B57CA6
		public int ErrorCode
		{
			get
			{
				return this.errorCode;
			}
			set
			{
				this.errorCode = value;
			}
		}

		// Token: 0x1700A683 RID: 42627
		// (get) Token: 0x06020B0F RID: 133903 RVA: 0x00B59AAF File Offset: 0x00B57CAF
		// (set) Token: 0x06020B10 RID: 133904 RVA: 0x00B59AB7 File Offset: 0x00B57CB7
		public string ContainingEntityName
		{
			get
			{
				return this.containingEntityName;
			}
			set
			{
				this.containingEntityName = value;
			}
		}

		// Token: 0x1700A684 RID: 42628
		// (get) Token: 0x06020B11 RID: 133905 RVA: 0x00B59AC0 File Offset: 0x00B57CC0
		// (set) Token: 0x06020B12 RID: 133906 RVA: 0x00B59AC8 File Offset: 0x00B57CC8
		public string ContainingEntityNamespace
		{
			get
			{
				return this.containingEntityNamespace;
			}
			set
			{
				this.containingEntityNamespace = value;
			}
		}

		// Token: 0x1700A685 RID: 42629
		// (get) Token: 0x06020B13 RID: 133907 RVA: 0x00B59AD1 File Offset: 0x00B57CD1
		// (set) Token: 0x06020B14 RID: 133908 RVA: 0x00B59AD9 File Offset: 0x00B57CD9
		public string ContainingEntityVersion
		{
			get
			{
				return this.containingEntityVersion;
			}
			set
			{
				this.containingEntityVersion = value;
			}
		}

		// Token: 0x1700A686 RID: 42630
		// (get) Token: 0x06020B15 RID: 133909 RVA: 0x00B59AE2 File Offset: 0x00B57CE2
		// (set) Token: 0x06020B16 RID: 133910 RVA: 0x00B59AEA File Offset: 0x00B57CEA
		public string ContainingMethodName
		{
			get
			{
				return this.containingMethodName;
			}
			set
			{
				this.containingMethodName = value;
			}
		}

		// Token: 0x1700A687 RID: 42631
		// (get) Token: 0x06020B17 RID: 133911 RVA: 0x00B59AF3 File Offset: 0x00B57CF3
		// (set) Token: 0x06020B18 RID: 133912 RVA: 0x00B59AFB File Offset: 0x00B57CFB
		public string ContainingParameterName
		{
			get
			{
				return this.containingParameterName;
			}
			set
			{
				this.containingParameterName = value;
			}
		}

		// Token: 0x1700A688 RID: 42632
		// (get) Token: 0x06020B19 RID: 133913 RVA: 0x00B59B04 File Offset: 0x00B57D04
		// (set) Token: 0x06020B1A RID: 133914 RVA: 0x00B59B0C File Offset: 0x00B57D0C
		public string ContainingTypeDescriptorName
		{
			get
			{
				return this.containingTypeDescriptorName;
			}
			set
			{
				this.containingTypeDescriptorName = value;
			}
		}

		// Token: 0x1700A689 RID: 42633
		// (get) Token: 0x06020B1B RID: 133915 RVA: 0x00B59B15 File Offset: 0x00B57D15
		// (set) Token: 0x06020B1C RID: 133916 RVA: 0x00B59B1D File Offset: 0x00B57D1D
		public uint ContainingTypeDescriptorId
		{
			get
			{
				return this.containingTypeDescriptorId;
			}
			set
			{
				this.containingTypeDescriptorId = value;
			}
		}

		// Token: 0x1700A68A RID: 42634
		// (get) Token: 0x06020B1D RID: 133917 RVA: 0x00B59B26 File Offset: 0x00B57D26
		// (set) Token: 0x06020B1E RID: 133918 RVA: 0x00B59B2E File Offset: 0x00B57D2E
		public string ContainingAssociationGroupName
		{
			get
			{
				return this.containingAssociationGroupName;
			}
			set
			{
				this.containingAssociationGroupName = value;
			}
		}

		// Token: 0x1700A68B RID: 42635
		// (get) Token: 0x06020B1F RID: 133919 RVA: 0x00B59B37 File Offset: 0x00B57D37
		// (set) Token: 0x06020B20 RID: 133920 RVA: 0x00B59B3F File Offset: 0x00B57D3F
		public string TDIDReferenceName
		{
			get
			{
				return this.tDIDReferenceName;
			}
			set
			{
				this.tDIDReferenceName = value;
			}
		}

		// Token: 0x1700A68C RID: 42636
		// (get) Token: 0x06020B21 RID: 133921 RVA: 0x00B59B48 File Offset: 0x00B57D48
		// (set) Token: 0x06020B22 RID: 133922 RVA: 0x00B59B50 File Offset: 0x00B57D50
		public string TDIDReferenceTypeName
		{
			get
			{
				return this.tDIDReferenceTypeName;
			}
			set
			{
				this.tDIDReferenceTypeName = value;
			}
		}

		// Token: 0x1700A68D RID: 42637
		// (get) Token: 0x06020B23 RID: 133923 RVA: 0x00B59B59 File Offset: 0x00B57D59
		// (set) Token: 0x06020B24 RID: 133924 RVA: 0x00B59B61 File Offset: 0x00B57D61
		public string TDIDEntityReferenceName
		{
			get
			{
				return this.tDIDEntityReferenceName;
			}
			set
			{
				this.tDIDEntityReferenceName = value;
			}
		}

		// Token: 0x1700A68E RID: 42638
		// (get) Token: 0x06020B25 RID: 133925 RVA: 0x00B59B6A File Offset: 0x00B57D6A
		// (set) Token: 0x06020B26 RID: 133926 RVA: 0x00B59B72 File Offset: 0x00B57D72
		public string TDIDEntityReferenceNamespace
		{
			get
			{
				return this.tDIDEntityReferenceNamespace;
			}
			set
			{
				this.tDIDEntityReferenceNamespace = value;
			}
		}

		// Token: 0x1700A68F RID: 42639
		// (get) Token: 0x06020B27 RID: 133927 RVA: 0x00B59B7B File Offset: 0x00B57D7B
		// (set) Token: 0x06020B28 RID: 133928 RVA: 0x00B59B83 File Offset: 0x00B57D83
		public string TDAssociationReferenceName
		{
			get
			{
				return this.tDAssociationReferenceName;
			}
			set
			{
				this.tDAssociationReferenceName = value;
			}
		}

		// Token: 0x1700A690 RID: 42640
		// (get) Token: 0x06020B29 RID: 133929 RVA: 0x00B59B8C File Offset: 0x00B57D8C
		// (set) Token: 0x06020B2A RID: 133930 RVA: 0x00B59B94 File Offset: 0x00B57D94
		public string TDAssociationEntityReferenceName
		{
			get
			{
				return this.tDAssociationEntityReferenceName;
			}
			set
			{
				this.tDAssociationEntityReferenceName = value;
			}
		}

		// Token: 0x1700A691 RID: 42641
		// (get) Token: 0x06020B2B RID: 133931 RVA: 0x00B59B9D File Offset: 0x00B57D9D
		// (set) Token: 0x06020B2C RID: 133932 RVA: 0x00B59BA5 File Offset: 0x00B57DA5
		public string TDAssociationEntityReferenceNamespace
		{
			get
			{
				return this.tDAssociationEntityReferenceNamespace;
			}
			set
			{
				this.tDAssociationEntityReferenceNamespace = value;
			}
		}

		// Token: 0x1700A692 RID: 42642
		// (get) Token: 0x06020B2D RID: 133933 RVA: 0x00B59BAE File Offset: 0x00B57DAE
		// (set) Token: 0x06020B2E RID: 133934 RVA: 0x00B59BB6 File Offset: 0x00B57DB6
		public string AGAssociationReferenceName
		{
			get
			{
				return this.aGAssociationReferenceName;
			}
			set
			{
				this.aGAssociationReferenceName = value;
			}
		}

		// Token: 0x1700A693 RID: 42643
		// (get) Token: 0x06020B2F RID: 133935 RVA: 0x00B59BBF File Offset: 0x00B57DBF
		// (set) Token: 0x06020B30 RID: 133936 RVA: 0x00B59BC7 File Offset: 0x00B57DC7
		public string AGAssociationEntityReferenceName
		{
			get
			{
				return this.aGAssociationEntityReferenceName;
			}
			set
			{
				this.aGAssociationEntityReferenceName = value;
			}
		}

		// Token: 0x1700A694 RID: 42644
		// (get) Token: 0x06020B31 RID: 133937 RVA: 0x00B59BD0 File Offset: 0x00B57DD0
		// (set) Token: 0x06020B32 RID: 133938 RVA: 0x00B59BD8 File Offset: 0x00B57DD8
		public string AGAssociationEntityReferenceNamespace
		{
			get
			{
				return this.aGAssociationEntityReferenceNamespace;
			}
			set
			{
				this.aGAssociationEntityReferenceNamespace = value;
			}
		}

		// Token: 0x0401AA3F RID: 109119
		[DataMember]
		private int errorCode;

		// Token: 0x0401AA40 RID: 109120
		[DataMember]
		private string containingEntityName;

		// Token: 0x0401AA41 RID: 109121
		[DataMember]
		private string containingEntityNamespace;

		// Token: 0x0401AA42 RID: 109122
		[DataMember]
		private string containingEntityVersion;

		// Token: 0x0401AA43 RID: 109123
		[DataMember]
		private string containingMethodName;

		// Token: 0x0401AA44 RID: 109124
		[DataMember]
		private string containingParameterName;

		// Token: 0x0401AA45 RID: 109125
		[DataMember]
		private string containingTypeDescriptorName;

		// Token: 0x0401AA46 RID: 109126
		[DataMember]
		private uint containingTypeDescriptorId;

		// Token: 0x0401AA47 RID: 109127
		[DataMember]
		private string containingAssociationGroupName;

		// Token: 0x0401AA48 RID: 109128
		[DataMember]
		private string tDIDReferenceName;

		// Token: 0x0401AA49 RID: 109129
		[DataMember]
		private string tDIDReferenceTypeName;

		// Token: 0x0401AA4A RID: 109130
		[DataMember]
		private string tDIDEntityReferenceName;

		// Token: 0x0401AA4B RID: 109131
		[DataMember]
		private string tDIDEntityReferenceNamespace;

		// Token: 0x0401AA4C RID: 109132
		[DataMember]
		private string tDAssociationReferenceName;

		// Token: 0x0401AA4D RID: 109133
		[DataMember]
		private string tDAssociationEntityReferenceName;

		// Token: 0x0401AA4E RID: 109134
		[DataMember]
		private string tDAssociationEntityReferenceNamespace;

		// Token: 0x0401AA4F RID: 109135
		[DataMember]
		private string aGAssociationReferenceName;

		// Token: 0x0401AA50 RID: 109136
		[DataMember]
		private string aGAssociationEntityReferenceName;

		// Token: 0x0401AA51 RID: 109137
		[DataMember]
		private string aGAssociationEntityReferenceNamespace;
	}
}
