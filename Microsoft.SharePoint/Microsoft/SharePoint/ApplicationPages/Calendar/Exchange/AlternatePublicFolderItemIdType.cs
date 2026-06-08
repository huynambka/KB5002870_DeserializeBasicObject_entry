using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC2 RID: 3522
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class AlternatePublicFolderItemIdType : AlternatePublicFolderIdType
	{
		// Token: 0x17002D59 RID: 11609
		// (get) Token: 0x06009721 RID: 38689 RVA: 0x00408A1F File Offset: 0x00406C1F
		// (set) Token: 0x06009722 RID: 38690 RVA: 0x00408A27 File Offset: 0x00406C27
		[XmlAttribute]
		public string ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x04005551 RID: 21841
		private string itemIdField;
	}
}
