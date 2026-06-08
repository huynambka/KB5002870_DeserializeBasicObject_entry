using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002922 RID: 10530
	internal sealed class FulltextSemanticDocumentLanguage : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B43 RID: 31555
		// (get) Token: 0x0601917B RID: 102779 RVA: 0x00930CCB File Offset: 0x0092EECB
		// (set) Token: 0x0601917C RID: 102780 RVA: 0x00930CD3 File Offset: 0x0092EED3
		public uint DatabaseId { get; set; }

		// Token: 0x17007B44 RID: 31556
		// (get) Token: 0x0601917D RID: 102781 RVA: 0x00930CDC File Offset: 0x0092EEDC
		// (set) Token: 0x0601917E RID: 102782 RVA: 0x00930CE4 File Offset: 0x0092EEE4
		public uint TableId { get; set; }

		// Token: 0x17007B45 RID: 31557
		// (get) Token: 0x0601917F RID: 102783 RVA: 0x00930CED File Offset: 0x0092EEED
		// (set) Token: 0x06019180 RID: 102784 RVA: 0x00930CF5 File Offset: 0x0092EEF5
		public ulong DocumentId { get; set; }

		// Token: 0x17007B46 RID: 31558
		// (get) Token: 0x06019181 RID: 102785 RVA: 0x00930CFE File Offset: 0x0092EEFE
		// (set) Token: 0x06019182 RID: 102786 RVA: 0x00930D06 File Offset: 0x0092EF06
		public uint ColumnId { get; set; }

		// Token: 0x17007B47 RID: 31559
		// (get) Token: 0x06019183 RID: 102787 RVA: 0x00930D0F File Offset: 0x0092EF0F
		// (set) Token: 0x06019184 RID: 102788 RVA: 0x00930D17 File Offset: 0x0092EF17
		public bool LanguageModelFound { get; set; }

		// Token: 0x17007B48 RID: 31560
		// (get) Token: 0x06019185 RID: 102789 RVA: 0x00930D20 File Offset: 0x0092EF20
		// (set) Token: 0x06019186 RID: 102790 RVA: 0x00930D28 File Offset: 0x0092EF28
		public uint LanguageId { get; set; }

		// Token: 0x17007B49 RID: 31561
		// (get) Token: 0x06019187 RID: 102791 RVA: 0x00930D31 File Offset: 0x0092EF31
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_semantic_document_language";
			}
		}

		// Token: 0x06019188 RID: 102792 RVA: 0x00930D38 File Offset: 0x0092EF38
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DocumentId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ColumnId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LanguageModelFound = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LanguageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
