using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D3 RID: 13523
	internal sealed class ConcreteHolidayViews : IHolidayViews
	{
		// Token: 0x0601F89B RID: 129179 RVA: 0x00AF51C0 File Offset: 0x00AF33C0
		public ConcreteHolidayViews(SPList list)
		{
			this.m_list = list;
		}

		// Token: 0x1700A236 RID: 41526
		// (get) Token: 0x0601F89C RID: 129180 RVA: 0x00AF5398 File Offset: 0x00AF3598
		public IEnumerable<HolidayView> Views
		{
			get
			{
				foreach (object obj in this.m_list.Views)
				{
					SPView view = (SPView)obj;
					yield return new HolidayView(view.ID.ToString(), view.Title);
				}
				yield break;
			}
		}

		// Token: 0x04019DDE RID: 105950
		private SPList m_list;
	}
}
