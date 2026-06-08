using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F6 RID: 5366
	internal class SPListInstanceElement : SPElementDefinition
	{
		// Token: 0x17004313 RID: 17171
		// (get) Token: 0x0600DA18 RID: 55832 RVA: 0x00559D52 File Offset: 0x00557F52
		public string FeatureId
		{
			get
			{
				return base.GetRootAttrVal("FeatureId");
			}
		}

		// Token: 0x17004314 RID: 17172
		// (get) Token: 0x0600DA19 RID: 55833 RVA: 0x00559D5F File Offset: 0x00557F5F
		public bool RootWebOnly
		{
			get
			{
				return base.GetRootAttrIsTrue("RootWebOnly");
			}
		}

		// Token: 0x17004315 RID: 17173
		// (get) Token: 0x0600DA1A RID: 55834 RVA: 0x00559D6C File Offset: 0x00557F6C
		public string TemplateType
		{
			get
			{
				return base.GetRootAttrVal("TemplateType");
			}
		}

		// Token: 0x17004316 RID: 17174
		// (get) Token: 0x0600DA1B RID: 55835 RVA: 0x00559D79 File Offset: 0x00557F79
		public string Title
		{
			get
			{
				return base.GetRootAttrVal("Title");
			}
		}

		// Token: 0x17004317 RID: 17175
		// (get) Token: 0x0600DA1C RID: 55836 RVA: 0x00559D86 File Offset: 0x00557F86
		public string TitleResourceToken
		{
			get
			{
				if (base.XmlDefinitionWithResourceTokens != null)
				{
					return SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Title");
				}
				return this.Title;
			}
		}

		// Token: 0x17004318 RID: 17176
		// (get) Token: 0x0600DA1D RID: 55837 RVA: 0x00559DA7 File Offset: 0x00557FA7
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17004319 RID: 17177
		// (get) Token: 0x0600DA1E RID: 55838 RVA: 0x00559DB4 File Offset: 0x00557FB4
		public string DescriptionResourceToken
		{
			get
			{
				if (base.XmlDefinitionWithResourceTokens != null)
				{
					return SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Description");
				}
				return this.Description;
			}
		}

		// Token: 0x1700431A RID: 17178
		// (get) Token: 0x0600DA1F RID: 55839 RVA: 0x00559DD5 File Offset: 0x00557FD5
		public string Url
		{
			get
			{
				return base.GetRootAttrVal("Url");
			}
		}

		// Token: 0x1700431B RID: 17179
		// (get) Token: 0x0600DA20 RID: 55840 RVA: 0x00559DE2 File Offset: 0x00557FE2
		public static string RootTag
		{
			get
			{
				return "ListInstance";
			}
		}

		// Token: 0x1700431C RID: 17180
		// (get) Token: 0x0600DA21 RID: 55841 RVA: 0x00559DE9 File Offset: 0x00557FE9
		public string DocumentTemplate
		{
			get
			{
				return base.GetRootAttrVal("DocumentTemplate");
			}
		}

		// Token: 0x1700431D RID: 17181
		// (get) Token: 0x0600DA22 RID: 55842 RVA: 0x00559DF6 File Offset: 0x00557FF6
		public string QuickLaunchUrl
		{
			get
			{
				return base.GetRootAttrVal("QuickLaunchUrl");
			}
		}

		// Token: 0x1700431E RID: 17182
		// (get) Token: 0x0600DA23 RID: 55843 RVA: 0x00559E03 File Offset: 0x00558003
		public string OnQuickLaunch
		{
			get
			{
				return base.GetRootAttrVal("OnQuickLaunch");
			}
		}

		// Token: 0x1700431F RID: 17183
		// (get) Token: 0x0600DA24 RID: 55844 RVA: 0x00559E10 File Offset: 0x00558010
		public string CustomSchema
		{
			get
			{
				return base.GetRootAttrVal("CustomSchema");
			}
		}

		// Token: 0x17004320 RID: 17184
		// (get) Token: 0x0600DA25 RID: 55845 RVA: 0x00559E1D File Offset: 0x0055801D
		public string HyperlinkBaseUrl
		{
			get
			{
				return base.GetRootAttrVal("HyperlinkBaseUrl");
			}
		}

		// Token: 0x17004321 RID: 17185
		// (get) Token: 0x0600DA26 RID: 55846 RVA: 0x00559E2A File Offset: 0x0055802A
		internal bool? Hidden
		{
			get
			{
				return SPUtility.XmlIsAttrTrueOrNull(base.XmlDefinition, "Hidden");
			}
		}

		// Token: 0x17004322 RID: 17186
		// (get) Token: 0x0600DA27 RID: 55847 RVA: 0x00559E3C File Offset: 0x0055803C
		internal bool? VersioningEnabled
		{
			get
			{
				return SPUtility.XmlIsAttrTrueOrNull(base.XmlDefinition, "VersioningEnabled");
			}
		}

		// Token: 0x17004323 RID: 17187
		// (get) Token: 0x0600DA28 RID: 55848 RVA: 0x00559E50 File Offset: 0x00558050
		internal XmlNode DataSourceNode
		{
			get
			{
				string text = SPFeatureDefinition.WssPrefix + "DataSource";
				return base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
			}
		}

		// Token: 0x0600DA29 RID: 55849 RVA: 0x00559E84 File Offset: 0x00558084
		internal override bool SupportsAppLogicUpgrade(SPWeb web)
		{
			SPList existingList = this.GetExistingList(web, false);
			return existingList != null && (this.VersioningEnabled == null || existingList.EnableVersioning == this.VersioningEnabled.Value) && (this.Hidden == null || existingList.Hidden == this.Hidden.Value) && this.GetDataNode(base.XmlDefinition) == null;
		}

		// Token: 0x0600DA2A RID: 55850 RVA: 0x00559EFC File Offset: 0x005580FC
		private SPList GetExistingList(SPWeb web, bool fShouldDeleteExistingListIfNecessary = false)
		{
			SPList splist = null;
			splist = web.Lists.GetListByName(this.Title, false);
			if (splist == null && !string.IsNullOrEmpty(this.Url))
			{
				string text = SPUtility.ConcatUrls(web.ServerRelativeUrl, this.Url);
				try
				{
					splist = web.GetList(text);
				}
				catch (FileNotFoundException)
				{
					splist = null;
				}
			}
			if (splist != null)
			{
				int num = 100;
				if (!string.IsNullOrEmpty(this.TemplateType))
				{
					num = int.Parse(this.TemplateType, NumberFormatInfo.InvariantInfo);
				}
				if (num == 124)
				{
					ULS.SendTraceTag(5568085U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found list instance of Composed Looks list in a web template package.");
					XmlNode dataNode = this.GetDataNode(base.XmlDefinition);
					if (dataNode != null && dataNode.ChildNodes.Count > 0)
					{
						if (fShouldDeleteExistingListIfNecessary)
						{
							ULS.SendTraceTag(5568086U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list instance in the package has data, so delete the existing one that was provisioned by the GLOBAL#0 template.");
							splist.AllowDeletion = true;
							splist.Update();
							splist.Delete();
							ULS.SendTraceTag(5568087U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted the existing Composed Looks list.");
						}
						splist = null;
					}
					else
					{
						ULS.SendTraceTag(5568088U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list instance in the package does not have data, so just use the existing one that was provisioned by the GLOBAL#0 template.");
					}
				}
			}
			return splist;
		}

		// Token: 0x0600DA2B RID: 55851 RVA: 0x0055A020 File Offset: 0x00558220
		private XmlNode GetDataNode(XmlNode xmlListInstance)
		{
			string text = SPElementDefinition.WssPrefix + "Data/" + SPElementDefinition.WssPrefix + "Rows";
			return xmlListInstance.SelectSingleNode(text, base.NamespaceManager);
		}

		// Token: 0x0600DA2C RID: 55852 RVA: 0x0055A054 File Offset: 0x00558254
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			bool flag = base.FeatureDefinition.Scope == SPFeatureScope.Site;
			bool flag2 = true;
			if (!flag && this.RootWebOnly && !web.IsRootWeb)
			{
				flag2 = false;
			}
			if (flag2)
			{
				SPWeb spweb;
				if (flag)
				{
					spweb = site.RootWeb;
				}
				else
				{
					spweb = web;
				}
				SPList splist = this.EnsureListExists(spweb, SPSolutionExporter.IsGeneratedBySaveAsTemplate(props), base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm);
				if (!splist.RestrictUserUpdates)
				{
					this.EnsureDataProvisioned(splist);
					return;
				}
				ULS.SendTraceTag(2139019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Neglecting data in restricted list");
			}
		}

		// Token: 0x0600DA2D RID: 55853 RVA: 0x0055A0E0 File Offset: 0x005582E0
		internal SPList EnsureListExists(SPWeb web, bool bCreateFromSTP, bool bUserFeature)
		{
			SPList splist = this.GetExistingList(web, true);
			if (splist == null)
			{
				SPListTemplate.QuickLaunchOptions quickLaunchOptions = SPListTemplate.QuickLaunchOptions.Off;
				string text = base.FeatureDefinition.Id.ToString();
				string text2 = null;
				string text3 = null;
				string text4 = null;
				if (!string.IsNullOrEmpty(this.FeatureId))
				{
					text = this.FeatureId;
				}
				if (!string.IsNullOrEmpty(this.DocumentTemplate))
				{
					text3 = this.DocumentTemplate;
				}
				if (this.DataSourceNode != null)
				{
					text2 = this.DataSourceNode.OuterXml;
				}
				if (!string.IsNullOrEmpty(this.CustomSchema))
				{
					text4 = this.GetCustomSchemaXmlAsString();
				}
				if (SPUtility.StsCompareStrings(this.OnQuickLaunch, "TRUE") || !string.IsNullOrEmpty(this.QuickLaunchUrl))
				{
					quickLaunchOptions = SPListTemplate.QuickLaunchOptions.On;
				}
				SPListCollection.CreateFlags createFlags = (bCreateFromSTP ? SPListCollection.CreateFlags.FromSTP : SPListCollection.CreateFlags.None);
				string text5 = (bUserFeature ? this.Title : this.TitleResourceToken);
				string text6 = (bUserFeature ? this.Description : this.DescriptionResourceToken);
				int num = 100;
				if (!string.IsNullOrEmpty(this.TemplateType))
				{
					num = int.Parse(this.TemplateType, NumberFormatInfo.InvariantInfo);
				}
				Guid guid = web.Lists.CreateList(text5, text6, this.Url, text, num, text3, text2, text4, base.FeatureDefinition, quickLaunchOptions, createFlags);
				if (guid != Guid.Empty)
				{
					splist = web.Lists[guid];
				}
				else
				{
					splist = null;
				}
			}
			else
			{
				ULS.SendTraceTag(36776085U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip CreateList, Found list instance of either the same name or same Url, ListTitle '{0}' List Url '{1}' , element title '{2}', element Url '{3}'.", new object[] { splist.Title, splist.RootFolderUrl, this.Title, this.Url });
			}
			bool flag = false;
			if (this.VersioningEnabled != null && splist.EnableVersioning != this.VersioningEnabled.Value)
			{
				splist.EnableVersioning = this.VersioningEnabled.Value;
				flag = true;
			}
			if (this.Hidden != null && splist.Hidden != this.Hidden.Value)
			{
				splist.Hidden = this.Hidden.Value;
				flag = true;
			}
			if (flag)
			{
				splist.Update();
			}
			return splist;
		}

		// Token: 0x0600DA2E RID: 55854 RVA: 0x0055A308 File Offset: 0x00558508
		private string GetCustomSchemaXmlAsString()
		{
			SPFeatureDefinition featureDefinition = base.FeatureDefinition;
			string text = null;
			if (null != featureDefinition)
			{
				SPFeatureDefinitionContext spfeatureDefinitionContext = featureDefinition.SPFeatureDefinitionContext;
				using (XmlTextReader xmlTextReader = spfeatureDefinitionContext.LoadFileAsXmlTextReader(featureDefinition, this.CustomSchema))
				{
					if (xmlTextReader != null)
					{
						using (TextReader remainder = xmlTextReader.GetRemainder())
						{
							text = remainder.ReadToEnd();
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600DA2F RID: 55855 RVA: 0x0055A388 File Offset: 0x00558588
		internal void EnsureDataProvisioned(SPList list)
		{
			XmlNode xmlNode = base.XmlDefinition;
			string outerXml = base.XmlDefinition.OuterXml;
			if (!string.IsNullOrEmpty(outerXml) && SPUtility.PerformListIdFixup(list.ParentWeb.Site, list.ParentWeb, ref outerXml))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlNode = xmlDocument.DocumentElement;
			}
			XmlNode dataNode = this.GetDataNode(xmlNode);
			if (dataNode != null && list != null)
			{
				int num = 0;
				XmlNodeList xmlNodeList = dataNode.SelectNodes(SPElementDefinition.WssPrefix + "Row", base.NamespaceManager);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					SPListItem splistItem = list.AddItem();
					splistItem.ListItems.QueryInternal.DatesInUtc = true;
					XmlNode xmlNode3 = xmlNode2.SelectSingleNode(SPElementDefinition.WssPrefix + "Field[@Name='FSObjType']", base.NamespaceManager);
					if (xmlNode3 != null)
					{
						splistItem["FSObjType"] = xmlNode3.InnerText;
					}
					XmlNodeList xmlNodeList2 = xmlNode2.SelectNodes(SPElementDefinition.WssPrefix + "Field", base.NamespaceManager);
					foreach (object obj2 in xmlNodeList2)
					{
						XmlNode xmlNode4 = (XmlNode)obj2;
						XmlAttribute xmlAttribute = xmlNode4.Attributes["Name"];
						if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !xmlAttribute.Value.Equals("FSObjType", StringComparison.OrdinalIgnoreCase))
						{
							if (xmlAttribute.Value.Equals("ID", StringComparison.OrdinalIgnoreCase))
							{
								int num2 = Convert.ToInt32(xmlNode4.InnerText, CultureInfo.InvariantCulture);
								if (num2 > num)
								{
									num = num2;
								}
								splistItem.SetIDForMigration(num2);
							}
							else if (xmlAttribute.Value.Equals("FileDirRef", StringComparison.OrdinalIgnoreCase))
							{
								if (!string.IsNullOrEmpty(xmlNode4.InnerText))
								{
									string text = this.Url + '/' + xmlNode4.InnerText;
									splistItem.SetParentFolderForNewListItem(text);
								}
							}
							else if (xmlNode4.InnerText == "<ows:TodayISO/>")
							{
								SPRegionalSettings regionalSettings = list.ParentWeb.RegionalSettings;
								splistItem[xmlAttribute.Value] = regionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
							}
							else if (xmlAttribute.Value.Equals("SortType", StringComparison.Ordinal))
							{
								if ((SPFileSystemObjectType)Enum.Parse(typeof(SPFileSystemObjectType), xmlNode4.InnerText) == SPFileSystemObjectType.File)
								{
									splistItem.SortType = SPFileSystemObjectType.File;
								}
							}
							else
							{
								string text2 = xmlNode4.InnerText;
								SPField field = splistItem.Fields.GetField(xmlAttribute.Value, false);
								if (field != null)
								{
									if (!string.IsNullOrEmpty(text2))
									{
										if (SPFieldType.URL == field.Type)
										{
											SPWeb parentWeb = list.ParentWeb;
											if (parentWeb != null)
											{
												text2 = SPUtility.UrlFromPrefixedUrlCore(text2, parentWeb.Url, parentWeb.Site.Url);
											}
										}
										RelatedItemsField relatedItemsField = field as RelatedItemsField;
										if (relatedItemsField != null)
										{
											text2 = relatedItemsField.GetFieldValueForImport(text2);
										}
									}
									splistItem[xmlAttribute.Value] = text2;
								}
								else
								{
									ULS.SendTraceTag(2097485U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to set field value to item in list '{0}' in site '{1}': Field '{2}' does not exist on list.", new object[]
									{
										list.Title,
										list.ParentWeb.Url,
										xmlAttribute.Value
									});
								}
							}
						}
					}
					Exception ex = null;
					try
					{
						splistItem.Update();
						if (!string.IsNullOrEmpty(this.HyperlinkBaseUrl))
						{
							SPLinkCollection forwardLinks = splistItem.ForwardLinks;
							SPLink[] array = new SPLink[forwardLinks.Count];
							forwardLinks.CopyTo(array, 0);
							foreach (SPLink splink in array)
							{
								Uri uri;
								if (splink.ServerRelativeUrl == null)
								{
									uri = new Uri(splink.Url, UriKind.Absolute);
								}
								else
								{
									uri = new Uri(splink.ServerRelativeUrl, UriKind.Relative);
								}
								Uri uri2 = SPUtility.RebaseWebUrl(uri, list.ParentWeb, this.HyperlinkBaseUrl);
								if (!uri.OriginalString.Equals(uri2.OriginalString, StringComparison.OrdinalIgnoreCase))
								{
									splistItem.ReplaceLink(uri.OriginalString, uri2.OriginalString);
								}
							}
						}
					}
					catch (SPException ex2)
					{
						ex = ex2;
					}
					catch (UriFormatException ex3)
					{
						ex = ex3;
					}
					if (ex != null)
					{
						ULS.SendExceptionTag(943221808U, ULSCat.msoulscat_WSS_General, ex, "Failed to add data to list '{0}' in site '{1}'.", new object[]
						{
							list.Title,
							list.ParentWeb.Url
						});
					}
				}
				if (num > 0)
				{
					SPWeb parentWeb2 = list.ParentWeb;
					if (parentWeb2 != null)
					{
						num++;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetNextId(new Guid?(list.ParentWeb.Site.ID), new Guid?(list.ParentWeb.ID), new Guid?(list.ID), new int?(num)))
						{
							parentWeb2.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
					}
				}
			}
		}

		// Token: 0x04008A1C RID: 35356
		internal const string c_tagDataSource = "DataSource";
	}
}
