using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD1 RID: 3537
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class ItemIdType : BaseItemIdType
	{
		// Token: 0x17002DD9 RID: 11737
		// (get) Token: 0x0600982C RID: 38956 RVA: 0x004092F7 File Offset: 0x004074F7
		// (set) Token: 0x0600982D RID: 38957 RVA: 0x004092FF File Offset: 0x004074FF
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17002DDA RID: 11738
		// (get) Token: 0x0600982E RID: 38958 RVA: 0x00409308 File Offset: 0x00407508
		// (set) Token: 0x0600982F RID: 38959 RVA: 0x00409310 File Offset: 0x00407510
		[XmlAttribute]
		public string ChangeKey
		{
			get
			{
				return this.changeKeyField;
			}
			set
			{
				this.changeKeyField = value;
			}
		}

		// Token: 0x040055E9 RID: 21993
		private string idField;

		// Token: 0x040055EA RID: 21994
		private string changeKeyField;
	}
}
