using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001521 RID: 5409
	[ClientCallableType(Name = "ListCreationInformation", ServerTypeId = "{e247b7fc-095e-4ea4-a4c9-c5d373723d8c}", ValueObject = true)]
	internal class SPListCreationInformation
	{
		// Token: 0x17004416 RID: 17430
		// (get) Token: 0x0600DD65 RID: 56677 RVA: 0x00572980 File Offset: 0x00570B80
		// (set) Token: 0x0600DD66 RID: 56678 RVA: 0x00572988 File Offset: 0x00570B88
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17004417 RID: 17431
		// (get) Token: 0x0600DD67 RID: 56679 RVA: 0x00572991 File Offset: 0x00570B91
		// (set) Token: 0x0600DD68 RID: 56680 RVA: 0x00572999 File Offset: 0x00570B99
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x17004418 RID: 17432
		// (get) Token: 0x0600DD69 RID: 56681 RVA: 0x005729A2 File Offset: 0x00570BA2
		// (set) Token: 0x0600DD6A RID: 56682 RVA: 0x005729AA File Offset: 0x00570BAA
		[ClientCallable]
		[PoundPercentUnsafe(ID = "2cb1206a-d63a-45d9-8926-b4334ef89bc5", AlternateNotImplemented = true)]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17004419 RID: 17433
		// (get) Token: 0x0600DD6B RID: 56683 RVA: 0x005729B3 File Offset: 0x00570BB3
		// (set) Token: 0x0600DD6C RID: 56684 RVA: 0x005729BB File Offset: 0x00570BBB
		[ClientCallable]
		public Guid TemplateFeatureId
		{
			get
			{
				return this.m_featureId;
			}
			set
			{
				this.m_featureId = value;
			}
		}

		// Token: 0x1700441A RID: 17434
		// (get) Token: 0x0600DD6D RID: 56685 RVA: 0x005729C4 File Offset: 0x00570BC4
		// (set) Token: 0x0600DD6E RID: 56686 RVA: 0x005729CC File Offset: 0x00570BCC
		[ClientCallable]
		public int TemplateType
		{
			get
			{
				return this.m_templateType;
			}
			set
			{
				this.m_templateType = value;
			}
		}

		// Token: 0x1700441B RID: 17435
		// (get) Token: 0x0600DD6F RID: 56687 RVA: 0x005729D5 File Offset: 0x00570BD5
		// (set) Token: 0x0600DD70 RID: 56688 RVA: 0x005729DD File Offset: 0x00570BDD
		[ClientCallable]
		public int DocumentTemplateType
		{
			get
			{
				return this.m_docTemplateType;
			}
			set
			{
				this.m_docTemplateType = value;
			}
		}

		// Token: 0x1700441C RID: 17436
		// (get) Token: 0x0600DD71 RID: 56689 RVA: 0x005729E6 File Offset: 0x00570BE6
		// (set) Token: 0x0600DD72 RID: 56690 RVA: 0x005729EE File Offset: 0x00570BEE
		[ClientCallable]
		public string CustomSchemaXml
		{
			get
			{
				return this.m_customSchemaXml;
			}
			set
			{
				this.m_customSchemaXml = value;
			}
		}

		// Token: 0x1700441D RID: 17437
		// (get) Token: 0x0600DD73 RID: 56691 RVA: 0x005729F7 File Offset: 0x00570BF7
		// (set) Token: 0x0600DD74 RID: 56692 RVA: 0x005729FF File Offset: 0x00570BFF
		[ClientCallable]
		public SPListTemplate.QuickLaunchOptions QuickLaunchOption
		{
			get
			{
				return this.m_quickLaunchOption;
			}
			set
			{
				this.m_quickLaunchOption = value;
			}
		}

		// Token: 0x1700441E RID: 17438
		// (get) Token: 0x0600DD75 RID: 56693 RVA: 0x00572A08 File Offset: 0x00570C08
		// (set) Token: 0x0600DD76 RID: 56694 RVA: 0x00572A10 File Offset: 0x00570C10
		[ClientCallableConstraint(FixedId = "ExternalDataSourceProperties", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either null or a CSOM dictionary. If a dictionary is specified, it MUST have LobSystemInstance, EntityNamespace, Entity and SpecificFinder properties and their values.")]
		[ClientCallable]
		public IDictionary<string, string> DataSourceProperties
		{
			get
			{
				return this.m_datasrc;
			}
			set
			{
				this.m_datasrc = value;
			}
		}

		// Token: 0x1700441F RID: 17439
		// (get) Token: 0x0600DD77 RID: 56695 RVA: 0x00572A19 File Offset: 0x00570C19
		// (set) Token: 0x0600DD78 RID: 56696 RVA: 0x00572A21 File Offset: 0x00570C21
		[ClientCallable]
		public SPListTemplate ListTemplate { get; set; }

		// Token: 0x04008B64 RID: 35684
		private string m_title;

		// Token: 0x04008B65 RID: 35685
		private string m_description;

		// Token: 0x04008B66 RID: 35686
		private string m_url;

		// Token: 0x04008B67 RID: 35687
		private Guid m_featureId;

		// Token: 0x04008B68 RID: 35688
		private int m_templateType;

		// Token: 0x04008B69 RID: 35689
		private int m_docTemplateType;

		// Token: 0x04008B6A RID: 35690
		private string m_customSchemaXml;

		// Token: 0x04008B6B RID: 35691
		private SPListTemplate.QuickLaunchOptions m_quickLaunchOption;

		// Token: 0x04008B6C RID: 35692
		private IDictionary<string, string> m_datasrc;
	}
}
