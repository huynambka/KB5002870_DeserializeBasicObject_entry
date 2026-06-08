using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal sealed class SPCallTrackListUpgradeFeatureReceiver : SPFeatureReceiver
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
			Log.InfoTag(2459359u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459360u, "End DoV2VUpgrade()");
		}
		else if (upgradeActionName.Equals("UpdateConfirmationFields"))
		{
			Log.InfoTag(2459361u, "Begin UpdateConfirmationFields() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateConfirmationFields(sPWeb, feature);
			Log.InfoTag(2459362u, "End UpdateConfirmationFields()");
		}
		else if (upgradeActionName.Equals("FixupFormTemplateName"))
		{
			Log.InfoTag(2459363u, "Begin FixupFormTemplateName() [SPWeb Url=" + sPWeb.Url + "]");
			FixupFormTemplateName(sPWeb, feature);
			Log.InfoTag(2459392u, "End FixupFormTemplateName()");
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
			SPFile sPFile = web.RootFolder.Files["default.aspx"];
			if (sPFile != null)
			{
				SPLimitedWebPartManager limitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
				if (limitedWebPartManager != null)
				{
					foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
					{
						if (webPart is WhereaboutsWebPart)
						{
							WhereaboutsWebPart whereaboutsWebPart = webPart as WhereaboutsWebPart;
							whereaboutsWebPart.CallTrackingListId = list.ID;
						}
					}
				}
			}
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e09"))];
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
			SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
			if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.CallTracking))
			{
				sPContentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.CallTracking]);
				if (sPContentType3 == null)
				{
					sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
				}
			}
			Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
			list.ContentTypes.Delete(sPContentType.Id);
			break;
		}
	}

	private void UpdateConfirmationFields(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			string text = null;
			uint maxItemsPerThrottledOperation = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = maxItemsPerThrottledOperation;
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ConfirmedTo\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
			sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			while (true)
			{
				sPQuery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
				SPListItemCollection items = list.GetItems(sPQuery);
				ExecuteBatchUpdateForConfirmationFields(list, items);
				if (items.Count < maxItemsPerThrottledOperation)
				{
					break;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
			}
		}
	}

	private void ExecuteBatchUpdateForConfirmationFields(SPList list, SPListItemCollection listItems)
	{
		SPBatchXmlWriter sPBatchXmlWriter = null;
		try
		{
			uint count = (uint)listItems.Count;
			for (int i = 0; i < count; i++)
			{
				SPListItem sPListItem = listItems[i];
				if (sPBatchXmlWriter == null)
				{
					sPBatchXmlWriter = new SPBatchXmlWriter();
					sPBatchXmlWriter.StartBatch();
				}
				string text = Convert.ToString(sPListItem["ConfirmedTo"], CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(text))
				{
					sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					sPBatchXmlWriter.SetList(list.ID);
					sPBatchXmlWriter.SetVar("Cmd", "Save");
					sPBatchXmlWriter.SetIntVar("ID", sPListItem.ID);
					Dictionary<string, string> dictionary = CalltrackConfirmFields.ConvertV3ToV4(text);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ExpandedCallTo", dictionary["ExpandedCallTo"]);
					sPBatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", sPListItem["Editor"]);
					sPBatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", sPListItem["Modified"]);
					sPBatchXmlWriter.EndMethod();
					if ((i != 0 && i % 100 == 0) || i + 1 == count)
					{
						sPBatchXmlWriter.EndBatch();
						list.ParentWeb.ProcessBatchData(sPBatchXmlWriter.ToString());
						sPBatchXmlWriter.Dispose();
						sPBatchXmlWriter = null;
					}
				}
			}
		}
		finally
		{
			sPBatchXmlWriter?.Dispose();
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
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
			if (sPContentType != null)
			{
				if (!string.IsNullOrEmpty(sPContentType.DisplayFormTemplateName))
				{
					sPContentType.DisplayFormTemplateName = string.Empty;
					flag = true;
				}
				if (!string.IsNullOrEmpty(sPContentType.EditFormTemplateName))
				{
					sPContentType.EditFormTemplateName = string.Empty;
					flag = true;
				}
				if (!string.IsNullOrEmpty(sPContentType.NewFormTemplateName))
				{
					sPContentType.NewFormTemplateName = string.Empty;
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
