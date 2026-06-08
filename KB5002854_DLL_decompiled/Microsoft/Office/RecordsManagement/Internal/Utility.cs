using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class Utility : Microsoft.Office.DocumentManagement.CommonUtility
{
	[Flags]
	internal enum FieldFlags
	{
		Required = 1,
		ReadOnly = 2,
		Sealed = 4,
		Hidden = 8,
		ClientHidden = 0x10,
		DefaultView = 0x20,
		ShowInProps = 0x40
	}

	internal sealed class UniqueListManager
	{
		internal static SPList EnsureSetupList(string strSaveName, SPWeb web, string strListTitle, string strListDescription, EcmCommonUrls.Id urlId, SPListTemplateType listTemplateType, bool fOnQuickLaunch, bool fHidden)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			SPList val = GetList(strSaveName, web, fThrowIfNotFound: false);
			if (val == null)
			{
				val = Utility.EnsureSetupList(web, strListTitle, strListDescription, urlId, listTemplateType, fOnQuickLaunch, fHidden);
				SaveList(strSaveName, web, val);
				Hold.AllowListDeletion(val, fAllow: false);
			}
			return val;
		}

		internal static void SaveList(string strSaveName, SPWeb webSaveLocation, SPList list)
		{
			SPPropertyBag properties = webSaveLocation.Properties;
			((StringDictionary)(object)properties)[strSaveName] = list.ID.ToString();
			properties.Update();
		}

		internal static SPList GetList(string strSaveName, SPWeb webSaveLocation, bool fThrowIfNotFound)
		{
			return GetList(strSaveName, webSaveLocation, fThrowIfNotFound, PolicyResourceManager.Ids.IDS_Null);
		}

		internal static SPList GetList(string strSaveName, SPWeb webSaveLocation, PolicyResourceManager.Ids messageOnError)
		{
			return GetList(strSaveName, webSaveLocation, fThrowIfNotFound: true, messageOnError);
		}

		internal static SPList GetList(string strSaveName, SPWeb webSaveLocation, bool fThrowIfNotFound, PolicyResourceManager.Ids messageOnError)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			SPList val = null;
			Exception ex = null;
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				if (((StringDictionary)(object)webSaveLocation.Properties).ContainsKey(strSaveName))
				{
					val = webSaveLocation.Lists[new Guid(((StringDictionary)(object)webSaveLocation.Properties)[strSaveName])];
				}
			}
			catch (Exception ex2)
			{
				val = null;
				ex = ex2;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (val == null && fThrowIfNotFound)
			{
				UnauthorizedAccessException ex3 = ex as UnauthorizedAccessException;
				if (ex3 != null)
				{
					if (messageOnError != PolicyResourceManager.Ids.IDS_Null)
					{
						ex3 = new UnauthorizedAccessException(GetResourceString(messageOnError), ex3);
					}
					SPUtility.HandleAccessDenied((Exception)ex3);
				}
				if (messageOnError != PolicyResourceManager.Ids.IDS_Null)
				{
					throw new SPException(GetResourceString(messageOnError), ex);
				}
				throw new ArgumentException(strSaveName);
			}
			return val;
		}

		internal static void DeleteList(string strSaveName, SPWeb webSaveLocation, bool fThrowIfNotFound, PolicyResourceManager.Ids messageOnError)
		{
			SPList list = GetList(strSaveName, webSaveLocation, fThrowIfNotFound, messageOnError);
			if (list != null)
			{
				Hold.AllowListDeletion(list, fAllow: true);
				list.Delete();
				((StringDictionary)(object)webSaveLocation.Properties).Remove(strSaveName);
			}
		}
	}

	internal delegate bool IntervalProcessing();

	internal const int MaxLeafName = 128;

	internal const string LongComplianceJobIntervalKey = "dlc_LongComplianceJobInterval";

	internal const string LongRouterProcessingJobInvervalKey = "dlc_LongRouterProcessingJobInterval";

	internal const int LongComplianceJobInvervalDefault = 156;

	internal const int LongRouterProcessingJobInvervalDefault = 0;

	internal const string s_strDirtyPreservationList = "dlc_isDirtyPreservationList";

	internal const string FieldXmlTemplate = "<Field ID=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" \r\n                  Name=\"{1}\" \r\n                  StaticName=\"{1}\" \r\n                  Group=\"{2}\" \r\n                  DisplayName=\"{3}\" \r\n                  Type=\"{4}\" \r\n                  CanToggleHidden=\"{5}\" \r\n                  Sealed=\"{6}\" \r\n                  MaxLength=\"{7}\"\r\n                  Required=\"{8}\"\r\n                  Hidden=\"{9}\"\r\n             ></Field>";

	private const string SystemAccountSidKeyName = "SystemAccountSid";

	internal const char SubstituteChar = '_';

	internal const string IllegalCharsInGroupName = "/\\[]:|<>+=;,?*'\"@";

	public const string IsDialogQueryParameter = "IsDlg";

	public const string IsDialogQueryParameterTrue = "1";

	internal const string Discovery_FederationSettings_Keys = "Discovery_FederationSettings_Keys";

	internal const string Discovery_FederationSettings_Key_Prefix = "Discovery_FederationSettings_Prefix";

	private static ThreadSafeDictionary<string, object> s_objCache = new ThreadSafeDictionary<string, object>(50);

	private static readonly Guid ResourcePathKillSwitch = new Guid("1903D69A-73D0-4697-A399-B7CFA8CBD33A");

	internal static string AttributeTrueValue = bool.TrueString.ToLowerInvariant();

	internal static string AttributeFalseValue = bool.FalseString.ToLowerInvariant();

	public static readonly string PolicyAssemblyFullyQualifiedName = Assembly.GetExecutingAssembly().FullName;

	internal static string RouterMarkedRecord = "_dlc_router_declared_record";

	private static string[] s_aspNetSuffixes = new string[4] { ".aspx", ".svc", ".ashx", ".asmx" };

	private static bool[] legalUrlChars = new bool[160]
	{
		false, false, false, false, false, false, false, false, false, false,
		false, false, false, false, false, false, false, false, false, false,
		false, false, false, false, false, false, false, false, false, false,
		false, false, true, true, false, false, true, false, false, true,
		true, true, false, true, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, false, true,
		false, true, false, false, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, true, true,
		true, true, false, true, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, true, true,
		true, true, true, false, false, false, false, false, false, false,
		false, false, false, false, false, false, false, false, false, false,
		false, false, false, false, false, false, false, false, false, false,
		false, false, false, false, false, false, false, false, false, false
	};

	internal static bool IsPolicyIntervalNoOpEnabled
	{
		get
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			return globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IPPolicyIntervalNoOp, new KeyValuePair<string, string>[0])?.Enabled ?? false;
		}
	}

	private Utility()
	{
	}

	internal static bool IsDirtyPreservationList(SPSite site)
	{
		object obj = site.RootWeb.AllProperties["dlc_isDirtyPreservationList"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return true;
	}

	private static string GetResourceStringCore(CultureInfo culture, string resourceId, params object[] values)
	{
		string text = PolicyResourceManager.GetString(resourceId, culture);
		if (values != null && values.Length > 0)
		{
			text = string.Format(CultureInfo.InvariantCulture, text, values);
		}
		return text;
	}

	internal static string GetResourceString(string strResourceId, params object[] values)
	{
		return GetResourceStringCore(CultureInfo.CurrentUICulture, strResourceId, values);
	}

	internal static string GetResourceString(string strResourceId)
	{
		return GetResourceString(strResourceId, null);
	}

	private static string GetResourceStringCore(CultureInfo culture, PolicyResourceManager.Ids ids, params object[] values)
	{
		string text = PolicyResourceManager.GetString(ids, culture);
		if (values != null && values.Length > 0)
		{
			text = string.Format(CultureInfo.InvariantCulture, text, values);
		}
		return text;
	}

	internal static string GetResourceString(PolicyResourceManager.Ids ids, params object[] values)
	{
		return GetResourceStringCore(CultureInfo.CurrentUICulture, ids, values);
	}

	internal static string GetResourceString(PolicyResourceManager.Ids ids)
	{
		return GetResourceString(ids, null);
	}

	internal static string GetWebLangResourceString(SPWeb web, PolicyResourceManager.Ids ids, params object[] values)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return GetResourceStringCore(web.UICulture, ids, values);
	}

	internal static string GetWebLangResourceString(SPWeb web, PolicyResourceManager.Ids ids)
	{
		return GetWebLangResourceString(web, ids, null);
	}

	internal static string GetResxResourceString(string resourceId)
	{
		return SPUtility.GetLocalizedString(resourceId, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
	}

	internal static string GetResxResourceString(string resourceId, CultureInfo culture)
	{
		return SPUtility.GetLocalizedString(resourceId, (string)null, (uint)culture.LCID);
	}

	internal static string GetFormatedResxResourceString(SPWeb web, string resourceId, params object[] values)
	{
		return string.Format(web.UICulture, SPUtility.GetLocalizedString(resourceId, (string)null, (uint)CultureInfo.CurrentUICulture.LCID), values);
	}

	internal static string GetWebPageResxResourceString(string resourceFile, string resourceId)
	{
		return (string)HttpContext.GetGlobalResourceObject(resourceFile, resourceId, CultureInfo.CurrentUICulture);
	}

	internal static string GetSharePointResourceString(string resourceId, params object[] values)
	{
		if (string.IsNullOrEmpty(resourceId))
		{
			throw new ArgumentException("resourceId");
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, resourceId, values);
	}

	internal static string GetSharePointResourceString(string resourceId)
	{
		return GetSharePointResourceString(resourceId, null);
	}

	internal static void AddField(SPContentType ct, SPField fld)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (fld == null)
		{
			throw new ArgumentNullException("fld");
		}
		try
		{
			if (ct.FieldLinks[fld.Id] == null)
			{
				ct.FieldLinks.Add(new SPFieldLink(fld));
				ULS.SendTraceTag(959870569u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Field Ref {0} was added to content type {1}", fld.Title, ct.Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959870570u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Field Ref {0} was not added to content type {1} since it might already exist: {2}", fld.Title, ct.Name, ex.Message);
		}
	}

	internal static SPField AddFieldToWebAsXml(SPWeb web, Guid id, string internalName, string xmlDefinition)
	{
		ULS.SendTraceTag(930177593u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Adding Field to web as xml.  Field ID={0}, Field Name={1}", id.ToString("B"), internalName);
		SPFieldCollection fields = web.Fields;
		SPField result = null;
		if (web.AvailableFields.ContainsField(internalName) || fields.ContainsField(internalName))
		{
			result = web.AvailableFields.GetFieldByInternalName(internalName);
		}
		else
		{
			try
			{
				string text = fields.AddFieldAsXml(xmlDefinition);
				result = fields.GetFieldByInternalName(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959870571u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Could not create field ID={0}, Field Name={1}. Exception: {2}", id, internalName, ex.Message);
			}
		}
		return result;
	}

	internal static SPField AddFieldToWebAsXml(SPWeb web, Guid fieldId, string fieldInternalName, string fieldGroup, string fieldDisplayName, string type, bool canToggleHidden, bool isSealed, string maxLength, bool required, bool hidden)
	{
		string xmlDefinition = string.Format(CultureInfo.InvariantCulture, "<Field ID=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" \r\n                  Name=\"{1}\" \r\n                  StaticName=\"{1}\" \r\n                  Group=\"{2}\" \r\n                  DisplayName=\"{3}\" \r\n                  Type=\"{4}\" \r\n                  CanToggleHidden=\"{5}\" \r\n                  Sealed=\"{6}\" \r\n                  MaxLength=\"{7}\"\r\n                  Required=\"{8}\"\r\n                  Hidden=\"{9}\"\r\n             ></Field>", fieldId.ToString("B"), fieldInternalName, fieldGroup, fieldDisplayName, type, canToggleHidden ? "TRUE" : "FALSE", isSealed ? "TRUE" : "FALSE", string.IsNullOrEmpty(maxLength) ? "255" : maxLength, required ? "TRUE" : "FALSE", hidden ? "TRUE" : "FALSE");
		return AddFieldToWebAsXml(web, fieldId, fieldInternalName, xmlDefinition);
	}

	internal static void DeleteField(SPContentType ct, string fieldInternalName)
	{
		if (ct != null && !string.IsNullOrEmpty(fieldInternalName))
		{
			ct.FieldLinks.Delete(fieldInternalName);
		}
	}

	internal static void DeleteField(SPContentType ct, Guid fieldId)
	{
		if (ct != null)
		{
			ct.FieldLinks.Delete(fieldId);
		}
	}

	internal static bool? MarkFieldAsIndexedAndPushChanges(SPWeb web, Guid fieldId, bool fForce)
	{
		//IL_0051: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		try
		{
			SPField val = web.Fields[fieldId];
			if (fForce || !val.Indexed)
			{
				val.Indexed = true;
				val.Update(true);
				return true;
			}
			return null;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1647406641u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "MarkFieldAsIndexedAndPushChanges: Unable to index field {0} - SPException ({1}): {2}", fieldId.ToString("B"), ex2.ErrorCode, ((Exception)(object)ex2).Message);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(1630812278u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "MarkFieldAsIndexedAndPushChanges: Unable to index field {0}: {1}", fieldId.ToString("B"), ex3.Message);
		}
		return false;
	}

	internal static SPList GetListFromWeb(SPWeb web, string listUrl)
	{
		return GetListFromWeb(web, SPResourcePath.FromLegacyUrl(listUrl));
	}

	internal static SPList GetListFromWeb(SPWeb web, SPResourcePath listPath)
	{
		return web.GetList(SPUrlUtility.CombineUrl(web.ServerRelativePath, listPath));
	}

	internal static bool TryGetFolderByID(SPList list, int itemId, out SPFolder folder)
	{
		folder = null;
		try
		{
			SPListItem itemById = list.GetItemById(itemId);
			if (itemById != null)
			{
				folder = itemById.Folder;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1953855864u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "TryGetFolderByID: ArgumentOutOfRangeException get folder from id {0} {1} {2}", itemId.ToString(CultureInfo.InvariantCulture), ex.Message, ex.StackTrace);
			folder = null;
		}
		return folder != null;
	}

	internal static bool TryGetFolderByID(SPList list, Guid itemId, out SPFolder folder)
	{
		folder = null;
		try
		{
			SPListItem itemByUniqueId = list.GetItemByUniqueId(itemId);
			if (itemByUniqueId != null)
			{
				folder = itemByUniqueId.Folder;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1953856104u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "TryGetFolderByID: Exception get folder from ID {0} {1} {2}", itemId.ToString(), ex.Message, ex.StackTrace);
			folder = null;
		}
		return folder != null;
	}

	internal static string GetSystemAccountSid(SPSite site)
	{
		string text;
		if (s_objCache.TryGetValue("SystemAccountSid", out var value))
		{
			text = (string)value;
		}
		else
		{
			text = site.SystemAccount.Sid;
			s_objCache["SystemAccountSid"] = text;
		}
		return text;
	}

	internal static T CreateInstanceOfType<T>(string strAssemblyName, string strClassName, bool fThrowOnError, bool fCacheInstances)
	{
		if (string.IsNullOrEmpty(strClassName))
		{
			throw new ArgumentNullException("strClassName");
		}
		object value = null;
		try
		{
			if (fCacheInstances && s_objCache.TryGetValue(strClassName, out value))
			{
				if (!(value is T))
				{
					if (fThrowOnError)
					{
						throw new InvalidCastException(strClassName);
					}
					value = null;
				}
				return (T)value;
			}
			Type type;
			if (string.IsNullOrEmpty(strAssemblyName))
			{
				type = Type.GetType(strClassName, fThrowOnError, ignoreCase: false);
			}
			else
			{
				Assembly assembly = Assembly.Load(strAssemblyName);
				type = assembly.GetType(strClassName, fThrowOnError, ignoreCase: false);
			}
			value = Activator.CreateInstance(type, nonPublic: true);
			if (fCacheInstances)
			{
				s_objCache[strClassName] = value;
			}
			if (!(value is T))
			{
				if (fThrowOnError)
				{
					throw new InvalidCastException(strClassName);
				}
				value = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963010937u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Unable to instantiate type class '{0}' from assembly '{1}'.  Error:\n\n{2}", strClassName, strAssemblyName, ex.Message);
			value = null;
			if (fThrowOnError)
			{
				throw;
			}
		}
		return (T)value;
	}

	[Obsolete("Provisioning occurs as part of activating the RecordsManagement feature.")]
	public static bool Provision()
	{
		return true;
	}

	internal static byte[] RgbFromString(string str)
	{
		return Encoding.UTF8.GetBytes(str);
	}

	internal static SPList EnsureSetupList(SPWeb web, string strListTitle, string strListDescription, EcmCommonUrls.Id urlId, SPListTemplateType listTemplateType, bool fOnQuickLaunch, bool fHidden)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		ULS.SendTraceTag(930177634u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting up list.  List name={0}", strListTitle);
		string text = ((!strListTitle.Contains("$Resources:")) ? strListTitle : SPUtility.GetLocalizedString(strListTitle, (string)null, web.Language));
		SPList list = web.Lists.TryGetList(text);
		if (list == null && !EcmCommonUrls.TryGetList(web, urlId, out list))
		{
			Guid guid = (listTemplateType - 100) switch
			{
				1 => WssFeatureIds.DocumentLibrary, 
				0 => WssFeatureIds.CustomList, 
				4 => WssFeatureIds.AnnouncementsList, 
				_ => throw new ArgumentException("listTemplateType"), 
			};
			string url = EcmCommonUrls.GetUrl(web, urlId);
			Guid guid2 = web.Lists.Add(strListTitle, strListDescription, url, guid.ToString(), (int)listTemplateType, (string)null);
			list = web.Lists[guid2];
		}
		if (list != null)
		{
			bool flag = false;
			if (list.OnQuickLaunch != fOnQuickLaunch)
			{
				list.OnQuickLaunch = fOnQuickLaunch;
				flag = true;
			}
			if (list.Hidden != fHidden)
			{
				list.Hidden = fHidden;
				flag = true;
			}
			if (flag)
			{
				list.Update();
			}
		}
		return list;
	}

	[PoundPercentUnsafe(Message = "Use EnsureListSubFolder(SPFolder, SPResourcePath, bool) instead", ID = "A78037E5-A4CC-41B9-BECC-D4EF48CF9CC4")]
	internal static SPFolder EnsureListSubFolder(SPFolder parentFolder, string strFolder)
	{
		return EnsureListSubFolder(parentFolder, SPResourcePath.FromLegacyUrl(strFolder), allowPoundPercent: false);
	}

	internal static SPFolder EnsureListSubFolder(SPFolder parentFolder, SPResourcePath folderName, bool allowPoundPercent)
	{
		return EnsureListSubFolder(parentFolder, folderName, allowPoundPercent, convertToValidUrl: false, approveFolderOnCreate: false);
	}

	[PoundPercentUnsafe(Message = "Use EnsureListSubFolder(SPFolder, SPResourcePath, bool, bool, bool) instead", ID = "94B7336B-A3EF-46BC-AB87-B20D2B9A1948")]
	internal static SPFolder EnsureListSubFolder(SPFolder parentFolder, string strFolder, bool convertToValidUrl, bool approveFolderOnCreate)
	{
		return EnsureListSubFolder(parentFolder, SPResourcePath.FromLegacyUrl(strFolder), allowPoundPercent: false, convertToValidUrl, approveFolderOnCreate);
	}

	internal static SPFolder EnsureListSubFolder(SPFolder parentFolder, SPResourcePath folderName, bool allowPoundPercent, bool convertToValidUrl, bool approveFolderOnCreate)
	{
		//IL_01aa: Expected O, but got Unknown
		if (parentFolder == null)
		{
			throw new ArgumentNullException("parentFolder");
		}
		if (SPResourcePath.IsNullOrEmpty(folderName))
		{
			throw new ArgumentException("folderName");
		}
		string text = folderName.DecodedUrl;
		if (EndsWithAspNetSuffix(text))
		{
			if (!convertToValidUrl)
			{
				ULS.SendTraceTag(1668118066u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Folder {0} cannot be created in {1}: Folder name contains Asp Net extensions \".aspx\", \".svc\", \".ashx\", \".asmx\" and is invalid", folderName, parentFolder.ServerRelativePath);
				return null;
			}
			text = Path.GetFileNameWithoutExtension(text);
		}
		if (!SPUrlUtility.IsLegalFileName(text, allowPoundPercent))
		{
			if (!convertToValidUrl)
			{
				ULS.SendTraceTag(1668118067u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Folder {0} cannot be created in {1}: Folder name containsinvalid characters", folderName, parentFolder.ServerRelativePath);
				return null;
			}
			text = CommonUtilities.ConvertToValidUrlFileName(text, ' ', allowPoundPercent);
			if (text.Length > 128)
			{
				text = text.Substring(0, 128);
			}
		}
		SPFolder val = null;
		try
		{
			val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "DlcUtilityResourcePath")) ? parentFolder.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(parentFolder.ServerRelativeUrl, text)) : parentFolder.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(parentFolder.ServerRelativePath, SPResourcePath.FromDecodedUrl(text))));
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(946236018u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "InvalidCastException was thrown: {0}. File exists of the same name {1} in {2}", ex.StackTrace, text, parentFolder.Path);
			return null;
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(959870572u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Exception was thrown: {0}. Folder {1} already exists in {2}", ex2.StackTrace, text, parentFolder.Path);
			return null;
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(959870573u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Exception was thrown: {0}. Folder {1} already exists in {2}", ((Exception)(object)ex4).StackTrace, text, parentFolder.Path);
		}
		catch (FileNotFoundException ex5)
		{
			ULS.SendTraceTag(959870574u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Exception was thrown: {0}. Folder {1} already exists in {2}", ex5.StackTrace, text, parentFolder.Path);
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(830043703u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Exception was thrown: {0}. Folder {1} may not exist in {2}", ex6.Message, text, parentFolder.Path);
		}
		if (val == null || !val.Exists)
		{
			ULS.SendTraceTag(830043704u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Creating subfolder for folder={0} named={1}.", parentFolder.Url, text);
			bool allowUnsafeUpdates = parentFolder.ParentWeb.AllowUnsafeUpdates;
			try
			{
				parentFolder.ParentWeb.AllowUnsafeUpdates = true;
				val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "DlcUtilityResourcePath")) ? parentFolder.SubFolders.Add(text) : parentFolder.SubFolders.Add(SPResourcePath.FromDecodedUrl(text), (SPFolderCreationInformation)null));
				if (approveFolderOnCreate)
				{
					ApproveFolder(val);
				}
			}
			finally
			{
				parentFolder.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		return val;
	}

	internal static void ApproveFolder(SPFolder newFolder)
	{
		//IL_004f: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (newFolder == null || !newFolder.Exists)
		{
			return;
		}
		try
		{
			if (newFolder.Item != null && newFolder.Item.ParentList.EnableModeration)
			{
				SPModerationInformation moderationInformation = newFolder.Item.ModerationInformation;
				if ((int)moderationInformation.Status != 0)
				{
					moderationInformation.Status = (SPModerationStatusType)0;
					((SPItem)newFolder.Item).Update();
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1701144881u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Exception thrown on fixing moderation status: {0}. Folder {1} was created", ((Exception)(object)ex2).Message, newFolder.ServerRelativePath);
		}
	}

	internal static SPView EnsureSetupListDefaultView(SPList list, string[] rgstrColumns, bool fTryType)
	{
		ULS.SendTraceTag(930177638u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting default view for list={0}.", list.ID.ToString());
		SPView defaultView = list.DefaultView;
		defaultView.ViewFields.DeleteAll();
		if (fTryType)
		{
			try
			{
				defaultView.ViewFields.Add("Type");
			}
			catch
			{
			}
		}
		for (int i = 0; i < rgstrColumns.Length; i++)
		{
			defaultView.ViewFields.Add(rgstrColumns[i]);
		}
		defaultView.Update();
		return defaultView;
	}

	internal static SPView EnsureSetupListDefaultView(SPList list, Guid[] rgguidColumns)
	{
		//IL_0086: Expected O, but got Unknown
		ULS.SendTraceTag(930177639u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting default view for list={0}.", list.ID.ToString());
		SPView defaultView = list.DefaultView;
		defaultView.ViewFields.DeleteAll();
		SPFieldCollection fields = list.Fields;
		for (int i = 0; i < rgguidColumns.Length; i++)
		{
			defaultView.ViewFields.Add(fields[rgguidColumns[i]]);
		}
		try
		{
			defaultView.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1700949298u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "The following error occurred during the update:\n\n{0}.", ((object)ex2).ToString());
		}
		return defaultView;
	}

	internal static WebPart EnsureSetupWebPart(SPWeb web, SPList list, string strZoneId, int nPartOrder)
	{
		ULS.SendTraceTag(930177640u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting web part for list={0} in zone={1}.", list.ID.ToString(), strZoneId);
		SPLimitedWebPartManager limitedWebPartManager = web.GetLimitedWebPartManager("default.aspx", PersonalizationScope.Shared);
		ArrayList arrayList = new ArrayList();
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			ListViewWebPart val = (ListViewWebPart)(object)((item is ListViewWebPart) ? item : null);
			if (val != null && ((WebPart)val).ZoneID == strZoneId && (((Part)(object)val).Title == list.Title || val.ListName.ToUpper(CultureInfo.InvariantCulture) == list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture)))
			{
				arrayList.Add(val);
				continue;
			}
			XsltListViewWebPart val2 = (XsltListViewWebPart)(object)((item is XsltListViewWebPart) ? item : null);
			if (val2 != null && ((WebPart)val2).ZoneID == strZoneId && (((Part)(object)val2).Title == list.Title || ((DataFormWebPart)val2).ListName.ToUpper(CultureInfo.InvariantCulture) == list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture)))
			{
				arrayList.Add(val2);
			}
		}
		foreach (WebPart item2 in arrayList)
		{
			limitedWebPartManager.DeleteWebPart(item2);
		}
		WebPart val3 = SPWebPartManager.CreateWebPartFromList(list);
		limitedWebPartManager.AddWebPart((WebPart)(object)val3, strZoneId, nPartOrder);
		return val3;
	}

	internal static string FixSharePointGroupName(string name)
	{
		char[] array = name.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if ("/\\[]:|<>+=;,?*'\"@".IndexOf(array[i]) >= 0)
			{
				array[i] = '_';
			}
		}
		return new string(array);
	}

	internal static void SetSecurablePermissions(SPSecurableObject iso, SPRoleAssignment spra, SPRoleDefinition sprd, bool inheritPerms)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		if (iso != null && spra != null && sprd != null)
		{
			SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
			val.Add(sprd);
			spra.ImportRoleDefinitionBindings(val);
			if (!iso.HasUniqueRoleAssignments)
			{
				iso.BreakRoleInheritance(inheritPerms);
			}
			iso.RoleAssignments.Add(spra);
		}
	}

	internal static SPUserInfo GetUserInfoFromUser(SPUser currentUser)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		SPUserInfo result = default(SPUserInfo);
		if (currentUser != null)
		{
			result.Email = currentUser.Email;
			result.LoginName = ((SPPrincipal)currentUser).LoginName;
			result.Name = ((SPPrincipal)currentUser).Name;
			result.Notes = currentUser.Notes;
		}
		return result;
	}

	internal static SPUserInfo UserInfoFromLoginName(string strUserLoginName, SPWeb m_web, bool resolveUser)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		SPUserInfo result = new SPUserInfo
		{
			LoginName = strUserLoginName,
			Name = "",
			Email = "",
			Notes = ""
		};
		if (!resolveUser || string.IsNullOrEmpty(strUserLoginName))
		{
			return result;
		}
		bool flag = false;
		if (m_web.IsADAccountCreationMode)
		{
			flag = true;
		}
		else
		{
			string email = null;
			string name = null;
			try
			{
				SPUtility.GetFullNameandEmailfromLogin(m_web, strUserLoginName, ref name, ref email);
			}
			catch (Exception)
			{
				try
				{
					bool flag2 = default(bool);
					name = SPUtility.GetFullNameFromLoginEx(m_web.Site, strUserLoginName, ref flag2);
					if (flag2)
					{
						flag = true;
					}
					email = "";
				}
				catch
				{
					flag = !SPUtility.IsLoginValid(m_web.Site, strUserLoginName);
				}
			}
			result.Name = name;
			result.Email = email;
		}
		if (flag)
		{
			throw new SPException();
		}
		return result;
	}

	internal static void SendEmail(SPWebApplication webApp, string strTo, string strFrom, string strSubject, string strBody, bool bIsBodyHtml)
	{
		if ((SPPersistedObject)(object)webApp.OutboundMailServiceInstance == (SPPersistedObject)null || string.IsNullOrEmpty(((SPPersistedObject)((SPServiceInstance)webApp.OutboundMailServiceInstance).Server).Name) || string.IsNullOrEmpty(strTo))
		{
			return;
		}
		Encoding uTF = Encoding.UTF8;
		try
		{
			uTF = Encoding.GetEncoding(webApp.OutboundMailCodePage);
		}
		catch (Exception)
		{
			uTF = Encoding.UTF8;
		}
		using MailMessage mailMessage = new MailMessage();
		mailMessage.Body = strBody;
		mailMessage.BodyEncoding = uTF;
		mailMessage.IsBodyHtml = bIsBodyHtml;
		mailMessage.Subject = strSubject;
		mailMessage.SubjectEncoding = uTF;
		mailMessage.To.Add(new MailAddress(strTo));
		if (!string.IsNullOrWhiteSpace(strFrom))
		{
			mailMessage.From = new MailAddress(strFrom);
		}
		if (SPMailMessageHelper.TrySendMailMessage(webApp, mailMessage))
		{
			ULS.SendTraceTag(9188382u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Mail sent");
		}
		else
		{
			ULS.SendTraceTag(9188383u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failure sending email");
		}
	}

	internal static bool TryDeserializeFileSubmissionProperty(string propertyName, out string[] propertyIdentifiers)
	{
		bool result = false;
		propertyIdentifiers = null;
		if (string.IsNullOrEmpty(propertyName))
		{
			return result;
		}
		if (propertyName.IndexOf(Microsoft.Office.DocumentManagement.CommonUtility.LookUpFieldDelimiter, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			propertyIdentifiers = propertyName.Split(Microsoft.Office.DocumentManagement.CommonUtility.LookUpFieldDelimiters, StringSplitOptions.RemoveEmptyEntries);
			if (propertyIdentifiers.Length != 2)
			{
				ULS.SendTraceTag(1634088498u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Unexpected recordsrepositoryproperty name {0} in Official file submission properties", propertyName);
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	internal static SPFieldType SPFieldTypeFromString(string strFieldName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType result = (SPFieldType)0;
		switch (strFieldName)
		{
		case "Integer":
			result = (SPFieldType)1;
			break;
		case "Text":
			result = (SPFieldType)2;
			break;
		case "Note":
			result = (SPFieldType)3;
			break;
		case "DateTime":
			result = (SPFieldType)4;
			break;
		case "Counter":
			result = (SPFieldType)5;
			break;
		case "Choice":
			result = (SPFieldType)6;
			break;
		case "Lookup":
			result = (SPFieldType)7;
			break;
		case "Boolean":
			result = (SPFieldType)8;
			break;
		case "Number":
			result = (SPFieldType)9;
			break;
		case "Currency":
			result = (SPFieldType)10;
			break;
		case "URL":
			result = (SPFieldType)11;
			break;
		case "Computed":
			result = (SPFieldType)12;
			break;
		case "Threading":
			result = (SPFieldType)13;
			break;
		case "Guid":
			result = (SPFieldType)14;
			break;
		case "MultiChoice":
			result = (SPFieldType)15;
			break;
		case "GridChoice":
			result = (SPFieldType)16;
			break;
		case "Calculated":
			result = (SPFieldType)17;
			break;
		case "File":
			result = (SPFieldType)18;
			break;
		case "Attachments":
			result = (SPFieldType)19;
			break;
		case "User":
			result = (SPFieldType)20;
			break;
		case "Recurrence":
			result = (SPFieldType)21;
			break;
		case "CrossProjectLink":
			result = (SPFieldType)22;
			break;
		case "ModStat":
			result = (SPFieldType)23;
			break;
		case "Error":
			result = (SPFieldType)24;
			break;
		case "ContentTypeId":
			result = (SPFieldType)25;
			break;
		case "PageSeparator":
			result = (SPFieldType)26;
			break;
		case "ThreadIndex":
			result = (SPFieldType)27;
			break;
		case "WorkflowStatus":
			result = (SPFieldType)28;
			break;
		case "AllDayEvent":
			result = (SPFieldType)29;
			break;
		case "WorkflowEventType":
			result = (SPFieldType)30;
			break;
		case "MaxItems":
			result = (SPFieldType)33;
			break;
		}
		return result;
	}

	internal static bool WriteAuditEvent(SPAudit audit, PolicyResourceManager.Ids eventName, PolicyResourceManager.Ids eventSource, string xmlData)
	{
		if (audit == null)
		{
			throw new ArgumentNullException("audit");
		}
		return audit.WriteAuditEvent(GetResourceString(eventName), GetResourceString(eventSource), xmlData);
	}

	internal static bool WriteAuditEvent(SPAudit audit, PolicyResourceManager.Ids eventName, PolicyResourceManager.Ids eventSource, int userId, string xmlData)
	{
		if (audit == null)
		{
			throw new ArgumentNullException("audit");
		}
		return audit.WriteAuditEvent(GetResourceString(eventName), GetResourceString(eventSource), userId, xmlData);
	}

	internal static bool WriteAuditEventUnlimitedData(SPAudit audit, PolicyResourceManager.Ids eventName, PolicyResourceManager.Ids eventSource, string xmlData)
	{
		if (audit == null)
		{
			throw new ArgumentNullException("audit");
		}
		return audit.WriteAuditEventUnlimitedData(GetResourceString(eventName), GetResourceString(eventSource), xmlData);
	}

	internal static bool WriteItemCustomAuditEvent(SPList list, string itemUrl, PolicyResourceManager.Ids eventName, PolicyResourceManager.Ids eventSource, string xmlData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPAuditItemType val = (SPAuditItemType)(((int)list.BaseType == 1) ? 1 : 3);
		return SPAudit.WriteAuditEvent(list.ParentWeb, itemUrl, val, (SPAuditEventType)100, GetResourceString(eventName), GetResourceString(eventSource), xmlData);
	}

	internal static string LoadEmailStyles(string strPath, string strResourceFile, uint webLanguage)
	{
		StreamReader streamReader = null;
		try
		{
			streamReader = new StreamReader(strPath);
			StringBuilder stringBuilder = new StringBuilder();
			string value;
			while ((value = streamReader.ReadLine()) != null)
			{
				stringBuilder.Append(value);
			}
			string text = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(strResourceFile))
			{
				return SPUtility.GetLocalizedString(text, strResourceFile, webLanguage);
			}
			return text;
		}
		catch
		{
		}
		finally
		{
			streamReader?.Close();
		}
		return string.Empty;
	}

	internal static string GetValidatedServerRelativeUrlForTrace(SPWeb web)
	{
		string result = "<web null>";
		if (web != null)
		{
			try
			{
				result = web.ServerRelativeUrl;
			}
			catch
			{
				result = "<no web url>";
			}
		}
		return result;
	}

	internal static string GetValidatedServerRelativeUrlForTrace(SPListItem item)
	{
		string result = "<item null>";
		if (item != null)
		{
			try
			{
				result = item.Url;
			}
			catch
			{
				result = "<no item url>";
			}
		}
		return result;
	}

	internal static string GetValidatedServerRelativeUrlForTrace(SPList list)
	{
		string result = "<list null>";
		if (list != null)
		{
			try
			{
				result = list.Title;
			}
			catch
			{
				result = "<no list url>";
			}
		}
		return result;
	}

	internal static void AddEmailTitle(StringBuilder sbBodyStart, string strEmailTitle)
	{
		sbBodyStart.Append("<TABLE class=headertop1 cellSpacing=0 width='100%'>");
		sbBodyStart.Append("<TR><TD class=leftcol>&nbsp;</TD></TR><TR><TD class=headercontent colSpan=4>");
		sbBodyStart.Append(strEmailTitle);
		sbBodyStart.Append("</TD></TR></TABLE>");
	}

	internal static StringBuilder EmailBodyStart(string strStyles, SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<HTML>");
		stringBuilder.Append(strStyles);
		stringBuilder.Append("<BODY>");
		if (IsWebRtl(web))
		{
			OpenDiv(stringBuilder, "dir=rtl");
		}
		return stringBuilder;
	}

	internal static void EmailBodyClose(StringBuilder sbEmailBody, SPWeb web)
	{
		if (IsWebRtl(web))
		{
			CloseDiv(sbEmailBody);
		}
		sbEmailBody.Append("</BODY>");
		sbEmailBody.Append("</HTML>");
	}

	internal static void EmailInsertTableText(StringBuilder sbEmailBody, string strText)
	{
		sbEmailBody.Append("<TR><TD class=toolbarplain>");
		sbEmailBody.Append(strText);
		sbEmailBody.Append("</TD></TR>");
	}

	internal static void EmailInsertTableBulletedText(StringBuilder sbEmailBody, string[] bulletStrings)
	{
		sbEmailBody.Append("<TR><TD class=toolbarplain>");
		sbEmailBody.Append("<UL>");
		foreach (string value in bulletStrings)
		{
			sbEmailBody.Append("<LI>");
			sbEmailBody.Append(value);
		}
		sbEmailBody.Append("</UL>");
		sbEmailBody.Append("</TD></TR>");
	}

	internal static void EmailBodyFrameStart(StringBuilder sbBodyFrame)
	{
		sbBodyFrame.Append("<TABLE class=content cellSpacing=0>");
	}

	internal static void EmailBodyFrameEnd(StringBuilder sbBodyFrame)
	{
		sbBodyFrame.Append("</Table>");
	}

	internal static void EmailBodyHeaderFrameStart(StringBuilder sbBodyHeaderFrame)
	{
		sbBodyHeaderFrame.Append("<TR><TD class=leftcol>&nbsp;</TD><TD colSpan=4>");
		sbBodyHeaderFrame.Append("<TABLE class=toolbar cellSpacing=0 cellPadding=0 width='100%' border=0>");
		sbBodyHeaderFrame.Append("<TR><TD><TABLE cellSpacing=0 cellPadding=0 border=0>");
	}

	internal static void EmailBodyHeaderFrameEnd(StringBuilder sbBodyHeaderFrame)
	{
		sbBodyHeaderFrame.Append("</TABLE></TD></TR></TABLE></TD>");
		sbBodyHeaderFrame.Append("<TD class=rightcol>&nbsp;</TD></TR>");
	}

	internal static void EmailBodyTableRowStart(StringBuilder sbBody)
	{
		sbBody.Append("<TR>");
	}

	internal static void EmailBodyTableRowEnd(StringBuilder sbBody)
	{
		sbBody.Append("</TR>");
	}

	internal static void EmailBodyTableAddCol(StringBuilder sbBody, string strAttrs, string strText)
	{
		EmailBodyTableAddCol(sbBody, strAttrs, strText, null);
	}

	internal static void EmailBodyTableAddCol(StringBuilder sbBody, string strAttrs, string strText, SPWeb web)
	{
		if (IsWebRtl(web))
		{
			OpenDiv(sbBody, "dir=ltr align=right");
			EmailBodyTableAddColCore(sbBody, strAttrs, strText);
			CloseDiv(sbBody);
		}
		else
		{
			EmailBodyTableAddColCore(sbBody, strAttrs, strText);
		}
	}

	internal static void EmailBodyTableAddColCore(StringBuilder sbBody, string strAttrs, string strText)
	{
		sbBody.Append("<TD ");
		sbBody.Append(strAttrs);
		sbBody.Append(" >");
		sbBody.Append(strText);
		sbBody.Append("</TD>");
	}

	internal static void EmailBodyHeaderAddField(StringBuilder sbBodyHeader, string strFieldName, string strFieldValue)
	{
		sbBodyHeader.Append("<TR><TD class=toolbarplain>");
		sbBodyHeader.Append(strFieldName);
		sbBodyHeader.Append("</TD><TD class=toolbarsep>:</TD>");
		sbBodyHeader.Append("<TD class=toolbarplain>");
		sbBodyHeader.Append(strFieldValue);
		sbBodyHeader.Append("</TD></TR>");
	}

	internal static void EmailBodyErrorMsg(StringBuilder sbBody, string strMessage)
	{
		sbBody.Append("<TR><TD class=leftcol>&nbsp;</TD><TD colSpan=4>");
		sbBody.Append("<TABLE class=toolbar cellSpacing=0 cellPadding=0 width='100%' border=0>");
		sbBody.Append("<TR><TD>");
		sbBody.Append(strMessage);
		sbBody.Append("</TD></TR></TABLE></TD>");
		sbBody.Append("<TD class=rightcol>&nbsp;</TD></TR>");
	}

	internal static void OpenDiv(StringBuilder sbEmailSection, string strAttrib)
	{
		sbEmailSection.Append("<DIV ");
		sbEmailSection.Append(strAttrib);
		sbEmailSection.Append(" >");
	}

	internal static void CloseDiv(StringBuilder sbEmailSection)
	{
		sbEmailSection.Append("</DIV>");
	}

	internal static bool IsWebRtl(SPWeb web)
	{
		if (web != null)
		{
			return web.RegionalSettings.IsUIRightToLeft;
		}
		return false;
	}

	internal static TimeSpan GetIntervalTimeSpan(SPWebApplication webApplication, string key, int maximumHours)
	{
		int num = maximumHours;
		object obj = ((SPPersistedObject)webApplication).Properties[key];
		if (obj is int)
		{
			num = (int)obj;
			if (num < 0 || num > maximumHours)
			{
				num = maximumHours;
			}
		}
		return new TimeSpan(num, 0, 0);
	}

	internal static TimeSpan GetIntervalTimeSpanFromWebProperties(SPSite site, string key, int maximumHours)
	{
		int num = maximumHours;
		if (site.RootWeb.AllProperties.Contains(key))
		{
			object obj = site.RootWeb.AllProperties[key];
			ULS.SendTraceTag(23118494u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Utility.GetIntervalTimeSpanFromWebProperties: interval value: {0}.", obj);
			if (obj is int)
			{
				num = (int)obj;
			}
			else if (obj is string)
			{
				num = int.Parse((string)obj);
			}
			if (num < 0 || num > maximumHours)
			{
				num = maximumHours;
			}
		}
		return new TimeSpan(num, 0, 0);
	}

	internal static void ProcessAtInterval(string propertyKey, SPSite site, TimeSpan minimumInterval, IntervalProcessing codeToRun)
	{
		DateTime lastRun = DateTime.MinValue;
		object obj = ((StringDictionary)(object)site.RootWeb.Properties)[propertyKey];
		if (obj != null && DateTime.TryParse((string)obj, out var result))
		{
			lastRun = result;
		}
		if (ProcessAtIntervalCore(propertyKey, lastRun, minimumInterval, codeToRun))
		{
			try
			{
				((StringDictionary)(object)site.RootWeb.Properties)[propertyKey] = DateTime.UtcNow.ToString();
				site.RootWeb.Properties.Update();
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4206855u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Utility.ProcessAtInterval: Unable to update property of site [{0}].  Exception: {1}", site.Url, ex);
				return;
			}
		}
		ULS.SendTraceTag(4206856u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Utility.ProcessAtInterval: skipping processing of site [{0}]", site.Url);
	}

	private static bool ProcessAtIntervalCore(string lastRunKey, DateTime lastRun, TimeSpan minimumInterval, IntervalProcessing codeToRun)
	{
		bool result = false;
		ULS.SendTraceTag(4206857u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Utility.ProcessAtInterval: lastRun :: {0} = [{1}]  interval :: [{2}]", lastRunKey, lastRun, minimumInterval);
		if (DateTime.UtcNow >= lastRun + minimumInterval)
		{
			result = codeToRun();
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use IsValidFolderName(string, bool) instead", ID = "3D15D13E-FB27-4CC6-9E88-9F1EDF497BA2")]
	internal static bool IsValidFolderName(string folderName)
	{
		return IsValidFolderName(folderName, allowPoundPercent: false);
	}

	internal static bool IsValidFolderName(string folderName, bool allowPoundPercent)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(folderName))
		{
			result = SPUrlUtility.IsLegalFileName(folderName, false, allowPoundPercent);
		}
		return result;
	}

	private static bool EndsWithAspNetSuffix(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return false;
		}
		for (int i = 0; i < s_aspNetSuffixes.Length; i++)
		{
			if (str.EndsWith(s_aspNetSuffixes[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	internal static void ParseSubmissionResult(string resultXml, out string finalUrl)
	{
		finalUrl = string.Empty;
		if (string.IsNullOrEmpty(resultXml))
		{
			return;
		}
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(resultXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		if (xmlTextReader.ReadToFollowing("Url") && !xmlTextReader.EOF)
		{
			finalUrl = xmlTextReader.ReadString();
		}
	}

	public static void StringNodeNameValue(StringBuilder sb, string strName, object oValue)
	{
		StringNodeNameValue(sb, strName, oValue, bHtmlEncode: true);
	}

	public static void StringNodeNameValue(StringBuilder sb, string strName, object oValue, bool bHtmlEncode)
	{
		if (strName == null)
		{
			throw new ArgumentNullException("strName");
		}
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		if (oValue != null)
		{
			StringNodeOpen(sb, strName);
			if (bHtmlEncode)
			{
				sb.Append(HttpUtility.HtmlEncode(oValue.ToString()));
			}
			else
			{
				sb.Append(oValue.ToString());
			}
			StringNodeClose(sb, strName);
		}
	}

	public static void StringNodeOpen(StringBuilder sb, string strName)
	{
		if (strName == null)
		{
			throw new ArgumentNullException("strName");
		}
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		sb.Append("<");
		sb.Append(strName);
		sb.Append(">");
	}

	public static void StringNodeClose(StringBuilder sb, string strName)
	{
		if (strName == null)
		{
			throw new ArgumentNullException("strName");
		}
		if (sb == null)
		{
			throw new ArgumentNullException("sb");
		}
		sb.Append("</");
		sb.Append(strName);
		sb.Append(">");
	}

	public static T EnumParse<T>(string value)
	{
		return (T)Enum.Parse(typeof(T), value);
	}

	public static bool TryParse<T>(string value, out T t)
	{
		t = default(T);
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				t = EnumParse<T>(value);
				return true;
			}
			catch (ArgumentException)
			{
				return false;
			}
		}
		return false;
	}

	public static string GetItemEditUrl(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SPList parentList = item.ParentList;
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("listform.aspx?PageType=");
		stringBuilder.Append(4.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("&ListId=");
		stringBuilder.Append(parentList.ID.ToString());
		stringBuilder.Append("&Id=");
		stringBuilder.Append(((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	internal static bool HasCheckedInVersion(SPFile file)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (file == null)
		{
			return false;
		}
		if ((int)file.CheckOutType == 2 || !IsFileCheckedOutByUser(file, ((SPMember)file.Web.CurrentUser).ID))
		{
			return true;
		}
		if (file.MajorVersion + file.MinorVersion > 1)
		{
			return true;
		}
		if (file.MajorVersion == 0)
		{
			return false;
		}
		return ((SPBaseCollection)file.Versions).Count > 0;
	}

	internal static bool HasDeclareRecordButton(Page page, out SPRibbon rb)
	{
		rb = SPRibbon.GetCurrent(page);
		if (rb == null)
		{
			return false;
		}
		if ((((Ribbon)(object)rb).IsTabAvailable("Ribbon.Document") || ((Ribbon)(object)rb).IsTabAvailable("Ribbon.ListItem")) && SPContext.Current.Web.UIVersion >= 4)
		{
			return true;
		}
		return false;
	}

	internal static bool IsTargetLibraryElevated(string listUrl, SPWeb web)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		bool isTarget = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ServerRelativeUrl);
				try
				{
					EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(val2);
					isTarget = ecmDocumentRoutingWeb.RoutingRuleCollection.IsTargetLibrary(listUrl);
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
		});
		return isTarget;
	}

	private static SPUser SafeGetUser(SPFile file, string fieldName)
	{
		//IL_0045: Expected O, but got Unknown
		SPUser result = null;
		try
		{
			if (fieldName == SPBuiltInFieldNames.CheckoutUser)
			{
				result = file.CheckedOutByUser;
			}
			else if (fieldName == SPBuiltInFieldNames.CreatedBy)
			{
				result = file.Author;
			}
			else if (fieldName == SPBuiltInFieldNames.ModifiedBy)
			{
				result = file.ModifiedBy;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1718970166u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Error getting user for file {0}: {1}", file.Path, ((Exception)(object)ex2).Message);
			result = null;
		}
		return result;
	}

	internal static SPUser GetFileCheckedOutByUser(SPFile file)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (file == null || (int)file.CheckOutType == 2)
		{
			return null;
		}
		return SafeGetUser(file, SPBuiltInFieldNames.CheckoutUser);
	}

	internal static SPUser GetFileAuthor(SPFile file)
	{
		if (file == null)
		{
			return null;
		}
		return SafeGetUser(file, SPBuiltInFieldNames.CreatedBy);
	}

	internal static SPUser GetFileModifiedBy(SPFile file)
	{
		if (file == null)
		{
			return null;
		}
		return SafeGetUser(file, SPBuiltInFieldNames.ModifiedBy);
	}

	internal static bool IsFileCheckedOutByUser(SPFile file, int userId)
	{
		SPUser fileCheckedOutByUser = GetFileCheckedOutByUser(file);
		if (fileCheckedOutByUser == null)
		{
			return false;
		}
		return ((SPMember)fileCheckedOutByUser).ID == userId;
	}

	internal static bool IsFileCheckedOutByUser(SPFile file, string userSid)
	{
		SPUser fileCheckedOutByUser = GetFileCheckedOutByUser(file);
		if (fileCheckedOutByUser == null)
		{
			return false;
		}
		return string.Equals(fileCheckedOutByUser.Sid, userSid, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsInContentDeploymentContext()
	{
		if (SPImportContext.Current.IsRunning)
		{
			return SPImportContext.Current.RetainObjectIdentity;
		}
		return false;
	}

	internal static void SortIList<T>(ref IList<T> ilist, Comparison<T> comparer)
	{
		List<T> list = ilist as List<T>;
		if (list == null)
		{
			list = (List<T>)(ilist = new List<T>(ilist));
		}
		list.Sort(comparer);
	}

	internal static TProperty GetCachedWebApplicationProperty<TProperty>(SPWebApplication webapp, string propertyName, Func<SPWebApplication, string, TProperty> fetchWebApplicationProperty)
	{
		if ((SPPersistedObject)(object)webapp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webapp");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		string key = ((SPPersistedObject)webapp).Id.ToString("B") + ";" + propertyName;
		if (s_objCache.TryGetValue(key, out var value))
		{
			return (TProperty)value;
		}
		TProperty val = fetchWebApplicationProperty(webapp, propertyName);
		s_objCache[key] = val;
		return val;
	}

	internal static bool GetWebApplicationFlag(SPWebApplication webapp, string propertyName)
	{
		if ((SPPersistedObject)(object)webapp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webapp");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		object obj = ((SPPersistedObject)webapp).Properties[propertyName];
		if (obj != null)
		{
			string value = obj as string;
			if (!string.IsNullOrEmpty(value))
			{
				return bool.Parse(value);
			}
			return (bool)obj;
		}
		return false;
	}

	internal static bool GetCachedWebApplicationFlag(SPWebApplication webapp, string propertyName)
	{
		return GetCachedWebApplicationProperty(webapp, propertyName, GetWebApplicationFlag);
	}

	public static SPRegionalSettings GetUserRegionalSettings(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser.RegionalSettings != null)
		{
			return currentUser.RegionalSettings;
		}
		return web.RegionalSettings;
	}

	public static DateTime GetUserLocalTime(SPWeb web, DateTime date)
	{
		SPRegionalSettings userRegionalSettings = GetUserRegionalSettings(web);
		return userRegionalSettings.TimeZone.UTCToLocalTime(date);
	}

	public static DateTime GetUserCurrentLocalTime(SPWeb web)
	{
		return GetUserLocalTime(web, DateTime.UtcNow);
	}

	[PoundPercentUnsafe("Use one of the options listed for SPUrlUtility.IsLegalIsLegalCharInUrl instead that applies specifically for the path component you're testing for.", "75269bfc-ff6d-45f4-a977-1041d471c7d6")]
	private static bool IsLegalCharInUrl(char ch)
	{
		if (ch < '\u00a0')
		{
			if (ch != '/')
			{
				return legalUrlChars[(uint)ch];
			}
			return false;
		}
		return true;
	}

	[PoundPercentUnsafe("Use GetValidUrlName(string, bool) instead.", "187D6064-B102-469A-9522-7CE4F3ACB23E")]
	internal static string GetValidUrlName(string name)
	{
		return GetValidUrlName(name, allowPoundPercent: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "75269bfc-ff6d-45f4-a977-1041d471c7d6" })]
	internal static string GetValidUrlName(string name, bool allowPoundPercent)
	{
		StringBuilder stringBuilder = new StringBuilder();
		char[] trimChars = new char[1] { '.' };
		string text = name.Trim().Trim(trimChars);
		char c = '\0';
		char[] array = text.ToCharArray();
		foreach (char c2 in array)
		{
			if ((SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/15/2016", "DlcUtilityResourcePath") ? SPUrlUtility.IsLegalCharInLeafName(c2, allowPoundPercent) : IsLegalCharInUrl(c2)) && (c2 != '.' || c != '.'))
			{
				stringBuilder.Append(c2);
			}
			c = c2;
		}
		return stringBuilder.ToString();
	}

	public static void SetExchangeSettings(DataProviderScriptWebPart exchangeDataProvider)
	{
		Dictionary<string, string> exchangeSettingsPropertyBag = GetExchangeSettingsPropertyBag();
		exchangeDataProvider.Properties["Discovery_FederationSettings_Keys"] = true;
		foreach (KeyValuePair<string, string> item in exchangeSettingsPropertyBag)
		{
			exchangeDataProvider.Properties["Discovery_FederationSettings_Prefix" + item.Key] = item.Value;
		}
	}

	public static void SetExchangeSettings(KeywordQuery exchangeQuery)
	{
		Dictionary<string, string> exchangeSettingsPropertyBag = GetExchangeSettingsPropertyBag();
		((Query)exchangeQuery).Properties["Discovery_FederationSettings_Keys"] = true;
		foreach (KeyValuePair<string, string> item in exchangeSettingsPropertyBag)
		{
			((Query)exchangeQuery).Properties["Discovery_FederationSettings_Prefix" + item.Key] = item.Value;
		}
	}

	private static Dictionary<string, string> GetExchangeSettingsPropertyBag()
	{
		ExchangeSettings exchangeSettings = ExchangeUtility.GetExchangeSettings(SPServiceContext.Current, SPContext.Current.Site.WebApplication, "EDiscovery");
		return exchangeSettings.GetPropertyBag();
	}

	internal static bool IsSpoFarm(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null)
		{
			return (SPPersistedObject)(object)farm.FeatureDefinitions[DlcFeatureIds.SPOMarker] != (SPPersistedObject)null;
		}
		return false;
	}

	internal static bool IsViewAuditingDisabled(SPWebApplication currentWebApp)
	{
		return GetCachedWebApplicationProperty(currentWebApp, "dlc_viewauditingdisabled", (SPWebApplication webapp, string propertyName) => (SPPersistedObject)(object)webapp != (SPPersistedObject)null && (GetWebApplicationFlag(webapp, propertyName) || IsSpoFarm(((SPPersistedObject)webapp).Farm)));
	}

	internal static bool GetSPGlobalIsSPO()
	{
		return SPGlobal.IsSPO;
	}

	public static bool IsDLPEnableHybrid()
	{
		bool? flag = ((SPPersistedObject)SPFarm.LocalOrThrow).Properties["IsHybridUnifiedPolicyEnabled"] as bool?;
		if (flag.HasValue)
		{
			return flag.Value;
		}
		return false;
	}

	public static bool IsSPOOrDlpEnableHybrid()
	{
		if (!SPGlobal.IsSPO)
		{
			return IsDLPEnableHybrid();
		}
		return true;
	}

	public static bool IsMossEnterpriseEnabled()
	{
		return SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium);
	}

	internal static DirectorySession OpenDirectorySessionWithDefaultServiceContext(SPSite contextSite, string clientType = null)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		if (contextSite == null)
		{
			ULS.SendTraceTag(19707874u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "OpenDirectorySessionWithDefaultServiceContext: contextSite is null.");
			return null;
		}
		if (contextSite.SiteSubscription == null)
		{
			ULS.SendTraceTag(19764433u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "OpenDirectorySessionWithDefaultServiceContext: contextSite.SiteSubscription is null.");
			return null;
		}
		if (contextSite.SiteSubscription.Id == (SPSiteSubscriptionIdentifier)null)
		{
			ULS.SendTraceTag(19764434u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "OpenDirectorySessionWithDefaultServiceContext: contextSite.SiteSubscription.Id is null.");
			return null;
		}
		if (clientType == null)
		{
			clientType = "DLPSearch";
		}
		DirectorySession directorySession = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, contextSite.SiteSubscription.Id);
			SPServiceContextScope val = new SPServiceContextScope(context);
			try
			{
				directorySession = new DirectorySession(clientType);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return directorySession;
	}

	public static SPQuery GetHoldQuery(SPList siList, Guid holdId, bool shouldThrottle)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (shouldThrottle && siList != null)
		{
			int itemCount = siList.ItemCount;
			uint maxItemsPerThrottledOperation = siList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			if (itemCount > maxItemsPerThrottledOperation)
			{
				throw new SPQueryThrottledException($"Number of items in Source Instance List({itemCount}) is more than the threshold limit({maxItemsPerThrottledOperation})");
			}
		}
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder(string.Concat("<View Scope='RecursiveAll'> \r\n                <ViewFields>\r\n                    <FieldRef Name='DiscoveryHoldId'/>\r\n                    <FieldRef Name='DiscoverySourceId'/>\r\n                    <FieldRef Name='DiscoveryPreservationStatus'/>\r\n                </ViewFields>\r\n                <Query>\r\n                    <Where>\r\n                        <Eq>\r\n                            <FieldRef ID='", DlcFieldIds.EDiscoveryHoldId, "'></FieldRef>\r\n                            <Value Type='Guid'>", holdId, "</Value>\r\n                        </Eq>\r\n                    </Where>", ContentIterator.ItemEnumerationOrderByIDDesc, "\r\n                </Query>\r\n            </View>"));
		val.ViewXml = stringBuilder.ToString();
		if (shouldThrottle)
		{
			val.QueryThrottleMode = (SPQueryThrottleOption)2;
		}
		else
		{
			val.QueryThrottleMode = (SPQueryThrottleOption)0;
		}
		return val;
	}

	public static bool TenantTagPolicyEnabled(SPWeb web)
	{
		return web.SiteSubscriptionSettingsCache.TenantTagPolicyEnabled;
	}

	public static void GetListDefaultTagSetting(SPList splist, out string defaultComplianceTag, out int defaultComplianceFlags)
	{
		defaultComplianceTag = splist.DefaultComplianceTag;
		defaultComplianceFlags = splist.DefaultComplianceFlags;
	}

	public static void SetListDefaultTagSetting(SPList splist, string defaultComplianceTag, bool blockDelete, bool bSyncToItems, bool eventBased, bool blockEdit)
	{
		int num = 0;
		if (blockDelete || eventBased)
		{
			num = 1;
		}
		if (blockEdit)
		{
			num |= 4;
		}
		splist.SetListDefaultComplianceTag(defaultComplianceTag, num, bSyncToItems);
	}

	public static void SetListDefaultTagSettingWithMetaInfo(SPWeb web, SPList splist, string defaultComplianceTag, bool blockDelete, bool bSyncToItems, bool blockEdit, DateTime complianceTagWrittenTime, string userEmailAddress)
	{
		if (!web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		int num = 0;
		if (blockDelete)
		{
			num = 1;
		}
		if (blockEdit)
		{
			num |= 4;
		}
		int num2 = 0;
		if (!string.IsNullOrWhiteSpace(userEmailAddress))
		{
			SPPrincipalInfo val = SPUtility.ResolvePrincipal(web, userEmailAddress, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
			if (val == null)
			{
				ULS.SendTraceTag(36444105u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "The email addresss {0} can't be resolved", userEmailAddress);
			}
			if (val != null)
			{
				SPUser val2 = web.EnsureUser(val.LoginName);
				num2 = ((SPMember)val2).ID;
			}
		}
		splist.SetListDefaultComplianceTagInternal(defaultComplianceTag, num, num2, complianceTagWrittenTime, bSyncToItems);
	}

	public static IEnumerable<SourceHoldInfo> GetSourceHoldInfo(Case ediscoveryCase, SourceGroup sourceGroup)
	{
		Dictionary<string, DiscoveryStatus> sourceStatus = new Dictionary<string, DiscoveryStatus>();
		ContentIterator ci = new ContentIterator();
		SPList siList = ediscoveryCase.SourceInstanceList;
		ci.ProcessListItems(siList, GetHoldQuery(siList, sourceGroup.HoldId, shouldThrottle: true), delegate(SPListItem item)
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int id = (int)item[DlcFieldIds.EDiscoverySourceId];
			if (ediscoveryCase.TryGetSourceById(id, out var source2) && !sourceStatus.ContainsKey(source2.ContainerId) && Enum.TryParse<DiscoveryStatus>(item[DlcFieldIds.EDiscoveryPreservationStatus] as string, out DiscoveryStatus result))
			{
				sourceStatus.Add(source2.ContainerId, result);
			}
		}, null);
		foreach (Source source in sourceGroup.Sources)
		{
			DiscoveryStatus status = (DiscoveryStatus)1;
			if (!sourceStatus.TryGetValue(source.ContainerId, out status))
			{
				status = (DiscoveryStatus)1;
			}
			yield return new SourceHoldInfo
			{
				Source = source,
				HoldPreservationStatus = status
			};
		}
	}

	public static ClientContext GetAppClientContext(SPSite site)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		string url = site.Url;
		ClientContext val = new ClientContext(url);
		((ClientRuntimeContext)val).ExecutingWebRequest += delegate(object sndr, WebRequestEventArgs request)
		{
			request.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
			request.WebRequestExecutor.WebRequest.PreAuthenticate = true;
		};
		return val;
	}
}
