namespace Microsoft.Office.Web.Common;

public class AgentEventIdMap
{
	public const int EventIdNormalHealthBase = 20000;

	public const int EventIdPersistentHealthBase = 40000;

	public static OfficeServiceType GetServiceTypeFromEventId(long id)
	{
		checked
		{
			if (id > 40000)
			{
				return OfficeServiceType.GetServiceTypeById((int)(id - 40000));
			}
			return OfficeServiceType.GetServiceTypeById((int)(id - 20000));
		}
	}

	public static int GetEventID(OfficeServiceType officeServiceType, bool persistentError)
	{
		checked
		{
			if (persistentError)
			{
				return officeServiceType.Id + 40000;
			}
			return officeServiceType.Id + 20000;
		}
	}
}
