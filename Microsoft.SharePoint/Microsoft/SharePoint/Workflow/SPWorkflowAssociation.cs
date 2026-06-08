using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002512 RID: 9490
	[SubsetCallableType]
	[ClientCallableType(Name = "WorkflowAssociation", ServerTypeId = "{5b590642-3966-4f67-b937-c1db8528a1d3}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflowAssociation : SPAutoSerializingObject, IComparer
	{
		// Token: 0x06017437 RID: 95287 RVA: 0x008E3870 File Offset: 0x008E1A70
		public static SPWorkflowAssociation CreateListAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
		}

		// Token: 0x06017438 RID: 95288 RVA: 0x008E387B File Offset: 0x008E1A7B
		internal static SPWorkflowAssociation CreateListAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
		}

		// Token: 0x06017439 RID: 95289 RVA: 0x008E3888 File Offset: 0x008E1A88
		public static SPWorkflowAssociation CreateListContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
		}

		// Token: 0x0601743A RID: 95290 RVA: 0x008E3893 File Offset: 0x008E1A93
		internal static SPWorkflowAssociation CreateListContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
		}

		// Token: 0x0601743B RID: 95291 RVA: 0x008E38A0 File Offset: 0x008E1AA0
		[Obsolete("Use CreateWebContentTypeAssociation() instead")]
		public static SPWorkflowAssociation CreateSiteContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, string strTaskList, string strHistoryList)
		{
			return SPWorkflowAssociation.CreateWebContentTypeAssociation(baseTemplate, name, strTaskList, strHistoryList);
		}

		// Token: 0x0601743C RID: 95292 RVA: 0x008E38AB File Offset: 0x008E1AAB
		public static SPWorkflowAssociation CreateWebContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, string taskListName, string historyListName)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskListName, historyListName);
		}

		// Token: 0x0601743D RID: 95293 RVA: 0x008E38B6 File Offset: 0x008E1AB6
		internal static SPWorkflowAssociation CreateWebContentTypeAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
		}

		// Token: 0x0601743E RID: 95294 RVA: 0x008E38C3 File Offset: 0x008E1AC3
		public static SPWorkflowAssociation CreateWebAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList);
		}

		// Token: 0x0601743F RID: 95295 RVA: 0x008E38CE File Offset: 0x008E1ACE
		internal static SPWorkflowAssociation CreateWebAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressCheckForPrivateBaseTemplate)
		{
			return new SPWorkflowAssociation(baseTemplate, name, taskList, historyList, suppressCheckForPrivateBaseTemplate);
		}

		// Token: 0x06017440 RID: 95296 RVA: 0x008E38DC File Offset: 0x008E1ADC
		internal SPWorkflowAssociation()
		{
			this.m_bDataInitialized = true;
			for (int i = 0; i < 23; i++)
			{
				this.m_createdProp[i] = true;
			}
		}

		// Token: 0x06017441 RID: 95297 RVA: 0x008E3930 File Offset: 0x008E1B30
		internal SPWorkflowAssociation(SPWorkflowAssociationCollection templates, object[,] arrData, uint index)
		{
			if (arrData == null)
			{
				throw new ArgumentNullException();
			}
			if (index < 0U || (ulong)index >= (ulong)((long)arrData.GetLength(1)))
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_arrData = arrData;
			this.m_index = index;
			this.m_templates = templates;
			this.m_bDataInitialized = true;
		}

		// Token: 0x06017442 RID: 95298 RVA: 0x008E39A0 File Offset: 0x008E1BA0
		internal SPWorkflowAssociation(SPWorkflowAssociationCollection templates, Guid associationId)
		{
			if (templates == null || associationId == Guid.Empty)
			{
				throw new ArgumentNullException();
			}
			this.m_templates = templates;
			this.m_associationIdToFetch = associationId;
		}

		// Token: 0x06017443 RID: 95299 RVA: 0x008E39FC File Offset: 0x008E1BFC
		internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList)
		{
			if (name == null || baseTemplate == null || baseTemplate.IsPrivateTemplate)
			{
				throw new ArgumentNullException();
			}
			if (!baseTemplate.NoTaskList && taskList == null)
			{
				throw new ArgumentNullException();
			}
			if (!baseTemplate.NoHistoryList && historyList == null)
			{
				throw new ArgumentNullException();
			}
			this.InitCommon(baseTemplate, name);
			this.SetTaskList(taskList);
			this.SetHistoryList(historyList);
		}

		// Token: 0x06017444 RID: 95300 RVA: 0x008E3A80 File Offset: 0x008E1C80
		internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, SPList taskList, SPList historyList, bool suppressIsPrivateTemplateCheck)
		{
			if (name == null || baseTemplate == null)
			{
				throw new ArgumentNullException();
			}
			if (!suppressIsPrivateTemplateCheck && baseTemplate.IsPrivateTemplate)
			{
				throw new ArgumentNullException();
			}
			if (!baseTemplate.NoTaskList && taskList == null)
			{
				throw new ArgumentNullException();
			}
			if (!baseTemplate.NoHistoryList && historyList == null)
			{
				throw new ArgumentNullException();
			}
			this.InitCommon(baseTemplate, name);
			this.SetTaskList(taskList);
			this.SetHistoryList(historyList);
		}

		// Token: 0x06017445 RID: 95301 RVA: 0x008E3B10 File Offset: 0x008E1D10
		internal SPWorkflowAssociation(SPWorkflowTemplate baseTemplate, string name, string strTaskList, string strHistoryList)
		{
			if (baseTemplate == null || baseTemplate.IsPrivateTemplate)
			{
				throw new ArgumentNullException();
			}
			this.InitCommon(baseTemplate, name);
			this.TaskListTitle = strTaskList;
			this.HistoryListTitle = strHistoryList;
		}

		// Token: 0x06017446 RID: 95302 RVA: 0x008E3B6D File Offset: 0x008E1D6D
		internal SPWorkflowAssociation(SPWeb web, Guid baseTemplateId)
		{
			this.m_bDataInitialized = true;
		}

		// Token: 0x06017447 RID: 95303 RVA: 0x008E3BA0 File Offset: 0x008E1DA0
		private void InitCommon(SPWorkflowTemplate baseTemplate, string name)
		{
			this.m_initiedFromBaseTemplate = baseTemplate;
			this.m_bDataInitialized = true;
			for (int i = 0; i < 23; i++)
			{
				this.m_createdProp[i] = true;
			}
			this.Description = baseTemplate.Description;
			this.m_id = Guid.NewGuid();
			this.m_parentId = this.m_id;
			this.m_baseId = baseTemplate.BaseId;
			this.AssociationData = baseTemplate.AssociationData;
			this.InitConfigurationFromTemplate(baseTemplate);
			if (this.IsDeclarative)
			{
				string text = (string)baseTemplate.GetProperty("DeclarativeConfiguration");
				this.m_strName = this.MergeName(name, text);
				return;
			}
			this.m_strName = this.MergeName(name, null);
		}

		// Token: 0x06017448 RID: 95304 RVA: 0x008E3C49 File Offset: 0x008E1E49
		internal static SPList EnsureTaskList(SPWeb web, string workflowName, string createTaskListTitle, Guid createTaskListGuid, bool forceListCreation)
		{
			return SPWorkflowAssociation.EnsureUtilityList(web, workflowName, createTaskListTitle, createTaskListGuid, SPListTemplateType.Tasks, forceListCreation, "ImportWrkflTaskListNamePattern", "WorkflowTaskListDescription");
		}

		// Token: 0x06017449 RID: 95305 RVA: 0x008E3C64 File Offset: 0x008E1E64
		internal static SPList EnsureHistoryList(SPWeb web, string workflowName, string createHistoryListTitle, Guid createHistoryListGuid, bool forceListCreation)
		{
			SPList splist = SPWorkflowAssociation.EnsureUtilityList(web, workflowName, createHistoryListTitle, createHistoryListGuid, SPListTemplateType.WorkflowHistory, forceListCreation, "ImportWrkflHistoryListNamePattern", "WorkflowHistoryListDescription");
			if (splist != null && !splist.Hidden)
			{
				splist.Hidden = true;
				splist.Update();
			}
			return splist;
		}

		// Token: 0x0601744A RID: 95306 RVA: 0x008E3CA8 File Offset: 0x008E1EA8
		internal static SPList EnsureUtilityList(SPWeb web, string workflowName, string listTitle, Guid Id, SPListTemplateType templateType, bool forceListCreation, string alternateNameRes, string descriptionRes)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			SPList splist = null;
			bool flag = string.IsNullOrEmpty(listTitle);
			bool flag2 = flag;
			try
			{
				if (!flag)
				{
					try
					{
						splist = web.Lists[listTitle];
						if (splist.BaseTemplate != templateType)
						{
							flag2 = true;
							splist = null;
						}
					}
					catch
					{
					}
				}
				if (splist == null && Id != Guid.Empty)
				{
					splist = web.Lists[Id];
					if (splist.BaseTemplate != templateType)
					{
						splist = null;
					}
				}
			}
			catch
			{
			}
			if (splist == null && forceListCreation)
			{
				if (flag2)
				{
					for (int i = 1; i < 100; i++)
					{
						listTitle = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(alternateNameRes, new object[0]), new object[] { i.ToString(CultureInfo.InvariantCulture) });
						try
						{
							splist = web.Lists[listTitle];
							if (splist.BaseTemplate == templateType)
							{
								break;
							}
							splist = null;
						}
						catch
						{
							break;
						}
					}
				}
				if (splist == null)
				{
					try
					{
						string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(descriptionRes, new object[0]), new object[] { workflowName });
						splist = web.Lists[web.Lists.Add(listTitle, text, templateType)];
					}
					catch
					{
						web.Lists.SetListsStateAsDirty();
						splist = web.Lists.GetListByName(listTitle, false);
						if (splist.BaseTemplate != templateType)
						{
							splist = null;
						}
					}
				}
			}
			return splist;
		}

		// Token: 0x0601744B RID: 95307 RVA: 0x008E3E34 File Offset: 0x008E2034
		internal void InitConfigurationFromTemplate(SPWorkflowTemplate baseTemplate)
		{
			SPWorkflowTemplateIdSet templateIdSet = baseTemplate.TemplateIdSet;
			bool flag = templateIdSet.CodeBesideAssm != null && templateIdSet.CodeBesideAssm.StartsWith("<Xoml") && templateIdSet.CodeBesideAssm.EndsWith(".dll>");
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.Declarative, flag);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart, baseTemplate.AllowManual);
			this.ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)256, baseTemplate.AllowMultipleWorkflows);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.HasStatusColumn, baseTemplate.StatusColumn);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.CompressInstanceData, baseTemplate.CompressInstanceData);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart, baseTemplate.AllowAsyncManualStart);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd, false);
			this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange, false);
			this.m_autoCleanupDays = baseTemplate.AutoCleanupDays;
			try
			{
				this.m_bpermManual = baseTemplate.PermissionsManual;
			}
			catch
			{
				this.m_bpermManual = SPBasePermissions.EditListItems;
			}
			if (baseTemplate.ParentCollection != null)
			{
				this.m_createdProp[7] = true;
				this.m_webId = baseTemplate.ParentCollection.ParentWeb.ID;
				this.m_createdProp[6] = true;
				this.m_siteId = baseTemplate.ParentCollection.ParentWeb.Site.ID;
			}
		}

		// Token: 0x17006F29 RID: 28457
		public object this[string property]
		{
			get
			{
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					return baseTemplate[property];
				}
				return null;
			}
			set
			{
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0601744E RID: 95310 RVA: 0x008E3F88 File Offset: 0x008E2188
		public void SetTaskList(SPList list)
		{
			if (this.BaseTemplate.NoTaskList)
			{
				return;
			}
			if (list == null)
			{
				throw new ArgumentNullException();
			}
			if (list.BaseTemplate != SPListTemplateType.Tasks)
			{
				throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow", new object[0]));
			}
			this.EnsureListInThisWeb(list);
			if (this.HistoryListId != Guid.Empty)
			{
				try
				{
					SPList splist = list.ParentWeb.Lists[this.HistoryListId];
				}
				catch
				{
					throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
				}
			}
			if (this.TaskListId != list.ID)
			{
				this.SetTaskListId(list.ID);
				this.TaskListTitle = list.Title;
			}
		}

		// Token: 0x0601744F RID: 95311 RVA: 0x008E4050 File Offset: 0x008E2250
		public void SetHistoryList(SPList list)
		{
			if (this.BaseTemplate.NoHistoryList)
			{
				return;
			}
			if (list == null)
			{
				throw new ArgumentNullException();
			}
			if (list.BaseTemplate != SPListTemplateType.WorkflowHistory)
			{
				throw new ArgumentException(SPResource.GetString("NonHistoryListForWorkflow", new object[0]));
			}
			this.EnsureListInThisWeb(list);
			if (this.TaskListId != Guid.Empty)
			{
				try
				{
					SPList splist = list.ParentWeb.Lists[this.TaskListId];
				}
				catch
				{
					throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
				}
			}
			if (this.HistoryListId != list.ID)
			{
				this.SetHistoryListId(list.ID);
				this.HistoryListTitle = list.Title;
			}
		}

		// Token: 0x06017450 RID: 95312 RVA: 0x008E411C File Offset: 0x008E231C
		private void EnsureListInThisWeb(SPList list)
		{
			if (this.m_templates == null)
			{
				return;
			}
			if (list.ParentWeb.ID != this.m_templates.ParentWeb.ID)
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb", new object[0]));
			}
		}

		// Token: 0x06017451 RID: 95313 RVA: 0x008E416A File Offset: 0x008E236A
		internal void ModifyConfiguration(SPWorkflowAssociationCollection.Configuration configurationFlags, bool bSetTrue)
		{
			if (bSetTrue)
			{
				this.Configuration |= configurationFlags;
				return;
			}
			this.Configuration &= ~configurationFlags;
		}

		// Token: 0x06017452 RID: 95314 RVA: 0x008E418D File Offset: 0x008E238D
		internal bool CheckConfiguration(SPWorkflowAssociationCollection.Configuration check)
		{
			return (this.Configuration & check) != SPWorkflowAssociationCollection.Configuration.None;
		}

		// Token: 0x17006F2A RID: 28458
		// (get) Token: 0x06017453 RID: 95315 RVA: 0x008E419D File Offset: 0x008E239D
		// (set) Token: 0x06017454 RID: 95316 RVA: 0x008E41AC File Offset: 0x008E23AC
		internal int ConfigurationForWSP
		{
			get
			{
				return (int)(this.Configuration & (SPWorkflowAssociationCollection.Configuration)(~(SPWorkflowAssociationCollection.Configuration)SPWorkflowAssociationCollection.WSPConfigurationIgnoreMask));
			}
			set
			{
				this.ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)value, true);
			}
		}

		// Token: 0x06017455 RID: 95317 RVA: 0x008E41B6 File Offset: 0x008E23B6
		internal void SetUpdated(SPWorkflowAssociationCollection.Schema schemaIndex)
		{
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
			this.m_createdProp[(int)schemaIndex] = true;
			this.m_updatedProp[(int)schemaIndex] = true;
		}

		// Token: 0x06017456 RID: 95318 RVA: 0x008E41D8 File Offset: 0x008E23D8
		internal void SetAllUpdatedFlags()
		{
			for (int i = 0; i < 23; i++)
			{
				this.m_updatedProp[i] = true;
			}
		}

		// Token: 0x17006F2B RID: 28459
		// (get) Token: 0x06017457 RID: 95319 RVA: 0x008E41FB File Offset: 0x008E23FB
		// (set) Token: 0x06017458 RID: 95320 RVA: 0x008E4204 File Offset: 0x008E2404
		internal SPWorkflowAssociationCollection ParentCollection
		{
			get
			{
				return this.m_templates;
			}
			set
			{
				this.m_templates = value;
				this.m_siteId = this.ParentSite.ID;
				this.m_webId = this.ParentWeb.ID;
				SPListWorkflowAssociationCollection splistWorkflowAssociationCollection = value as SPListWorkflowAssociationCollection;
				SPWebWorkflowAssociationCollection spwebWorkflowAssociationCollection = value as SPWebWorkflowAssociationCollection;
				SPContentTypeWorkflowAssociationCollection spcontentTypeWorkflowAssociationCollection = value as SPContentTypeWorkflowAssociationCollection;
				if (spcontentTypeWorkflowAssociationCollection != null)
				{
					this.m_listId = Guid.Empty;
					this.m_contentTypeId = spcontentTypeWorkflowAssociationCollection.ParentContentType.Id;
				}
				else if (splistWorkflowAssociationCollection != null)
				{
					this.m_listId = splistWorkflowAssociationCollection.ParentList.ID;
					this.m_contentTypeId = SPContentTypeId.Root;
				}
				else
				{
					if (spwebWorkflowAssociationCollection == null)
					{
						throw new ArgumentNullException();
					}
					this.m_listId = Guid.Empty;
					this.m_contentTypeId = SPContentTypeId.Root;
				}
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.ListId);
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.ContentTypeId);
			}
		}

		// Token: 0x17006F2C RID: 28460
		// (get) Token: 0x06017459 RID: 95321 RVA: 0x008E42C1 File Offset: 0x008E24C1
		public SPSite ParentSite
		{
			get
			{
				return this.m_templates.ParentSite;
			}
		}

		// Token: 0x17006F2D RID: 28461
		// (get) Token: 0x0601745A RID: 95322 RVA: 0x008E42CE File Offset: 0x008E24CE
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_templates.ParentWeb;
			}
		}

		// Token: 0x17006F2E RID: 28462
		// (get) Token: 0x0601745B RID: 95323 RVA: 0x008E42DB File Offset: 0x008E24DB
		public SPList ParentList
		{
			get
			{
				return this.m_templates.ParentList;
			}
		}

		// Token: 0x17006F2F RID: 28463
		// (get) Token: 0x0601745C RID: 95324 RVA: 0x008E42E8 File Offset: 0x008E24E8
		public SPContentType ParentContentType
		{
			get
			{
				SPContentTypeWorkflowAssociationCollection spcontentTypeWorkflowAssociationCollection = this.m_templates as SPContentTypeWorkflowAssociationCollection;
				if (spcontentTypeWorkflowAssociationCollection != null)
				{
					return spcontentTypeWorkflowAssociationCollection.ParentContentType;
				}
				return null;
			}
		}

		// Token: 0x17006F30 RID: 28464
		// (get) Token: 0x0601745D RID: 95325 RVA: 0x008E430C File Offset: 0x008E250C
		public SPWorkflowTemplate BaseTemplate
		{
			get
			{
				SPWorkflowTemplate spworkflowTemplate = null;
				if (this.m_initiedFromBaseTemplate != null)
				{
					return this.m_initiedFromBaseTemplate;
				}
				if (this.IsDeclarative)
				{
					string text;
					string text2;
					this.SplitName(out text, out text2);
					spworkflowTemplate = SPWorkflowManager.GetNoCodeTemplate(text2);
					if (spworkflowTemplate != null)
					{
						return spworkflowTemplate;
					}
					spworkflowTemplate = this.ParentWeb.WorkflowTemplates[this.BaseId];
					if (spworkflowTemplate != null && (string)spworkflowTemplate["DeclarativeConfiguration"] != text2)
					{
						string text3 = (string)spworkflowTemplate["Visibility"];
						SPWeb spweb = this.ParentWeb;
						if (!string.IsNullOrEmpty(text3) && SPUtility.StsCompareStrings("RootPublic", text3))
						{
							spweb = this.ParentWeb.Site.RootWeb;
						}
						SPWorkflowTemplate spworkflowTemplate2 = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(spweb, spworkflowTemplate.Name, text2);
						if (spworkflowTemplate2 != null)
						{
							spworkflowTemplate = spworkflowTemplate2;
						}
					}
					if (spworkflowTemplate == null)
					{
						spworkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(this.ParentWeb, text, text2);
					}
					if (spworkflowTemplate == null)
					{
						try
						{
							spworkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(this.ParentWeb.Site.RootWeb, text, text2);
							if (spworkflowTemplate != null)
							{
								string text4 = (string)spworkflowTemplate["Visibility"];
								if (string.IsNullOrEmpty(text4) || (!SPUtility.StsCompareStrings("DraftRootPublic", text4) && !SPUtility.StsCompareStrings("RootPublic", text4)))
								{
									spworkflowTemplate = null;
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(3496152U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error checking for globally reusable workflow template: {0}", new object[] { ex });
						}
					}
					if (spworkflowTemplate != null)
					{
						SPWorkflowManager.AddNoCodeTemplate(text2, spworkflowTemplate);
					}
				}
				else
				{
					spworkflowTemplate = this.ParentWeb.WorkflowTemplates[this.BaseId];
					if (spworkflowTemplate == null)
					{
						CultureInfo cultureInfo = new CultureInfo((int)this.ParentWeb.Language);
						int num = 15;
						if (this.ParentWeb != null && this.ParentWeb.Site != null)
						{
							num = this.ParentWeb.Site.CompatibilityLevel;
						}
						spworkflowTemplate = SPWorkflowManager.DeployedWorkflowTemplateFromId(this.BaseId, cultureInfo, num);
					}
				}
				return spworkflowTemplate;
			}
		}

		// Token: 0x17006F31 RID: 28465
		// (get) Token: 0x0601745E RID: 95326 RVA: 0x008E44F0 File Offset: 0x008E26F0
		internal SPWorkflowTemplateIdSet TemplateIdSet
		{
			get
			{
				if (!this.m_createdTemplateIdSet)
				{
					SPWorkflowTemplate baseTemplate = this.BaseTemplate;
					if (baseTemplate != null)
					{
						this.m_createdTemplateIdSet = true;
						this.m_templateIdSet = baseTemplate.TemplateIdSet.Factory(this.Id);
					}
				}
				return this.m_templateIdSet;
			}
		}

		// Token: 0x17006F32 RID: 28466
		// (get) Token: 0x0601745F RID: 95327 RVA: 0x008E4534 File Offset: 0x008E2734
		[ClientCallable]
		public string InstantiationUrl
		{
			get
			{
				string text = null;
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					text = baseTemplate.InstantiationUrl;
				}
				return text;
			}
		}

		// Token: 0x17006F33 RID: 28467
		// (get) Token: 0x06017460 RID: 95328 RVA: 0x008E4558 File Offset: 0x008E2758
		public string ModificationUrl
		{
			get
			{
				string text = null;
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					text = baseTemplate.ModificationUrl;
				}
				return text;
			}
		}

		// Token: 0x17006F34 RID: 28468
		// (get) Token: 0x06017461 RID: 95329 RVA: 0x008E4579 File Offset: 0x008E2779
		public string StatusUrl
		{
			get
			{
				if (this.BaseTemplate != null)
				{
					return this.BaseTemplate.StatusUrl;
				}
				return null;
			}
		}

		// Token: 0x17006F35 RID: 28469
		// (get) Token: 0x06017462 RID: 95330 RVA: 0x008E4590 File Offset: 0x008E2790
		public SPContentTypeId TaskListContentTypeId
		{
			get
			{
				SPContentTypeId spcontentTypeId = SPBuiltInContentTypeId.WorkflowTask;
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					spcontentTypeId = baseTemplate.TaskListContentTypeId;
				}
				return spcontentTypeId;
			}
		}

		// Token: 0x17006F36 RID: 28470
		// (get) Token: 0x06017463 RID: 95331 RVA: 0x008E45B8 File Offset: 0x008E27B8
		internal SPContentTypeId[] TaskListContentTypeIds
		{
			get
			{
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				SPContentTypeId[] array;
				if (baseTemplate != null)
				{
					array = baseTemplate.TaskListContentTypeIds;
				}
				else
				{
					array = new SPContentTypeId[] { this.TaskListContentTypeId };
				}
				return array;
			}
		}

		// Token: 0x17006F37 RID: 28471
		// (get) Token: 0x06017464 RID: 95332 RVA: 0x008E45F6 File Offset: 0x008E27F6
		// (set) Token: 0x06017465 RID: 95333 RVA: 0x008E461C File Offset: 0x008E281C
		[ClientCallable]
		public string AssociationData
		{
			get
			{
				if (!this.m_createdProp[21])
				{
					this.m_associationData = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.AssociationParams);
				}
				return this.m_associationData;
			}
			set
			{
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.AssociationParams);
				this.m_associationData = value;
			}
		}

		// Token: 0x17006F38 RID: 28472
		// (get) Token: 0x06017466 RID: 95334 RVA: 0x008E462D File Offset: 0x008E282D
		// (set) Token: 0x06017467 RID: 95335 RVA: 0x008E4653 File Offset: 0x008E2853
		internal SPWorkflowAssociationCollection.Configuration Configuration
		{
			get
			{
				if (!this.m_createdProp[22])
				{
					this.m_configuration = (SPWorkflowAssociationCollection.Configuration)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.Configuration);
				}
				return this.m_configuration;
			}
			set
			{
				if (this.m_configuration != value)
				{
					this.SetUpdated(SPWorkflowAssociationCollection.Schema.Configuration);
					this.m_configuration = value;
				}
			}
		}

		// Token: 0x17006F39 RID: 28473
		// (get) Token: 0x06017468 RID: 95336 RVA: 0x008E466D File Offset: 0x008E286D
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetWorkflowAssociationCanonicalId(this);
			}
		}

		// Token: 0x17006F3A RID: 28474
		// (get) Token: 0x06017469 RID: 95337 RVA: 0x008E4675 File Offset: 0x008E2875
		[ClientCallable]
		public Guid Id
		{
			get
			{
				if (!this.m_bDataInitialized && this.m_associationIdToFetch != Guid.Empty)
				{
					return this.m_associationIdToFetch;
				}
				if (!this.m_createdProp[0])
				{
					this.m_id = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.Id);
				}
				return this.m_id;
			}
		}

		// Token: 0x17006F3B RID: 28475
		// (get) Token: 0x0601746A RID: 95338 RVA: 0x008E46B5 File Offset: 0x008E28B5
		[ClientCallable]
		public Guid BaseId
		{
			get
			{
				if (!this.m_createdProp[1])
				{
					this.m_baseId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.BaseId);
				}
				return this.m_baseId;
			}
		}

		// Token: 0x17006F3C RID: 28476
		// (get) Token: 0x0601746B RID: 95339 RVA: 0x008E46D4 File Offset: 0x008E28D4
		public Guid ParentAssociationId
		{
			get
			{
				if (!this.m_createdProp[2])
				{
					this.m_parentId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.ParentId);
				}
				return this.m_parentId;
			}
		}

		// Token: 0x17006F3D RID: 28477
		// (get) Token: 0x0601746C RID: 95340 RVA: 0x008E46F3 File Offset: 0x008E28F3
		public Guid SiteId
		{
			get
			{
				if (!this.m_createdProp[6])
				{
					this.m_siteId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.SiteId);
				}
				return this.m_siteId;
			}
		}

		// Token: 0x17006F3E RID: 28478
		// (get) Token: 0x0601746D RID: 95341 RVA: 0x008E4712 File Offset: 0x008E2912
		[ClientCallable]
		public Guid WebId
		{
			get
			{
				if (!this.m_createdProp[7])
				{
					this.m_webId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.WebId);
				}
				return this.m_webId;
			}
		}

		// Token: 0x17006F3F RID: 28479
		// (get) Token: 0x0601746E RID: 95342 RVA: 0x008E4731 File Offset: 0x008E2931
		[ClientCallable]
		internal Guid ListId
		{
			get
			{
				if (!this.m_createdProp[8])
				{
					this.m_listId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.ListId);
				}
				return this.m_listId;
			}
		}

		// Token: 0x17006F40 RID: 28480
		// (get) Token: 0x0601746F RID: 95343 RVA: 0x008E4750 File Offset: 0x008E2950
		internal SPContentTypeId ContentTypeId
		{
			get
			{
				if (!this.m_createdProp[9])
				{
					byte[] array = (byte[])this.retrieveSchema(SPWorkflowAssociationCollection.Schema.ContentTypeId);
					if (array != null)
					{
						this.m_contentTypeId = new SPContentTypeId(array);
					}
				}
				return this.m_contentTypeId;
			}
		}

		// Token: 0x17006F41 RID: 28481
		// (get) Token: 0x06017471 RID: 95345 RVA: 0x008E479C File Offset: 0x008E299C
		// (set) Token: 0x06017470 RID: 95344 RVA: 0x008E478B File Offset: 0x008E298B
		public bool ContentTypePushDown
		{
			get
			{
				return !this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SkipContentTypePushDown);
			}
			set
			{
				this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.SkipContentTypePushDown, !value);
			}
		}

		// Token: 0x17006F42 RID: 28482
		// (get) Token: 0x06017472 RID: 95346 RVA: 0x008E47AC File Offset: 0x008E29AC
		[ClientCallable]
		public string InternalName
		{
			get
			{
				if (!this.m_createdProp[3])
				{
					this.m_strName = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.Name);
				}
				return this.m_strName;
			}
		}

		// Token: 0x06017473 RID: 95347 RVA: 0x008E47D0 File Offset: 0x008E29D0
		internal void SplitName(out string name, out string configName)
		{
			string internalName = this.InternalName;
			string text = null;
			name = null;
			configName = null;
			if (string.IsNullOrEmpty(internalName))
			{
				return;
			}
			if (!this.IsDeclarative || !SPWorkflowNoCodeSupport.DecodeAssociationName(internalName, out text, out configName))
			{
				text = this.InternalName;
			}
			name = text;
		}

		// Token: 0x06017474 RID: 95348 RVA: 0x008E4814 File Offset: 0x008E2A14
		internal string MergeName(string name, string configName)
		{
			string text = "";
			text = SPWorkflowTemplate.RectifyString(text + name);
			if (this.IsDeclarative && !string.IsNullOrEmpty(configName))
			{
				string text2 = SPWorkflowNoCodeSupport.CreateAssociationName(text, configName);
				if (text2.Length > 255)
				{
					text = text.Substring(0, text.Length - (text2.Length - 255));
					text2 = SPWorkflowNoCodeSupport.CreateAssociationName(text, configName);
				}
				text = text2;
			}
			return text;
		}

		// Token: 0x17006F43 RID: 28483
		// (get) Token: 0x06017475 RID: 95349 RVA: 0x008E4880 File Offset: 0x008E2A80
		// (set) Token: 0x06017476 RID: 95350 RVA: 0x008E4898 File Offset: 0x008E2A98
		[ClientCallable]
		public string Name
		{
			get
			{
				string text;
				string text2;
				this.SplitName(out text, out text2);
				return text;
			}
			set
			{
				string text;
				string text2;
				this.SplitName(out text, out text2);
				this.m_strName = this.MergeName(value, text2);
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.Name);
			}
		}

		// Token: 0x17006F44 RID: 28484
		// (get) Token: 0x06017477 RID: 95351 RVA: 0x008E48C4 File Offset: 0x008E2AC4
		// (set) Token: 0x06017478 RID: 95352 RVA: 0x008E48E8 File Offset: 0x008E2AE8
		[ClientCallable]
		public string Description
		{
			get
			{
				if (!this.m_createdProp[4])
				{
					this.m_strDescription = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.Description);
				}
				return this.m_strDescription;
			}
			set
			{
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.Description);
				this.m_strDescription = value;
			}
		}

		// Token: 0x17006F45 RID: 28485
		// (get) Token: 0x06017479 RID: 95353 RVA: 0x008E48F8 File Offset: 0x008E2AF8
		// (set) Token: 0x0601747A RID: 95354 RVA: 0x008E491C File Offset: 0x008E2B1C
		internal string InternalNameStatusField
		{
			get
			{
				if (!this.m_createdProp[5])
				{
					this.m_strStatusFieldName = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.StatusFieldName);
				}
				return this.m_strStatusFieldName;
			}
			set
			{
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.StatusFieldName);
				this.m_strStatusFieldName = value;
			}
		}

		// Token: 0x17006F46 RID: 28486
		// (get) Token: 0x0601747B RID: 95355 RVA: 0x008E492C File Offset: 0x008E2B2C
		public Guid TaskListId
		{
			get
			{
				if (!this.m_createdProp[11])
				{
					this.m_taskListId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.TaskListId);
				}
				return this.m_taskListId;
			}
		}

		// Token: 0x0601747C RID: 95356 RVA: 0x008E494D File Offset: 0x008E2B4D
		internal void SetTaskListId(Guid taskListId)
		{
			this.SetUpdated(SPWorkflowAssociationCollection.Schema.TaskListId);
			this.m_taskListId = taskListId;
		}

		// Token: 0x17006F47 RID: 28487
		// (get) Token: 0x0601747D RID: 95357 RVA: 0x008E495E File Offset: 0x008E2B5E
		public Guid HistoryListId
		{
			get
			{
				if (!this.m_createdProp[12])
				{
					this.m_historyListId = this.retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema.HistoryListId);
				}
				return this.m_historyListId;
			}
		}

		// Token: 0x0601747E RID: 95358 RVA: 0x008E497F File Offset: 0x008E2B7F
		internal void SetHistoryListId(Guid historyListId)
		{
			this.SetUpdated(SPWorkflowAssociationCollection.Schema.HistoryListId);
			this.m_historyListId = historyListId;
		}

		// Token: 0x17006F48 RID: 28488
		// (get) Token: 0x0601747F RID: 95359 RVA: 0x008E4990 File Offset: 0x008E2B90
		// (set) Token: 0x06017480 RID: 95360 RVA: 0x008E49B6 File Offset: 0x008E2BB6
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string TaskListTitle
		{
			get
			{
				if (!this.m_createdProp[13])
				{
					this.m_strTaskListTitle = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.TaskListTitle);
				}
				return this.m_strTaskListTitle;
			}
			set
			{
				value = SPWorkflowTemplate.RectifyString(value);
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.TaskListTitle);
				this.m_strTaskListTitle = value;
			}
		}

		// Token: 0x17006F49 RID: 28489
		// (get) Token: 0x06017481 RID: 95361 RVA: 0x008E49CF File Offset: 0x008E2BCF
		// (set) Token: 0x06017482 RID: 95362 RVA: 0x008E49F5 File Offset: 0x008E2BF5
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string HistoryListTitle
		{
			get
			{
				if (!this.m_createdProp[14])
				{
					this.m_strHistoryListTitle = (string)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.HistoryListTitle);
				}
				return this.m_strHistoryListTitle;
			}
			set
			{
				value = SPWorkflowTemplate.RectifyString(value);
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.HistoryListTitle);
				this.m_strHistoryListTitle = value;
			}
		}

		// Token: 0x17006F4A RID: 28490
		// (get) Token: 0x06017483 RID: 95363 RVA: 0x008E4A0E File Offset: 0x008E2C0E
		public int Author
		{
			get
			{
				if (!this.m_createdProp[15])
				{
					this.m_author = (int)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.Author);
				}
				return this.m_author;
			}
		}

		// Token: 0x06017484 RID: 95364 RVA: 0x008E4A34 File Offset: 0x008E2C34
		internal void InitAuthor(int author)
		{
			this.m_author = author;
		}

		// Token: 0x17006F4B RID: 28491
		// (get) Token: 0x06017485 RID: 95365 RVA: 0x008E4A3D File Offset: 0x008E2C3D
		internal int Version
		{
			get
			{
				if (!this.m_createdProp[19])
				{
					this.m_version = (int)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.Version);
				}
				return this.m_version;
			}
		}

		// Token: 0x17006F4C RID: 28492
		// (get) Token: 0x06017486 RID: 95366 RVA: 0x008E4A63 File Offset: 0x008E2C63
		// (set) Token: 0x06017487 RID: 95367 RVA: 0x008E4A6C File Offset: 0x008E2C6C
		[ClientCallable]
		public bool AllowManual
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart);
			}
			set
			{
				if (this.BaseTemplate.AllowManual)
				{
					this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowManualStart, value);
				}
			}
		}

		// Token: 0x17006F4D RID: 28493
		// (get) Token: 0x06017488 RID: 95368 RVA: 0x008E4A84 File Offset: 0x008E2C84
		// (set) Token: 0x06017489 RID: 95369 RVA: 0x008E4AD8 File Offset: 0x008E2CD8
		public SPBasePermissions PermissionsManual
		{
			get
			{
				if (!this.m_createdProp[18])
				{
					try
					{
						this.m_bpermManual = (SPBasePermissions)Convert.ToUInt64(this.retrieveSchema(SPWorkflowAssociationCollection.Schema.PermissionsManual), CultureInfo.InvariantCulture);
					}
					catch
					{
						this.m_bpermManual = SPBasePermissions.EditListItems;
					}
				}
				return this.m_bpermManual;
			}
			set
			{
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.PermissionsManual);
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					value = baseTemplate.PermissionsManual | value;
				}
				this.m_bpermManual = SPBasePermissions.ViewListItems | value;
			}
		}

		// Token: 0x17006F4E RID: 28494
		// (get) Token: 0x0601748A RID: 95370 RVA: 0x008E4B0B File Offset: 0x008E2D0B
		// (set) Token: 0x0601748B RID: 95371 RVA: 0x008E4B31 File Offset: 0x008E2D31
		public int AutoCleanupDays
		{
			get
			{
				if (!this.m_createdProp[20])
				{
					this.m_autoCleanupDays = (int)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.AutoCleanupDays);
				}
				return this.m_autoCleanupDays;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException();
				}
				this.SetUpdated(SPWorkflowAssociationCollection.Schema.AutoCleanupDays);
				this.m_autoCleanupDays = value;
			}
		}

		// Token: 0x17006F4F RID: 28495
		// (get) Token: 0x0601748C RID: 95372 RVA: 0x008E4B4C File Offset: 0x008E2D4C
		public int RunningInstances
		{
			get
			{
				if (!this.m_createdProp[10])
				{
					this.m_runningInstances = (int)this.retrieveSchema(SPWorkflowAssociationCollection.Schema.InstanceCount);
				}
				return this.m_runningInstances;
			}
		}

		// Token: 0x17006F50 RID: 28496
		// (get) Token: 0x0601748D RID: 95373 RVA: 0x008E4B72 File Offset: 0x008E2D72
		// (set) Token: 0x0601748E RID: 95374 RVA: 0x008E4B7B File Offset: 0x008E2D7B
		[ClientCallable]
		public bool AutoStartCreate
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd);
			}
			set
			{
				if (this.BaseTemplate.AutoStartCreate)
				{
					this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartAdd, value);
				}
			}
		}

		// Token: 0x17006F51 RID: 28497
		// (get) Token: 0x0601748F RID: 95375 RVA: 0x008E4B92 File Offset: 0x008E2D92
		// (set) Token: 0x06017490 RID: 95376 RVA: 0x008E4B9B File Offset: 0x008E2D9B
		[ClientCallable]
		public bool AutoStartChange
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange);
			}
			set
			{
				if (this.BaseTemplate.AutoStartChange)
				{
					this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AutoStartChange, value);
				}
			}
		}

		// Token: 0x17006F52 RID: 28498
		// (get) Token: 0x06017491 RID: 95377 RVA: 0x008E4BB2 File Offset: 0x008E2DB2
		// (set) Token: 0x06017492 RID: 95378 RVA: 0x008E4BBC File Offset: 0x008E2DBC
		public bool LockItem
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.LockItem);
			}
			set
			{
				this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.LockItem, value);
			}
		}

		// Token: 0x17006F53 RID: 28499
		// (get) Token: 0x06017493 RID: 95379 RVA: 0x008E4BC7 File Offset: 0x008E2DC7
		// (set) Token: 0x06017494 RID: 95380 RVA: 0x008E4BD4 File Offset: 0x008E2DD4
		public bool AllowAsyncManualStart
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart);
			}
			set
			{
				this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.AllowAsyncManualStart, value);
			}
		}

		// Token: 0x17006F54 RID: 28500
		// (get) Token: 0x06017495 RID: 95381 RVA: 0x008E4BE2 File Offset: 0x008E2DE2
		public bool StatusColumn
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.HasStatusColumn);
			}
		}

		// Token: 0x17006F55 RID: 28501
		// (get) Token: 0x06017496 RID: 95382 RVA: 0x008E4BEC File Offset: 0x008E2DEC
		// (set) Token: 0x06017497 RID: 95383 RVA: 0x008E4BF9 File Offset: 0x008E2DF9
		internal bool StatusColumnShown
		{
			get
			{
				return this.CheckConfiguration((SPWorkflowAssociationCollection.Configuration)2048);
			}
			set
			{
				this.ModifyConfiguration((SPWorkflowAssociationCollection.Configuration)2048, value);
			}
		}

		// Token: 0x17006F56 RID: 28502
		// (get) Token: 0x06017498 RID: 95384 RVA: 0x008E4C07 File Offset: 0x008E2E07
		public bool CompressInstanceData
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.CompressInstanceData);
			}
		}

		// Token: 0x17006F57 RID: 28503
		// (get) Token: 0x06017499 RID: 95385 RVA: 0x008E4C14 File Offset: 0x008E2E14
		public bool SiteOverQuota
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SiteOverQuota);
			}
		}

		// Token: 0x17006F58 RID: 28504
		// (get) Token: 0x0601749A RID: 95386 RVA: 0x008E4C21 File Offset: 0x008E2E21
		public bool SiteWriteLocked
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.SiteWriteLocked);
			}
		}

		// Token: 0x17006F59 RID: 28505
		// (get) Token: 0x0601749B RID: 95387 RVA: 0x008E4C2E File Offset: 0x008E2E2E
		[ClientCallable]
		public bool IsDeclarative
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.Declarative);
			}
		}

		// Token: 0x17006F5A RID: 28506
		// (get) Token: 0x0601749C RID: 95388 RVA: 0x008E4C38 File Offset: 0x008E2E38
		// (set) Token: 0x0601749D RID: 95389 RVA: 0x008E4C48 File Offset: 0x008E2E48
		[ClientCallable]
		public bool Enabled
		{
			get
			{
				return !this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.NoNewWorkflows | SPWorkflowAssociationCollection.Configuration.MarkedForDelete | SPWorkflowAssociationCollection.Configuration.GloballyDisabled);
			}
			[ClientCallableExceptionConstraint(FixedId = "0", Condition = "Value is TRUE and this association is based on a non-declarative workflow that has been deactivated.", ErrorType = typeof(InvalidOperationException))]
			set
			{
				if (value && this.ParentWeb.WorkflowTemplates[this.BaseId] == null && !this.IsDeclarative)
				{
					throw new InvalidOperationException(SPResource.GetString("EnableWorkflowInstancesDisabled", new object[] { this.Name }));
				}
				this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.NoNewWorkflows, !value);
			}
		}

		// Token: 0x17006F5B RID: 28507
		// (get) Token: 0x0601749E RID: 95390 RVA: 0x008E4CA8 File Offset: 0x008E2EA8
		public bool GloballyEnabled
		{
			get
			{
				return !this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.GloballyDisabled);
			}
		}

		// Token: 0x17006F5C RID: 28508
		// (get) Token: 0x0601749F RID: 95391 RVA: 0x008E4CB8 File Offset: 0x008E2EB8
		internal bool AllowMultipleWorkflows
		{
			get
			{
				return this.CheckConfiguration((SPWorkflowAssociationCollection.Configuration)256);
			}
		}

		// Token: 0x17006F5D RID: 28509
		// (get) Token: 0x060174A0 RID: 95392 RVA: 0x008E4CC5 File Offset: 0x008E2EC5
		// (set) Token: 0x060174A1 RID: 95393 RVA: 0x008E4CD2 File Offset: 0x008E2ED2
		public bool MarkedForDelete
		{
			get
			{
				return this.CheckConfiguration(SPWorkflowAssociationCollection.Configuration.MarkedForDelete);
			}
			set
			{
				this.ModifyConfiguration(SPWorkflowAssociationCollection.Configuration.MarkedForDelete, value);
			}
		}

		// Token: 0x17006F5E RID: 28510
		// (get) Token: 0x060174A2 RID: 95394 RVA: 0x008E4CE0 File Offset: 0x008E2EE0
		[ClientCallable]
		public DateTime Modified
		{
			get
			{
				if (!this.m_createdProp[17])
				{
					this.m_modified = this.retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema.Modified);
				}
				return DateTime.SpecifyKind(this.m_modified, DateTimeKind.Utc);
			}
		}

		// Token: 0x17006F5F RID: 28511
		// (get) Token: 0x060174A3 RID: 95395 RVA: 0x008E4D07 File Offset: 0x008E2F07
		[ClientCallable]
		public DateTime Created
		{
			get
			{
				if (!this.m_createdProp[16])
				{
					this.m_created = this.retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema.Created);
				}
				return DateTime.SpecifyKind(this.m_created, DateTimeKind.Utc);
			}
		}

		// Token: 0x060174A4 RID: 95396 RVA: 0x008E4D2E File Offset: 0x008E2F2E
		internal bool IsUpdated(SPWorkflowAssociationCollection.Schema schemaIndex)
		{
			return this.m_updatedProp[(int)schemaIndex];
		}

		// Token: 0x17006F60 RID: 28512
		// (get) Token: 0x060174A5 RID: 95397 RVA: 0x008E4D38 File Offset: 0x008E2F38
		internal Hashtable MetaData
		{
			get
			{
				SPWorkflowTemplate baseTemplate = this.BaseTemplate;
				if (baseTemplate != null)
				{
					return baseTemplate.MetaData;
				}
				return null;
			}
		}

		// Token: 0x17006F61 RID: 28513
		// (get) Token: 0x060174A6 RID: 95398 RVA: 0x008E4D57 File Offset: 0x008E2F57
		internal bool IsReadOnly
		{
			get
			{
				return this.ParentCollection is SPReadOnlyWorkflowAssociationCollection;
			}
		}

		// Token: 0x060174A7 RID: 95399 RVA: 0x008E4D68 File Offset: 0x008E2F68
		public string ExportToXml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
			{
				this.Save(xmlTextWriter);
				xmlTextWriter.Flush();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060174A8 RID: 95400 RVA: 0x008E4DBC File Offset: 0x008E2FBC
		public static SPWorkflowAssociation ImportFromXml(SPWeb rootWeb, string xml)
		{
			if (rootWeb == null)
			{
				throw new ArgumentNullException("rootWeb");
			}
			if (string.IsNullOrEmpty(xml))
			{
				throw new ArgumentOutOfRangeException("xml");
			}
			SPWorkflowAssociation spworkflowAssociation = new SPWorkflowAssociation();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				spworkflowAssociation.Load(xmlTextReader);
				SPWorkflowTemplate spworkflowTemplate = rootWeb.WorkflowTemplates[spworkflowAssociation.BaseId];
				if (spworkflowTemplate != null)
				{
					string name = spworkflowAssociation.Name;
					if (spworkflowAssociation.IsDeclarative)
					{
						string text = (string)spworkflowTemplate.GetProperty("DeclarativeConfiguration");
						spworkflowAssociation.m_strName = spworkflowAssociation.MergeName(name, text);
					}
					else
					{
						spworkflowAssociation.m_strName = spworkflowAssociation.MergeName(name, null);
					}
				}
			}
			return spworkflowAssociation;
		}

		// Token: 0x060174A9 RID: 95401 RVA: 0x008E4E7C File Offset: 0x008E307C
		[SaveXml]
		internal void Save(XmlTextWriter xwtr)
		{
			this.GetAllPersistedProperties();
			XmlDocument stateXml = base.GetStateXml();
			stateXml.WriteTo(xwtr);
		}

		// Token: 0x060174AA RID: 95402 RVA: 0x008E4EA0 File Offset: 0x008E30A0
		internal void ExportXml(XmlTextWriter xml, Guid listId)
		{
			this.GetAllPersistedProperties();
			XmlDocument stateXml = base.GetStateXml();
			xml.WriteStartElement("WorkflowAssociation");
			if (listId != Guid.Empty)
			{
				xml.WriteAttributeString("ListId", listId.ToString("B", CultureInfo.InvariantCulture).ToUpperInvariant());
			}
			stateXml.WriteTo(xml);
			xml.WriteEndElement();
		}

		// Token: 0x060174AB RID: 95403 RVA: 0x008E4F00 File Offset: 0x008E3100
		private void GetAllPersistedProperties()
		{
			Guid id = this.Id;
			Guid baseId = this.BaseId;
			Guid parentAssociationId = this.ParentAssociationId;
			Guid taskListId = this.TaskListId;
			Guid historyListId = this.HistoryListId;
			string taskListTitle = this.TaskListTitle;
			string historyListTitle = this.HistoryListTitle;
			string name = this.Name;
			string description = this.Description;
			DateTime created = this.Created;
			DateTime modified = this.Modified;
			string associationData = this.AssociationData;
			int author = this.Author;
			int autoCleanupDays = this.AutoCleanupDays;
			SPWorkflowAssociationCollection.Configuration configuration = this.Configuration;
			SPBasePermissions permissionsManual = this.PermissionsManual;
			string internalNameStatusField = this.InternalNameStatusField;
			SPContentTypeId contentTypeId = this.ContentTypeId;
			this.m_strContentTypeId = this.ContentTypeId.ToString();
		}

		// Token: 0x060174AC RID: 95404 RVA: 0x008E4FA8 File Offset: 0x008E31A8
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xrdr);
			base.SetStateXml(xmlDocument);
		}

		// Token: 0x17006F62 RID: 28514
		// (get) Token: 0x060174AD RID: 95405 RVA: 0x008E4FCC File Offset: 0x008E31CC
		public string SoapXml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("WorkflowTemplate");
				xmlTextWriter.WriteAttributeString("Name", this.Name);
				xmlTextWriter.WriteAttributeString("Description", this.Description);
				if (this.InstantiationUrl != null)
				{
					xmlTextWriter.WriteAttributeString("InstantiationUrl", this.InstantiationUrl);
				}
				xmlTextWriter.WriteStartElement("WorkflowTemplateIdSet");
				xmlTextWriter.WriteAttributeString("TemplateId", this.Id.ToString());
				xmlTextWriter.WriteAttributeString("BaseId", this.BaseId.ToString());
				xmlTextWriter.WriteEndElement();
				if (!string.IsNullOrEmpty(this.AssociationData))
				{
					xmlTextWriter.WriteStartElement("AssociationData");
					try
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(string));
						xmlSerializer.Serialize(xmlTextWriter, this.AssociationData);
					}
					catch
					{
					}
					finally
					{
						xmlTextWriter.WriteEndElement();
					}
				}
				Hashtable metaData = this.MetaData;
				xmlTextWriter.WriteStartElement("Metadata");
				foreach (object obj in metaData)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					if (!(text != "Instantiation_FormURI") || !(text != "Instantiation_FormURN") || !(text != "InitiationCategories") || !(text != "SigClientSettings") || !(text != "AssignmentStagesName"))
					{
						xmlTextWriter.WriteStartElement(text);
						try
						{
							if (text != "Instantiation_Data")
							{
								if (dictionaryEntry.Value == null)
								{
									throw new ArgumentNullException("m_htMetadata[key]");
								}
								XmlSerializer xmlSerializer2 = new XmlSerializer(dictionaryEntry.Value.GetType());
								xmlSerializer2.Serialize(xmlTextWriter, dictionaryEntry.Value);
							}
						}
						catch
						{
						}
						finally
						{
							xmlTextWriter.WriteEndElement();
						}
					}
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060174AE RID: 95406 RVA: 0x008E521C File Offset: 0x008E341C
		internal void Import(SPWeb web, SPList list, XmlNodeList xml, HybridDictionary guidMapper, HybridDictionary contentTypeIdMapper, int currentUserId)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			bool flag = guidMapper != null && guidMapper.Count > 0;
			SPContentTypeId spcontentTypeId = SPContentTypeId.Root;
			base.SetStateXml(xml);
			this.StatusColumnShown = false;
			if (contentTypeIdMapper != null && !string.IsNullOrEmpty(this.m_strContentTypeId))
			{
				this.m_contentTypeId = new SPContentTypeId(this.m_strContentTypeId);
				if (contentTypeIdMapper.Contains(this.m_strContentTypeId))
				{
					spcontentTypeId = this.m_contentTypeId;
					this.m_strContentTypeId = (string)contentTypeIdMapper[this.m_strContentTypeId];
					this.m_contentTypeId = new SPContentTypeId(this.m_strContentTypeId);
				}
			}
			if (flag)
			{
				bool flag2 = this.m_id != this.m_parentId;
				this.m_id = Guid.NewGuid();
				if (guidMapper.Contains(this.m_taskListId))
				{
					this.m_taskListId = (Guid)guidMapper[this.m_taskListId];
				}
				if (guidMapper.Contains(this.m_historyListId))
				{
					this.m_historyListId = (Guid)guidMapper[this.m_historyListId];
				}
				if (this.m_contentTypeId != spcontentTypeId)
				{
					if (list == null || !flag2)
					{
						this.m_parentId = this.m_id;
					}
					else
					{
						SPContentType spcontentType = list.ContentTypes[this.m_contentTypeId];
						SPContentType spcontentType2 = ((spcontentType == null) ? null : spcontentType.Parent);
						SPWorkflowAssociation spworkflowAssociation = ((spcontentType2 == null) ? null : spcontentType2.WorkflowAssociations.GetAssociationByName(this.m_strName, web.Locale));
						if (spworkflowAssociation != null && this.m_baseId == spworkflowAssociation.BaseId)
						{
							this.m_parentId = spworkflowAssociation.ParentAssociationId;
						}
						else
						{
							this.m_parentId = this.m_id;
						}
					}
				}
				this.m_author = currentUserId;
			}
		}

		// Token: 0x060174AF RID: 95407 RVA: 0x008E53DF File Offset: 0x008E35DF
		private DateTime retrieveSchemaDateTime(SPWorkflowAssociationCollection.Schema schemaIndex)
		{
			return SPUtility.CreateDateTimeFromSqlString((string)this.retrieveSchema(schemaIndex));
		}

		// Token: 0x060174B0 RID: 95408 RVA: 0x008E53F2 File Offset: 0x008E35F2
		private Guid retrieveSchemaGuid(SPWorkflowAssociationCollection.Schema schemaIndex)
		{
			return SPUtility.ObjectToGuid(this.retrieveSchema(schemaIndex));
		}

		// Token: 0x060174B1 RID: 95409 RVA: 0x008E5400 File Offset: 0x008E3600
		private object retrieveSchema(SPWorkflowAssociationCollection.Schema schemaIndex)
		{
			this.m_createdProp[(int)schemaIndex] = true;
			if (!this.m_bDataInitialized)
			{
				this.FetchData();
			}
			if (this.m_arrData == null)
			{
				throw new ArgumentNullException();
			}
			return this.m_arrData[(int)((UIntPtr)schemaIndex), (int)((UIntPtr)this.m_index)];
		}

		// Token: 0x060174B2 RID: 95410 RVA: 0x008E543C File Offset: 0x008E363C
		[ClientCallableMethod(ReturnThisObjectState = true)]
		[ClientCallableExceptionConstraint(FixedId = "0", Condition = "This association is on an external data list", ErrorType = typeof(NotSupportedException))]
		internal void Update()
		{
			if (this.m_templates == null)
			{
				return;
			}
			this.m_associationIdToFetch = this.Id;
			try
			{
				this.m_templates.Update(this);
			}
			finally
			{
				this.m_bDataInitialized = false;
			}
		}

		// Token: 0x060174B3 RID: 95411 RVA: 0x008E5484 File Offset: 0x008E3684
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete()
		{
			if (this.m_templates == null)
			{
				return;
			}
			this.m_templates.Remove(this.Id);
		}

		// Token: 0x060174B4 RID: 95412 RVA: 0x008E54A0 File Offset: 0x008E36A0
		private void FetchData()
		{
			try
			{
				uint num = 0U;
				uint num2 = 0U;
				object obj = null;
				this.m_templates.GetAssociation(this.m_associationIdToFetch, out num, out num2, out obj);
				if (obj == null)
				{
					throw new ArgumentNullException();
				}
				this.m_arrData = (object[,])obj;
				this.m_index = 0U;
			}
			finally
			{
				this.m_bDataInitialized = true;
				for (int i = 0; i < 23; i++)
				{
					this.m_createdProp[i] = false;
					this.m_updatedProp[i] = false;
				}
			}
		}

		// Token: 0x060174B5 RID: 95413 RVA: 0x008E5520 File Offset: 0x008E3720
		int IComparer.Compare(object o1, object o2)
		{
			SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)o1;
			SPWorkflowAssociation spworkflowAssociation2 = (SPWorkflowAssociation)o2;
			if (spworkflowAssociation == null && spworkflowAssociation2 == null)
			{
				return 0;
			}
			if (spworkflowAssociation == null)
			{
				return -1;
			}
			if (spworkflowAssociation2 == null)
			{
				return 1;
			}
			return string.Compare(spworkflowAssociation.InternalName, spworkflowAssociation2.InternalName, false, CultureInfo.InvariantCulture);
		}

		// Token: 0x0400F0D8 RID: 61656
		internal const int k_cchNameMax = 255;

		// Token: 0x0400F0D9 RID: 61657
		private bool m_bDataInitialized;

		// Token: 0x0400F0DA RID: 61658
		private uint m_index;

		// Token: 0x0400F0DB RID: 61659
		private object[,] m_arrData;

		// Token: 0x0400F0DC RID: 61660
		internal bool[] m_createdProp = new bool[23];

		// Token: 0x0400F0DD RID: 61661
		[Persisted]
		internal bool[] m_updatedProp = new bool[23];

		// Token: 0x0400F0DE RID: 61662
		[Persisted]
		internal string m_strName;

		// Token: 0x0400F0DF RID: 61663
		[Persisted]
		internal string m_strDescription;

		// Token: 0x0400F0E0 RID: 61664
		[Persisted]
		internal SPBasePermissions m_bpermManual;

		// Token: 0x0400F0E1 RID: 61665
		[Persisted]
		internal int m_autoCleanupDays = 60;

		// Token: 0x0400F0E2 RID: 61666
		[Persisted]
		internal Guid m_id;

		// Token: 0x0400F0E3 RID: 61667
		[Persisted]
		internal Guid m_baseId;

		// Token: 0x0400F0E4 RID: 61668
		[Persisted]
		internal Guid m_parentId;

		// Token: 0x0400F0E5 RID: 61669
		internal Guid m_siteId;

		// Token: 0x0400F0E6 RID: 61670
		internal Guid m_webId;

		// Token: 0x0400F0E7 RID: 61671
		internal Guid m_listId;

		// Token: 0x0400F0E8 RID: 61672
		internal SPContentTypeId m_contentTypeId;

		// Token: 0x0400F0E9 RID: 61673
		[Persisted]
		internal string m_strContentTypeId;

		// Token: 0x0400F0EA RID: 61674
		[Persisted]
		internal Guid m_taskListId;

		// Token: 0x0400F0EB RID: 61675
		[Persisted]
		internal Guid m_historyListId;

		// Token: 0x0400F0EC RID: 61676
		[Persisted]
		internal string m_strTaskListTitle;

		// Token: 0x0400F0ED RID: 61677
		[Persisted]
		internal string m_strHistoryListTitle;

		// Token: 0x0400F0EE RID: 61678
		[Persisted]
		private string m_strStatusFieldName;

		// Token: 0x0400F0EF RID: 61679
		[Persisted]
		internal DateTime m_created;

		// Token: 0x0400F0F0 RID: 61680
		[Persisted]
		internal DateTime m_modified;

		// Token: 0x0400F0F1 RID: 61681
		[Persisted]
		internal string m_associationData;

		// Token: 0x0400F0F2 RID: 61682
		[Persisted]
		internal int m_author;

		// Token: 0x0400F0F3 RID: 61683
		internal int m_version;

		// Token: 0x0400F0F4 RID: 61684
		private bool m_createdTemplateIdSet;

		// Token: 0x0400F0F5 RID: 61685
		private SPWorkflowTemplateIdSet m_templateIdSet;

		// Token: 0x0400F0F6 RID: 61686
		private SPWorkflowAssociationCollection m_templates;

		// Token: 0x0400F0F7 RID: 61687
		private int m_runningInstances;

		// Token: 0x0400F0F8 RID: 61688
		[Persisted]
		internal SPWorkflowAssociationCollection.Configuration m_configuration;

		// Token: 0x0400F0F9 RID: 61689
		private Guid m_associationIdToFetch;

		// Token: 0x0400F0FA RID: 61690
		private SPWorkflowTemplate m_initiedFromBaseTemplate;
	}
}
