using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E74 RID: 3700
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class FindItemResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F8D RID: 12173
		// (get) Token: 0x06009C16 RID: 39958 RVA: 0x0040B3FB File Offset: 0x004095FB
		// (set) Token: 0x06009C17 RID: 39959 RVA: 0x0040B403 File Offset: 0x00409603
		[XmlElement(Order = 0)]
		public FindItemParentType RootFolder
		{
			get
			{
				return this.rootFolderField;
			}
			set
			{
				this.rootFolderField = value;
			}
		}

		// Token: 0x04005947 RID: 22855
		private FindItemParentType rootFolderField;
	}
}
