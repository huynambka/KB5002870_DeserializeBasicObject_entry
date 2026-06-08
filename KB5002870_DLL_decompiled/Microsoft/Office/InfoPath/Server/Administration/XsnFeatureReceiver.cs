using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Administration;

public class XsnFeatureReceiver : SPFeatureReceiver
{
	private class FieldTypeInfo
	{
		private SPFieldType _fieldType;

		private bool _isDemotable;

		private string _fieldTypeName;

		internal SPFieldType FieldType => _fieldType;

		internal string FieldTypeName => _fieldTypeName;

		internal bool IsDemotable => _isDemotable;

		internal FieldTypeInfo(SPFieldType fieldType, bool isDemotable)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			_fieldType = fieldType;
			_isDemotable = isDemotable;
			_fieldTypeName = Enum.GetName(typeof(SPFieldType), _fieldType);
		}
	}

	private static SPContentTypeId FormContentTypeId = new SPContentTypeId("0x010101");

	private static Guid XdProgIdFieldId = new Guid("CD1ECB9F-DD4E-4f29-AB9E-E9FF40048D64");

	private static Guid TemplateUrlFieldId = new Guid("4B1BF6C6-4F39-45ac-ACD5-16FE7A214E5E");

	private static Guid ShowCombineViewFieldId = new Guid("086F2B30-460C-4251-B75A-DA88A5B205C1");

	private static Dictionary<string, FieldTypeInfo> _fieldTypeMappings = CreateXSDTypeToFieldMap();

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		using (new GlobalStorageSingleContext())
		{
			CultureUtils.BypassCultureVerificationForRequest();
			if (properties == null || (SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null || properties.Feature == null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			ULS.SendTraceTag(1832007796u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "XsnFeatureReceiver.FeatureActivated - started. Feature{0} on site {1}", properties.Definition.Name, ((SPSite)properties.Feature.Parent).Url);
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
			}
			FormsService formsService = FormsService.TryGetLocal();
			FormTemplateCollection formTemplateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
			IEnumerable<FormTemplate> enumerable = formTemplateCollection.FormsByFeature(properties.Definition.Id);
			SPSite currentSite = (SPSite)properties.Feature.Parent;
			SPSite siteToClose = null;
			try
			{
				RefreshSiteObject(ref currentSite, ref siteToClose);
				SPList val;
				try
				{
					val = FormsService.GetWellKnownList(currentSite, FormsService.KnownListName.FormTemplateLibrary);
				}
				catch (ArgumentException)
				{
					val = null;
				}
				if (val == null)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(1832007797u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "XsnFeatureReceiver - FeatureActivated: FTL is not found. Failing for site: {0}", currentSite.Url);
					}
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorSupportFilesConfiguration, "FormServerTemplates");
				}
				foreach (FormTemplate formTemplate in enumerable)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSTOTALACTIVATIONS);
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1832007798u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XSN FeatureActivated ({0}): activating formTemplate formId={1} ({2})", properties.Definition.Name, formTemplate.FormId, formTemplate.OriginalFileName);
					}
					SPListItem item = TryFindItemByFileName(val, formTemplate.OriginalFileName);
					if (item == null)
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
						{
							ULS.SendTraceTag(1832007799u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureActivated ({0}): Can't find item for formId:{1}", properties.Definition.Name, formTemplate.FormId.ToString());
						}
						continue;
					}
					SPContentTypeId? contentTypeId = null;
					if (formTemplate.CreateFormCTT)
					{
						SPFile file = item.File;
						if (file != null)
						{
							contentTypeId = CreateOrUpdateContentTypes(currentSite, file.ServerRelativeUrl, formTemplate);
						}
						else
						{
							ULS.SendTraceTag(1832007800u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "XSN FeatureActivated - SKIP Creating Form ContentTypeTemplate for formID:{0} because there is no file.", formTemplate.FormId.ToString());
						}
					}
					RefreshSiteObject(ref currentSite, ref siteToClose);
					val = FormsService.GetWellKnownList(currentSite, FormsService.KnownListName.FormTemplateLibrary);
					item = TryFindItemByFileName(val, formTemplate.OriginalFileName);
					bool requiredCheckout = val.ForceCheckout;
					if (requiredCheckout)
					{
						item.File.CheckOut();
					}
					ULS.SendWatsonOnExceptionTag(1832007801u, ULSCat.msoulscat_formservices_deployment, "Unhandled exception while updating list item during Form Service activation", fRethrowException: true, delegate
					{
						UpdateItemProperties(item, formTemplate, contentTypeId);
					}, delegate(Exception e)
					{
						ULS.ShipAssertTag(1832007802u, ULSCat.msoulscat_formservices_deployment, false, "Updating list item ({0}) on the site ({1}) during activation of Forms Service solution failed with exception:{2}.", formTemplate.OriginalFileName, currentSite.Url, e.Message);
					}, delegate
					{
						if (requiredCheckout)
						{
							item.File.CheckIn(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AutomaticCheckInCommentForXsn));
						}
					});
				}
				ULS.SendTraceTag(1832007984u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "XsnFeatureReceiver.FeatureActivated - finished. Feature{0} on site {1}", properties.Definition.Name, ((SPSite)properties.Feature.Parent).Url);
			}
			finally
			{
				if (siteToClose != null)
				{
					siteToClose.Dispose();
				}
			}
		}
	}

	private static SPContentTypeId? CreateOrUpdateContentTypes(SPSite currentSite, string serverRelativeUrl, FormTemplate formTemplate)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		List<SPContentTypeId> list = new List<SPContentTypeId>();
		foreach (SPContentType item in (SPBaseCollection)currentSite.RootWeb.ContentTypes)
		{
			SPContentType val = item;
			if (IsMatchingContentType(val, serverRelativeUrl))
			{
				list.Add(val.Id);
			}
		}
		if (list.Count == 0)
		{
			return CreateFormContentTypeTemplate(currentSite, serverRelativeUrl, formTemplate);
		}
		ULS.SendTraceTag(1832007985u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XsnFeatureReceiver:Activate - Found {0} content types for {1}. Updating.", list.Count, serverRelativeUrl);
		foreach (SPContentTypeId item2 in list)
		{
			SPContentType contentType = currentSite.RootWeb.ContentTypes[item2];
			UpdateContentType(contentType, serverRelativeUrl, formTemplate);
		}
		return null;
	}

	private static void UpdateContentType(SPContentType contentType, string serverRelativeUrl, FormTemplate formTemplate)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		ULS.SendTraceTag(1832007986u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XsnFeatureReceiver:Activate - Starting update of content type {0}.", contentType.Name);
		contentType.DocumentTemplate = serverRelativeUrl;
		contentType.NewDocumentControl = FormTemplate.MinimalActiveXToOpen;
		contentType.RequireClientRenderingOnNew = false;
		List<Guid> list = new List<Guid>();
		foreach (SPFieldLink item in (SPBaseCollection)contentType.FieldLinks)
		{
			SPFieldLink val = item;
			if (IsIpfsFieldLink(contentType, val))
			{
				list.Add(val.Id);
			}
		}
		foreach (ListProps listProperty in formTemplate.GetLatestVersion().ListProperties)
		{
			ArrayList fieldsCreated = new ArrayList();
			SPField fieldRef = EnsureField(contentType, fieldsCreated, listProperty);
			SPFieldLink val2 = EnsureFieldLink(contentType, listProperty, fieldRef);
			if (list.Contains(val2.Id))
			{
				list.Remove(val2.Id);
			}
		}
		foreach (Guid item2 in list)
		{
			SPFieldLink val3 = contentType.FieldLinks[item2];
			if (!val3.Hidden)
			{
				contentType.FieldLinks.Delete(item2);
			}
		}
		EnsureShowCombineViewField(formTemplate, contentType);
		contentType.Update(true, false);
		ULS.SendTraceTag(1832007987u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XsnFeatureReceiver:Activate - Completed update of content type {0}.", contentType.Name);
	}

	private static bool IsIpfsFieldLink(SPContentType contentType, SPFieldLink link)
	{
		SPField val = contentType.ParentWeb.Fields[link.Id];
		if (!string.IsNullOrEmpty(val.XPath) && !string.IsNullOrEmpty(link.XPath))
		{
			return true;
		}
		return false;
	}

	private static bool IsMatchingContentType(SPContentType currentContentType, string serverRelativeUrl)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (currentContentType.Parent.Id != FormContentTypeId)
		{
			return false;
		}
		if (string.IsNullOrEmpty(currentContentType.DocumentTemplateUrl))
		{
			return false;
		}
		if (!string.Equals(currentContentType.DocumentTemplateUrl, serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				SPSite val = new SPSite(currentContentType.DocumentTemplateUrl);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						SPFile file = val2.GetFile(currentContentType.DocumentTemplateUrl);
						if (!string.Equals(file.ServerRelativeUrl, serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception exception)
			{
				if (UserMessages.IsFatalException(exception))
				{
					throw;
				}
				return false;
			}
		}
		return true;
	}

	private static void RefreshSiteObject(ref SPSite currentSite, ref SPSite siteToClose)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPSite val = siteToClose;
		try
		{
			siteToClose = currentSite;
			currentSite = new SPSite(currentSite.Url);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void UpdateItemProperties(SPListItem item, FormTemplate formTemplate, SPContentTypeId? contentTypeId)
	{
		ULS.SendTraceTag(1832007988u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "XsnFeatureReceiver.UpdateItemProperties item={0}, FormId={1}, contentTypeId={2}", item.Url, formTemplate.FormId, contentTypeId.HasValue ? contentTypeId.ToString() : "<no value>");
		SPContentType val = UserListFeatureReceiver.EnsureFormContentType(item.ParentList.ParentWeb.Site, item.ParentList, automaticallyInstantiate: false);
		if (val != null)
		{
			((SPItem)item)["ContentType"] = val.Name;
		}
		else
		{
			ULS.SendTraceTag(1832007989u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureActivated: Can't find content type siteUrl={0}", item.ParentList.ParentWeb.Site.Url);
		}
		FormTemplateFields.FieldCreationInfo[] array = FormTemplateFields.UserListFields();
		foreach (FormTemplateFields.FieldCreationInfo fieldCreationInfo in array)
		{
			try
			{
				((SPItem)item)[fieldCreationInfo.Name] = TruncateValueForTextField(fieldCreationInfo.GetProperty(formTemplate));
			}
			catch (ArgumentException)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1832007990u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FeatureActivated - Ignore: Can't set field {0}", fieldCreationInfo.Name);
				}
			}
		}
		try
		{
			if (formTemplate.CreateFormCTT && contentTypeId.HasValue)
			{
				((SPItem)item)["CustomContentTypeId"] = contentTypeId.ToString();
			}
			else
			{
				((SPItem)item)["CustomContentTypeId"] = string.Empty;
			}
		}
		catch (ArgumentException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1832007991u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FeatureActivated - Ignore: Can't set field {0}", "CustomContentTypeId");
			}
		}
		((SPItem)item).Update();
	}

	private static object TruncateValueForTextField(string textFieldValue)
	{
		if (string.IsNullOrEmpty(textFieldValue) || textFieldValue.Length < 255)
		{
			return textFieldValue;
		}
		ULS.SendTraceTag(1832007992u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "item property value truncated: {0}", textFieldValue);
		StringBuilder stringBuilder = new StringBuilder();
		TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(textFieldValue);
		while (textElementEnumerator.MoveNext() && stringBuilder.Length + textElementEnumerator.GetTextElement().Length < 252)
		{
			stringBuilder.Append(textElementEnumerator.GetTextElement());
		}
		stringBuilder.Append("...");
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		if (properties == null || (SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null || properties.Feature == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832007993u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureDeactivating {0}", properties.Definition.Name);
		}
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplateCollection formTemplateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
		IEnumerable<FormTemplate> enumerable = formTemplateCollection.FormsByFeature(properties.Definition.Id);
		SPSite currentSite = (SPSite)properties.Feature.Parent;
		SPList val;
		try
		{
			val = FormsService.GetWellKnownList(currentSite, FormsService.KnownListName.FormTemplateLibrary);
		}
		catch (ArgumentException)
		{
			val = null;
		}
		if (val == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(1832008033u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureDeactivating: FTL is not found. Operation is no-op.");
			}
			return;
		}
		foreach (FormTemplate currentTemplate in enumerable)
		{
			SPListItem item = TryFindItemByFileName(val, currentTemplate.OriginalFileName);
			if (item == null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(1832008034u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureDeactivating: Can't find item for {0}", currentTemplate.OriginalFileName);
				}
				continue;
			}
			ULS.SendWatsonOnExceptionTag(1832008035u, ULSCat.msoulscat_formservices_runtime, "LoadDocumentAndPlayEventLog failed with unhandled exception", fRethrowException: true, delegate
			{
				if (currentTemplate.CreateFormCTT)
				{
					DeleteFormContentTypeTemplateAndFields(currentSite, item);
				}
				((SPItem)item).Delete();
			}, delegate
			{
				ULS.ShipAssertTag(1832008036u, ULSCat.msoulscat_formservices_deployment, false, "Failed to remove item {0} on XSN deactivation", currentTemplate.OriginalFileName);
			}, null);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if ((SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		SPFeatureDefinition featureDefinition = properties.Definition;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832008037u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureInstalling {0}", featureDefinition.Name);
		}
		string rootDirectory = featureDefinition.RootDirectory;
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose);
		FileInfo[] files = new DirectoryInfo(rootDirectory).GetFiles("*.xsn");
		foreach (FileInfo fileInfo in files)
		{
			if (flag)
			{
				ULS.SendTraceTag(1832008038u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Registriyng XSN: {0}", fileInfo.FullName);
			}
			ULS.SendWatsonOnExceptionTag(1832008039u, ULSCat.msoulscat_formservices_deployment, "FeatureInstalled failed with unhandled exception", fRethrowException: true, delegate
			{
				FormTemplateCollection.RegisterFormTemplate(fileInfo.FullName, featureDefinition, createFormContentTypeTemplate: true);
			}, null, null);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if ((SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose);
		SPFeatureDefinition featureDefinition = properties.Definition;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832008040u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FeatureUninstalling {0}", featureDefinition.Name);
		}
		string rootDirectory = featureDefinition.RootDirectory;
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplateCollection templateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
		FileInfo[] files = new DirectoryInfo(rootDirectory).GetFiles("*.xsn");
		foreach (FileInfo fileInfo in files)
		{
			if (flag)
			{
				ULS.SendTraceTag(1832008041u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Unregistriyng XSN: {0}", fileInfo.FullName);
			}
			ULS.SendWatsonOnExceptionTag(1832008042u, ULSCat.msoulscat_formservices_deployment, "Unhandled exception unregistering form template", fRethrowException: true, delegate
			{
				templateCollection.UnregisterFormTemplate(fileInfo.FullName, featureDefinition);
			}, null, null);
		}
	}

	internal static void UpgradeFormTemplate(SPSite site, FormTemplate formTemplate)
	{
		Uri absoluteUrl = formTemplate.GetAbsoluteUrl(site);
		SPFile file = site.RootWeb.GetFile(absoluteUrl.AbsoluteUri);
		ULS.SendTraceTag(1832008044u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Upgrading form template {0} on site collection \"{1}\". Xsn location:{2}", ((SPPersistedObject)formTemplate).Name, site.Url, absoluteUrl.AbsoluteUri);
		CreateOrUpdateContentTypes(site, file.ServerRelativeUrl, formTemplate);
		file.Properties["_ipfs"] = formTemplate.GetLatestVersion().Version;
		file.Update();
	}

	private static SPContentTypeId CreateFormContentTypeTemplate(SPSite site, string templateUrl, FormTemplate formTemplate)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832008047u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Creating Form ContentTypeTemplate for formID:{0} ({1}) on site: {2}", formTemplate.FormId, formTemplate.OriginalFileName, site.Url);
		}
		SPWeb rootWeb = site.RootWeb;
		string uniqueDisplayName = GetUniqueDisplayName(formTemplate, rootWeb);
		SPContentType val = rootWeb.AvailableContentTypes[FormContentTypeId];
		SPContentType newCt = new SPContentType(val, rootWeb.ContentTypes, uniqueDisplayName);
		newCt.DocumentTemplate = templateUrl;
		newCt.NewDocumentControl = FormTemplate.MinimalActiveXToOpen;
		newCt.RequireClientRenderingOnNew = false;
		string property = formTemplate.GetProperty("Description");
		if (string.IsNullOrEmpty(property))
		{
			newCt.Description = string.Empty;
		}
		else
		{
			newCt.Description = property;
		}
		newCt.Group = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XsnContentTypeGroupName);
		ArrayList fieldsCreated = CreateFieldsForFormTemplate(site, formTemplate, newCt);
		ULS.SendWatsonOnExceptionTag(1832008049u, ULSCat.msoulscat_formservices_deployment, "ContentType could not be Added to the rootweb", fRethrowException: true, delegate
		{
			rootWeb.ContentTypes.Add(newCt);
		}, delegate(Exception e)
		{
			_ = e.GetType() == typeof(SPException);
			ULS.SendTraceTag(1832008051u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "ContentType could not be Added: DisplayName: {0}\nException Message: {1}", newCt.Name, e.Message);
			DeleteCreatedFields(rootWeb, fieldsCreated);
		}, null);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832008052u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Finished Creating Form ContentTypeTemplate ({0}) for formID:{1}", newCt.Name, formTemplate.FormId.ToString());
		}
		return newCt.Id;
	}

	private static string GetUniqueDisplayName(FormTemplate formTemplate, SPWeb rootWeb)
	{
		string text = GetContentTypeTemplateName(formTemplate);
		int num = 0;
		string text2 = text;
		while (true)
		{
			SPContentType val = null;
			try
			{
				val = rootWeb.ContentTypes[text];
			}
			catch (ArgumentException)
			{
			}
			if (val == null)
			{
				break;
			}
			num++;
			text = text2 + num.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	private static void DeleteCreatedFields(SPWeb rootWeb, ArrayList fieldsCreated)
	{
		for (int i = 0; i < fieldsCreated.Count; i++)
		{
			object obj = fieldsCreated[i];
			SPField val = (SPField)((obj is SPField) ? obj : null);
			try
			{
				rootWeb.Fields.Delete(val.InternalName);
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1832008053u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Field could not be deleted: Title:{0} InternalName:{1}\nException Message: {2}", val.Title, val.InternalName, ex.Message);
			}
		}
	}

	private static void DeleteFormContentTypeTemplateAndFields(SPSite site, SPListItem item)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832008054u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Deleting Form's ContentTypeTemplate and its custom fields for item {0}", item.Url);
		}
		SPWeb rootWeb = site.RootWeb;
		SPContentType existingContentTypeTemplate = GetExistingContentTypeTemplate(site, item);
		if (existingContentTypeTemplate != null)
		{
			TryAndDeleteContentType(rootWeb, existingContentTypeTemplate);
		}
		else
		{
			ULS.SendTraceTag(1832008055u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XsnFeatureReceiver:Uninstall - Content type not present.");
		}
	}

	private static void TryAndDeleteContentType(SPWeb rootWeb, SPContentType preexistingCt)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			rootWeb.ContentTypes.Delete(preexistingCt.Id);
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1832008056u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "ContentType could not be deleted: DisplayName: {0} ID:{1}\nException Message: {2}", preexistingCt.Name, ((object)preexistingCt.Id/*cast due to .constrained prefix*/).ToString(), ex.Message);
		}
		string strB = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XsnContentTypeGroupName);
		for (int i = 0; i < ((SPBaseCollection)preexistingCt.FieldLinks).Count; i++)
		{
			Guid id = preexistingCt.FieldLinks[i].Id;
			SPField val = rootWeb.Fields[id];
			if (string.Compare(val.Group, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				TryAndDeleteField(rootWeb, val);
			}
		}
	}

	private static void TryAndDeleteField(SPWeb rootWeb, SPField fld)
	{
		try
		{
			rootWeb.Fields.Delete(fld.InternalName);
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1832008057u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Field could not be deleted: Title:{0} InternalName:{1}\nException Message: {2}", fld.Title, fld.InternalName, ex.Message);
		}
	}

	private static ArrayList CreateFieldsForFormTemplate(SPSite site, FormTemplate formTemplate, SPContentType formCt)
	{
		SPWeb rootWeb = site.RootWeb;
		List<ListProps> listProps = formTemplate.GetLatestVersion().ListProperties;
		ArrayList fieldsCreated = new ArrayList();
		ULS.SendWatsonOnExceptionTag(1832008058u, ULSCat.msoulscat_formservices_runtime, "LoadDocumentAndPlayEventLog failed with unhandled exception", fRethrowException: true, delegate
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			for (int i = 0; i < listProps.Count; i++)
			{
				ListProps fieldProperties = listProps[i];
				if ((int)MapXSDTypeToFieldType(fieldProperties).FieldType != 24)
				{
					SPField fieldRef = EnsureField(formCt, fieldsCreated, fieldProperties);
					EnsureFieldLink(formCt, fieldProperties, fieldRef);
				}
			}
			EnsureStandartFields(formTemplate, formCt);
		}, delegate(Exception e)
		{
			if (!UserMessages.IsFatalException(e))
			{
				DeleteCreatedFields(rootWeb, fieldsCreated);
			}
		}, null);
		return fieldsCreated;
	}

	private static SPFieldLink EnsureFieldLink(SPContentType formCt, ListProps fieldProperties, SPField fieldRef)
	{
		//IL_003e: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		SPFieldLink val = formCt.FieldLinks[fieldRef.Id];
		bool flag = val != null;
		if (!flag)
		{
			val = new SPFieldLink(fieldRef);
		}
		UpdateFieldLink(fieldProperties, fieldRef, val);
		if (!flag)
		{
			try
			{
				formCt.FieldLinks.Add(val);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1832018224u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "XsnFeatureActivation = EnsureFiledLink for CT={0} filed.DisplayName={1} failed with SPException:{2}", formCt.Name, fieldRef.Title, ((object)ex2).ToString());
			}
		}
		return val;
	}

	private static SPField EnsureField(SPContentType formCt, ArrayList fieldsCreated, ListProps fieldProperties)
	{
		SPField val = null;
		SPFieldCollection fields = formCt.ParentWeb.Fields;
		if (!string.IsNullOrEmpty(fieldProperties.ColumnTemplate))
		{
			Guid guid = new Guid(fieldProperties.ColumnTemplate);
			try
			{
				val = fields[guid];
			}
			catch (ArgumentException)
			{
			}
		}
		else
		{
			try
			{
				val = fields[fieldProperties.PropName];
			}
			catch (ArgumentException)
			{
			}
		}
		if (val == null)
		{
			val = CreateField(fields, fieldsCreated, fieldProperties);
		}
		return val;
	}

	private static void EnsureStandartFields(FormTemplate formTemplate, SPContentType formCt)
	{
		SPFieldLink val = formCt.FieldLinks[XdProgIdFieldId];
		val.Hidden = true;
		val.PITarget = "mso-application";
		val.PIAttribute = "progid";
		val.PrimaryPITarget = "mso-application";
		val.PrimaryPIAttribute = "versionProgid";
		SPFieldLink val2 = formCt.FieldLinks[TemplateUrlFieldId];
		val2.Hidden = true;
		val2.PITarget = "mso-infoPathSolution";
		val2.PIAttribute = "href";
		EnsureShowCombineViewField(formTemplate, formCt);
	}

	private static void EnsureShowCombineViewField(FormTemplate formTemplate, SPContentType formCt)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		SPFieldCollection fields = formCt.ParentWeb.Fields;
		if (formTemplate.GetLatestVersion().IsMergable)
		{
			if (formCt.FieldLinks[ShowCombineViewFieldId] == null)
			{
				SPField val = fields[ShowCombineViewFieldId];
				SPFieldLink val2 = new SPFieldLink(val);
				formCt.FieldLinks.Add(val2);
			}
		}
		else if (formCt.FieldLinks[ShowCombineViewFieldId] != null)
		{
			formCt.FieldLinks.Delete(ShowCombineViewFieldId);
		}
	}

	private static SPField CreateField(SPFieldCollection fieldsColl, ArrayList fieldsCreated, ListProps fieldProperties)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		FieldTypeInfo fieldTypeInfo = MapXSDTypeToFieldType(fieldProperties);
		string text = fieldsColl.AddFieldAsXml(GetFieldXml(fieldProperties));
		SPField fieldByInternalName = fieldsColl.GetFieldByInternalName(text);
		fieldsCreated.Add(fieldByInternalName);
		fieldByInternalName.ReadOnlyField = fieldProperties.IsReadOnly || !fieldTypeInfo.IsDemotable;
		fieldByInternalName.Group = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XsnContentTypeGroupName);
		fieldByInternalName.XPath = fieldProperties.Node;
		if ((int)fieldTypeInfo.FieldType == 2)
		{
			SPFieldText val = (SPFieldText)(object)((fieldByInternalName is SPFieldText) ? fieldByInternalName : null);
			val.MaxLength = 255;
		}
		if ((int)fieldTypeInfo.FieldType == 4)
		{
			SPFieldDateTime val2 = (SPFieldDateTime)(object)((fieldByInternalName is SPFieldDateTime) ? fieldByInternalName : null);
			if (string.Compare(fieldProperties.Type, "xsd:date", StringComparison.OrdinalIgnoreCase) == 0)
			{
				val2.DisplayFormat = (SPDateTimeFieldFormatType)0;
			}
			else
			{
				val2.DisplayFormat = (SPDateTimeFieldFormatType)1;
			}
		}
		if (!string.IsNullOrEmpty(fieldProperties.Aggregation))
		{
			fieldByInternalName.AggregationFunction = fieldProperties.Aggregation;
		}
		fieldByInternalName.Update();
		return fieldByInternalName;
	}

	private static void UpdateFieldLink(ListProps fieldProperties, SPField fieldRef, SPFieldLink fieldLink)
	{
		fieldLink.DisplayName = fieldRef.Title;
		fieldLink.Hidden = false;
		fieldLink.Required = false;
		fieldLink.ReadOnly = fieldProperties.IsReadOnly;
		fieldLink.XPath = fieldProperties.Node;
		if (!string.IsNullOrEmpty(fieldProperties.Aggregation))
		{
			fieldLink.AggregationFunction = fieldProperties.Aggregation;
		}
	}

	private static string GetFieldXml(ListProps fieldProperties)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string text = (string.IsNullOrEmpty(fieldProperties.ColumnTemplate) ? Guid.NewGuid().ToString() : fieldProperties.ColumnTemplate);
		string value = "_" + text.Replace('-', '_');
		string fieldTypeName = MapXSDTypeToFieldType(fieldProperties).FieldTypeName;
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("ID", text);
		xmlElement.SetAttribute("Type", fieldTypeName);
		xmlElement.SetAttribute("Name", value);
		xmlElement.SetAttribute("DisplayName", fieldProperties.PropName);
		xmlElement.SetAttribute("Required", "FALSE");
		return xmlElement.OuterXml;
	}

	private static Dictionary<string, FieldTypeInfo> CreateXSDTypeToFieldMap()
	{
		Dictionary<string, FieldTypeInfo> dictionary = new Dictionary<string, FieldTypeInfo>(StringComparer.Ordinal);
		dictionary.Add("RichText", new FieldTypeInfo((SPFieldType)3, isDemotable: false));
		dictionary.Add("xsd:string".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: true));
		dictionary.Add("xsd:boolean".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)8, isDemotable: true));
		dictionary.Add("xsd:decimal".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)9, isDemotable: true));
		dictionary.Add("xsd:float".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)9, isDemotable: true));
		dictionary.Add("xsd:double".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)9, isDemotable: true));
		dictionary.Add("xsd:duration".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:dateTime".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)4, isDemotable: true));
		dictionary.Add("xsd:time".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)4, isDemotable: false));
		dictionary.Add("xsd:date".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)4, isDemotable: false));
		dictionary.Add("xsd:gYearMonth".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:gYear".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:gMonthDay".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:gDay".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:gMonth".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:hexBinary".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:base64Binary".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)24, isDemotable: false));
		dictionary.Add("xsd:anyURI".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)11, isDemotable: true));
		dictionary.Add("xsd:QName".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:NOTATION".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:normalizedString".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:token".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:language".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:NMTOKEN".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:NMTOKENS".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:Name".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:NCName".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:ID".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:IDREF".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:IDREFS".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)3, isDemotable: false));
		dictionary.Add("xsd:ENTITY".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)2, isDemotable: false));
		dictionary.Add("xsd:ENTITIES".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)3, isDemotable: false));
		dictionary.Add("xsd:integer".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: true));
		dictionary.Add("xsd:nonPositiveInteger".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:negativeInteger".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:long".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: true));
		dictionary.Add("xsd:int".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: true));
		dictionary.Add("xsd:short".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:byte".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:nonNegativeInteger".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:unsignedLong".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:unsignedInt".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:unsignedShort".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:unsignedByte".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		dictionary.Add("xsd:positiveInteger".ToUpperInvariant(), new FieldTypeInfo((SPFieldType)1, isDemotable: false));
		return dictionary;
	}

	private static FieldTypeInfo MapXSDTypeToFieldType(ListProps fieldProperties)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if (!_fieldTypeMappings.TryGetValue(fieldProperties.Type.ToUpperInvariant(), out var value))
		{
			value = new FieldTypeInfo((SPFieldType)2, isDemotable: false);
		}
		if ((int)value.FieldType == 2 && fieldProperties.Aggregation.Equals("plaintext", StringComparison.OrdinalIgnoreCase))
		{
			value = _fieldTypeMappings["RichText"];
		}
		return value;
	}

	private static SPContentType GetExistingContentTypeTemplate(SPSite site, SPListItem item)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SPContentType result = null;
		SPWeb rootWeb = site.RootWeb;
		string text;
		try
		{
			text = ((SPItem)item)["CustomContentTypeId"] as string;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1832018227u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "XsnFeatureReceiver.GetExistingContentTypeTemplate - failed to get value of field {0} for {1}", "CustomContentTypeId", item.Url);
			text = string.Empty;
		}
		ULS.SendTraceTag(1832018228u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "XsnFeatureReceiver.GetExistingContentTypeTemplate - contentType Id={0} for {1}", string.IsNullOrEmpty(text) ? "EMPTY" : text, item.Url);
		if (!string.IsNullOrEmpty(text))
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(text);
			result = rootWeb.AvailableContentTypes[val];
		}
		return result;
	}

	private static string GetContentTypeTemplateName(FormTemplate formTemplate)
	{
		string property = formTemplate.GetProperty("Caption");
		string oldContentTypeName;
		if (string.IsNullOrEmpty(property))
		{
			string text = formTemplate.OriginalFileName;
			if (text.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(0, text.Length - ".xsn".Length);
			}
			oldContentTypeName = text;
		}
		else
		{
			oldContentTypeName = property;
		}
		return ValidateContentTypeName(oldContentTypeName);
	}

	private static string ValidateContentTypeName(string oldContentTypeName)
	{
		string text = oldContentTypeName;
		char[] array = new char[18]
		{
			'(', ')', '~', '#', '%', '&', '*', '{', '}', '|',
			'\\', ':', '"', '<', '>', '?', '/', '\t'
		};
		if (text.IndexOfAny(array) > -1 || text[text.Length - 1] == '.' || text.IndexOf("..", StringComparison.Ordinal) != -1)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (text.IndexOf(array[i]) > -1)
				{
					text = text.Replace(array[i], '_');
				}
			}
			if (text[text.Length - 1] == '.')
			{
				text = text.Substring(0, text.Length - 1) + "_";
			}
			if (text.IndexOf("..", StringComparison.Ordinal) != -1)
			{
				text = text.Replace("..", "_");
			}
		}
		if (text.Length > 128)
		{
			text = text.Substring(0, 127);
		}
		return text;
	}

	private static SPListItem TryFindItemByFileName(SPList list, string fileName)
	{
		string text = SPUrlUtility.CombineUrl(list.RootFolder.Url, fileName);
		SPFile file = list.RootFolder.ParentWeb.GetFile(text);
		if (file.Exists)
		{
			return file.Item;
		}
		return null;
	}
}
