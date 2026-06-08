using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001515 RID: 5397
	[ClientCallableType(Name = "ListItemCreationInformation", ServerTypeId = "{54cdbee5-0897-44ac-829f-411557fa11be}", ValueObject = true)]
	internal class SPListItemCreationInformation
	{
		// Token: 0x170043CC RID: 17356
		// (get) Token: 0x0600DC34 RID: 56372 RVA: 0x005697F0 File Offset: 0x005679F0
		// (set) Token: 0x0600DC35 RID: 56373 RVA: 0x005697F8 File Offset: 0x005679F8
		[ClientCallableConstraint(FixedId = "FolderUrlCustom", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either null or the empty string or a server-relative URL or an absolute URL.")]
		[ClientCallableConstraint(FixedId = "FolderUrlWithinList", Type = ClientCallableConstraintType.Custom, Value = "If the value is not null or the empty string, it MUST point to a location within the list.")]
		[ClientCallable]
		public string FolderUrl
		{
			get
			{
				return this.m_folderUrl;
			}
			set
			{
				this.m_folderUrl = value;
			}
		}

		// Token: 0x170043CD RID: 17357
		// (get) Token: 0x0600DC36 RID: 56374 RVA: 0x00569801 File Offset: 0x00567A01
		// (set) Token: 0x0600DC37 RID: 56375 RVA: 0x00569809 File Offset: 0x00567A09
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "filetype", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either FileSystemObjectType.File or FileSystemObjectType.Folder")]
		public SPFileSystemObjectType UnderlyingObjectType
		{
			get
			{
				return this.m_underlyingObjectType;
			}
			set
			{
				this.m_underlyingObjectType = value;
			}
		}

		// Token: 0x170043CE RID: 17358
		// (get) Token: 0x0600DC38 RID: 56376 RVA: 0x00569812 File Offset: 0x00567A12
		// (set) Token: 0x0600DC39 RID: 56377 RVA: 0x0056981A File Offset: 0x00567A1A
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: \\x00-\\x1FF, \\x22, \\x23, \\x25, \\x26, \\x2A, \\x3A, \\x3C, x3E, \\x3F, \\x5C and \\x7B-\\x9F.")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		public string LeafName
		{
			get
			{
				return this.m_leafName;
			}
			set
			{
				this.m_leafName = value;
			}
		}

		// Token: 0x04008AE9 RID: 35561
		private string m_folderUrl;

		// Token: 0x04008AEA RID: 35562
		private SPFileSystemObjectType m_underlyingObjectType;

		// Token: 0x04008AEB RID: 35563
		private string m_leafName;
	}
}
