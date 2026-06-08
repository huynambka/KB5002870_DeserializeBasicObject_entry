using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class ContentTypeInfo
{
	private const string XmlDocumentElementFormat = "<XmlDocument NamespaceURI=\"{0}\">{1}</XmlDocument>";

	private const string PolicyXmlDocumentNodePath = "dm:XmlDocuments/dm:XmlDocument[@NamespaceURI='office.server.policy']";

	private const string SyncXmlDocumentNodePath = "dm:XmlDocuments/dm:XmlDocument[@NamespaceURI='Microsoft.SharePoint.Taxonomy.ContentTypeSync']";

	private const string AttributeName = "Name";

	private const string AttributeDisplayName = "DisplayName";

	private const string AttributeDescription = "Description";

	private const string AttributePushDownChanges = "PushDownChanges";

	private const string TrueString = "true";

	private const string FalseString = "false";

	private const string MUIFieldTitlePrefix = "_FieldTitle";

	private const string MUIFieldDescriptionPrefix = "_FieldDesc";

	private SPContentTypeId id;

	private string name;

	private Guid featureId = Guid.Empty;

	private Dictionary<Guid, string> fieldInfo;

	private XPathNavigator policyXml;

	private bool isReadOnly;

	private uint lcid;

	private bool previousValue;

	private Guid termStoreId;

	private bool shouldPushdown;

	private int numberOfLookupDefaultValue;

	private Dictionary<string, Dictionary<Guid, Term>> cachedTerms;

	private Dictionary<string, Dictionary<uint, string>> userResources;

	private StringCollection workflowAssociations;

	internal SPContentTypeId Id => id;

	internal string Name => name;

	internal Guid FeatureId => featureId;

	internal Dictionary<Guid, string> FieldInfo
	{
		get
		{
			if (fieldInfo == null)
			{
				fieldInfo = new Dictionary<Guid, string>();
			}
			return fieldInfo;
		}
	}

	internal XPathNavigator PolicyXml => policyXml;

	internal bool IsReadOnly => isReadOnly;

	internal Dictionary<string, Dictionary<uint, string>> UserResources
	{
		get
		{
			if (userResources == null)
			{
				userResources = new Dictionary<string, Dictionary<uint, string>>();
			}
			return userResources;
		}
	}

	internal StringCollection WorkflowAssociations
	{
		get
		{
			if (workflowAssociations == null)
			{
				workflowAssociations = new StringCollection();
			}
			return workflowAssociations;
		}
	}

	private Dictionary<string, Dictionary<Guid, Term>> CachedTerms
	{
		get
		{
			if (cachedTerms == null)
			{
				cachedTerms = new Dictionary<string, Dictionary<Guid, Term>>();
			}
			return cachedTerms;
		}
	}

	private ContentTypeInfo()
	{
	}

	internal static ContentTypeInfo GenerateContentTypeInfo(string folderPath, SPWeb targetWeb, bool shouldPushdown, Guid termStoreId, bool previousValue)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1664641592u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting content type information from the package");
		string manifestFile = GetManifestFile(folderPath);
		ContentTypeInfo contentTypeInfo = new ContentTypeInfo();
		bool needUpdate = false;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(manifestFile))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("dm", "urn:deployment-manifest-schema");
		contentTypeInfo.ReadResourceNodes(xPathNavigator, xmlNamespaceManager);
		contentTypeInfo.UpdateFields(targetWeb, xPathNavigator, xmlNamespaceManager, isNew: true, ref needUpdate);
		XPathNavigator contentTypeNode = GetContentTypeNode(xPathNavigator, xmlNamespaceManager);
		contentTypeInfo.id = new SPContentTypeId(contentTypeNode.GetAttribute("ID", ""));
		contentTypeInfo.UpdateContentTypeResource(targetWeb, contentTypeNode, isNew: true, ref needUpdate);
		string attribute = contentTypeNode.GetAttribute("FeatureId", "");
		if (!string.IsNullOrEmpty(attribute))
		{
			contentTypeInfo.featureId = new Guid(attribute);
		}
		string attribute2 = contentTypeNode.GetAttribute("ReadOnly", "");
		if (!string.IsNullOrEmpty(attribute2))
		{
			contentTypeInfo.isReadOnly = attribute2.Equals("TRUE", StringComparison.OrdinalIgnoreCase);
		}
		contentTypeInfo.policyXml = contentTypeNode.SelectSingleNode("dm:XmlDocuments/dm:XmlDocument[@NamespaceURI='office.server.policy']", xmlNamespaceManager);
		if (contentTypeInfo.PolicyXml != null)
		{
			string innerXml = contentTypeInfo.PolicyXml.InnerXml;
			byte[] bytes = Convert.FromBase64String(innerXml);
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			string innerXml2 = uTF8Encoding.GetString(bytes);
			contentTypeInfo.PolicyXml.InnerXml = innerXml2;
		}
		contentTypeInfo.UpdatePushdown(contentTypeNode, shouldPushdown, ref needUpdate);
		contentTypeInfo.UpdateXmlDocument(contentTypeNode, xmlNamespaceManager, termStoreId, previousValue, ref needUpdate);
		if (needUpdate)
		{
			xmlDocument.Save(manifestFile);
			contentTypeInfo.lcid = targetWeb.Language;
		}
		contentTypeInfo.LoadWorkflowAssociations(folderPath);
		return contentTypeInfo;
	}

	internal void Refresh(SPWeb targetWeb, string folderPath, bool newShouldPushdown, Guid newTermStoreId, bool newPreviousValue)
	{
		if (lcid != targetWeb.Language || shouldPushdown != newShouldPushdown || termStoreId != newTermStoreId || previousValue != newPreviousValue || numberOfLookupDefaultValue > 0)
		{
			bool needUpdate = false;
			string manifestFile = GetManifestFile(folderPath);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(manifestFile))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
			xmlNamespaceManager.AddNamespace("dm", "urn:deployment-manifest-schema");
			UpdateFields(targetWeb, xPathNavigator, xmlNamespaceManager, isNew: false, ref needUpdate);
			XPathNavigator contentTypeNode = GetContentTypeNode(xPathNavigator, xmlNamespaceManager);
			UpdateContentTypeResource(targetWeb, contentTypeNode, isNew: false, ref needUpdate);
			UpdatePushdown(contentTypeNode, newShouldPushdown, ref needUpdate);
			UpdateXmlDocument(contentTypeNode, xmlNamespaceManager, newTermStoreId, newPreviousValue, ref needUpdate);
			if (needUpdate)
			{
				xmlDocument.Save(manifestFile);
				lcid = targetWeb.Language;
			}
		}
	}

	private static XPathNavigator GetContentTypeNode(XPathNavigator navigator, XmlNamespaceManager namespaceManager)
	{
		return navigator.SelectSingleNode("/dm:SPObjects/dm:SPObject/dm:ContentType", namespaceManager);
	}

	private void ReadResourceNodes(XPathNavigator navigator, XmlNamespaceManager namespaceManager)
	{
		XPathNodeIterator xPathNodeIterator = navigator.Select("/dm:SPObjects/dm:SPObject/dm:Web/dm:Resources/dm:Resource", namespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			string attribute = xPathNodeIterator.Current.GetAttribute("Name", "");
			Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
			UserResources[attribute] = dictionary;
			if (!xPathNodeIterator.Current.MoveToChild("Data", "urn:deployment-manifest-schema"))
			{
				continue;
			}
			do
			{
				string attribute2 = xPathNodeIterator.Current.GetAttribute("Language", "");
				string attribute3 = xPathNodeIterator.Current.GetAttribute("Value", "");
				if (uint.TryParse(attribute2, out var result))
				{
					dictionary.Add(result, attribute3);
					continue;
				}
				ULS.SendTraceTag(1664641593u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Invalid lcid {0} in the content type package", attribute2);
			}
			while (xPathNodeIterator.Current.MoveToNext(XPathNodeType.Element));
		}
	}

	private void UpdatePushdown(XPathNavigator ctnode, bool newShouldPushdown, ref bool needUpdate)
	{
		if (shouldPushdown == newShouldPushdown)
		{
			return;
		}
		string attribute = ctnode.GetAttribute("PushDownChanges", "");
		if (!string.IsNullOrEmpty(attribute))
		{
			ctnode.MoveToAttribute("PushDownChanges", "");
			if ((!newShouldPushdown && attribute.Equals("true", StringComparison.OrdinalIgnoreCase)) || (newShouldPushdown && attribute.Equals("false", StringComparison.OrdinalIgnoreCase)))
			{
				ctnode.DeleteSelf();
				needUpdate = true;
			}
		}
		if (newShouldPushdown)
		{
			ctnode.CreateAttribute("dm", "PushDownChanges", "", "true");
			needUpdate = true;
		}
		shouldPushdown = newShouldPushdown;
	}

	private void UpdateXmlDocument(XPathNavigator ctnode, XmlNamespaceManager namespaceManager, Guid newTermStoreId, bool newPreviousValue, ref bool needUpdate)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		XPathNavigator xPathNavigator = ctnode.SelectSingleNode("dm:XmlDocuments/dm:XmlDocument[@NamespaceURI='Microsoft.SharePoint.Taxonomy.ContentTypeSync']", namespaceManager);
		if (termStoreId != newTermStoreId || previousValue != newPreviousValue || xPathNavigator == null)
		{
			if (xPathNavigator != null)
			{
				xPathNavigator.DeleteSelf();
				needUpdate = true;
			}
			if (ctnode.MoveToChild("XmlDocuments", "urn:deployment-manifest-schema"))
			{
				string newChild = string.Format(CultureInfo.InvariantCulture, "<XmlDocument NamespaceURI=\"{0}\">{1}</XmlDocument>", new object[2]
				{
					"Microsoft.SharePoint.Taxonomy.ContentTypeSync",
					SubscriberUtility.CreateXmlDocument(newTermStoreId, ((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref id)/*cast due to .constrained prefix*/).ToString(), newPreviousValue)
				});
				ctnode.AppendChild(newChild);
				needUpdate = true;
			}
			else
			{
				ULS.SendTraceTag(1630828601u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The downloaded content type XML does not have XmlDocuments element: {0}", ((object)Id/*cast due to .constrained prefix*/).ToString());
			}
			termStoreId = newTermStoreId;
			previousValue = newPreviousValue;
		}
	}

	internal static string GetManifestFile(string folderPath)
	{
		return Path.Combine(folderPath, "manifest1.xml");
	}

	internal static string GetSystemDataFile(string folderPath)
	{
		return Path.Combine(folderPath, "SystemData.xml");
	}

	private void LoadWorkflowAssociations(string folderPath)
	{
		ULS.SendTraceTag(1667773810u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Importing workflow associations");
		string text = Path.Combine(folderPath, "workflowassociation.xml");
		FileInfo fileInfo = new FileInfo(text);
		if (fileInfo.Exists)
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(text);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.ReadState != ReadState.EndOfFile)
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name.Equals("WorkflowAssociation", StringComparison.OrdinalIgnoreCase))
				{
					WorkflowAssociations.Add(xmlTextReader.ReadInnerXml());
				}
				else
				{
					xmlTextReader.Read();
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1667773811u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No workflow association for the imported content type is found");
		}
		ULS.SendTraceTag(1667773812u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Imported workflow associations");
	}

	private void UpdateFields(SPWeb targetWeb, XPathNavigator navigator, XmlNamespaceManager mgr, bool isNew, ref bool needUpdate)
	{
		if (!isNew && lcid == targetWeb.Language && numberOfLookupDefaultValue <= 0)
		{
			return;
		}
		XPathNodeIterator xPathNodeIterator = navigator.Select("/dm:SPObjects/dm:SPObject/dm:FieldTemplate/dm:Field", mgr);
		while (xPathNodeIterator.MoveNext())
		{
			string attribute = xPathNodeIterator.Current.GetAttribute("Name", "");
			if (isNew)
			{
				Guid key = new Guid(xPathNodeIterator.Current.GetAttribute("ID", ""));
				FieldInfo[key] = attribute;
			}
			UpdateResource(xPathNodeIterator.Current, "DisplayName", xPathNodeIterator.Current.GetAttribute("DisplayName", ""), targetWeb.Language, "_FieldTitle" + attribute, ref needUpdate);
			UpdateResource(xPathNodeIterator.Current, "Description", xPathNodeIterator.Current.GetAttribute("Description", ""), targetWeb.Language, "_FieldDesc" + attribute, ref needUpdate);
			if (isNew || numberOfLookupDefaultValue > 0)
			{
				UpdateLookupDefaultValue(targetWeb, isNew, attribute, xPathNodeIterator.Current, ref needUpdate);
			}
		}
	}

	private void UpdateLookupDefaultValue(SPWeb targetWeb, bool isNew, string fieldInternalName, XPathNavigator nodeNavigator, ref bool needUpdate)
	{
		string attribute = nodeNavigator.GetAttribute("Type", "");
		if ((!attribute.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) && !attribute.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase)) || !nodeNavigator.MoveToChild("Default", "urn:deployment-manifest-schema"))
		{
			return;
		}
		string value = nodeNavigator.Value;
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		TaxonomyFieldValueCollection fieldValueCollection = new TaxonomyFieldValueCollection(value);
		checked
		{
			if (isNew)
			{
				numberOfLookupDefaultValue++;
			}
			string text = null;
			string text2 = null;
			bool flag = false;
			bool flag2 = false;
			if (nodeNavigator.MoveToNext("Customization", "urn:deployment-manifest-schema"))
			{
				XPathNodeIterator xPathNodeIterator = nodeNavigator.SelectDescendants("Name", "urn:deployment-manifest-schema", matchSelf: false);
				while (xPathNodeIterator.MoveNext())
				{
					string value2 = xPathNodeIterator.Current.Value;
					if (value2.Equals("SspId", StringComparison.OrdinalIgnoreCase))
					{
						if (xPathNodeIterator.Current.MoveToNext("Value", "urn:deployment-manifest-schema"))
						{
							text = xPathNodeIterator.Current.Value;
							flag = true;
						}
					}
					else if (value2.Equals("TermSetId", StringComparison.OrdinalIgnoreCase) && xPathNodeIterator.Current.MoveToNext("Value", "urn:deployment-manifest-schema"))
					{
						text2 = xPathNodeIterator.Current.Value;
						flag2 = true;
					}
					if (flag && flag2)
					{
						break;
					}
				}
			}
			if (flag && flag2 && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				UpdateLookupDefaultValue(targetWeb.Site, nodeNavigator, fieldValueCollection, text, text2, ref needUpdate);
				return;
			}
			ULS.SendTraceTag(1717923892u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "A taxonomy field with default value is missing sspid or termset id in properties: {0}", nodeNavigator.InnerXml);
			throw new ContentTypeSyndicationException(Resources.GetFormattedString("ErrorInvalidTaxField", fieldInternalName));
		}
	}

	private void UpdateLookupDefaultValue(SPSite targetSite, XPathNavigator currentNode, TaxonomyFieldValueCollection fieldValueCollection, string termStoreIdString, string termSetIdString, ref bool needUpdate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool needUpdate2 = false;
		foreach (TaxonomyFieldValue item in fieldValueCollection)
		{
			UpdateLookupDefaultValue(targetSite, item, termStoreIdString, termSetIdString, stringBuilder, ref needUpdate2);
		}
		checked
		{
			if (stringBuilder.Length > 0)
			{
				if (needUpdate2)
				{
					if (currentNode.MoveToPrevious())
					{
						currentNode.SetValue(stringBuilder.ToString());
						needUpdate = true;
						ULS.SendTraceTag(1717923897u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Update the package with the new WSS Id");
					}
					else
					{
						ULS.SendTraceTag(1717924144u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to find default value node");
					}
				}
			}
			else if (currentNode.MoveToPrevious())
			{
				currentNode.DeleteSelf();
				numberOfLookupDefaultValue--;
				needUpdate = true;
			}
		}
	}

	private void UpdateLookupDefaultValue(SPSite targetSite, TaxonomyFieldValue fieldValue, string termStoreIdString, string termSetIdString, StringBuilder valueBuilder, ref bool needUpdate)
	{
		Guid storeId = new Guid(termStoreIdString);
		Guid termSetId = new Guid(termSetIdString);
		Guid termId = new Guid(fieldValue.TermGuid);
		int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(targetSite, storeId, termSetId, termId, includeDescendants: false, 1);
		int num = -1;
		if (wssIdsOfTerm.Length > 0)
		{
			num = wssIdsOfTerm[0];
			ULS.SendTraceTag(1717923893u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found the default term at {0} in the hidden list on site {1}", num, targetSite.Url);
		}
		else
		{
			ULS.SendTraceTag(1717923894u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The default term {0} of the taxonomy field does not exist in the hidden list on site {1}", termId.ToString(), targetSite.Url);
			Term term = GetTerm(targetSite, storeId, termSetId, termId);
			if (term != null)
			{
				num = TaxonomyField.AddTaxonomyGuidToWssCore(targetSite, term, termSetId, isKeywordField: false);
				ULS.SendTraceTag(1717923895u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The wss id of the added default term is {0} ", num);
			}
			else
			{
				ULS.SendTraceTag(1717923896u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The default term {0} does not exist in the term set {1} of term store {2}", termId.ToString(), termSetId.ToString(), storeId.ToString());
			}
		}
		if (num != -1)
		{
			if (valueBuilder.Length > 0)
			{
				valueBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
			}
			valueBuilder.Append(num);
			valueBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
			valueBuilder.Append(fieldValue.ToString());
			if (fieldValue.WssId != num)
			{
				needUpdate = true;
			}
		}
		else
		{
			needUpdate = true;
		}
	}

	private Term GetTerm(SPSite site, Guid storeId, Guid termSetId, Guid termId)
	{
		string key = storeId.ToString("N") + termSetId.ToString("N");
		Term term = null;
		Dictionary<Guid, Term> dictionary = null;
		if (CachedTerms.ContainsKey(key))
		{
			dictionary = CachedTerms[key];
		}
		if (dictionary != null)
		{
			if (dictionary.ContainsKey(termId))
			{
				term = dictionary[termId];
			}
		}
		else
		{
			dictionary = new Dictionary<Guid, Term>();
			CachedTerms[key] = dictionary;
		}
		if (term == null)
		{
			TaxonomySession taxonomySession = new TaxonomySession(site);
			TermStore item = taxonomySession.TermStores.GetItem(storeId);
			if (item != null)
			{
				term = (dictionary[termId] = item.GetTerm(termSetId, termId));
			}
		}
		return term;
	}

	private void UpdateContentTypeResource(SPWeb targetWeb, XPathNavigator ctnode, bool isNew, ref bool needUpdate)
	{
		if (isNew || lcid != targetWeb.Language)
		{
			name = ctnode.GetAttribute("Name", "");
			UpdateResource(ctnode, "Name", name, targetWeb.Language, "_CTName" + ((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref id)/*cast due to .constrained prefix*/).ToString(), ref needUpdate);
			UpdateResource(ctnode, "Description", ctnode.GetAttribute("Description", ""), targetWeb.Language, "_CTDesc" + ((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref id)/*cast due to .constrained prefix*/).ToString(), ref needUpdate);
		}
	}

	private void UpdateResource(XPathNavigator current, string attributeName, string attributeValue, uint webLocale, string resourceName, ref bool needUpdate)
	{
		string text = attributeValue;
		if (HasLocalizations(attributeValue) || !UserResources.ContainsKey(resourceName) || UserResources[resourceName] == null)
		{
			return;
		}
		Dictionary<uint, string> dictionary = UserResources[resourceName];
		if (!dictionary.ContainsKey(webLocale))
		{
			return;
		}
		text = dictionary[webLocale];
		if (!attributeValue.Equals(text, StringComparison.Ordinal) && !string.IsNullOrEmpty(text))
		{
			if (current.MoveToAttribute(attributeName, ""))
			{
				current.DeleteSelf();
			}
			current.CreateAttribute("dm", attributeName, "", text);
			needUpdate = true;
		}
	}

	private static bool HasLocalizations(string str)
	{
		if (str != null)
		{
			return str.IndexOf("$Resources:", StringComparison.Ordinal) >= 0;
		}
		return false;
	}
}
