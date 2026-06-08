using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B8 RID: 5560
	internal class SPPropertyBagElement : SPElementDefinition
	{
		// Token: 0x17004526 RID: 17702
		// (get) Token: 0x0600E2D4 RID: 58068 RVA: 0x00595692 File Offset: 0x00593892
		public static string RootTag
		{
			get
			{
				return "PropertyBag";
			}
		}

		// Token: 0x17004527 RID: 17703
		// (get) Token: 0x0600E2D5 RID: 58069 RVA: 0x00595699 File Offset: 0x00593899
		public string Url
		{
			get
			{
				return base.GetRootAttrVal("Url");
			}
		}

		// Token: 0x17004528 RID: 17704
		// (get) Token: 0x0600E2D6 RID: 58070 RVA: 0x005956A8 File Offset: 0x005938A8
		public SPResourcePath Path
		{
			get
			{
				string rootAttrVal = base.GetRootAttrVal("IsPath");
				if (string.Equals(rootAttrVal, "true", StringComparison.OrdinalIgnoreCase))
				{
					return SPResourcePath.FromDecodedUrl(base.GetRootAttrVal("Url"));
				}
				return SPResourcePath.FromLegacyUrl(base.GetRootAttrVal("Url"));
			}
		}

		// Token: 0x17004529 RID: 17705
		// (get) Token: 0x0600E2D7 RID: 58071 RVA: 0x005956F0 File Offset: 0x005938F0
		public string ParentType
		{
			get
			{
				return base.GetRootAttrVal("ParentType");
			}
		}

		// Token: 0x1700452A RID: 17706
		// (get) Token: 0x0600E2D8 RID: 58072 RVA: 0x005956FD File Offset: 0x005938FD
		public bool IsRootWebOnly
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "RootWebOnly");
			}
		}

		// Token: 0x1700452B RID: 17707
		// (get) Token: 0x0600E2D9 RID: 58073 RVA: 0x0059570F File Offset: 0x0059390F
		internal string ItemIndex
		{
			get
			{
				return base.GetRootAttrVal("ItemIndex");
			}
		}

		// Token: 0x1700452C RID: 17708
		// (get) Token: 0x0600E2DA RID: 58074 RVA: 0x0059571C File Offset: 0x0059391C
		internal string HyperlinkBaseUrl
		{
			get
			{
				return base.GetRootAttrVal("HyperlinkBaseUrl");
			}
		}

		// Token: 0x1700452D RID: 17709
		// (get) Token: 0x0600E2DB RID: 58075 RVA: 0x00595729 File Offset: 0x00593929
		public bool AlwaysCreateFolder
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "AlwaysCreateFolder");
			}
		}

		// Token: 0x0600E2DC RID: 58076 RVA: 0x0059573C File Offset: 0x0059393C
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite siteToActivate, SPWeb webToActivate, bool fForce)
		{
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(siteToActivate, webToActivate);
			string text = string.Empty;
			if (!webBasedOnScope.IsRootWeb && this.IsRootWebOnly)
			{
				ULS.SendTraceTag(1714971442U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature PropertyBag element in feature {0} in the current web {1} was not activated because the current web is not the root web and this PropertyBag is activated only on root webs.", new object[]
				{
					base.FeatureDefinition.Id.ToString("B"),
					webBasedOnScope.ID.ToString("B")
				});
				return;
			}
			XmlNode xmlNode = ((base.XmlDefinitionWithListIds != null) ? base.XmlDefinitionWithListIds : base.XmlDefinition);
			string text2 = SPElementDefinition.WssPrefix + "Property";
			XmlNodeList xmlNodeList = xmlNode.SelectNodes(text2, base.NamespaceManager);
			if (string.Compare(this.ParentType, "Web", StringComparison.Ordinal) == 0)
			{
				SPPropertyBagElement.InsertProperties(webBasedOnScope.AllProperties, xmlNodeList, this.Url, webBasedOnScope, null);
				webBasedOnScope.Update();
				return;
			}
			if (string.Compare(this.ParentType, "Folder", StringComparison.Ordinal) == 0)
			{
				this.ElementActivatedFolder(webBasedOnScope, xmlNodeList);
				return;
			}
			if (string.Compare(this.ParentType, "File", StringComparison.Ordinal) == 0)
			{
				SPFile file = webBasedOnScope.GetFile(this.Path);
				if (file.Exists)
				{
					SPPropertyBagElement.InsertProperties(file.Properties, xmlNodeList, this.Url, webBasedOnScope, null);
					try
					{
						file.Update();
						if (!string.IsNullOrEmpty(this.HyperlinkBaseUrl))
						{
							bool flag = false;
							SPLinkCollection forwardLinks = file.ForwardLinks;
							SPLink[] array = new SPLink[forwardLinks.Count];
							forwardLinks.CopyTo(array, 0);
							SPLink[] array2 = array;
							int i = 0;
							while (i < array2.Length)
							{
								SPLink splink = array2[i];
								Uri uri;
								if (splink.ServerRelativeUrl == null)
								{
									try
									{
										uri = new Uri(splink.Url, UriKind.Absolute);
										goto IL_0232;
									}
									catch (UriFormatException ex)
									{
										ULS.SendTraceTag(1675333U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ignoring URL fixup for link {0} as it is not in a valid URL format. System.Uri constructor failed with error: {1}", new object[]
										{
											splink.Url,
											ex.ToString()
										});
										goto IL_0270;
									}
									goto Block_13;
								}
								goto IL_01E7;
								IL_0270:
								i++;
								continue;
								Block_13:
								try
								{
									IL_01E7:
									uri = new Uri(splink.ServerRelativeUrl, UriKind.Relative);
								}
								catch (UriFormatException ex2)
								{
									ULS.SendTraceTag(1675334U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ignoring URL fixup for link {0} as it is not in a valid URL format. System.Uri constructor failed with error: {1}", new object[]
									{
										splink.Url,
										ex2.ToString()
									});
									goto IL_0270;
								}
								IL_0232:
								Uri uri2 = SPUtility.RebaseWebUrl(uri, webBasedOnScope, this.HyperlinkBaseUrl);
								if (!uri.OriginalString.Equals(uri2.OriginalString, StringComparison.OrdinalIgnoreCase))
								{
									file.ReplaceLink(uri.OriginalString, uri2.OriginalString);
									flag = true;
									goto IL_0270;
								}
								goto IL_0270;
							}
							if (flag)
							{
								file.Update();
							}
						}
						return;
					}
					catch (SPFileCheckOutException ex3)
					{
						ULS.SendTraceTag(1731492453U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updating Property Bag for the file {0} failed with error: {1}", new object[]
						{
							this.Url,
							ex3.ToString()
						});
						file.UpdateInternal(false, true, null);
						return;
					}
					catch (SPException ex4)
					{
						if (file.InDocumentLibrary && file.ListItemAllFields == null && ex4.ErrorCode == -2130575312)
						{
							ULS.SendTraceTag(1719154291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex4.Message);
							return;
						}
						throw;
					}
				}
				text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidListItem", new object[0]), new object[] { this.Url });
				ULS.SendTraceTag(1680896370U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				return;
			}
			if (string.Compare(this.ParentType, "ListItem", StringComparison.Ordinal) == 0)
			{
				try
				{
					if (!string.IsNullOrEmpty(this.ItemIndex))
					{
						SPList list = webBasedOnScope.GetList(this.GetRelativeListPath(webBasedOnScope, this.Path));
						SPListItem itemById = list.GetItemById(int.Parse(this.ItemIndex, CultureInfo.InvariantCulture));
						SPPropertyBagElement.InsertProperties(itemById.Properties, xmlNodeList, this.Url, webBasedOnScope, null);
						itemById.Update();
					}
					return;
				}
				catch (FileNotFoundException ex5)
				{
					text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidListItem", new object[0]), new object[] { this.Url });
					ULS.SendTraceTag(1630826857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, ex5.ToString());
					throw new InvalidOperationException(text);
				}
			}
			text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportPropertyBag_InvalidParentType", new object[0]), new object[] { this.ParentType.ToString() });
			ULS.SendTraceTag(1630826858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600E2DD RID: 58077 RVA: 0x00595C34 File Offset: 0x00593E34
		private void ElementActivatedFolder(SPWeb web, XmlNodeList xnlProperties)
		{
			SPFolder spfolder = web.GetFolder(this.Url);
			if (!spfolder.Exists)
			{
				ULS.SendTraceTag(2414801U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Trying to apply properties to folder '{0}' that does not exist. AlwaysCreateFolder={1}.", new object[] { this.Url, this.AlwaysCreateFolder });
				SPList parentListNoThrow = spfolder.ParentListNoThrow;
				if (parentListNoThrow != null && parentListNoThrow.RestrictUserUpdates)
				{
					ULS.SendTraceTag(2483807U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not importing properties for folder '{0}' as the containing list is marked restricted", new object[] { this.Url });
					return;
				}
				if (this.AlwaysCreateFolder)
				{
					spfolder = web.Folders.Add(this.Url);
				}
			}
			if (spfolder.Exists)
			{
				SPPropertyBagElement.FolderPropertyEvaluator folderPropertyEvaluator = new SPPropertyBagElement.FolderPropertyEvaluator(spfolder);
				SPPropertyBagElement.InsertProperties(spfolder.Properties, xnlProperties, this.Url, web, folderPropertyEvaluator);
				spfolder.Update();
				return;
			}
			string text = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_InvalidFolder", new object[0]), new object[] { this.Url });
			ULS.SendTraceTag(1630826856U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600E2DE RID: 58078 RVA: 0x00595D5C File Offset: 0x00593F5C
		private static void InsertProperties(Hashtable propertyCollection, XmlNodeList xnlProperties, string parentUrl, SPWeb web, SPPropertyBagElement.IPropertyEvaluator evaluator)
		{
			foreach (object obj in xnlProperties)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Value");
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, "Type");
				Type type = SPPropertyBagElement.GetTypeFromString(text3);
				if (string.IsNullOrEmpty(text))
				{
					if (!string.IsNullOrEmpty(text2))
					{
						string text4 = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_KeyNull", new object[0]), new object[] { text2, parentUrl });
						ULS.SendTraceTag(1651599922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text4);
					}
				}
				else
				{
					if (propertyCollection.ContainsKey(text))
					{
						object obj2 = propertyCollection[text];
						Type type2 = null;
						if (obj2 != null)
						{
							type2 = obj2.GetType();
						}
						if (type2 != null && type2 != type && type2 == typeof(string))
						{
							string text5 = "Property '{0}' provided value '{1}' with type '{2}' for URL '{3}', this does not match the type ({4}) of the existing value ({5}). Will try to convert provided value to the type of the existing type.";
							ULS.SendTraceTag(1066199U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Format(CultureInfo.CurrentUICulture, text5, new object[] { text, text2, type, parentUrl, type2, obj2 }));
							type = type2;
						}
						propertyCollection.Remove(text);
					}
					object obj3 = SPPropertyBagElement.GetPropertyValue(type, text2);
					if (obj3 == null)
					{
						string text6 = string.Format(web.Locale, SPResource.GetString("ImportPropertyBag_ValueNull", new object[0]), new object[] { text, parentUrl });
						ULS.SendTraceTag(1651599925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text6);
					}
					if (text.Equals("vti_privatelistexempt", StringComparison.OrdinalIgnoreCase))
					{
						string text7 = obj3 as string;
						if (text7 != null)
						{
							bool flag = false;
							if (bool.TryParse(text7, out flag))
							{
								obj3 = flag;
							}
						}
					}
					if (evaluator != null && obj3 != null)
					{
						object obj4;
						bool flag2 = evaluator.DoPropertyEvaluation(text, obj3, out obj4);
						if (flag2)
						{
							propertyCollection.Add(text, obj4);
						}
						else
						{
							propertyCollection.Add(text, obj3);
						}
					}
					else
					{
						propertyCollection.Add(text, obj3);
					}
				}
			}
		}

		// Token: 0x0600E2DF RID: 58079 RVA: 0x00595FB4 File Offset: 0x005941B4
		private static Type GetTypeFromString(string type)
		{
			if (type == "int")
			{
				return typeof(int);
			}
			if (type == "string")
			{
				return typeof(string);
			}
			if (type == "DateTime")
			{
				return typeof(DateTime);
			}
			return typeof(object);
		}

		// Token: 0x0600E2E0 RID: 58080 RVA: 0x00596014 File Offset: 0x00594214
		private static object GetPropertyValue(Type type, string value)
		{
			object obj = null;
			try
			{
				if (type == typeof(int))
				{
					obj = int.Parse(value, CultureInfo.InvariantCulture);
				}
				else if (type == typeof(string))
				{
					obj = value;
				}
				else if (type == typeof(DateTime))
				{
					obj = SPUtility.CreateDateTimeFromISO8601DateTimeString(value);
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1651599924U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error Converting Value in PropertyBag: " + ex.ToString());
				return null;
			}
			return obj;
		}

		// Token: 0x0600E2E1 RID: 58081 RVA: 0x005960B8 File Offset: 0x005942B8
		private string GetRelativeListUrl(SPWeb web, string webrelativeListUrl)
		{
			if (web.ServerRelativeUrl == "/")
			{
				return web.ServerRelativeUrl + webrelativeListUrl;
			}
			return web.ServerRelativeUrl + "/" + webrelativeListUrl;
		}

		// Token: 0x0600E2E2 RID: 58082 RVA: 0x005960EA File Offset: 0x005942EA
		private SPResourcePath GetRelativeListPath(SPWeb web, SPResourcePath webRelativeListPath)
		{
			return SPUtility.ConcatUrls(web.ServerRelativePath, webRelativeListPath);
		}

		// Token: 0x0600E2E3 RID: 58083 RVA: 0x005960F8 File Offset: 0x005942F8
		private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1630826859U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
			}
			if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
			{
				return site.RootWeb;
			}
			if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
			{
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1630826860U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
				}
				return web;
			}
			string name = base.XmlDefinition.Name;
			string text = base.FeatureDefinition.Scope.ToString();
			ULS.SendTraceTag(1630826861U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", new object[]
			{
				name,
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id,
				base.ElementManifest.FeatureRelativePath,
				text
			});
			throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", new object[] { name, text }));
		}

		// Token: 0x04008EC7 RID: 36551
		internal const string m_tagPropertyBag = "PropertyBag";

		// Token: 0x04008EC8 RID: 36552
		internal const string attrItemIndex = "ItemIndex";

		// Token: 0x04008EC9 RID: 36553
		internal const string m_attrUrl = "Url";

		// Token: 0x04008ECA RID: 36554
		internal const string m_attrIsPath = "IsPath";

		// Token: 0x04008ECB RID: 36555
		internal const string m_attrParentType = "ParentType";

		// Token: 0x04008ECC RID: 36556
		internal const string attrHyperlinkBaseUrl = "HyperlinkBaseUrl";

		// Token: 0x020015B9 RID: 5561
		private interface IPropertyEvaluator
		{
			// Token: 0x0600E2E5 RID: 58085
			bool DoPropertyEvaluation(string propertyName, object propertyValue, out object newPropertyValue);
		}

		// Token: 0x020015BA RID: 5562
		private class FolderPropertyEvaluator : SPPropertyBagElement.IPropertyEvaluator
		{
			// Token: 0x0600E2E6 RID: 58086 RVA: 0x0059620A File Offset: 0x0059440A
			public FolderPropertyEvaluator(SPFolder folder)
			{
				this.m_folder = folder;
			}

			// Token: 0x0600E2E7 RID: 58087 RVA: 0x0059621C File Offset: 0x0059441C
			public bool DoPropertyEvaluation(string propertyName, object propertyValue, out object newPropertyValue)
			{
				newPropertyValue = null;
				if (string.Compare("vti_contenttypeorder", propertyName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					return false;
				}
				if (propertyValue == null)
				{
					ULS.SendTraceTag(1719153778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done because its current value is null.", new object[] { "vti_contenttypeorder" });
					return false;
				}
				if (typeof(string) != propertyValue.GetType())
				{
					ULS.SendTraceTag(1719153779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} was not done because its current value is not of type string.", new object[] { "vti_contenttypeorder" });
					return false;
				}
				if (this.m_folder.ParentList == null)
				{
					ULS.SendTraceTag(1719153780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} was not done because the SPFolder does not have a ParentList", new object[] { "vti_contenttypeorder" });
					return false;
				}
				string text = (string)propertyValue;
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1719153781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done because the current string value is null or empty", new object[] { "vti_contenttypeorder" });
					return false;
				}
				SPContentTypeCollection contentTypes = this.m_folder.ParentList.ContentTypes;
				StringBuilder stringBuilder = null;
				foreach (string text2 in text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
				{
					SPContentTypeId spcontentTypeId = new SPContentTypeId(text2);
					SPContentTypeId spcontentTypeId2 = contentTypes.BestMatch(spcontentTypeId);
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
					}
					else
					{
						stringBuilder.Append(",");
					}
					if (SPContentTypeId.Root != spcontentTypeId2)
					{
						stringBuilder.Append(spcontentTypeId2.ToString());
					}
					else
					{
						stringBuilder.Append(text2);
						ULS.SendTraceTag(1719153782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Property evaluation for property {0} could not find a best match for content type id {1} so this id was not changed.", new object[] { "vti_contenttypeorder", text2 });
					}
				}
				if (stringBuilder != null)
				{
					newPropertyValue = stringBuilder.ToString();
					return true;
				}
				ULS.SendTraceTag(1719153783U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Property evaluation for property {0} was not done.", new object[] { "vti_contenttypeorder" });
				return false;
			}

			// Token: 0x04008ECD RID: 36557
			private SPFolder m_folder;
		}
	}
}
