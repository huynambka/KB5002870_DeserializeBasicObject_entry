using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001516 RID: 5398
	[ClientCallableType(Name = "ListItemCreationInformationUsingPath", ServerTypeId = "{b3776c4e-509d-4bed-983f-cddc43118e30}", ValueObject = true, IsBeta = true)]
	internal class SPListItemCreationInformationUsingPath
	{
		// Token: 0x170043CF RID: 17359
		// (get) Token: 0x0600DC3B RID: 56379 RVA: 0x0056982B File Offset: 0x00567A2B
		// (set) Token: 0x0600DC3C RID: 56380 RVA: 0x00569833 File Offset: 0x00567A33
		[ClientCallableConstraint(FixedId = "FolderPathCustom", Type = ClientCallableConstraintType.Custom, Value = "The value MUST be either null or the decoded url value is empty string or a server-relative URL or an absolute URL.")]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "FolderPathWithinList", Type = ClientCallableConstraintType.Custom, Value = "If the value is not null or the decoded url value not being empty string, the decoded url value MUST point to a location within the list.")]
		public SPResourcePath FolderPath
		{
			get
			{
				return this.m_folderPath;
			}
			set
			{
				this.m_folderPath = value;
			}
		}

		// Token: 0x170043D0 RID: 17360
		// (get) Token: 0x0600DC3D RID: 56381 RVA: 0x0056983C File Offset: 0x00567A3C
		// (set) Token: 0x0600DC3E RID: 56382 RVA: 0x00569844 File Offset: 0x00567A44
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

		// Token: 0x170043D1 RID: 17361
		// (get) Token: 0x0600DC3F RID: 56383 RVA: 0x0056984D File Offset: 0x00567A4D
		// (set) Token: 0x0600DC40 RID: 56384 RVA: 0x00569855 File Offset: 0x00567A55
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: \\x00-\\x1FF, \\x22, \\x23, \\x25, \\x26, \\x2A, \\x3A, \\x3C, x3E, \\x3F, \\x5C and \\x7B-\\x9F.")]
		[ClientCallableConstraint(FixedId = "ResourcePathMaxLength", Type = ClientCallableConstraintType.Custom, Value = "MaxLength of decoded url in the path is 128 characters")]
		public SPResourcePath LeafName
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

		// Token: 0x04008AEC RID: 35564
		private SPResourcePath m_folderPath;

		// Token: 0x04008AED RID: 35565
		private SPFileSystemObjectType m_underlyingObjectType;

		// Token: 0x04008AEE RID: 35566
		private SPResourcePath m_leafName;
	}
}
