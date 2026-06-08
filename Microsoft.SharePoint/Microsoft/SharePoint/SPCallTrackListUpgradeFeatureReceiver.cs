using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200331A RID: 13082
	internal sealed class SPCallTrackListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EB5 RID: 40629
		// (get) Token: 0x0601EB83 RID: 125827 RVA: 0x00A8E294 File Offset: 0x00A8C494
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

		// Token: 0x0601EB84 RID: 125828 RVA: 0x00A8E2B8 File Offset: 0x00A8C4B8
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
				this.Log.InfoTag(2459359U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459360U, "End DoV2VUpgrade()");
				return;
			}
			if (upgradeActionName.Equals("UpdateConfirmationFields"))
			{
				this.Log.InfoTag(2459361U, "Begin UpdateConfirmationFields() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateConfirmationFields(spweb, feature);
				this.Log.InfoTag(2459362U, "End UpdateConfirmationFields()");
				return;
			}
			if (upgradeActionName.Equals("FixupFormTemplateName"))
			{
				this.Log.InfoTag(2459363U, "Begin FixupFormTemplateName() [SPWeb Url=" + spweb.Url + "]");
				this.FixupFormTemplateName(spweb, feature);
				this.Log.InfoTag(2459392U, "End FixupFormTemplateName()");
			}
		}

		// Token: 0x0601EB85 RID: 125829 RVA: 0x00A8E3E4 File Offset: 0x00A8C5E4
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPFile spfile = web.RootFolder.Files["default.aspx"];
					if (spfile != null)
					{
						SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
						if (limitedWebPartManager != null)
						{
							foreach (object obj2 in limitedWebPartManager.WebParts)
							{
								global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj2;
								if (webPart is WhereaboutsWebPart)
								{
									WhereaboutsWebPart whereaboutsWebPart = webPart as WhereaboutsWebPart;
									whereaboutsWebPart.CallTrackingListId = splist.ID;
								}
							}
						}
					}
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e09"))];
					if (spcontentType == null)
					{
						foreach (object obj3 in splist.ContentTypes)
						{
							SPContentType spcontentType2 = (SPContentType)obj3;
							if (spcontentType2.Id.Length == 17)
							{
								spcontentType = spcontentType2;
								break;
							}
						}
					}
					if (spcontentType != null)
					{
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.CallTracking))
						{
							spcontentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.CallTracking]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
							}
						}
						Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
						break;
					}
				}
			}
		}

		// Token: 0x0601EB86 RID: 125830 RVA: 0x00A8E630 File Offset: 0x00A8C830
		private void UpdateConfirmationFields(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					string text = null;
					uint maxItemsPerThrottledOperation = splist.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
					SPQuery spquery = new SPQuery();
					spquery.RowLimit = maxItemsPerThrottledOperation;
					spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ConfirmedTo\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
					spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
					for (;;)
					{
						spquery.ListItemCollectionPosition = ((text == null) ? null : new SPListItemCollectionPosition(text));
						SPListItemCollection items = splist.GetItems(spquery);
						this.ExecuteBatchUpdateForConfirmationFields(splist, items);
						if ((long)items.Count < (long)((ulong)maxItemsPerThrottledOperation))
						{
							break;
						}
						text = items.ListItemCollectionPosition.PagingInfo;
					}
				}
			}
		}

		// Token: 0x0601EB87 RID: 125831 RVA: 0x00A8E720 File Offset: 0x00A8C920
		private void ExecuteBatchUpdateForConfirmationFields(SPList list, SPListItemCollection listItems)
		{
			SPBatchXmlWriter spbatchXmlWriter = null;
			try
			{
				uint count = (uint)listItems.Count;
				int num = 0;
				while ((long)num < (long)((ulong)count))
				{
					SPListItem splistItem = listItems[num];
					if (spbatchXmlWriter == null)
					{
						spbatchXmlWriter = new SPBatchXmlWriter();
						spbatchXmlWriter.StartBatch();
					}
					string text = Convert.ToString(splistItem["ConfirmedTo"], CultureInfo.InvariantCulture);
					if (!string.IsNullOrEmpty(text))
					{
						spbatchXmlWriter.StartMethod("A" + Convert.ToString(num, CultureInfo.InvariantCulture));
						spbatchXmlWriter.SetList(list.ID);
						spbatchXmlWriter.SetVar("Cmd", "Save");
						spbatchXmlWriter.SetIntVar("ID", splistItem.ID);
						Dictionary<string, string> dictionary = CalltrackConfirmFields.ConvertV3ToV4(text);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#ExpandedCallTo", dictionary["ExpandedCallTo"]);
						spbatchXmlWriter.SetStrObjVar("urn:schemas-microsoft-com:office:office#Editor", splistItem["Editor"]);
						spbatchXmlWriter.SetDateTimeObjVar("urn:schemas-microsoft-com:office:office#Modified", splistItem["Modified"]);
						spbatchXmlWriter.EndMethod();
						if ((num != 0 && num % 100 == 0) || (long)(num + 1) == (long)((ulong)count))
						{
							spbatchXmlWriter.EndBatch();
							list.ParentWeb.ProcessBatchData(spbatchXmlWriter.ToString());
							spbatchXmlWriter.Dispose();
							spbatchXmlWriter = null;
						}
					}
					num++;
				}
			}
			finally
			{
				if (spbatchXmlWriter != null)
				{
					spbatchXmlWriter.Dispose();
				}
			}
		}

		// Token: 0x0601EB88 RID: 125832 RVA: 0x00A8E878 File Offset: 0x00A8CA78
		private void FixupFormTemplateName(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					bool flag = false;
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.CallTracking)];
					if (spcontentType != null)
					{
						if (!string.IsNullOrEmpty(spcontentType.DisplayFormTemplateName))
						{
							spcontentType.DisplayFormTemplateName = string.Empty;
							flag = true;
						}
						if (!string.IsNullOrEmpty(spcontentType.EditFormTemplateName))
						{
							spcontentType.EditFormTemplateName = string.Empty;
							flag = true;
						}
						if (!string.IsNullOrEmpty(spcontentType.NewFormTemplateName))
						{
							spcontentType.NewFormTemplateName = string.Empty;
							flag = true;
						}
						if (flag)
						{
							spcontentType.Update();
						}
					}
				}
			}
		}

		// Token: 0x040193A2 RID: 103330
		private SPLog m_log;
	}
}
