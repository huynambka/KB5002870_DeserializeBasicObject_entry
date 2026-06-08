using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPDiscussionsListUpgradeFeatureReceiver : SPFeatureReceiver
{
	private const int managedViewID = 5;

	private const int featuredViewID = 7;

	private const int managedRowLimit = 30;

	private const int featuredRowLimit = 30;

	private string[] fieldsForFlatView = new string[11]
	{
		"Body", "TrimmedBody", "Author", "Created", "ItemChildCount", "MyEditor", "ParentItemEditor", "ParentItemID", "BestAnswerId", "Modified",
		"IsFeatured"
	};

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

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb web))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("EnsureFeaturedDiscussions"))
		{
			EnsureFeaturedDiscussions(web, feature);
		}
		if (upgradeActionName.Equals("EnsureDisableGridEditing"))
		{
			EnsureDisableGridEditing(web, feature);
		}
		if (upgradeActionName.Equals("FixupViewJSLink"))
		{
			FixupViewJSLink(web, feature);
		}
		if (upgradeActionName.Equals("SetPagingRowLimitForViews"))
		{
			SetPagingRowLimitForViews(web, feature);
		}
	}

	private void EnsureDisableGridEditing(SPWeb web, SPFeature feature)
	{
		foreach (SPList list in web.Lists)
		{
			if (list.TemplateFeatureId == feature.DefinitionId)
			{
				try
				{
					list.DisableGridEditing = true;
					list.Update();
				}
				catch (SPException ex)
				{
					Log.WarningTag(3470563u, "SPDiscussionsListUpgradeFeatureReceiver.EnsureDisableGridEditing: Failed to update DisableGridEditing property for '{0}'. Details: '{1}'.", list.RootFolder.Url, ex);
				}
			}
		}
	}

	private void EnsureFeaturedDiscussions(SPWeb web, SPFeature feature)
	{
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\discussionslist\\discuss\\", 15);
		string url = Path.Combine(versionedGenericSetupPath, "schema.xml");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(url))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement xmlElement = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 7 + "\"]") as XmlElement;
		XmlElement xmlElement2 = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 5 + "\"]") as XmlElement;
		string value = xmlElement2.Attributes["DisplayName"].Value;
		StringCollection stringCollectionFieldsFromXml = GetStringCollectionFieldsFromXml(xmlElement2);
		string innerXml = xmlElement2.SelectSingleNode("descendant::Query").InnerXml;
		string value2 = xmlElement.Attributes["DisplayName"].Value;
		StringCollection stringCollectionFieldsFromXml2 = GetStringCollectionFieldsFromXml(xmlElement);
		string innerXml2 = xmlElement.SelectSingleNode("descendant::Query").InnerXml;
		List<Guid> list = new List<Guid>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2.TemplateFeatureId == feature.DefinitionId)
			{
				list.Add(list2.ID);
			}
		}
		foreach (Guid item in list)
		{
			SPList sPList2 = web.Lists[item];
			SPView sPView = sPList2.Views.Add(value, stringCollectionFieldsFromXml, innerXml, string.Empty, string.Empty, 30u, bPaged: false, bMakeViewDefault: false, SPViewCollection.SPViewType.Html, bPersonalView: false, 5);
			SPView sPView2 = sPList2.Views.Add(value2, stringCollectionFieldsFromXml2, innerXml2, string.Empty, string.Empty, 30u, bPaged: false, bMakeViewDefault: false, SPViewCollection.SPViewType.Html, bPersonalView: false, 7);
			sPView.Update();
			sPView2.Update();
		}
	}

	private void FixupViewJSLink(SPWeb web, SPFeature feature)
	{
		for (int i = 0; i < web.Lists.Count; i++)
		{
			SPList sPList = web.Lists[i];
			if (!(sPList.TemplateFeatureId == feature.DefinitionId))
			{
				continue;
			}
			for (int j = 0; j < sPList.Views.Count; j++)
			{
				SPView sPView = sPList.Views[j];
				if (!int.TryParse(sPView.BaseViewID, out var result))
				{
					continue;
				}
				bool flag = false;
				if (result > 1 && result < 8 && sPView.JSLink != null && sPView.JSLink.Length > 0)
				{
					if (sPView.JSLink != null)
					{
						sPView.JSLink += "|sp.ui.discussions.js";
					}
					else
					{
						sPView.JSLink = "sp.ui.discussions.js";
					}
					flag = true;
				}
				if (result == 2)
				{
					string[] array = fieldsForFlatView;
					foreach (string text in array)
					{
						if (sPList.Fields.ContainsField(text) && !sPView.ViewFields.Exists(text))
						{
							sPView.ViewFields.Add(text);
							flag = true;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				try
				{
					sPView.Update();
				}
				catch (SPException ex)
				{
					if (result == 2 && sPView.Url.EndsWith("/flat.aspx", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							SPFile file = web.GetFile(sPView.Url);
							if (file != null && file.Exists && file.CheckOutType != SPFile.SPCheckOutType.None)
							{
								file.UndoCheckOut();
								file.Update();
								sPView.Update();
							}
						}
						catch (SPException ex2)
						{
							Log.WarningTag(2744346u, "SPDiscussionsListUpgradeFeatureReceiver.FixupViewJSLink: Failed to undo checkout and retry SPView update therefore adding O15 fields and JSLink was skipped on view '{0}'. Details: '{1}'.", sPView.Url, ex2);
						}
					}
					else
					{
						Log.WarningTag(2744347u, "SPDiscussionsListUpgradeFeatureReceiver.FixupViewJSLink: Skipping adding O15 fields and JSLink to view '{0}' because the view could not be updated. Details: '{1}'", sPView.Url, ex);
					}
				}
			}
		}
	}

	private StringCollection GetStringCollectionFieldsFromXml(XmlElement element)
	{
		StringCollection stringCollection = new StringCollection();
		XmlNodeList xmlNodeList = element.SelectNodes("descendant::FieldRef");
		foreach (XmlNode item in xmlNodeList)
		{
			stringCollection.Add(item.Attributes["Name"].Value);
		}
		return stringCollection;
	}

	private void SetPagingRowLimitForViews(SPWeb web, SPFeature feature)
	{
		Log.InfoTag(2478624u, "Begin SetPagingRowLimitForViews() [SPWeb Url=" + web.Url + "]");
		List<Guid> list = new List<Guid>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2.TemplateFeatureId == feature.DefinitionId)
			{
				list.Add(list2.ID);
			}
		}
		foreach (Guid item in list)
		{
			SPList sPList2 = web.Lists[item];
			SPViewCollection views = sPList2.Views;
			for (int i = 0; i < views.Count; i++)
			{
				SPView sPView = views[i];
				if ((sPView.BaseViewID == "5" || sPView.BaseViewID == "6" || sPView.BaseViewID == "7") && !sPView.Paged && sPView.RowLimit == int.MaxValue)
				{
					Log.InfoTag(2478625u, "Updating view with Url temp:" + sPView.Url);
					sPView.Paged = true;
					sPView.RowLimit = 20u;
					sPView.Update();
				}
			}
		}
		Log.InfoTag(2478626u, "End SetPagingRowLimitForViews() [SPWeb Url=" + web.Url + "]");
	}
}
