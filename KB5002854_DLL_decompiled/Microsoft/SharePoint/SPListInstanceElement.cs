using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPListInstanceElement : SPElementDefinition
{
	internal const string c_tagDataSource = "DataSource";

	public string FeatureId => GetRootAttrVal("FeatureId");

	public bool RootWebOnly => GetRootAttrIsTrue("RootWebOnly");

	public string TemplateType => GetRootAttrVal("TemplateType");

	public string Title => GetRootAttrVal("Title");

	public string TitleResourceToken
	{
		get
		{
			if (base.XmlDefinitionWithResourceTokens != null)
			{
				return SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Title");
			}
			return Title;
		}
	}

	public string Description => GetRootAttrVal("Description");

	public string DescriptionResourceToken
	{
		get
		{
			if (base.XmlDefinitionWithResourceTokens != null)
			{
				return SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Description");
			}
			return Description;
		}
	}

	public string Url => GetRootAttrVal("Url");

	public static string RootTag => "ListInstance";

	public string DocumentTemplate => GetRootAttrVal("DocumentTemplate");

	public string QuickLaunchUrl => GetRootAttrVal("QuickLaunchUrl");

	public string OnQuickLaunch => GetRootAttrVal("OnQuickLaunch");

	public string CustomSchema => GetRootAttrVal("CustomSchema");

	public string HyperlinkBaseUrl => GetRootAttrVal("HyperlinkBaseUrl");

	internal bool? Hidden => SPUtility.XmlIsAttrTrueOrNull(base.XmlDefinition, "Hidden");

	internal bool? VersioningEnabled => SPUtility.XmlIsAttrTrueOrNull(base.XmlDefinition, "VersioningEnabled");

	internal XmlNode DataSourceNode
	{
		get
		{
			string xpath = SPFeatureDefinition.WssPrefix + "DataSource";
			return base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
		}
	}

	internal override bool SupportsAppLogicUpgrade(SPWeb web)
	{
		SPList existingList = GetExistingList(web);
		if (existingList != null && (!VersioningEnabled.HasValue || existingList.EnableVersioning == VersioningEnabled.Value) && (!Hidden.HasValue || existingList.Hidden == Hidden.Value) && GetDataNode(base.XmlDefinition) == null)
		{
			return true;
		}
		return false;
	}

	private SPList GetExistingList(SPWeb web, bool fShouldDeleteExistingListIfNecessary = false)
	{
		SPList sPList = null;
		sPList = web.Lists.GetListByName(Title, bThrowException: false);
		if (sPList == null && !string.IsNullOrEmpty(Url))
		{
			string strUrl = SPUtility.ConcatUrls(web.ServerRelativeUrl, Url);
			try
			{
				sPList = web.GetList(strUrl);
			}
			catch (FileNotFoundException)
			{
				sPList = null;
			}
		}
		if (sPList != null)
		{
			int num = 100;
			if (!string.IsNullOrEmpty(TemplateType))
			{
				num = int.Parse(TemplateType, NumberFormatInfo.InvariantInfo);
			}
			if (num == 124)
			{
				ULS.SendTraceTag(5568085u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found list instance of Composed Looks list in a web template package.");
				XmlNode dataNode = GetDataNode(base.XmlDefinition);
				if (dataNode != null && dataNode.ChildNodes.Count > 0)
				{
					if (fShouldDeleteExistingListIfNecessary)
					{
						ULS.SendTraceTag(5568086u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list instance in the package has data, so delete the existing one that was provisioned by the GLOBAL#0 template.");
						sPList.AllowDeletion = true;
						sPList.Update();
						sPList.Delete();
						ULS.SendTraceTag(5568087u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted the existing Composed Looks list.");
					}
					sPList = null;
				}
				else
				{
					ULS.SendTraceTag(5568088u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The list instance in the package does not have data, so just use the existing one that was provisioned by the GLOBAL#0 template.");
				}
			}
		}
		return sPList;
	}

	private XmlNode GetDataNode(XmlNode xmlListInstance)
	{
		string xpath = SPElementDefinition.WssPrefix + "Data/" + SPElementDefinition.WssPrefix + "Rows";
		return xmlListInstance.SelectSingleNode(xpath, base.NamespaceManager);
	}

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		bool flag = base.FeatureDefinition.Scope == SPFeatureScope.Site;
		bool flag2 = true;
		if (!flag && RootWebOnly && !web.IsRootWeb)
		{
			flag2 = false;
		}
		if (flag2)
		{
			SPWeb web2 = ((!flag) ? web : site.RootWeb);
			SPList sPList = EnsureListExists(web2, SPSolutionExporter.IsGeneratedBySaveAsTemplate(props), base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm);
			if (!sPList.RestrictUserUpdates)
			{
				EnsureDataProvisioned(sPList);
			}
			else
			{
				ULS.SendTraceTag(2139019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Neglecting data in restricted list");
			}
		}
	}

	internal SPList EnsureListExists(SPWeb web, bool bCreateFromSTP, bool bUserFeature)
	{
		SPList sPList = GetExistingList(web, fShouldDeleteExistingListIfNecessary: true);
		if (sPList == null)
		{
			SPListTemplate.QuickLaunchOptions qlOpt = SPListTemplate.QuickLaunchOptions.Off;
			string strFeatureId = base.FeatureDefinition.Id.ToString();
			string strDataSource = null;
			string strDocTemplateType = null;
			string customSchemaXml = null;
			if (!string.IsNullOrEmpty(FeatureId))
			{
				strFeatureId = FeatureId;
			}
			if (!string.IsNullOrEmpty(DocumentTemplate))
			{
				strDocTemplateType = DocumentTemplate;
			}
			if (DataSourceNode != null)
			{
				strDataSource = DataSourceNode.OuterXml;
			}
			if (!string.IsNullOrEmpty(CustomSchema))
			{
				customSchemaXml = GetCustomSchemaXmlAsString();
			}
			if (SPUtility.StsCompareStrings(OnQuickLaunch, "TRUE") || !string.IsNullOrEmpty(QuickLaunchUrl))
			{
				qlOpt = SPListTemplate.QuickLaunchOptions.On;
			}
			SPListCollection.CreateFlags flags = (bCreateFromSTP ? SPListCollection.CreateFlags.FromSTP : SPListCollection.CreateFlags.None);
			string strTitle = (bUserFeature ? Title : TitleResourceToken);
			string strDescription = (bUserFeature ? Description : DescriptionResourceToken);
			int templateID = 100;
			if (!string.IsNullOrEmpty(TemplateType))
			{
				templateID = int.Parse(TemplateType, NumberFormatInfo.InvariantInfo);
			}
			Guid guid = web.Lists.CreateList(strTitle, strDescription, Url, strFeatureId, templateID, strDocTemplateType, strDataSource, customSchemaXml, base.FeatureDefinition, qlOpt, flags);
			sPList = ((!(guid != Guid.Empty)) ? null : web.Lists[guid]);
		}
		else
		{
			ULS.SendTraceTag(36776085u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip CreateList, Found list instance of either the same name or same Url, ListTitle '{0}' List Url '{1}' , element title '{2}', element Url '{3}'.", sPList.Title, sPList.RootFolderUrl, Title, Url);
		}
		bool flag = false;
		if (VersioningEnabled.HasValue && sPList.EnableVersioning != VersioningEnabled.Value)
		{
			sPList.EnableVersioning = VersioningEnabled.Value;
			flag = true;
		}
		if (Hidden.HasValue && sPList.Hidden != Hidden.Value)
		{
			sPList.Hidden = Hidden.Value;
			flag = true;
		}
		if (flag)
		{
			sPList.Update();
		}
		return sPList;
	}

	private string GetCustomSchemaXmlAsString()
	{
		SPFeatureDefinition featureDefinition = base.FeatureDefinition;
		string result = null;
		if (null != featureDefinition)
		{
			SPFeatureDefinitionContext sPFeatureDefinitionContext = featureDefinition.SPFeatureDefinitionContext;
			using XmlTextReader xmlTextReader = sPFeatureDefinitionContext.LoadFileAsXmlTextReader(featureDefinition, CustomSchema);
			if (xmlTextReader != null)
			{
				using TextReader textReader = xmlTextReader.GetRemainder();
				result = textReader.ReadToEnd();
			}
		}
		return result;
	}

	internal void EnsureDataProvisioned(SPList list)
	{
		XmlNode xmlListInstance = base.XmlDefinition;
		string xmlContents = base.XmlDefinition.OuterXml;
		if (!string.IsNullOrEmpty(xmlContents) && SPUtility.PerformListIdFixup(list.ParentWeb.Site, list.ParentWeb, ref xmlContents))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlContents)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			xmlListInstance = xmlDocument.DocumentElement;
		}
		XmlNode dataNode = GetDataNode(xmlListInstance);
		if (dataNode == null || list == null)
		{
			return;
		}
		int num = 0;
		XmlNodeList xmlNodeList = dataNode.SelectNodes(SPElementDefinition.WssPrefix + "Row", base.NamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			SPListItem sPListItem = list.AddItem();
			sPListItem.ListItems.QueryInternal.DatesInUtc = true;
			XmlNode xmlNode2 = item.SelectSingleNode(SPElementDefinition.WssPrefix + "Field[@Name='FSObjType']", base.NamespaceManager);
			if (xmlNode2 != null)
			{
				sPListItem["FSObjType"] = xmlNode2.InnerText;
			}
			XmlNodeList xmlNodeList2 = item.SelectNodes(SPElementDefinition.WssPrefix + "Field", base.NamespaceManager);
			foreach (XmlNode item2 in xmlNodeList2)
			{
				XmlAttribute xmlAttribute = item2.Attributes["Name"];
				if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value) || xmlAttribute.Value.Equals("FSObjType", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (xmlAttribute.Value.Equals("ID", StringComparison.OrdinalIgnoreCase))
				{
					int num2 = Convert.ToInt32(item2.InnerText, CultureInfo.InvariantCulture);
					if (num2 > num)
					{
						num = num2;
					}
					sPListItem.SetIDForMigration(num2);
					continue;
				}
				if (xmlAttribute.Value.Equals("FileDirRef", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.IsNullOrEmpty(item2.InnerText))
					{
						string parentFolderForNewListItem = Url + '/' + item2.InnerText;
						sPListItem.SetParentFolderForNewListItem(parentFolderForNewListItem);
					}
					continue;
				}
				if (item2.InnerText == "<ows:TodayISO/>")
				{
					SPRegionalSettings regionalSettings = list.ParentWeb.RegionalSettings;
					sPListItem[xmlAttribute.Value] = regionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
					continue;
				}
				if (xmlAttribute.Value.Equals("SortType", StringComparison.Ordinal))
				{
					if ((SPFileSystemObjectType)Enum.Parse(typeof(SPFileSystemObjectType), item2.InnerText) == SPFileSystemObjectType.File)
					{
						sPListItem.SortType = SPFileSystemObjectType.File;
					}
					continue;
				}
				string text = item2.InnerText;
				SPField field = sPListItem.Fields.GetField(xmlAttribute.Value, bThrowException: false);
				if (field != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						if (SPFieldType.URL == field.Type)
						{
							SPWeb parentWeb = list.ParentWeb;
							if (parentWeb != null)
							{
								text = SPUtility.UrlFromPrefixedUrlCore(text, parentWeb.Url, parentWeb.Site.Url);
							}
						}
						if (field is RelatedItemsField relatedItemsField)
						{
							text = relatedItemsField.GetFieldValueForImport(text);
						}
					}
					sPListItem[xmlAttribute.Value] = text;
				}
				else
				{
					ULS.SendTraceTag(2097485u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to set field value to item in list '{0}' in site '{1}': Field '{2}' does not exist on list.", list.Title, list.ParentWeb.Url, xmlAttribute.Value);
				}
			}
			Exception ex = null;
			try
			{
				sPListItem.Update();
				if (!string.IsNullOrEmpty(HyperlinkBaseUrl))
				{
					SPLinkCollection forwardLinks = sPListItem.ForwardLinks;
					SPLink[] array = new SPLink[forwardLinks.Count];
					forwardLinks.CopyTo(array, 0);
					SPLink[] array2 = array;
					foreach (SPLink sPLink in array2)
					{
						Uri uri = ((sPLink.ServerRelativeUrl != null) ? new Uri(sPLink.ServerRelativeUrl, UriKind.Relative) : new Uri(sPLink.Url, UriKind.Absolute));
						Uri uri2 = SPUtility.RebaseWebUrl(uri, list.ParentWeb, HyperlinkBaseUrl);
						if (!uri.OriginalString.Equals(uri2.OriginalString, StringComparison.OrdinalIgnoreCase))
						{
							sPListItem.ReplaceLink(uri.OriginalString, uri2.OriginalString);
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
				ULS.SendExceptionTag(943221808u, ULSCat.msoulscat_WSS_General, ex, "Failed to add data to list '{0}' in site '{1}'.", list.Title, list.ParentWeb.Url);
			}
		}
		if (num <= 0)
		{
			return;
		}
		SPWeb parentWeb2 = list.ParentWeb;
		if (parentWeb2 != null)
		{
			num++;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetNextId(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, num);
			parentWeb2.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
	}
}
