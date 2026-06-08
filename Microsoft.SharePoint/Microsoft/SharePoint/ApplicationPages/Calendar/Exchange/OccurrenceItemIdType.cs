using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD3 RID: 3539
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class OccurrenceItemIdType : BaseItemIdType
	{
		// Token: 0x17002DDD RID: 11741
		// (get) Token: 0x06009836 RID: 38966 RVA: 0x0040934B File Offset: 0x0040754B
		// (set) Token: 0x06009837 RID: 38967 RVA: 0x00409353 File Offset: 0x00407553
		[XmlAttribute]
		public string RecurringMasterId
		{
			get
			{
				return this.recurringMasterIdField;
			}
			set
			{
				this.recurringMasterIdField = value;
			}
		}

		// Token: 0x17002DDE RID: 11742
		// (get) Token: 0x06009838 RID: 38968 RVA: 0x0040935C File Offset: 0x0040755C
		// (set) Token: 0x06009839 RID: 38969 RVA: 0x00409364 File Offset: 0x00407564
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

		// Token: 0x17002DDF RID: 11743
		// (get) Token: 0x0600983A RID: 38970 RVA: 0x0040936D File Offset: 0x0040756D
		// (set) Token: 0x0600983B RID: 38971 RVA: 0x00409375 File Offset: 0x00407575
		[XmlAttribute]
		public int InstanceIndex
		{
			get
			{
				return this.instanceIndexField;
			}
			set
			{
				this.instanceIndexField = value;
			}
		}

		// Token: 0x040055ED RID: 21997
		private string recurringMasterIdField;

		// Token: 0x040055EE RID: 21998
		private string changeKeyField;

		// Token: 0x040055EF RID: 21999
		private int instanceIndexField;
	}
}
