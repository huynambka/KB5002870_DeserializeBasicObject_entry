namespace Microsoft.SharePoint.Portal.WebControls;

internal class TrackingItem
{
	private object m_innerItem;

	private EventInterval m_eventInterval = EventInterval.Earlier;

	public object InnerItem => m_innerItem;

	public EventInterval EventInterval => m_eventInterval;

	public TrackingItem(object item, EventInterval interval)
	{
		m_innerItem = item;
		m_eventInterval = interval;
	}
}
