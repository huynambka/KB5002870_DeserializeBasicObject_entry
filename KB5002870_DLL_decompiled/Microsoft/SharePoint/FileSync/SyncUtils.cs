using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncUtils
{
	private const int c_majorVersionMacBetaClient = 15;

	private static Dictionary<SecurityResyncReason, Guid> g_resyncKillSwitchMap = new Dictionary<SecurityResyncReason, Guid>
	{
		{
			SecurityResyncReason.SecurityStateTokenMismatch,
			new Guid("7865C103-94F5-4B0A-A15E-4F333F38F909")
		},
		{
			SecurityResyncReason.RoleAssignment,
			new Guid("FE7BC68B-146D-40DD-8230-7279ECF94B8F")
		},
		{
			SecurityResyncReason.RoleAdd,
			new Guid("EED7AD18-6196-4F63-8954-05350C022947")
		},
		{
			SecurityResyncReason.RoleDelete,
			new Guid("EE135FED-94B7-4808-B93B-DF7FA9F9F55B")
		},
		{
			SecurityResyncReason.RoleUpdate,
			new Guid("8F11F3CE-665C-4271-A581-981CBF4B237B")
		},
		{
			SecurityResyncReason.GroupLimitHit,
			new Guid("F7A914BC-E44E-404F-ADD8-34A0958CEAF3")
		},
		{
			SecurityResyncReason.GroupDelete,
			new Guid("3B0617CA-866B-4A48-8BC6-42AAB5275CFE")
		},
		{
			SecurityResyncReason.UserDelete,
			new Guid("B4BF5341-9428-47F6-93BA-3C796AC9CD07")
		},
		{
			SecurityResyncReason.SecurityPolicy,
			new Guid("ED4692DF-DB20-48F4-A31A-F21BDDF2D718")
		},
		{
			SecurityResyncReason.GroupMemberAddDelete,
			new Guid("E85A6014-E92A-4320-8EED-19788BE00CC3")
		},
		{
			SecurityResyncReason.ScopeLimitHit,
			new Guid("E5A8B94D-723A-415A-A6FD-6119B70154F6")
		},
		{
			SecurityResyncReason.ScopeChange,
			new Guid("A3AE341F-8A97-45D3-BC74-49BD5B84B61E")
		},
		{
			SecurityResyncReason.SiteReadOnlyMode,
			new Guid("75893C00-0368-4246-9D2A-3BF00DF0817C")
		}
	};

	private static Dictionary<SecurityResyncReason, uint> g_resyncReasonTagMap = new Dictionary<SecurityResyncReason, uint>
	{
		{
			SecurityResyncReason.None,
			TaggingUtilities.ReserveTag(20009677u)
		},
		{
			SecurityResyncReason.SecurityStateTokenMismatch,
			TaggingUtilities.ReserveTag(20009678u)
		},
		{
			SecurityResyncReason.RoleAssignment,
			TaggingUtilities.ReserveTag(20009679u)
		},
		{
			SecurityResyncReason.RoleAdd,
			TaggingUtilities.ReserveTag(20009680u)
		},
		{
			SecurityResyncReason.RoleDelete,
			TaggingUtilities.ReserveTag(20009681u)
		},
		{
			SecurityResyncReason.RoleUpdate,
			TaggingUtilities.ReserveTag(20009682u)
		},
		{
			SecurityResyncReason.GroupLimitHit,
			TaggingUtilities.ReserveTag(20009683u)
		},
		{
			SecurityResyncReason.GroupDelete,
			TaggingUtilities.ReserveTag(20009684u)
		},
		{
			SecurityResyncReason.UserDelete,
			TaggingUtilities.ReserveTag(20009685u)
		},
		{
			SecurityResyncReason.SecurityPolicy,
			TaggingUtilities.ReserveTag(20009686u)
		},
		{
			SecurityResyncReason.GroupMemberAddDelete,
			TaggingUtilities.ReserveTag(20009687u)
		},
		{
			SecurityResyncReason.ScopeLimitHit,
			TaggingUtilities.ReserveTag(20009688u)
		},
		{
			SecurityResyncReason.ScopeChange,
			TaggingUtilities.ReserveTag(21611171u)
		},
		{
			SecurityResyncReason.SiteReadOnlyMode,
			TaggingUtilities.ReserveTag(23438370u)
		}
	};

	private static Guid s_SuppressNGSCFileModifiedFromLMTUPdateKillSwitch = new Guid("62c0a78c-9b08-4cbc-8151-c1bd317b338f");

	private static Guid s_DisableOfficeMain3370612Fix = new Guid("F4077FC8-78B0-4BF3-99C2-7865339AC73B");

	private static HashSet<string> SpecialFoldersToThrottle = new HashSet<string> { "Music", "Pictures", "Videos", "My Music", "My Pictures", "My Videos" };

	private static Guid s_DisableOfficeMain3418007Fix = new Guid("4ED42926-B4B6-48B3-852E-F8F19B2B5769");

	internal static bool ShouldSuppressNGSCFileModifiedFromLMTUpdate => !SPKillSwitch.IsActivated(s_SuppressNGSCFileModifiedFromLMTUPdateKillSwitch, "5/9/2017", "SNAP_ContentStore_SuppressNGSCFileModifiedAuditEvents");

	private static bool DisableOfficeMain3370612Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3370612Fix, "06/30/2017", "DisableOfficeMain3370612Fix");

	internal static bool EnableViewFieldsOnly
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncViewFieldsOnly);
			}
			return false;
		}
	}

	internal static bool ShouldThrottleSpecialFolderOperations
	{
		get
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)34107))
			{
				return false;
			}
			if (SPFarm.CheckFlag((ServerDebugFlags)34108))
			{
				return true;
			}
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSpecialFolderThrottling);
			}
			return false;
		}
	}

	internal static bool DisableOfficeMain3418007Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3418007Fix, "03/30/2018", "DisableOfficeMain3418007Fix");

	private SyncUtils()
	{
	}

	public static bool CompareETags(string ETag1, string ETag2, string LogText = null)
	{
		bool equal = false;
		bool flag = SPFile.CompareETags(ETag1, ETag2, strict: true, out equal);
		if (LogText == null)
		{
			LogText = "SyncUtils.CompareETags";
		}
		if (!equal)
		{
			ULS.SendTraceTag(5247312u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, LogText + ": ETagMismatch, [{0}] : [{1}]", ETag1, ETag2);
		}
		else
		{
			ULS.SendTraceTag(5572559u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, LogText + ": ETagsMatch, [{0}] : [{1}]", ETag1, ETag2);
		}
		if (!flag)
		{
			ULS.SendTraceTag(5247313u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, LogText + ": Invalid ETags Formats: Valid = [{0}], Match = [{1}], ETag1=[{2}], ETag2=[{3}]", flag, equal, ETag1, ETag2);
		}
		if (flag)
		{
			return equal;
		}
		return false;
	}

	internal static void LogETagExceptionHandler<T>(string LogText, string oldETag, out string newETag, ref T fileSyncObject, Action fn) where T : ISPFileSyncObject
	{
		newETag = string.Empty;
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			fn();
			ULS.SendTraceTag(5572560u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, LogText + " - File Sync Object Operation Succeeded - ETag Transition [{0}] -> [{1}]", oldETag, newETag);
		}
		catch (SPException ex)
		{
			int errorCode = ex.ErrorCode;
			if (errorCode == -2130575305 || errorCode == -2130247161 || errorCode == -2130246326)
			{
				try
				{
					newETag = ((fileSyncObject != null && fileSyncObject.Exists) ? fileSyncObject.ETag : string.Empty);
					ULS.SendTraceTag(5572561u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "LogETagExceptionHandler:" + LogText + "- SPException (" + ToString(ex.ErrorCode) + ") File Sync Object ETagMismatch, [{0}] : ~[{1}]; Time right before: {2}", oldETag, newETag, utcNow);
				}
				catch
				{
				}
			}
			if (!string.IsNullOrEmpty(newETag) && newETag == oldETag)
			{
				throw new SyncException(4022);
			}
			throw;
		}
	}

	internal static SyncItemType GetItemTypeForFSObjType(SPFileSystemObjectType fsObjType)
	{
		return fsObjType switch
		{
			SPFileSystemObjectType.Folder => SyncItemType.Folder, 
			SPFileSystemObjectType.File => SyncItemType.Document, 
			_ => SyncItemType.Unknown, 
		};
	}

	public static DateTime GetUTCDateTimeFromListItem(SPListItem item, string fieldName, bool isAlreadyInUtc)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item[fieldName] != null)
		{
			if (isAlreadyInUtc)
			{
				return new DateTime(((DateTime)item[fieldName]).Ticks, DateTimeKind.Utc);
			}
			DateTime date = new DateTime(((DateTime)item[fieldName]).Ticks, DateTimeKind.Local);
			if (item.Web.CurrentUser != null && item.Web.CurrentUser.RegionalSettings != null)
			{
				return item.Web.CurrentUser.RegionalSettings.TimeZone.LocalTimeToUTC(date);
			}
			return item.Web.RegionalSettings.TimeZone.LocalTimeToUTC(date);
		}
		return DateTime.MinValue;
	}

	internal static int ToInt32(string strValue)
	{
		return Convert.ToInt32(strValue, CultureInfo.InvariantCulture);
	}

	internal static long ToInt64(string strValue)
	{
		return Convert.ToInt64(strValue, CultureInfo.InvariantCulture);
	}

	internal static string ToString(int value, string format = "D")
	{
		return value.ToString(format, CultureInfo.InvariantCulture);
	}

	internal static string ToString(long value, string format = "D")
	{
		return value.ToString(format, CultureInfo.InvariantCulture);
	}

	internal static string ToString(DateTime value, string format = "O")
	{
		return value.ToString(format, CultureInfo.InvariantCulture);
	}

	internal static string ToString(Guid value)
	{
		return value.ToString("D");
	}

	internal static Guid ToGuid(string value, string errorMessage)
	{
		if (!Guid.TryParse(value, out var result))
		{
			ULS.SendTraceTag(4317506u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid Guid format ('{0}')", value);
			throw new SyncArgumentOutOfRangeException(errorMessage);
		}
		return result;
	}

	internal static string NormalizeGuid(string inGuid)
	{
		string result = inGuid;
		if (inGuid == null)
		{
			throw new SyncArgumentNullException("Null Guid");
		}
		if (!Guid.TryParseExact(inGuid, "N", out var result2))
		{
			if (result2 == Guid.Empty)
			{
				ULS.SendTraceTag(5572564u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncUtils.NormalizedGuid: Invalid Guid - {0}", inGuid);
				throw new SyncException("Bad Guid");
			}
			result = Guid.Parse(inGuid).ToString("N");
		}
		return result;
	}

	internal static bool ReadBooleanProperty(SPFile file, string propertyName)
	{
		bool result = false;
		if (file.Properties.ContainsKey(propertyName))
		{
			string text = file.Properties[propertyName] as string;
			try
			{
				if (text != null)
				{
					result = bool.Parse(text);
				}
			}
			catch (FormatException)
			{
			}
		}
		return result;
	}

	internal static string GetUriParameter(UriParameterType uriParameterKey, Dictionary<UriParameterType, string> uriParameters)
	{
		if (uriParameters != null && uriParameters != null && uriParameters.ContainsKey(uriParameterKey))
		{
			return uriParameters[uriParameterKey];
		}
		return null;
	}

	internal static bool Contains(Dictionary<QueryStringType, string> collection, QueryStringType key, string value)
	{
		if (collection != null && collection.ContainsKey(key))
		{
			return string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool Contains(Dictionary<HeaderType, string> collection, HeaderType key, string value)
	{
		if (collection != null && collection.ContainsKey(key))
		{
			return string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool ContainsOne(Dictionary<HeaderType, string> collection, HeaderType key, string[] values)
	{
		if (collection != null && collection.ContainsKey(key))
		{
			string a = collection[key];
			foreach (string b in values)
			{
				if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool MatchesOneHeaderValue(Dictionary<HeaderType, string> headers, HeaderType header, string[] headerValues)
	{
		if (headers != null && headers.ContainsKey(header))
		{
			string[] array = headers[header].Split(';', ',');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			string[] array2 = array;
			foreach (string b in array2)
			{
				foreach (string a in headerValues)
				{
					if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static bool ContainsHeaderValue(Dictionary<HeaderType, string> headers, HeaderType header, string headerValue)
	{
		return MatchesOneHeaderValue(headers, header, new string[1] { headerValue });
	}

	internal static bool ContainsOne(Dictionary<QueryStringType, string> collection, QueryStringType key, string[] values)
	{
		if (collection != null && collection.ContainsKey(key))
		{
			string a = collection[key];
			foreach (string b in values)
			{
				if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool Contains(NameValueCollection collection, string key, string value)
	{
		if (collection != null && collection[key] != null)
		{
			return string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool Contains(WebHeaderCollection collection, string key, string value)
	{
		if (collection != null && collection[key] != null)
		{
			return string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool ContainsOne(NameValueCollection collection, string key, string[] values)
	{
		if (collection != null && collection[key] != null)
		{
			foreach (string b in values)
			{
				if (string.Equals(collection[key], b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool ContainsOne(WebHeaderCollection collection, string key, string[] values)
	{
		if (collection != null && collection[key] != null)
		{
			foreach (string b in values)
			{
				if (string.Equals(collection[key], b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool ContainsKey(NameValueCollection collection, string key)
	{
		if (collection != null)
		{
			string[] allKeys = collection.AllKeys;
			foreach (string b in allKeys)
			{
				if (string.Equals(key, b, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static byte[] GetByteArray(string data)
	{
		byte[] result = null;
		if (!string.IsNullOrWhiteSpace(data))
		{
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			result = aSCIIEncoding.GetBytes(data);
		}
		return result;
	}

	internal static Stream GetMemoryStream(string data)
	{
		return new MemoryStream(GetByteArray(data));
	}

	internal static void LoadXmlDoc(XmlDocument xmlDoc, string xml)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDoc.Load(xmlTextReader);
	}

	internal static void LoadXmlDoc(XmlDocument xmlDoc, Stream xmlStream)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(xmlStream);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDoc.Load(xmlTextReader);
	}

	internal static bool HasChildElement(XmlNode node)
	{
		if (node == null || node.ChildNodes == null)
		{
			return false;
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsElementNode(XmlNode node)
	{
		if (node == null)
		{
			return false;
		}
		return node.NodeType == XmlNodeType.Element;
	}

	internal static XmlElement AddChildElement(XmlDocument xmlDoc, XmlElement parentElem, string childName, string childInnerData = null, bool isInnerXmlData = true)
	{
		XmlElement xmlElement = xmlDoc.CreateElement(childName);
		parentElem.AppendChild(xmlElement);
		SetElementData(xmlElement, childInnerData, isInnerXmlData);
		return xmlElement;
	}

	internal static XmlElement InsertChildBefore(XmlDocument xmlDoc, XmlElement parentElem, string beforeChildName, string newChildName, string newChildInnerData = null, bool isInnerXmlData = true)
	{
		XmlElement xmlElement = xmlDoc.CreateElement(newChildName);
		XmlNode refChild = parentElem.SelectSingleNode(beforeChildName);
		parentElem.InsertBefore(xmlElement, refChild);
		SetElementData(xmlElement, newChildInnerData, isInnerXmlData);
		return xmlElement;
	}

	internal static XmlElement InsertChildAfter(XmlDocument xmlDoc, XmlElement parentElem, string afterChildName, string newChildName, string newChildInnerData = null, bool isInnerXmlData = true)
	{
		XmlElement xmlElement = xmlDoc.CreateElement(newChildName);
		XmlNode refChild = parentElem.SelectSingleNode(afterChildName);
		parentElem.InsertAfter(xmlElement, refChild);
		SetElementData(xmlElement, newChildInnerData, isInnerXmlData);
		return xmlElement;
	}

	internal static string GetElementValue(XmlNode parentElem, string childElemSelector)
	{
		if (parentElem == null || string.IsNullOrWhiteSpace(childElemSelector))
		{
			return null;
		}
		return parentElem.SelectSingleNode(childElemSelector)?.InnerText;
	}

	internal static void SetElementValue(XmlNode parentElem, string childElemSelector, string childElemValue, bool isRemoveEmptyElement = true)
	{
		XmlNode xmlNode = parentElem.SelectSingleNode(childElemSelector);
		if (xmlNode == null)
		{
			throw new SyncServerException("Xml element not found: " + parentElem.Name + "/" + childElemSelector);
		}
		if (!string.IsNullOrEmpty(childElemValue))
		{
			xmlNode.InnerText = childElemValue;
		}
		else if (isRemoveEmptyElement)
		{
			XmlNode parentNode = xmlNode.ParentNode;
			parentNode.RemoveChild(xmlNode);
		}
	}

	private static void SetElementData(XmlNode elem, string elemData, bool isInnerXmlData)
	{
		if (!string.IsNullOrWhiteSpace(elemData))
		{
			if (isInnerXmlData)
			{
				elem.InnerXml = elemData;
			}
			else
			{
				elem.InnerText = elemData;
			}
		}
	}

	internal static void UpdateTimestamps(ISPFileSyncObject fileSyncObject, DateTime dateModifiedOnClient, DateTime dateCreatedOnClient, string eTagBefore, Guid originatorId, out string eTagAfter)
	{
		bool updateNoVersion = true;
		fileSyncObject.SetProperty("vti_timelastmodified", dateModifiedOnClient);
		if (dateCreatedOnClient != DateTime.MinValue)
		{
			fileSyncObject.SetProperty("vti_timecreated", dateCreatedOnClient);
		}
		fileSyncObject.Update(eTagBefore, originatorId, updateNoVersion, dateCreatedOnClient != DateTime.MinValue, out eTagAfter);
	}

	internal static string GetQuotaStateStringValue(QuotaState quotaState)
	{
		string text = "Unknown";
		switch (quotaState)
		{
		case QuotaState.Exceeded:
			text = "Exceeded";
			break;
		case QuotaState.Nearing:
			text = "Nearing";
			break;
		case QuotaState.Normal:
			text = "Normal";
			break;
		case QuotaState.Unknown:
			text = "Unknown";
			break;
		case QuotaState.NotSet:
			text = null;
			ULS.SendTraceTag(6094977u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncXmlBuild.GetQuotaStateStringValue: response: quota state is not set.");
			break;
		default:
			ULS.SendTraceTag(6094978u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncXmlBuild.GetQuotaStateStringValue: response: invalid quota state. quotaState: {0}", quotaState);
			throw new ClientSyncInternalServerErrorException("SyncXmlBuild: invalid quota state.");
		}
		return text;
	}

	internal static KeyValuePair<string, string>? ModifierIdentityFromOriginatorId(Guid originatorId)
	{
		if (originatorId == Guid.Empty)
		{
			return null;
		}
		return new KeyValuePair<string, string>("SkyDriveSync", originatorId.ToString("d"));
	}

	internal static Guid OriginatorIdFromModifierIdentity(KeyValuePair<string, string>? modifierIdentity)
	{
		Guid result = Guid.Empty;
		if (!modifierIdentity.HasValue)
		{
			ULS.SendTraceTag(8390727u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "modifierIdentity is null");
			return Guid.Empty;
		}
		if (modifierIdentity.Value.Key == null)
		{
			ULS.SendTraceTag(8390728u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Unexpected modifierIdentity.Key is null");
			return Guid.Empty;
		}
		if (!string.Equals("SkyDriveSync", modifierIdentity.Value.Key, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(8390729u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Unexpected modifierIdentity.Key == {0}", modifierIdentity.Value.Key);
			return Guid.Empty;
		}
		if (modifierIdentity.Value.Value == null)
		{
			ULS.SendTraceTag(8390730u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "modifierIdentity.Key != null but modifierIdentity.Value == null; key = {0}", modifierIdentity.Value.Key);
			return Guid.Empty;
		}
		if (!Guid.TryParse(modifierIdentity.Value.Value, out result))
		{
			ULS.SendTraceTag(8390731u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "modifierIdentity.Key is expected ({0}) but modifierIdentity.Value is non-guid; value = {1}", modifierIdentity.Value.Key, modifierIdentity.Value.Value);
			return Guid.Empty;
		}
		return result;
	}

	internal static bool IsMacBetaClient(Version userAgentVersion, SyncUserAgentType userAgentType)
	{
		bool result = false;
		if (userAgentVersion != null && userAgentVersion.Major == 15 && userAgentType == SyncUserAgentType.SkyDriveSyncMacOS)
		{
			result = true;
		}
		return result;
	}

	internal static bool EnableListSchemaVersionCheck(SPList list)
	{
		if (list.ParentWeb.Site.ContentDatabase.SupportsListSchemaVersion && list.ParentWeb.ParserEnabled)
		{
			return !list.ParserDisabled;
		}
		return false;
	}

	internal static WriteStatus GetItemExistsStatus(CrudProcessor.RequestContext requestContext)
	{
		WriteStatus result = WriteStatus.ItemAlreadyExists;
		if (requestContext.List != null)
		{
			string empty = string.Empty;
			result = GetItemExistsStatus(parentResourceId: (!requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename) && !requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove)) ? requestContext.ParentResourceID : ResourceIdFromSPFolder(requestContext.ParentFolder), syncRequestContext: requestContext.SyncRequestContext, web: requestContext.List.ParentWeb, relationshipName: requestContext.RelationshipName);
		}
		return result;
	}

	internal static WriteStatus GetItemExistsStatus(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName)
	{
		WriteStatus writeStatus = WriteStatus.ItemAlreadyExists;
		if (syncRequestContext != null && !syncRequestContext.IsMacBetaClient)
		{
			try
			{
				SPFolder parentFolder = SPFileSyncObjectHelper.GetParentFolder(web, ToGuid(parentResourceId, "GetItemExistsStatus.parentResourceId"));
				SPResourcePath path = SPUrlUtility.CombineUrl(parentFolder.ServerRelativePath, relationshipName);
				SPListItem listItem = web.GetListItem(path);
				if (listItem == null)
				{
					writeStatus = WriteStatus.FileAlreadyExists;
				}
				if (writeStatus == WriteStatus.FileAlreadyExists)
				{
					ULS.SendTraceTag(18372803u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Pre-existing file/folder is a not a list item.");
				}
			}
			catch (ArgumentException)
			{
				writeStatus = WriteStatus.AccessDenied;
				ULS.SendTraceTag(22082715u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "User does not have permission to the pre-existing item.");
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18372804u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncUtils.GetItemExistsStatus - Exception caught: {0}", ex2);
			}
		}
		return writeStatus;
	}

	internal static Guid DeviceIdFromSyncRequestHeaders(SyncRequestContext syncRequestContext)
	{
		string value = string.Empty;
		if (syncRequestContext != null && syncRequestContext.Headers.TryGetValue(HeaderType.XRequestStats, out value))
		{
			char[] separator = new char[1] { ';' };
			string[] array = value.Split(separator);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.StartsWith("did=", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(text.Substring("did=".Length), out var result))
				{
					return result;
				}
			}
		}
		return Guid.Empty;
	}

	internal static string ResourceIdFromSPFile(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		return ResourceIdFromUniqueId(file.UniqueId);
	}

	internal static string ResourceIdFromSPFolder(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		return ResourceIdFromUniqueId(folder.UniqueId);
	}

	internal static SPFile SPFileFromResourceId(SPWeb web, string resourceId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetFile(UniqueIdFromResourceId(resourceId));
	}

	internal static SPFolder SPFolderFromResourceId(SPWeb web, string resourceId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetFolder(UniqueIdFromResourceId(resourceId));
	}

	internal static Guid UniqueIdFromResourceId(string resourceId)
	{
		return Guid.ParseExact(resourceId, "n");
	}

	internal static string ResourceIdFromUniqueId(Guid id)
	{
		return id.ToString("n");
	}

	internal static void ThrowResyncExceptionOrLog(SecurityResyncReason reason, string message)
	{
		if (SPKillSwitch.IsActivated(g_resyncKillSwitchMap[reason], "02/19/2017", "SecurityResyncKillswitch"))
		{
			ULS.SendTraceTag(19673550u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Security resync exception suppressed by the kill switch - Reason: {0} Message: {1}", reason, message);
			return;
		}
		throw new SyncUnableToProcessQueryResultsException(3042, message, reason);
	}

	internal static uint GetResyncReasonTag(SecurityResyncReason reason)
	{
		return g_resyncReasonTagMap[reason];
	}

	internal static void ValidateCheckOutState(SPFile file, string caller)
	{
		if (file.CheckedOutByUser != null && file.Web.CurrentUser.ID != file.CheckedOutByUser.ID)
		{
			ULS.SendTraceTag(22619739u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "{0} - Document is checked out by another user. FileId[{1}], CheckedOutByUserId[{2}] CurrentUserId[{3}]", caller, file.UniqueId, file.CheckedOutByUser.ID, file.Web.CurrentUser.ID);
			throw new SyncException(3033, caller);
		}
	}

	internal static bool IsOneNoteFile(SPResourcePath path)
	{
		string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(path));
		if (extension != null && (extension.Equals(".one", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onetoc", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onetoc2", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onepkg", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	internal static bool IsWBXFile(SPResourcePath path)
	{
		string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(path));
		if (extension != null && extension.Equals(".wbx", StringComparison.OrdinalIgnoreCase))
		{
			return !DisableOfficeMain3370612Fix;
		}
		return false;
	}

	internal static int? GetErrorHandlingHint()
	{
		int? result = null;
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			try
			{
				result = SPContext.Current.Web.Request.GetErrorHandlingHint();
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36491873u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "GetErrorHandlingHint - Exception while retrieving hint {0}", ex);
			}
		}
		return result;
	}

	internal static void SetErrorHandlingHint(int hint)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			try
			{
				SPContext.Current.Web.Request.SetErrorHandlingHint(hint);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36491874u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SetErrorHandlingHint - Exception while setting hint {0}", ex);
			}
		}
	}

	internal static bool IsSpecialFolderToThrottle(string name)
	{
		return SpecialFoldersToThrottle.Contains(name);
	}
}
