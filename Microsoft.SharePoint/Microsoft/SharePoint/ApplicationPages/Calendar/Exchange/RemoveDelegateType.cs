using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE6 RID: 3814
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class RemoveDelegateType : BaseDelegateType
	{
		// Token: 0x17003042 RID: 12354
		// (get) Token: 0x06009DE5 RID: 40421 RVA: 0x0040C328 File Offset: 0x0040A528
		// (set) Token: 0x06009DE6 RID: 40422 RVA: 0x0040C330 File Offset: 0x0040A530
		[XmlArrayItem("UserId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArray(Order = 0)]
		public UserIdType[] UserIds
		{
			get
			{
				return this.userIdsField;
			}
			set
			{
				this.userIdsField = value;
			}
		}

		// Token: 0x04005A4D RID: 23117
		private UserIdType[] userIdsField;
	}
}
