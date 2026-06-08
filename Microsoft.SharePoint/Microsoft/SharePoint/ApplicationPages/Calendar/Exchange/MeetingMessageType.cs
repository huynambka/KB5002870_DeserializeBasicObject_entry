using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DF6 RID: 3574
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[XmlInclude(typeof(MeetingCancellationMessageType))]
	[XmlInclude(typeof(MeetingResponseMessageType))]
	[XmlInclude(typeof(MeetingRequestMessageType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[Serializable]
	public class MeetingMessageType : MessageType
	{
		// Token: 0x17002E4A RID: 11850
		// (get) Token: 0x06009929 RID: 39209 RVA: 0x00409B50 File Offset: 0x00407D50
		// (set) Token: 0x0600992A RID: 39210 RVA: 0x00409B58 File Offset: 0x00407D58
		[XmlElement(Order = 0)]
		public ItemIdType AssociatedCalendarItemId
		{
			get
			{
				return this.associatedCalendarItemIdField;
			}
			set
			{
				this.associatedCalendarItemIdField = value;
			}
		}

		// Token: 0x17002E4B RID: 11851
		// (get) Token: 0x0600992B RID: 39211 RVA: 0x00409B61 File Offset: 0x00407D61
		// (set) Token: 0x0600992C RID: 39212 RVA: 0x00409B69 File Offset: 0x00407D69
		[XmlElement(Order = 1)]
		public bool IsDelegated
		{
			get
			{
				return this.isDelegatedField;
			}
			set
			{
				this.isDelegatedField = value;
			}
		}

		// Token: 0x17002E4C RID: 11852
		// (get) Token: 0x0600992D RID: 39213 RVA: 0x00409B72 File Offset: 0x00407D72
		// (set) Token: 0x0600992E RID: 39214 RVA: 0x00409B7A File Offset: 0x00407D7A
		[XmlIgnore]
		public bool IsDelegatedSpecified
		{
			get
			{
				return this.isDelegatedFieldSpecified;
			}
			set
			{
				this.isDelegatedFieldSpecified = value;
			}
		}

		// Token: 0x17002E4D RID: 11853
		// (get) Token: 0x0600992F RID: 39215 RVA: 0x00409B83 File Offset: 0x00407D83
		// (set) Token: 0x06009930 RID: 39216 RVA: 0x00409B8B File Offset: 0x00407D8B
		[XmlElement(Order = 2)]
		public bool IsOutOfDate
		{
			get
			{
				return this.isOutOfDateField;
			}
			set
			{
				this.isOutOfDateField = value;
			}
		}

		// Token: 0x17002E4E RID: 11854
		// (get) Token: 0x06009931 RID: 39217 RVA: 0x00409B94 File Offset: 0x00407D94
		// (set) Token: 0x06009932 RID: 39218 RVA: 0x00409B9C File Offset: 0x00407D9C
		[XmlIgnore]
		public bool IsOutOfDateSpecified
		{
			get
			{
				return this.isOutOfDateFieldSpecified;
			}
			set
			{
				this.isOutOfDateFieldSpecified = value;
			}
		}

		// Token: 0x17002E4F RID: 11855
		// (get) Token: 0x06009933 RID: 39219 RVA: 0x00409BA5 File Offset: 0x00407DA5
		// (set) Token: 0x06009934 RID: 39220 RVA: 0x00409BAD File Offset: 0x00407DAD
		[XmlElement(Order = 3)]
		public bool HasBeenProcessed
		{
			get
			{
				return this.hasBeenProcessedField;
			}
			set
			{
				this.hasBeenProcessedField = value;
			}
		}

		// Token: 0x17002E50 RID: 11856
		// (get) Token: 0x06009935 RID: 39221 RVA: 0x00409BB6 File Offset: 0x00407DB6
		// (set) Token: 0x06009936 RID: 39222 RVA: 0x00409BBE File Offset: 0x00407DBE
		[XmlIgnore]
		public bool HasBeenProcessedSpecified
		{
			get
			{
				return this.hasBeenProcessedFieldSpecified;
			}
			set
			{
				this.hasBeenProcessedFieldSpecified = value;
			}
		}

		// Token: 0x17002E51 RID: 11857
		// (get) Token: 0x06009937 RID: 39223 RVA: 0x00409BC7 File Offset: 0x00407DC7
		// (set) Token: 0x06009938 RID: 39224 RVA: 0x00409BCF File Offset: 0x00407DCF
		[XmlElement(Order = 4)]
		public ResponseTypeType ResponseType
		{
			get
			{
				return this.responseTypeField;
			}
			set
			{
				this.responseTypeField = value;
			}
		}

		// Token: 0x17002E52 RID: 11858
		// (get) Token: 0x06009939 RID: 39225 RVA: 0x00409BD8 File Offset: 0x00407DD8
		// (set) Token: 0x0600993A RID: 39226 RVA: 0x00409BE0 File Offset: 0x00407DE0
		[XmlIgnore]
		public bool ResponseTypeSpecified
		{
			get
			{
				return this.responseTypeFieldSpecified;
			}
			set
			{
				this.responseTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002E53 RID: 11859
		// (get) Token: 0x0600993B RID: 39227 RVA: 0x00409BE9 File Offset: 0x00407DE9
		// (set) Token: 0x0600993C RID: 39228 RVA: 0x00409BF1 File Offset: 0x00407DF1
		[XmlElement(Order = 5)]
		public string UID
		{
			get
			{
				return this.uIDField;
			}
			set
			{
				this.uIDField = value;
			}
		}

		// Token: 0x17002E54 RID: 11860
		// (get) Token: 0x0600993D RID: 39229 RVA: 0x00409BFA File Offset: 0x00407DFA
		// (set) Token: 0x0600993E RID: 39230 RVA: 0x00409C02 File Offset: 0x00407E02
		[XmlElement(Order = 6)]
		public DateTime RecurrenceId
		{
			get
			{
				return this.recurrenceIdField;
			}
			set
			{
				this.recurrenceIdField = value;
			}
		}

		// Token: 0x17002E55 RID: 11861
		// (get) Token: 0x0600993F RID: 39231 RVA: 0x00409C0B File Offset: 0x00407E0B
		// (set) Token: 0x06009940 RID: 39232 RVA: 0x00409C13 File Offset: 0x00407E13
		[XmlIgnore]
		public bool RecurrenceIdSpecified
		{
			get
			{
				return this.recurrenceIdFieldSpecified;
			}
			set
			{
				this.recurrenceIdFieldSpecified = value;
			}
		}

		// Token: 0x17002E56 RID: 11862
		// (get) Token: 0x06009941 RID: 39233 RVA: 0x00409C1C File Offset: 0x00407E1C
		// (set) Token: 0x06009942 RID: 39234 RVA: 0x00409C24 File Offset: 0x00407E24
		[XmlElement(Order = 7)]
		public DateTime DateTimeStamp
		{
			get
			{
				return this.dateTimeStampField;
			}
			set
			{
				this.dateTimeStampField = value;
			}
		}

		// Token: 0x17002E57 RID: 11863
		// (get) Token: 0x06009943 RID: 39235 RVA: 0x00409C2D File Offset: 0x00407E2D
		// (set) Token: 0x06009944 RID: 39236 RVA: 0x00409C35 File Offset: 0x00407E35
		[XmlIgnore]
		public bool DateTimeStampSpecified
		{
			get
			{
				return this.dateTimeStampFieldSpecified;
			}
			set
			{
				this.dateTimeStampFieldSpecified = value;
			}
		}

		// Token: 0x040056A9 RID: 22185
		private ItemIdType associatedCalendarItemIdField;

		// Token: 0x040056AA RID: 22186
		private bool isDelegatedField;

		// Token: 0x040056AB RID: 22187
		private bool isDelegatedFieldSpecified;

		// Token: 0x040056AC RID: 22188
		private bool isOutOfDateField;

		// Token: 0x040056AD RID: 22189
		private bool isOutOfDateFieldSpecified;

		// Token: 0x040056AE RID: 22190
		private bool hasBeenProcessedField;

		// Token: 0x040056AF RID: 22191
		private bool hasBeenProcessedFieldSpecified;

		// Token: 0x040056B0 RID: 22192
		private ResponseTypeType responseTypeField;

		// Token: 0x040056B1 RID: 22193
		private bool responseTypeFieldSpecified;

		// Token: 0x040056B2 RID: 22194
		private string uIDField;

		// Token: 0x040056B3 RID: 22195
		private DateTime recurrenceIdField;

		// Token: 0x040056B4 RID: 22196
		private bool recurrenceIdFieldSpecified;

		// Token: 0x040056B5 RID: 22197
		private DateTime dateTimeStampField;

		// Token: 0x040056B6 RID: 22198
		private bool dateTimeStampFieldSpecified;
	}
}
