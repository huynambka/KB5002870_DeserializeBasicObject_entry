using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200332A RID: 13098
	internal sealed class SPPictureLibraryUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EC11 RID: 125969 RVA: 0x00A965FC File Offset: 0x00A947FC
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
				this.DoV2VUpgrade(spweb, feature);
			}
		}

		// Token: 0x0601EC12 RID: 125970 RVA: 0x00A9664C File Offset: 0x00A9484C
		private void DoV2VUpgrade(SPWeb web, SPFeature feature)
		{
			List<Guid> list = new List<Guid>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					list.Add(splist.ID);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\picturelibrary\\piclib\\", 15);
			string text = Path.Combine(versionedGenericSetupPath, "schema.xml");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			XmlElement xmlElement = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 6 + "\"]") as XmlElement;
			string text2 = "$Resources:core,piclibThumbnailsView;";
			StringCollection stringCollection = null;
			string innerXml = xmlElement.SelectSingleNode("descendant::Query").InnerXml;
			uint num = 30U;
			XmlElement xmlElement2 = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 2 + "\"]") as XmlElement;
			string text3 = "$Resources:core,piclibSinglePictView;";
			StringCollection stringCollection2 = null;
			string innerXml2 = xmlElement2.SelectSingleNode("descendant::Query").InnerXml;
			uint num2 = 1U;
			foreach (Guid guid in list)
			{
				SPList splist2 = web.Lists[guid];
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				SPView spview = null;
				SPView spview2 = null;
				foreach (object obj2 in splist2.Views)
				{
					SPView spview3 = (SPView)obj2;
					int num3;
					if (int.TryParse(spview3.BaseViewID, out num3))
					{
						switch (num3)
						{
						case 1:
							arrayList2.Add(spview3);
							break;
						case 2:
							spview = spview3;
							break;
						case 3:
						case 7:
						case 8:
							arrayList.Add(spview3);
							break;
						case 6:
							spview2 = spview3;
							break;
						}
					}
				}
				foreach (object obj3 in arrayList2)
				{
					SPView spview4 = (SPView)obj3;
					try
					{
						spview4.DefaultView = false;
						spview4.TabularView = true;
						spview4.Update();
					}
					catch
					{
						this.Log.WarningTag(2889728U, string.Format(CultureInfo.InvariantCulture, "Error updating all pictures view for picture library {0} at Web {1}.", new object[] { splist2.Title, web.Url }));
					}
				}
				for (int i = 0; i < arrayList.Count; i++)
				{
					SPView spview5 = (SPView)arrayList[i];
					try
					{
						spview5.Delete();
					}
					catch
					{
						this.Log.WarningTag(2889729U, string.Format(CultureInfo.InvariantCulture, "Error deleting view for picture library {0} at Web {1}. It's possible that the view page is checked out.", new object[] { splist2.Title, web.Url }));
					}
				}
				try
				{
					if (spview2 == null)
					{
						spview2 = splist2.Views.Add(text2, stringCollection, innerXml, string.Empty, string.Empty, num, true, true, SPViewCollection.SPViewType.Html, false, 6);
						spview2.Update();
					}
					SPPictureLibraryUpgradeFeatureReceiver.FixupViewXml(xmlElement, spview2);
				}
				catch
				{
					this.Log.WarningTag(2889730U, string.Format(CultureInfo.InvariantCulture, "Error creating default view for picture library {0} at Web {1}.", new object[] { splist2.Title, web.Url }));
				}
				try
				{
					if (spview == null)
					{
						spview = splist2.Views.Add(text3, stringCollection2, innerXml2, string.Empty, string.Empty, num2, true, false, SPViewCollection.SPViewType.Html, false, 2);
						spview.Update();
					}
					SPPictureLibraryUpgradeFeatureReceiver.FixupViewXml(xmlElement2, spview);
				}
				catch
				{
					this.Log.WarningTag(2889731U, string.Format(CultureInfo.InvariantCulture, "Error creating single picture view for picture library {0} at Web {1}.", new object[] { splist2.Title, web.Url }));
				}
			}
		}

		// Token: 0x0601EC13 RID: 125971 RVA: 0x00A96B28 File Offset: 0x00A94D28
		private static void FixupViewXml(XmlElement viewElement, SPView theView)
		{
			if (theView == null)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(theView.GetViewXml());
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//View");
			xmlNode.RemoveAll();
			xmlNode.InnerXml = viewElement.InnerXml;
			theView.SetViewXml(xmlNode.OuterXml);
			theView.Update();
		}

		// Token: 0x17009EC0 RID: 40640
		// (get) Token: 0x0601EC14 RID: 125972 RVA: 0x00A96B7B File Offset: 0x00A94D7B
		private SPLog Log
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

		// Token: 0x040193C4 RID: 103364
		private const int allPicturesViewID = 1;

		// Token: 0x040193C5 RID: 103365
		private const int singlePictViewID = 2;

		// Token: 0x040193C6 RID: 103366
		private const int explorerViewID = 3;

		// Token: 0x040193C7 RID: 103367
		private const int thumbnailsViewID = 6;

		// Token: 0x040193C8 RID: 103368
		private const int selectedPicturesViewID = 7;

		// Token: 0x040193C9 RID: 103369
		private const int slideShowViewID = 8;

		// Token: 0x040193CA RID: 103370
		private SPLog m_log;
	}
}
