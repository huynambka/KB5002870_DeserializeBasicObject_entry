using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016B5 RID: 5813
	[ClientCallableType(Name = "ListTemplateCollection", ServerTypeId = "23748d10-16a1-4946-a38b-98fdec0e0ec8", CollectionIndexerMethodClientName = "GetByName", CollectionChildItemType = typeof(SPListTemplate), SampleUrl = "{apiroot}/web/ListTemplates")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPListTemplateCollection : SPBaseCollection
	{
		// Token: 0x0600EC85 RID: 60549 RVA: 0x005C8A7F File Offset: 0x005C6C7F
		internal SPListTemplateCollection()
		{
		}

		// Token: 0x0600EC86 RID: 60550 RVA: 0x005C8A87 File Offset: 0x005C6C87
		internal SPListTemplateCollection(SPWeb web)
		{
			this.m_Web = web;
			this.InitTemplates();
		}

		// Token: 0x0600EC87 RID: 60551 RVA: 0x005C8A9C File Offset: 0x005C6C9C
		internal SPListTemplateCollection(SPListItemCollection customTemplates, SPWeb web)
		{
			this.m_Web = customTemplates.List.Lists.Web;
			this.m_Templates = new ArrayList();
			uint language = web.Language;
			int webTemplateId = web.WebTemplateId;
			SPListTemplateCollection listTemplates = web.ListTemplates;
			HybridDictionary hybridDictionary = new HybridDictionary(listTemplates.Count);
			foreach (object obj in listTemplates)
			{
				SPListTemplate splistTemplate = (SPListTemplate)obj;
				string text = Convert.ToString((int)splistTemplate.Type, CultureInfo.InvariantCulture);
				try
				{
					if (!hybridDictionary.Contains(text))
					{
						int num = 0;
						if (splistTemplate.UseRootFolderForNavigation)
						{
							num |= 16;
						}
						if (splistTemplate.OnQuickLaunch)
						{
							num |= 8;
						}
						if (splistTemplate.AllowsFolderCreation)
						{
							num |= 4;
						}
						if (splistTemplate.Hidden)
						{
							num |= 2;
						}
						if (splistTemplate.Unique)
						{
							num |= 1;
						}
						string text2 = splistTemplate.ImageUrl + "|" + num.ToString(CultureInfo.InvariantCulture);
						hybridDictionary.Add(text, text2);
					}
				}
				catch
				{
				}
			}
			foreach (object obj2 in customTemplates)
			{
				SPListItem splistItem = (SPListItem)obj2;
				try
				{
					Guid empty = Guid.Empty;
					if (language == 0U || language == Convert.ToUInt32(splistItem.GetValue("Language")))
					{
						int num2 = Convert.ToInt32(splistItem.GetValue("TemplateID"));
						bool flag = false;
						int num3 = 2;
						object value = splistItem.GetValue("MajorVersion");
						if (value != null)
						{
							try
							{
								num3 = Convert.ToInt32(value);
							}
							catch (InvalidCastException)
							{
							}
						}
						if (num3 >= 3)
						{
							string text3 = splistItem.GetValue("FeatureID") as string;
							if (string.IsNullOrEmpty(text3))
							{
								flag = webTemplateId == num2;
							}
							else
							{
								empty = new Guid(text3);
								flag = web.Features[empty] != null || web.Site.Features[empty] != null;
							}
						}
						if (flag)
						{
							object value2 = splistItem.GetValue("TemplateType");
							string text4 = Convert.ToString(value2, CultureInfo.InvariantCulture);
							string text5 = Convert.ToString(hybridDictionary[text4], CultureInfo.InvariantCulture);
							string[] array = text5.Split(new char[] { '|' });
							string text6 = array[0];
							int num4 = int.Parse(array[1], CultureInfo.InvariantCulture);
							bool flag2 = (num4 & 16) == 16;
							bool flag3 = (num4 & 8) == 8;
							bool flag4 = (num4 & 4) == 4;
							bool flag5 = (num4 & 2) == 2;
							bool flag6 = (num4 & 1) == 1;
							Convert.ToInt32(value2);
							SPBaseType spbaseType = (SPBaseType)Convert.ToInt32(splistItem.GetValue("BaseType"));
							SPListTemplateType splistTemplateType = (SPListTemplateType)Convert.ToInt32(value2);
							SPListCategoryType splistCategoryType = SPListTemplateCollection.defaultCategoryType(splistTemplateType, spbaseType);
							SPListTemplate splistTemplate2 = new SPListTemplate(this.m_Web, (string)splistItem.GetValue("TemplateTitle"), splistItem.File.Name, (string)splistItem.GetValue("TemplateDescription"), spbaseType, empty, splistTemplateType, text6, flag5, flag6, flag3, flag2, flag4, null, null, true, null, null, splistCategoryType, null);
							this.m_Templates.Add(splistTemplate2);
						}
						this.m_iCount = this.m_Templates.Count;
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x17004866 RID: 18534
		// (get) Token: 0x0600EC88 RID: 60552 RVA: 0x005C8E7C File Offset: 0x005C707C
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17004867 RID: 18535
		// (get) Token: 0x0600EC89 RID: 60553 RVA: 0x005C8E7F File Offset: 0x005C707F
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17004868 RID: 18536
		// (get) Token: 0x0600EC8A RID: 60554 RVA: 0x005C8E87 File Offset: 0x005C7087
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_iCount;
			}
		}

		// Token: 0x17004869 RID: 18537
		// (get) Token: 0x0600EC8B RID: 60555 RVA: 0x005C8E90 File Offset: 0x005C7090
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer(8192))
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600EC8C RID: 60556 RVA: 0x005C8EF8 File Offset: 0x005C70F8
		internal void GetSchemaXml(XmlTextWriter xml)
		{
			if (this.m_arrListTempSchema == null)
			{
				return;
			}
			xml.WriteStartElement("ListTemplates");
			for (int i = 0; i < this.Count; i++)
			{
				xml.WriteRaw((string)this.m_arrListTempSchema[17, i]);
			}
			xml.WriteEndElement();
		}

		// Token: 0x0600EC8D RID: 60557 RVA: 0x005C8F4C File Offset: 0x005C714C
		private void InitTemplates()
		{
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			this.m_Web.Request.GetListTemplates(this.m_Web.Url, sp2DSafeArrayWriter);
			this.m_arrListTempSchema = sp2DSafeArrayWriter.DataArray;
			this.m_iCount = sp2DSafeArrayWriter.RowCount;
		}

		// Token: 0x0600EC8E RID: 60558 RVA: 0x005C8F93 File Offset: 0x005C7193
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600EC8F RID: 60559 RVA: 0x005C8F9C File Offset: 0x005C719C
		internal override void Undirty()
		{
		}

		// Token: 0x0600EC90 RID: 60560 RVA: 0x005C8FA0 File Offset: 0x005C71A0
		internal SPListTemplate FindServerTemplate(Guid featureId, int templateType)
		{
			SPListTemplate splistTemplate = null;
			if (this.m_arrListTempSchema != null)
			{
				for (int i = 0; i < this.Count; i++)
				{
					SPListTemplate splistTemplate2 = this.GetSPListTemplate(i);
					if (splistTemplate2 != null && splistTemplate2.FeatureId == featureId && splistTemplate2.Type == (SPListTemplateType)templateType)
					{
						splistTemplate = splistTemplate2;
						return splistTemplate;
					}
				}
				return splistTemplate;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600EC91 RID: 60561 RVA: 0x005C8FF8 File Offset: 0x005C71F8
		private SPListTemplate GetSPListTemplate(int iIndex)
		{
			if (iIndex < 0 || iIndex >= this.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			string text = (string)this.m_arrListTempSchema[2, iIndex];
			string text2 = (string)this.m_arrListTempSchema[1, iIndex];
			string text3 = (string)this.m_arrListTempSchema[0, iIndex];
			string text4 = (string)this.m_arrListTempSchema[6, iIndex];
			SPBaseType spbaseType = (SPBaseType)((text4 != null) ? Convert.ToInt32(text4) : (-1));
			string text5 = (string)this.m_arrListTempSchema[4, iIndex];
			Guid guid = ((!string.IsNullOrEmpty(text5)) ? new Guid(text5) : Guid.Empty);
			string text6 = (string)this.m_arrListTempSchema[5, iIndex];
			SPListTemplateType splistTemplateType = (SPListTemplateType)((text6 != null) ? Convert.ToInt32(text6) : (-1));
			string text7 = (string)this.m_arrListTempSchema[3, iIndex];
			string text8 = (string)this.m_arrListTempSchema[7, iIndex];
			bool flag = text8 == "TRUE";
			string text9 = (string)this.m_arrListTempSchema[8, iIndex];
			bool flag2 = text9 == "TRUE";
			string text10 = (string)this.m_arrListTempSchema[9, iIndex];
			bool flag3 = text10 == "TRUE";
			string text11 = (string)this.m_arrListTempSchema[10, iIndex];
			bool flag4 = text11 == "TRUE";
			string text12 = (string)this.m_arrListTempSchema[11, iIndex];
			bool flag5 = text12 != "FALSE";
			string text13 = (string)this.m_arrListTempSchema[12, iIndex];
			string text14 = (string)this.m_arrListTempSchema[13, iIndex];
			string text15 = (string)this.m_arrListTempSchema[17, iIndex];
			string text16 = (string)this.m_arrListTempSchema[15, iIndex];
			string text17 = (string)this.m_arrListTempSchema[14, iIndex];
			SPListCategoryType splistCategoryType = SPListTemplateCollection.categoryTypeFromCategoryName(text17, splistTemplateType, spbaseType);
			string text18 = (string)this.m_arrListTempSchema[16, iIndex];
			return new SPListTemplate(this.m_Web, text, text2, text3, spbaseType, guid, splistTemplateType, text7, flag, flag2, flag3, flag4, flag5, text15, text16, false, text13, text14, splistCategoryType, text18);
		}

		// Token: 0x1700486A RID: 18538
		public SPListTemplate this[int iIndex]
		{
			get
			{
				if (this.m_arrListTempSchema == null)
				{
					return (SPListTemplate)this.m_Templates[iIndex];
				}
				return this.GetSPListTemplate(iIndex);
			}
		}

		// Token: 0x1700486B RID: 18539
		public SPListTemplate this[[ClientCallableParameter(Name = "name")] string strName]
		{
			[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					string text = null;
					if (this.m_arrListTempSchema != null)
					{
						text = (string)this.m_arrListTempSchema[2, i];
					}
					else
					{
						if (this.m_Templates == null)
						{
							throw new ArgumentException();
						}
						SPListTemplate splistTemplate = (SPListTemplate)this.m_Templates[i];
						if (splistTemplate != null)
						{
							text = splistTemplate.Name;
						}
					}
					if (text == strName)
					{
						return this[i];
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x0600EC94 RID: 60564 RVA: 0x005C92E0 File Offset: 0x005C74E0
		private static SPListCategoryType categoryTypeFromCategoryName(string categoryName, SPListTemplateType templateType, SPBaseType baseType)
		{
			SPListCategoryType splistCategoryType;
			if (string.IsNullOrEmpty(categoryName))
			{
				splistCategoryType = SPListTemplateCollection.defaultCategoryType(templateType, baseType);
			}
			else if (categoryName.Equals("Libraries", StringComparison.OrdinalIgnoreCase))
			{
				splistCategoryType = SPListCategoryType.Libraries;
			}
			else if (categoryName.Equals("Communications", StringComparison.OrdinalIgnoreCase))
			{
				splistCategoryType = SPListCategoryType.Communications;
			}
			else if (categoryName.Equals("Tracking", StringComparison.OrdinalIgnoreCase))
			{
				splistCategoryType = SPListCategoryType.Tracking;
			}
			else
			{
				splistCategoryType = SPListCategoryType.CustomLists;
			}
			return splistCategoryType;
		}

		// Token: 0x0600EC95 RID: 60565 RVA: 0x005C9338 File Offset: 0x005C7538
		private static SPListCategoryType defaultCategoryType(SPListTemplateType templateType, SPBaseType baseType)
		{
			if (templateType <= SPListTemplateType.GanttTasks)
			{
				switch (templateType)
				{
				case SPListTemplateType.DocumentLibrary:
				case SPListTemplateType.PictureLibrary:
				case SPListTemplateType.XMLForm:
				case SPListTemplateType.WebPageLibrary:
					return SPListCategoryType.Libraries;
				case SPListTemplateType.Survey:
				case SPListTemplateType.Links:
				case SPListTemplateType.Events:
				case SPListTemplateType.Tasks:
				case SPListTemplateType.WorkflowProcess:
					break;
				case SPListTemplateType.Announcements:
				case SPListTemplateType.Contacts:
				case SPListTemplateType.DiscussionBoard:
					return SPListCategoryType.Communications;
				case SPListTemplateType.DataSources:
				case SPListTemplateType.WebTemplateCatalog:
				case SPListTemplateType.UserInformation:
				case SPListTemplateType.WebPartCatalog:
				case SPListTemplateType.ListTemplateCatalog:
				case SPListTemplateType.MasterPageCatalog:
				case SPListTemplateType.NoCodeWorkflows:
					goto IL_008F;
				default:
					if (templateType != SPListTemplateType.GanttTasks)
					{
						goto IL_008F;
					}
					break;
				}
			}
			else if (templateType != SPListTemplateType.TasksWithTimelineAndHierarchy && templateType != SPListTemplateType.Agenda && templateType != SPListTemplateType.IssueTracking)
			{
				goto IL_008F;
			}
			return SPListCategoryType.Tracking;
			IL_008F:
			return SPListTemplateCollection.defaultCategoryType(baseType);
		}

		// Token: 0x0600EC96 RID: 60566 RVA: 0x005C93DC File Offset: 0x005C75DC
		private static SPListCategoryType defaultCategoryType(SPBaseType baseType)
		{
			switch (baseType)
			{
			case SPBaseType.DocumentLibrary:
				return SPListCategoryType.Libraries;
			case SPBaseType.DiscussionBoard:
				return SPListCategoryType.Communications;
			case SPBaseType.Survey:
			case SPBaseType.Issue:
				return SPListCategoryType.Tracking;
			}
			return SPListCategoryType.CustomLists;
		}

		// Token: 0x04009497 RID: 38039
		private SPWeb m_Web;

		// Token: 0x04009498 RID: 38040
		private int m_iCount;

		// Token: 0x04009499 RID: 38041
		private object[,] m_arrListTempSchema;

		// Token: 0x0400949A RID: 38042
		private ArrayList m_Templates;
	}
}
