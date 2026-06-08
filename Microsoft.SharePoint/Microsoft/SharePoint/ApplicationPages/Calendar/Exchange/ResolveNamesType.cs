using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EF4 RID: 3828
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ResolveNamesType : BaseRequestType
	{
		// Token: 0x06009E2F RID: 40495 RVA: 0x0040C596 File Offset: 0x0040A796
		public ResolveNamesType()
		{
			this.searchScopeField = ResolveNamesSearchScopeType.ActiveDirectoryContacts;
		}

		// Token: 0x17003060 RID: 12384
		// (get) Token: 0x06009E30 RID: 40496 RVA: 0x0040C5A5 File Offset: 0x0040A7A5
		// (set) Token: 0x06009E31 RID: 40497 RVA: 0x0040C5AD File Offset: 0x0040A7AD
		[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public BaseFolderIdType[] ParentFolderIds
		{
			get
			{
				return this.parentFolderIdsField;
			}
			set
			{
				this.parentFolderIdsField = value;
			}
		}

		// Token: 0x17003061 RID: 12385
		// (get) Token: 0x06009E32 RID: 40498 RVA: 0x0040C5B6 File Offset: 0x0040A7B6
		// (set) Token: 0x06009E33 RID: 40499 RVA: 0x0040C5BE File Offset: 0x0040A7BE
		[XmlElement(Order = 1)]
		public string UnresolvedEntry
		{
			get
			{
				return this.unresolvedEntryField;
			}
			set
			{
				this.unresolvedEntryField = value;
			}
		}

		// Token: 0x17003062 RID: 12386
		// (get) Token: 0x06009E34 RID: 40500 RVA: 0x0040C5C7 File Offset: 0x0040A7C7
		// (set) Token: 0x06009E35 RID: 40501 RVA: 0x0040C5CF File Offset: 0x0040A7CF
		[XmlAttribute]
		public bool ReturnFullContactData
		{
			get
			{
				return this.returnFullContactDataField;
			}
			set
			{
				this.returnFullContactDataField = value;
			}
		}

		// Token: 0x17003063 RID: 12387
		// (get) Token: 0x06009E36 RID: 40502 RVA: 0x0040C5D8 File Offset: 0x0040A7D8
		// (set) Token: 0x06009E37 RID: 40503 RVA: 0x0040C5E0 File Offset: 0x0040A7E0
		[XmlAttribute]
		[DefaultValue(ResolveNamesSearchScopeType.ActiveDirectoryContacts)]
		public ResolveNamesSearchScopeType SearchScope
		{
			get
			{
				return this.searchScopeField;
			}
			set
			{
				this.searchScopeField = value;
			}
		}

		// Token: 0x04005A6B RID: 23147
		private BaseFolderIdType[] parentFolderIdsField;

		// Token: 0x04005A6C RID: 23148
		private string unresolvedEntryField;

		// Token: 0x04005A6D RID: 23149
		private bool returnFullContactDataField;

		// Token: 0x04005A6E RID: 23150
		private ResolveNamesSearchScopeType searchScopeField;
	}
}
