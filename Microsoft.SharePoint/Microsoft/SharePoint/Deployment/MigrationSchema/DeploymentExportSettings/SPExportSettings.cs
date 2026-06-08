using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x02001908 RID: 6408
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[XmlRoot("ExportSettings", Namespace = "urn:deployment-exportsettings-schema", IsNullable = false)]
	[Serializable]
	public class SPExportSettings
	{
		// Token: 0x060100B5 RID: 65717 RVA: 0x0065391E File Offset: 0x00651B1E
		public SPExportSettings()
		{
			this.exportPublicSchemaField = true;
			this.exportFrontEndFileStreamsField = true;
		}

		// Token: 0x17004E7A RID: 20090
		// (get) Token: 0x060100B6 RID: 65718 RVA: 0x00653934 File Offset: 0x00651B34
		// (set) Token: 0x060100B7 RID: 65719 RVA: 0x0065393C File Offset: 0x00651B3C
		[XmlArrayItem("DeploymentObject", typeof(SPExportObject), IsNullable = false)]
		public SPExportObject[] ExportObjects
		{
			get
			{
				return this.exportObjectsField;
			}
			set
			{
				this.exportObjectsField = value;
			}
		}

		// Token: 0x17004E7B RID: 20091
		// (get) Token: 0x060100B8 RID: 65720 RVA: 0x00653945 File Offset: 0x00651B45
		// (set) Token: 0x060100B9 RID: 65721 RVA: 0x0065394D File Offset: 0x00651B4D
		[XmlAttribute]
		public string SiteUrl
		{
			get
			{
				return this.siteUrlField;
			}
			set
			{
				this.siteUrlField = value;
			}
		}

		// Token: 0x17004E7C RID: 20092
		// (get) Token: 0x060100BA RID: 65722 RVA: 0x00653956 File Offset: 0x00651B56
		// (set) Token: 0x060100BB RID: 65723 RVA: 0x0065395E File Offset: 0x00651B5E
		[XmlAttribute]
		public string FileLocation
		{
			get
			{
				return this.fileLocationField;
			}
			set
			{
				this.fileLocationField = value;
			}
		}

		// Token: 0x17004E7D RID: 20093
		// (get) Token: 0x060100BC RID: 65724 RVA: 0x00653967 File Offset: 0x00651B67
		// (set) Token: 0x060100BD RID: 65725 RVA: 0x0065396F File Offset: 0x00651B6F
		[XmlAttribute]
		public string BaseFileName
		{
			get
			{
				return this.baseFileNameField;
			}
			set
			{
				this.baseFileNameField = value;
			}
		}

		// Token: 0x17004E7E RID: 20094
		// (get) Token: 0x060100BE RID: 65726 RVA: 0x00653978 File Offset: 0x00651B78
		// (set) Token: 0x060100BF RID: 65727 RVA: 0x00653980 File Offset: 0x00651B80
		[XmlAttribute]
		public SPIncludeSecurity IncludeSecurity
		{
			get
			{
				return this.includeSecurityField;
			}
			set
			{
				this.includeSecurityField = value;
			}
		}

		// Token: 0x17004E7F RID: 20095
		// (get) Token: 0x060100C0 RID: 65728 RVA: 0x00653989 File Offset: 0x00651B89
		// (set) Token: 0x060100C1 RID: 65729 RVA: 0x00653991 File Offset: 0x00651B91
		[XmlIgnore]
		public bool IncludeSecuritySpecified
		{
			get
			{
				return this.includeSecurityFieldSpecified;
			}
			set
			{
				this.includeSecurityFieldSpecified = value;
			}
		}

		// Token: 0x17004E80 RID: 20096
		// (get) Token: 0x060100C2 RID: 65730 RVA: 0x0065399A File Offset: 0x00651B9A
		// (set) Token: 0x060100C3 RID: 65731 RVA: 0x006539A2 File Offset: 0x00651BA2
		[XmlAttribute]
		public SPIncludeVersions IncludeVersions
		{
			get
			{
				return this.includeVersionsField;
			}
			set
			{
				this.includeVersionsField = value;
			}
		}

		// Token: 0x17004E81 RID: 20097
		// (get) Token: 0x060100C4 RID: 65732 RVA: 0x006539AB File Offset: 0x00651BAB
		// (set) Token: 0x060100C5 RID: 65733 RVA: 0x006539B3 File Offset: 0x00651BB3
		[XmlIgnore]
		public bool IncludeVersionsSpecified
		{
			get
			{
				return this.includeVersionsFieldSpecified;
			}
			set
			{
				this.includeVersionsFieldSpecified = value;
			}
		}

		// Token: 0x17004E82 RID: 20098
		// (get) Token: 0x060100C6 RID: 65734 RVA: 0x006539BC File Offset: 0x00651BBC
		// (set) Token: 0x060100C7 RID: 65735 RVA: 0x006539C4 File Offset: 0x00651BC4
		[XmlAttribute]
		public SPExportMethodType ExportMethod
		{
			get
			{
				return this.exportMethodField;
			}
			set
			{
				this.exportMethodField = value;
			}
		}

		// Token: 0x17004E83 RID: 20099
		// (get) Token: 0x060100C8 RID: 65736 RVA: 0x006539CD File Offset: 0x00651BCD
		// (set) Token: 0x060100C9 RID: 65737 RVA: 0x006539D5 File Offset: 0x00651BD5
		[XmlIgnore]
		public bool ExportMethodSpecified
		{
			get
			{
				return this.exportMethodFieldSpecified;
			}
			set
			{
				this.exportMethodFieldSpecified = value;
			}
		}

		// Token: 0x17004E84 RID: 20100
		// (get) Token: 0x060100CA RID: 65738 RVA: 0x006539DE File Offset: 0x00651BDE
		// (set) Token: 0x060100CB RID: 65739 RVA: 0x006539E6 File Offset: 0x00651BE6
		[XmlAttribute]
		public string ExportChangeToken
		{
			get
			{
				return this.exportChangeTokenField;
			}
			set
			{
				this.exportChangeTokenField = value;
			}
		}

		// Token: 0x17004E85 RID: 20101
		// (get) Token: 0x060100CC RID: 65740 RVA: 0x006539EF File Offset: 0x00651BEF
		// (set) Token: 0x060100CD RID: 65741 RVA: 0x006539F7 File Offset: 0x00651BF7
		[XmlAttribute]
		[DefaultValue(true)]
		public bool ExportPublicSchema
		{
			get
			{
				return this.exportPublicSchemaField;
			}
			set
			{
				this.exportPublicSchemaField = value;
			}
		}

		// Token: 0x17004E86 RID: 20102
		// (get) Token: 0x060100CE RID: 65742 RVA: 0x00653A00 File Offset: 0x00651C00
		// (set) Token: 0x060100CF RID: 65743 RVA: 0x00653A08 File Offset: 0x00651C08
		[XmlAttribute]
		[DefaultValue(true)]
		public bool ExportFrontEndFileStreams
		{
			get
			{
				return this.exportFrontEndFileStreamsField;
			}
			set
			{
				this.exportFrontEndFileStreamsField = value;
			}
		}

		// Token: 0x17004E87 RID: 20103
		// (get) Token: 0x060100D0 RID: 65744 RVA: 0x00653A11 File Offset: 0x00651C11
		// (set) Token: 0x060100D1 RID: 65745 RVA: 0x00653A19 File Offset: 0x00651C19
		[XmlAttribute]
		public bool ExcludeDependencies
		{
			get
			{
				return this.excludeDependenciesField;
			}
			set
			{
				this.excludeDependenciesField = value;
			}
		}

		// Token: 0x17004E88 RID: 20104
		// (get) Token: 0x060100D2 RID: 65746 RVA: 0x00653A22 File Offset: 0x00651C22
		// (set) Token: 0x060100D3 RID: 65747 RVA: 0x00653A2A File Offset: 0x00651C2A
		[XmlIgnore]
		public bool ExcludeDependenciesSpecified
		{
			get
			{
				return this.excludeDependenciesFieldSpecified;
			}
			set
			{
				this.excludeDependenciesFieldSpecified = value;
			}
		}

		// Token: 0x17004E89 RID: 20105
		// (get) Token: 0x060100D4 RID: 65748 RVA: 0x00653A33 File Offset: 0x00651C33
		// (set) Token: 0x060100D5 RID: 65749 RVA: 0x00653A3B File Offset: 0x00651C3B
		[XmlAttribute]
		public string ToolName
		{
			get
			{
				return this.toolNameField;
			}
			set
			{
				this.toolNameField = value;
			}
		}

		// Token: 0x17004E8A RID: 20106
		// (get) Token: 0x060100D6 RID: 65750 RVA: 0x00653A44 File Offset: 0x00651C44
		// (set) Token: 0x060100D7 RID: 65751 RVA: 0x00653A4C File Offset: 0x00651C4C
		[XmlAttribute]
		public SPUploadMethod UploadMethod
		{
			get
			{
				return this.uploadMethodField;
			}
			set
			{
				this.uploadMethodField = value;
			}
		}

		// Token: 0x17004E8B RID: 20107
		// (get) Token: 0x060100D8 RID: 65752 RVA: 0x00653A55 File Offset: 0x00651C55
		// (set) Token: 0x060100D9 RID: 65753 RVA: 0x00653A5D File Offset: 0x00651C5D
		[XmlIgnore]
		public bool UploadMethodSpecified
		{
			get
			{
				return this.uploadMethodFieldSpecified;
			}
			set
			{
				this.uploadMethodFieldSpecified = value;
			}
		}

		// Token: 0x17004E8C RID: 20108
		// (get) Token: 0x060100DA RID: 65754 RVA: 0x00653A66 File Offset: 0x00651C66
		// (set) Token: 0x060100DB RID: 65755 RVA: 0x00653A6E File Offset: 0x00651C6E
		[XmlAttribute]
		public SPSourceType SourceType
		{
			get
			{
				return this.sourceTypeField;
			}
			set
			{
				this.sourceTypeField = value;
			}
		}

		// Token: 0x17004E8D RID: 20109
		// (get) Token: 0x060100DC RID: 65756 RVA: 0x00653A77 File Offset: 0x00651C77
		// (set) Token: 0x060100DD RID: 65757 RVA: 0x00653A7F File Offset: 0x00651C7F
		[XmlIgnore]
		public bool SourceTypeSpecified
		{
			get
			{
				return this.sourceTypeFieldSpecified;
			}
			set
			{
				this.sourceTypeFieldSpecified = value;
			}
		}

		// Token: 0x17004E8E RID: 20110
		// (get) Token: 0x060100DE RID: 65758 RVA: 0x00653A88 File Offset: 0x00651C88
		// (set) Token: 0x060100DF RID: 65759 RVA: 0x00653A90 File Offset: 0x00651C90
		[XmlAttribute]
		public string DetailedSource
		{
			get
			{
				return this.detailedSourceField;
			}
			set
			{
				this.detailedSourceField = value;
			}
		}

		// Token: 0x17004E8F RID: 20111
		// (get) Token: 0x060100E0 RID: 65760 RVA: 0x00653A99 File Offset: 0x00651C99
		// (set) Token: 0x060100E1 RID: 65761 RVA: 0x00653AA1 File Offset: 0x00651CA1
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x0400A400 RID: 41984
		private SPExportObject[] exportObjectsField;

		// Token: 0x0400A401 RID: 41985
		private string siteUrlField;

		// Token: 0x0400A402 RID: 41986
		private string fileLocationField;

		// Token: 0x0400A403 RID: 41987
		private string baseFileNameField;

		// Token: 0x0400A404 RID: 41988
		private SPIncludeSecurity includeSecurityField;

		// Token: 0x0400A405 RID: 41989
		private bool includeSecurityFieldSpecified;

		// Token: 0x0400A406 RID: 41990
		private SPIncludeVersions includeVersionsField;

		// Token: 0x0400A407 RID: 41991
		private bool includeVersionsFieldSpecified;

		// Token: 0x0400A408 RID: 41992
		private SPExportMethodType exportMethodField;

		// Token: 0x0400A409 RID: 41993
		private bool exportMethodFieldSpecified;

		// Token: 0x0400A40A RID: 41994
		private string exportChangeTokenField;

		// Token: 0x0400A40B RID: 41995
		private bool exportPublicSchemaField;

		// Token: 0x0400A40C RID: 41996
		private bool exportFrontEndFileStreamsField;

		// Token: 0x0400A40D RID: 41997
		private bool excludeDependenciesField;

		// Token: 0x0400A40E RID: 41998
		private bool excludeDependenciesFieldSpecified;

		// Token: 0x0400A40F RID: 41999
		private string toolNameField;

		// Token: 0x0400A410 RID: 42000
		private SPUploadMethod uploadMethodField;

		// Token: 0x0400A411 RID: 42001
		private bool uploadMethodFieldSpecified;

		// Token: 0x0400A412 RID: 42002
		private SPSourceType sourceTypeField;

		// Token: 0x0400A413 RID: 42003
		private bool sourceTypeFieldSpecified;

		// Token: 0x0400A414 RID: 42004
		private string detailedSourceField;

		// Token: 0x0400A415 RID: 42005
		private XmlAttribute[] anyAttrField;
	}
}
