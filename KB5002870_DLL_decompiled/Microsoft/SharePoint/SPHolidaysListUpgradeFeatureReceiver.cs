using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class SPHolidaysListUpgradeFeatureReceiver : SPFeatureReceiver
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
			Log.InfoTag(2459524u, "Begin DoV2VUpgrade() [SPWeb Url=" + sPWeb.Url + "]");
			DoV2VUpgrade(sPWeb, feature, parameters);
			Log.InfoTag(2459525u, "End DoV2VUpgrade()");
		}
		else if (upgradeActionName.Equals("SetDateOnlyFormat"))
		{
			Log.InfoTag(2459526u, "Begin SetDateOnlyFormat() [SPWeb Url=" + sPWeb.Url + "]");
			SetDateOnlyFormat(sPWeb, feature);
			Log.InfoTag(2459527u, "End SetDateOnlyFormat()");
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
			UpdateHolidayDate(list);
			SPContentType sPContentType = list.ContentTypes[list.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e04"))];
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
			SPContentType sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Holiday)];
			if (sPContentType3 == null || !sPContentType3.Id.IsChildOf(ContentTypeId.Holiday))
			{
				sPContentType3 = SPUtility.AddContentTypeToList(list, web.Site.RootWeb.ContentTypes[ContentTypeId.Holiday]);
				if (sPContentType3 == null)
				{
					sPContentType3 = list.ContentTypes[list.ContentTypes.BestMatch(ContentTypeId.Holiday)];
				}
			}
			SPUtility.UpdateContentTypeOfListItems(list, sPContentType, sPContentType3);
			list.ContentTypes.Delete(sPContentType.Id);
			break;
		}
	}

	private void UpdateHolidayDate(SPList list)
	{
		List<SPListItem> list2 = new List<SPListItem>();
		string text = null;
		uint maxItemsPerThrottledOperation = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = maxItemsPerThrottledOperation;
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Date\"/><FieldRef Name=\"HolidayDate\"/>";
		sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		while (true)
		{
			sPQuery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
			SPListItemCollection items = list.GetItems(sPQuery);
			for (int i = 0; i < items.Count; i++)
			{
				list2.Add(items[i]);
			}
			if (items.Count < maxItemsPerThrottledOperation)
			{
				break;
			}
			text = items.ListItemCollectionPosition.PagingInfo;
		}
		foreach (SPListItem item in list2)
		{
			string text2 = string.Empty;
			try
			{
				text2 = item["Date"] as string;
			}
			catch (ArgumentException)
			{
			}
			if (string.IsNullOrEmpty(text2))
			{
				try
				{
					text2 = item["HolidayDate"] as string;
				}
				catch (ArgumentException)
				{
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					DateTime dateTime = DateTime.Parse(text2, CultureInfo.InvariantCulture);
					item["V4HolidayDate"] = dateTime;
					item.SystemUpdate();
				}
				catch (FormatException)
				{
				}
			}
		}
	}

	private static void SetDateOnlyFormat(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (list.TemplateFeatureId == feature.DefinitionId)
			{
				SPFieldDateTime sPFieldDateTime = null;
				try
				{
					sPFieldDateTime = (SPFieldDateTime)list.Fields[SPBuiltInFieldId.V4HolidayDate];
				}
				catch (ArgumentException)
				{
					continue;
				}
				sPFieldDateTime.DisplayFormat = SPDateTimeFieldFormatType.DateOnly;
			}
		}
	}
}
