using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ExchangeCalendarOofSyncUpdate
{
	private ExchangeProfileDataSet resourcesExchangeProfile;

	public ExchangeProfileDataSet ResourcesExchangeProfile => resourcesExchangeProfile;

	internal ExchangeCalendarOofSyncUpdate(ExchangeProfileDataSet resProfile)
	{
		resourcesExchangeProfile = resProfile;
	}
}
