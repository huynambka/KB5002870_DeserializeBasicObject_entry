using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPCirculationListUpgradeFeatureReceiver : SPFeatureReceiver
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
		if (upgradeActionName.Equals("UpdateConfirmationFields"))
		{
			Log.InfoTag(2459393u, "Begin UpdateConfirmationFields() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateConfirmationFields(sPWeb, feature);
			Log.InfoTag(2459394u, "End UpdateConfirmationFields()");
		}
		else if (upgradeActionName.Equals("FixupFormTemplateName"))
		{
			Log.InfoTag(2459395u, "Begin FixupFormTemplateName() [SPWeb Url=" + sPWeb.Url + "]");
			FixupFormTemplateName(sPWeb, feature);
			Log.InfoTag(2459396u, "End FixupFormTemplateName()");
		}
		else if (upgradeActionName.Equals("FixupCirculationContentType"))
		{
			Log.InfoTag(2459397u, "Begin FixupCirculationContentType() [SPWeb Url=" + sPWeb.Url + "]");
			FixupCirculationContentType(sPWeb, feature);
			Log.InfoTag(2459398u, "End FixupCirculationContentType()");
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
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Confirmed\"/><FieldRef Name=\"NotConfirmed\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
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
				string text = Convert.ToString(sPListItem["Confirmed"], CultureInfo.InvariantCulture);
				string text2 = Convert.ToString(sPListItem["NotConfirmed"], CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					sPBatchXmlWriter.StartMethod("A" + Convert.ToString(i, CultureInfo.InvariantCulture));
					sPBatchXmlWriter.SetList(list.ID);
					sPBatchXmlWriter.SetVar("Cmd", "Save");
					sPBatchXmlWriter.SetIntVar("ID", sPListItem.ID);
					Dictionary<string, string> dictionary = CirculationConfirmFields.ConvertV3ToV4(text, text2);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4Confirmed", dictionary["V4Confirmed"]);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4ConfirmedNote", dictionary["V4ConfirmedNote"]);
					sPBatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4NotConfirmed", dictionary["V4NotConfirmed"]);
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
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Circulation)];
			if (sPContentType != null)
			{
				if (!string.IsNullOrEmpty(sPContentType.DisplayFormTemplateName))
				{
					sPContentType.DisplayFormTemplateName = string.Empty;
					flag = true;
				}
				if (sPContentType.EditFormTemplateName != "GroupBoardCirculationEditForm")
				{
					sPContentType.EditFormTemplateName = "GroupBoardCirculationEditForm";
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
			flag = false;
			SPContentType sPContentType2 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.OfficialNotice)];
			if (sPContentType2 != null)
			{
				if (!string.IsNullOrEmpty(sPContentType2.DisplayFormTemplateName))
				{
					sPContentType2.DisplayFormTemplateName = string.Empty;
					flag = true;
				}
				if (sPContentType2.EditFormTemplateName != "GroupBoardCirculationEditForm")
				{
					sPContentType2.EditFormTemplateName = "GroupBoardCirculationEditForm";
					flag = true;
				}
				if (!string.IsNullOrEmpty(sPContentType2.NewFormTemplateName))
				{
					sPContentType2.NewFormTemplateName = string.Empty;
					flag = true;
				}
				if (flag)
				{
					sPContentType2.Update();
				}
			}
		}
	}

	private void FixupCirculationContentType(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (!(list.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			SPContentType sPContentType = null;
			foreach (SPContentType contentType in list.ContentTypes)
			{
				if (contentType.Id.Length == 17)
				{
					sPContentType = contentType;
					break;
				}
			}
			if (sPContentType == null)
			{
				continue;
			}
			SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Circulation)];
			if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.Circulation))
			{
				sPContentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.Circulation]);
				if (sPContentType3 == null)
				{
					sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Circulation)];
				}
			}
			Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
			list.ContentTypes.Delete(sPContentType.Id);
		}
	}
}
