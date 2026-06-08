using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E48 RID: 3656
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class ContactsFolderType : BaseFolderType
	{
		// Token: 0x17002F3B RID: 12091
		// (get) Token: 0x06009B4B RID: 39755 RVA: 0x0040AD51 File Offset: 0x00408F51
		// (set) Token: 0x06009B4C RID: 39756 RVA: 0x0040AD59 File Offset: 0x00408F59
		[XmlElement(Order = 0)]
		public PermissionSetType PermissionSet
		{
			get
			{
				return this.permissionSetField;
			}
			set
			{
				this.permissionSetField = value;
			}
		}

		// Token: 0x040058D7 RID: 22743
		private PermissionSetType permissionSetField;
	}
}
