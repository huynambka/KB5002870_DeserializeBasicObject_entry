using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002501 RID: 9473
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWorkflowManager : IDisposable
	{
		// Token: 0x06017312 RID: 94994 RVA: 0x008D8D74 File Offset: 0x008D6F74
		public static bool IsEnabled(SPSite site)
		{
			return !SPWorkflowManager.IsLegacyWorkflowDisabled(site);
		}

		// Token: 0x06017313 RID: 94995 RVA: 0x008D8D80 File Offset: 0x008D6F80
		internal static bool IsLegacyWorkflowDisabled(SPSite site)
		{
			bool flag = true;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.LegacyWorkflowDeprecated, null))
			{
				flag = SPTenantAdmin.CheckLegacyWorkflowEnabled(site);
			}
			bool flag2 = !flag || !site.WebApplication.SharePoint2010WorkflowsEnabled;
			StringBuilder stringBuilder = new StringBuilder("Legacy workflow is disabled = [");
			stringBuilder.Append(flag2);
			stringBuilder.Append("]. Enabled at tenant level = [");
			stringBuilder.Append(flag);
			stringBuilder.Append("]. Enabled at web app level = [");
			stringBuilder.Append(site.WebApplication.SharePoint2010WorkflowsEnabled);
			stringBuilder.Append("].");
			ULS.SendTraceWithCallStackTag(5261523U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, stringBuilder.ToString());
			return flag2;
		}

		// Token: 0x06017314 RID: 94996 RVA: 0x008D8E1E File Offset: 0x008D701E
		internal static void EnsureLegacyWorkflowIsEnabledInTenant(SPSite site)
		{
			if (!SPTenantAdmin.CheckLegacyWorkflowEnabled(site))
			{
				SPTenantAdmin.SetTenantLegacyWorkflow(site, true);
				ULS.SendTraceTag(5261524U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Legacy workflow has been enabled.");
			}
		}

		// Token: 0x06017315 RID: 94997 RVA: 0x008D8E48 File Offset: 0x008D7048
		internal SPWorkflowManager()
		{
			this.m_assumeStandAloneExe = !Thread.CurrentThread.IsBackground && !Thread.CurrentThread.IsThreadPoolThread;
		}

		// Token: 0x06017316 RID: 94998 RVA: 0x008D8EB8 File Offset: 0x008D70B8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Finalizer)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		~SPWorkflowManager()
		{
			this.Dispose(false);
		}

		// Token: 0x06017317 RID: 94999 RVA: 0x008D8EE8 File Offset: 0x008D70E8
		internal static SPWorkflowTemplate WorkflowTemplateFromElement(SPWorkflowElement wfDef)
		{
			Guid guid = new Guid(wfDef.Id);
			SPWorkflowTemplateIdSet spworkflowTemplateIdSet = new SPWorkflowTemplateIdSet(guid, wfDef.CodeBesideClass, wfDef.CodeBesideAssembly);
			SPContentTypeId system = SPBuiltInContentTypeId.System;
			if (!string.IsNullOrEmpty(wfDef.TaskListContentTypeId))
			{
				system = new SPContentTypeId(wfDef.TaskListContentTypeId);
			}
			SPWorkflowTemplate spworkflowTemplate = new SPWorkflowTemplate(wfDef.Name, wfDef.AssociationUrl, wfDef.InstantiationUrl, wfDef.ModificationUrl, wfDef.StatusUrl, system, spworkflowTemplateIdSet);
			spworkflowTemplate.Description = wfDef.Description;
			spworkflowTemplate.AssociationData = wfDef.AssociationData;
			if (wfDef.Metadata != null)
			{
				foreach (object obj in wfDef.Metadata)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType != XmlNodeType.Comment)
					{
						spworkflowTemplate.SetProperty(xmlNode.Name, xmlNode.InnerXml);
					}
				}
			}
			string text = (string)spworkflowTemplate["InitiationType"];
			if (!string.IsNullOrEmpty(text))
			{
				spworkflowTemplate.AllowManual = text.Contains("Manual");
				spworkflowTemplate.AutoStartCreate = text.Contains("OnNewItem");
				spworkflowTemplate.AutoStartChange = text.Contains("OnItemUpdate");
				spworkflowTemplate.AllowDefaultContentApproval = text.Contains("OnMajorCheckIn");
			}
			return spworkflowTemplate;
		}

		// Token: 0x06017318 RID: 95000 RVA: 0x008D904C File Offset: 0x008D724C
		internal static SPWorkflowTemplate DeployedWorkflowTemplateFromId(Guid id, CultureInfo ci, int platformVersion)
		{
			SPWorkflowTemplate spworkflowTemplate = null;
			SPWorkflowElement spworkflowElement = SPElementProvider.QueryForTypeElementById<SPWorkflowElement>(id, ci, platformVersion);
			if (spworkflowElement != null)
			{
				spworkflowTemplate = SPWorkflowManager.WorkflowTemplateFromElement(spworkflowElement);
			}
			return spworkflowTemplate;
		}

		// Token: 0x06017319 RID: 95001 RVA: 0x008D9070 File Offset: 0x008D7270
		internal static void RegisterFeatureTemplates(SPWorkflowTemplateCollection wftemplates, SPWeb web)
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(web.Site))
			{
				return;
			}
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPWorkflowElement> list = availableProvider.QueryForWorkflowDefinitions(web);
			foreach (SPWorkflowElement spworkflowElement in list)
			{
				SPWorkflowTemplate spworkflowTemplate = SPWorkflowManager.WorkflowTemplateFromElement(spworkflowElement);
				wftemplates.Add(spworkflowTemplate);
			}
		}

		// Token: 0x0601731A RID: 95002 RVA: 0x008D9158 File Offset: 0x008D7358
		internal static void RegisterNoCodeTemplates(SPWorkflowTemplateCollection wftemplates, SPWeb web)
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(web.Site))
			{
				return;
			}
			if (!web.Site.UserDefinedWorkflowsEnabled)
			{
				return;
			}
			DateTime minValue;
			int num;
			if (!SPWorkflowManager.GetNoCodeCacheUpdated(web.ID, out minValue, out num))
			{
				minValue = DateTime.MinValue;
			}
			DateTime minValue2;
			int num2;
			if (!SPWorkflowManager.GetNoCodeCacheUpdated(web.Site.ID, out minValue2, out num2))
			{
				minValue2 = DateTime.MinValue;
			}
			DateTime dateTime;
			DateTime dateTime2;
			int num3;
			int num4;
			SPWorkflowManager.LastUpdatedTimeForWorkflowTemplates(web, out dateTime, out dateTime2, out num3, out num4);
			if (dateTime2 > minValue || num4 != num)
			{
				SPWorkflowManager.AddDeclSiteTemplates(web, "Public", wftemplates, SPListTemplateType.NoCodeWorkflows);
				SPWorkflowManager.SetNoCodeCacheUpdated(web.ID, dateTime2, num4);
			}
			else
			{
				SPWorkflowManager.AddNoCodeTemplatesFromCacheByScope(SPWorkflowManager.ScopeIdFromWebAndTemplateType(web, "Public", SPListTemplateType.NoCodeWorkflows), wftemplates, "Public");
			}
			if (dateTime > minValue2 || num3 != num2)
			{
				if (web.IsRootWeb)
				{
					SPWorkflowManager.AddDeclSiteTemplates(web, "RootPublic", wftemplates, SPListTemplateType.NoCodePublic);
				}
				else
				{
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(web.Site.ID, web.Site.Zone, SPUserToken.SystemAccount))
							{
								SPWorkflowManager.AddDeclSiteTemplates(spsite.RootWeb, "RootPublic", wftemplates, SPListTemplateType.NoCodePublic);
							}
						});
					}
					catch
					{
						throw;
					}
				}
				SPWorkflowManager.SetNoCodeCacheUpdated(web.Site.ID, dateTime, num3);
				return;
			}
			SPWorkflowManager.AddNoCodeTemplatesFromCacheByScope(SPWorkflowManager.ScopeIdFromWebAndTemplateType(web, "RootPublic", SPListTemplateType.NoCodePublic), wftemplates, "RootPublic");
		}

		// Token: 0x0601731B RID: 95003 RVA: 0x008D9304 File Offset: 0x008D7504
		private static DateTime GetTemplateUpdated(SPWorkflowTemplate template)
		{
			if (template == null || template["LastUpdated"] == null || !(template["LastUpdated"] is DateTime))
			{
				return DateTime.MinValue;
			}
			return (DateTime)template["LastUpdated"];
		}

		// Token: 0x0601731C RID: 95004 RVA: 0x008D9340 File Offset: 0x008D7540
		private static void AddDeclSiteTemplates(SPWeb web, string visibility, SPWorkflowTemplateCollection wftemplates, SPListTemplateType templateType)
		{
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			SPQuery spquery = new SPQuery();
			spquery.Query = "<Where><Eq><FieldRef Name='NoCodeVisibility'/><Value Type='Text'>" + visibility + "</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			spquery.MeetingInstanceId = -1;
			spquery.RowLimit = web.Site.WebApplication.MaxItemsPerThrottledOperation;
			try
			{
				SPSecurity.CatchAccessDeniedException = false;
				SPListCollection listsOfTemplate = web.GetListsOfTemplate(templateType);
				HashSet<Guid> hashSet = new HashSet<Guid>();
				foreach (object obj in listsOfTemplate)
				{
					SPList splist = (SPList)obj;
					hashSet.Add(splist.ID);
					DateTime dateTime;
					int num;
					if (SPWorkflowManager.GetNoCodeCacheUpdated(splist.ID, out dateTime, out num) && splist.LastItemModifiedDate <= dateTime && splist.ItemCount == num)
					{
						SPWorkflowManager.AddNoCodeTemplatesFromCache(splist, wftemplates, visibility);
					}
					else if (splist.Fields.GetFieldByInternalName("NoCodeVisibility", false) != null)
					{
						Collection<int> collection = new Collection<int>();
						do
						{
							SPListItemCollection items = splist.GetItems(spquery);
							foreach (object obj2 in items)
							{
								SPListItem splistItem = (SPListItem)obj2;
								if (splistItem.Fields.GetFieldByInternalName("NoCodeVisibility", false) == null || !SPUtility.StsCompareStrings((string)splistItem["NoCodeVisibility"], visibility))
								{
									ULS.SendTraceTag(943028024U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unexpected file found when discovering nocode template in list {0}", new object[] { splist.ID.ToString() });
								}
								else
								{
									collection.Add(splistItem.ID);
									SPWorkflowTemplate spworkflowTemplate = null;
									DateTime dateTime2 = (DateTime)splistItem[SPBuiltInFieldId.Modified];
									string text = SPWorkflowNoCodeSupport.BuildConfigNameFromParts(splist.ID, splistItem.ID, splistItem.File.UIVersion);
									SPWorkflowTemplate spworkflowTemplate2 = SPWorkflowManager.GetNoCodeTemplate(text);
									if (spworkflowTemplate2 != null && dateTime2 == SPWorkflowManager.GetTemplateUpdated(spworkflowTemplate2))
									{
										spworkflowTemplate = wftemplates[spworkflowTemplate2.Id];
										if (spworkflowTemplate != null && SPWorkflowManager.GetTemplateUpdated(spworkflowTemplate) >= dateTime2)
										{
											wftemplates.Add(spworkflowTemplate2);
											continue;
										}
									}
									if (spworkflowTemplate == null && wftemplates != null)
									{
										spworkflowTemplate = wftemplates[new Guid(splistItem["BaseAssociationGuid"].ToString())];
									}
									if (spworkflowTemplate == null || !(SPWorkflowManager.GetTemplateUpdated(spworkflowTemplate) >= dateTime2))
									{
										if (spworkflowTemplate != null)
										{
											wftemplates.Remove(spworkflowTemplate);
										}
										try
										{
											int num2 = -1;
											byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(splistItem.File, splistItem.File.UIVersion, out num2, out dateTime2);
											MemoryStream memoryStream = new MemoryStream(array);
											using (StreamReader streamReader = new StreamReader(memoryStream))
											{
												XmlDocument xmlDocument = new XmlDocument();
												XmlReader xmlReader = XmlReader.Create(streamReader);
												xmlDocument.Load(xmlReader);
												string text2 = (string)splistItem[SPBuiltInFieldId.WorkflowDisplayName];
												if (string.IsNullOrEmpty(text2))
												{
													text2 = splistItem.File.ParentFolder.Name;
												}
												spworkflowTemplate2 = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, text2, xmlDocument, text, dateTime2);
												if (spworkflowTemplate2 != null)
												{
													SPWorkflowManager.AddNoCodeTemplate(text, spworkflowTemplate2);
													wftemplates.Add(spworkflowTemplate2);
												}
											}
										}
										catch (XmlException)
										{
										}
									}
								}
							}
							spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
						}
						while (spquery.ListItemCollectionPosition != null);
						SPWorkflowManager.TrimNoCodeTemplatesCache(splist, collection, visibility);
						SPWorkflowManager.SetNoCodeCacheUpdated(splist);
					}
				}
				SPWorkflowManager.TrimNoCodeTemplatesCacheOfDeletedLists(SPWorkflowManager.ScopeIdFromWebAndTemplateType(web, visibility, templateType), hashSet, visibility);
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}

		// Token: 0x0601731D RID: 95005 RVA: 0x008D9770 File Offset: 0x008D7970
		internal static Guid ScopeIdFromWebAndTemplateType(SPWeb web, string visibility, SPListTemplateType doclibType)
		{
			if (SPListTemplateType.NoCodePublic != doclibType || string.Compare(visibility, "rootpublic", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return web.ID;
			}
			return web.Site.ID;
		}

		// Token: 0x0601731E RID: 95006 RVA: 0x008D9798 File Offset: 0x008D7998
		public SPWorkflowTemplateCollection GetWorkflowTemplatesByCategory(SPWeb web, string strReqCategs)
		{
			string[] array = new string[] { ";#" };
			if (strReqCategs == null)
			{
				strReqCategs = "General";
			}
			string[] array2 = strReqCategs.Split(array, StringSplitOptions.RemoveEmptyEntries);
			SPWorkflowTemplateCollection workflowTemplates = web.WorkflowTemplates;
			SPWorkflowTemplateCollection spworkflowTemplateCollection = new SPWorkflowTemplateCollection(web);
			foreach (object obj in workflowTemplates)
			{
				SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
				if (SPWorkflowTemplate.IsCategoryApplicable((string)spworkflowTemplate["AssociationCategories"], array2))
				{
					spworkflowTemplateCollection.Add(spworkflowTemplate);
				}
			}
			return spworkflowTemplateCollection;
		}

		// Token: 0x0601731F RID: 95007 RVA: 0x008D9844 File Offset: 0x008D7A44
		internal static void AddNoCodeTemplate(string config, SPWorkflowTemplate template)
		{
			lock (SPWorkflowManager._noCodeTemplates.SyncRoot)
			{
				if (SPWorkflowManager._noCodeTemplates.Contains(config))
				{
					SPWorkflowManager._noCodeTemplates.Remove(config);
				}
				SPWorkflowManager._noCodeTemplates.Add(config, template);
			}
		}

		// Token: 0x06017320 RID: 95008 RVA: 0x008D98A8 File Offset: 0x008D7AA8
		internal static SPWorkflowTemplate GetNoCodeTemplate(string config)
		{
			SPWorkflowTemplate spworkflowTemplate;
			lock (SPWorkflowManager._noCodeTemplates.SyncRoot)
			{
				if (SPWorkflowManager._noCodeTemplates.ContainsKey(config))
				{
					spworkflowTemplate = SPWorkflowManager._noCodeTemplates[config] as SPWorkflowTemplate;
				}
				else
				{
					spworkflowTemplate = null;
				}
			}
			return spworkflowTemplate;
		}

		// Token: 0x06017321 RID: 95009 RVA: 0x008D9928 File Offset: 0x008D7B28
		private static void AddNoCodeTemplatesFromCache(SPList list, SPWorkflowTemplateCollection wftemplates, string visibility)
		{
			SPWorkflowManager.AddNoCodeTemplatesFromCacheByFilter((Guid doclibId, int itemId, SPWorkflowTemplate template) => doclibId.Equals(list.ID), wftemplates, visibility);
		}

		// Token: 0x06017322 RID: 95010 RVA: 0x008D996C File Offset: 0x008D7B6C
		private static void AddNoCodeTemplatesFromCacheByScope(Guid targetScopeId, SPWorkflowTemplateCollection wftemplates, string visibility)
		{
			SPWorkflowManager.AddNoCodeTemplatesFromCacheByFilter((Guid doclibid, int itemId, SPWorkflowTemplate template) => SPWorkflowManager.ScopeOwnsWorkflowTemplate(targetScopeId, template), wftemplates, visibility);
		}

		// Token: 0x06017323 RID: 95011 RVA: 0x008D999C File Offset: 0x008D7B9C
		private static void AddNoCodeTemplatesFromCacheByFilter(SPWorkflowManager.TemplateMatchOnGuid shouldBeAddedMethod, SPWorkflowTemplateCollection wftemplates, string visibility)
		{
			lock (SPWorkflowManager._noCodeTemplates.SyncRoot)
			{
				foreach (object obj in SPWorkflowManager._noCodeTemplates.Values)
				{
					SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
					Guid empty = Guid.Empty;
					int num = 0;
					int num2 = 0;
					object obj2 = spworkflowTemplate["Visibility"];
					if (obj2 != null && SPUtility.StsCompareStrings(obj2.ToString(), visibility))
					{
						object obj3 = spworkflowTemplate["DeclarativeConfiguration"];
						if (obj3 != null && SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj3.ToString(), out empty, out num, out num2) && shouldBeAddedMethod(empty, num, spworkflowTemplate))
						{
							SPWorkflowTemplate spworkflowTemplate2 = wftemplates[spworkflowTemplate.BaseId];
							object obj4 = ((spworkflowTemplate2 == null) ? null : spworkflowTemplate2["DeclarativeConfiguration"]);
							if (obj4 != null)
							{
								Guid empty2 = Guid.Empty;
								int num3 = 0;
								int num4 = 0;
								if (!SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj4.ToString(), out empty2, out num3, out num4) || num4 >= num2)
								{
									continue;
								}
							}
							if (spworkflowTemplate2 != null)
							{
								wftemplates.Remove(spworkflowTemplate2);
							}
							wftemplates.Remove(spworkflowTemplate);
							wftemplates.Add(spworkflowTemplate);
						}
					}
				}
			}
		}

		// Token: 0x06017324 RID: 95012 RVA: 0x008D9B48 File Offset: 0x008D7D48
		private static void TrimNoCodeTemplatesCache(SPList list, Collection<int> itemIds, string visibility)
		{
			SPWorkflowManager.TrimNoCodeTemplatesCacheByFilter((Guid doclibId, int itemId, SPWorkflowTemplate template) => doclibId.Equals(list.ID) && !itemIds.Contains(itemId), visibility);
		}

		// Token: 0x06017325 RID: 95013 RVA: 0x008D9BA8 File Offset: 0x008D7DA8
		private static void TrimNoCodeTemplatesCacheOfDeletedLists(Guid targetScopeId, HashSet<Guid> workflowLibraries, string visibility)
		{
			SPWorkflowManager.TrimNoCodeTemplatesCacheByFilter((Guid doclibId, int itemId, SPWorkflowTemplate template) => SPWorkflowManager.ScopeOwnsWorkflowTemplate(targetScopeId, template) && !workflowLibraries.Contains(doclibId), visibility);
		}

		// Token: 0x06017326 RID: 95014 RVA: 0x008D9BDC File Offset: 0x008D7DDC
		private static void TrimNoCodeTemplatesCacheByFilter(SPWorkflowManager.TemplateMatchOnGuid shouldBeRemovedMethod, string visibility)
		{
			lock (SPWorkflowManager._noCodeTemplates.SyncRoot)
			{
				Collection<string> collection = new Collection<string>();
				foreach (object obj in SPWorkflowManager._noCodeTemplates.Values)
				{
					SPWorkflowTemplate spworkflowTemplate = (SPWorkflowTemplate)obj;
					Guid empty = Guid.Empty;
					int num = 0;
					int num2 = 0;
					object obj2 = spworkflowTemplate["Visibility"];
					if (obj2 != null && SPUtility.StsCompareStrings(obj2.ToString(), visibility))
					{
						object obj3 = spworkflowTemplate["DeclarativeConfiguration"];
						if (obj3 != null && SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj3.ToString(), out empty, out num, out num2) && shouldBeRemovedMethod(empty, num, spworkflowTemplate))
						{
							collection.Add(obj3.ToString());
						}
					}
				}
				foreach (string text in collection)
				{
					SPWorkflowManager._noCodeTemplates.Remove(text);
				}
			}
		}

		// Token: 0x06017327 RID: 95015 RVA: 0x008D9D1C File Offset: 0x008D7F1C
		private static bool ScopeOwnsWorkflowTemplate(Guid targetScopeId, SPWorkflowTemplate template)
		{
			object obj = template["ScopeID"];
			return obj != null && ((Guid)obj).Equals(targetScopeId);
		}

		// Token: 0x06017328 RID: 95016 RVA: 0x008D9D4E File Offset: 0x008D7F4E
		private static void SetNoCodeCacheUpdated(SPList list)
		{
			SPWorkflowManager.SetNoCodeCacheUpdated(list.ID, list.LastItemModifiedDate, list.ItemCount);
		}

		// Token: 0x06017329 RID: 95017 RVA: 0x008D9D67 File Offset: 0x008D7F67
		private static void SetNoCodeCacheUpdated(Guid scopeId, DateTime dt, int count)
		{
			SPWorkflowManager._noCodeCacheUpdated[scopeId] = dt;
			SPWorkflowManager._noCodeCacheUpdated[scopeId.ToString()] = count;
		}

		// Token: 0x0601732A RID: 95018 RVA: 0x008D9D9C File Offset: 0x008D7F9C
		private static bool GetNoCodeCacheUpdated(Guid scopeID, out DateTime lastChange, out int lastCacheCount)
		{
			lastChange = DateTime.MinValue;
			lastCacheCount = 0;
			lock (SPWorkflowManager._noCodeCacheUpdated.SyncRoot)
			{
				object obj = SPWorkflowManager._noCodeCacheUpdated[scopeID];
				if (obj == null || !(obj is DateTime))
				{
					return false;
				}
				lastChange = (DateTime)obj;
				obj = SPWorkflowManager._noCodeCacheUpdated[scopeID.ToString()];
				if (obj == null || !(obj is int))
				{
					return false;
				}
				lastCacheCount = (int)obj;
			}
			return true;
		}

		// Token: 0x0601732B RID: 95019 RVA: 0x008D9E48 File Offset: 0x008D8048
		public int CountWorkflowAssociations(SPWorkflowTemplate template, SPSite site)
		{
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CountWorkflowAssociations(new Guid?(site.ID), new Guid?(template.Id)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (!sqlDataReader.Read())
					{
						num = 0;
					}
					else
					{
						num = sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x0601732C RID: 95020 RVA: 0x008D9ECC File Offset: 0x008D80CC
		public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData)
		{
			return this.StartWorkflow(item, association, eventData, false);
		}

		// Token: 0x0601732D RID: 95021 RVA: 0x008D9ED8 File Offset: 0x008D80D8
		public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData, bool isAutoStart)
		{
			if (item == null || association == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflowRunOptions spworkflowRunOptions = SPWorkflowRunOptions.Synchronous;
			if (isAutoStart)
			{
				spworkflowRunOptions = SPWorkflowRunOptions.SynchronousAllowPostpone;
			}
			return this.StartWorkflow(item, association, eventData, spworkflowRunOptions);
		}

		// Token: 0x0601732E RID: 95022 RVA: 0x008D9F04 File Offset: 0x008D8104
		public SPWorkflow StartWorkflow(object context, SPWorkflowAssociation association, string eventData, SPWorkflowRunOptions runOptions)
		{
			if (association == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				throw new UnauthorizedAccessException();
			}
			SPWorkflowEvent spworkflowEvent = new SPWorkflowEvent();
			spworkflowEvent.IsActivation = true;
			spworkflowEvent.RunAsUserId = association.ParentWeb.CurrentUser.ID;
			spworkflowEvent.EventType = typeof(ISharePointService).GUID;
			spworkflowEvent.EventName = "OnWorkflowActivated";
			if (context is SPListItem)
			{
				spworkflowEvent.EventData = new object[] { eventData, null, association.AssociationData };
			}
			else
			{
				spworkflowEvent.EventData = new object[] { eventData, context, association.AssociationData };
			}
			return this.StartWorkflow(context, association, spworkflowEvent, runOptions);
		}

		// Token: 0x0601732F RID: 95023 RVA: 0x008D9FBC File Offset: 0x008D81BC
		public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData, Guid correlationId, SPWorkflowRunOptions runOptions)
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				throw new UnauthorizedAccessException();
			}
			return this.StartWorkflow(item, association, new SPWorkflowEvent(correlationId)
			{
				IsActivation = true,
				RunAsUserId = association.ParentWeb.CurrentUser.ID,
				EventType = typeof(ISharePointService).GUID,
				EventName = "OnWorkflowActivated",
				EventData = new object[] { eventData, null, association.AssociationData }
			}, runOptions);
		}

		// Token: 0x06017330 RID: 95024 RVA: 0x008DA0C8 File Offset: 0x008D82C8
		internal SPWorkflow StartWorkflow(object context, SPWorkflowAssociation association, SPWorkflowEvent startEvent, SPWorkflowRunOptions runOpts)
		{
			if (association == null)
			{
				throw new ArgumentNullException();
			}
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(association.ParentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			SPWeb web = association.ParentWeb;
			SPWorkflow workflow = null;
			web.ValidateFormDigest();
			SPListItem splistItem = null;
			if (context != null && context is SPListItem)
			{
				splistItem = (SPListItem)context;
			}
			if (splistItem != null)
			{
				if (!association.IsDeclarative && splistItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
				{
					throw new ArgumentException(SPResource.GetString("StartWorkflowItemIsWorkflowTask", new object[0]));
				}
				if (!splistItem.DoesUserHavePermissions(SPBasePermissions.ViewListItems | association.PermissionsManual))
				{
					throw new UnauthorizedAccessException();
				}
				if (association.ParentList == null && association.ParentCollection is SPContentTypeWorkflowAssociationCollection)
				{
					throw new ArgumentException(SPResource.GetString("StartWorkflowAssociationCTypeInvalid", new object[0]));
				}
				if ((association.ParentList == null || association.ParentList.ID != splistItem.ParentList.ID) && (association.ParentContentType == null || association.ParentContentType.Id != splistItem.ContentTypeId))
				{
					throw new ArgumentException(SPResource.GetString("StartWorkflowAssociationInvalid", new object[0]));
				}
				if (splistItem.File != null)
				{
					SPFile.SPCheckOutType checkOutType = splistItem.File.CheckOutType;
					SPFile.SPLockType lockType = splistItem.File.LockType;
					if (checkOutType != SPFile.SPCheckOutType.None && splistItem.File.CheckedOutByUser != null && ((splistItem.File.CheckedOutByUser.ID != association.ParentWeb.CurrentUser.ID && splistItem.File.CheckedOutByUser.ID != 1073741823) || lockType == SPFile.SPLockType.Exclusive))
					{
						throw new SPException(SPResource.GetString("WorkflowCantStartFileBeingEdited", new object[0]), -2130575306);
					}
				}
			}
			if (association.IsDeclarative && association.ParentSite.UserToken != null && association.ParentSite.UserToken.IsAppAccount)
			{
				ULS.SendTraceTag(2482176U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot manually start if the triggering action was performed by an App-Only request. Canceling workflow. Workflow Association Id: {0}", new object[] { association.Id.ToString() });
				throw new UnauthorizedAccessException();
			}
			using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.StartWorkflow"))
			{
				SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite superUserSite, SPWeb superUserWeb)
				{
					SPWorkflowAssociation spworkflowAssociation = SPWorkflowAssociationCollection.RebaseAssociation(superUserWeb, association);
					SPWorkflow spworkflow = this.StartWorkflowElev(context, spworkflowAssociation, association.Modified, startEvent, runOpts);
					if (spworkflow != null)
					{
						workflow = new SPWorkflow(web, spworkflow.InstanceId);
						workflow.SetInternalState(spworkflow.InternalState);
						workflow.DirtyEventReceivers();
					}
				});
			}
			return workflow;
		}

		// Token: 0x06017331 RID: 95025 RVA: 0x008DA3F8 File Offset: 0x008D85F8
		internal SPWorkflow StartWorkflowElev(object context, SPWorkflowAssociation association, DateTime elevationTimeUtc, SPWorkflowEvent startEvent, SPWorkflowRunOptions runOptions)
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(association.ParentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			if (association == null || startEvent == null)
			{
				throw new ArgumentNullException();
			}
			if (!association.Enabled)
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			if (!SPWorkflowUtility.ValidateRunOptions((int)runOptions))
			{
				throw new ArgumentException();
			}
			if (association.IsDeclarative && !association.ParentWeb.Site.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			SPList parentList = association.ParentList;
			SPWeb parentWeb = association.ParentWeb;
			SPWorkflow spworkflow = null;
			bool flag = SPWorkflowUtility.IsRunOption((int)runOptions, 1024);
			if (this.FUpdateAssociation(ref association) || elevationTimeUtc < association.Modified)
			{
				parentWeb.Lists.SetListsStateAsDirty();
			}
			if (association.TaskListId != Guid.Empty)
			{
				string text = association.TaskListId.ToString();
				lock (SPWorkflowManager.LockObjects.ObjForString("PrepForWorkflow" + text))
				{
					string text2 = "PrepForAssoc" + text + association.Id.ToString();
					lock (SPWorkflowManager.LockObjects.ObjForString(text2))
					{
						DateTime dateTime = ((DateTime)SPWorkflowManager.LockObjects.ObjForString(text2)).AddSeconds(10.0);
						if (dateTime > DateTime.UtcNow)
						{
							parentWeb.Lists.SetListsStateAsDirty();
							SPList splist = parentWeb.Lists[association.TaskListId];
							try
							{
								splist.PrepForWorkflowTemplate(association.BaseTemplate);
							}
							catch (SPException)
							{
								splist.ResetContentTypes();
								splist.DirtyProps();
							}
						}
					}
				}
			}
			SPWorkflowEngine engine = this.GetEngine(association);
			spworkflow = engine.CreateWorkflow(context, association, startEvent, flag);
			if (spworkflow == null)
			{
				return spworkflow;
			}
			using (SPWorkflowActivationProperties spworkflowActivationProperties = new SPWorkflowActivationProperties(spworkflow, (string)startEvent.EventData[0], startEvent.EventData[1]))
			{
				SPWorkflowEventProperties spworkflowEventProperties = null;
				if (!string.IsNullOrEmpty((string)startEvent.EventData[2]))
				{
					spworkflowActivationProperties.AssociationData = (string)startEvent.EventData[2];
				}
				SPWorkflowEventManager.FireWorkflowStartingEvent(spworkflow, startEvent.Id, spworkflowActivationProperties, out spworkflowEventProperties);
				if (spworkflowEventProperties != null && spworkflowEventProperties.Status != SPEventReceiverStatus.Continue)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowEventCanceledErrorMessage", new object[0]), new object[] { "WorkflowStarting" });
					if (!string.IsNullOrEmpty(spworkflowEventProperties.ErrorMessage))
					{
						text3 = spworkflowEventProperties.ErrorMessage;
					}
					SPWorkflowManager.DeleteWorkflow(spworkflow);
					throw new SPException(text3, -2130575223);
				}
				startEvent.EventData[0] = spworkflowActivationProperties.InitiationData;
				startEvent.EventData[2] = spworkflowActivationProperties.AssociationData;
			}
			Guid guid = ((parentWeb.Site.SiteSubscription != null) ? parentWeb.Site.SiteSubscription.Id : Guid.Empty);
			ULS.SendTraceTag(6649540U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "New Workflow Site={0}, Web={1}, TemplateId={2}, AssociationId={3}, TenantId={4}", new object[]
			{
				parentWeb.Site.ID,
				parentWeb.ID,
				association.BaseTemplate.Id,
				association.Id,
				guid
			});
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWINSTANCESSTARTED);
			if (association.IsDeclarative)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_WFLOWINSTANCESSTARTEDDECLARATIVE);
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Start Workflow Workflow 2010", TaggingUtilities.ReserveTag(19994691U), TaggingUtilities.ReserveTag(19994692U), TaggingUtilities.ReserveTag(19994693U), SPLogType.Engagement, null))
			{
				try
				{
					if (!flag)
					{
						Collection<SPWorkflowEvent> collection = new Collection<SPWorkflowEvent>();
						startEvent.IsActivation = true;
						collection.Add(startEvent);
						SPWorkflowRunOptionsInternal spworkflowRunOptionsInternal = (SPWorkflowRunOptionsInternal)(runOptions | (SPWorkflowRunOptions)256);
						if (association.AllowAsyncManualStart)
						{
							spworkflowRunOptionsInternal |= SPWorkflowRunOptionsInternal.AllowThrottle;
						}
						this.RunWorkflowElev(spworkflow, collection, spworkflowRunOptionsInternal);
						spreliabilityMonitor.Success(null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22344961U), "bCreateOnlyIsTrue", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					if (parentList != null)
					{
						parentList.ShowWorkflowStatusFieldElev(association);
					}
					ULS.SendTraceTag(926049905U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Start Workflow: {0}", new object[] { ex.ToString() });
					throw;
				}
			}
			return spworkflow;
		}

		// Token: 0x06017332 RID: 95026 RVA: 0x008DA8D8 File Offset: 0x008D8AD8
		private bool FUpdateAssociation(ref SPWorkflowAssociation wa)
		{
			if (!wa.StatusColumn && wa.BaseTemplate.NoTaskList && wa.BaseTemplate.NoHistoryList)
			{
				return false;
			}
			if (wa.TaskListId != Guid.Empty && wa.HistoryListId != Guid.Empty && !string.IsNullOrEmpty(wa.InternalNameStatusField))
			{
				return false;
			}
			bool flag = false;
			lock (SPWorkflowManager.LockObjects.ObjForString("SPWorkflowAssociation" + wa.Id.ToString()))
			{
				Guid id = wa.Id;
				bool flag3 = wa.BaseTemplate != null;
				object obj2 = (flag3 ? wa.BaseTemplate["ScopeID"] : null);
				Guid guid = (flag3 ? wa.BaseTemplate.Id : Guid.Empty);
				wa.ParentCollection.MakeDirty();
				wa = wa.ParentCollection[id];
				if (wa != null && flag3 && wa.BaseTemplate == null)
				{
					ULS.SendTraceTag(2238272U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "FUpdateAssociation clearing template cache for association: {0}, template: {1}, scope: {2}", new object[]
					{
						id.ToString(),
						guid.ToString(),
						((Guid)obj2).ToString()
					});
					SPWorkflowManager.SetNoCodeCacheUpdated((Guid)obj2, DateTime.MinValue, 0);
					wa.ParentCollection.MakeDirty();
					wa = wa.ParentCollection[id];
				}
				try
				{
					if (wa.TaskListId == Guid.Empty || wa.HistoryListId == Guid.Empty)
					{
						wa.ParentCollection.SetUtilityLists(wa, true);
						flag = true;
					}
					if (wa.ParentList != null && string.IsNullOrEmpty(wa.InternalNameStatusField))
					{
						string text = SPWorkflowManager.StrStatusColumnForAssociation(wa);
						if (text == null)
						{
							text = wa.ParentList.CreateWorkflowStatusColumn(wa);
						}
						if (!string.IsNullOrEmpty(text))
						{
							wa.InternalNameStatusField = text;
							flag = true;
						}
					}
					if (flag)
					{
						wa.Update();
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(2238273U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "FUpdateAssociation error: {0}", new object[] { ex.ToString() });
					wa.ParentCollection.MakeDirty();
					wa = wa.ParentCollection[id];
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06017333 RID: 95027 RVA: 0x008DAB94 File Offset: 0x008D8D94
		internal static string StrStatusColumnForAssociation(SPWorkflowAssociation wa)
		{
			SPContentTypeId contentTypeId = wa.ContentTypeId;
			if (contentTypeId.Length == 0)
			{
				return null;
			}
			SPContentTypeCollection contentTypes = wa.ParentList.ContentTypes;
			foreach (object obj in contentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				if (spcontentType.Id != contentTypeId)
				{
					SPWorkflowAssociationCollection workflowAssociations = spcontentType.WorkflowAssociations;
					foreach (object obj2 in workflowAssociations)
					{
						SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj2;
						if (spworkflowAssociation.Name == wa.Name && spworkflowAssociation.BaseId == wa.BaseId)
						{
							return spworkflowAssociation.InternalNameStatusField;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06017334 RID: 95028 RVA: 0x008DAD18 File Offset: 0x008D8F18
		public void RemoveWorkflowFromListItem(SPWorkflow workflow)
		{
			if (workflow == null)
			{
				throw new ArgumentNullException();
			}
			SPListItem parentItem = workflow.ParentItem;
			SPList parentList = workflow.ParentList;
			SPWeb web = workflow.ParentWeb;
			SPRequest request = web.Request;
			if (request == null)
			{
				throw new ArgumentNullException();
			}
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			request.RemoveWorkflow(web.Url, (parentList == null) ? null : parentList.InternalName, workflow.TaskListId, workflow.InstanceId);
			if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, false) != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					string text = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowDeletedDesc", new object[0]), workflow.ParentAssociation.Name, web.CurrentUser.Name);
					workflow.CreateHistoryEvent(4, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", text, "");
				});
			}
			if (parentItem != null)
			{
				parentItem.DirtyWorkflowsCache();
			}
		}

		// Token: 0x06017335 RID: 95029 RVA: 0x008DAE16 File Offset: 0x008D9016
		internal SPWorkflow FetchRunningInstance(Guid instanceId)
		{
			return this.m_runningInstances[instanceId] as SPWorkflow;
		}

		// Token: 0x06017336 RID: 95030 RVA: 0x008DAE30 File Offset: 0x008D9030
		private bool TrackCreatedInstance(SPWorkflow workflow)
		{
			if (workflow == null || !workflow.HasInstanceData)
			{
				throw new ArgumentNullException("workflow");
			}
			lock (this.SyncRoot)
			{
				if (!this.m_runningInstances.ContainsKey(workflow.InstanceId))
				{
					this.m_runningInstances.Add(workflow.InstanceId, workflow);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017337 RID: 95031 RVA: 0x008DAEB8 File Offset: 0x008D90B8
		private void RemoveInstanceTracking(Guid instanceId)
		{
			lock (this.SyncRoot)
			{
				if (this.m_runningInstances.ContainsKey(instanceId))
				{
					this.m_runningInstances.Remove(instanceId);
				}
			}
		}

		// Token: 0x06017338 RID: 95032 RVA: 0x008DAF18 File Offset: 0x008D9118
		internal byte[] LoadInstanceData(Guid instanceId, ref bool compressedData)
		{
			if (!this.m_disposed)
			{
				SPWorkflow spworkflow = this.m_runningInstances[instanceId] as SPWorkflow;
				if (spworkflow == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (!spworkflow.HasInstanceData)
				{
					throw new ArgumentException();
				}
				using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.LoadInstanceData"))
				{
					if (spworkflow.InstanceData() != null)
					{
						compressedData = spworkflow.ParentAssociation.CompressInstanceData;
						ULS.SendTraceTag(1878161U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Loaded instance data for instance: {0}, data size: {1}, processing id: {2}", new object[] { spworkflow.InstanceId, spworkflow.InstanceDataSize, spworkflow.ProcessingId });
						return spworkflow.InstanceData();
					}
				}
			}
			return null;
		}

		// Token: 0x06017339 RID: 95033 RVA: 0x008DB090 File Offset: 0x008D9290
		internal bool SaveInstanceData(Guid instanceId, Stream instanceStream, Stream activityDetailsStream, DateTime wakeupTime, bool workflowCompleted, bool workflowSuspended, bool workflowFaulting, bool workflowTerminated, bool workflowCanceled, bool unlockInstance)
		{
			if (this.m_disposed)
			{
				throw new ArgumentNullException();
			}
			if (instanceStream == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflow workflow = this.m_runningInstances[instanceId] as SPWorkflow;
			if (workflow == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (this.m_assumeStandAloneExe)
			{
				Thread.Sleep(21);
			}
			instanceStream.Position = 0L;
			byte[] array = new byte[instanceStream.Length];
			instanceStream.Read(array, 0, array.Length);
			workflow.SetInstanceData(array);
			activityDetailsStream.Position = 0L;
			byte[] array2 = new byte[activityDetailsStream.Length];
			activityDetailsStream.Read(array2, 0, array2.Length);
			SPList parentList = workflow.ParentList;
			SPWeb parentWeb = workflow.ParentWeb;
			SPSite site = parentWeb.Site;
			if (parentWeb.Request == null)
			{
				throw new ArgumentNullException();
			}
			int[] array3 = workflow.IStatusData();
			bool[] array4 = workflow.IStatusUpdated();
			bool[] array5 = workflow.IStatusPersisted();
			int num = 0;
			if (wakeupTime.Millisecond > 500 && wakeupTime < DateTime.MaxValue.AddMilliseconds(-500.0))
			{
				wakeupTime = wakeupTime.AddMilliseconds(500.0);
			}
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			ULS.SendTraceTag(1878162U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling SaveInstanceData for workflow instance: {0}, instance data size: {1}, internal state: {2}, processing id: {3}", new object[] { workflow.InstanceId, array.Length, workflow.InternalState, workflow.ProcessingId });
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateListItemWorkflowInstanceData");
			try
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = site.ID;
				sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = parentWeb.ID;
				if (parentList != null)
				{
					sqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = parentList.ID;
				}
				else
				{
					sqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = parentWeb.ID;
				}
				sqlCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = workflow.ItemId;
				sqlCommand.Parameters.Add("@WorkflowInstanceId", SqlDbType.UniqueIdentifier).Value = workflow.InstanceId;
				sqlCommand.Parameters.Add("@InstanceData", SqlDbType.VarBinary, -1).Value = array;
				sqlCommand.Parameters.Add("@InstanceDataSize", SqlDbType.Int).Value = array.Length;
				sqlCommand.Parameters.Add("@Modifications", SqlDbType.NVarChar, -1).Value = (workflow.Modifications.IsDirty ? workflow.Modifications.Xml : "");
				sqlCommand.Parameters.Add("@WakeupTime", SqlDbType.DateTime).Value = wakeupTime;
				sqlCommand.Parameters.Add("@InstanceDataVersionId", SqlDbType.Int).Value = 0;
				for (int i = 0; i < SPWorkflow.MaxIStatus; i++)
				{
					if (array3 != null && array3[i] >= 15 && (array4[i] || array5[i]))
					{
						array5[i] = true;
						sqlCommand.Parameters.Add("@Status" + (i + 1), SqlDbType.Int).Value = array3[i];
					}
					else
					{
						sqlCommand.Parameters.AddWithValue("@Status" + (i + 1), DBNull.Value);
					}
				}
				sqlCommand.Parameters.Add("@ActivityDetails", SqlDbType.VarBinary, -1).Value = array2;
				sqlCommand.Parameters.Add("@WorkflowCompleted", SqlDbType.Bit).Value = workflowCompleted;
				sqlCommand.Parameters.Add("@WorkflowSuspended", SqlDbType.Bit).Value = workflowSuspended;
				sqlCommand.Parameters.Add("@WorkflowFaulting", SqlDbType.Bit).Value = workflowFaulting;
				sqlCommand.Parameters.Add("@WorkflowTerminated", SqlDbType.Bit).Value = workflowTerminated;
				sqlCommand.Parameters.Add("@WorkflowCanceled", SqlDbType.Bit).Value = workflowCanceled;
				sqlCommand.Parameters.Add("@UnlockInstance", SqlDbType.Bit).Value = unlockInstance;
				sqlCommand.Parameters.Add("@ProcessingId", SqlDbType.UniqueIdentifier).Value = workflow.ProcessingId;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@InternalState", SqlDbType.Int);
				sqlParameter2.Direction = ParameterDirection.Output;
				site.SqlSession.ExecuteNonQuery(sqlCommand);
				if (!DBNull.Value.Equals(sqlParameter2.Value))
				{
					num = (int)sqlParameter2.Value;
				}
				if (!DBNull.Value.Equals(sqlParameter.Value))
				{
					int num2 = (int)sqlParameter.Value;
					if (num2 != 0)
					{
						ULS.SendTraceTag(1878163U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Failed to persist workflow instance: {0} with error code: {1}, instance data size: {2}, internal state: {3}, processing id: {4}", new object[] { workflow.InstanceId, num2, array.Length, workflow.InternalState, workflow.ProcessingId });
					}
					else
					{
						ULS.SendTraceTag(1878164U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Successfully persisted workflow instance: {0} with error code: {1}, instance data size: {2}, internal state: {3}, processing id: {4}", new object[] { workflow.InstanceId, num2, array.Length, workflow.InternalState, workflow.ProcessingId });
					}
				}
			}
			catch (Exception ex)
			{
				workflow.LastRuntimeError = ex;
				ULS.SendTraceTag(926049906U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow Save Instance: {0}", new object[] { ex.ToString() });
				throw;
			}
			finally
			{
				sqlCommand.Dispose();
			}
			if (num != 0)
			{
				workflow.SetInternalState((SPWorkflowState)num);
			}
			workflow.SetInstanceData(array);
			if ((workflowFaulting || workflowTerminated) && workflow.LastRuntimeError != null && workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, false) != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					string text = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc", new object[0]), workflow.ParentAssociation.Name);
					string empty = string.Empty;
					ULS.SendTraceTag(959996982U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { workflow.LastRuntimeError.ToString() });
					workflow.CreateHistoryEvent(10, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", text, empty);
				});
			}
			if (workflowTerminated)
			{
				workflow.PendingEvents.DeleteAllUnhandled();
			}
			WorkflowTelemetryEntry telemetryEntry = workflow.TelemetryEntry;
			if (telemetryEntry != null)
			{
				telemetryEntry.WorkflowCompletionCode = num;
				telemetryEntry.NextScheduledRun = wakeupTime;
			}
			return true;
		}

		// Token: 0x0601733A RID: 95034 RVA: 0x008DB840 File Offset: 0x008D9A40
		internal void UnlockInstance(Guid instanceId)
		{
			SPWorkflow spworkflow = this.m_runningInstances[instanceId] as SPWorkflow;
			if (spworkflow == null)
			{
				return;
			}
			try
			{
				this.UnlockInstance(spworkflow, false);
			}
			finally
			{
				this.RemoveInstanceTracking(instanceId);
			}
		}

		// Token: 0x0601733B RID: 95035 RVA: 0x008DB88C File Offset: 0x008D9A8C
		private void UnlockInstance(SPWorkflow workflow, bool eventDeliveryFailed)
		{
			this.UnlockInstance(workflow, eventDeliveryFailed, -1);
		}

		// Token: 0x0601733C RID: 95036 RVA: 0x008DB898 File Offset: 0x008D9A98
		private void UnlockInstance(SPWorkflow workflow, bool eventDeliveryFailed, int newStatus)
		{
			if (workflow == null)
			{
				return;
			}
			if (workflow.IsLocked)
			{
				if (workflow.ParentList != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, workflow.ParentList.InternalName);
				}
				ULS.SendTraceTag(1878165U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling UnlockInstance for workflow instance: {0}, processing id: {1}, eventDeliveryFailed: {2}, newstatus: {3}", new object[] { workflow.InstanceId, workflow.ProcessingId, eventDeliveryFailed, newStatus });
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateListItemWorkflowLock(new Guid?(workflow.ParentWeb.Site.ID), new Guid?(workflow.InstanceId), new bool?(false), new Guid?(workflow.ProcessingId), new bool?(eventDeliveryFailed), new int?(newStatus)))
					{
						workflow.ParentWeb.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					}
				}
				catch
				{
				}
				workflow.SetInternalState(workflow.InternalState & ~SPWorkflowState.Locked);
			}
		}

		// Token: 0x0601733D RID: 95037 RVA: 0x008DBA4C File Offset: 0x008D9C4C
		public static void CancelWorkflow(SPWorkflow workflow)
		{
			if (workflow == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "workflow" }));
			}
			if (!workflow.Exists)
			{
				throw new ArgumentException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "workflow" }));
			}
			using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.CancelWorkflow"))
			{
				SPList parentList = workflow.ParentList;
				SPWeb web = workflow.ParentWeb;
				SPRequest request = web.Request;
				if (parentList != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				}
				request.CancelWorkflow(web.Url, (parentList == null) ? null : parentList.InternalName, workflow.InstanceId);
				if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, false) != null)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						string text = string.Format(SPResource.GetString("WFHistWorkflowCancelledDesc", new object[0]), workflow.ParentAssociation.Name, web.CurrentUser.Name);
						workflow.CreateHistoryEvent(3, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", text, "");
					});
				}
				SPWorkflowEventManager.FireWorkflowCompletedEvent(workflow, SPWorkflowEventCompletionType.ExternallyTerminated, web.CurrentUser.ID, null);
			}
		}

		// Token: 0x0601733E RID: 95038 RVA: 0x008DBBC4 File Offset: 0x008D9DC4
		private static void DeleteWorkflow(SPWorkflow workflow)
		{
			using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.DeleteWorkflow"))
			{
				try
				{
					SPSqlCommand spsqlCommand2;
					SPSqlCommand spsqlCommand = (spsqlCommand2 = SPStoredProceduresContent.proc_DropWorkflow(new Guid?(workflow.InstanceId), new Guid?(workflow.SiteId), new Guid?(workflow.WebId), new Guid?(workflow.ListId), new bool?(false)));
					try
					{
						if (!workflow.ParentWeb.Site.ContentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && spsqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
						{
							spsqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
						}
						spsqlCommand.CommandTimeout = 2000;
						workflow.ParentWeb.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					}
					finally
					{
						if (spsqlCommand2 != null)
						{
							((IDisposable)spsqlCommand2).Dispose();
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0601733F RID: 95039 RVA: 0x008DBCBC File Offset: 0x008D9EBC
		internal static void EnableDeclarativeWorkflows(SPSite site, bool fEnable)
		{
			if (!fEnable)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CancelDeclarativeWorkflows(new Guid?(site.ID)))
				{
					spsqlCommand.CommandTimeout = 1000;
					site.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_EnableDeclarativeWorkflowAssociations(new Guid?(site.ID), new int?(fEnable ? 1 : 0)))
			{
				site.SqlSession.ExecuteNonQuery(spsqlCommand2);
			}
		}

		// Token: 0x06017340 RID: 95040 RVA: 0x008DBD60 File Offset: 0x008D9F60
		internal bool WorkflowHasVisibleParentItem(SPWeb web, Guid InstanceId)
		{
			bool flag;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_WorkflowHasVisibleParentItem(new Guid?(web.Site.ID), new Guid?(InstanceId)))
				{
					web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					flag = spsqlCommand.ReturnValue != 0;
				}
			}
			return flag;
		}

		// Token: 0x06017341 RID: 95041 RVA: 0x008DBDEC File Offset: 0x008D9FEC
		internal static void LastUpdatedTimeForWorkflowTemplates(SPWeb web, out DateTime siteRootLastModified, out DateTime curWebLastModified, out int siteRootItemCount, out int curWebItemCount)
		{
			siteRootLastModified = DateTime.MinValue;
			curWebLastModified = DateTime.MinValue;
			siteRootItemCount = 0;
			curWebItemCount = 0;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				SqlParameter sqlParameter3;
				SqlParameter sqlParameter4;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWFTemplatesLastModifiedForWeb(new Guid?(web.Site.ID), new Guid?(web.ID), out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4))
				{
					web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (!DBNull.Value.Equals(sqlParameter.Value))
					{
						siteRootLastModified = (DateTime)sqlParameter.Value;
					}
					if (!DBNull.Value.Equals(sqlParameter2.Value))
					{
						curWebLastModified = (DateTime)sqlParameter2.Value;
					}
					if (!DBNull.Value.Equals(sqlParameter3.Value))
					{
						siteRootItemCount = (int)sqlParameter3.Value;
					}
					if (!DBNull.Value.Equals(sqlParameter4.Value))
					{
						curWebItemCount = (int)sqlParameter4.Value;
					}
				}
			}
		}

		// Token: 0x06017342 RID: 95042 RVA: 0x008DBF5C File Offset: 0x008DA15C
		internal void RunWorkflow(SPWorkflow originalWorkflow, SPWeb web, Guid workflowId, Collection<SPWorkflowEvent> events, SPWorkflowRunOptions runOptions)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflow workflow = null;
			using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.RunWorkflow"))
			{
				web.ValidateFormDigest();
				try
				{
					SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite superUserSite, SPWeb superUserWeb)
					{
						workflow = new SPWorkflow(superUserWeb, workflowId, true);
						this.RunWorkflowElev(workflow, events, (SPWorkflowRunOptionsInternal)runOptions);
					});
				}
				finally
				{
					if (originalWorkflow != null)
					{
						originalWorkflow.SetInternalState(workflow.InternalState);
						originalWorkflow.DirtyEventReceivers();
					}
				}
			}
		}

		// Token: 0x06017343 RID: 95043 RVA: 0x008DC010 File Offset: 0x008DA210
		internal void RunWorkflowElev(SPWorkflow workflow, Collection<SPWorkflowEvent> events, SPWorkflowRunOptionsInternal runOptions)
		{
			if (workflow == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPWorkflowUtility.ValidateRunOptions((int)runOptions))
			{
				throw new ArgumentException();
			}
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(workflow.ParentWeb.Site))
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			SPWorkflowAssociation parentAssociation = workflow.ParentAssociation;
			SPWorkflowHostService spworkflowHostService = null;
			SPWorkflowEngine spworkflowEngine = null;
			bool flag = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.IsStarting);
			bool flag2 = false;
			bool flag3 = Thread.CurrentThread.GetApartmentState() == ApartmentState.MTA;
			bool flag4 = true;
			if (!flag3)
			{
				ULS.SendTraceTag(946758520U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "RunWorkflow, cannot deliver events to STA thread");
			}
			bool flag5 = flag3 && parentAssociation.GloballyEnabled && !parentAssociation.MarkedForDelete && !parentAssociation.SiteOverQuota && !parentAssociation.SiteWriteLocked && !this.ShuttingDown && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.Asynchronous);
			if (flag && !flag5 && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.AllowThrottle))
			{
				ULS.SendTraceTag(946758521U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, unable to synchronously deliver start event via a manual start workflow for association {0}, try again.", new object[] { parentAssociation.Id });
				this.RemoveWorkflowFromListItem(workflow);
				if (parentAssociation.SiteOverQuota)
				{
					ULS.SendTraceTag(3540897U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Unable to synchronously start workflow because the site is over quota.");
					workflow.ParentWeb.Request.ThrowError(-2130575282);
				}
				if (parentAssociation.SiteWriteLocked)
				{
					ULS.SendTraceTag(3540898U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Unable to synchronously start workflow because the site is write locked.");
					workflow.ParentWeb.Request.ThrowError(-2130575258);
				}
				throw new OperationCanceledException(SPResource.GetString("StartWorkflowSyncDeliveryFailed", new object[0]));
			}
			if (parentAssociation.IsDeclarative && !workflow.ParentWeb.Site.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled", new object[0]));
			}
			if (!workflow.CanFetchInstanceData && flag5)
			{
				bool flag6 = events != null && events.Count == 1 && events[0].IsActivation;
				workflow = new SPWorkflow(workflow.ParentWeb, workflow.InstanceId, true);
				if (flag6)
				{
					workflow.InitForNewWorkflow(parentAssociation);
				}
			}
			try
			{
				if (parentAssociation.IsDeclarative && parentAssociation.BaseTemplate == null)
				{
					if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
					{
						ULS.SendTraceTag(3540899U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Failed to resume workflow instance {0} because the workflow definition was deleted.", new object[] { workflow.InstanceId });
						this.UnlockInstance(workflow, true, 3);
					}
					else
					{
						ULS.SendTraceTag(3540928U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Failed to start workflow instance {0} because the workflow definition was deleted.", new object[] { workflow.InstanceId });
						this.UnlockInstance(workflow, true, 1);
					}
					workflow.PendingEvents.DeleteAllUnhandled();
					throw new SPException(SPResource.GetString("WorkflowTemplateNotFound", new object[0]));
				}
				if ((workflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed || (workflow.InternalState & SPWorkflowState.Terminated) == SPWorkflowState.Terminated)
				{
					if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
					{
						ULS.SendTraceTag(1878166U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Unlocking instance: {0} with processing id: {1} because its internal state {2} is completed or terminated", new object[] { workflow.InstanceId, workflow.ProcessingId, workflow.InternalState });
						this.UnlockInstance(workflow, true);
					}
					workflow.PendingEvents.DeleteAllUnhandled();
				}
				else
				{
					flag5 &= workflow.HasInstanceData;
					if (events != null)
					{
						SPWorkflowRunOptionsInternal spworkflowRunOptionsInternal = runOptions;
						DateTime dateTime = DateTime.MinValue;
						if (flag5)
						{
							spworkflowRunOptionsInternal |= SPWorkflowRunOptionsInternal.ProcessNewEvents;
						}
						foreach (SPWorkflowEvent spworkflowEvent in events)
						{
							object[] array = null;
							if (spworkflowEvent.EventData != null)
							{
								array = new object[spworkflowEvent.EventData.Length];
								for (int i = 0; i < spworkflowEvent.EventData.Length; i++)
								{
									array[i] = null;
									if (spworkflowEvent.EventData[i] != null && !spworkflowEvent.EventData[i].GetType().IsSerializable)
									{
										array[i] = spworkflowEvent.EventData[i];
										spworkflowEvent.EventData[i] = null;
									}
								}
							}
							if (spworkflowEvent.WorkItem == null)
							{
								if (dateTime == DateTime.MinValue)
								{
									TimeSpan timeSpan = new TimeSpan(0, 0, 5);
									dateTime = workflow.ParentWeb.ServerNow.Subtract(timeSpan);
								}
								spworkflowEvent.WorkItem = workflow.PendingEvents.Enqueue(spworkflowEvent, dateTime, spworkflowRunOptionsInternal);
								ULS.SendTraceTag(1878167U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "In RunWorkflowElev(), Enqueued pending event of type {0}, work item id {1}, for instance: {2}", new object[]
								{
									spworkflowEvent.EventType,
									spworkflowEvent.WorkItem.Id,
									workflow.InstanceId
								});
							}
							if (array != null)
							{
								for (int j = 0; j < spworkflowEvent.EventData.Length; j++)
								{
									if (array[j] != null)
									{
										spworkflowEvent.EventData[j] = array[j];
									}
								}
							}
						}
					}
					if (flag5 && this.TrackCreatedInstance(workflow))
					{
						spworkflowEngine = this.GetEngine(parentAssociation);
						spworkflowHostService = this.GetService(parentAssociation, spworkflowEngine);
						try
						{
							try
							{
								bool flag7 = false;
								workflow.PendingEvents.BeginProcessing();
								ULS.SendTraceTag(1878168U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "In RunWorkflowElev(), begin processing events for instance: {0}", new object[] { workflow.InstanceId });
								if (events == null)
								{
									events = new Collection<SPWorkflowEvent>();
								}
								if (workflow.PendingEvents.Count != events.Count)
								{
									events.Clear();
									foreach (object obj in workflow.PendingEvents)
									{
										SPWorkflowEvent spworkflowEvent2 = (SPWorkflowEvent)obj;
										events.Add(spworkflowEvent2);
									}
								}
								if (events.Count > 0)
								{
									TimeSpan workflowTimeoutMinutes = workflow.ParentWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().WorkflowTimeoutMinutes;
									using (new WorflowTelemetryMonitoredScope(workflow))
									{
										flag7 = spworkflowEngine.RunWorkflow(spworkflowHostService, workflow, events, workflowTimeoutMinutes);
										SPReliabilityMonitorBase.WriteUsageTag(19994694U, "RunWorkflow Workflow 2010", null, default(Guid), null, null);
									}
								}
								if (!flag7)
								{
									SQM.DpIncrementOne(flag ? SQMDP.DATAID_WFLOWTHROTTLEDONSTART : SQMDP.DATAID_WFLOWTHROTTLEDONLOAD);
									try
									{
										if (workflow.ParentList != null)
										{
											ULS.SendTraceTag(959657586U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow: No pending events - possibly targeted for async delivery: List:{0} Item:{1} InstanceId:{2}", new object[]
											{
												workflow.ParentList.RootFolderUrl,
												workflow.ItemId,
												workflow.InstanceId.ToString("B")
											});
										}
										else
										{
											ULS.SendTraceTag(1919839347U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow: No pending events - possibly targeted for async delivery: InstanceId:{0}", new object[] { workflow.InstanceId.ToString("B") });
										}
									}
									catch
									{
									}
									if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
									{
										this.UnlockInstance(workflow, false, workflow.GetIStatus(0));
									}
								}
							}
							catch (Exception ex)
							{
								workflow.LastRuntimeError = ex;
								ULS.SendTraceTag(926049907U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "RunWorkflow: {0}", new object[] { ex.ToString() });
								flag4 = false;
								flag2 = flag && (workflow.InternalState & SPWorkflowState.NotStarted) != SPWorkflowState.None;
								throw;
							}
							goto IL_080D;
						}
						finally
						{
							this.UnlockInstance(workflow.InstanceId);
							workflow.PendingEvents.EndProcessing();
							if (flag2)
							{
								SPWorkflowManager.CancelWorkflow(workflow);
							}
						}
					}
					SQM.DpIncrementOne(flag ? SQMDP.DATAID_WFLOWTHROTTLEDONSTART : SQMDP.DATAID_WFLOWTHROTTLEDONLOAD);
					SPWorkflowPostponedEventType spworkflowPostponedEventType = (((workflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowPostponedEventType.Start : SPWorkflowPostponedEventType.Load);
					SPWorkflowEventManager.FireWorkflowPostponedEvent(workflow, spworkflowPostponedEventType);
					if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
					{
						this.UnlockInstance(workflow, false, workflow.GetIStatus(0));
					}
					workflow.PendingEvents.EndProcessing();
					IL_080D:;
				}
			}
			catch (Exception ex2)
			{
				workflow.LastRuntimeError = ex2;
				ULS.SendTraceTag(3213394U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow Exception: {0}", new object[] { ex2.ToString() });
				if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, false) != null)
				{
					string text = ((workflow.GetIStatus(0) == 0) ? "WFHistWorkflowFailedOnStartDesc" : "WFHistWorkflowFailedToRunDesc");
					string text2 = SPUtility.FormatStringForTextField(SPResource.GetString(text, new object[0]), parentAssociation.Name);
					string empty = string.Empty;
					ULS.SendTraceTag(959996984U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", new object[] { ex2.ToString() });
					workflow.CreateHistoryEvent(10, null, null, TimeSpan.MinValue, "", text2, empty);
				}
				if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
				{
					this.UnlockInstance(workflow, false);
				}
				workflow.PendingEvents.EndProcessing();
				if (flag4)
				{
					throw;
				}
			}
		}

		// Token: 0x06017344 RID: 95044 RVA: 0x008DC9DC File Offset: 0x008DABDC
		public void ModifyWorkflow(SPWorkflow workflow, SPWorkflowModification modification, string contextData)
		{
			if (workflow == null || modification == null)
			{
				throw new ArgumentNullException();
			}
			SPSecurableObject spsecurableObject = workflow.ParentList;
			if (spsecurableObject == null)
			{
				spsecurableObject = workflow.ParentWeb;
			}
			if (!spsecurableObject.DoesUserHavePermissions(SPBasePermissions.EditListItems) || (workflow.Author != workflow.ParentWeb.CurrentUser.ID && !spsecurableObject.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
			{
				throw new UnauthorizedAccessException();
			}
			if ((workflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed || (workflow.InternalState & SPWorkflowState.Terminated) == SPWorkflowState.Terminated || (workflow.InternalState & SPWorkflowState.Cancelled) == SPWorkflowState.Cancelled)
			{
				throw new ArgumentException(SPResource.GetString("ModifyWorkflowBadState", new object[0]));
			}
			if (workflow.Modifications[modification.Id] == null)
			{
				throw new ArgumentNullException();
			}
			Collection<SPWorkflowEvent> collection = new Collection<SPWorkflowEvent>();
			collection.Add(new SPWorkflowEvent
			{
				IsActivation = false,
				RunAsUserId = workflow.ParentWeb.CurrentUser.ID,
				EventType = typeof(IWorkflowModificationService).GUID,
				EventName = "OnWorkflowModified",
				EventData = new object[]
				{
					modification.Id,
					workflow.ParentWeb.CurrentUser.LoginName,
					contextData
				}
			});
			this.RunWorkflow(workflow, workflow.ParentWeb, workflow.InstanceId, collection, SPWorkflowRunOptions.Synchronous);
		}

		// Token: 0x06017345 RID: 95045 RVA: 0x008DCB2C File Offset: 0x008DAD2C
		public SPWorkflowCollection GetItemWorkflows(SPListItem item)
		{
			return this.GetItemWorkflows(item, null);
		}

		// Token: 0x06017346 RID: 95046 RVA: 0x008DCB38 File Offset: 0x008DAD38
		public SPWorkflowCollection GetItemWorkflows(SPListItem item, SPWorkflowFilter filter)
		{
			SPWorkflowState spworkflowState = SPWorkflowState.All;
			SPWorkflowState spworkflowState2 = SPWorkflowState.None;
			if (filter != null)
			{
				spworkflowState &= filter.InclusiveFilterStates;
				spworkflowState2 |= filter.ExclusiveFilterStates;
			}
			return new SPWorkflowCollection(item, spworkflowState, spworkflowState2);
		}

		// Token: 0x06017347 RID: 95047 RVA: 0x008DCB6C File Offset: 0x008DAD6C
		public int CountWorkflows(SPWorkflowTemplate template, SPSite site)
		{
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CountWorkflows(null, new Guid?(site.ID), new Guid?(template.Id)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (!sqlDataReader.Read())
					{
						num = 0;
					}
					else
					{
						num = sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x06017348 RID: 95048 RVA: 0x008DCBF8 File Offset: 0x008DADF8
		public int CountWorkflows(SPWorkflowAssociation association)
		{
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CountWorkflows(new Guid?(association.Id), new Guid?(association.ParentSite.ID), new Guid?(association.BaseId)))
			{
				using (SqlDataReader sqlDataReader = association.ParentSite.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (!sqlDataReader.Read())
					{
						num = 0;
					}
					else
					{
						num = sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x06017349 RID: 95049 RVA: 0x008DCC90 File Offset: 0x008DAE90
		public Dictionary<Guid, int> CountWorkflows(SPList list)
		{
			return this.CountWorkflows(list.ParentWeb, list.ID, DBNull.Value);
		}

		// Token: 0x0601734A RID: 95050 RVA: 0x008DCCB0 File Offset: 0x008DAEB0
		public Dictionary<Guid, int> CountWorkflows(SPContentType ct)
		{
			return this.CountWorkflows(ct.ParentWeb, DBNull.Value, ct.Id.ToByteArray());
		}

		// Token: 0x0601734B RID: 95051 RVA: 0x008DCCDC File Offset: 0x008DAEDC
		public Dictionary<Guid, int> CountWorkflows(SPWeb web)
		{
			return this.CountWorkflows(web, web.ID, DBNull.Value);
		}

		// Token: 0x0601734C RID: 95052 RVA: 0x008DCCF8 File Offset: 0x008DAEF8
		private Dictionary<Guid, int> CountWorkflows(SPWeb web, object listId, object ctId)
		{
			Dictionary<Guid, int> dictionary2;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_CountWorkflowsBatch");
					spsqlCommand.Parameters.AddWithValue("@SiteId", web.Site.ID);
					spsqlCommand.Parameters.AddWithValue("@WebId", web.ID);
					spsqlCommand.Parameters.AddWithValue("@ListId", listId);
					spsqlCommand.Parameters.AddWithValue("@ContentTypeId", ctId);
					spsqlCommand.Parameters.AddWithValue("@InternalState", SPWorkflowState.Running);
					using (SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(spsqlCommand))
					{
						Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
						while (sqlDataReader.Read())
						{
							dictionary[(Guid)sqlDataReader[0]] = (int)sqlDataReader[1];
						}
						dictionary2 = dictionary;
					}
				}
			}
			return dictionary2;
		}

		// Token: 0x0601734D RID: 95053 RVA: 0x008DCE2C File Offset: 0x008DB02C
		public SPWorkflowCollection GetItemActiveWorkflows(SPListItem item)
		{
			return new SPWorkflowCollection(item, SPWorkflowState.Running, SPWorkflowState.None);
		}

		// Token: 0x0601734E RID: 95054 RVA: 0x008DCE36 File Offset: 0x008DB036
		public SPWorkflowTaskCollection GetItemTasks(SPListItem item)
		{
			return this.GetItemTasks(item, null);
		}

		// Token: 0x0601734F RID: 95055 RVA: 0x008DCE40 File Offset: 0x008DB040
		public SPWorkflowTaskCollection GetItemTasks(SPListItem item, SPWorkflowFilter filter)
		{
			return new SPWorkflowTaskCollection(item, filter);
		}

		// Token: 0x06017350 RID: 95056 RVA: 0x008DCE49 File Offset: 0x008DB049
		public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, Guid workflowInstanceId)
		{
			return this.GetWorkflowTasks(item, workflowInstanceId, null);
		}

		// Token: 0x06017351 RID: 95057 RVA: 0x008DCE54 File Offset: 0x008DB054
		public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, Guid workflowInstanceId, SPWorkflowFilter filter)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflow spworkflow = new SPWorkflow(item.ParentList.ParentWeb, workflowInstanceId);
			return this.GetWorkflowTasks(item, spworkflow, filter);
		}

		// Token: 0x06017352 RID: 95058 RVA: 0x008DCE85 File Offset: 0x008DB085
		public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, SPWorkflow workflow)
		{
			return this.GetWorkflowTasks(item, workflow, null);
		}

		// Token: 0x06017353 RID: 95059 RVA: 0x008DCE90 File Offset: 0x008DB090
		public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, SPWorkflow workflow, SPWorkflowFilter filter)
		{
			return new SPWorkflowTaskCollection(workflow, filter);
		}

		// Token: 0x06017354 RID: 95060 RVA: 0x008DCE9C File Offset: 0x008DB09C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public int GetWorkflowAvailableRunCount(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (SPWebService.ContentService.WorkflowEventDeliveryThrottle == 0)
			{
				return int.MaxValue;
			}
			if (SPWebService.ContentService.WorkflowEventDeliveryThrottle < 0)
			{
				return 0;
			}
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetRunningWorkBatchCount(null, new Guid?(SPWorkflowGUIDs.WorkItemHostType)))
			{
				web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				num = Math.Max(SPWebService.ContentService.WorkflowEventDeliveryThrottle - spsqlCommand.ReturnValue, 0);
			}
			return num;
		}

		// Token: 0x06017355 RID: 95061 RVA: 0x008DCF40 File Offset: 0x008DB140
		private object LoadPluggableClass(string classname, string assembly, object[] parameters)
		{
			object obj = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					Assembly assembly2;
					if (assembly == null)
					{
						assembly2 = typeof(SPWorkflowManager).Assembly;
					}
					else
					{
						assembly2 = Assembly.Load(assembly);
					}
					obj = assembly2.CreateInstance(classname, false, BindingFlags.Default, null, parameters, CultureInfo.CurrentCulture, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926049909U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Load Workflow Class: {0}", new object[] { ex.ToString() });
				throw;
			}
			return obj;
		}

		// Token: 0x06017356 RID: 95062 RVA: 0x008DCFDC File Offset: 0x008DB1DC
		private SPWorkflowHostService GetService(SPWorkflowAssociation association, SPWorkflowEngine engine)
		{
			string hostServiceClass = association.TemplateIdSet.HostServiceClass;
			string hostServiceAssm = association.TemplateIdSet.HostServiceAssm;
			SPSite parentSite = association.ParentSite;
			SPWeb parentWeb = association.ParentWeb;
			SPWorkflowHostService spworkflowHostService = null;
			lock (this.SyncRoot)
			{
				spworkflowHostService = this.GetReentrantObject(Guid.Empty, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
				if (spworkflowHostService == null)
				{
					spworkflowHostService = this.GetReentrantObject(parentWeb.ID, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
				}
				if (spworkflowHostService == null)
				{
					spworkflowHostService = this.GetReentrantObject(parentSite.ID, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
				}
				if (spworkflowHostService == null)
				{
					spworkflowHostService = this.LoadPluggableClass(hostServiceClass, hostServiceAssm, new object[] { parentSite, parentWeb, this, engine }) as SPWorkflowHostService;
					Guid guid = ((parentWeb != null) ? parentWeb.ID : parentSite.ID);
					if (spworkflowHostService != null && spworkflowHostService.IsReentrant)
					{
						guid = (spworkflowHostService.IsGlobal ? Guid.Empty : guid);
						SPWorkflowHostService spworkflowHostService2 = this.GetReentrantObject(guid, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
						if (spworkflowHostService2 == null)
						{
							this.AddReentrantObject(guid, hostServiceClass + hostServiceAssm, spworkflowHostService);
						}
						else
						{
							spworkflowHostService = spworkflowHostService2;
						}
					}
				}
			}
			if (spworkflowHostService == null && !string.IsNullOrEmpty(hostServiceClass))
			{
				throw new NotSupportedException();
			}
			return spworkflowHostService;
		}

		// Token: 0x06017357 RID: 95063 RVA: 0x008DD154 File Offset: 0x008DB354
		private SPWorkflowEngine GetEngine(SPWorkflowAssociation association)
		{
			string engineClass = association.TemplateIdSet.EngineClass;
			string engineAssm = association.TemplateIdSet.EngineAssm;
			SPSite parentSite = association.ParentSite;
			SPWorkflowEngine spworkflowEngine = this.GetReentrantObject(Guid.Empty, engineClass + engineAssm) as SPWorkflowEngine;
			if (spworkflowEngine == null)
			{
				spworkflowEngine = this.GetReentrantObject(parentSite.ID, engineClass + engineAssm) as SPWorkflowEngine;
			}
			if (spworkflowEngine == null)
			{
				spworkflowEngine = this.LoadPluggableClass(engineClass, engineAssm, null) as SPWorkflowEngine;
				if (spworkflowEngine != null && spworkflowEngine.IsReentrant)
				{
					lock (this.SyncRoot)
					{
						Guid guid = (spworkflowEngine.IsGlobal ? Guid.Empty : parentSite.ID);
						SPWorkflowEngine spworkflowEngine2 = this.GetReentrantObject(guid, engineClass + engineAssm) as SPWorkflowEngine;
						if (spworkflowEngine2 == null)
						{
							this.AddReentrantObject(guid, engineClass + engineAssm, spworkflowEngine);
						}
						else
						{
							spworkflowEngine = spworkflowEngine2;
						}
					}
				}
			}
			if (spworkflowEngine == null)
			{
				throw new NotSupportedException();
			}
			return spworkflowEngine;
		}

		// Token: 0x06017358 RID: 95064 RVA: 0x008DD258 File Offset: 0x008DB458
		private void AddReentrantObject(Guid scopeId, string objId, object obj)
		{
			if (obj == null || this.m_disposed)
			{
				return;
			}
			if (this.m_scopedReentrantComponents == null)
			{
				lock (this.SyncRoot)
				{
					if (this.m_scopedReentrantComponents == null)
					{
						this.m_scopedReentrantComponents = new HybridDictionary();
					}
				}
			}
			lock (this.m_scopedReentrantComponents.SyncRoot)
			{
				SPWorkflowReentrantObjects spworkflowReentrantObjects = this.m_scopedReentrantComponents[scopeId] as SPWorkflowReentrantObjects;
				if (spworkflowReentrantObjects == null)
				{
					spworkflowReentrantObjects = new SPWorkflowReentrantObjects();
					this.m_scopedReentrantComponents.Add(scopeId, spworkflowReentrantObjects);
				}
				spworkflowReentrantObjects.AddReentrantObject(objId, obj);
			}
		}

		// Token: 0x06017359 RID: 95065 RVA: 0x008DD328 File Offset: 0x008DB528
		private object GetReentrantObject(Guid scopeId, string objId)
		{
			object obj = null;
			if (this.m_scopedReentrantComponents != null)
			{
				lock (this.m_scopedReentrantComponents.SyncRoot)
				{
					SPWorkflowReentrantObjects spworkflowReentrantObjects = (SPWorkflowReentrantObjects)this.m_scopedReentrantComponents[scopeId];
					if (spworkflowReentrantObjects != null)
					{
						obj = spworkflowReentrantObjects.GetReentrantObject(objId);
					}
				}
			}
			return obj;
		}

		// Token: 0x0601735A RID: 95066 RVA: 0x008DD394 File Offset: 0x008DB594
		internal static void CheckTrackHttpContextWorkflow(SPWorkflowInstance workflowInstance)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				lock (SPGlobal.WorkflowManager.SyncRoot)
				{
					ArrayList arrayList = httpContext.Items["Microsoft.SharePoint.Workflow.Workflows"] as ArrayList;
					if (arrayList == null && !httpContext.Items.Contains("Microsoft.SharePoint.Workflow.Dehydrating"))
					{
						arrayList = new ArrayList(1);
						httpContext.Items.Add("Microsoft.SharePoint.Workflow.Workflows", arrayList);
					}
					if (arrayList != null)
					{
						arrayList.Add(workflowInstance);
					}
				}
			}
		}

		// Token: 0x0601735B RID: 95067 RVA: 0x008DD42C File Offset: 0x008DB62C
		internal static void CheckReleaseHttpContextWorkflow(SPWorkflowInstance workflowInstance)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				lock (SPGlobal.WorkflowManager.SyncRoot)
				{
					if (httpContext.Items.Contains("Microsoft.SharePoint.Workflow.Dehydrating"))
					{
						ArrayList arrayList = httpContext.Items["Microsoft.SharePoint.Workflow.Workflows"] as ArrayList;
						if (arrayList != null)
						{
							arrayList.Remove(workflowInstance);
						}
					}
				}
			}
		}

		// Token: 0x0601735C RID: 95068 RVA: 0x008DD4A8 File Offset: 0x008DB6A8
		internal void ForceDehydrateHttpContextWorkflows(HttpContext context)
		{
			if (context != null)
			{
				ArrayList arrayList = null;
				lock (this.SyncRoot)
				{
					arrayList = context.Items["Microsoft.SharePoint.Workflow.Workflows"] as ArrayList;
					context.Items["Microsoft.SharePoint.Workflow.Workflows"] = null;
					context.Items.Add("Microsoft.SharePoint.Workflow.Dehydrating", true);
				}
				if (arrayList != null && arrayList.Count > 0)
				{
					int num = 0;
					WaitHandle[] array = new WaitHandle[arrayList.Count];
					foreach (object obj in arrayList)
					{
						SPWorkflowInstance spworkflowInstance = (SPWorkflowInstance)obj;
						try
						{
							array[num++] = spworkflowInstance.Dehydrate();
						}
						catch
						{
						}
					}
					TimeSpan timeSpan = new TimeSpan(0, 5, 0);
					WaitHandle.WaitAll(array, timeSpan, false);
				}
			}
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x0601735D RID: 95069 RVA: 0x008DD5BC File Offset: 0x008DB7BC
		// (remove) Token: 0x0601735E RID: 95070 RVA: 0x008DD5F4 File Offset: 0x008DB7F4
		internal event SPWorkflowManager.StopHandler OnStop;

		// Token: 0x17006EF2 RID: 28402
		// (get) Token: 0x0601735F RID: 95071 RVA: 0x008DD629 File Offset: 0x008DB829
		public bool ShuttingDown
		{
			get
			{
				return this.m_shuttingDown || this.m_disposed;
			}
		}

		// Token: 0x06017360 RID: 95072 RVA: 0x008DD63B File Offset: 0x008DB83B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected virtual void Dispose(bool disposing)
		{
			if (HttpContext.Current != null || this.m_isIIS || this.m_isSPTimer)
			{
				return;
			}
			this.DoDispose(disposing);
		}

		// Token: 0x06017361 RID: 95073 RVA: 0x008DD65C File Offset: 0x008DB85C
		private void DoDispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				TimeSpan timeSpan = new TimeSpan(0, 2, 0);
				SPEventManager.WaitForPostEvents(timeSpan);
				this.m_shuttingDown = true;
				if (this.OnStop != null)
				{
					this.OnStop(timeSpan);
					SPEventManager.WaitForPostEvents(timeSpan);
				}
				bool flag = false;
				lock (this.SyncRoot)
				{
					if (!this.m_disposed)
					{
						flag = !this.m_disposed;
						this.m_disposed = true;
						SPGlobal.WorkflowManager = null;
					}
				}
				if (flag)
				{
					if (this.m_scopedReentrantComponents != null)
					{
						lock (this.m_scopedReentrantComponents.SyncRoot)
						{
							foreach (object obj in this.m_scopedReentrantComponents)
							{
								IDisposable disposable = ((DictionaryEntry)obj).Value as IDisposable;
								if (disposable != null)
								{
									try
									{
										disposable.Dispose();
									}
									catch
									{
									}
								}
							}
						}
						this.m_scopedReentrantComponents = null;
					}
					lock (SPWorkflowManager._wfConfigTempMap)
					{
						foreach (string text in SPWorkflowManager._wfConfigTempMap.Values)
						{
							global::System.IO.File.Delete(text);
						}
						SPWorkflowManager._wfConfigTempMap.Clear();
					}
					if (disposing)
					{
						GC.SuppressFinalize(this);
					}
				}
			}
		}

		// Token: 0x17006EF3 RID: 28403
		// (get) Token: 0x06017362 RID: 95074 RVA: 0x008DD820 File Offset: 0x008DBA20
		private object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06017363 RID: 95075 RVA: 0x008DD823 File Offset: 0x008DBA23
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06017364 RID: 95076 RVA: 0x008DD9EC File Offset: 0x008DBBEC
		internal static void AddAutoStartToList(SPList list, bool bCreate, bool bChange)
		{
			SPSite superUserSite = null;
			SPWeb superUserWeb = null;
			SPList superUserList = null;
			try
			{
				SPUtility.ValidateFormDigest();
				Guid webId = list.ParentWeb.ID;
				Guid siteId = list.ParentWeb.Site.ID;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					superUserSite = new SPSite(siteId, list.ParentWeb.Site.Zone);
					superUserWeb = superUserSite.OpenWeb(webId);
					superUserList = superUserWeb.Lists[list.ID];
					if (bCreate)
					{
						SPWorkflowManager.CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemAdded, null, string.Empty);
						if (superUserList.BaseType == SPBaseType.DocumentLibrary)
						{
							SPWorkflowManager.CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemCheckedIn, null, string.Empty);
						}
					}
					if (bChange || bCreate)
					{
						SPWorkflowManager.CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemUpdated, null, string.Empty);
					}
					if (bChange && !bCreate && superUserList.BaseType == SPBaseType.DocumentLibrary)
					{
						SPWorkflowManager.CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemFileMoved, null, string.Empty);
						SPWorkflowManager.CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemCheckedIn, null, string.Empty);
					}
				});
			}
			finally
			{
				if (superUserWeb != null)
				{
					superUserWeb.Dispose();
				}
				if (superUserSite != null)
				{
					superUserSite.Dispose();
				}
			}
		}

		// Token: 0x06017365 RID: 95077 RVA: 0x008DDAB8 File Offset: 0x008DBCB8
		internal static void CreateListSubscription(SPList listElev, Type handlerClass, SPEventReceiverType rt, string filter, string strData)
		{
			int num = 0;
			foreach (object obj in listElev.EventReceivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				if (rt == speventReceiverDefinition.Type && speventReceiverDefinition.Class == handlerClass.FullName)
				{
					num = ((num < speventReceiverDefinition.SequenceNumber) ? speventReceiverDefinition.SequenceNumber : num);
					if (speventReceiverDefinition.Data == strData)
					{
						return;
					}
				}
			}
			SPEventReceiverDefinition speventReceiverDefinition2 = listElev.EventReceivers.Add();
			speventReceiverDefinition2.SequenceNumber = num + 1;
			speventReceiverDefinition2.Type = rt;
			speventReceiverDefinition2.Assembly = handlerClass.Assembly.FullName.ToString();
			speventReceiverDefinition2.Class = handlerClass.FullName;
			speventReceiverDefinition2.Data = strData;
			speventReceiverDefinition2.Filter = filter;
			speventReceiverDefinition2.Update();
			listElev.Lists.SetListsStateAsDirty();
		}

		// Token: 0x06017366 RID: 95078 RVA: 0x008DDBB0 File Offset: 0x008DBDB0
		private static string GetTempConfigFile(SPSite site)
		{
			if (site.WebApplication == null || site.WebApplication.WorkflowConfigurationSettings == null)
			{
				ULS.SendTraceTag(1718773561U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow could not be run because SPWebApplication.UpdateWorkflowConfigurationSettings was not previously called, and the Web Application service has been disabled on this server.  Call UpdateWorkflowConfigurationSettings or turn on the Web Application service for this server.");
				return null;
			}
			string text;
			lock (SPWorkflowManager._wfConfigTempMap)
			{
				if (SPWorkflowManager._wfConfigTempMap.TryGetValue(site.ID, out text))
				{
					return text;
				}
			}
			text = string.Format(CultureInfo.InvariantCulture, "{0:B}-{1}-{2:B}.config", new object[]
			{
				site.ID,
				site.Zone,
				Guid.NewGuid()
			});
			string text2 = Path.GetTempPath() + "\\" + text;
			using (FileStream fileStream = new FileStream(text2, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
				{
					streamWriter.Write(site.WebApplication.WorkflowConfigurationSettings);
					streamWriter.Flush();
					fileStream.SetLength(fileStream.Position);
				}
			}
			lock (SPWorkflowManager._wfConfigTempMap)
			{
				SPWorkflowManager._wfConfigTempMap[site.ID] = text2;
			}
			return text2;
		}

		// Token: 0x06017367 RID: 95079 RVA: 0x008DDD40 File Offset: 0x008DBF40
		private static bool IsConfigForSite(SPSite site)
		{
			if (site == null)
			{
				return false;
			}
			if (site.WebApplication != null)
			{
				SPIisSettings spiisSettings = site.WebApplication.IisSettings[SPUrlZone.Default];
				if (spiisSettings != null)
				{
					return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile == spiisSettings.Path.ToString() + SPWebApplication.WEB_CONFIG_NAME;
				}
			}
			return false;
		}

		// Token: 0x06017368 RID: 95080 RVA: 0x008DDDA0 File Offset: 0x008DBFA0
		internal static string GetWorkflowConfigurationFile(SPSite site, bool allowCreate)
		{
			if (SPWorkflowManager.IsConfigForSite(site))
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
			string text = SPAssemblyLoader.FindConfigPath(site);
			if (!string.IsNullOrEmpty(text) && global::System.IO.File.Exists(text))
			{
				return text;
			}
			if (!allowCreate)
			{
				return null;
			}
			return SPWorkflowManager.GetTempConfigFile(site);
		}

		// Token: 0x06017369 RID: 95081 RVA: 0x008DDDEC File Offset: 0x008DBFEC
		internal static ConfigurationSection GetWorkflowConfurationSection(SPSite site, string section)
		{
			if (SPWorkflowManager.IsConfigForSite(site))
			{
				return ConfigurationManager.GetSection(section) as ConfigurationSection;
			}
			string workflowConfigurationFile = SPWorkflowManager.GetWorkflowConfigurationFile(site, true);
			if (string.IsNullOrEmpty(workflowConfigurationFile))
			{
				return null;
			}
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
			{
				ExeConfigFilename = workflowConfigurationFile
			}, ConfigurationUserLevel.None);
			return configuration.GetSection(section);
		}

		// Token: 0x0601736A RID: 95082 RVA: 0x008DDE3C File Offset: 0x008DC03C
		internal static List<AuthorizedType> GetAuthorizedTypesNoSite(string section)
		{
			List<AuthorizedType> list = null;
			IDictionary dictionary = ConfigurationManager.GetSection(section) as IDictionary;
			if (dictionary != null)
			{
				list = dictionary["v4.0"] as List<AuthorizedType>;
			}
			return list;
		}

		// Token: 0x0601736B RID: 95083 RVA: 0x008DDE6C File Offset: 0x008DC06C
		internal static List<AuthorizedType> GetAuthorizedTypes(SPSite site, string section)
		{
			if (SPWorkflowManager.IsConfigForSite(site))
			{
				return SPWorkflowManager.GetAuthorizedTypesNoSite(section);
			}
			string workflowConfigurationFile = SPWorkflowManager.GetWorkflowConfigurationFile(site, true);
			if (workflowConfigurationFile == null)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			List<AuthorizedType> list = new List<AuthorizedType>();
			if (string.IsNullOrEmpty(workflowConfigurationFile))
			{
				return list;
			}
			using (XmlTextReader xmlTextReader = new XmlTextReader(workflowConfigurationFile))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/" + section + "/targetFx[@version='v4.0']");
			XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
			XmlAttributes xmlAttributes = new XmlAttributes();
			xmlAttributes.XmlRoot = new XmlRootAttribute("authorizedType");
			xmlAttributeOverrides.Add(typeof(AuthorizedType), xmlAttributes);
			if (xmlNode != null)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(AuthorizedType), xmlAttributeOverrides);
				foreach (object obj in xmlNode.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					AuthorizedType authorizedType = xmlSerializer.Deserialize(new XmlNodeReader(xmlNode2)) as AuthorizedType;
					if (authorizedType != null)
					{
						list.Add(authorizedType);
					}
				}
			}
			return list;
		}

		// Token: 0x0400F058 RID: 61528
		private const string c_supportedWorkflowVersion = "v4.0";

		// Token: 0x0400F059 RID: 61529
		internal const string Workflow_Recursion_Detection_Key = "WorkflowCreationPath";

		// Token: 0x0400F05A RID: 61530
		internal const string Workflow_Change_Recursion_Detection_Key = "WorkflowChangePath";

		// Token: 0x0400F05B RID: 61531
		internal const int Workflow_Recursion_Max = 20000;

		// Token: 0x0400F05C RID: 61532
		private bool m_disposed;

		// Token: 0x0400F05D RID: 61533
		private bool m_shuttingDown;

		// Token: 0x0400F05E RID: 61534
		private readonly bool m_isIIS = Application.ProductName == "Internet Information Services";

		// Token: 0x0400F05F RID: 61535
		private readonly bool m_isSPTimer = Application.ProductName == "Microsoft SharePoint Foundation";

		// Token: 0x0400F060 RID: 61536
		private bool m_assumeStandAloneExe;

		// Token: 0x0400F061 RID: 61537
		private Hashtable m_runningInstances = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400F062 RID: 61538
		private static Hashtable _noCodeTemplates = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400F063 RID: 61539
		private static Hashtable _noCodeCacheUpdated = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400F065 RID: 61541
		private static SPVolatileCache<Guid, string> _wfConfigTempMap = new SPVolatileCache<Guid, string>();

		// Token: 0x0400F066 RID: 61542
		private HybridDictionary m_scopedReentrantComponents;

		// Token: 0x02002502 RID: 9474
		// (Invoke) Token: 0x0601736E RID: 95086
		private delegate bool TemplateMatchOnGuid(Guid doclibId, int itemId, SPWorkflowTemplate template);

		// Token: 0x02002503 RID: 9475
		internal static class LockObjects
		{
			// Token: 0x06017371 RID: 95089 RVA: 0x008DDFD8 File Offset: 0x008DC1D8
			internal static object ObjForString(string str, out bool bCreated)
			{
				bCreated = false;
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (SPWorkflowManager.LockObjects.ht == null)
					{
						SPWorkflowManager.LockObjects.ht = new Hashtable();
					}
				}
				object obj = null;
				lock (SPWorkflowManager.LockObjects.ht.SyncRoot)
				{
					obj = SPWorkflowManager.LockObjects.ht[str];
					if (obj == null)
					{
						bCreated = true;
						obj = DateTime.UtcNow;
						SPWorkflowManager.LockObjects.ht[str] = obj;
					}
				}
				return obj;
			}

			// Token: 0x06017372 RID: 95090 RVA: 0x008DE074 File Offset: 0x008DC274
			internal static object ObjForString(string str)
			{
				bool flag = false;
				return SPWorkflowManager.LockObjects.ObjForString(str, out flag);
			}

			// Token: 0x0400F067 RID: 61543
			private static Hashtable ht;
		}

		// Token: 0x02002504 RID: 9476
		// (Invoke) Token: 0x06017374 RID: 95092
		internal delegate bool StopHandler(TimeSpan timeout);
	}
}
