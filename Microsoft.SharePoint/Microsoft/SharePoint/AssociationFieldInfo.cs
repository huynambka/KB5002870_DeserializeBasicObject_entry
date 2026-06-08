using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B0 RID: 5040
	internal class AssociationFieldInfo
	{
		// Token: 0x17003CFA RID: 15610
		// (get) Token: 0x0600C9AC RID: 51628 RVA: 0x0050AC4B File Offset: 0x00508E4B
		// (set) Token: 0x0600C9AD RID: 51629 RVA: 0x0050AC53 File Offset: 0x00508E53
		internal IAssociation Association
		{
			get
			{
				return this.m_assoc;
			}
			set
			{
				this.m_assoc = value;
			}
		}

		// Token: 0x17003CFB RID: 15611
		// (get) Token: 0x0600C9AE RID: 51630 RVA: 0x0050AC5C File Offset: 0x00508E5C
		// (set) Token: 0x0600C9AF RID: 51631 RVA: 0x0050AC64 File Offset: 0x00508E64
		internal IEntity ForeignKeyEntity
		{
			get
			{
				return this.m_entForeignKey;
			}
			set
			{
				this.m_entForeignKey = value;
			}
		}

		// Token: 0x17003CFC RID: 15612
		// (get) Token: 0x0600C9B0 RID: 51632 RVA: 0x0050AC6D File Offset: 0x00508E6D
		// (set) Token: 0x0600C9B1 RID: 51633 RVA: 0x0050AC75 File Offset: 0x00508E75
		internal int EntityCounter
		{
			get
			{
				return this.m_iEntityCounter;
			}
			set
			{
				this.m_iEntityCounter = value;
			}
		}

		// Token: 0x17003CFD RID: 15613
		// (get) Token: 0x0600C9B2 RID: 51634 RVA: 0x0050AC7E File Offset: 0x00508E7E
		// (set) Token: 0x0600C9B3 RID: 51635 RVA: 0x0050AC86 File Offset: 0x00508E86
		internal bool FieldRequired
		{
			get
			{
				return this.m_fFieldRequired;
			}
			set
			{
				this.m_fFieldRequired = value;
			}
		}

		// Token: 0x17003CFE RID: 15614
		// (get) Token: 0x0600C9B4 RID: 51636 RVA: 0x0050AC8F File Offset: 0x00508E8F
		// (set) Token: 0x0600C9B5 RID: 51637 RVA: 0x0050AC97 File Offset: 0x00508E97
		internal List<AssociationFieldInfo.ForeignKeyFieldInfo> ForeignKeyFields
		{
			get
			{
				return this.m_lstfkfiForeignKeys;
			}
			set
			{
				this.m_lstfkfiForeignKeys = value;
			}
		}

		// Token: 0x04008226 RID: 33318
		private IAssociation m_assoc;

		// Token: 0x04008227 RID: 33319
		private IEntity m_entForeignKey;

		// Token: 0x04008228 RID: 33320
		private int m_iEntityCounter;

		// Token: 0x04008229 RID: 33321
		private bool m_fFieldRequired;

		// Token: 0x0400822A RID: 33322
		private List<AssociationFieldInfo.ForeignKeyFieldInfo> m_lstfkfiForeignKeys;

		// Token: 0x020013B1 RID: 5041
		internal struct ForeignKeyFieldInfo
		{
			// Token: 0x17003CFF RID: 15615
			// (get) Token: 0x0600C9B7 RID: 51639 RVA: 0x0050ACA8 File Offset: 0x00508EA8
			internal IField LocalEntityField
			{
				get
				{
					return this.m_ifld;
				}
			}

			// Token: 0x17003D00 RID: 15616
			// (get) Token: 0x0600C9B8 RID: 51640 RVA: 0x0050ACB0 File Offset: 0x00508EB0
			internal int ForeignEntityIdentifierIndex
			{
				get
				{
					return this.m_iid;
				}
			}

			// Token: 0x0600C9B9 RID: 51641 RVA: 0x0050ACB8 File Offset: 0x00508EB8
			internal ForeignKeyFieldInfo(IField ifld, int iid)
			{
				this.m_ifld = ifld;
				this.m_iid = iid;
			}

			// Token: 0x0400822B RID: 33323
			private IField m_ifld;

			// Token: 0x0400822C RID: 33324
			private int m_iid;
		}
	}
}
