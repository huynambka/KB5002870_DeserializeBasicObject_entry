using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class SPWhereaboutsListUpgradeFeatureReceiver : SPFeatureReceiver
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
			Log.InfoTag(2459546u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459547u, "End DoV2VUpgrade()");
		}
		else if (upgradeActionName.Equals("FixupFormTemplateName"))
		{
			Log.InfoTag(2459548u, "Begin FixupFormTemplateName() [SPWeb Url=" + sPWeb.Url + "]");
			FixupFormTemplateName(sPWeb, feature);
			Log.InfoTag(2459549u, "End FixupFormTemplateName()");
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
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e07"))];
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
			SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
			if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.Whereabouts))
			{
				sPContentType3 = SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.Whereabouts]);
				if (sPContentType3 == null)
				{
					sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
				}
			}
			SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
			list.ContentTypes.Delete(sPContentType.Id);
			break;
		}
	}

	private void FixupFormTemplateName(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			bool flag = false;
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
			if (sPContentType != null)
			{
				if (!string.IsNullOrEmpty(sPContentType.DisplayFormTemplateName))
				{
					sPContentType.DisplayFormTemplateName = string.Empty;
					flag = true;
				}
				if (sPContentType.EditFormTemplateName != "GroupBoardWhereaboutsEditForm")
				{
					sPContentType.EditFormTemplateName = "GroupBoardWhereaboutsEditForm";
					flag = true;
				}
				if (sPContentType.NewFormTemplateName != "GroupBoardWhereaboutsNewForm")
				{
					sPContentType.NewFormTemplateName = "GroupBoardWhereaboutsNewForm";
					flag = true;
				}
				if (flag)
				{
					sPContentType.Update();
				}
			}
		}
	}
}
