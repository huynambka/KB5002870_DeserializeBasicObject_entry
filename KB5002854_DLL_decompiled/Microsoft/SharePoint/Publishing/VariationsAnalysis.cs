using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class VariationsAnalysis
{
	internal delegate void NodeOperator(PublishingWeb pweb);

	private const string SourcUrl = "Source Url";

	private const string InSource = "In Source";

	private const string InRelationList = "In Relationship List";

	private const string GroupGuid = "Group Guid";

	private const string GroupPeer = "Group Peer";

	private const string UrlPeer = "Url Peer";

	private const string Sep = "<br>";

	private const string YesString = "Yes";

	private const string NoString = "No";

	private const string NoneString = "None";

	private DataTable reportTable;

	private SPSite site;

	private PublishingWeb pubWeb;

	private SPList relationshipList;

	private ReadOnlyCollection<VariationLabel> labels;

	private string variationsSourceRootUrl;

	private string variationsRootUrl;

	private string sourceLabel;

	private bool readyToReport;

	private bool analyzeAndFix;

	private bool recurse;

	internal VariationsAnalysis(SPSite site, PublishingWeb area, string label)
	{
		this.site = site;
		pubWeb = area;
		initialize(label);
	}

	private void initialize(string label)
	{
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(site.ID);
		variationsRootUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(cachedVariationSettings.RootPublishingWebUrl);
		variationsSourceRootUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(cachedVariationSettings.SourceLabel.TopWebUrl);
		sourceLabel = cachedVariationSettings.SourceLabel.Title;
		if (string.IsNullOrEmpty(label))
		{
			labels = cachedVariationSettings.SpawnedLabels;
		}
		else
		{
			bool flag = false;
			foreach (VariationLabel spawnedLabel in cachedVariationSettings.SpawnedLabels)
			{
				if (label.Equals(spawnedLabel.Title, StringComparison.OrdinalIgnoreCase))
				{
					Collection<VariationLabel> collection = new Collection<VariationLabel>();
					collection.Add(spawnedLabel);
					labels = new ReadOnlyCollection<VariationLabel>(collection);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, Resources.GetString("CmdErrorInvalidVariationLabel"), new object[2] { site.Url, label }));
			}
		}
		relationshipList = RelationshipListUtility.GetRelationshipList(site.RootWeb);
		reportTable = new DataTable();
		reportTable.Locale = CultureInfo.InvariantCulture;
		reportTable.Columns.Add("Source Url", Type.GetType("System.String"));
		reportTable.Columns.Add("In Source", Type.GetType("System.String"));
		reportTable.Columns.Add("In Relationship List", Type.GetType("System.String"));
		reportTable.Columns.Add("Group Guid", Type.GetType("System.String"));
		reportTable.Columns.Add("Group Peer", Type.GetType("System.String"));
		reportTable.Columns.Add("Url Peer", Type.GetType("System.String"));
	}

	internal void Prepare(bool isRecurse, bool shouldFix)
	{
		analyzeAndFix = shouldFix;
		recurse = isRecurse;
		Console.Error.WriteLine("Variations Root Web is '{0}'", variationsRootUrl);
		Console.Error.WriteLine("Variations Source Root Web is '{0}'", variationsSourceRootUrl);
		uint numaffected = 0u;
		NodeOperator nodeOperator = Analyze;
		if (recurse)
		{
			ApplyPreOrder(nodeOperator, pubWeb, out numaffected);
		}
		else
		{
			nodeOperator(pubWeb);
			numaffected = 1u;
		}
		if (!analyzeAndFix)
		{
			readyToReport = true;
		}
	}

	internal void WriteReport()
	{
		if (!readyToReport)
		{
			return;
		}
		Console.WriteLine("<html><head><title>{0}</title></head>", "Variations Analysis");
		Console.WriteLine("<style>.tableBorder { border:0.2cm groove orange }</style>");
		Console.WriteLine("<style>.cellBorder { border:1px solid blue }</style>");
		Console.WriteLine("<body>");
		Console.WriteLine("<h1>Variations Analysis  Run At: {0}</h1>", DateTime.Now);
		WriteLabelsReport();
		Console.WriteLine("<h2>Variations Source Hierarchy</h2>");
		Console.WriteLine("<table class='tableBorder' cellspacing='0px' cellpadding='0px'>");
		string format = "<thead><tr><th class='cellBorder'>{0}</th><th class='cellBorder'>{1}</th><th class='cellBorder'>{2}</th><th class='cellBorder'>{3}</th><th class='cellBorder'>{4}</th><th class='cellBorder'>{5}</th></tr></thead>";
		string format2 = "<tr><td class='cellBorder'>{0}</td><td class='cellBorder'>{1}</td><td class='cellBorder'>{2}</td><td class='cellBorder'>{3}</td><td class='cellBorder'>{4}</td><td class='cellBorder'>{5}</td></tr>";
		Console.WriteLine(format, reportTable.Columns[0], reportTable.Columns[1], reportTable.Columns[2], reportTable.Columns[3], reportTable.Columns[4], reportTable.Columns[5]);
		foreach (DataRow row in reportTable.Rows)
		{
			Console.WriteLine(format2, row.ItemArray);
		}
		Console.WriteLine("</table>");
		WriteRelationsReport();
		Console.WriteLine("</body></html>");
	}

	private void WriteLabelsReport()
	{
		string format = "<ol>{0}";
		string format2 = "<li>{0}</li>";
		Console.WriteLine("<h2>Variations Labels</h2>");
		Console.WriteLine(format, "");
		foreach (VariationLabel label in labels)
		{
			Console.WriteLine(format2, label.Title);
		}
		Console.WriteLine("</ol>");
	}

	private void WriteRelationsReport()
	{
		string format = "<thead><tr><th class='cellBorder'>{0}</th><th class='cellBorder'>{1}</th></tr></thead>";
		string rowformat = "<tr><td class='cellBorder'>{0}</td><td class='cellBorder'>{1}</td></tr>";
		Console.WriteLine("<h2>Variations Relationships List</h2>");
		Console.WriteLine("<table class='tableBorder' cellspacing='0px' cellpadding='0px'>");
		Console.WriteLine(format, "GroupGuid", "ObjectID");
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper();
		camlQueryHelper.AddOrderByClause("GroupGuid", sortAscending: true);
		SPQuery query = camlQueryHelper.Query;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(relationshipList, query, delegate(SPListItem item)
		{
			string groupGuidProperty = RelationshipListUtility.GetGroupGuidProperty(item);
			string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(item);
			Console.WriteLine(rowformat, groupGuidProperty, objectUrlInServerRelativeForm);
		}, null);
		Console.WriteLine("</table>");
	}

	internal void ApplyPreOrder(NodeOperator op, PublishingWeb area, out uint numaffected)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		numaffected = 0u;
		op(area);
		checked
		{
			numaffected++;
			SPWebCollection subwebsForCurrentUser = area.Web.GetSubwebsForCurrentUser();
			foreach (SPWeb item in (SPBaseCollection)subwebsForCurrentUser)
			{
				SPWeb web = item;
				uint numaffected2 = 0u;
				if (PublishingWeb.IsPublishingWeb(web))
				{
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
					ApplyPreOrder(op, publishingWeb, out numaffected2);
					numaffected += numaffected2;
				}
			}
			area?.Close();
		}
	}

	internal void Analyze(PublishingWeb sourceArea)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		Console.Error.WriteLine("Analyzing Publishing Web '{0}'", sourceArea.Url);
		DataRow dataRow = reportTable.NewRow();
		string text = (string)(dataRow["Source Url"] = sourceArea.Web.ServerRelativeUrl);
		if (sourceArea.IsMarkedAsInVariationSourceHierarchy)
		{
			dataRow["In Source"] = "Yes";
		}
		else if (analyzeAndFix)
		{
			sourceArea.IsMarkedAsInVariationSourceHierarchy = true;
			dataRow["In Source"] = "Yes";
		}
		else
		{
			dataRow["In Source"] = "No";
		}
		string variationGroupId = sourceArea.VariationGroupId;
		SPListItemCollection val = null;
		if (string.IsNullOrEmpty(variationGroupId))
		{
			dataRow["Group Guid"] = string.Empty;
			dataRow["Group Peer"] = "None";
		}
		else
		{
			dataRow["Group Guid"] = variationGroupId;
			val = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, variationGroupId);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPListItem item2 in (SPBaseCollection)val)
			{
				SPListItem item = item2;
				string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(item);
				if (!text.Equals(objectUrlInServerRelativeForm, StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append(objectUrlInServerRelativeForm);
					stringBuilder.Append("<br>");
				}
			}
			dataRow["Group Peer"] = stringBuilder.ToString();
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = false;
		foreach (VariationLabel label in labels)
		{
			string title = label.Title;
			if (title.Equals(sourceLabel, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text2 = VariationsHelper.GetPeerUrlFromVariants(val, label);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = CommonUtilities.ConcatUrls(variationsRootUrl, title);
				string text3 = text.Substring(variationsSourceRootUrl.Length);
				if (!string.IsNullOrEmpty(text3))
				{
					text2 = CommonUtilities.ConcatUrls(text2, text3);
				}
			}
			string value = string.Empty;
			SPWeb val2 = null;
			try
			{
				val2 = site.OpenWeb(text2);
				if (!val2.Exists)
				{
					continue;
				}
				if (analyzeAndFix)
				{
					flag = FixWeb(sourceArea.Web, val2, label.ItemUniqueId);
				}
				value = VariationsHelper.GetVariationsGroupGuid(val2);
				goto IL_0238;
			}
			catch (FileNotFoundException)
			{
			}
			finally
			{
				if (val2 != null)
				{
					val2.Close();
				}
			}
			continue;
			IL_0238:
			stringBuilder2.Append(text2);
			stringBuilder2.Append(" (");
			stringBuilder2.Append(value);
			stringBuilder2.Append(")");
			stringBuilder2.Append("<br>");
		}
		if (stringBuilder2.Length == 0)
		{
			stringBuilder2.Append("None");
		}
		dataRow["Url Peer"] = stringBuilder2.ToString();
		if (analyzeAndFix && !flag)
		{
			FixWeb(sourceArea.Web, null, Guid.Empty);
		}
		SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, sourceArea.VariationGroupId, text);
		dataRow["In Relationship List"] = ((relationshipListEntryWithGroupIdAndObjectUrl != null) ? "Yes" : "No");
		reportTable.Rows.Add(dataRow);
		AnalyzeLists(sourceArea);
		AnalyzePages(sourceArea);
	}

	private bool FixWeb(SPWeb sourceWeb, SPWeb targetWeb, Guid targetLabelID)
	{
		bool flag = false;
		string text = VariationsHelper.GetVariationsGroupGuid(sourceWeb);
		if (targetWeb == null)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = sourceWeb.ID.ToString();
				Console.Error.WriteLine("\tAssigning source web '{0}' to have GroupGuid '{1}'", sourceWeb.ServerRelativeUrl, text);
				VariationsHelper.SetVariationsGroupGuid(sourceWeb, text);
			}
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, text, targetLabelID);
			return true;
		}
		string variationsGroupGuid = VariationsHelper.GetVariationsGroupGuid(targetWeb);
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(variationsGroupGuid))
		{
			Console.Error.WriteLine("\tFixing source web '{0}' to have GroupGuid '{1}'", sourceWeb.ServerRelativeUrl, variationsGroupGuid);
			VariationsHelper.SetVariationsGroupGuid(sourceWeb, variationsGroupGuid);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, variationsGroupGuid, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, targetWeb, variationsGroupGuid, targetLabelID);
			return true;
		}
		if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(variationsGroupGuid))
		{
			Console.Error.WriteLine("\tFixing target web '{0}' to have GroupGuid '{1}'", targetWeb.ServerRelativeUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetWeb, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, text, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, targetWeb, text, targetLabelID);
			return true;
		}
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text))
		{
			text = sourceWeb.ID.ToString();
			Console.Error.WriteLine("\tAssigning source web '{0}' and target web '{1}' to have GroupGuid '{2}'", sourceWeb.ServerRelativeUrl, targetWeb.ServerRelativeUrl, text);
			VariationsHelper.SetVariationsGroupGuid(sourceWeb, text);
			VariationsHelper.SetVariationsGroupGuid(targetWeb, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, text, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, targetWeb, text, targetLabelID);
			return true;
		}
		if (!text.Equals(variationsGroupGuid))
		{
			Console.Error.WriteLine("\tFixing target web '{0}' to have GroupGuid '{1}'", targetWeb.ServerRelativeUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetWeb, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, text, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, targetWeb, variationsGroupGuid, text, targetLabelID);
			return true;
		}
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, sourceWeb, text, targetLabelID);
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, targetWeb, text, targetLabelID);
		return true;
	}

	private void AnalyzePages(PublishingWeb sourceArea)
	{
		if (sourceArea == null || sourceArea.PagesList == null)
		{
			return;
		}
		string sourceWebUrl = sourceArea.Web.ServerRelativeUrl;
		int total = labels.Count;
		PublishingWeb[] targetAreas = new PublishingWeb[total];
		checked
		{
			for (int i = 0; i < total; i++)
			{
				VariationLabel variationLabel = labels[i];
				if (!sourceLabel.Equals(variationLabel.Title))
				{
					targetAreas[i] = sourceArea.GetVariation(variationLabel);
				}
			}
			sourceArea.IterateOverAllPages(delegate(PublishingPage sourcePage)
			{
				//IL_0102: Unknown result type (might be due to invalid IL or missing references)
				//IL_0109: Expected O, but got Unknown
				string text = CommonUtilities.ConcatUrls(sourceWebUrl, sourcePage.Url);
				if (sourcePage.IsOnHold)
				{
					Console.Error.WriteLine("\tSkip source page '{0}' because there is a Hold applied on it.", text);
				}
				else if (sourcePage.IsRecord)
				{
					Console.Error.WriteLine("\tSkip source page '{0}' because it is a Record.", text);
				}
				else
				{
					DataRow dataRow = reportTable.NewRow();
					dataRow["Source Url"] = text;
					if (sourceArea.IsMarkedAsInVariationSourceHierarchy)
					{
						dataRow["In Source"] = "Yes";
					}
					else
					{
						dataRow["In Source"] = "No";
					}
					string variationGroupGuid = GetVariationGroupGuid(sourcePage);
					SPListItemCollection val = null;
					if (string.IsNullOrEmpty(variationGroupGuid))
					{
						dataRow["Group Guid"] = string.Empty;
						dataRow["Group Peer"] = "None";
					}
					else
					{
						dataRow["Group Guid"] = variationGroupGuid;
						val = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, variationGroupGuid);
						StringBuilder stringBuilder = new StringBuilder();
						foreach (SPListItem item2 in (SPBaseCollection)val)
						{
							SPListItem item = item2;
							string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(item);
							if (!text.Equals(objectUrlInServerRelativeForm, StringComparison.OrdinalIgnoreCase))
							{
								stringBuilder.Append(objectUrlInServerRelativeForm);
								stringBuilder.Append("<br>");
							}
						}
						dataRow["Group Peer"] = stringBuilder.ToString();
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					bool flag = false;
					for (int j = 0; j < total; j++)
					{
						string title = labels[j].Title;
						if (!title.Equals(sourceLabel, StringComparison.OrdinalIgnoreCase))
						{
							PublishingWeb publishingWeb = targetAreas[j];
							if (publishingWeb != null && publishingWeb.PagesList != null)
							{
								string serverRelativeUrl = publishingWeb.Web.ServerRelativeUrl;
								string text2 = VariationsHelper.GetPeerUrlFromVariants(val, labels[j]);
								if (string.IsNullOrEmpty(text2))
								{
									text2 = CommonUtilities.ConcatUrls(publishingWeb.PagesList.RootFolder.ServerRelativeUrl, sourcePage.getFolderUrl());
									text2 = CommonUtilities.ConcatUrls(text2, sourcePage.Name);
								}
								PublishingPage publishingPage = null;
								SPWeb val2 = null;
								try
								{
									try
									{
										publishingPage = publishingWeb.GetPublishingPage(text2);
									}
									catch (SPException)
									{
										try
										{
											val2 = sourceArea.Web.Site.OpenWeb(text2);
											if (val2 != null && val2.Exists)
											{
												SPListItem listItem = val2.GetListItem(text2);
												if (listItem != null && PublishingPage.IsPublishingPage(listItem))
												{
													publishingPage = PublishingPage.GetPublishingPage(listItem);
												}
											}
										}
										catch (SPException)
										{
										}
										catch (ArgumentException)
										{
										}
										catch (FileNotFoundException)
										{
										}
									}
									if (publishingPage != null)
									{
										if (analyzeAndFix)
										{
											flag = FixPage(sourcePage, text, sourceWebUrl, publishingPage, text2, serverRelativeUrl);
										}
										string variationGroupId = publishingPage.VariationGroupId;
										stringBuilder2.Append(text2);
										stringBuilder2.Append(" (");
										stringBuilder2.Append(variationGroupId);
										stringBuilder2.Append(")");
										stringBuilder2.Append("<br>");
									}
								}
								finally
								{
									if (val2 != null)
									{
										val2.Close();
									}
								}
							}
						}
					}
					if (stringBuilder2.Length == 0)
					{
						stringBuilder2.Append("None");
					}
					dataRow["Url Peer"] = stringBuilder2.ToString();
					if (analyzeAndFix && !flag)
					{
						FixPage(sourcePage, text, sourceWebUrl, null, null, null);
					}
					SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, sourcePage.VariationGroupId, text);
					dataRow["In Relationship List"] = ((relationshipListEntryWithGroupIdAndObjectUrl != null) ? "Yes" : "No");
					reportTable.Rows.Add(dataRow);
				}
			});
			for (int num = 0; num < total; num++)
			{
				if (targetAreas[num] != null)
				{
					PublishingWeb.CloseFull(targetAreas[num]);
				}
			}
		}
	}

	private string GetVariationGroupGuid(PublishingPage page)
	{
		string text = page.VariationGroupId;
		if (string.IsNullOrEmpty(text))
		{
			string urlFieldValue = CommonUtilities.GetUrlFieldValue(page.ListItem, FieldId.VariationRelationshipLink);
			if (!string.IsNullOrEmpty(urlFieldValue))
			{
				urlFieldValue = CommonUtilities.GetSiteRelativeUrlFromFullUrl(urlFieldValue);
				SPListItem val = null;
				try
				{
					val = site.RootWeb.GetListItem(urlFieldValue);
				}
				catch (FileNotFoundException)
				{
					val = null;
				}
				if (val != null)
				{
					string groupGuidProperty = RelationshipListUtility.GetGroupGuidProperty(val);
					Guid empty = Guid.Empty;
					try
					{
						empty = new Guid(groupGuidProperty);
					}
					catch (FormatException)
					{
						empty = Guid.Empty;
					}
					if (!empty.Equals(Guid.Empty))
					{
						text = empty.ToString();
					}
				}
			}
		}
		return text;
	}

	private bool FixPage(PublishingPage sourcePage, string sourcePageUrl, string sourceWebUrl, PublishingPage targetPage, string targetPageUrl, string targetWebUrl)
	{
		bool flag = false;
		string text = sourcePage.VariationGroupId;
		if (targetPage == null)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = sourcePage.ListItem.UniqueId.ToString();
				Console.Error.WriteLine("\tAssigning source page '{0}' to have GroupGuid '{1}'", sourcePageUrl, text);
				VariationsHelper.SetVariationsGroupGuid(sourcePage, text);
			}
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourcePageUrl, sourceWebUrl);
			return true;
		}
		if (targetPage.IsOnHold)
		{
			Console.Error.WriteLine("\tSkip target page '{0}' because there is a Hold applied on it.", targetPageUrl);
			return false;
		}
		if (targetPage.IsRecord)
		{
			Console.Error.WriteLine("\tSkip target page '{0}' because it is a Record.", targetPageUrl);
			return false;
		}
		string variationGroupId = targetPage.VariationGroupId;
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(variationGroupId))
		{
			Console.Error.WriteLine("\tFixing source page '{0}' to have GroupGuid '{1}'", sourcePageUrl, variationGroupId);
			VariationsHelper.SetVariationsGroupGuid(sourcePage, variationGroupId);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, variationGroupId, sourcePageUrl, sourceWebUrl);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, variationGroupId, targetPageUrl, targetWebUrl);
			return true;
		}
		if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(variationGroupId))
		{
			Console.Error.WriteLine("\tFixing target page '{0}' to have GroupGuid '{1}'", targetPageUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetPage, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourcePageUrl, sourceWebUrl);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, targetPageUrl, targetWebUrl);
			return true;
		}
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(variationGroupId))
		{
			text = sourcePage.ListItem.UniqueId.ToString();
			Console.Error.WriteLine("\tAssigning source page '{0}' and target page '{1}' to have GroupGuid '{2}'", sourcePageUrl, targetPageUrl, text);
			VariationsHelper.SetVariationsGroupGuid(sourcePage, text);
			VariationsHelper.SetVariationsGroupGuid(targetPage, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourcePageUrl, sourceWebUrl);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, targetPageUrl, targetWebUrl);
			return true;
		}
		if (!text.Equals(variationGroupId))
		{
			Console.Error.WriteLine("\tFixing target page '{0}' to have GroupGuid '{1}'", targetPageUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetPage, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourcePageUrl, sourceWebUrl);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, variationGroupId, text, targetPageUrl, targetWebUrl);
			return true;
		}
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourcePageUrl, sourceWebUrl);
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, targetPageUrl, targetWebUrl);
		return true;
	}

	private void AnalyzeLists(PublishingWeb sourceArea)
	{
		if (sourceArea == null)
		{
			return;
		}
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessLists(sourceArea.Web.Lists, delegate(SPList list)
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected O, but got Unknown
			MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(list);
			if (MultiLingualResourceList.IsMultiLingualResource(list))
			{
				string serverRelativeUrl = sourceArea.Web.ServerRelativeUrl;
				string rootFolderUrl = multiLingualResourceList.RootFolderUrl;
				DataRow dataRow = reportTable.NewRow();
				dataRow["Source Url"] = rootFolderUrl;
				if (sourceArea.IsMarkedAsInVariationSourceHierarchy)
				{
					dataRow["In Source"] = "Yes";
				}
				else
				{
					dataRow["In Source"] = "No";
				}
				bool created;
				string text = multiLingualResourceList.EnsureVariationGroupId(out created).ToString();
				SPListItemCollection val = null;
				if (string.IsNullOrEmpty(text))
				{
					dataRow["Group Guid"] = string.Empty;
					dataRow["Group Peer"] = "None";
				}
				else
				{
					dataRow["Group Guid"] = text;
					val = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, text);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPListItem item2 in (SPBaseCollection)val)
					{
						SPListItem item = item2;
						string objectUrlInServerRelativeForm = RelationshipListUtility.GetObjectUrlInServerRelativeForm(item);
						if (!rootFolderUrl.Equals(objectUrlInServerRelativeForm, StringComparison.OrdinalIgnoreCase))
						{
							stringBuilder.Append(objectUrlInServerRelativeForm);
							stringBuilder.Append("<br>");
						}
					}
					dataRow["Group Peer"] = stringBuilder.ToString();
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				bool flag = false;
				foreach (VariationLabel label in labels)
				{
					string title = label.Title;
					if (!title.Equals(sourceLabel, StringComparison.OrdinalIgnoreCase))
					{
						string text2 = VariationsHelper.GetPeerUrlFromVariants(val, label);
						if (string.IsNullOrEmpty(text2))
						{
							text2 = CommonUtilities.ConcatUrls(variationsRootUrl, title);
							string text3 = rootFolderUrl.Substring(variationsSourceRootUrl.Length);
							if (!string.IsNullOrEmpty(text3))
							{
								text2 = CommonUtilities.ConcatUrls(text2, text3);
							}
						}
						PublishingWeb variation = sourceArea.GetVariation(label);
						SPList val2 = null;
						string empty = string.Empty;
						string targetWebUrl = string.Empty;
						SPWeb val3 = null;
						try
						{
							string text4 = CommonUtilities.ConcatUrls(variationsRootUrl, title);
							val3 = sourceArea.Web.Site.OpenWeb(text4);
							targetWebUrl = val3.ServerRelativeUrl;
							if (val3 != null && val3.Exists)
							{
								val2 = val3.GetList(text2);
								empty = val2.ID.ToString();
							}
						}
						catch (ArgumentException)
						{
						}
						catch (SPException)
						{
						}
						catch (FileNotFoundException)
						{
						}
						if (val2 != null)
						{
							MultiLingualResourceList multiLingualResourceList2 = new MultiLingualResourceList(val2);
							empty = multiLingualResourceList2.EnsureVariationGroupId(out created).ToString();
							if (analyzeAndFix)
							{
								flag = FixList(multiLingualResourceList, rootFolderUrl, serverRelativeUrl, multiLingualResourceList2, text2, targetWebUrl, label.ItemUniqueId);
							}
							if (val3 != null)
							{
								val3.Close();
							}
							if (variation != null)
							{
								PublishingWeb.CloseFull(variation);
							}
							stringBuilder2.Append(text2);
							stringBuilder2.Append(" (");
							stringBuilder2.Append(empty);
							stringBuilder2.Append(")");
							stringBuilder2.Append("<br>");
						}
					}
				}
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.Append("None");
				}
				dataRow["Url Peer"] = stringBuilder2.ToString();
				if (analyzeAndFix && !flag)
				{
					FixList(multiLingualResourceList, rootFolderUrl, serverRelativeUrl, null, null, null, Guid.Empty);
				}
				SPListItem relationshipListEntryWithGroupIdAndObjectUrl = RelationshipListUtility.GetRelationshipListEntryWithGroupIdAndObjectUrl(relationshipList, text, rootFolderUrl);
				dataRow["In Relationship List"] = ((relationshipListEntryWithGroupIdAndObjectUrl != null) ? "Yes" : "No");
				reportTable.Rows.Add(dataRow);
			}
		}, delegate(SPList list, Exception e)
		{
			Console.Error.WriteLine("\tFailed to process list {0} : {1}", list.Title, e.Message);
			return false;
		});
	}

	private bool FixList(MultiLingualResourceList sourceList, string sourceListUrl, string sourceWebUrl, MultiLingualResourceList targetList, string targetListUrl, string targetWebUrl, Guid targetLabelID)
	{
		bool flag = false;
		string text = sourceList.VariationGroupId.ToString();
		if (targetList == null)
		{
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourceListUrl, sourceWebUrl, targetLabelID);
			return true;
		}
		string text2 = targetList.VariationGroupId.ToString();
		if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			Console.Error.WriteLine("\tFixing target page '{0}' to have GroupGuid '{1}'", targetListUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetList, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourceListUrl, sourceWebUrl, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, targetListUrl, targetWebUrl, targetLabelID);
			return true;
		}
		if (!text.Equals(text2))
		{
			Console.Error.WriteLine("\tFixing target page '{0}' to have GroupGuid '{1}'", targetListUrl, text);
			VariationsHelper.SetVariationsGroupGuid(targetList, text);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourceListUrl, sourceWebUrl, targetLabelID);
			VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text2, text, targetListUrl, targetWebUrl, targetLabelID);
			return true;
		}
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, sourceListUrl, sourceWebUrl, targetLabelID);
		VariationsHelper.AddUpdateRelationshipListItem(relationshipList, text, targetListUrl, targetWebUrl, targetLabelID);
		return true;
	}
}
