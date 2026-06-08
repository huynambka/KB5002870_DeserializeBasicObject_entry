namespace Microsoft.SharePoint.ApplicationPages;

public class DeliveryChannelSettings
{
	private SPAlertDeliveryChannels m_SelectedChannel = (SPAlertDeliveryChannels)1;

	private int m_VisibleChannels = 3;

	private bool m_SendUrlInSms;

	public SPAlertDeliveryChannels SelectedChannel
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_SelectedChannel;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_SelectedChannel = value;
		}
	}

	public int VisibleChannels
	{
		get
		{
			return m_VisibleChannels;
		}
		set
		{
			m_VisibleChannels = value;
		}
	}

	public bool SendUrlInSms
	{
		get
		{
			return m_SendUrlInSms;
		}
		set
		{
			m_SendUrlInSms = value;
		}
	}
}
