using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Applications.HierarchyTasksList;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003324 RID: 13092
	internal sealed class SPHierarchyTasksListUpgradeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EBC RID: 40636
		// (get) Token: 0x0601EBCE RID: 125902 RVA: 0x00A93B74 File Offset: 0x00A91D74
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

		// Token: 0x0601EBCF RID: 125903 RVA: 0x00A93B98 File Offset: 0x00A91D98
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("TouchCheckmarkField"))
			{
				this.Log.InfoTag(2459418U, "Begin TouchCheckmarkField() [SPWeb Url=" + spweb.Url + "]");
				this.TouchCheckmarkField(spweb, feature);
				this.Log.InfoTag(2459419U, "End TouchCheckmarkField()");
			}
			if (upgradeActionName.Equals("UpdateContentType"))
			{
				this.Log.InfoTag(2459420U, "Begin UpdateContentType() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateContentType(spweb, feature);
				this.Log.InfoTag(2459421U, "End UpdateContentType()");
			}
			if (upgradeActionName.Equals("PinnedItemsField"))
			{
				this.Log.InfoTag(2459422U, "Begin PinnedItemsField() [SPWeb Url=" + spweb.Url + "]");
				this.PinnedItemsField(spweb, feature);
				this.Log.InfoTag(2459423U, "End PinnedItemsField()");
			}
			if (upgradeActionName.Equals("UpdateEventReceivers"))
			{
				this.Log.InfoTag(2459424U, "Begin UpdateEventReceivers() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateEventReceivers(spweb, feature);
				this.Log.InfoTag(2459425U, "End UpdateEventReceivers()");
			}
			if (upgradeActionName.Equals("UpdateMobileViews"))
			{
				this.Log.InfoTag(2459426U, "Begin UpdateMobileViews() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateMobileViews(spweb, feature);
				this.Log.InfoTag(2459427U, "End UpdateMobileViews()");
			}
			if (upgradeActionName.Equals("UpdateOOBViews"))
			{
				this.Log.InfoTag(2459456U, "Begin UpdateOOBViews() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateOOBViews(spweb, feature);
				this.Log.InfoTag(2459457U, "End UpdateOOBViews()");
			}
			if (upgradeActionName.Equals("UpdateCalendarView"))
			{
				this.Log.InfoTag(2459458U, "Begin UpdateCalendarView() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateCalendarView(spweb, feature);
				this.Log.InfoTag(2459459U, "End UpdateCalendarView()");
			}
			if (upgradeActionName.Equals("UpdateOOBViewsForTimeline"))
			{
				this.Log.InfoTag(2459460U, "Begin UpdateOOBViewsForTimeline() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateOOBViewsForTimeline(spweb, feature);
				this.Log.InfoTag(2459461U, "End UpdateOOBViewsForTimeline()");
			}
			if (upgradeActionName.Equals("AddPreviouslyAssignedTo"))
			{
				this.Log.InfoTag(2459462U, "Begin AddPreviouslyAssignedTo() [SPWeb Url=" + spweb.Url + "]");
				this.AddPreviouslyAssignedTo(spweb, feature);
				this.Log.InfoTag(2459463U, "End AddPreviouslyAssignedTo()");
			}
			if (upgradeActionName.Equals("UpdateDatesToBeFriendly"))
			{
				this.Log.InfoTag(2459464U, "Begin UpdateDatesToBeFriendly() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateDatesToBeFriendly(spweb, feature);
				this.Log.InfoTag(2459465U, "End UpdateDatesToBeFriendly()");
			}
			if (upgradeActionName.Equals("ChangeTitleDisplayNameAndUpdateNotesField"))
			{
				this.Log.InfoTag(2459466U, "Begin ChangeTitleDisplayNameAndUpdateNotesField() [SPWeb Url=" + spweb.Url + "]");
				this.ChangeTitleDisplayNameAndUpdateNotesField(spweb, feature);
				this.Log.InfoTag(2459467U, "End ChangeTitleDisplayNameAndUpdateNotesField()");
			}
			if (upgradeActionName.Equals("RemoveSortOnMyTasks"))
			{
				this.Log.InfoTag(2459468U, "Begin RemoveSortOnMyTasks() [SPWeb Url=" + spweb.Url + "]");
				this.RemoveSortOnMyTasks(spweb, feature);
				this.Log.InfoTag(2459469U, "End RemoveSortOnMyTasks()");
			}
			if (upgradeActionName.Equals("UpdateViewsForParentIDAndCompletedStrikethrough"))
			{
				this.Log.InfoTag(2459470U, "Begin UpdateViewsForParentIDAndCompletedStrikethrough() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateViewsForParentIDAndCompletedStrikethrough(spweb, feature);
				this.Log.InfoTag(2459471U, "End UpdateViewsForParentIDAndCompletedStrikethrough()");
			}
			if (upgradeActionName.Equals("RemoveCalloutMenuAttribute"))
			{
				this.Log.InfoTag(2459472U, "Begin RemoveCalloutMenuAttribute() [SPWeb Url=" + spweb.Url + "]");
				this.RemoveCalloutMenuAttribute(spweb, feature);
				this.Log.InfoTag(2459473U, "End RemoveCalloutMenuAttribute()");
			}
			if (upgradeActionName.Equals("UpdateJSLinkAttributes"))
			{
				this.Log.InfoTag(2459474U, "Begin UpdateJSLinkAttributes() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateJSLinkAttributes(spweb, feature);
				this.Log.InfoTag(2459475U, "End UpdateJSLinkAttributes()");
			}
			if (upgradeActionName.Equals("AddSiteEvents"))
			{
				this.Log.InfoTag(2471887U, "Begin AddSiteEvents() [SPWeb Url=" + spweb.Url + "]");
				SPHierarchyTasksListUpgradeFeatureReceiver.AddSiteEvents(spweb);
				this.Log.InfoTag(2471888U, "End AddSiteEvents()");
			}
			if (upgradeActionName.Equals("RemoveDescription"))
			{
				this.Log.InfoTag(2478920U, "Begin RemoveDescription() [SPWeb Url=" + spweb.Url + "]");
				this.RemoveDescription(spweb, feature);
				this.Log.InfoTag(2478921U, "End RemoveDescription()");
			}
			if (upgradeActionName.Equals("UpdateAssignedToMeView"))
			{
				this.Log.InfoTag(2650249U, "Begin UpdateAssignedToMeView() [SPWeb Url=" + spweb.Url + "]");
				this.UpdateAssignedToMeView(spweb, feature);
				this.Log.InfoTag(2650250U, "End UpdateAssignedToMeView()");
			}
		}

		// Token: 0x0601EBD0 RID: 125904 RVA: 0x00A94162 File Offset: 0x00A92362
		private static void AddSiteEvents(SPWeb web)
		{
			SPHierarchyTaskListFeatureReceiver.AddListEvents(web);
		}

		// Token: 0x0601EBD1 RID: 125905 RVA: 0x00A9416C File Offset: 0x00A9236C
		private void UpdateMobileViews(SPWeb web, SPFeature feature)
		{
			List<SPView> list = new List<SPView>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					foreach (object obj2 in splist.Views)
					{
						SPView spview = (SPView)obj2;
						bool flag = false;
						if (spview.Type == "HTML")
						{
							if (!spview.MobileView)
							{
								spview.MobileView = true;
								flag = true;
							}
							if (Path.GetFileName(spview.Url) == "AllItems.aspx" && !spview.MobileDefaultView)
							{
								spview.MobileDefaultView = true;
								flag = true;
							}
							else if (spview.MobileDefaultView)
							{
								spview.MobileDefaultView = false;
								flag = true;
							}
						}
						else if (spview.Type == "CALENDAR")
						{
							if (spview.MobileDefaultView || spview.MobileView)
							{
								spview.MobileView = false;
								spview.MobileDefaultView = false;
								flag = true;
							}
						}
						else if (spview.MobileDefaultView)
						{
							spview.MobileDefaultView = false;
							flag = true;
						}
						if (flag)
						{
							list.Add(spview);
						}
					}
				}
			}
			foreach (SPView spview2 in list)
			{
				spview2.Update();
			}
		}

		// Token: 0x17009EBD RID: 40637
		// (get) Token: 0x0601EBD2 RID: 125906 RVA: 0x00A9434C File Offset: 0x00A9254C
		private XmlDocument SchemaXml
		{
			get
			{
				if (this.m_schemaXml == null)
				{
					string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\hierarchytaskslist\\hierarchy\\", 15);
					string text = Path.Combine(versionedGenericSetupPath, "schema.xml");
					this.m_schemaXml = new XmlDocument();
					using (XmlReader xmlReader = XmlReader.Create(text))
					{
						this.m_schemaXml.Load(xmlReader);
					}
				}
				return this.m_schemaXml;
			}
		}

		// Token: 0x0601EBD3 RID: 125907 RVA: 0x00A943BC File Offset: 0x00A925BC
		private void ForEachMatchingList(SPWeb web, SPFeature feature, SPHierarchyTasksListUpgradeFeatureReceiver.ForEachListFunctor fnOnEachList)
		{
			List<SPList> list = new List<SPList>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					list.Add(splist);
				}
			}
			foreach (SPList splist2 in list)
			{
				fnOnEachList(splist2);
			}
		}

		// Token: 0x0601EBD4 RID: 125908 RVA: 0x00A94470 File Offset: 0x00A92670
		private void ForEachView(SPList list, SPHierarchyTasksListUpgradeFeatureReceiver.ForEachViewFunctor fnOnEachView)
		{
			try
			{
				List<SPView> list2 = new List<SPView>();
				foreach (object obj in list.Views)
				{
					SPView spview = (SPView)obj;
					list2.Add(spview);
				}
				foreach (SPView spview2 in list2)
				{
					fnOnEachView(spview2);
				}
			}
			catch (Exception ex)
			{
				this.Log.WarningTag(4030613U, "Not able to access views on the list.  Skip it. [Error={0}]", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601EBD5 RID: 125909 RVA: 0x00A9456C File Offset: 0x00A9276C
		private void ForEveryViewOnMatchingLists(SPWeb web, SPFeature feature, SPHierarchyTasksListUpgradeFeatureReceiver.ForEachViewFunctor fnOnEachView)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				this.ForEachView(list, fnOnEachView);
			});
		}

		// Token: 0x0601EBD6 RID: 125910 RVA: 0x00A945A1 File Offset: 0x00A927A1
		private void UpdateOOBViews(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, new SPHierarchyTasksListUpgradeFeatureReceiver.ForEachListFunctor(this.UpdateAllViews));
		}

		// Token: 0x0601EBD7 RID: 125911 RVA: 0x00A945B7 File Offset: 0x00A927B7
		private void UpdateOOBViewsForTimeline(SPWeb web, SPFeature feature)
		{
			this.ForEveryViewOnMatchingLists(web, feature, new SPHierarchyTasksListUpgradeFeatureReceiver.ForEachViewFunctor(this.AddTimelineViewDataToViews));
		}

		// Token: 0x0601EBD8 RID: 125912 RVA: 0x00A945D0 File Offset: 0x00A927D0
		private void AddTimelineViewDataToViews(SPView view)
		{
			if (view.Type == "HTML" || view.Type == "GANTT")
			{
				string text = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[] { Path.GetFileName(view.Url) });
				XmlElement xmlElement = this.SchemaXml.SelectSingleNode(text) as XmlElement;
				if (xmlElement == null)
				{
					return;
				}
				this.EnsureTimelineViewDataOnView(view, xmlElement);
			}
		}

		// Token: 0x0601EBD9 RID: 125913 RVA: 0x00A94648 File Offset: 0x00A92848
		private void EnsureTimelineViewDataOnView(SPView view, XmlElement curView)
		{
			this.Log.InfoTag(2459476U, "Entering EnsureTimelineViewDataOnView for view {0} on list {1}", new object[]
			{
				view.Title,
				view.ParentList.Title
			});
			string viewData = view.ViewData;
			string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}[@{2} ='{3}']", new object[] { "ViewData", "FieldRef", "Type", "TimelineDueDate" });
			XmlElement xmlElement = curView.SelectSingleNode(text) as XmlElement;
			if (xmlElement != null && !string.IsNullOrEmpty(xmlElement.GetAttribute("Name")) && !viewData.Contains("TimelineDueDate"))
			{
				view.ViewData = string.Format(CultureInfo.InvariantCulture, "{0}<{1} {2}=\"{3}\" {4}=\"{5}\" />", new object[]
				{
					viewData,
					"FieldRef",
					"Name",
					xmlElement.GetAttribute("Name"),
					"Type",
					"TimelineDueDate"
				});
				view.Update();
			}
			this.Log.InfoTag(2459477U, "Leaving EnsureTimelineViewDataOnView for view {0} on list {1}", new object[]
			{
				view.Title,
				view.ParentList.Title
			});
		}

		// Token: 0x0601EBDA RID: 125914 RVA: 0x00A94792 File Offset: 0x00A92992
		private void TouchCheckmarkField(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, new SPHierarchyTasksListUpgradeFeatureReceiver.ForEachListFunctor(this.UpdateCheckmarkFormulaOnList));
		}

		// Token: 0x0601EBDB RID: 125915 RVA: 0x00A947A8 File Offset: 0x00A929A8
		private void UpdateCheckmarkFormulaOnList(SPList list)
		{
			Guid[] array = new Guid[] { SPBuiltInFieldId.Checkmark };
			foreach (Guid guid in array)
			{
				if (list.Fields.Contains(guid))
				{
					SPField fieldById = list.Fields.GetFieldById(guid, true);
					SPFieldCalculated spfieldCalculated = fieldById as SPFieldCalculated;
					if (spfieldCalculated != null)
					{
						spfieldCalculated.Formula = spfieldCalculated.Formula;
						spfieldCalculated.Update();
					}
				}
			}
		}

		// Token: 0x0601EBDC RID: 125916 RVA: 0x00A94830 File Offset: 0x00A92A30
		private void UpdateColumns(SPList list, List<Guid> fieldsToEnsure)
		{
			this.Log.InfoTag(2459478U, "Entering UpdateColumns for list {0}", new object[] { list.Title });
			foreach (Guid guid in fieldsToEnsure)
			{
				if (!list.Fields.Contains(guid))
				{
					this.Log.InfoTag(2459479U, "List {0} doesn't yet contain the {1} field", new object[] { list.Title, guid });
					if (list.ParentWeb.AvailableFields.Contains(guid))
					{
						SPField fieldById = list.ParentWeb.AvailableFields.GetFieldById(guid, false);
						if (fieldById != null)
						{
							list.Fields.Add(fieldById);
						}
					}
					else
					{
						this.Log.WarningTag(2459480U, "Web {0} doesn't contain the {1} field", new object[]
						{
							list.ParentWeb.Url,
							guid
						});
					}
				}
			}
			this.Log.InfoTag(2459481U, "Leaving UpdateColumns for list {0}", new object[] { list.Title });
		}

		// Token: 0x0601EBDD RID: 125917 RVA: 0x00A94A08 File Offset: 0x00A92C08
		private void UpdateAllViews(SPList list)
		{
			this.Log.InfoTag(2459482U, "Entering UpdateAllViews for list {0}", new object[] { list.Title });
			this.ForEachView(list, delegate(SPView view)
			{
				if (this.ShouldDeleteView(view))
				{
					list.Views.Delete(view.ID);
					return;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[] { Path.GetFileName(view.Url) });
				XmlElement xmlElement = this.SchemaXml.SelectSingleNode(text) as XmlElement;
				if (xmlElement == null)
				{
					return;
				}
				this.UpdateOneView(view, xmlElement);
			});
			this.AddAdditionalViews(list);
			this.Log.InfoTag(2459483U, "Leaving UpdateAllViews for list {0}", new object[] { list.Title });
		}

		// Token: 0x0601EBDE RID: 125918 RVA: 0x00A94AA4 File Offset: 0x00A92CA4
		private void UpdateOneView(SPView view, XmlElement curView)
		{
			this.Log.InfoTag(2459484U, "Entering UpdateOneView for view {0} on list {1}", new object[]
			{
				view.Title,
				view.ParentList.Title
			});
			bool flag = false;
			string text = null;
			XmlElement xmlElement = curView.SelectSingleNode("Query") as XmlElement;
			if (xmlElement != null)
			{
				text = xmlElement.InnerXml;
			}
			if ((text != null && !string.Equals(text, view.Query, StringComparison.Ordinal)) || view.Url.EndsWith("AllItems.aspx", StringComparison.OrdinalIgnoreCase))
			{
				view.Query = text;
				SPHierarchyTasksListUpgradeFeatureReceiver.AdjustViewForViewFields(view, curView.GetAttribute("Url"));
				XmlElement xmlElement2 = curView.SelectSingleNode("ViewData") as XmlElement;
				if (xmlElement2 != null)
				{
					view.ViewData = xmlElement2.OuterXml;
				}
				flag = true;
			}
			if (view.Url.EndsWith("gantt.aspx", StringComparison.OrdinalIgnoreCase))
			{
				view.Title = "$Resources:core,ganttChart;";
				SPHierarchyTasksListUpgradeFeatureReceiver.AdjustViewForViewFields(view, curView.GetAttribute("Url"));
				view.ViewData = curView.GetElementsByTagName("ViewData")[0].InnerXml;
				flag = true;
			}
			if (flag)
			{
				view.Update();
			}
			this.Log.InfoTag(2459485U, "Leaving UpdateOneView for view {0} on list {1}", new object[]
			{
				view.Title,
				view.ParentList.Title
			});
		}

		// Token: 0x0601EBDF RID: 125919 RVA: 0x00A94BF8 File Offset: 0x00A92DF8
		private static void AdjustViewForViewFields(SPView view, string viewPath)
		{
			string[] array = SPHierarchyTasksListUpgradeFeatureReceiver.ViewFieldsForView(viewPath);
			view.ViewFields.DeleteAll();
			foreach (string text in array)
			{
				if (view.ParentList.Fields.ContainsField(text))
				{
					view.ViewFields.Add(text);
				}
			}
		}

		// Token: 0x0601EBE0 RID: 125920 RVA: 0x00A94C4A File Offset: 0x00A92E4A
		private bool ShouldDeleteView(SPView view)
		{
			return view.Url.EndsWith("/byowner.aspx", StringComparison.Ordinal) || view.Url.EndsWith("/incomplete.aspx", StringComparison.Ordinal);
		}

		// Token: 0x0601EBE1 RID: 125921 RVA: 0x00A94C78 File Offset: 0x00A92E78
		private void AddAdditionalViews(SPList list)
		{
			this.Log.InfoTag(2459486U, "Entering AddAdditionalViews for list {0}", new object[] { list.Title });
			string[] array = new string[] { "MyItems.aspx", "Upcoming.aspx" };
			foreach (string text in array)
			{
				bool flag = false;
				foreach (object obj in list.Views)
				{
					SPView spview = (SPView)obj;
					if (spview.Url.EndsWith("/" + text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[] { text });
					XmlElement xmlElement = this.SchemaXml.SelectSingleNode(text2) as XmlElement;
					if (xmlElement == null)
					{
						this.Log.WarningTag(2459487U, "Can't find an expected view by url {0} in the schema xml.", new object[] { text });
					}
					else
					{
						SPViewCreationInformation spviewCreationInformation = new SPViewCreationInformation();
						spviewCreationInformation.Title = xmlElement.GetAttribute("DisplayName");
						spviewCreationInformation.PersonalView = false;
						XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("RowLimit");
						if (elementsByTagName != null && elementsByTagName.Count > 0)
						{
							spviewCreationInformation.Paged = string.Equals(((XmlElement)elementsByTagName[0]).GetAttribute("Paged"), "TRUE", StringComparison.OrdinalIgnoreCase);
							string innerXml = elementsByTagName[0].InnerXml;
							uint num = 0U;
							if (uint.TryParse(innerXml.Trim(), out num))
							{
								spviewCreationInformation.RowLimit = num;
							}
						}
						spviewCreationInformation.ViewType = SPViewCollection.StringToSPViewType(xmlElement.GetAttribute("Type"));
						spviewCreationInformation.Query = xmlElement.GetElementsByTagName("Query")[0].InnerXml;
						spviewCreationInformation.ViewFields = new StringCollection();
						foreach (string text3 in SPHierarchyTasksListUpgradeFeatureReceiver.ViewFieldsForView(text))
						{
							if (list.Fields.ContainsField(text3))
							{
								spviewCreationInformation.ViewFields.Add(text3);
							}
						}
						spviewCreationInformation.SetAsDefaultView = false;
						SPView spview2 = list.Views.Add(spviewCreationInformation);
						if (text == "calendar.aspx")
						{
							spview2.ViewData = xmlElement.GetElementsByTagName("ViewData")[0].InnerXml;
							spview2.Update();
						}
					}
				}
			}
			this.Log.InfoTag(2459488U, "Leaving AddAdditionalViews for list {0}", new object[] { list.Title });
		}

		// Token: 0x0601EBE2 RID: 125922 RVA: 0x00A94F48 File Offset: 0x00A93148
		private static string[] ViewFieldsForView(string viewPath)
		{
			if (viewPath != null)
			{
				if (viewPath == "calendar.aspx")
				{
					return new string[] { "StartDate", "DueDate", "Title", "Description" };
				}
				if (viewPath == "gantt.aspx")
				{
					return new string[] { "LinkTitle", "StartDate", "DueDate", "PercentComplete", "Predecessors", "AssignedTo" };
				}
			}
			return new string[] { "Checkmark", "LinkTitle", "DueDate", "AssignedTo" };
		}

		// Token: 0x0601EBE3 RID: 125923 RVA: 0x00A950A8 File Offset: 0x00A932A8
		private void UpdateContentType(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				foreach (object obj in list.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					if (spcontentType.Id == SPBuiltInContentTypeId.Task)
					{
						this.Log.InfoTag(2459489U, "Setting Resource Folder for Task content type in list {0}", new object[] { list.ID });
						spcontentType.SetResourceFolder(SPResourcePath.FromDecodedUrl("Task"));
						spcontentType.Update();
					}
				}
			});
		}

		// Token: 0x0601EBE4 RID: 125924 RVA: 0x00A950CE File Offset: 0x00A932CE
		private void PinnedItemsField(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				this.AddRelatedItemsColumn(list);
				this.AddRelatedItemsFieldLink(list);
			});
		}

		// Token: 0x0601EBE5 RID: 125925 RVA: 0x00A950E4 File Offset: 0x00A932E4
		private void AddRelatedItemsColumn(SPList list)
		{
			if (!list.Fields.Contains(SPBuiltInFieldId.RelatedItems))
			{
				SPField spfield = list.ParentWeb.AvailableFields[SPBuiltInFieldId.RelatedItems];
				list.Fields.Add(spfield);
				list.Update();
			}
		}

		// Token: 0x0601EBE6 RID: 125926 RVA: 0x00A9512C File Offset: 0x00A9332C
		private void AddRelatedItemsFieldLink(SPList list)
		{
			List<SPContentType> list2 = new List<SPContentType>();
			foreach (object obj in list.ContentTypes)
			{
				SPContentType spcontentType = (SPContentType)obj;
				if (spcontentType.Id == SPBuiltInContentTypeId.Task)
				{
					list2.Add(spcontentType);
				}
			}
			foreach (SPContentType spcontentType2 in list2)
			{
				spcontentType2.FieldLinks.Add(new SPFieldLink(list.Fields[SPBuiltInFieldId.RelatedItems]));
				spcontentType2.Update();
			}
		}

		// Token: 0x0601EBE7 RID: 125927 RVA: 0x00A9532C File Offset: 0x00A9352C
		private void UpdateEventReceivers(SPWeb web, SPFeature feature)
		{
			List<SPEventReceiverDefinition> deleteList = new List<SPEventReceiverDefinition>();
			List<SPList> addUpdatingEventList = new List<SPList>();
			List<SPList> addAddingEventList = new List<SPList>();
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				bool flag = false;
				bool flag2 = false;
				for (int i = 0; i < list.EventReceivers.Count; i++)
				{
					if (list.EventReceivers[i].Class == "Microsoft.SharePoint.SPHierarchyTaskListEventReceiver" && (list.EventReceivers[i].Type == SPEventReceiverType.ItemUpdating || list.EventReceivers[i].Type == SPEventReceiverType.ItemAdding))
					{
						deleteList.Add(list.EventReceivers[i]);
					}
					if (list.EventReceivers[i].Class == typeof(SPHierarchyTaskListItemEventReceiver).FullName && list.EventReceivers[i].Type == SPEventReceiverType.ItemUpdating)
					{
						flag = true;
					}
					if (list.EventReceivers[i].Class == typeof(SPHierarchyTaskListItemEventReceiver).FullName && list.EventReceivers[i].Type == SPEventReceiverType.ItemAdding)
					{
						flag2 = true;
					}
				}
				if (!flag)
				{
					addUpdatingEventList.Add(list);
				}
				if (!flag2)
				{
					addAddingEventList.Add(list);
				}
			});
			foreach (SPEventReceiverDefinition speventReceiverDefinition in deleteList)
			{
				speventReceiverDefinition.Delete();
			}
			foreach (SPList splist in addUpdatingEventList)
			{
				splist.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SPHierarchyTaskListItemEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListItemEventReceiver).FullName);
			}
			foreach (SPList splist2 in addAddingEventList)
			{
				splist2.EventReceivers.Add(SPEventReceiverType.ItemAdding, typeof(SPHierarchyTaskListItemEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListItemEventReceiver).FullName);
			}
			SPHierarchyTaskListFeatureReceiver.AddListEvents(web);
		}

		// Token: 0x0601EBE8 RID: 125928 RVA: 0x00A95498 File Offset: 0x00A93698
		private void RemoveCalloutMenuAttribute(SPWeb web, SPFeature feature)
		{
			this.ForEveryViewOnMatchingLists(web, feature, new SPHierarchyTasksListUpgradeFeatureReceiver.ForEachViewFunctor(this.RemoveCalloutMenuAttributeOnView));
		}

		// Token: 0x0601EBE9 RID: 125929 RVA: 0x00A954B0 File Offset: 0x00A936B0
		private void RemoveCalloutMenuAttributeOnView(SPView view)
		{
			if (view.Type != "HTML")
			{
				return;
			}
			bool flag = this.RemoveCalloutFromOneHtmlView(view);
			if (flag)
			{
				view.Update();
			}
		}

		// Token: 0x0601EBEA RID: 125930 RVA: 0x00A954E4 File Offset: 0x00A936E4
		private bool RemoveCalloutFromOneHtmlView(SPView view)
		{
			this.Log.InfoTag(2459490U, "Removing Callout from view {0} on list {1} in web {2}", new object[]
			{
				view.Title,
				view.ParentList.ID,
				view.ParentList.ParentWeb.Url
			});
			string text = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[] { Path.GetFileName(view.Url) });
			XmlElement xmlElement = this.SchemaXml.SelectSingleNode(text) as XmlElement;
			if (xmlElement == null)
			{
				this.Log.InfoTag(2459491U, "View was user generated, do nothing");
				return false;
			}
			if (!(xmlElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "ViewFields/FieldRef[@{0} = 'TRUE']", new object[] { "CalloutMenu" })) is XmlElement))
			{
				this.Log.InfoTag(2459520U, "View in schema.xml has no CalloutMenu attribute, be prepared to remove the attribute");
				XmlElement xmlElement2 = view.ViewFields.XmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "FieldRef[@{0} = 'TRUE']", new object[] { "CalloutMenu" })) as XmlElement;
				if (xmlElement2 != null)
				{
					this.Log.InfoTag(2459521U, "View from actual list has CalloutMenu attribute, removing");
					xmlElement2.RemoveAttribute("CalloutMenu");
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601EBEB RID: 125931 RVA: 0x00A9563C File Offset: 0x00A9383C
		private void UpdateCalendarView(SPWeb web, SPFeature feature)
		{
			List<SPView> list = new List<SPView>();
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.TemplateFeatureId == feature.DefinitionId)
				{
					foreach (object obj2 in splist.Views)
					{
						SPView spview = (SPView)obj2;
						if (spview.BaseViewID == "9")
						{
							list.Add(spview);
							break;
						}
					}
				}
			}
			foreach (SPView spview2 in list)
			{
				if (spview2.Query.Contains("<FieldRef Name=\"RecurrenceID\" />"))
				{
					spview2.Query = spview2.Query.Replace("<FieldRef Name=\"RecurrenceID\" />", string.Empty);
					spview2.Update();
				}
			}
		}

		// Token: 0x0601EBEC RID: 125932 RVA: 0x00A95800 File Offset: 0x00A93A00
		private void AddPreviouslyAssignedTo(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				this.UpdateColumns(list, new List<Guid> { SPBuiltInFieldId.PreviouslyAssignedTo });
				SPFieldLookup spfieldLookup = list.Fields[SPBuiltInFieldId.PreviouslyAssignedTo] as SPFieldLookup;
				if (spfieldLookup != null && string.IsNullOrEmpty(spfieldLookup.LookupList))
				{
					spfieldLookup.LookupList = web.UserInfoListId.ToString(string.Empty, CultureInfo.InvariantCulture);
					spfieldLookup.Update();
				}
			});
		}

		// Token: 0x0601EBED RID: 125933 RVA: 0x00A958A9 File Offset: 0x00A93AA9
		private void UpdateDatesToBeFriendly(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				SPFieldDateTime spfieldDateTime = list.Fields.GetFieldByInternalName("DueDate", false) as SPFieldDateTime;
				if (spfieldDateTime != null && spfieldDateTime.FriendlyDisplayFormat != SPDateTimeFieldFriendlyFormatType.Relative)
				{
					spfieldDateTime.FriendlyDisplayFormat = SPDateTimeFieldFriendlyFormatType.Relative;
					spfieldDateTime.Update();
				}
				SPFieldDateTime spfieldDateTime2 = list.Fields.GetFieldByInternalName("StartDate", false) as SPFieldDateTime;
				if (spfieldDateTime2 != null && spfieldDateTime2.FriendlyDisplayFormat != SPDateTimeFieldFriendlyFormatType.Relative)
				{
					spfieldDateTime2.FriendlyDisplayFormat = SPDateTimeFieldFriendlyFormatType.Relative;
					spfieldDateTime2.Update();
				}
			});
		}

		// Token: 0x0601EBEE RID: 125934 RVA: 0x00A9598C File Offset: 0x00A93B8C
		private void ChangeTitleDisplayNameAndUpdateNotesField(SPWeb web, SPFeature feature)
		{
			string taskNameDisplay = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core,Task_Name;", "core", web.Language);
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				foreach (string text in new string[] { "Title", "LinkTitle", "LinkTitleNoMenu" })
				{
					SPField fieldByInternalName = list.Fields.GetFieldByInternalName(text, false);
					if (fieldByInternalName != null && fieldByInternalName.Title != taskNameDisplay)
					{
						fieldByInternalName.Title = taskNameDisplay;
						fieldByInternalName.Update();
					}
				}
				SPFieldMultiLineText spfieldMultiLineText = list.Fields.GetFieldByInternalName("Body", false) as SPFieldMultiLineText;
				if (spfieldMultiLineText != null)
				{
					spfieldMultiLineText.RichText = true;
					spfieldMultiLineText.RestrictedMode = true;
					spfieldMultiLineText.RichTextMode = SPRichTextMode.FullHtml;
					spfieldMultiLineText.Update();
				}
			});
		}

		// Token: 0x0601EBEF RID: 125935 RVA: 0x00A95A48 File Offset: 0x00A93C48
		private void RemoveSortOnMyTasks(SPWeb web, SPFeature feature)
		{
			this.ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
			{
				if (view.Url.EndsWith("/MyItems.aspx", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(view.Query))
				{
					this.Log.InfoTag(2459522U, "Removing query from view {0} on list {1}", new object[]
					{
						view.ID,
						view.ParentList.ID
					});
					view.Query = null;
					view.Update();
				}
			});
		}

		// Token: 0x0601EBF0 RID: 125936 RVA: 0x00A95AB0 File Offset: 0x00A93CB0
		private void UpdateViewsForParentIDAndCompletedStrikethrough(SPWeb web, SPFeature feature)
		{
			this.ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
			{
				if (view.Type == "HTML")
				{
					if (view.Url.EndsWith("completed.aspx", StringComparison.OrdinalIgnoreCase))
					{
						view.ViewData = "<FieldRef Name=\"DueDate\" Type=\"TimelineDueDate\"></FieldRef>";
					}
					else
					{
						view.ViewData = "<FieldRef Name=\"PercentComplete\" Type=\"StrikeThroughPercentComplete\"></FieldRef><FieldRef Name=\"DueDate\" Type=\"TimelineDueDate\"></FieldRef>";
					}
					view.Update();
				}
			});
		}

		// Token: 0x0601EBF1 RID: 125937 RVA: 0x00A95B4E File Offset: 0x00A93D4E
		private void UpdateJSLinkAttributes(SPWeb web, SPFeature feature)
		{
			this.ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
			{
				if (view.JSLink != null && view.JSLink.Equals("mquery.js|hierarchytaskslist.js"))
				{
					this.Log.InfoTag(2459523U, "Removing mquery.js from JSLink from view {0} on list {1}", new object[]
					{
						view.ID,
						view.ParentList.ID
					});
					view.JSLink = "hierarchytaskslist.js";
					view.Update();
				}
			});
		}

		// Token: 0x0601EBF2 RID: 125938 RVA: 0x00A95BC0 File Offset: 0x00A93DC0
		private void RemoveDescription(SPWeb web, SPFeature feature)
		{
			this.ForEachMatchingList(web, feature, delegate(SPList list)
			{
				try
				{
					list.Description = "";
					list.Update();
				}
				catch (Exception ex)
				{
					this.Log.WarningTag(4030614U, "Not able to remove description on list. Skip it.[Error={0}]", new object[] { ex.ToString() });
				}
			});
		}

		// Token: 0x0601EBF3 RID: 125939 RVA: 0x00A95C1C File Offset: 0x00A93E1C
		private void UpdateAssignedToMeView(SPWeb web, SPFeature feature)
		{
			string newQuery = "<Where><In><FieldRef Name=\"AssignedTo\" LookupId=\"TRUE\" /><Values><Value Type=\"Integer\"><UserID /></Value></Values></In></Where>";
			this.ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
			{
				if (view.Url.EndsWith("MyItems.aspx", StringComparison.OrdinalIgnoreCase) && !view.Query.Equals(newQuery, StringComparison.OrdinalIgnoreCase))
				{
					view.Query = newQuery;
					view.Update();
				}
			});
		}

		// Token: 0x040193BE RID: 103358
		private XmlDocument m_schemaXml;

		// Token: 0x040193BF RID: 103359
		private SPLog m_log;

		// Token: 0x02003325 RID: 13093
		// (Invoke) Token: 0x0601EBFD RID: 125949
		private delegate void ForEachListFunctor(SPList list);

		// Token: 0x02003326 RID: 13094
		// (Invoke) Token: 0x0601EC01 RID: 125953
		private delegate void ForEachViewFunctor(SPView view);
	}
}
