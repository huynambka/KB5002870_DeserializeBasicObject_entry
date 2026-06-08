using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class SPTimeCardListUpgradeFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("V2VUpgrade"))
		{
			Log.InfoTag(2459530u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459531u, "End DoV2VUpgrade()");
		}
	}

	private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
	{
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e06"))];
			if (sPContentType == null)
			{
				foreach (SPContentType contentType in list.ContentTypes)
				{
					if (contentType.Id.Length == 17)
					{
						sPContentType = contentType;
						break;
					}
				}
			}
			if (sPContentType != null)
			{
				SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.TimeCard)];
				if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.TimeCard))
				{
					sPContentType3 = SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.TimeCard]);
					if (sPContentType3 == null)
					{
						sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.TimeCard)];
					}
				}
				SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
				list.ContentTypes.Delete(sPContentType.Id);
			}
			UpgradeTimecardSettings(list);
			break;
		}
	}

	private static void UpgradeTimecardSettings(SPList list)
	{
		GbwListProperty gbwListProperty = new GbwListProperty(list);
		TimecardV4Property timecardV4Property = new TimecardV4Property(list);
		string[] array = new string[17]
		{
			"OfficeStart", "OfficeEnd", "MidnightStart", "MidnightEnd", "MorningStart", "MorningEnd", "AfternoonStart", "AfternoonEnd", "StartTimeOfADay", "CoreTimeStart",
			"CoreTimeEnd", "EndOfMonth", "TimeUnit", "RestTimeUnit", "FlexKey", "NonWorkDayKey", "NonWorkDaysViewKey"
		};
		for (int i = 0; i < array.Length; i++)
		{
			timecardV4Property[array[i]] = gbwListProperty[array[i]];
		}
		timecardV4Property["CalcDetails"] = "1";
		timecardV4Property.Update();
	}
}
