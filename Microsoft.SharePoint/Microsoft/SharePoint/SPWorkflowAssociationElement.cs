using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x0200174E RID: 5966
	internal class SPWorkflowAssociationElement : SPElementDefinition
	{
		// Token: 0x17004C4E RID: 19534
		// (get) Token: 0x0600F6EC RID: 63212 RVA: 0x0060626D File Offset: 0x0060446D
		public static string RootTag
		{
			get
			{
				return "WorkflowAssociation";
			}
		}

		// Token: 0x17004C4F RID: 19535
		// (get) Token: 0x0600F6ED RID: 63213 RVA: 0x00606274 File Offset: 0x00604474
		public string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17004C50 RID: 19536
		// (get) Token: 0x0600F6EE RID: 63214 RVA: 0x00606281 File Offset: 0x00604481
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17004C51 RID: 19537
		// (get) Token: 0x0600F6EF RID: 63215 RVA: 0x0060628E File Offset: 0x0060448E
		public bool RootWebOnly
		{
			get
			{
				return base.GetRootAttrIsTrue("RootWebOnly");
			}
		}

		// Token: 0x17004C52 RID: 19538
		// (get) Token: 0x0600F6F0 RID: 63216 RVA: 0x0060629B File Offset: 0x0060449B
		public Guid BaseTemplateId
		{
			get
			{
				return new Guid(base.GetRootAttrVal("BaseTemplateId"));
			}
		}

		// Token: 0x17004C53 RID: 19539
		// (get) Token: 0x0600F6F1 RID: 63217 RVA: 0x006062B0 File Offset: 0x006044B0
		public SPWorkflowAssociationCollectionType ParentContentType
		{
			get
			{
				if (!string.IsNullOrEmpty(base.GetRootAttrVal("ParentContentType")))
				{
					try
					{
						return (SPWorkflowAssociationCollectionType)Enum.Parse(typeof(SPWorkflowAssociationCollectionType), base.GetRootAttrVal("ParentContentType"));
					}
					catch (ArgumentNullException)
					{
					}
					catch (ArgumentException)
					{
					}
					return SPWorkflowAssociationCollectionType.None;
				}
				return SPWorkflowAssociationCollectionType.None;
			}
		}

		// Token: 0x17004C54 RID: 19540
		// (get) Token: 0x0600F6F2 RID: 63218 RVA: 0x00606318 File Offset: 0x00604518
		public string ParentList
		{
			get
			{
				return base.GetRootAttrVal("ParentList");
			}
		}

		// Token: 0x17004C55 RID: 19541
		// (get) Token: 0x0600F6F3 RID: 63219 RVA: 0x00606325 File Offset: 0x00604525
		public bool ParentWeb
		{
			get
			{
				return base.GetRootAttrIsTrue("ParentWeb");
			}
		}

		// Token: 0x17004C56 RID: 19542
		// (get) Token: 0x0600F6F4 RID: 63220 RVA: 0x00606337 File Offset: 0x00604537
		public string TaskList
		{
			get
			{
				return base.GetRootAttrVal("TaskList");
			}
		}

		// Token: 0x17004C57 RID: 19543
		// (get) Token: 0x0600F6F5 RID: 63221 RVA: 0x00606344 File Offset: 0x00604544
		public string TaskListTitle
		{
			get
			{
				return base.GetRootAttrVal("TaskListTitle");
			}
		}

		// Token: 0x17004C58 RID: 19544
		// (get) Token: 0x0600F6F6 RID: 63222 RVA: 0x00606351 File Offset: 0x00604551
		public string HistoryList
		{
			get
			{
				return base.GetRootAttrVal("HistoryList");
			}
		}

		// Token: 0x17004C59 RID: 19545
		// (get) Token: 0x0600F6F7 RID: 63223 RVA: 0x0060635E File Offset: 0x0060455E
		public string HistoryListTitle
		{
			get
			{
				return base.GetRootAttrVal("HistoryListTitle");
			}
		}

		// Token: 0x17004C5A RID: 19546
		// (get) Token: 0x0600F6F8 RID: 63224 RVA: 0x0060636B File Offset: 0x0060456B
		public bool StatusColumnShown
		{
			get
			{
				return base.GetRootAttrIsTrue("StatusColumnShown");
			}
		}

		// Token: 0x17004C5B RID: 19547
		// (get) Token: 0x0600F6F9 RID: 63225 RVA: 0x0060637D File Offset: 0x0060457D
		public string InternalNameStatusField
		{
			get
			{
				return base.GetRootAttrVal("InternalNameStatusField");
			}
		}

		// Token: 0x17004C5C RID: 19548
		// (get) Token: 0x0600F6FA RID: 63226 RVA: 0x0060638A File Offset: 0x0060458A
		public string RequireManagePermission
		{
			get
			{
				return base.GetRootAttrVal("RequireManagePermission");
			}
		}

		// Token: 0x17004C5D RID: 19549
		// (get) Token: 0x0600F6FB RID: 63227 RVA: 0x00606397 File Offset: 0x00604597
		public int Configuration
		{
			get
			{
				return int.Parse(base.GetRootAttrVal("Configuration"), CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17004C5E RID: 19550
		// (get) Token: 0x0600F6FC RID: 63228 RVA: 0x006063AE File Offset: 0x006045AE
		public string AssociationData
		{
			get
			{
				return base.GetRootAttrVal("AssociationData");
			}
		}

		// Token: 0x17004C5F RID: 19551
		// (get) Token: 0x0600F6FD RID: 63229 RVA: 0x006063BB File Offset: 0x006045BB
		public string CategoryName
		{
			get
			{
				return base.GetRootAttrVal("CategoryName");
			}
		}

		// Token: 0x17004C60 RID: 19552
		// (get) Token: 0x0600F6FE RID: 63230 RVA: 0x006063C8 File Offset: 0x006045C8
		public string ContentTypeId
		{
			get
			{
				return base.GetRootAttrVal("ContentTypeId");
			}
		}

		// Token: 0x17004C61 RID: 19553
		// (get) Token: 0x0600F6FF RID: 63231 RVA: 0x006063D5 File Offset: 0x006045D5
		public string ContentTypeName
		{
			get
			{
				return base.GetRootAttrVal("ContentTypeName");
			}
		}

		// Token: 0x0600F700 RID: 63232 RVA: 0x006063E4 File Offset: 0x006045E4
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			Verify.ArgumentNotNullTag(1717908535U, ULSCat.msoulscat_WSS_General, web, "web");
			if (this.RootWebOnly && !web.IsRootWeb)
			{
				ULS.SendTraceTag(1718513716U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowAssociation {0} in Feature '{1}' was not activated because current web is not the root web.", new object[]
				{
					this.Name,
					base.FeatureDefinition.Id.ToString("B")
				});
				return;
			}
			SPWorkflowTemplate spworkflowTemplate = web.WorkflowTemplates.GetTemplateByBaseID(this.BaseTemplateId);
			if (spworkflowTemplate == null)
			{
				spworkflowTemplate = this.GetPrivateTemplateByBaseID(web);
				if (spworkflowTemplate == null)
				{
					ULS.SendTraceTag(963993954U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "baseTemplate in activating WorkflowAssociationElement is null. It is not declarative workflow neither code based associate it to list");
					return;
				}
			}
			SPList splist = web.GetList(this.GetRelativeListUrl(web, this.TaskList));
			SPList splist2 = web.GetList(this.GetRelativeListUrl(web, this.HistoryList));
			SPList list = web.GetList(this.GetRelativeListUrl(web, this.ParentList));
			string text = string.Empty;
			if (splist == null)
			{
				splist = SPWorkflowAssociation.EnsureTaskList(web, this.Name, this.TaskListTitle, Guid.Empty, true);
			}
			if (splist != null)
			{
				this.FixNamespacePrefixes(splist);
			}
			if (splist2 == null)
			{
				splist2 = SPWorkflowAssociation.EnsureHistoryList(web, this.Name, this.HistoryListTitle, Guid.Empty, true);
			}
			SPWorkflowAssociation spworkflowAssociation;
			switch (this.ParentContentType)
			{
			case SPWorkflowAssociationCollectionType.List:
				spworkflowAssociation = SPWorkflowAssociation.CreateListAssociation(spworkflowTemplate, this.Name, splist, splist2, true);
				if (spworkflowAssociation == null)
				{
					text = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_List", new object[0]), new object[] { this.BaseTemplateId.ToString() });
					ULS.SendTraceTag(963993956U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
					throw new InvalidOperationException(text);
				}
				this.ApplyProperties(spworkflowAssociation);
				list.WorkflowAssociations.Add(spworkflowAssociation);
				return;
			case SPWorkflowAssociationCollectionType.ContentType:
				if (list == null)
				{
					if (this.GetAssociationName(web.ContentTypes[this.ContentTypeName].WorkflowAssociations))
					{
						return;
					}
					spworkflowAssociation = SPWorkflowAssociation.CreateWebContentTypeAssociation(spworkflowTemplate, this.Name, splist, splist2, true);
					if (spworkflowAssociation == null)
					{
						text = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_List", new object[0]), new object[] { this.BaseTemplateId.ToString() });
						ULS.SendTraceTag(1718777136U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						return;
					}
					this.ApplyProperties(spworkflowAssociation);
					web.ContentTypes[this.ContentTypeName].WorkflowAssociations.Add(spworkflowAssociation);
					return;
				}
				else
				{
					if (splist2 == null || this.GetAssociationName(list.ContentTypes[this.ContentTypeName].WorkflowAssociations))
					{
						return;
					}
					spworkflowAssociation = SPWorkflowAssociation.CreateListContentTypeAssociation(spworkflowTemplate, this.Name, splist, splist2, true);
					try
					{
						if (this.ContentTypeName != null && list.ContentTypes[this.ContentTypeName] != null)
						{
							this.ApplyProperties(spworkflowAssociation);
							list.ContentTypes[this.ContentTypeName].WorkflowAssociations.Add(spworkflowAssociation);
						}
						return;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(1718580536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex.ToString());
						return;
					}
				}
				break;
			case SPWorkflowAssociationCollectionType.Web:
				break;
			default:
				text = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_InvalidContentType", new object[0]), new object[] { this.ParentContentType.ToString() });
				ULS.SendTraceTag(963993957U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				throw new InvalidOperationException(text);
			}
			spworkflowAssociation = SPWorkflowAssociation.CreateWebAssociation(spworkflowTemplate, this.Name, splist, splist2, true);
			if (spworkflowAssociation != null)
			{
				this.ApplyProperties(spworkflowAssociation);
				web.WorkflowAssociations.Add(spworkflowAssociation);
				return;
			}
		}

		// Token: 0x0600F701 RID: 63233 RVA: 0x006067C0 File Offset: 0x006049C0
		private SPWorkflowTemplate GetPrivateTemplateByBaseID(SPWeb web)
		{
			SPWorkflowTemplate spworkflowTemplate = null;
			SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.NoCodeWorkflows);
			foreach (object obj in listsOfTemplate)
			{
				SPList splist = (SPList)obj;
				SPListItemCollection items = splist.GetItems(new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name=\"BaseAssociationGuid\"/><Value Type=\"Text\">{" + this.BaseTemplateId + "}</Value></Eq></Where>",
					MeetingInstanceId = -1,
					ViewAttributes = "Scope=\"Recursive\"",
					RowLimit = 1U
				});
				if (items.Count > 0)
				{
					string url = items[0].Url;
					if (string.IsNullOrEmpty(url))
					{
						string text = string.Format(web.Locale, SPResource.GetString("ImportWorkflowAssociation_EmptyConfigUrl", new object[0]), new object[] { this.BaseTemplateId.ToString() });
						ULS.SendTraceTag(963993958U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						throw new InvalidOperationException(text);
					}
					if (items[0][SPBuiltInFieldId.NoCodeVisibility] != null && ((string)items[0][SPBuiltInFieldId.NoCodeVisibility]).Contains("Public"))
					{
						return null;
					}
					if (!SPWorkflowNoCodeSupport.CreateAndAddWorkflowTemplate(web, null, url, out spworkflowTemplate))
					{
						return null;
					}
					break;
				}
			}
			return spworkflowTemplate;
		}

		// Token: 0x0600F702 RID: 63234 RVA: 0x0060694C File Offset: 0x00604B4C
		private SPWorkflowTemplate GetTemplateByBaseID(Guid baseTemplateId, SPWorkflowTemplateCollection m_templates)
		{
			HybridDictionary hybridDictionary = new HybridDictionary();
			foreach (object obj in m_templates)
			{
				SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
				if (hybridDictionary.Contains(spworkflowTemplate.TemplateIdSet.BaseId))
				{
					hybridDictionary.Remove(spworkflowTemplate.TemplateIdSet.BaseId);
				}
				hybridDictionary.Add(spworkflowTemplate.TemplateIdSet.BaseId, spworkflowTemplate);
			}
			return (SPWorkflowTemplate)hybridDictionary[baseTemplateId];
		}

		// Token: 0x0600F703 RID: 63235 RVA: 0x006069F8 File Offset: 0x00604BF8
		private string GetRelativeListUrl(SPWeb web, string webrelativeListUrl)
		{
			if (web.ServerRelativeUrl == "/")
			{
				return web.ServerRelativeUrl + webrelativeListUrl;
			}
			return web.ServerRelativeUrl + "/" + webrelativeListUrl;
		}

		// Token: 0x0600F704 RID: 63236 RVA: 0x00606A2C File Offset: 0x00604C2C
		private void ApplyProperties(SPWorkflowAssociation workAssoc)
		{
			workAssoc.ConfigurationForWSP = this.Configuration;
			workAssoc.StatusColumnShown = this.StatusColumnShown;
			workAssoc.InternalNameStatusField = this.InternalNameStatusField;
			workAssoc.AssociationData = this.AssociationData;
			try
			{
				workAssoc.PermissionsManual = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), this.RequireManagePermission);
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			workAssoc.Update();
		}

		// Token: 0x0600F705 RID: 63237 RVA: 0x00606AB4 File Offset: 0x00604CB4
		private bool GetAssociationName(SPWorkflowAssociationCollection workflowAssociationCollection)
		{
			foreach (object obj in workflowAssociationCollection)
			{
				SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
				if (spworkflowAssociation.Name == this.Name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600F706 RID: 63238 RVA: 0x00606B1C File Offset: 0x00604D1C
		private void FixNamespacePrefixes(SPList list)
		{
			if (list == null)
			{
				return;
			}
			foreach (object obj in list.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				if (spcontentType.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
				{
					string text = spcontentType.XmlDocuments["http://schemas.microsoft.com/sharepoint/v4/workflow/formdata"];
					if (!string.IsNullOrEmpty(text))
					{
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
						xmlNamespaceManager.AddNamespace("wfd", "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata");
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/wfd:WorkflowFormData", xmlNamespaceManager);
						if (xmlNode != null && xmlNode.SelectSingleNode("wfd:myFields", xmlNamespaceManager) != null)
						{
							using (StringReader stringReader = new StringReader(text))
							{
								using (XmlTextReader xmlTextReader2 = new XmlTextReader(stringReader))
								{
									xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
									using (StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture))
									{
										XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
										try
										{
											while (xmlTextReader2.Read())
											{
												if (xmlTextReader2.Depth != 0)
												{
													XmlNodeType nodeType = xmlTextReader2.NodeType;
													switch (nodeType)
													{
													case XmlNodeType.Element:
													{
														string text2 = string.Empty;
														if (xmlTextReader2.Depth <= 2)
														{
															text2 = "dfs:";
														}
														else if (xmlTextReader2.Depth <= 4)
														{
															text2 = "d:";
														}
														xmlTextWriter.WriteStartElement(text2 + xmlTextReader2.Name);
														xmlTextWriter.WriteAttributes(xmlTextReader2, false);
														if (xmlTextReader2.IsEmptyElement)
														{
															xmlTextWriter.WriteEndElement();
														}
														break;
													}
													case XmlNodeType.Attribute:
														break;
													case XmlNodeType.Text:
														xmlTextWriter.WriteRaw(xmlTextReader2.Value);
														break;
													default:
														if (nodeType == XmlNodeType.EndElement)
														{
															xmlTextWriter.WriteEndElement();
														}
														break;
													}
												}
											}
										}
										finally
										{
											xmlTextWriter.Flush();
											xmlTextWriter.Close();
										}
										spcontentType.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v4/workflow/formdata");
										xmlNode.InnerXml = stringWriter.ToString();
										spcontentType.XmlDocuments.Add(xmlDocument);
										spcontentType.Update();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04009971 RID: 39281
		internal const string m_tagWorkflowAssociation = "WorkflowAssociation";

		// Token: 0x04009972 RID: 39282
		internal const string m_attrName = "Name";

		// Token: 0x04009973 RID: 39283
		internal const string m_attrDescription = "Description";

		// Token: 0x04009974 RID: 39284
		internal const string m_attrBaseTemplateId = "BaseTemplateId";

		// Token: 0x04009975 RID: 39285
		internal const string m_attrParentContentType = "ParentContentType";

		// Token: 0x04009976 RID: 39286
		internal const string m_attrParentList = "ParentList";

		// Token: 0x04009977 RID: 39287
		internal const string m_attrParentWeb = "ParentWeb";

		// Token: 0x04009978 RID: 39288
		internal const string m_attrTaskList = "TaskList";

		// Token: 0x04009979 RID: 39289
		internal const string m_attrTaskListTitle = "TaskListTitle";

		// Token: 0x0400997A RID: 39290
		internal const string m_attrHistoryList = "HistoryList";

		// Token: 0x0400997B RID: 39291
		internal const string m_attrHistoryListTitle = "HistoryListTitle";

		// Token: 0x0400997C RID: 39292
		internal const string m_attrRequireManagePermission = "RequireManagePermission";

		// Token: 0x0400997D RID: 39293
		internal const string m_attrConfiguration = "Configuration";

		// Token: 0x0400997E RID: 39294
		internal const string m_attrAssociationData = "AssociationData";

		// Token: 0x0400997F RID: 39295
		internal const string m_attrCategoryName = "CategoryName";

		// Token: 0x04009980 RID: 39296
		internal const string s_attrContentTypeId = "ContentTypeId";

		// Token: 0x04009981 RID: 39297
		internal const string s_attrContentTypeName = "ContentTypeName";

		// Token: 0x04009982 RID: 39298
		internal const string s_attrStatusColumnShown = "StatusColumnShown";

		// Token: 0x04009983 RID: 39299
		internal const string s_attrInternalNameStatusField = "InternalNameStatusField";

		// Token: 0x04009984 RID: 39300
		internal const string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";
	}
}
