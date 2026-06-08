using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Applications.HierarchyTasksList;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPHierarchyTasksListUpgradeFeatureReceiver : SPFeatureReceiver
{
	private delegate void ForEachListFunctor(SPList list);

	private delegate void ForEachViewFunctor(SPView view);

	private XmlDocument m_schemaXml;

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	private XmlDocument SchemaXml
	{
		get
		{
			if (m_schemaXml == null)
			{
				string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\hierarchytaskslist\\hierarchy\\", 15);
				string inputUri = Path.Combine(versionedGenericSetupPath, "schema.xml");
				m_schemaXml = new XmlDocument();
				using XmlReader reader = XmlReader.Create(inputUri);
				m_schemaXml.Load(reader);
			}
			return m_schemaXml;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("TouchCheckmarkField"))
		{
			Log.InfoTag(2459418u, "Begin TouchCheckmarkField() [SPWeb Url=" + sPWeb.Url + "]");
			TouchCheckmarkField(sPWeb, feature);
			Log.InfoTag(2459419u, "End TouchCheckmarkField()");
		}
		if (upgradeActionName.Equals("UpdateContentType"))
		{
			Log.InfoTag(2459420u, "Begin UpdateContentType() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateContentType(sPWeb, feature);
			Log.InfoTag(2459421u, "End UpdateContentType()");
		}
		if (upgradeActionName.Equals("PinnedItemsField"))
		{
			Log.InfoTag(2459422u, "Begin PinnedItemsField() [SPWeb Url=" + sPWeb.Url + "]");
			PinnedItemsField(sPWeb, feature);
			Log.InfoTag(2459423u, "End PinnedItemsField()");
		}
		if (upgradeActionName.Equals("UpdateEventReceivers"))
		{
			Log.InfoTag(2459424u, "Begin UpdateEventReceivers() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateEventReceivers(sPWeb, feature);
			Log.InfoTag(2459425u, "End UpdateEventReceivers()");
		}
		if (upgradeActionName.Equals("UpdateMobileViews"))
		{
			Log.InfoTag(2459426u, "Begin UpdateMobileViews() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateMobileViews(sPWeb, feature);
			Log.InfoTag(2459427u, "End UpdateMobileViews()");
		}
		if (upgradeActionName.Equals("UpdateOOBViews"))
		{
			Log.InfoTag(2459456u, "Begin UpdateOOBViews() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateOOBViews(sPWeb, feature);
			Log.InfoTag(2459457u, "End UpdateOOBViews()");
		}
		if (upgradeActionName.Equals("UpdateCalendarView"))
		{
			Log.InfoTag(2459458u, "Begin UpdateCalendarView() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateCalendarView(sPWeb, feature);
			Log.InfoTag(2459459u, "End UpdateCalendarView()");
		}
		if (upgradeActionName.Equals("UpdateOOBViewsForTimeline"))
		{
			Log.InfoTag(2459460u, "Begin UpdateOOBViewsForTimeline() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateOOBViewsForTimeline(sPWeb, feature);
			Log.InfoTag(2459461u, "End UpdateOOBViewsForTimeline()");
		}
		if (upgradeActionName.Equals("AddPreviouslyAssignedTo"))
		{
			Log.InfoTag(2459462u, "Begin AddPreviouslyAssignedTo() [SPWeb Url=" + sPWeb.Url + "]");
			AddPreviouslyAssignedTo(sPWeb, feature);
			Log.InfoTag(2459463u, "End AddPreviouslyAssignedTo()");
		}
		if (upgradeActionName.Equals("UpdateDatesToBeFriendly"))
		{
			Log.InfoTag(2459464u, "Begin UpdateDatesToBeFriendly() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateDatesToBeFriendly(sPWeb, feature);
			Log.InfoTag(2459465u, "End UpdateDatesToBeFriendly()");
		}
		if (upgradeActionName.Equals("ChangeTitleDisplayNameAndUpdateNotesField"))
		{
			Log.InfoTag(2459466u, "Begin ChangeTitleDisplayNameAndUpdateNotesField() [SPWeb Url=" + sPWeb.Url + "]");
			ChangeTitleDisplayNameAndUpdateNotesField(sPWeb, feature);
			Log.InfoTag(2459467u, "End ChangeTitleDisplayNameAndUpdateNotesField()");
		}
		if (upgradeActionName.Equals("RemoveSortOnMyTasks"))
		{
			Log.InfoTag(2459468u, "Begin RemoveSortOnMyTasks() [SPWeb Url=" + sPWeb.Url + "]");
			RemoveSortOnMyTasks(sPWeb, feature);
			Log.InfoTag(2459469u, "End RemoveSortOnMyTasks()");
		}
		if (upgradeActionName.Equals("UpdateViewsForParentIDAndCompletedStrikethrough"))
		{
			Log.InfoTag(2459470u, "Begin UpdateViewsForParentIDAndCompletedStrikethrough() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateViewsForParentIDAndCompletedStrikethrough(sPWeb, feature);
			Log.InfoTag(2459471u, "End UpdateViewsForParentIDAndCompletedStrikethrough()");
		}
		if (upgradeActionName.Equals("RemoveCalloutMenuAttribute"))
		{
			Log.InfoTag(2459472u, "Begin RemoveCalloutMenuAttribute() [SPWeb Url=" + sPWeb.Url + "]");
			RemoveCalloutMenuAttribute(sPWeb, feature);
			Log.InfoTag(2459473u, "End RemoveCalloutMenuAttribute()");
		}
		if (upgradeActionName.Equals("UpdateJSLinkAttributes"))
		{
			Log.InfoTag(2459474u, "Begin UpdateJSLinkAttributes() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateJSLinkAttributes(sPWeb, feature);
			Log.InfoTag(2459475u, "End UpdateJSLinkAttributes()");
		}
		if (upgradeActionName.Equals("AddSiteEvents"))
		{
			Log.InfoTag(2471887u, "Begin AddSiteEvents() [SPWeb Url=" + sPWeb.Url + "]");
			AddSiteEvents(sPWeb);
			Log.InfoTag(2471888u, "End AddSiteEvents()");
		}
		if (upgradeActionName.Equals("RemoveDescription"))
		{
			Log.InfoTag(2478920u, "Begin RemoveDescription() [SPWeb Url=" + sPWeb.Url + "]");
			RemoveDescription(sPWeb, feature);
			Log.InfoTag(2478921u, "End RemoveDescription()");
		}
		if (upgradeActionName.Equals("UpdateAssignedToMeView"))
		{
			Log.InfoTag(2650249u, "Begin UpdateAssignedToMeView() [SPWeb Url=" + sPWeb.Url + "]");
			UpdateAssignedToMeView(sPWeb, feature);
			Log.InfoTag(2650250u, "End UpdateAssignedToMeView()");
		}
	}

	private static void AddSiteEvents(SPWeb web)
	{
		SPHierarchyTaskListFeatureReceiver.AddListEvents(web);
	}

	private void UpdateMobileViews(SPWeb web, SPFeature feature)
	{
		List<SPView> list = new List<SPView>();
		foreach (SPList list2 in web.Lists)
		{
			if (!(list2.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			foreach (SPView view in list2.Views)
			{
				bool flag = false;
				if (view.Type == "HTML")
				{
					if (!view.MobileView)
					{
						view.MobileView = true;
						flag = true;
					}
					if (Path.GetFileName(view.Url) == "AllItems.aspx" && !view.MobileDefaultView)
					{
						view.MobileDefaultView = true;
						flag = true;
					}
					else if (view.MobileDefaultView)
					{
						view.MobileDefaultView = false;
						flag = true;
					}
				}
				else if (view.Type == "CALENDAR")
				{
					if (view.MobileDefaultView || view.MobileView)
					{
						view.MobileView = false;
						view.MobileDefaultView = false;
						flag = true;
					}
				}
				else if (view.MobileDefaultView)
				{
					view.MobileDefaultView = false;
					flag = true;
				}
				if (flag)
				{
					list.Add(view);
				}
			}
		}
		foreach (SPView item in list)
		{
			item.Update();
		}
	}

	private void ForEachMatchingList(SPWeb web, SPFeature feature, ForEachListFunctor fnOnEachList)
	{
		List<SPList> list = new List<SPList>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2.TemplateFeatureId == feature.DefinitionId)
			{
				list.Add(list2);
			}
		}
		foreach (SPList item in list)
		{
			fnOnEachList(item);
		}
	}

	private void ForEachView(SPList list, ForEachViewFunctor fnOnEachView)
	{
		try
		{
			List<SPView> list2 = new List<SPView>();
			foreach (SPView view in list.Views)
			{
				list2.Add(view);
			}
			foreach (SPView item in list2)
			{
				fnOnEachView(item);
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(4030613u, "Not able to access views on the list.  Skip it. [Error={0}]", ex.ToString());
		}
	}

	private void ForEveryViewOnMatchingLists(SPWeb web, SPFeature feature, ForEachViewFunctor fnOnEachView)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			ForEachView(list, fnOnEachView);
		});
	}

	private void UpdateOOBViews(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, UpdateAllViews);
	}

	private void UpdateOOBViewsForTimeline(SPWeb web, SPFeature feature)
	{
		ForEveryViewOnMatchingLists(web, feature, AddTimelineViewDataToViews);
	}

	private void AddTimelineViewDataToViews(SPView view)
	{
		if (view.Type == "HTML" || view.Type == "GANTT")
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[1] { Path.GetFileName(view.Url) });
			if (SchemaXml.SelectSingleNode(xpath) is XmlElement curView)
			{
				EnsureTimelineViewDataOnView(view, curView);
			}
		}
	}

	private void EnsureTimelineViewDataOnView(SPView view, XmlElement curView)
	{
		Log.InfoTag(2459476u, "Entering EnsureTimelineViewDataOnView for view {0} on list {1}", view.Title, view.ParentList.Title);
		string viewData = view.ViewData;
		string xpath = string.Format(CultureInfo.InvariantCulture, "{0}/{1}[@{2} ='{3}']", "ViewData", "FieldRef", "Type", "TimelineDueDate");
		if (curView.SelectSingleNode(xpath) is XmlElement xmlElement && !string.IsNullOrEmpty(xmlElement.GetAttribute("Name")) && !viewData.Contains("TimelineDueDate"))
		{
			view.ViewData = string.Format(CultureInfo.InvariantCulture, "{0}<{1} {2}=\"{3}\" {4}=\"{5}\" />", viewData, "FieldRef", "Name", xmlElement.GetAttribute("Name"), "Type", "TimelineDueDate");
			view.Update();
		}
		Log.InfoTag(2459477u, "Leaving EnsureTimelineViewDataOnView for view {0} on list {1}", view.Title, view.ParentList.Title);
	}

	private void TouchCheckmarkField(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, UpdateCheckmarkFormulaOnList);
	}

	private void UpdateCheckmarkFormulaOnList(SPList list)
	{
		Guid[] array = new Guid[1] { SPBuiltInFieldId.Checkmark };
		Guid[] array2 = array;
		foreach (Guid fieldId in array2)
		{
			if (list.Fields.Contains(fieldId))
			{
				SPField fieldById = list.Fields.GetFieldById(fieldId, bThrowException: true);
				if (fieldById is SPFieldCalculated sPFieldCalculated)
				{
					sPFieldCalculated.Formula = sPFieldCalculated.Formula;
					sPFieldCalculated.Update();
				}
			}
		}
	}

	private void UpdateColumns(SPList list, List<Guid> fieldsToEnsure)
	{
		Log.InfoTag(2459478u, "Entering UpdateColumns for list {0}", list.Title);
		foreach (Guid item in fieldsToEnsure)
		{
			if (list.Fields.Contains(item))
			{
				continue;
			}
			Log.InfoTag(2459479u, "List {0} doesn't yet contain the {1} field", list.Title, item);
			if (list.ParentWeb.AvailableFields.Contains(item))
			{
				SPField fieldById = list.ParentWeb.AvailableFields.GetFieldById(item, bThrowException: false);
				if (fieldById != null)
				{
					list.Fields.Add(fieldById);
				}
			}
			else
			{
				Log.WarningTag(2459480u, "Web {0} doesn't contain the {1} field", list.ParentWeb.Url, item);
			}
		}
		Log.InfoTag(2459481u, "Leaving UpdateColumns for list {0}", list.Title);
	}

	private void UpdateAllViews(SPList list)
	{
		Log.InfoTag(2459482u, "Entering UpdateAllViews for list {0}", list.Title);
		ForEachView(list, delegate(SPView view)
		{
			if (ShouldDeleteView(view))
			{
				list.Views.Delete(view.ID);
			}
			else
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[1] { Path.GetFileName(view.Url) });
				if (SchemaXml.SelectSingleNode(xpath) is XmlElement curView)
				{
					UpdateOneView(view, curView);
				}
			}
		});
		AddAdditionalViews(list);
		Log.InfoTag(2459483u, "Leaving UpdateAllViews for list {0}", list.Title);
	}

	private void UpdateOneView(SPView view, XmlElement curView)
	{
		Log.InfoTag(2459484u, "Entering UpdateOneView for view {0} on list {1}", view.Title, view.ParentList.Title);
		bool flag = false;
		string text = null;
		if (curView.SelectSingleNode("Query") is XmlElement xmlElement)
		{
			text = xmlElement.InnerXml;
		}
		if ((text != null && !string.Equals(text, view.Query, StringComparison.Ordinal)) || view.Url.EndsWith("AllItems.aspx", StringComparison.OrdinalIgnoreCase))
		{
			view.Query = text;
			AdjustViewForViewFields(view, curView.GetAttribute("Url"));
			if (curView.SelectSingleNode("ViewData") is XmlElement xmlElement2)
			{
				view.ViewData = xmlElement2.OuterXml;
			}
			flag = true;
		}
		if (view.Url.EndsWith("gantt.aspx", StringComparison.OrdinalIgnoreCase))
		{
			view.Title = "$Resources:core,ganttChart;";
			AdjustViewForViewFields(view, curView.GetAttribute("Url"));
			view.ViewData = curView.GetElementsByTagName("ViewData")[0].InnerXml;
			flag = true;
		}
		if (flag)
		{
			view.Update();
		}
		Log.InfoTag(2459485u, "Leaving UpdateOneView for view {0} on list {1}", view.Title, view.ParentList.Title);
	}

	private static void AdjustViewForViewFields(SPView view, string viewPath)
	{
		string[] array = ViewFieldsForView(viewPath);
		view.ViewFields.DeleteAll();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (view.ParentList.Fields.ContainsField(text))
			{
				view.ViewFields.Add(text);
			}
		}
	}

	private bool ShouldDeleteView(SPView view)
	{
		if (view.Url.EndsWith("/byowner.aspx", StringComparison.Ordinal) || view.Url.EndsWith("/incomplete.aspx", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	private void AddAdditionalViews(SPList list)
	{
		Log.InfoTag(2459486u, "Entering AddAdditionalViews for list {0}", list.Title);
		string[] array = new string[2] { "MyItems.aspx", "Upcoming.aspx" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			bool flag = false;
			foreach (SPView view in list.Views)
			{
				if (view.Url.EndsWith("/" + text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			string xpath = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[1] { text });
			if (!(SchemaXml.SelectSingleNode(xpath) is XmlElement xmlElement))
			{
				Log.WarningTag(2459487u, "Can't find an expected view by url {0} in the schema xml.", text);
				continue;
			}
			SPViewCreationInformation sPViewCreationInformation = new SPViewCreationInformation();
			sPViewCreationInformation.Title = xmlElement.GetAttribute("DisplayName");
			sPViewCreationInformation.PersonalView = false;
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("RowLimit");
			if (elementsByTagName != null && elementsByTagName.Count > 0)
			{
				sPViewCreationInformation.Paged = string.Equals(((XmlElement)elementsByTagName[0]).GetAttribute("Paged"), "TRUE", StringComparison.OrdinalIgnoreCase);
				string innerXml = elementsByTagName[0].InnerXml;
				uint result = 0u;
				if (uint.TryParse(innerXml.Trim(), out result))
				{
					sPViewCreationInformation.RowLimit = result;
				}
			}
			sPViewCreationInformation.ViewType = SPViewCollection.StringToSPViewType(xmlElement.GetAttribute("Type"));
			sPViewCreationInformation.Query = xmlElement.GetElementsByTagName("Query")[0].InnerXml;
			sPViewCreationInformation.ViewFields = new StringCollection();
			string[] array3 = ViewFieldsForView(text);
			foreach (string text2 in array3)
			{
				if (list.Fields.ContainsField(text2))
				{
					sPViewCreationInformation.ViewFields.Add(text2);
				}
			}
			sPViewCreationInformation.SetAsDefaultView = false;
			SPView sPView2 = list.Views.Add(sPViewCreationInformation);
			if (text == "calendar.aspx")
			{
				sPView2.ViewData = xmlElement.GetElementsByTagName("ViewData")[0].InnerXml;
				sPView2.Update();
			}
		}
		Log.InfoTag(2459488u, "Leaving AddAdditionalViews for list {0}", list.Title);
	}

	private static string[] ViewFieldsForView(string viewPath)
	{
		return viewPath switch
		{
			"calendar.aspx" => new string[4] { "StartDate", "DueDate", "Title", "Description" }, 
			"gantt.aspx" => new string[6] { "LinkTitle", "StartDate", "DueDate", "PercentComplete", "Predecessors", "AssignedTo" }, 
			_ => new string[4] { "Checkmark", "LinkTitle", "DueDate", "AssignedTo" }, 
		};
	}

	private void UpdateContentType(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			foreach (SPContentType contentType in list.ContentTypes)
			{
				if (contentType.Id == SPBuiltInContentTypeId.Task)
				{
					Log.InfoTag(2459489u, "Setting Resource Folder for Task content type in list {0}", list.ID);
					contentType.SetResourceFolder(SPResourcePath.FromDecodedUrl("Task"));
					contentType.Update();
				}
			}
		});
	}

	private void PinnedItemsField(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			AddRelatedItemsColumn(list);
			AddRelatedItemsFieldLink(list);
		});
	}

	private void AddRelatedItemsColumn(SPList list)
	{
		if (!list.Fields.Contains(SPBuiltInFieldId.RelatedItems))
		{
			SPField field = list.ParentWeb.AvailableFields[SPBuiltInFieldId.RelatedItems];
			list.Fields.Add(field);
			list.Update();
		}
	}

	private void AddRelatedItemsFieldLink(SPList list)
	{
		List<SPContentType> list2 = new List<SPContentType>();
		foreach (SPContentType contentType in list.ContentTypes)
		{
			if (contentType.Id == SPBuiltInContentTypeId.Task)
			{
				list2.Add(contentType);
			}
		}
		foreach (SPContentType item in list2)
		{
			item.FieldLinks.Add(new SPFieldLink(list.Fields[SPBuiltInFieldId.RelatedItems]));
			item.Update();
		}
	}

	private void UpdateEventReceivers(SPWeb web, SPFeature feature)
	{
		List<SPEventReceiverDefinition> deleteList = new List<SPEventReceiverDefinition>();
		List<SPList> addUpdatingEventList = new List<SPList>();
		List<SPList> addAddingEventList = new List<SPList>();
		ForEachMatchingList(web, feature, delegate(SPList list)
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
		foreach (SPEventReceiverDefinition item in deleteList)
		{
			item.Delete();
		}
		foreach (SPList item2 in addUpdatingEventList)
		{
			item2.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SPHierarchyTaskListItemEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListItemEventReceiver).FullName);
		}
		foreach (SPList item3 in addAddingEventList)
		{
			item3.EventReceivers.Add(SPEventReceiverType.ItemAdding, typeof(SPHierarchyTaskListItemEventReceiver).Assembly.FullName, typeof(SPHierarchyTaskListItemEventReceiver).FullName);
		}
		SPHierarchyTaskListFeatureReceiver.AddListEvents(web);
	}

	private void RemoveCalloutMenuAttribute(SPWeb web, SPFeature feature)
	{
		ForEveryViewOnMatchingLists(web, feature, RemoveCalloutMenuAttributeOnView);
	}

	private void RemoveCalloutMenuAttributeOnView(SPView view)
	{
		if (!(view.Type != "HTML") && RemoveCalloutFromOneHtmlView(view))
		{
			view.Update();
		}
	}

	private bool RemoveCalloutFromOneHtmlView(SPView view)
	{
		Log.InfoTag(2459490u, "Removing Callout from view {0} on list {1} in web {2}", view.Title, view.ParentList.ID, view.ParentList.ParentWeb.Url);
		string xpath = string.Format(CultureInfo.InvariantCulture, "/List/MetaData/Views/View[@Url = '{0}']", new object[1] { Path.GetFileName(view.Url) });
		if (!(SchemaXml.SelectSingleNode(xpath) is XmlElement xmlElement))
		{
			Log.InfoTag(2459491u, "View was user generated, do nothing");
			return false;
		}
		XmlElement xmlElement2 = xmlElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "ViewFields/FieldRef[@{0} = 'TRUE']", new object[1] { "CalloutMenu" })) as XmlElement;
		if (xmlElement2 == null)
		{
			Log.InfoTag(2459520u, "View in schema.xml has no CalloutMenu attribute, be prepared to remove the attribute");
			if (view.ViewFields.XmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "FieldRef[@{0} = 'TRUE']", new object[1] { "CalloutMenu" })) is XmlElement xmlElement3)
			{
				Log.InfoTag(2459521u, "View from actual list has CalloutMenu attribute, removing");
				xmlElement3.RemoveAttribute("CalloutMenu");
				return true;
			}
		}
		return false;
	}

	private void UpdateCalendarView(SPWeb web, SPFeature feature)
	{
		List<SPView> list = new List<SPView>();
		foreach (SPList list2 in web.Lists)
		{
			if (!(list2.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			foreach (SPView view in list2.Views)
			{
				if (view.BaseViewID == "9")
				{
					list.Add(view);
					break;
				}
			}
		}
		foreach (SPView item in list)
		{
			if (item.Query.Contains("<FieldRef Name=\"RecurrenceID\" />"))
			{
				item.Query = item.Query.Replace("<FieldRef Name=\"RecurrenceID\" />", string.Empty);
				item.Update();
			}
		}
	}

	private void AddPreviouslyAssignedTo(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			UpdateColumns(list, new List<Guid> { SPBuiltInFieldId.PreviouslyAssignedTo });
			if (list.Fields[SPBuiltInFieldId.PreviouslyAssignedTo] is SPFieldLookup sPFieldLookup && string.IsNullOrEmpty(sPFieldLookup.LookupList))
			{
				sPFieldLookup.LookupList = web.UserInfoListId.ToString(string.Empty, CultureInfo.InvariantCulture);
				sPFieldLookup.Update();
			}
		});
	}

	private void UpdateDatesToBeFriendly(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			if (list.Fields.GetFieldByInternalName("DueDate", bThrowException: false) is SPFieldDateTime { FriendlyDisplayFormat: not SPDateTimeFieldFriendlyFormatType.Relative } sPFieldDateTime)
			{
				sPFieldDateTime.FriendlyDisplayFormat = SPDateTimeFieldFriendlyFormatType.Relative;
				sPFieldDateTime.Update();
			}
			if (list.Fields.GetFieldByInternalName("StartDate", bThrowException: false) is SPFieldDateTime { FriendlyDisplayFormat: not SPDateTimeFieldFriendlyFormatType.Relative } sPFieldDateTime2)
			{
				sPFieldDateTime2.FriendlyDisplayFormat = SPDateTimeFieldFriendlyFormatType.Relative;
				sPFieldDateTime2.Update();
			}
		});
	}

	private void ChangeTitleDisplayNameAndUpdateNotesField(SPWeb web, SPFeature feature)
	{
		string taskNameDisplay = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core,Task_Name;", "core", web.Language);
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			string[] array = new string[3] { "Title", "LinkTitle", "LinkTitleNoMenu" };
			foreach (string strName in array)
			{
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(strName, bThrowException: false);
				if (fieldByInternalName != null && fieldByInternalName.Title != taskNameDisplay)
				{
					fieldByInternalName.Title = taskNameDisplay;
					fieldByInternalName.Update();
				}
			}
			if (list.Fields.GetFieldByInternalName("Body", bThrowException: false) is SPFieldMultiLineText sPFieldMultiLineText)
			{
				sPFieldMultiLineText.RichText = true;
				sPFieldMultiLineText.RestrictedMode = true;
				sPFieldMultiLineText.RichTextMode = SPRichTextMode.FullHtml;
				sPFieldMultiLineText.Update();
			}
		});
	}

	private void RemoveSortOnMyTasks(SPWeb web, SPFeature feature)
	{
		ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
		{
			if (view.Url.EndsWith("/MyItems.aspx", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(view.Query))
			{
				Log.InfoTag(2459522u, "Removing query from view {0} on list {1}", view.ID, view.ParentList.ID);
				view.Query = null;
				view.Update();
			}
		});
	}

	private void UpdateViewsForParentIDAndCompletedStrikethrough(SPWeb web, SPFeature feature)
	{
		ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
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

	private void UpdateJSLinkAttributes(SPWeb web, SPFeature feature)
	{
		ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
		{
			if (view.JSLink != null && view.JSLink.Equals("mquery.js|hierarchytaskslist.js"))
			{
				Log.InfoTag(2459523u, "Removing mquery.js from JSLink from view {0} on list {1}", view.ID, view.ParentList.ID);
				view.JSLink = "hierarchytaskslist.js";
				view.Update();
			}
		});
	}

	private void RemoveDescription(SPWeb web, SPFeature feature)
	{
		ForEachMatchingList(web, feature, delegate(SPList list)
		{
			try
			{
				list.Description = "";
				list.Update();
			}
			catch (Exception ex)
			{
				Log.WarningTag(4030614u, "Not able to remove description on list. Skip it.[Error={0}]", ex.ToString());
			}
		});
	}

	private void UpdateAssignedToMeView(SPWeb web, SPFeature feature)
	{
		string newQuery = "<Where><In><FieldRef Name=\"AssignedTo\" LookupId=\"TRUE\" /><Values><Value Type=\"Integer\"><UserID /></Value></Values></In></Where>";
		ForEveryViewOnMatchingLists(web, feature, delegate(SPView view)
		{
			if (view.Url.EndsWith("MyItems.aspx", StringComparison.OrdinalIgnoreCase) && !view.Query.Equals(newQuery, StringComparison.OrdinalIgnoreCase))
			{
				view.Query = newQuery;
				view.Update();
			}
		});
	}
}
