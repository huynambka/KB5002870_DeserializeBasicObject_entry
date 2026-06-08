using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x0200332C RID: 13100
	internal sealed class SPTimeCardListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EC2 RID: 40642
		// (get) Token: 0x0601EC1D RID: 125981 RVA: 0x00A9716E File Offset: 0x00A9536E
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EC1E RID: 125982 RVA: 0x00A97190 File Offset: 0x00A95390
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("V2VUpgrade"))
			{
				this.Log.InfoTag(2459530U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459531U, "End DoV2VUpgrade()");
			}
		}

		// Token: 0x0601EC1F RID: 125983 RVA: 0x00A9721C File Offset: 0x00A9541C
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e06"))];
					if (spcontentType == null)
					{
						foreach (object obj2 in splist.ContentTypes)
						{
							SPContentType spcontentType2 = (SPContentType)obj2;
							if (spcontentType2.Id.Length == 17)
							{
								spcontentType = spcontentType2;
								break;
							}
						}
					}
					if (spcontentType != null)
					{
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.TimeCard)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.TimeCard))
						{
							spcontentType3 = SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.TimeCard]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.TimeCard)];
							}
						}
						SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
					}
					SPTimeCardListUpgradeFeatureReceiver.UpgradeTimecardSettings(splist);
					break;
				}
			}
		}

		// Token: 0x0601EC20 RID: 125984 RVA: 0x00A973C8 File Offset: 0x00A955C8
		private static void UpgradeTimecardSettings(SPList list)
		{
			GbwListProperty gbwListProperty = new GbwListProperty(list);
			TimecardV4Property timecardV4Property = new TimecardV4Property(list);
			string[] array = new string[]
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

		// Token: 0x040193D1 RID: 103377
		private SPLog m_log;
	}
}
