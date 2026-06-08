using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D5B RID: 3419
	internal interface ICalendarAccessorManager
	{
		// Token: 0x060092C9 RID: 37577
		ICalendarAccessor CreateAccessor(string type);

		// Token: 0x060092CA RID: 37578
		void RemoveAccessor(Guid id);

		// Token: 0x17002C06 RID: 11270
		// (get) Token: 0x060092CB RID: 37579
		IEnumerable<Guid> AllAccessorIDs { get; }

		// Token: 0x17002C07 RID: 11271
		// (get) Token: 0x060092CC RID: 37580
		IEnumerable<Guid> AvailableAccessorIDs { get; }

		// Token: 0x17002C08 RID: 11272
		// (get) Token: 0x060092CD RID: 37581
		IEnumerable<Guid> ExcludeAccessorIDs { get; }

		// Token: 0x060092CE RID: 37582
		ICalendarAccessor GetAccessorByID(Guid id);

		// Token: 0x060092CF RID: 37583
		void UpdateExcludeAccessorIDs(IEnumerable<Guid> excludes);

		// Token: 0x060092D0 RID: 37584
		void SaveAccessors();

		// Token: 0x17002C09 RID: 11273
		// (get) Token: 0x060092D1 RID: 37585
		bool AggregationEnabled { get; }

		// Token: 0x17002C0A RID: 11274
		// (get) Token: 0x060092D2 RID: 37586
		bool CanUserManageAggregation { get; }
	}
}
