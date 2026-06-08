using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x0200332E RID: 13102
	internal sealed class SPWhereaboutsListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EC4 RID: 40644
		// (get) Token: 0x0601EC26 RID: 125990 RVA: 0x00A977AB File Offset: 0x00A959AB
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

		// Token: 0x0601EC27 RID: 125991 RVA: 0x00A977CC File Offset: 0x00A959CC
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
				this.Log.InfoTag(2459546U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature, parameters);
				this.Log.InfoTag(2459547U, "End DoV2VUpgrade()");
				return;
			}
			if (upgradeActionName.Equals("FixupFormTemplateName"))
			{
				this.Log.InfoTag(2459548U, "Begin FixupFormTemplateName() [SPWeb Url=" + spweb.Url + "]");
				this.FixupFormTemplateName(spweb, feature);
				this.Log.InfoTag(2459549U, "End FixupFormTemplateName()");
			}
		}

		// Token: 0x0601EC28 RID: 125992 RVA: 0x00A978A8 File Offset: 0x00A95AA8
		private void DoV2VUpgrade(SPWeb web, SPFeature feature, IDictionary<string, string> parameters)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(new SPContentTypeId("0x0100f52944aa7e22473886d490a6a15ff59e07"))];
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
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.Whereabouts))
						{
							spcontentType3 = SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.Whereabouts]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
							}
						}
						SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
						break;
					}
				}
			}
		}

		// Token: 0x0601EC29 RID: 125993 RVA: 0x00A97A50 File Offset: 0x00A95C50
		private void FixupFormTemplateName(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					bool flag = false;
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.Whereabouts)];
					if (spcontentType != null)
					{
						if (!string.IsNullOrEmpty(spcontentType.DisplayFormTemplateName))
						{
							spcontentType.DisplayFormTemplateName = string.Empty;
							flag = true;
						}
						if (spcontentType.EditFormTemplateName != "GroupBoardWhereaboutsEditForm")
						{
							spcontentType.EditFormTemplateName = "GroupBoardWhereaboutsEditForm";
							flag = true;
						}
						if (spcontentType.NewFormTemplateName != "GroupBoardWhereaboutsNewForm")
						{
							spcontentType.NewFormTemplateName = "GroupBoardWhereaboutsNewForm";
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

		// Token: 0x040193D7 RID: 103383
		private SPLog m_log;
	}
}
