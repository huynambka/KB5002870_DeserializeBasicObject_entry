using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x02003327 RID: 13095
	internal sealed class SPHolidaysListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EBE RID: 40638
		// (get) Token: 0x0601EC04 RID: 125956 RVA: 0x00A95C56 File Offset: 0x00A93E56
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

		// Token: 0x0601EC05 RID: 125957 RVA: 0x00A95C78 File Offset: 0x00A93E78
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
				this.Log.InfoTag(2459524U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459525U, "End DoV2VUpgrade()");
				return;
			}
			if (upgradeActionName.Equals("SetDateOnlyFormat"))
			{
				this.Log.InfoTag(2459526U, "Begin SetDateOnlyFormat() [SPWeb Url=" + spweb.Url + "]");
				SPHolidaysListUpgradeFeatureReceiver.SetDateOnlyFormat(spweb, feature);
				this.Log.InfoTag(2459527U, "End SetDateOnlyFormat()");
			}
		}

		// Token: 0x0601EC06 RID: 125958 RVA: 0x00A95D50 File Offset: 0x00A93F50
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					this.UpdateHolidayDate(splist);
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e04"))];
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
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Holiday)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.Holiday))
						{
							spcontentType3 = SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.Holiday]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Holiday)];
							}
						}
						SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
						break;
					}
				}
			}
		}

		// Token: 0x0601EC07 RID: 125959 RVA: 0x00A95F00 File Offset: 0x00A94100
		private void UpdateHolidayDate(SPList list)
		{
			List<SPListItem> list2 = new List<SPListItem>();
			string text = null;
			uint maxItemsPerThrottledOperation = list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = maxItemsPerThrottledOperation;
			spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Date\"/><FieldRef Name=\"HolidayDate\"/>";
			spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			for (;;)
			{
				spquery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
				SPListItemCollection items = list.GetItems(spquery);
				for (int i = 0; i < items.Count; i++)
				{
					list2.Add(items[i]);
				}
				if ((long)items.Count < (long)((ulong)maxItemsPerThrottledOperation))
				{
					break;
				}
				text = items.ListItemCollectionPosition.PagingInfo;
			}
			foreach (SPListItem splistItem in list2)
			{
				string text2 = string.Empty;
				try
				{
					text2 = splistItem["Date"] as string;
				}
				catch (ArgumentException)
				{
				}
				if (string.IsNullOrEmpty(text2))
				{
					try
					{
						text2 = splistItem["HolidayDate"] as string;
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
						splistItem["V4HolidayDate"] = dateTime;
						splistItem.SystemUpdate();
					}
					catch (FormatException)
					{
					}
				}
			}
		}

		// Token: 0x0601EC08 RID: 125960 RVA: 0x00A96084 File Offset: 0x00A94284
		private static void SetDateOnlyFormat(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPFieldDateTime spfieldDateTime = null;
					try
					{
						spfieldDateTime = (SPFieldDateTime)splist.Fields[SPBuiltInFieldId.V4HolidayDate];
					}
					catch (ArgumentException)
					{
						continue;
					}
					spfieldDateTime.DisplayFormat = SPDateTimeFieldFormatType.DateOnly;
				}
			}
		}

		// Token: 0x040193C2 RID: 103362
		private SPLog m_log;
	}
}
