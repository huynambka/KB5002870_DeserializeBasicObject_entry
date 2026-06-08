using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPPropertyBagElement : SPElementDefinition
{
	private interface IPropertyEvaluator
	{
		bool DoPropertyEvaluation(string propertyName, object propertyValue, out object newPropertyValue);
	}

	private class FolderPropertyEvaluator : IPropertyEvaluator
	{
		private SPFolder m_folder;

		public FolderPropertyEvaluator(SPFolder folder)
		{
			m_folder = folder;
		}

		public bool DoPropertyEvaluation(string propertyName, object propertyValue, out object newPropertyValue)
		{
			newPropertyValue = null;
			if (string.Compare("vti_contenttypeorder", propertyName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			if (propertyValue == null)
			{
				ULS.SendTraceTag(1719153778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done because its current value is null.", "vti_contenttypeorder");
				return false;
			}
			if (typeof(string) != propertyValue.GetType())
			{
				ULS.SendTraceTag(1719153779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} was not done because its current value is not of type string.", "vti_contenttypeorder");
				return false;
			}
			if (m_folder.ParentList == null)
			{
				ULS.SendTraceTag(1719153780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} was not done because the SPFolder does not have a ParentList", "vti_contenttypeorder");
				return false;
			}
			string text = (string)propertyValue;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1719153781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done because the current string value is null or empty", "vti_contenttypeorder");
				return false;
			}
			SPContentTypeCollection contentTypes = m_folder.ParentList.ContentTypes;
			StringBuilder stringBuilder = null;
			string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				SPContentTypeId contentTypeId = new SPContentTypeId(text2);
				SPContentTypeId sPContentTypeId = contentTypes.BestMatch(contentTypeId);
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				else
				{
					stringBuilder.Append(",");
				}
				if (SPContentTypeId.Root != sPContentTypeId)
				{
					stringBuilder.Append(sPContentTypeId.ToString());
					continue;
				}
				stringBuilder.Append(text2);
				ULS.SendTraceTag(1719153782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} could not find a best match for content type id {1} so this id was not changed.", "vti_contenttypeorder", text2);
			}
			if (stringBuilder != null)
			{
				newPropertyValue = stringBuilder.ToString();
				return true;
			}
			ULS.SendTraceTag(1719153783u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done.", "vti_contenttypeorder");
			return false;
		}
	}

	internal const string m_tagPropertyBag = "PropertyBag";

	internal const string attrItemIndex = "ItemIndex";

	internal const string m_attrUrl = "Url";

	internal const string m_attrIsPath = "IsPath";

	internal const string m_attrParentType = "ParentType";

	internal const string attrHyperlinkBaseUrl = "HyperlinkBaseUrl";

	public static string RootTag => "PropertyBag";

	public string Url => GetRootAttrVal("Url");

	public SPResourcePath Path
	{
		get
		{
			string rootAttrVal = GetRootAttrVal("IsPath");
			if (string.Equals(rootAttrVal, "true", StringComparison.OrdinalIgnoreCase))
			{
				return SPResourcePath.FromDecodedUrl(GetRootAttrVal("Url"));
			}
			return SPResourcePath.FromLegacyUrl(GetRootAttrVal("Url"));
		}
	}

	public string ParentType => GetRootAttrVal("ParentType");

	public bool IsRootWebOnly => SPUtility.XmlAttrAsBool(base.XmlDefinition, "RootWebOnly");

	internal string ItemIndex => GetRootAttrVal("ItemIndex");

	internal string HyperlinkBaseUrl => GetRootAttrVal("HyperlinkBaseUrl");

	public bool AlwaysCreateFolder => SPUtility.XmlAttrAsBool(base.XmlDefinition, "AlwaysCreateFolder");

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite siteToActivate, SPWeb webToActivate, bool fForce)
	{
		SPWeb webBasedOnScope = GetWebBasedOnScope(siteToActivate, webToActivate);
		string empty = string.Empty;
		if (!webBasedOnScope.IsRootWeb && IsRootWebOnly)
		{
			ULS.SendTraceTag(1714971442u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature PropertyBag element in feature {0} in the current web {1} was not activated because the current web is not the root web and this PropertyBag is activated only on root webs.", base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
			return;
		}
		XmlNode xmlNode = ((base.XmlDefinitionWithListIds != null) ? base.XmlDefinitionWithListIds : base.XmlDefinition);
		string xpath = SPElementDefinition.WssPrefix + "Property";
		XmlNodeList xnlProperties = xmlNode.SelectNodes(xpath, base.NamespaceManager);
		if (string.Compare(ParentType, "Web", StringComparison.Ordinal) == 0)
		{
			InsertProperties(webBasedOnScope.AllProperties, xnlProperties, Url, webBasedOnScope, null);
			webBasedOnScope.Update();
			return;
		}
		if (string.Compare(ParentType, "Folder", StringComparison.Ordinal) == 0)
		{
			ElementActivatedFolder(webBasedOnScope, xnlProperties);
			return;
		}
		if (string.Compare(ParentType, "File", StringComparison.Ordinal) == 0)
		{
			SPFile file = webBasedOnScope.GetFile(Path);
			if (file.Exists)
			{
				InsertProperties(file.Properties, xnlProperties, Url, webBasedOnScope, null);
				try
				{
					file.Update();
					if (string.IsNullOrEmpty(HyperlinkBaseUrl))
					{
						return;
					}
					bool flag = false;
					SPLinkCollection forwardLinks = file.ForwardLinks;
					SPLink[] array = new SPLink[forwardLinks.Count];
					forwardLinks.CopyTo(array, 0);
					SPLink[] array2 = array;
					foreach (SPLink sPLink in array2)
					{
						Uri uri;
						if (sPLink.ServerRelativeUrl == null)
						{
							try
							{
								uri = new Uri(sPLink.Url, UriKind.Absolute);
							}
							catch (UriFormatException ex)
							{
								ULS.SendTraceTag(1675333u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ignoring URL fixup for link {0} as it is not in a valid URL format. System.Uri constructor failed with error: {1}", sPLink.Url, ex.ToString());
								continue;
							}
						}
						else
						{
							try
							{
								uri = new Uri(sPLink.ServerRelativeUrl, UriKind.Relative);
							}
							catch (UriFormatException ex2)
							{
								ULS.SendTraceTag(1675334u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ignoring URL fixup for link {0} as it is not in a valid URL format. System.Uri constructor failed with error: {1}", sPLink.Url, ex2.ToString());
								continue;
							}
						}
						Uri uri2 = SPUtility.RebaseWebUrl(uri, webBasedOnScope, HyperlinkBaseUrl);
						if (!uri.OriginalString.Equals(uri2.OriginalString, StringComparison.OrdinalIgnoreCase))
						{
							file.ReplaceLink(uri.OriginalString, uri2.OriginalString);
							flag = true;
						}
					}
					if (flag)
					{
						file.Update();
					}
					return;
				}
				catch (SPFileCheckOutException ex3)
				{
					ULS.SendTraceTag(1731492453u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updating Property Bag for the file {0} failed with error: {1}", Url, ex3.ToString());
					file.UpdateInternal(migrationSemantics: false, reGhost: true);
					return;
				}
				catch (SPException ex4)
				{
					if (file.InDocumentLibrary && file.ListItemAllFields == null && ex4.ErrorCode == -2130575312)
					{
						ULS.SendTraceTag(1719154291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex4.Message);
						return;
					}
					throw;
				}
			}
			empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidListItem"), new object[1] { Url });
			ULS.SendTraceTag(1680896370u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
			return;
		}
		if (string.Compare(ParentType, "ListItem", StringComparison.Ordinal) == 0)
		{
			try
			{
				if (!string.IsNullOrEmpty(ItemIndex))
				{
					SPList list = webBasedOnScope.GetList(GetRelativeListPath(webBasedOnScope, Path));
					SPListItem itemById = list.GetItemById(int.Parse(ItemIndex, CultureInfo.InvariantCulture));
					InsertProperties(itemById.Properties, xnlProperties, Url, webBasedOnScope, null);
					itemById.Update();
				}
				return;
			}
			catch (FileNotFoundException ex5)
			{
				empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidListItem"), new object[1] { Url });
				ULS.SendTraceTag(1630826857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex5.ToString());
				throw new InvalidOperationException(empty);
			}
		}
		empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidParentType"), new object[1] { ParentType.ToString() });
		ULS.SendTraceTag(1630826858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
		throw new InvalidOperationException(empty);
	}

	private void ElementActivatedFolder(SPWeb web, XmlNodeList xnlProperties)
	{
		SPFolder sPFolder = web.GetFolder(Url);
		if (!sPFolder.Exists)
		{
			ULS.SendTraceTag(2414801u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Trying to apply properties to folder '{0}' that does not exist. AlwaysCreateFolder={1}.", Url, AlwaysCreateFolder);
			SPList parentListNoThrow = sPFolder.ParentListNoThrow;
			if (parentListNoThrow != null && parentListNoThrow.RestrictUserUpdates)
			{
				ULS.SendTraceTag(2483807u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not importing properties for folder '{0}' as the containing list is marked restricted", Url);
				return;
			}
			if (AlwaysCreateFolder)
			{
				sPFolder = web.Folders.Add(Url);
			}
		}
		if (sPFolder.Exists)
		{
			FolderPropertyEvaluator evaluator = new FolderPropertyEvaluator(sPFolder);
			InsertProperties(sPFolder.Properties, xnlProperties, Url, web, evaluator);
			sPFolder.Update();
			return;
		}
		string text = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_InvalidFolder"), new object[1] { Url });
		ULS.SendTraceTag(1630826856u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
		throw new InvalidOperationException(text);
	}

	private static void InsertProperties(Hashtable propertyCollection, XmlNodeList xnlProperties, string parentUrl, SPWeb web, IPropertyEvaluator evaluator)
	{
		foreach (XmlNode xnlProperty in xnlProperties)
		{
			string text = SPUtility.XmlGetAttrVal(xnlProperty, "Name");
			string text2 = SPUtility.XmlGetAttrVal(xnlProperty, "Value");
			string type = SPUtility.XmlGetAttrVal(xnlProperty, "Type");
			Type type2 = GetTypeFromString(type);
			if (string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					string output = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_KeyNull"), new object[2] { text2, parentUrl });
					ULS.SendTraceTag(1651599922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, output);
				}
				continue;
			}
			object obj = null;
			if (propertyCollection.ContainsKey(text))
			{
				object obj2 = propertyCollection[text];
				Type type3 = null;
				if (obj2 != null)
				{
					type3 = obj2.GetType();
				}
				if (type3 != null && type3 != type2 && type3 == typeof(string))
				{
					string format = "Property '{0}' provided value '{1}' with type '{2}' for URL '{3}', this does not match the type ({4}) of the existing value ({5}). Will try to convert provided value to the type of the existing type.";
					ULS.SendTraceTag(1066199u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Format(CultureInfo.CurrentUICulture, format, text, text2, type2, parentUrl, type3, obj2));
					type2 = type3;
				}
				propertyCollection.Remove(text);
			}
			obj = GetPropertyValue(type2, text2);
			if (obj == null)
			{
				string output2 = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_ValueNull"), new object[2] { text, parentUrl });
				ULS.SendTraceTag(1651599925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, output2);
			}
			if (text.Equals("vti_privatelistexempt", StringComparison.OrdinalIgnoreCase) && obj is string value)
			{
				bool result = false;
				if (bool.TryParse(value, out result))
				{
					obj = result;
				}
			}
			if (evaluator != null && obj != null)
			{
				if (evaluator.DoPropertyEvaluation(text, obj, out var newPropertyValue))
				{
					propertyCollection.Add(text, newPropertyValue);
				}
				else
				{
					propertyCollection.Add(text, obj);
				}
			}
			else
			{
				propertyCollection.Add(text, obj);
			}
		}
	}

	private static Type GetTypeFromString(string type)
	{
		return type switch
		{
			"int" => typeof(int), 
			"string" => typeof(string), 
			"DateTime" => typeof(DateTime), 
			_ => typeof(object), 
		};
	}

	private static object GetPropertyValue(Type type, string value)
	{
		object result = null;
		try
		{
			if (type == typeof(int))
			{
				result = int.Parse(value, CultureInfo.InvariantCulture);
			}
			else if (type == typeof(string))
			{
				result = value;
			}
			else if (type == typeof(DateTime))
			{
				result = SPUtility.CreateDateTimeFromISO8601DateTimeString(value);
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1651599924u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error Converting Value in PropertyBag: " + ex.ToString());
			return null;
		}
		return result;
	}

	private string GetRelativeListUrl(SPWeb web, string webrelativeListUrl)
	{
		if (web.ServerRelativeUrl == "/")
		{
			return web.ServerRelativeUrl + webrelativeListUrl;
		}
		return web.ServerRelativeUrl + "/" + webrelativeListUrl;
	}

	private SPResourcePath GetRelativeListPath(SPWeb web, SPResourcePath webRelativeListPath)
	{
		return SPUtility.ConcatUrls(web.ServerRelativePath, webRelativeListPath);
	}

	private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1630826859u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
		}
		if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
		{
			return site.RootWeb;
		}
		if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1630826860u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			return web;
		}
		string name = base.XmlDefinition.Name;
		string text = base.FeatureDefinition.Scope.ToString();
		ULS.SendTraceTag(1630826861u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, base.ElementManifest.FeatureRelativePath, text);
		throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", name, text));
	}
}
