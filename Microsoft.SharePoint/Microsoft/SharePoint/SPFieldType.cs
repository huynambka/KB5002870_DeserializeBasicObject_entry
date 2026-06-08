using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02002CA8 RID: 11432
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldType", ServerTypeId = "{5760D11E-6E91-4eb1-AEF5-272502AEDF52}")]
	public enum SPFieldType
	{
		// Token: 0x040173BB RID: 95163
		Invalid,
		// Token: 0x040173BC RID: 95164
		Integer,
		// Token: 0x040173BD RID: 95165
		Text,
		// Token: 0x040173BE RID: 95166
		Note,
		// Token: 0x040173BF RID: 95167
		DateTime,
		// Token: 0x040173C0 RID: 95168
		Counter,
		// Token: 0x040173C1 RID: 95169
		Choice,
		// Token: 0x040173C2 RID: 95170
		Lookup,
		// Token: 0x040173C3 RID: 95171
		Boolean,
		// Token: 0x040173C4 RID: 95172
		Number,
		// Token: 0x040173C5 RID: 95173
		Currency,
		// Token: 0x040173C6 RID: 95174
		URL,
		// Token: 0x040173C7 RID: 95175
		Computed,
		// Token: 0x040173C8 RID: 95176
		Threading,
		// Token: 0x040173C9 RID: 95177
		Guid,
		// Token: 0x040173CA RID: 95178
		MultiChoice,
		// Token: 0x040173CB RID: 95179
		GridChoice,
		// Token: 0x040173CC RID: 95180
		Calculated,
		// Token: 0x040173CD RID: 95181
		File,
		// Token: 0x040173CE RID: 95182
		Attachments,
		// Token: 0x040173CF RID: 95183
		User,
		// Token: 0x040173D0 RID: 95184
		Recurrence,
		// Token: 0x040173D1 RID: 95185
		CrossProjectLink,
		// Token: 0x040173D2 RID: 95186
		ModStat,
		// Token: 0x040173D3 RID: 95187
		Error,
		// Token: 0x040173D4 RID: 95188
		ContentTypeId,
		// Token: 0x040173D5 RID: 95189
		PageSeparator,
		// Token: 0x040173D6 RID: 95190
		ThreadIndex,
		// Token: 0x040173D7 RID: 95191
		WorkflowStatus,
		// Token: 0x040173D8 RID: 95192
		AllDayEvent,
		// Token: 0x040173D9 RID: 95193
		WorkflowEventType,
		// Token: 0x040173DA RID: 95194
		Geolocation,
		// Token: 0x040173DB RID: 95195
		OutcomeChoice,
		// Token: 0x040173DC RID: 95196
		MaxItems
	}
}
