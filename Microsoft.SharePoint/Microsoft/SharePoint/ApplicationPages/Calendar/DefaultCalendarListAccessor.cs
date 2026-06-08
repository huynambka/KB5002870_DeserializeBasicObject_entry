using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA7 RID: 3495
	internal class DefaultCalendarListAccessor : CalendarListAccessor
	{
		// Token: 0x06009686 RID: 38534 RVA: 0x00407F14 File Offset: 0x00406114
		public DefaultCalendarListAccessor(SPView view)
			: base(Guid.Empty)
		{
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			base.TargetList = view.ParentList;
			base.TargetView = view;
			base.Settings = regionalSettings;
			base.FormUrl = base.TargetList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
		}

		// Token: 0x06009687 RID: 38535 RVA: 0x00407F6D File Offset: 0x0040616D
		public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
		{
			return base.RetrieveFromObjectModel(scope, selectedDate, entityInfo).Cast<ISPCalendarItem>();
		}
	}
}
