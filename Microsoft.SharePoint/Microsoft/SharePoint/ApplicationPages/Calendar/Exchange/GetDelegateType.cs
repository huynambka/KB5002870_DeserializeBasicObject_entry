using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EE8 RID: 3816
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class GetDelegateType : BaseDelegateType
	{
		// Token: 0x17003046 RID: 12358
		// (get) Token: 0x06009DEF RID: 40431 RVA: 0x0040C37C File Offset: 0x0040A57C
		// (set) Token: 0x06009DF0 RID: 40432 RVA: 0x0040C384 File Offset: 0x0040A584
		[XmlArray(Order = 0)]
		[XmlArrayItem("UserId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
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

		// Token: 0x17003047 RID: 12359
		// (get) Token: 0x06009DF1 RID: 40433 RVA: 0x0040C38D File Offset: 0x0040A58D
		// (set) Token: 0x06009DF2 RID: 40434 RVA: 0x0040C395 File Offset: 0x0040A595
		[XmlAttribute]
		public bool IncludePermissions
		{
			get
			{
				return this.includePermissionsField;
			}
			set
			{
				this.includePermissionsField = value;
			}
		}

		// Token: 0x04005A51 RID: 23121
		private UserIdType[] userIdsField;

		// Token: 0x04005A52 RID: 23122
		private bool includePermissionsField;
	}
}
