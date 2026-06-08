using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200331B RID: 13083
	internal sealed class SPCirculationListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EB6 RID: 40630
		// (get) Token: 0x0601EB8A RID: 125834 RVA: 0x00A8E968 File Offset: 0x00A8CB68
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

		// Token: 0x0601EB8B RID: 125835 RVA: 0x00A8E98C File Offset: 0x00A8CB8C
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("UpdateConfirmationFields"))
			{
				this.Log.InfoTag(2459393U, "Begin UpdateConfirmationFields() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateConfirmationFields(spweb, feature);
				this.Log.InfoTag(2459394U, "End UpdateConfirmationFields()");
				return;
			}
			if (upgradeActionName.Equals("FixupFormTemplateName"))
			{
				this.Log.InfoTag(2459395U, "Begin FixupFormTemplateName() [SPWeb Url=" + spweb.Url + "]");
				this.FixupFormTemplateName(spweb, feature);
				this.Log.InfoTag(2459396U, "End FixupFormTemplateName()");
				return;
			}
			if (upgradeActionName.Equals("FixupCirculationContentType"))
			{
				this.Log.InfoTag(2459397U, "Begin FixupCirculationContentType() [SPWeb Url=" + spweb.Url + "]");
				this.FixupCirculationContentType(spweb, feature);
				this.Log.InfoTag(2459398U, "End FixupCirculationContentType()");
			}
		}

		// Token: 0x0601EB8C RID: 125836 RVA: 0x00A8EAB4 File Offset: 0x00A8CCB4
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
					spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"Confirmed\"/><FieldRef Name=\"NotConfirmed\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"Modified\"/>";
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

		// Token: 0x0601EB8D RID: 125837 RVA: 0x00A8EBA4 File Offset: 0x00A8CDA4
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
					string text = Convert.ToString(splistItem["Confirmed"], CultureInfo.InvariantCulture);
					string text2 = Convert.ToString(splistItem["NotConfirmed"], CultureInfo.InvariantCulture);
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						spbatchXmlWriter.StartMethod("A" + Convert.ToString(num, CultureInfo.InvariantCulture));
						spbatchXmlWriter.SetList(list.ID);
						spbatchXmlWriter.SetVar("Cmd", "Save");
						spbatchXmlWriter.SetIntVar("ID", splistItem.ID);
						Dictionary<string, string> dictionary = CirculationConfirmFields.ConvertV3ToV4(text, text2);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4Confirmed", dictionary["V4Confirmed"]);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4ConfirmedNote", dictionary["V4ConfirmedNote"]);
						spbatchXmlWriter.SetVar("urn:schemas-microsoft-com:office:office#V4NotConfirmed", dictionary["V4NotConfirmed"]);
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

		// Token: 0x0601EB8E RID: 125838 RVA: 0x00A8ED50 File Offset: 0x00A8CF50
		private void FixupFormTemplateName(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					bool flag = false;
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Circulation)];
					if (spcontentType != null)
					{
						if (!string.IsNullOrEmpty(spcontentType.DisplayFormTemplateName))
						{
							spcontentType.DisplayFormTemplateName = string.Empty;
							flag = true;
						}
						if (spcontentType.EditFormTemplateName != "GroupBoardCirculationEditForm")
						{
							spcontentType.EditFormTemplateName = "GroupBoardCirculationEditForm";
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
					flag = false;
					SPContentType spcontentType2 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.OfficialNotice)];
					if (spcontentType2 != null)
					{
						if (!string.IsNullOrEmpty(spcontentType2.DisplayFormTemplateName))
						{
							spcontentType2.DisplayFormTemplateName = string.Empty;
							flag = true;
						}
						if (spcontentType2.EditFormTemplateName != "GroupBoardCirculationEditForm")
						{
							spcontentType2.EditFormTemplateName = "GroupBoardCirculationEditForm";
							flag = true;
						}
						if (!string.IsNullOrEmpty(spcontentType2.NewFormTemplateName))
						{
							spcontentType2.NewFormTemplateName = string.Empty;
							flag = true;
						}
						if (flag)
						{
							spcontentType2.Update();
						}
					}
				}
			}
		}

		// Token: 0x0601EB8F RID: 125839 RVA: 0x00A8EECC File Offset: 0x00A8D0CC
		private void FixupCirculationContentType(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPContentType spcontentType = null;
					foreach (object obj2 in splist.ContentTypes)
					{
						SPContentType spcontentType2 = (SPContentType)obj2;
						if (spcontentType2.Id.Length == 17)
						{
							spcontentType = spcontentType2;
							break;
						}
					}
					if (spcontentType != null)
					{
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Circulation)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.Circulation))
						{
							spcontentType3 = Microsoft.SharePoint.Upgrade.SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.Circulation]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Circulation)];
							}
						}
						Microsoft.SharePoint.Upgrade.SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
					}
				}
			}
		}

		// Token: 0x040193A3 RID: 103331
		private SPLog m_log;
	}
}
