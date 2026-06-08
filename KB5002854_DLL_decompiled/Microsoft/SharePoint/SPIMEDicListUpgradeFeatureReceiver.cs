using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class SPIMEDicListUpgradeFeatureReceiver : SPFeatureReceiver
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
			Log.InfoTag(2459528u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature);
			Log.InfoTag(2459529u, "End DoV2VUpgrade()");
		}
	}

	private void DoV2VUpgrade(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100bba2f338c3f4411fa8ea14bf587e0e9901"))];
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
			if (sPContentType == null)
			{
				continue;
			}
			SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.IMEDictionaryItem)];
			if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.IMEDictionaryItem))
			{
				sPContentType3 = SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.IMEDictionaryItem]);
				if (sPContentType3 == null)
				{
					sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.IMEDictionaryItem)];
				}
			}
			SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
			list.ContentTypes.Delete(sPContentType.Id);
		}
	}
}
