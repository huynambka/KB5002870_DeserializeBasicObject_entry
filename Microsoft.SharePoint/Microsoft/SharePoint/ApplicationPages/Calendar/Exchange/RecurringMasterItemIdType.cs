using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DD2 RID: 3538
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class RecurringMasterItemIdType : BaseItemIdType
	{
		// Token: 0x17002DDB RID: 11739
		// (get) Token: 0x06009831 RID: 38961 RVA: 0x00409321 File Offset: 0x00407521
		// (set) Token: 0x06009832 RID: 38962 RVA: 0x00409329 File Offset: 0x00407529
		[XmlAttribute]
		public string OccurrenceId
		{
			get
			{
				return this.occurrenceIdField;
			}
			set
			{
				this.occurrenceIdField = value;
			}
		}

		// Token: 0x17002DDC RID: 11740
		// (get) Token: 0x06009833 RID: 38963 RVA: 0x00409332 File Offset: 0x00407532
		// (set) Token: 0x06009834 RID: 38964 RVA: 0x0040933A File Offset: 0x0040753A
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

		// Token: 0x040055EB RID: 21995
		private string occurrenceIdField;

		// Token: 0x040055EC RID: 21996
		private string changeKeyField;
	}
}
