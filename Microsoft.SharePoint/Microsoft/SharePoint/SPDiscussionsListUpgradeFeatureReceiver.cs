using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200331D RID: 13085
	internal sealed class SPDiscussionsListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EB8 RID: 40632
		// (get) Token: 0x0601EB99 RID: 125849 RVA: 0x00A8F8C8 File Offset: 0x00A8DAC8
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

		// Token: 0x0601EB9A RID: 125850 RVA: 0x00A8F8EC File Offset: 0x00A8DAEC
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("EnsureFeaturedDiscussions"))
			{
				this.EnsureFeaturedDiscussions(spweb, feature);
			}
			if (upgradeActionName.Equals("EnsureDisableGridEditing"))
			{
				this.EnsureDisableGridEditing(spweb, feature);
			}
			if (upgradeActionName.Equals("FixupViewJSLink"))
			{
				this.FixupViewJSLink(spweb, feature);
			}
			if (upgradeActionName.Equals("SetPagingRowLimitForViews"))
			{
				this.SetPagingRowLimitForViews(spweb, feature);
			}
		}

		// Token: 0x0601EB9B RID: 125851 RVA: 0x00A8F97C File Offset: 0x00A8DB7C
		private void EnsureDisableGridEditing(SPWeb web, SPFeature feature)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					try
					{
						splist.DisableGridEditing = true;
						splist.Update();
					}
					catch (SPException ex)
					{
						this.Log.WarningTag(3470563U, "SPDiscussionsListUpgradeFeatureReceiver.EnsureDisableGridEditing: Failed to update DisableGridEditing property for '{0}'. Details: '{1}'.", new object[]
						{
							splist.RootFolder.Url,
							ex
						});
					}
				}
			}
		}

		// Token: 0x0601EB9C RID: 125852 RVA: 0x00A8FA34 File Offset: 0x00A8DC34
		private void EnsureFeaturedDiscussions(SPWeb web, SPFeature feature)
		{
			string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\discussionslist\\discuss\\", 15);
			string text = Path.Combine(versionedGenericSetupPath, "schema.xml");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(text))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement xmlElement = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 7 + "\"]") as XmlElement;
			XmlElement xmlElement2 = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 5 + "\"]") as XmlElement;
			string value = xmlElement2.Attributes["DisplayName"].Value;
			StringCollection stringCollectionFieldsFromXml = this.GetStringCollectionFieldsFromXml(xmlElement2);
			string innerXml = xmlElement2.SelectSingleNode("descendant::Query").InnerXml;
			string value2 = xmlElement.Attributes["DisplayName"].Value;
			StringCollection stringCollectionFieldsFromXml2 = this.GetStringCollectionFieldsFromXml(xmlElement);
			string innerXml2 = xmlElement.SelectSingleNode("descendant::Query").InnerXml;
			List<Guid> list = new List<Guid>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					list.Add(splist.ID);
				}
			}
			foreach (Guid guid in list)
			{
				SPList splist2 = web.Lists[guid];
				SPView spview = splist2.Views.Add(value, stringCollectionFieldsFromXml, innerXml, string.Empty, string.Empty, 30U, false, false, SPViewCollection.SPViewType.Html, false, 5);
				SPView spview2 = splist2.Views.Add(value2, stringCollectionFieldsFromXml2, innerXml2, string.Empty, string.Empty, 30U, false, false, SPViewCollection.SPViewType.Html, false, 7);
				spview.Update();
				spview2.Update();
			}
		}

		// Token: 0x0601EB9D RID: 125853 RVA: 0x00A8FC54 File Offset: 0x00A8DE54
		private void FixupViewJSLink(SPWeb web, SPFeature feature)
		{
			for (int i = 0; i < web.Lists.Count; i++)
			{
				SPList splist = web.Lists[i];
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					for (int j = 0; j < splist.Views.Count; j++)
					{
						SPView spview = splist.Views[j];
						int num;
						if (int.TryParse(spview.BaseViewID, out num))
						{
							bool flag = false;
							if (num > 1 && num < 8 && spview.JSLink != null && spview.JSLink.Length > 0)
							{
								if (spview.JSLink != null)
								{
									SPView spview2 = spview;
									spview2.JSLink += "|sp.ui.discussions.js";
								}
								else
								{
									spview.JSLink = "sp.ui.discussions.js";
								}
								flag = true;
							}
							if (num == 2)
							{
								foreach (string text in this.fieldsForFlatView)
								{
									if (splist.Fields.ContainsField(text) && !spview.ViewFields.Exists(text))
									{
										spview.ViewFields.Add(text);
										flag = true;
									}
								}
							}
							if (flag)
							{
								try
								{
									spview.Update();
								}
								catch (SPException ex)
								{
									if (num == 2 && spview.Url.EndsWith("/flat.aspx", StringComparison.OrdinalIgnoreCase))
									{
										try
										{
											SPFile file = web.GetFile(spview.Url);
											if (file != null && file.Exists && file.CheckOutType != SPFile.SPCheckOutType.None)
											{
												file.UndoCheckOut();
												file.Update();
												spview.Update();
											}
											goto IL_01C2;
										}
										catch (SPException ex2)
										{
											this.Log.WarningTag(2744346U, "SPDiscussionsListUpgradeFeatureReceiver.FixupViewJSLink: Failed to undo checkout and retry SPView update therefore adding O15 fields and JSLink was skipped on view '{0}'. Details: '{1}'.", new object[] { spview.Url, ex2 });
											goto IL_01C2;
										}
									}
									this.Log.WarningTag(2744347U, "SPDiscussionsListUpgradeFeatureReceiver.FixupViewJSLink: Skipping adding O15 fields and JSLink to view '{0}' because the view could not be updated. Details: '{1}'", new object[] { spview.Url, ex });
									IL_01C2:;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601EB9E RID: 125854 RVA: 0x00A8FE6C File Offset: 0x00A8E06C
		private StringCollection GetStringCollectionFieldsFromXml(XmlElement element)
		{
			StringCollection stringCollection = new StringCollection();
			XmlNodeList xmlNodeList = element.SelectNodes("descendant::FieldRef");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				stringCollection.Add(xmlNode.Attributes["Name"].Value);
			}
			return stringCollection;
		}

		// Token: 0x0601EB9F RID: 125855 RVA: 0x00A8FEEC File Offset: 0x00A8E0EC
		private void SetPagingRowLimitForViews(SPWeb web, SPFeature feature)
		{
			this.Log.InfoTag(2478624U, "Begin SetPagingRowLimitForViews() [SPWeb Url=" + web.Url + "]");
			List<Guid> list = new List<Guid>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					list.Add(splist.ID);
				}
			}
			foreach (Guid guid in list)
			{
				SPList splist2 = web.Lists[guid];
				SPViewCollection views = splist2.Views;
				for (int i = 0; i < views.Count; i++)
				{
					SPView spview = views[i];
					if ((spview.BaseViewID == "5" || spview.BaseViewID == "6" || spview.BaseViewID == "7") && !spview.Paged && spview.RowLimit == 2147483647U)
					{
						this.Log.InfoTag(2478625U, "Updating view with Url temp:" + spview.Url);
						spview.Paged = true;
						spview.RowLimit = 20U;
						spview.Update();
					}
				}
			}
			this.Log.InfoTag(2478626U, "End SetPagingRowLimitForViews() [SPWeb Url=" + web.Url + "]");
		}

		// Token: 0x040193A5 RID: 103333
		private const int managedViewID = 5;

		// Token: 0x040193A6 RID: 103334
		private const int featuredViewID = 7;

		// Token: 0x040193A7 RID: 103335
		private const int managedRowLimit = 30;

		// Token: 0x040193A8 RID: 103336
		private const int featuredRowLimit = 30;

		// Token: 0x040193A9 RID: 103337
		private string[] fieldsForFlatView = new string[]
		{
			"Body", "TrimmedBody", "Author", "Created", "ItemChildCount", "MyEditor", "ParentItemEditor", "ParentItemID", "BestAnswerId", "Modified",
			"IsFeatured"
		};

		// Token: 0x040193AA RID: 103338
		private SPLog m_log;
	}
}
