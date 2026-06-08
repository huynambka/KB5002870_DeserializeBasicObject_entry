using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls.WebUI;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class ListItemSolution
{
	private delegate void PropertySetter<T>(T newValue);

	private const string EditFormFileName = "editifs.aspx";

	internal const string DisplayFormFileName = "displayifs.aspx";

	private const string NewFormFileName = "newifs.aspx";

	private const string FormUrlNamespace = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url";

	private static string SolutionFileName = "template.xsn";

	private static string ListFormFlagPropertyName = "ipfs_listform";

	private static string ListFormFlagPropertyValue = "true";

	private static string InfoPathEnabledPropertyName = "_ipfs_infopathenabled";

	private static string InfoPathSolutionPropertyName = "_ipfs_solutionName";

	internal static bool DetectIfListInfoPathEnabled(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			SPContentType val = list.ContentTypes[contentTypeId];
			if (val != null)
			{
				SPFolder val2;
				try
				{
					val2 = val.ResourceFolder;
				}
				catch (UnauthorizedAccessException)
				{
					val2 = null;
				}
				if (val2 != null && val2.Properties.ContainsKey(InfoPathEnabledPropertyName))
				{
					string a = val2.Properties[InfoPathEnabledPropertyName].ToString();
					if (string.Equals(a, "true", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
	}

	internal static bool IsListInfoPathEnabled(SPList list, SPContentTypeId contentTypeId, out string oldSoutionName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!DetectIfListInfoPathEnabled(list, contentTypeId))
		{
			oldSoutionName = null;
			return false;
		}
		oldSoutionName = SolutionName(list, contentTypeId);
		if (string.IsNullOrEmpty(oldSoutionName))
		{
			return false;
		}
		return true;
	}

	internal static string SolutionName(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			SPFolder val;
			try
			{
				val = list.ContentTypes[contentTypeId].ResourceFolder;
			}
			catch (UnauthorizedAccessException)
			{
				val = null;
			}
			if (val != null && val.Properties.ContainsKey(InfoPathSolutionPropertyName))
			{
				return val.Properties[InfoPathSolutionPropertyName].ToString();
			}
			return null;
		}
	}

	internal static string GetDefaultListForm(SPList list, string url)
	{
		string result = null;
		if (list != null && !string.IsNullOrEmpty(url))
		{
			if (url.Contains("editifs.aspx"))
			{
				result = list.DefaultEditFormUrl;
			}
			else if (url.Contains("newifs.aspx"))
			{
				result = list.DefaultNewFormUrl;
			}
			else if (url.Contains("displayifs.aspx"))
			{
				result = list.DefaultDisplayFormUrl;
			}
		}
		return result;
	}

	internal static void RevertInfoPathEnabledList(SPList list, string contentTypeIdValue, bool removeForm)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(contentTypeIdValue);
		SPContentType val2 = list.ContentTypes[val];
		if (val2 != null)
		{
			ULS.SendTraceTag(1832006758u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Resetting the list {0} (ContentType={1}) to use the default SharePoint form", list.Title, val2.Name);
			val2.EditFormUrl = string.Empty;
			val2.NewFormUrl = string.Empty;
			val2.DisplayFormUrl = string.Empty;
			val2.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
			val2.Update();
			SPFolder resourceFolder = val2.ResourceFolder;
			if (resourceFolder.Properties.ContainsKey(InfoPathEnabledPropertyName))
			{
				resourceFolder.Properties[InfoPathEnabledPropertyName] = bool.FalseString;
				resourceFolder.Update();
			}
			if (removeForm)
			{
				DeleteFormCustomizationFiles(list, val, resourceFolder);
			}
		}
	}

	private unsafe static void DeleteFormCustomizationFiles(SPList list, SPContentTypeId contentTypeId, SPFolder contentTypeFolder)
	{
		string text = "";
		if (contentTypeFolder.Properties.ContainsKey(InfoPathSolutionPropertyName) && contentTypeFolder.Properties[InfoPathSolutionPropertyName] != null)
		{
			text = contentTypeFolder.Properties[InfoPathSolutionPropertyName].ToString();
			DeleteFileFromFolder(contentTypeFolder, text);
			contentTypeFolder.Properties.Remove(InfoPathSolutionPropertyName);
			contentTypeFolder.Update();
			DeleteFileFromFolder(contentTypeFolder, "editifs.aspx");
			DeleteFileFromFolder(contentTypeFolder, "displayifs.aspx");
			DeleteFileFromFolder(contentTypeFolder, "newifs.aspx");
		}
		else
		{
			ULS.SendTraceTag(1832006760u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Monitorable, "Property name {0} not found in the property bag of resource folder for SPContentType:{2} on SPList with id={1}, ", InfoPathSolutionPropertyName, list.ID.ToString(), ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString());
		}
	}

	private static void DeleteFileFromFolder(SPFolder folder, string fileName)
	{
		string text = Path.Combine(folder.Url, fileName);
		SPFile file = folder.ParentWeb.GetFile(text);
		if (file != null && file.Exists)
		{
			file.Delete();
		}
	}

	internal static string SoutionFileUrl(SPContentType contentType, string soutionName)
	{
		return contentType.ParentWeb.Url + "/" + contentType.ResourceFolder.Url + "/" + soutionName;
	}

	private static string SolutionFileListRelativeUrl(SPContentType contentType, string soutionName)
	{
		string url = SiteAndWebCache.ConvertToListRelativeUrl(contentType.ParentList, contentType.ResourceFolder.ServerRelativeUrl);
		url = UrlUtils.EnsureTrailingSlash(url);
		return url + soutionName;
	}

	internal static ConverterLog SetFormForContentType(SPSite site, SPList list, SPContentType contentType, byte[] cabinetBytes)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		FormsService local = FormsService.GetLocal();
		using LightTransaction lightTransaction = new LightTransaction("SetFormForContentType");
		SPFile solutionFile = null;
		SPFolder folder = contentType.ResourceFolder;
		string oldSolutionUrl = GetOldSolutionUrl(contentType.Id, list, folder);
		if (!string.IsNullOrEmpty(oldSolutionUrl) && !CanOverwrite(folder.ParentWeb, oldSolutionUrl))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SetListFormErrorFileCheckedOut, oldSolutionUrl);
		}
		string fileName;
		if (string.IsNullOrEmpty(oldSolutionUrl) && !IsFileNameInUse(folder, SolutionFileName))
		{
			fileName = SolutionFileName;
		}
		else
		{
			fileName = string.Format(CultureInfo.InvariantCulture, "{0}.xsn", new object[1] { Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture) });
		}
		string fileName2 = ((!string.IsNullOrEmpty(oldSolutionUrl)) ? Path.GetFileName(oldSolutionUrl) : fileName);
		lightTransaction.RunOperation("Add solution file:" + fileName, delegate
		{
			solutionFile = folder.Files.Add(fileName, cabinetBytes);
		}, delegate
		{
			if (solutionFile != null && solutionFile.Exists)
			{
				solutionFile.Delete();
			}
		});
		EnsureListFormFlag(solutionFile);
		NonAdminSolution.Activate(ConversionContext.ListFormConversionContext(list, contentType.Id), local, site, solutionFile, (!string.IsNullOrEmpty(oldSolutionUrl)) ? NonAdminSolution.ActivationFlags.NoConvertedFile : NonAdminSolution.ActivationFlags.Normal, out var conversionLog);
		if (conversionLog.Failed())
		{
			solutionFile.Delete();
		}
		else
		{
			MarkContentTypeEditable(lightTransaction, list, contentType.Id, fileName2);
			if (!string.IsNullOrEmpty(oldSolutionUrl))
			{
				SPFile file = solutionFile.ParentFolder.ParentWeb.GetFile(oldSolutionUrl);
				if (file.Exists)
				{
					file.Delete();
				}
				solutionFile.MoveTo(oldSolutionUrl);
			}
		}
		lightTransaction.Done();
		return conversionLog;
	}

	private static bool DoesUserHaveDesignerPermissions(SPWeb web)
	{
		return ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)256);
	}

	private static bool CanOverwrite(SPWeb web, string destinationUrl)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		SPFile file = web.GetFile(destinationUrl);
		if (file.Exists && (int)file.CheckOutType != 2)
		{
			return false;
		}
		return true;
	}

	private static bool IsFileNameInUse(SPFolder folder, string fileName)
	{
		bool result = false;
		string text = Path.Combine(folder.Url, fileName);
		SPFile file = folder.ParentWeb.GetFile(text);
		if (file.Exists)
		{
			result = true;
		}
		return result;
	}

	private static string GetOldSolutionUrl(SPContentTypeId contentTypeId, SPList list, SPFolder folder)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		string text = SolutionName(list, contentTypeId);
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = Path.Combine(folder.Url, text);
			SPFile file = folder.ParentWeb.GetFile(text2);
			if (file == null || !file.Exists)
			{
				file = null;
			}
			else
			{
				ULS.SendTraceTag(1832006762u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Deleting old solution file ({0}) for list ({1}) and contenttype ({2})", text, list.Title, contentTypeId);
				result = file.ServerRelativeUrl;
			}
		}
		return result;
	}

	private static void MarkContentTypeEditable(LightTransaction transaction, SPList list, SPContentTypeId contentTypeId, string fileName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = list.ContentTypes[contentTypeId];
		SPFolder resourceFolder = val.ResourceFolder;
		ULS.SendTraceTag(1832006763u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Updating list {0} and content type {1} (resourceFolder={2})", list.Title, val.Name, resourceFolder.Url);
		UpdateListProperties(transaction, resourceFolder, fileName);
		string solutionFileRelativeUrl = SolutionFileListRelativeUrl(val, fileName);
		ConfigureEditing(transaction, val, solutionFileRelativeUrl);
	}

	private static void UpdateListProperties(LightTransaction transaction, SPFolder contentTypeFolder, string fileName)
	{
		if (!contentTypeFolder.Properties.ContainsKey(InfoPathSolutionPropertyName) || contentTypeFolder.Properties[InfoPathSolutionPropertyName] == null || !contentTypeFolder.Properties[InfoPathSolutionPropertyName].ToString().Equals(fileName, StringComparison.OrdinalIgnoreCase) || !contentTypeFolder.Properties.ContainsKey(InfoPathEnabledPropertyName) || !contentTypeFolder.Properties[InfoPathEnabledPropertyName].ToString().Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			string oldFileNameValue = (contentTypeFolder.Properties.ContainsKey(InfoPathSolutionPropertyName) ? contentTypeFolder.Properties[InfoPathSolutionPropertyName].ToString() : null);
			string oldEnabledValue = (contentTypeFolder.Properties.ContainsKey(InfoPathEnabledPropertyName) ? contentTypeFolder.Properties[InfoPathEnabledPropertyName].ToString() : null);
			transaction.RunOperation("Set file name property for CT", delegate
			{
				contentTypeFolder.Properties[InfoPathSolutionPropertyName] = fileName;
				contentTypeFolder.Properties[InfoPathEnabledPropertyName] = bool.TrueString;
				contentTypeFolder.Update();
			}, delegate
			{
				contentTypeFolder.Properties[InfoPathSolutionPropertyName] = oldFileNameValue;
				contentTypeFolder.Properties[InfoPathEnabledPropertyName] = oldEnabledValue;
				contentTypeFolder.Update();
			});
		}
	}

	private static void EnsureListFormFlag(SPFile originalFile)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		ULS.SendTraceTag(1832006764u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ListItemSolution: EnsureListFormFlag for \"{0}\", CheckOutStatus={1}", originalFile.Url, (int)originalFile.CheckOutType);
		if (!IsListFormFlagPresent(originalFile))
		{
			originalFile.Properties[ListFormFlagPropertyName] = ListFormFlagPropertyValue;
			originalFile.Update();
		}
	}

	internal static bool IsListFormFlagPresent(SPFile originalFile)
	{
		if (originalFile.Properties.ContainsKey(ListFormFlagPropertyName))
		{
			object obj = originalFile.Properties[ListFormFlagPropertyName];
			if (obj != null)
			{
				return obj.ToString() == ListFormFlagPropertyValue;
			}
			return false;
		}
		return false;
	}

	private static void ConfigureEditing(LightTransaction transaction, SPContentType contentType, string solutionFileRelativeUrl)
	{
		SPFolder resourceFolder = contentType.ResourceFolder;
		SPList parentList = contentType.ParentList;
		EnsurePage(transaction, parentList, resourceFolder, (PAGETYPE)6, "editifs.aspx", contentType, solutionFileRelativeUrl);
		EnsurePage(transaction, parentList, resourceFolder, (PAGETYPE)8, "newifs.aspx", contentType, solutionFileRelativeUrl);
		EnsurePage(transaction, parentList, resourceFolder, (PAGETYPE)4, "displayifs.aspx", contentType, solutionFileRelativeUrl);
		UpdateContentTypeProperties(transaction, parentList, contentType, resourceFolder);
	}

	private static void UpdateContentTypeProperties(LightTransaction transaction, SPList list, SPContentType contentType, SPFolder folder)
	{
		string oldEditFormUrl = contentType.EditFormUrl;
		string oldNewFormUrl = contentType.NewFormUrl;
		string oldDisplayFormUrl = contentType.DisplayFormUrl;
		bool updateContentType = false;
		string baseUrl = SiteAndWebCache.ConvertToListRelativeUrl(list, folder.ServerRelativeUrl);
		baseUrl = UrlUtils.EnsureTrailingSlash(baseUrl);
		transaction.RunOperation("UpdateContentTypeProperties", delegate
		{
			updateContentType |= EnsurePropertyOnNullOrEmpty(oldEditFormUrl, baseUrl + "editifs.aspx", delegate(string value)
			{
				contentType.EditFormUrl = value;
			});
			updateContentType |= EnsurePropertyOnNullOrEmpty(oldNewFormUrl, baseUrl + "newifs.aspx", delegate(string value)
			{
				contentType.NewFormUrl = value;
			});
			updateContentType |= EnsurePropertyOnNullOrEmpty(oldDisplayFormUrl, baseUrl + "displayifs.aspx", delegate(string value)
			{
				contentType.DisplayFormUrl = value;
			});
			if (updateContentType)
			{
				contentType.Update();
			}
		}, delegate
		{
			contentType.EditFormUrl = oldEditFormUrl;
			contentType.NewFormUrl = oldNewFormUrl;
			contentType.DisplayFormUrl = oldDisplayFormUrl;
			contentType.Update();
		});
	}

	private static bool EnsureProperty<T>(T currentValue, T newValue, PropertySetter<T> propertySetter)
	{
		if ((currentValue == null && newValue != null) || (currentValue != null && !currentValue.Equals(newValue)))
		{
			propertySetter(newValue);
			return true;
		}
		return false;
	}

	private static bool EnsureProperty(string currentValue, string newValue, PropertySetter<string> propertySetter)
	{
		if ((currentValue == null && newValue != null) || (currentValue != null && !currentValue.Equals(newValue, StringComparison.Ordinal)))
		{
			propertySetter(newValue);
			return true;
		}
		return false;
	}

	private static bool EnsurePropertyOnNullOrEmpty(string currentValue, string newValue, PropertySetter<string> propertySetter)
	{
		if (string.IsNullOrEmpty(currentValue) && !string.IsNullOrEmpty(newValue))
		{
			propertySetter(newValue);
			return true;
		}
		return false;
	}

	private static void EnsurePage(LightTransaction transaction, SPList myList, SPFolder folder, PAGETYPE desiredPageType, string pageFileName, SPContentType contentType, string solutionFileRelativeUrl)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		SPFile myDefaultEditForm = null;
		string text = Path.Combine(folder.Url, pageFileName);
		SPFile file = folder.ParentWeb.GetFile(text);
		if (file.Exists)
		{
			ULS.SendTraceTag(1832006766u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "File for the page already existis:{0}", file.ServerRelativeUrl);
			myDefaultEditForm = file;
		}
		else
		{
			transaction.RunOperation("Adding page:" + pageFileName, delegate
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected O, but got Unknown
				if (DoesUserHaveDesignerPermissions(folder.ParentWeb))
				{
					GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
					try
					{
						myDefaultEditForm = folder.Files.Add(folder.ServerRelativeUrl + "/" + pageFileName, (SPTemplateFileType)2);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}, delegate
			{
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Expected O, but got Unknown
				if (myDefaultEditForm != null && myDefaultEditForm.Exists && DoesUserHaveDesignerPermissions(folder.ParentWeb))
				{
					GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
					try
					{
						myDefaultEditForm.Delete();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			});
		}
		EnsureWebPart(myList, myDefaultEditForm, desiredPageType, contentType, solutionFileRelativeUrl);
	}

	private static void EnsureWebPart(SPList list, SPFile webPartPage, PAGETYPE desiredPageType, SPContentType contentType, string solutionFileRelativeUrl)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Invalid comparison between Unknown and I4
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		BrowserFormWebPart editingWebPart = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		ULS.SendTraceTag(1832006767u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "This should configure page for following mode:{0}", desiredPageType);
		SPLimitedWebPartManager limitedWebPartManager = webPartPage.GetLimitedWebPartManager(PersonalizationScope.Shared);
		foreach (object item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			if (item is BrowserFormWebPart browserFormWebPart && browserFormWebPart.FormLocation.Equals(solutionFileRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				if (editingWebPart == null)
				{
					editingWebPart = browserFormWebPart;
					continue;
				}
				ULS.SendTraceTag(1832006768u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Multiple IPFS web parts found on a page");
				flag = true;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1832006769u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Customizing first WebPart only.");
		}
		if (editingWebPart == null)
		{
			ULS.SendTraceTag(1832006770u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Createing new WebPart");
			editingWebPart = new BrowserFormWebPart();
			flag2 = true;
		}
		IListWebPart listWebPart = (IListWebPart)(object)editingWebPart;
		if (listWebPart == null)
		{
			ULS.SendTraceTag(1832006771u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "BrowserFormWebPart does not support IListWebPart");
		}
		else
		{
			flag3 |= EnsureProperty(listWebPart.PageType, desiredPageType, delegate(PAGETYPE value)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				listWebPart.PageType = value;
			});
			flag3 |= EnsureProperty(listWebPart.ListId, list.ID, delegate(Guid value)
			{
				listWebPart.ListId = value;
			});
			flag3 |= EnsureProperty(listWebPart.ViewFlags, (SPViewFlags)0, delegate(SPViewFlags value)
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				listWebPart.ViewFlags = value;
			});
			ULS.SendTraceTag(1832006772u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "BrowserFormWebPart configured with pageType={0}, ListId={1}, ViewFlags={2}", listWebPart.PageType, listWebPart.ListId.ToString("B"), listWebPart.ViewFlags);
		}
		flag3 |= EnsureProperty(((Part)(object)editingWebPart).ChromeType, PartChromeType.None, delegate(PartChromeType value)
		{
			((Part)(object)editingWebPart).ChromeType = value;
		});
		flag3 |= EnsureProperty(editingWebPart.FormLocation, solutionFileRelativeUrl, delegate(string value)
		{
			editingWebPart.FormLocation = value;
		});
		flag3 |= EnsureProperty(editingWebPart.ContentTypeId, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), delegate(string value)
		{
			editingWebPart.ContentTypeId = value;
		});
		flag3 |= EnsureProperty(editingWebPart.ListFormMode, ((int)desiredPageType == 4) ? ListFormMode.ReadOnly : ListFormMode.Editable, delegate(ListFormMode value)
		{
			editingWebPart.ListFormMode = value;
		});
		flag3 |= EnsureProperty(editingWebPart.SubmitBehavior, SubmitBehavior.FormDefault, delegate(SubmitBehavior value)
		{
			editingWebPart.SubmitBehavior = value;
		});
		flag3 |= EnsureProperty(((Part)(object)editingWebPart).Title, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InfoPathBrowserFormTitleWebPart), delegate(string value)
		{
			((Part)(object)editingWebPart).Title = value;
		});
		flag3 |= EnsureProperty(((Part)(object)editingWebPart).Description, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InfoPathBrowserFormDescriptionWebPart), delegate(string value)
		{
			((Part)(object)editingWebPart).Description = value;
		});
		if (flag2)
		{
			ULS.SendTraceTag(1832006773u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Adding BrowserFormWebPart to the page into zone Main");
			limitedWebPartManager.AddWebPart((WebPart)(object)editingWebPart, "Main", 1);
		}
		else if (flag3)
		{
			ULS.SendTraceTag(1832006774u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Updating BrowserFormWebPart with expected values", contentType.Id, desiredPageType, solutionFileRelativeUrl);
			limitedWebPartManager.SaveChanges((WebPart)(object)editingWebPart);
		}
		else
		{
			ULS.SendTraceTag(1832006775u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "BrowserFormWebPart is already configured with expected values", contentType.Id, desiredPageType, solutionFileRelativeUrl);
		}
	}

	internal static string PerformListSchemaChanges(SPList list, SPContentTypeId contentTypeId, string newFields, string updateFields, string deleteFields)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1832006776u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Performing list schema changes for list ({0}) and contenttype ({1})", list.Title, contentTypeId);
		string result = string.Empty;
		if (!string.IsNullOrEmpty(newFields))
		{
			result = HandleNewFields(list, contentTypeId, newFields);
		}
		if (!string.IsNullOrEmpty(updateFields))
		{
			HandleUpdateFields(list, contentTypeId, updateFields);
		}
		if (!string.IsNullOrEmpty(deleteFields))
		{
			HandleDeleteFields(list, contentTypeId, deleteFields);
		}
		return result;
	}

	private static string HandleNewFields(SPList list, SPContentTypeId contentTypeId, string newFields)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		ULS.SendTraceTag(1832006777u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling list schema changes for the following new fields: ({0})", newFields);
		string empty = string.Empty;
		string empty2 = string.Empty;
		SPContentType val = null;
		SPField val2 = null;
		StringBuilder stringBuilder = new StringBuilder();
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(newFields);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator();
		stringBuilder.Append("<Fields><newFields>");
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("Fields/Field");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			empty = item.GetAttribute("Name", string.Empty);
			empty2 = list.Fields.AddFieldAsXml(item.OuterXml, true, (SPAddFieldOptions)10);
			if (!empty.Equals(empty2, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(1832006778u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Requested internal name ({0}) was renamed to ({1})", empty, empty2);
				stringBuilder.AppendFormat("<Field Name=\"{0}\" NewName=\"{1}\"></Field>", empty, empty2);
			}
			val = list.ContentTypes[contentTypeId];
			val2 = list.Fields.GetFieldByInternalName(empty2);
			val.FieldLinks.Add(new SPFieldLink(val2));
			val.Update();
		}
		stringBuilder.Append("</newFields></Fields>");
		return stringBuilder.ToString();
	}

	private static void HandleDeleteFields(SPList list, SPContentTypeId contentTypeId, string deleteFields)
	{
		//IL_0216: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1832006960u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling list schema changes for the following delete fields: ({0})", deleteFields);
		SPContentType val = null;
		bool flag = true;
		string empty = string.Empty;
		SPField val2 = null;
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(deleteFields);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("Fields/Field");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			empty = item.GetAttribute("Name", string.Empty);
			if (string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832006961u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "No field name was specified for this field ({0}).", item.OuterXml);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			val2 = list.Fields.GetFieldByInternalName(empty);
			flag = true;
			if (!val2.CanBeDeleted || val2.AllowDeletion == false)
			{
				flag = false;
			}
			else
			{
				foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val3 = item2;
					if (!((object)val3.Id/*cast due to .constrained prefix*/).Equals((object)contentTypeId) && val3.FieldLinks[val2.Id] != null)
					{
						flag = false;
						break;
					}
				}
			}
			ULS.SendTraceTag(1832006962u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Deleting field ({0}) from content type ({1})", empty, contentTypeId);
			val = list.ContentTypes[contentTypeId];
			val.FieldLinks.Delete(val2.Id);
			val.Update();
			if (flag)
			{
				ULS.SendTraceTag(1832006963u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Deleting field ({0}) from the list ({1})", empty, list.Title);
				try
				{
					list.Fields.Delete(empty);
					list.Update();
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1832006964u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.High, "Deleting field ({0}) failed from list ({1}) with SPException: ({2})", empty, list.Title, ((object)ex2).ToString());
				}
			}
		}
	}

	private static void HandleUpdateFields(SPList list, SPContentTypeId contentTypeId, string updateFields)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1832006965u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling list schema changes for the following update fields: ({0})", updateFields);
		SPContentType val = null;
		SPFieldLink val2 = null;
		SPField val3 = null;
		bool flag = false;
		bool flag2 = false;
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag3 = false;
		flag3 = ((object)list.ContentTypes[0].Id/*cast due to .constrained prefix*/).Equals((object)contentTypeId);
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(updateFields);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("Fields/Field");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			flag = false;
			flag2 = false;
			empty = item.GetAttribute("Name", string.Empty);
			if (string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832006966u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "No field name was specified for this field ({0}).", item.OuterXml);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			ULS.SendTraceTag(1832006967u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Processing field update for: ({0})", empty);
			val3 = list.Fields.GetFieldByInternalName(empty);
			if (val3 == null)
			{
				ULS.SendTraceTag(1832006968u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "The requested field ({0}) no longer exists in the list ({1}).", item.OuterXml, list.Title);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SetListSchemaChangesForListFormFieldMissing, empty);
			}
			empty2 = item.GetAttribute("Required", string.Empty);
			if (!string.IsNullOrEmpty(empty2))
			{
				flag = true;
				flag2 = (empty2.Equals("true", StringComparison.OrdinalIgnoreCase) ? true : false);
				if (flag3)
				{
					ULS.SendTraceTag(1832006969u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Setting the field's required to ({0}) for a default content type", empty2);
					val3.Required = flag2;
				}
			}
			UpdateFieldProperties(list, val3, item);
			val = list.ContentTypes[contentTypeId];
			if (!IsFieldInternal(empty))
			{
				val2 = null;
				try
				{
					val2 = val.FieldLinks[val3.Id];
				}
				catch (ArgumentException)
				{
				}
				if (val2 == null)
				{
					ULS.SendTraceTag(1832007009u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "This field no longer exists in the content type - we are adding it back.");
					val2 = new SPFieldLink(val3);
					val.FieldLinks.Add(val2);
					val.Update();
				}
				if (flag && !flag3)
				{
					ULS.SendTraceTag(1832007010u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Setting the field's required for a non default content type");
					val2.Required = flag2;
					val.Update();
				}
			}
		}
	}

	private static bool IsFieldInternal(string fieldName)
	{
		if (!fieldName.Equals("Author", StringComparison.Ordinal) && !fieldName.Equals("Editor", StringComparison.Ordinal) && !fieldName.Equals("Modified", StringComparison.Ordinal))
		{
			return fieldName.Equals("Created", StringComparison.Ordinal);
		}
		return true;
	}

	private static void UpdateFieldProperties(SPList list, SPField fieldChange, XPathNavigator fieldNode)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool fIsMulti = false;
		bool flag = false;
		SPFieldType val = (SPFieldType)0;
		XPathNavigator xPathNavigator = null;
		empty = fieldNode.GetAttribute("DisplayName", string.Empty);
		ULS.SendTraceTag(1832007011u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Setting the field's display name to: ({0})", empty);
		fieldChange.Title = empty;
		if (!IsFieldInternal(fieldChange.InternalName))
		{
			empty = fieldNode.GetAttribute("Type", string.Empty);
			ULS.SendTraceTag(1832007012u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Setting the field's type to: ({0})", empty);
			if (empty.Equals("LookupMulti", StringComparison.Ordinal))
			{
				val = (SPFieldType)Enum.Parse(typeof(SPFieldType), "Lookup");
				fieldChange.TypeAsString = empty;
				fIsMulti = true;
			}
			else if (empty.Equals("UserMulti", StringComparison.Ordinal))
			{
				val = (SPFieldType)Enum.Parse(typeof(SPFieldType), "User");
				fieldChange.TypeAsString = empty;
				fIsMulti = true;
			}
			else if (!empty.Equals("TaxonomyFieldType", StringComparison.Ordinal) && !empty.Equals("TaxonomyFieldTypeMulti", StringComparison.Ordinal))
			{
				val = (SPFieldType)Enum.Parse(typeof(SPFieldType), empty);
				if (fieldChange.Type != val)
				{
					flag = true;
					fieldChange.Type = val;
				}
			}
			if (flag)
			{
				empty2 = fieldChange.InternalName;
				fieldChange.Update();
				fieldChange = list.Fields.GetFieldByInternalName(empty2);
			}
			xPathNavigator = fieldNode.SelectSingleNode("./*[local-name()='Default']");
			if (xPathNavigator != null)
			{
				empty = xPathNavigator.InnerXml;
				ULS.SendTraceTag(1832007013u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Setting the field's default value to: ({0})", empty);
				fieldChange.DefaultValue = empty;
			}
			UpdateFieldTypeProperties(fieldNode, fieldChange, val, fIsMulti);
		}
		ULS.SendTraceTag(1832007014u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Performing the field update.");
		fieldChange.Update();
	}

	private static void UpdateFieldTypeProperties(XPathNavigator fieldNode, SPField fieldChange, SPFieldType fieldType, bool fIsMulti)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Expected O, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Expected O, but got Unknown
		string empty = string.Empty;
		double num = 0.0;
		int num2 = 0;
		XPathNodeIterator xPathNodeIterator = null;
		switch (fieldType - 2)
		{
		case 7:
		case 8:
		{
			ULS.SendTraceTag(1832007015u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a Number or Currency Type");
			SPFieldNumber val2 = (SPFieldNumber)fieldChange;
			empty = fieldNode.GetAttribute("Min", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007016u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Min Value: ({0}).", empty);
				num = double.Parse(empty, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat);
				val2.MinimumValue = num;
			}
			else
			{
				val2.MinimumValue = double.MinValue;
			}
			empty = fieldNode.GetAttribute("Max", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007017u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Max Value: ({0}).", empty);
				num = double.Parse(empty, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat);
				val2.MaximumValue = num;
			}
			else
			{
				val2.MaximumValue = double.MaxValue;
			}
			break;
		}
		case 1:
		{
			ULS.SendTraceTag(1832007018u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a Note Type");
			SPFieldMultiLineText val6 = (SPFieldMultiLineText)fieldChange;
			empty = fieldNode.GetAttribute("RichText", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007019u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Rich Text Value: ({0}).", empty);
				if (empty.Equals("false", StringComparison.OrdinalIgnoreCase))
				{
					val6.RichText = false;
				}
				else
				{
					val6.RichText = true;
				}
			}
			empty = fieldNode.GetAttribute("RichTextMode", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007020u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Rich Text Mode Value: ({0}).", empty);
				if (empty.Equals("Compatible", StringComparison.Ordinal))
				{
					val6.RichTextMode = (SPRichTextMode)0;
				}
				else
				{
					val6.RichTextMode = (SPRichTextMode)1;
				}
			}
			empty = fieldNode.GetAttribute("AppendOnly", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007021u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Append Only Value: ({0}).", empty);
				if (empty.Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					val6.AppendOnly = true;
				}
				else
				{
					val6.AppendOnly = false;
				}
			}
			break;
		}
		case 0:
		{
			ULS.SendTraceTag(1832007022u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a Text Type");
			SPFieldText val8 = (SPFieldText)fieldChange;
			empty = fieldNode.GetAttribute("MaxLength", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007023u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Max Length Value: ({0}).", empty);
				num2 = int.Parse(empty, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat);
				val8.MaxLength = num2;
			}
			break;
		}
		case 2:
		{
			ULS.SendTraceTag(1832007024u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a DateTime Type");
			SPFieldDateTime val7 = (SPFieldDateTime)fieldChange;
			empty = fieldNode.GetAttribute("Format", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007025u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Date Format Value: ({0}).", empty);
				if (empty.Equals("DateOnly", StringComparison.Ordinal))
				{
					val7.DisplayFormat = (SPDateTimeFieldFormatType)0;
				}
				else
				{
					val7.DisplayFormat = (SPDateTimeFieldFormatType)1;
				}
			}
			break;
		}
		case 5:
		{
			ULS.SendTraceTag(1832007026u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a Lookup Type");
			SPFieldLookup val4 = (SPFieldLookup)fieldChange;
			val4.AllowMultipleValues = fIsMulti;
			empty = fieldNode.GetAttribute("ShowField", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				val4.LookupField = empty;
			}
			break;
		}
		case 18:
		{
			ULS.SendTraceTag(1832007027u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a User Type");
			SPFieldUser val3 = (SPFieldUser)fieldChange;
			((SPFieldLookup)val3).AllowMultipleValues = fIsMulti;
			break;
		}
		case 4:
		case 13:
		{
			ULS.SendTraceTag(1832007028u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a Choice Type");
			SPFieldMultiChoice val5 = (SPFieldMultiChoice)fieldChange;
			val5.Choices.Clear();
			xPathNodeIterator = fieldNode.Select("./*[local-name()='CHOICES']/*[local-name()='CHOICE']");
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				val5.Choices.Add(item.Value.Trim());
			}
			empty = fieldNode.GetAttribute("FillInChoice", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007029u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's Fill In Value: ({0}).", empty);
				if (empty.Equals("false", StringComparison.OrdinalIgnoreCase))
				{
					val5.FillInChoice = false;
				}
				else
				{
					val5.FillInChoice = true;
				}
			}
			break;
		}
		case 9:
		{
			ULS.SendTraceTag(1832007030u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Handling a URL Type");
			SPFieldUrl val = (SPFieldUrl)fieldChange;
			empty = fieldNode.GetAttribute("Format", string.Empty);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(1832007031u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field's URL Format Value: ({0}).", empty);
				if (empty.Equals("Image", StringComparison.Ordinal))
				{
					val.DisplayFormat = (SPUrlFieldFormatType)1;
				}
				else
				{
					val.DisplayFormat = (SPUrlFieldFormatType)0;
				}
			}
			break;
		}
		case 3:
		case 6:
		case 10:
		case 11:
		case 12:
		case 14:
		case 15:
		case 16:
		case 17:
			break;
		}
	}
}
