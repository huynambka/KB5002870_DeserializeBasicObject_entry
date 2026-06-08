using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E3D RID: 3645
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class CalendarFolderType : BaseFolderType
	{
		// Token: 0x17002F12 RID: 12050
		// (get) Token: 0x06009AF3 RID: 39667 RVA: 0x0040AA68 File Offset: 0x00408C68
		// (set) Token: 0x06009AF4 RID: 39668 RVA: 0x0040AA70 File Offset: 0x00408C70
		[XmlElement(Order = 0)]
		public CalendarPermissionSetType PermissionSet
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

		// Token: 0x0400588A RID: 22666
		private CalendarPermissionSetType permissionSetField;
	}
}
