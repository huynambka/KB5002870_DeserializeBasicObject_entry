using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC1 RID: 3521
	[XmlInclude(typeof(AlternatePublicFolderItemIdType))]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class AlternatePublicFolderIdType : AlternateIdBaseType
	{
		// Token: 0x17002D58 RID: 11608
		// (get) Token: 0x0600971E RID: 38686 RVA: 0x00408A06 File Offset: 0x00406C06
		// (set) Token: 0x0600971F RID: 38687 RVA: 0x00408A0E File Offset: 0x00406C0E
		[XmlAttribute]
		public string FolderId
		{
			get
			{
				return this.folderIdField;
			}
			set
			{
				this.folderIdField = value;
			}
		}

		// Token: 0x04005550 RID: 21840
		private string folderIdField;
	}
}
