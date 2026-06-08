using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPPictureLibraryUpgradeFeatureReceiver : SPFeatureReceiver
{
	private const int allPicturesViewID = 1;

	private const int singlePictViewID = 2;

	private const int explorerViewID = 3;

	private const int thumbnailsViewID = 6;

	private const int selectedPicturesViewID = 7;

	private const int slideShowViewID = 8;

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
		if (upgradeActionName.Equals("V2VUpgrade"))
		{
			DoV2VUpgrade(web, feature);
		}
	}

	private void DoV2VUpgrade(SPWeb web, SPFeature feature)
	{
		List<Guid> list = new List<Guid>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2.TemplateFeatureId == feature.DefinitionId)
			{
				list.Add(list2.ID);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\Features\\picturelibrary\\piclib\\", 15);
		string filename = Path.Combine(versionedGenericSetupPath, "schema.xml");
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(filename);
		XmlElement xmlElement = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 6 + "\"]") as XmlElement;
		string strViewName = "$Resources:core,piclibThumbnailsView;";
		StringCollection strCollViewFields = null;
		string innerXml = xmlElement.SelectSingleNode("descendant::Query").InnerXml;
		uint iRowLimit = 30u;
		XmlElement xmlElement2 = xmlDocument.SelectSingleNode("//View[@BaseViewID=\"" + 2 + "\"]") as XmlElement;
		string strViewName2 = "$Resources:core,piclibSinglePictView;";
		StringCollection strCollViewFields2 = null;
		string innerXml2 = xmlElement2.SelectSingleNode("descendant::Query").InnerXml;
		uint iRowLimit2 = 1u;
		foreach (Guid item in list)
		{
			SPList sPList2 = web.Lists[item];
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			SPView sPView = null;
			SPView sPView2 = null;
			foreach (SPView view in sPList2.Views)
			{
				if (int.TryParse(view.BaseViewID, out var result))
				{
					switch (result)
					{
					case 3:
					case 7:
					case 8:
						arrayList.Add(view);
						break;
					case 1:
						arrayList2.Add(view);
						break;
					case 2:
						sPView = view;
						break;
					case 6:
						sPView2 = view;
						break;
					}
				}
			}
			foreach (SPView item2 in arrayList2)
			{
				try
				{
					item2.DefaultView = false;
					item2.TabularView = true;
					item2.Update();
				}
				catch
				{
					Log.WarningTag(2889728u, string.Format(CultureInfo.InvariantCulture, "Error updating all pictures view for picture library {0} at Web {1}.", new object[2] { sPList2.Title, web.Url }));
				}
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				SPView sPView5 = (SPView)arrayList[i];
				try
				{
					sPView5.Delete();
				}
				catch
				{
					Log.WarningTag(2889729u, string.Format(CultureInfo.InvariantCulture, "Error deleting view for picture library {0} at Web {1}. It's possible that the view page is checked out.", new object[2] { sPList2.Title, web.Url }));
				}
			}
			try
			{
				if (sPView2 == null)
				{
					sPView2 = sPList2.Views.Add(strViewName, strCollViewFields, innerXml, string.Empty, string.Empty, iRowLimit, bPaged: true, bMakeViewDefault: true, SPViewCollection.SPViewType.Html, bPersonalView: false, 6);
					sPView2.Update();
				}
				FixupViewXml(xmlElement, sPView2);
			}
			catch
			{
				Log.WarningTag(2889730u, string.Format(CultureInfo.InvariantCulture, "Error creating default view for picture library {0} at Web {1}.", new object[2] { sPList2.Title, web.Url }));
			}
			try
			{
				if (sPView == null)
				{
					sPView = sPList2.Views.Add(strViewName2, strCollViewFields2, innerXml2, string.Empty, string.Empty, iRowLimit2, bPaged: true, bMakeViewDefault: false, SPViewCollection.SPViewType.Html, bPersonalView: false, 2);
					sPView.Update();
				}
				FixupViewXml(xmlElement2, sPView);
			}
			catch
			{
				Log.WarningTag(2889731u, string.Format(CultureInfo.InvariantCulture, "Error creating single picture view for picture library {0} at Web {1}.", new object[2] { sPList2.Title, web.Url }));
			}
		}
	}

	private static void FixupViewXml(XmlElement viewElement, SPView theView)
	{
		if (theView != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(theView.GetViewXml());
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//View");
			xmlNode.RemoveAll();
			xmlNode.InnerXml = viewElement.InnerXml;
			theView.SetViewXml(xmlNode.OuterXml);
			theView.Update();
		}
	}
}
