using System.Collections.Generic;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class ConcreteHolidayViews : IHolidayViews
{
	private SPList m_list;

	public IEnumerable<HolidayView> Views
	{
		get
		{
			foreach (SPView view in m_list.Views)
			{
				yield return new HolidayView(view.ID.ToString(), view.Title);
			}
		}
	}

	public ConcreteHolidayViews(SPList list)
	{
		m_list = list;
	}
}
