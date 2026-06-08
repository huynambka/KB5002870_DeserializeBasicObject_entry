using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint
{
	// Token: 0x02003328 RID: 13096
	internal sealed class SPIMEDicListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EBF RID: 40639
		// (get) Token: 0x0601EC0A RID: 125962 RVA: 0x00A96124 File Offset: 0x00A94324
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

		// Token: 0x0601EC0B RID: 125963 RVA: 0x00A96148 File Offset: 0x00A94348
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
				this.Log.InfoTag(2459528U, "Begin DoV2VUpgrade() [SPWeb Url=" + spweb.Url + "]");
				this.DoV2VUpgrade(spweb, feature);
				this.Log.InfoTag(2459529U, "End DoV2VUpgrade()");
			}
		}

		// Token: 0x0601EC0C RID: 125964 RVA: 0x00A961D0 File Offset: 0x00A943D0
		private void DoV2VUpgrade(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					SPContentType spcontentType = splist.ContentTypes[splist.ContentTypes.BestMatch(new SPContentTypeId("0x0100bba2f338c3f4411fa8ea14bf587e0e9901"))];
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
						SPContentType spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.IMEDictionaryItem)];
						if (spcontentType3 == null || !spcontentType3.Id.IsChildOf(ContentTypeId.IMEDictionaryItem))
						{
							spcontentType3 = SPUtility.AddContentTypeToList(splist, web.Site.RootWeb.ContentTypes[ContentTypeId.IMEDictionaryItem]);
							if (spcontentType3 == null)
							{
								spcontentType3 = splist.ContentTypes[splist.ContentTypes.BestMatch(ContentTypeId.IMEDictionaryItem)];
							}
						}
						SPUtility.UpdateContentTypeOfListItems(splist, spcontentType, spcontentType3);
						splist.ContentTypes.Delete(spcontentType.Id);
					}
				}
			}
		}

		// Token: 0x040193C3 RID: 103363
		private SPLog m_log;
	}
}
