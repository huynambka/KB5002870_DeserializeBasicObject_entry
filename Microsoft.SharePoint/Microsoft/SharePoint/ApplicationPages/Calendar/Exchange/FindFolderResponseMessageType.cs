using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E7E RID: 3710
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class FindFolderResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002FA2 RID: 12194
		// (get) Token: 0x06009C4A RID: 40010 RVA: 0x0040B5B0 File Offset: 0x004097B0
		// (set) Token: 0x06009C4B RID: 40011 RVA: 0x0040B5B8 File Offset: 0x004097B8
		[XmlElement(Order = 0)]
		public FindFolderParentType RootFolder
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

		// Token: 0x0400595C RID: 22876
		private FindFolderParentType rootFolderField;
	}
}
