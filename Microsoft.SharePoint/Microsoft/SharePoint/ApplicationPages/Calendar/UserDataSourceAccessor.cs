using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA6 RID: 3494
	internal class UserDataSourceAccessor : CalendarListAccessor
	{
		// Token: 0x06009683 RID: 38531 RVA: 0x00407ED0 File Offset: 0x004060D0
		public UserDataSourceAccessor(SPCalendarItemCollection dataSource, string displayFormUrl)
			: base(Guid.Empty)
		{
			base.FormUrl = displayFormUrl;
			this.m_dataSource = dataSource.Cast<ISPCalendarItem>();
		}

		// Token: 0x06009684 RID: 38532 RVA: 0x00407EF0 File Offset: 0x004060F0
		public UserDataSourceAccessor(IEnumerable<ISPCalendarItem> dataSource, string displayFormUrl)
			: base(Guid.Empty)
		{
			base.FormUrl = displayFormUrl;
			this.m_dataSource = dataSource;
		}

		// Token: 0x06009685 RID: 38533 RVA: 0x00407F0B File Offset: 0x0040610B
		public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
		{
			return this.m_dataSource;
		}

		// Token: 0x040053CA RID: 21450
		private IEnumerable<ISPCalendarItem> m_dataSource;
	}
}
