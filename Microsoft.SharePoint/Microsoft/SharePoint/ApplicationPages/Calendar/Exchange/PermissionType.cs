using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E44 RID: 3652
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class PermissionType : BasePermissionType
	{
		// Token: 0x17002F27 RID: 12071
		// (get) Token: 0x06009B21 RID: 39713 RVA: 0x0040ABED File Offset: 0x00408DED
		// (set) Token: 0x06009B22 RID: 39714 RVA: 0x0040ABF5 File Offset: 0x00408DF5
		[XmlElement(Order = 0)]
		public PermissionReadAccessType ReadItems
		{
			get
			{
				return this.readItemsField;
			}
			set
			{
				this.readItemsField = value;
			}
		}

		// Token: 0x17002F28 RID: 12072
		// (get) Token: 0x06009B23 RID: 39715 RVA: 0x0040ABFE File Offset: 0x00408DFE
		// (set) Token: 0x06009B24 RID: 39716 RVA: 0x0040AC06 File Offset: 0x00408E06
		[XmlIgnore]
		public bool ReadItemsSpecified
		{
			get
			{
				return this.readItemsFieldSpecified;
			}
			set
			{
				this.readItemsFieldSpecified = value;
			}
		}

		// Token: 0x17002F29 RID: 12073
		// (get) Token: 0x06009B25 RID: 39717 RVA: 0x0040AC0F File Offset: 0x00408E0F
		// (set) Token: 0x06009B26 RID: 39718 RVA: 0x0040AC17 File Offset: 0x00408E17
		[XmlElement(Order = 1)]
		public PermissionLevelType PermissionLevel
		{
			get
			{
				return this.permissionLevelField;
			}
			set
			{
				this.permissionLevelField = value;
			}
		}

		// Token: 0x040058B5 RID: 22709
		private PermissionReadAccessType readItemsField;

		// Token: 0x040058B6 RID: 22710
		private bool readItemsFieldSpecified;

		// Token: 0x040058B7 RID: 22711
		private PermissionLevelType permissionLevelField;
	}
}
