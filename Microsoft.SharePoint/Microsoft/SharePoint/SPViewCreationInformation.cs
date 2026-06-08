using System;
using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016FD RID: 5885
	[ClientCallableType(Name = "ViewCreationInformation", ServerTypeId = "{a3547807-7266-42f3-b055-afa6e840e458}", ValueObject = true)]
	internal class SPViewCreationInformation
	{
		// Token: 0x170049B6 RID: 18870
		// (get) Token: 0x0600F07D RID: 61565 RVA: 0x005E2A4F File Offset: 0x005E0C4F
		// (set) Token: 0x0600F07E RID: 61566 RVA: 0x005E2A57 File Offset: 0x005E0C57
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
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

		// Token: 0x170049B7 RID: 18871
		// (get) Token: 0x0600F07F RID: 61567 RVA: 0x005E2A60 File Offset: 0x005E0C60
		// (set) Token: 0x0600F080 RID: 61568 RVA: 0x005E2A68 File Offset: 0x005E0C68
		[ClientCallable]
		public StringCollection ViewFields
		{
			get
			{
				return this.m_viewFields;
			}
			set
			{
				this.m_viewFields = value;
			}
		}

		// Token: 0x170049B8 RID: 18872
		// (get) Token: 0x0600F081 RID: 61569 RVA: 0x005E2A71 File Offset: 0x005E0C71
		// (set) Token: 0x0600F082 RID: 61570 RVA: 0x005E2A79 File Offset: 0x005E0C79
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "SPViewCreationInformationQuery", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid XML fragment that conforms to CamlQueryRoot as specified in [MS-WSSCAML].")]
		public string Query
		{
			get
			{
				return this.m_query;
			}
			set
			{
				this.m_query = value;
			}
		}

		// Token: 0x170049B9 RID: 18873
		// (get) Token: 0x0600F083 RID: 61571 RVA: 0x005E2A82 File Offset: 0x005E0C82
		// (set) Token: 0x0600F084 RID: 61572 RVA: 0x005E2A8A File Offset: 0x005E0C8A
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		[DefaultValue(30)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647U)]
		public uint RowLimit
		{
			get
			{
				return this.m_rowLimit;
			}
			set
			{
				this.m_rowLimit = value;
			}
		}

		// Token: 0x170049BA RID: 18874
		// (get) Token: 0x0600F085 RID: 61573 RVA: 0x005E2A93 File Offset: 0x005E0C93
		// (set) Token: 0x0600F086 RID: 61574 RVA: 0x005E2A9B File Offset: 0x005E0C9B
		[ClientCallable]
		public bool Paged
		{
			get
			{
				return this.m_paged;
			}
			set
			{
				this.m_paged = value;
			}
		}

		// Token: 0x170049BB RID: 18875
		// (get) Token: 0x0600F087 RID: 61575 RVA: 0x005E2AA4 File Offset: 0x005E0CA4
		// (set) Token: 0x0600F088 RID: 61576 RVA: 0x005E2AAC File Offset: 0x005E0CAC
		[ClientCallable]
		public bool SetAsDefaultView
		{
			get
			{
				return this.m_setAsDefaultView;
			}
			set
			{
				this.m_setAsDefaultView = value;
			}
		}

		// Token: 0x170049BC RID: 18876
		// (get) Token: 0x0600F089 RID: 61577 RVA: 0x005E2AB5 File Offset: 0x005E0CB5
		// (set) Token: 0x0600F08A RID: 61578 RVA: 0x005E2ABD File Offset: 0x005E0CBD
		[ClientCallable(Name = "ViewTypeKind")]
		public SPViewCollection.SPViewType ViewType
		{
			get
			{
				return this.m_viewType;
			}
			set
			{
				this.m_viewType = value;
			}
		}

		// Token: 0x170049BD RID: 18877
		// (get) Token: 0x0600F08B RID: 61579 RVA: 0x005E2AC6 File Offset: 0x005E0CC6
		// (set) Token: 0x0600F08C RID: 61580 RVA: 0x005E2ACE File Offset: 0x005E0CCE
		[ClientCallable]
		public bool PersonalView
		{
			get
			{
				return this.m_personalView;
			}
			set
			{
				this.m_personalView = value;
			}
		}

		// Token: 0x170049BE RID: 18878
		// (get) Token: 0x0600F08D RID: 61581 RVA: 0x005E2AD7 File Offset: 0x005E0CD7
		// (set) Token: 0x0600F08E RID: 61582 RVA: 0x005E2ADF File Offset: 0x005E0CDF
		[ClientCallable]
		public int baseViewId
		{
			get
			{
				return this.m_baseViewId;
			}
			set
			{
				this.m_baseViewId = value;
			}
		}

		// Token: 0x0400961B RID: 38427
		private string m_title;

		// Token: 0x0400961C RID: 38428
		private StringCollection m_viewFields;

		// Token: 0x0400961D RID: 38429
		private string m_query;

		// Token: 0x0400961E RID: 38430
		private uint m_rowLimit = 30U;

		// Token: 0x0400961F RID: 38431
		private bool m_paged;

		// Token: 0x04009620 RID: 38432
		private bool m_setAsDefaultView;

		// Token: 0x04009621 RID: 38433
		private SPViewCollection.SPViewType m_viewType;

		// Token: 0x04009622 RID: 38434
		private bool m_personalView;

		// Token: 0x04009623 RID: 38435
		private int m_baseViewId = -1;
	}
}
