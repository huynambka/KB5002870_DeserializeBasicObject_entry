using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class AssetLibrary
{
	private static class LegacyImagesLibraryFieldNames
	{
		public const string Thumbnail = "ImageThumbnailDisplay";

		public const string ImageWidth = "ImageWidth";

		public const string ImageHeight = "ImageHeight";

		public const string ImageDimension = "ImageSize";
	}

	private const int AssetLibraryThumbnailSize = 128;

	private const int AssetLibraryWebPreviewWidth = 320;

	private const int AssetLibraryWebPreviewHeight = 320;

	private static Hashtable upgradeFieldMappings;

	private static Hashtable office15NewFields;

	private static readonly Guid ResourcePathKillSwitch = new Guid("26AD1F81-E90E-43F9-8192-59FA0DD26E68");

	private static string privateLockObject = "";

	private static Hashtable UpgradeFieldMapping
	{
		get
		{
			if (upgradeFieldMappings == null)
			{
				lock (privateLockObject)
				{
					if (upgradeFieldMappings == null)
					{
						Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
						string[] array = new string[4] { "ImageThumbnailDisplay", "ImageWidth", "ImageHeight", "ImageSize" };
						string[] array2 = new string[4] { "ThumbnailOnForm", "ImageWidth", "ImageHeight", "ImageSize" };
						ULS.ShipAssertTag(963865721u, ULSCat.msoulscat_CMS_AssetLibrary, array.Length == array2.Length);
						for (int i = 0; i < array.Length; i = checked(i + 1))
						{
							hashtable.Add(array[i], array2[i]);
						}
						upgradeFieldMappings = hashtable;
					}
				}
			}
			return upgradeFieldMappings;
		}
	}

	private static Hashtable Office15NewFields
	{
		get
		{
			if (office15NewFields == null)
			{
				Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
				hashtable.Add("VideoSetUserOverrideEncoding", string.Empty);
				hashtable.Add("VideoSetDefaultEncoding", string.Empty);
				hashtable.Add("VideoSetExternalLink", string.Empty);
				hashtable.Add("VideoSetShowDownloadLink", string.Empty);
				hashtable.Add("VideoSetShowEmbedLink", string.Empty);
				hashtable.Add("VideoSetRenditionsInfo", string.Empty);
				hashtable.Add("PeopleInMedia", string.Empty);
				office15NewFields = hashtable;
			}
			return office15NewFields;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	internal static void UpgradeDocumentLibrary(SPDocumentLibrary docLib, bool addViews, bool accessFileStreams, SPLog log)
	{
		//IL_0377: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Invalid comparison between Unknown and I4
		if (accessFileStreams && ((SPList)docLib).ItemCount == 0)
		{
			accessFileStreams = false;
		}
		if (!docLib.ThumbnailsEnabled)
		{
			docLib.ThumbnailsEnabled = true;
			((SPList)docLib).Update();
		}
		bool flag = false;
		if (docLib.ThumbnailSize != 128 || docLib.WebImageWidth != 320 || docLib.WebImageHeight != 320)
		{
			docLib.ThumbnailSize = 128;
			docLib.WebImageWidth = 320;
			docLib.WebImageHeight = 320;
			flag = true;
		}
		Dictionary<Guid, List<KeyValuePair<int, string>>> legacyViewInfo = GetLegacyViewInfo(docLib, log);
		TryDeleteField(log, (SPList)(object)docLib, FieldId.Legacy.Thumbnail);
		TryDeleteField(log, (SPList)(object)docLib, FieldId.Legacy.ImageWidth);
		TryDeleteField(log, (SPList)(object)docLib, FieldId.Legacy.ImageHeight);
		TryDeleteField(log, (SPList)(object)docLib, FieldId.Legacy.ImageDimension);
		TryDeleteFieldIfInternalNameDifferent(log, (SPList)(object)docLib, SPBuiltInFieldId.ImageWidth, WssFieldInternalName.ImageWidth);
		TryDeleteFieldIfInternalNameDifferent(log, (SPList)(object)docLib, SPBuiltInFieldId.ImageHeight, WssFieldInternalName.ImageHeight);
		TryDeleteFieldIfInternalNameDifferent(log, (SPList)(object)docLib, SPBuiltInFieldId.ImageSize, WssFieldInternalName.ImageSize);
		if (!((SPList)docLib).ContentTypesEnabled)
		{
			((SPList)docLib).ContentTypesEnabled = true;
			flag = true;
		}
		SPContentType listContentType = null;
		SPContentType listContentType2 = null;
		SPContentType listContentType3 = null;
		flag |= TryAddContentTypeToList(log, (SPList)(object)docLib, ContentTypeId.Image, out listContentType);
		flag |= TryAddContentTypeToList(log, (SPList)(object)docLib, ContentTypeId.Audio, out listContentType2);
		flag |= TryAddContentTypeToList(log, (SPList)(object)docLib, ContentTypeId.Video, out listContentType3);
		if (listContentType == null || listContentType2 == null || listContentType3 == null)
		{
			SPException ex = new SPException(Resources.GetFormattedString("ErrorFailedToSetImageOrAssetContentTypeOnList", ((SPList)docLib).RootFolder.Path));
			LogError(log, "Failed to set content types on list {0}", (Exception)(object)ex, ((SPList)docLib).RootFolder.Path);
			throw ex;
		}
		for (int i = 0; i < ((SPBaseCollection)((SPList)docLib).Views).Count; i = checked(i + 1))
		{
			SPView val = ((SPList)docLib).Views[i];
			bool flag2 = false;
			SPFile val2 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "AssetLibraryResourcePath")) ? ((SPList)docLib).ParentWeb.GetFile(val.Url) : ((SPList)docLib).ParentWeb.GetFile(val.Path));
			if ((int)val2.CheckOutType != 2)
			{
				LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Skipping adding O14 fields to view '{0}' on doclib '{1}' because view file is checked out.", val.Title, ((SPList)docLib).Title);
				continue;
			}
			List<KeyValuePair<int, string>> value = null;
			string text = string.Empty;
			if (legacyViewInfo.TryGetValue(val.ID, out value))
			{
				foreach (KeyValuePair<int, string> item in value)
				{
					string text2 = UpgradeFieldMapping[item.Value] as string;
					if (!val.ViewFields.Exists(text2))
					{
						LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Adding field '{0}' to view '{1}' at position '{2}' on doclib '{3}' to replace obsolete O12 field '{4}'", text2, val.Title, item.Key, ((SPList)docLib).Title, item.Value);
						val.ViewFields.Add(text2);
						val.ViewFields.MoveFieldTo(text2, item.Key);
						flag2 = true;
						text = text + text2 + ", ";
					}
					else
					{
						LogWarning(log, "AssetLibrary.UpgradeDocumentLibrary: Skipping adding of field '{0}' to view '{1}' at position '{2}' on doclib '{3}' to replace obsolete O12 field '{4}' since the O14 field is already present.  This must be a re-upgrade after upgrade of this site/web failed.", text2, val.Title, item.Key, ((SPList)docLib).Title, item.Value);
					}
				}
			}
			if (!flag2)
			{
				continue;
			}
			try
			{
				val.Update();
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				if (ex3.ErrorCode == -2147024738)
				{
					LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Unable to add O14 fields to view '{0}' on doclib '{1}' because view is referenced by ListViewWebPart on a page file in a library that requires check out which is unnecessarily expensive during upgrade. If you require these new fields ({2}) you can update the view manually.", val.Title, ((SPList)docLib).Title, (text.Length > 2) ? text.Substring(0, checked(text.Length - 2)) : text);
					continue;
				}
				throw;
			}
			flag = true;
		}
		if (addViews && AddNewViews(docLib, log))
		{
			flag = true;
		}
		if (flag)
		{
			((SPList)docLib).Update();
		}
		if (accessFileStreams)
		{
			SPManager.AddUpgradeWorkItem(((SPList)docLib).ParentWeb, typeof(AssetLibraryThumbnailGenerationWorkItem).AssemblyQualifiedName, ((SPList)docLib).ID.ToString());
		}
	}

	internal static bool IsO14AssetLibraryView(SPView view)
	{
		bool result = false;
		if (view.XslLink != null)
		{
			result = view.XslLink.Equals("assetpicker.xsl", StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	internal static Dictionary<Guid, List<KeyValuePair<int, string>>> GetLegacyViewInfo(SPDocumentLibrary docLib, SPLog log)
	{
		//IL_0104: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Dictionary<Guid, List<KeyValuePair<int, string>>> dictionary = new Dictionary<Guid, List<KeyValuePair<int, string>>>(((SPBaseCollection)((SPList)docLib).Views).Count);
		foreach (SPView item in (SPBaseCollection)((SPList)docLib).Views)
		{
			SPView val = item;
			if (IsO14AssetLibraryView(val))
			{
				continue;
			}
			List<KeyValuePair<int, string>> list = null;
			try
			{
				for (int i = 0; i < ((SPBaseCollection)val.ViewFields).Count; i = checked(i + 1))
				{
					switch (val.ViewFields[i])
					{
					case "ImageThumbnailDisplay":
					case "ImageWidth":
					case "ImageHeight":
					case "ImageSize":
						LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Found O12 view with name '{0}' on doclib '{1}' which contains obsolete O12 field '{2}'", val.Title, ((SPList)docLib).Title, val.ViewFields[i]);
						if (list == null)
						{
							list = new List<KeyValuePair<int, string>>(4);
						}
						list.Add(new KeyValuePair<int, string>(i, val.ViewFields[i]));
						break;
					}
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				LogWarning(log, "AssetLibrary.UpgradeDocumentLibrary: Skipping getting legacy fields for view '{0}' on doclib '{1}' due to the following exception: {2}.\nThis view may not be usable after upgrade.", val.Title, ((SPList)docLib).Title, ((object)ex2).ToString());
				continue;
			}
			if (list != null && list.Count > 0)
			{
				dictionary.Add(val.ID, list);
			}
		}
		return dictionary;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	internal static bool AddNewViews(SPDocumentLibrary docLib, SPLog log)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (docLib == null)
		{
			ArgumentNullException ex = new ArgumentNullException("docLib");
			LogError(log, "No Document Library was returned", ex);
			throw ex;
		}
		bool flag = false;
		StringCollection stringCollection = new StringCollection();
		LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Views");
		foreach (SPView item in (SPBaseCollection)((SPList)docLib).Views)
		{
			SPView val = item;
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving View: {0}", val.Title);
			if (IsO14AssetLibraryView(val))
			{
				LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Found new View: {0}", val.Title);
				stringCollection.Add(val.Title);
			}
		}
		LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Asset Library Feature");
		XmlNode schemaViews = GetSchemaViews(log);
		bool flag2 = true;
		bool flag3 = false;
		foreach (XmlNode childNode in schemaViews.ChildNodes)
		{
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving View Name");
			if (childNode.Attributes["DisplayName"] == null)
			{
				ArgumentNullException ex2 = new ArgumentNullException("DisplayName");
				LogError(log, "Could not retrieve display name, {0}", ex2, childNode.OuterXml);
				throw ex2;
			}
			string value = childNode.Attributes["DisplayName"].Value;
			string localizedString = SPUtility.GetLocalizedString(value, (string)null, ((SPList)docLib).ParentWeb.Language);
			bool flag4 = false;
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: View {0} found", localizedString);
			StringEnumerator enumerator3 = stringCollection.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					string current = enumerator3.Current;
					if (current.StartsWith(localizedString, StringComparison.Ordinal))
					{
						flag4 = true;
						LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Found existing view with name '{0}' on doclib '{1}', skipping adding of O14 view '{2}'", current, ((SPList)docLib).Title, localizedString);
						break;
					}
				}
			}
			finally
			{
				if (enumerator3 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			if (flag4)
			{
				LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: View already exists");
				continue;
			}
			localizedString = GetRevisedViewName(log, ((SPList)docLib).Views, localizedString);
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Revised View Name {0}", localizedString);
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving ViewFileds");
			StringCollection stringCollection2 = new StringCollection();
			XmlNodeList xmlNodeList = childNode.SelectNodes("child::ViewFields/FieldRef");
			foreach (XmlNode item2 in xmlNodeList)
			{
				if (item2.Attributes["Name"] == null)
				{
					ArgumentNullException ex3 = new ArgumentNullException("Name");
					LogError(log, "Could not retrieve name, {0}", ex3, item2.OuterXml);
					throw ex3;
				}
				string value2 = item2.Attributes["Name"].Value;
				if (!Office15NewFields.Contains(value2) && ((SPList)docLib).Fields.ContainsFieldWithStaticName(value2))
				{
					stringCollection2.Add(value2);
				}
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Row Limit");
			uint num = 20u;
			string value3 = RetrieveInnerXml(childNode, "child::RowLimit");
			if (!string.IsNullOrEmpty(value3))
			{
				num = Convert.ToUInt32(value3, CultureInfo.InvariantCulture);
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Query");
			string text = RetrieveInnerXml(childNode, "child::Query");
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Adding New View");
			SPView val2 = ((SPList)docLib).Views.Add(localizedString, stringCollection2, text, num, flag2, flag3);
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving XslLink");
			string text2 = RetrieveInnerXml(childNode, "child::XslLink");
			if (!string.IsNullOrEmpty(text2))
			{
				val2.XslLink = text2;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving View Style");
			string value4 = string.Empty;
			int num2 = 0;
			XmlNode xmlNode3 = childNode.SelectSingleNode("child::ViewStyle");
			if (xmlNode3 != null && xmlNode3.Attributes["ID"] != null)
			{
				value4 = xmlNode3.Attributes["ID"].Value;
				num2 = Convert.ToInt32(value4, CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrEmpty(value4))
			{
				SPViewStyleCollection viewStyles = ((SPList)docLib).ParentWeb.ViewStyles;
				try
				{
					val2.ApplyStyle(viewStyles[num2]);
				}
				catch (ArgumentOutOfRangeException e)
				{
					LogError(log, "Could not find view style ID on parent web: {0}", e, num2);
				}
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Toolbar");
			string text3 = RetrieveInnerXml(childNode, "child::Toolbar");
			if (!string.IsNullOrEmpty(text3))
			{
				val2.Toolbar = text3;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Parameter Bindings");
			string text4 = RetrieveInnerXml(childNode, "child::ParameterBindings");
			if (!string.IsNullOrEmpty(text4))
			{
				val2.ParameterBindings = text4;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Parameter Body");
			string text5 = RetrieveInnerXml(childNode, "child::ViewBody");
			if (!string.IsNullOrEmpty(text5))
			{
				val2.ViewBody = text5;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Parameter Header");
			string text6 = RetrieveInnerXml(childNode, "child::ViewHeader");
			if (!string.IsNullOrEmpty(text6))
			{
				val2.ViewHeader = text6;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Empty View");
			string text7 = RetrieveInnerXml(childNode, "child::ViewEmpty");
			if (!string.IsNullOrEmpty(text7))
			{
				val2.ViewEmpty = text7;
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving attribute Hidden");
			if (childNode.Attributes["Hidden"] != null)
			{
				val2.Hidden = bool.Parse(childNode.Attributes["Hidden"].Value);
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Saving View");
			flag = true;
			val2.Update();
			if (childNode.Attributes["DefaultView"] != null && bool.Parse(childNode.Attributes["DefaultView"].Value))
			{
				int result = -1;
				LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Base View ID");
				if (childNode.Attributes["BaseViewID"] == null || !int.TryParse(childNode.Attributes["BaseViewID"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					ArgumentNullException ex4 = new ArgumentNullException("BaseViewID");
					LogError(log, "Could not retrieve base view id, {0}", ex4, childNode.OuterXml);
					throw ex4;
				}
				string value5 = null;
				LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving view Url to get web part manager");
				if (childNode.Attributes["Url"] != null)
				{
					value5 = childNode.Attributes["Url"].Value;
				}
				if (string.IsNullOrEmpty(value5))
				{
					ArgumentNullException ex5 = new ArgumentNullException("Url");
					LogError(log, "Could not retrieve url [necessary for setting base view id], {0}", ex5, childNode.OuterXml);
					throw ex5;
				}
				SPFile val3 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "AssetLibraryResourcePath")) ? ((SPList)docLib).ParentWeb.GetFile(val2.Url) : ((SPList)docLib).ParentWeb.GetFile(val2.Path));
				if (val3 != null)
				{
					SPLimitedWebPartManager limitedWebPartManager = val3.GetLimitedWebPartManager(PersonalizationScope.Shared);
					try
					{
						WebPart webPart = limitedWebPartManager.WebParts[val2.ID];
						XsltListViewWebPart val4 = (XsltListViewWebPart)(object)((webPart is XsltListViewWebPart) ? webPart : null);
						if (val4 != null)
						{
							((IListWebPart)val4).ViewId = result;
							limitedWebPartManager.SaveChanges((WebPart)(object)val4);
						}
					}
					finally
					{
						((IDisposable)limitedWebPartManager)?.Dispose();
					}
				}
			}
			LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Upgraded {0} by adding new view: '{1}'", ((SPList)docLib).Title, localizedString);
		}
		if (!flag)
		{
			LogWarning(log, "AssetLibrary.UpgradeDocumentLibrary: Did not upgrade {0} with new views as expected.", ((SPList)docLib).Title);
		}
		return flag;
	}

	private static string RetrieveInnerXml(XmlNode node, string spec)
	{
		XmlNode xmlNode = node.SelectSingleNode(spec);
		if (xmlNode != null)
		{
			return xmlNode.InnerXml;
		}
		return string.Empty;
	}

	internal static void AccessAllFileStreams(SPLog log, SPDocumentLibrary docLib, string userName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_001e: Expected O, but got Unknown
					SPSite val2 = new SPSite(((SPList)docLib).ParentWeb.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(((SPList)docLib).ParentWeb.ID);
						try
						{
							SPList obj = val3.Lists[((SPList)docLib).ID];
							SPDocumentLibrary list = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
							ContentIterator contentIterator = new ContentIterator();
							contentIterator.ProcessListItems((SPList)(object)list, delegate(SPListItem item)
							{
								try
								{
									SPFile file = item.File;
									if (file != null && file.Exists)
									{
										LogInfo(log, "Forcing reparse of file {0}", file.Path);
										using Stream stream = file.OpenBinaryStream();
										stream.ReadByte();
										return;
									}
									LogInfo(log, "Item {0} had no file, skipping reparse", item.Path);
								}
								catch (Exception e)
								{
									LogWarning(log, "Failed to force parse of list item {0}.  Manually perform a check-out/check-in to cause the document to be reparsed.", e, item.Path);
								}
							}, (SPListItem file, Exception e) => true);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6369439u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "AssetLibrary.AccessAllFileStreams(): exception while retrieving all asset library items: '{0}'", ex.ToString());
		}
	}

	private static void TryDeleteField(SPLog log, SPList list, Guid fieldId)
	{
		//IL_007a: Expected O, but got Unknown
		LogInfo(log, "Begin Delete field {0}", fieldId);
		SPField val;
		try
		{
			val = list.Fields[fieldId];
		}
		catch (Exception)
		{
			val = null;
			LogInfo(log, "Field not found. fieldId: {0}", fieldId);
		}
		if (val != null)
		{
			try
			{
				if (val.ReadOnlyField)
				{
					val.ReadOnlyField = false;
					val.Update();
					val = list.Fields[fieldId];
				}
				val.Delete();
			}
			catch (SPException ex2)
			{
				SPException e = ex2;
				LogError(log, "Delete field FAILED. fieldId: {0}", (Exception)(object)e, fieldId);
			}
		}
		LogInfo(log, "End Delete field {0}", fieldId);
	}

	private static void TryDeleteFieldIfInternalNameDifferent(SPLog log, SPList list, Guid fieldId, string internalFieldName)
	{
		//IL_00bd: Expected O, but got Unknown
		LogInfo(log, "Begin Delete field if internal name different {0} - {1}", fieldId, internalFieldName);
		SPField val;
		try
		{
			val = list.Fields[fieldId];
		}
		catch (Exception)
		{
			val = null;
			LogInfo(log, "Field not found. fieldId: {0}", fieldId);
		}
		if (val != null)
		{
			if (val.InternalName != internalFieldName)
			{
				LogInfo(log, "field {0} found and internal name {1} != {2}, deleting", fieldId, val.InternalName, internalFieldName);
				try
				{
					if (val.ReadOnlyField)
					{
						val.ReadOnlyField = false;
						val.Update();
						val = list.Fields[fieldId];
					}
					val.Delete();
				}
				catch (SPException ex2)
				{
					SPException e = ex2;
					LogError(log, "Delete field FAILED. fieldId: {0}", (Exception)(object)e, fieldId);
				}
			}
			else
			{
				LogInfo(log, "field {0} found and internal name {1} == {2}, not deleting", fieldId, val.InternalName, internalFieldName);
			}
		}
		LogInfo(log, "End Delete field if internal name different {0} - {1}", fieldId, internalFieldName);
	}

	private static bool TryAddContentTypeToList(SPLog log, SPList list, SPContentTypeId contentTypeId, out SPContentType listContentType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		listContentType = null;
		LogInfo(log, "Begin: Add Content Type {0} to list {1} ({2}).", contentTypeId, list.Title, list.ID);
		SPContentType val = TryGetContentType(log, list.ParentWeb.Site.RootWeb.AvailableContentTypes, contentTypeId);
		if (val != null)
		{
			LogInfo(log, "Found Content Type {0}.", contentTypeId);
			listContentType = CommonUtilities.FindContentTypeOnList(list.ContentTypes, contentTypeId);
			if (listContentType == null)
			{
				listContentType = list.ContentTypes.Add(val);
				result = true;
			}
			else
			{
				LogInfo(log, "Content Type {0} is already on list {1} ({2}).", contentTypeId, list.Title, list.ID);
			}
		}
		else
		{
			LogWarning(log, "Could not find Content Type {0}.", contentTypeId);
		}
		LogInfo(log, "End: Add Content Type {0} to list {1} ({2}).", contentTypeId, list.Title, list.ID);
		return result;
	}

	private static SPContentType TryGetContentType(SPLog log, SPContentTypeCollection contentTypes, SPContentTypeId contentTypeId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		try
		{
			val = contentTypes[contentTypeId];
		}
		catch (Exception e)
		{
			val = null;
			LogWarning(log, "Couldn't get contentType with Id '{0}'", e, contentTypeId);
		}
		return val;
	}

	private static string GetRevisedViewName(SPLog log, SPViewCollection views, string viewName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		StringCollection stringCollection = new StringCollection();
		bool flag = false;
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val = item;
			stringCollection.Add(val.Title);
			if (val.Title.Equals(viewName, StringComparison.Ordinal))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return viewName;
		}
		for (int i = 1; i < 51; i = checked(i + 1))
		{
			string text = viewName + i.ToString(CultureInfo.InvariantCulture);
			if (!stringCollection.Contains(text))
			{
				return text;
			}
		}
		ArgumentException ex = new ArgumentException(Resources.GetString("ErrorFailedToFindUniqueViewName"));
		LogError(log, "AssetLibrary.GetRevisedName - {0}", ex, Resources.GetString("ErrorFailedToFindUniqueViewName"));
		throw ex;
	}

	internal static XmlNode GetSchemaViews(SPLog log)
	{
		SPFarm local = SPFarm.Local;
		SPFeatureDefinition val = local.FeatureDefinitions[FeatureIds.AssetLibrary];
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			ArgumentException ex = new ArgumentException(Resources.GetString("ErrorFailedToFindAssetLibraryFeature"));
			LogError(log, "Could not find Asset Library Feature with Id: {0}", ex, FeatureIds.AssetLibrary.ToString());
			throw ex;
		}
		LogInfo(log, "AssetLibrary.UpgradeDocumentLibrary: Retrieving Asset Library Schema");
		string text = val.RootDirectory + "\\AssetLibrary\\Schema.xml";
		XmlNode views = GetViews(log, text);
		if (views == null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("assetLibViews");
			LogError(log, "Could not retrieve views {0}", ex2, text);
			throw ex2;
		}
		return views;
	}

	private static XmlNode GetViews(SPLog log, string pathToSchema)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(pathToSchema);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (IOException e)
		{
			LogError(log, "Encountered error while opening Asset Library Schema.xml at '{0}'.", e, pathToSchema);
			throw;
		}
		catch (UnauthorizedAccessException e2)
		{
			LogError(log, "Encountered error while opening Asset Library Schema.xml at '{0}'.", e2, pathToSchema);
			throw;
		}
		catch (NotSupportedException e3)
		{
			LogError(log, "Encountered error while opening Asset Library Schema.xml at '{0}'.", e3, pathToSchema);
			throw;
		}
		catch (SecurityException e4)
		{
			LogError(log, "Encountered error while opening Asset Library Schema.xml at '{0}'.", e4, pathToSchema);
			throw;
		}
		catch (ArgumentException e5)
		{
			LogError(log, "Encountered error while opening Asset Library Schema.xml at '{0}'.", e5, pathToSchema);
			throw;
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		return documentElement.SelectSingleNode("descendant::Views");
	}

	private static void LogInfo(SPLog log, string format, params object[] args)
	{
		if (log != null)
		{
			log.Info(format, args);
		}
		else
		{
			ULS.SendTraceTag(2020568688u, ULSCat.msoulscat_CMS_AssetLibrary, ULSTraceLevel.Verbose, format, args);
		}
	}

	private static void LogWarning(SPLog log, string format, params object[] args)
	{
		if (log != null)
		{
			log.Warning(format, args);
		}
		else
		{
			ULS.SendTraceTag(2020568690u, ULSCat.msoulscat_CMS_AssetLibrary, ULSTraceLevel.Medium, format, args);
		}
	}

	private static void LogWarning(SPLog log, string format, Exception e, params object[] args)
	{
		if (log != null)
		{
			log.Warning(format, e, args);
		}
		else
		{
			ULS.SendTraceTag(2020568691u, ULSCat.msoulscat_CMS_AssetLibrary, ULSTraceLevel.Medium, format + " Exception: " + e.ToString(), args);
		}
	}

	private static void LogError(SPLog log, string format, Exception e, params object[] args)
	{
		if (log != null)
		{
			log.Error(format, e, args);
			throw e;
		}
		ULS.SendExceptionTag(2020568692u, ULSCat.msoulscat_CMS_AssetLibrary, e);
		throw e;
	}
}
