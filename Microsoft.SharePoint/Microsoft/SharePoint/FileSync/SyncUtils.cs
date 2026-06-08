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

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200339F RID: 13215
	internal class SyncUtils
	{
		// Token: 0x0601EEF4 RID: 126708 RVA: 0x00AAA0DD File Offset: 0x00AA82DD
		private SyncUtils()
		{
		}

		// Token: 0x0601EEF5 RID: 126709 RVA: 0x00AAA0E8 File Offset: 0x00AA82E8
		public static bool CompareETags(string ETag1, string ETag2, string LogText = null)
		{
			bool flag = false;
			bool flag2 = SPFile.CompareETags(ETag1, ETag2, true, out flag);
			if (LogText == null)
			{
				LogText = "SyncUtils.CompareETags";
			}
			if (!flag)
			{
				ULS.SendTraceTag(5247312U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, LogText + ": ETagMismatch, [{0}] : [{1}]", new object[] { ETag1, ETag2 });
			}
			else
			{
				ULS.SendTraceTag(5572559U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, LogText + ": ETagsMatch, [{0}] : [{1}]", new object[] { ETag1, ETag2 });
			}
			if (!flag2)
			{
				ULS.SendTraceTag(5247313U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, LogText + ": Invalid ETags Formats: Valid = [{0}], Match = [{1}], ETag1=[{2}], ETag2=[{3}]", new object[] { flag2, flag, ETag1, ETag2 });
			}
			return flag2 && flag;
		}

		// Token: 0x0601EEF6 RID: 126710 RVA: 0x00AAA1B8 File Offset: 0x00AA83B8
		internal static void LogETagExceptionHandler<T>(string LogText, string oldETag, out string newETag, ref T fileSyncObject, Action fn) where T : ISPFileSyncObject
		{
			newETag = string.Empty;
			DateTime utcNow = DateTime.UtcNow;
			try
			{
				fn();
				ULS.SendTraceTag(5572560U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, LogText + " - File Sync Object Operation Succeeded - ETag Transition [{0}] -> [{1}]", new object[] { oldETag, newETag });
			}
			catch (SPException ex)
			{
				int errorCode = ex.ErrorCode;
				if (errorCode != -2130575305 && errorCode != -2130247161)
				{
					if (errorCode != -2130246326)
					{
						goto IL_0111;
					}
				}
				try
				{
					newETag = ((fileSyncObject != null && fileSyncObject.Exists) ? fileSyncObject.ETag : string.Empty);
					ULS.SendTraceTag(5572561U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, string.Concat(new string[]
					{
						"LogETagExceptionHandler:",
						LogText,
						"- SPException (",
						SyncUtils.ToString(ex.ErrorCode, "D"),
						") File Sync Object ETagMismatch, [{0}] : ~[{1}]; Time right before: {2}"
					}), new object[] { oldETag, newETag, utcNow });
				}
				catch
				{
				}
				IL_0111:
				if (!string.IsNullOrEmpty(newETag) && newETag == oldETag)
				{
					throw new SyncException(4022);
				}
				throw;
			}
		}

		// Token: 0x0601EEF7 RID: 126711 RVA: 0x00AAA314 File Offset: 0x00AA8514
		internal static SyncItemType GetItemTypeForFSObjType(SPFileSystemObjectType fsObjType)
		{
			switch (fsObjType)
			{
			case SPFileSystemObjectType.File:
				return SyncItemType.Document;
			case SPFileSystemObjectType.Folder:
				return SyncItemType.Folder;
			default:
				return SyncItemType.Unknown;
			}
		}

		// Token: 0x0601EEF8 RID: 126712 RVA: 0x00AAA338 File Offset: 0x00AA8538
		public static DateTime GetUTCDateTimeFromListItem(SPListItem item, string fieldName, bool isAlreadyInUtc)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (item[fieldName] == null)
			{
				return DateTime.MinValue;
			}
			if (isAlreadyInUtc)
			{
				return new DateTime(((DateTime)item[fieldName]).Ticks, DateTimeKind.Utc);
			}
			DateTime dateTime = new DateTime(((DateTime)item[fieldName]).Ticks, DateTimeKind.Local);
			if (item.Web.CurrentUser != null && item.Web.CurrentUser.RegionalSettings != null)
			{
				return item.Web.CurrentUser.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			return item.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
		}

		// Token: 0x0601EEF9 RID: 126713 RVA: 0x00AAA3F0 File Offset: 0x00AA85F0
		internal static int ToInt32(string strValue)
		{
			return Convert.ToInt32(strValue, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601EEFA RID: 126714 RVA: 0x00AAA3FD File Offset: 0x00AA85FD
		internal static long ToInt64(string strValue)
		{
			return Convert.ToInt64(strValue, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601EEFB RID: 126715 RVA: 0x00AAA40A File Offset: 0x00AA860A
		internal static string ToString(int value, string format = "D")
		{
			return value.ToString(format, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601EEFC RID: 126716 RVA: 0x00AAA419 File Offset: 0x00AA8619
		internal static string ToString(long value, string format = "D")
		{
			return value.ToString(format, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601EEFD RID: 126717 RVA: 0x00AAA428 File Offset: 0x00AA8628
		internal static string ToString(DateTime value, string format = "O")
		{
			return value.ToString(format, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601EEFE RID: 126718 RVA: 0x00AAA437 File Offset: 0x00AA8637
		internal static string ToString(Guid value)
		{
			return value.ToString("D");
		}

		// Token: 0x0601EEFF RID: 126719 RVA: 0x00AAA448 File Offset: 0x00AA8648
		internal static Guid ToGuid(string value, string errorMessage)
		{
			Guid guid;
			if (!Guid.TryParse(value, out guid))
			{
				ULS.SendTraceTag(4317506U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Invalid Guid format ('{0}')", new object[] { value });
				throw new SyncArgumentOutOfRangeException(errorMessage);
			}
			return guid;
		}

		// Token: 0x0601EF00 RID: 126720 RVA: 0x00AAA48C File Offset: 0x00AA868C
		internal static string NormalizeGuid(string inGuid)
		{
			string text = inGuid;
			if (inGuid == null)
			{
				throw new SyncArgumentNullException("Null Guid");
			}
			Guid guid;
			if (!Guid.TryParseExact(inGuid, "N", out guid))
			{
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(5572564U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncUtils.NormalizedGuid: Invalid Guid - {0}", new object[] { inGuid });
					throw new SyncException("Bad Guid");
				}
				text = Guid.Parse(inGuid).ToString("N");
			}
			return text;
		}

		// Token: 0x0601EF01 RID: 126721 RVA: 0x00AAA508 File Offset: 0x00AA8708
		internal static bool ReadBooleanProperty(SPFile file, string propertyName)
		{
			bool flag = false;
			if (file.Properties.ContainsKey(propertyName))
			{
				string text = file.Properties[propertyName] as string;
				try
				{
					if (text != null)
					{
						flag = bool.Parse(text);
					}
				}
				catch (FormatException)
				{
				}
			}
			return flag;
		}

		// Token: 0x0601EF02 RID: 126722 RVA: 0x00AAA558 File Offset: 0x00AA8758
		internal static string GetUriParameter(UriParameterType uriParameterKey, Dictionary<UriParameterType, string> uriParameters)
		{
			if (uriParameters != null && uriParameters != null && uriParameters.ContainsKey(uriParameterKey))
			{
				return uriParameters[uriParameterKey];
			}
			return null;
		}

		// Token: 0x0601EF03 RID: 126723 RVA: 0x00AAA572 File Offset: 0x00AA8772
		internal static bool Contains(Dictionary<QueryStringType, string> collection, QueryStringType key, string value)
		{
			return collection != null && collection.ContainsKey(key) && string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601EF04 RID: 126724 RVA: 0x00AAA590 File Offset: 0x00AA8790
		internal static bool Contains(Dictionary<HeaderType, string> collection, HeaderType key, string value)
		{
			return collection != null && collection.ContainsKey(key) && string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601EF05 RID: 126725 RVA: 0x00AAA5B0 File Offset: 0x00AA87B0
		internal static bool ContainsOne(Dictionary<HeaderType, string> collection, HeaderType key, string[] values)
		{
			if (collection != null && collection.ContainsKey(key))
			{
				string text = collection[key];
				foreach (string text2 in values)
				{
					if (string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF06 RID: 126726 RVA: 0x00AAA5FC File Offset: 0x00AA87FC
		internal static bool MatchesOneHeaderValue(Dictionary<HeaderType, string> headers, HeaderType header, string[] headerValues)
		{
			if (headers != null && headers.ContainsKey(header))
			{
				string[] array = headers[header].Split(new char[] { ';', ',' });
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = array[i].Trim();
				}
				foreach (string text in array)
				{
					foreach (string text2 in headerValues)
					{
						if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF07 RID: 126727 RVA: 0x00AAA6A4 File Offset: 0x00AA88A4
		internal static bool ContainsHeaderValue(Dictionary<HeaderType, string> headers, HeaderType header, string headerValue)
		{
			return SyncUtils.MatchesOneHeaderValue(headers, header, new string[] { headerValue });
		}

		// Token: 0x0601EF08 RID: 126728 RVA: 0x00AAA6C4 File Offset: 0x00AA88C4
		internal static bool ContainsOne(Dictionary<QueryStringType, string> collection, QueryStringType key, string[] values)
		{
			if (collection != null && collection.ContainsKey(key))
			{
				string text = collection[key];
				foreach (string text2 in values)
				{
					if (string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF09 RID: 126729 RVA: 0x00AAA70F File Offset: 0x00AA890F
		internal static bool Contains(NameValueCollection collection, string key, string value)
		{
			return collection != null && collection[key] != null && string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601EF0A RID: 126730 RVA: 0x00AAA72D File Offset: 0x00AA892D
		internal static bool Contains(WebHeaderCollection collection, string key, string value)
		{
			return collection != null && collection[key] != null && string.Equals(collection[key], value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601EF0B RID: 126731 RVA: 0x00AAA74C File Offset: 0x00AA894C
		internal static bool ContainsOne(NameValueCollection collection, string key, string[] values)
		{
			if (collection != null && collection[key] != null)
			{
				foreach (string text in values)
				{
					if (string.Equals(collection[key], text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF0C RID: 126732 RVA: 0x00AAA790 File Offset: 0x00AA8990
		internal static bool ContainsOne(WebHeaderCollection collection, string key, string[] values)
		{
			if (collection != null && collection[key] != null)
			{
				foreach (string text in values)
				{
					if (string.Equals(collection[key], text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF0D RID: 126733 RVA: 0x00AAA7D4 File Offset: 0x00AA89D4
		internal static bool ContainsKey(NameValueCollection collection, string key)
		{
			if (collection != null)
			{
				foreach (string text in collection.AllKeys)
				{
					if (string.Equals(key, text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0601EF0E RID: 126734 RVA: 0x00AAA810 File Offset: 0x00AA8A10
		internal static byte[] GetByteArray(string data)
		{
			byte[] array = null;
			if (!string.IsNullOrWhiteSpace(data))
			{
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				array = asciiencoding.GetBytes(data);
			}
			return array;
		}

		// Token: 0x0601EF0F RID: 126735 RVA: 0x00AAA836 File Offset: 0x00AA8A36
		internal static Stream GetMemoryStream(string data)
		{
			return new MemoryStream(SyncUtils.GetByteArray(data));
		}

		// Token: 0x0601EF10 RID: 126736 RVA: 0x00AAA844 File Offset: 0x00AA8A44
		internal static void LoadXmlDoc(XmlDocument xmlDoc, string xml)
		{
			xmlDoc.Load(new XmlTextReader(new StringReader(xml))
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x0601EF11 RID: 126737 RVA: 0x00AAA86C File Offset: 0x00AA8A6C
		internal static void LoadXmlDoc(XmlDocument xmlDoc, Stream xmlStream)
		{
			xmlDoc.Load(new XmlTextReader(xmlStream)
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x0601EF12 RID: 126738 RVA: 0x00AAA890 File Offset: 0x00AA8A90
		internal static bool HasChildElement(XmlNode node)
		{
			if (node == null || node.ChildNodes == null)
			{
				return false;
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601EF13 RID: 126739 RVA: 0x00AAA900 File Offset: 0x00AA8B00
		internal static bool IsElementNode(XmlNode node)
		{
			return node != null && node.NodeType == XmlNodeType.Element;
		}

		// Token: 0x0601EF14 RID: 126740 RVA: 0x00AAA910 File Offset: 0x00AA8B10
		internal static XmlElement AddChildElement(XmlDocument xmlDoc, XmlElement parentElem, string childName, string childInnerData = null, bool isInnerXmlData = true)
		{
			XmlElement xmlElement = xmlDoc.CreateElement(childName);
			parentElem.AppendChild(xmlElement);
			SyncUtils.SetElementData(xmlElement, childInnerData, isInnerXmlData);
			return xmlElement;
		}

		// Token: 0x0601EF15 RID: 126741 RVA: 0x00AAA938 File Offset: 0x00AA8B38
		internal static XmlElement InsertChildBefore(XmlDocument xmlDoc, XmlElement parentElem, string beforeChildName, string newChildName, string newChildInnerData = null, bool isInnerXmlData = true)
		{
			XmlElement xmlElement = xmlDoc.CreateElement(newChildName);
			XmlNode xmlNode = parentElem.SelectSingleNode(beforeChildName);
			parentElem.InsertBefore(xmlElement, xmlNode);
			SyncUtils.SetElementData(xmlElement, newChildInnerData, isInnerXmlData);
			return xmlElement;
		}

		// Token: 0x0601EF16 RID: 126742 RVA: 0x00AAA96C File Offset: 0x00AA8B6C
		internal static XmlElement InsertChildAfter(XmlDocument xmlDoc, XmlElement parentElem, string afterChildName, string newChildName, string newChildInnerData = null, bool isInnerXmlData = true)
		{
			XmlElement xmlElement = xmlDoc.CreateElement(newChildName);
			XmlNode xmlNode = parentElem.SelectSingleNode(afterChildName);
			parentElem.InsertAfter(xmlElement, xmlNode);
			SyncUtils.SetElementData(xmlElement, newChildInnerData, isInnerXmlData);
			return xmlElement;
		}

		// Token: 0x0601EF17 RID: 126743 RVA: 0x00AAA9A0 File Offset: 0x00AA8BA0
		internal static string GetElementValue(XmlNode parentElem, string childElemSelector)
		{
			if (parentElem == null || string.IsNullOrWhiteSpace(childElemSelector))
			{
				return null;
			}
			XmlNode xmlNode = parentElem.SelectSingleNode(childElemSelector);
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x0601EF18 RID: 126744 RVA: 0x00AAA9D0 File Offset: 0x00AA8BD0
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
				return;
			}
			if (isRemoveEmptyElement)
			{
				XmlNode parentNode = xmlNode.ParentNode;
				parentNode.RemoveChild(xmlNode);
			}
		}

		// Token: 0x0601EF19 RID: 126745 RVA: 0x00AAAA26 File Offset: 0x00AA8C26
		private static void SetElementData(XmlNode elem, string elemData, bool isInnerXmlData)
		{
			if (!string.IsNullOrWhiteSpace(elemData))
			{
				if (isInnerXmlData)
				{
					elem.InnerXml = elemData;
					return;
				}
				elem.InnerText = elemData;
			}
		}

		// Token: 0x0601EF1A RID: 126746 RVA: 0x00AAAA44 File Offset: 0x00AA8C44
		internal static void UpdateTimestamps(ISPFileSyncObject fileSyncObject, DateTime dateModifiedOnClient, DateTime dateCreatedOnClient, string eTagBefore, Guid originatorId, out string eTagAfter)
		{
			bool flag = true;
			fileSyncObject.SetProperty("vti_timelastmodified", dateModifiedOnClient);
			if (dateCreatedOnClient != DateTime.MinValue)
			{
				fileSyncObject.SetProperty("vti_timecreated", dateCreatedOnClient);
			}
			fileSyncObject.Update(eTagBefore, originatorId, flag, dateCreatedOnClient != DateTime.MinValue, out eTagAfter);
		}

		// Token: 0x0601EF1B RID: 126747 RVA: 0x00AAAA9C File Offset: 0x00AA8C9C
		internal static string GetQuotaStateStringValue(QuotaState quotaState)
		{
			string text;
			switch (quotaState)
			{
			case QuotaState.NotSet:
				text = null;
				ULS.SendTraceTag(6094977U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncXmlBuild.GetQuotaStateStringValue: response: quota state is not set.");
				break;
			case QuotaState.Normal:
				text = "Normal";
				break;
			case QuotaState.Nearing:
				text = "Nearing";
				break;
			case QuotaState.Exceeded:
				text = "Exceeded";
				break;
			case QuotaState.Unknown:
				text = "Unknown";
				break;
			default:
				ULS.SendTraceTag(6094978U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncXmlBuild.GetQuotaStateStringValue: response: invalid quota state. quotaState: {0}", new object[] { quotaState });
				throw new ClientSyncInternalServerErrorException("SyncXmlBuild: invalid quota state.");
			}
			return text;
		}

		// Token: 0x0601EF1C RID: 126748 RVA: 0x00AAAB3C File Offset: 0x00AA8D3C
		internal static KeyValuePair<string, string>? ModifierIdentityFromOriginatorId(Guid originatorId)
		{
			if (originatorId == Guid.Empty)
			{
				return null;
			}
			return new KeyValuePair<string, string>?(new KeyValuePair<string, string>("SkyDriveSync", originatorId.ToString("d")));
		}

		// Token: 0x0601EF1D RID: 126749 RVA: 0x00AAAB7C File Offset: 0x00AA8D7C
		internal static Guid OriginatorIdFromModifierIdentity(KeyValuePair<string, string>? modifierIdentity)
		{
			Guid empty = Guid.Empty;
			if (modifierIdentity == null)
			{
				ULS.SendTraceTag(8390727U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "modifierIdentity is null");
				return Guid.Empty;
			}
			if (modifierIdentity.Value.Key == null)
			{
				ULS.SendTraceTag(8390728U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Unexpected modifierIdentity.Key is null");
				return Guid.Empty;
			}
			if (!string.Equals("SkyDriveSync", modifierIdentity.Value.Key, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(8390729U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Unexpected modifierIdentity.Key == {0}", new object[] { modifierIdentity.Value.Key });
				return Guid.Empty;
			}
			if (modifierIdentity.Value.Value == null)
			{
				ULS.SendTraceTag(8390730U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "modifierIdentity.Key != null but modifierIdentity.Value == null; key = {0}", new object[] { modifierIdentity.Value.Key });
				return Guid.Empty;
			}
			if (!Guid.TryParse(modifierIdentity.Value.Value, out empty))
			{
				ULS.SendTraceTag(8390731U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "modifierIdentity.Key is expected ({0}) but modifierIdentity.Value is non-guid; value = {1}", new object[]
				{
					modifierIdentity.Value.Key,
					modifierIdentity.Value.Value
				});
				return Guid.Empty;
			}
			return empty;
		}

		// Token: 0x0601EF1E RID: 126750 RVA: 0x00AAACEC File Offset: 0x00AA8EEC
		internal static bool IsMacBetaClient(Version userAgentVersion, SyncUserAgentType userAgentType)
		{
			bool flag = false;
			if (userAgentVersion != null && userAgentVersion.Major == 15 && userAgentType == SyncUserAgentType.SkyDriveSyncMacOS)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601EF1F RID: 126751 RVA: 0x00AAAD15 File Offset: 0x00AA8F15
		internal static bool EnableListSchemaVersionCheck(SPList list)
		{
			return list.ParentWeb.Site.ContentDatabase.SupportsListSchemaVersion && list.ParentWeb.ParserEnabled && !list.ParserDisabled;
		}

		// Token: 0x0601EF20 RID: 126752 RVA: 0x00AAAD48 File Offset: 0x00AA8F48
		internal static WriteStatus GetItemExistsStatus(CrudProcessor.RequestContext requestContext)
		{
			WriteStatus writeStatus = WriteStatus.ItemAlreadyExists;
			if (requestContext.List != null)
			{
				string text = string.Empty;
				if (requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename) || requestContext.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove))
				{
					text = SyncUtils.ResourceIdFromSPFolder(requestContext.ParentFolder);
				}
				else
				{
					text = requestContext.ParentResourceID;
				}
				writeStatus = SyncUtils.GetItemExistsStatus(requestContext.SyncRequestContext, requestContext.List.ParentWeb, text, requestContext.RelationshipName);
			}
			return writeStatus;
		}

		// Token: 0x0601EF21 RID: 126753 RVA: 0x00AAADCC File Offset: 0x00AA8FCC
		internal static WriteStatus GetItemExistsStatus(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName)
		{
			WriteStatus writeStatus = WriteStatus.ItemAlreadyExists;
			if (syncRequestContext != null && !syncRequestContext.IsMacBetaClient)
			{
				try
				{
					SPFolder parentFolder = SPFileSyncObjectHelper.GetParentFolder(web, SyncUtils.ToGuid(parentResourceId, "GetItemExistsStatus.parentResourceId"));
					SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(parentFolder.ServerRelativePath, relationshipName);
					if (web.GetListItem(spresourcePath) == null)
					{
						writeStatus = WriteStatus.FileAlreadyExists;
					}
					if (writeStatus == WriteStatus.FileAlreadyExists)
					{
						ULS.SendTraceTag(18372803U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Pre-existing file/folder is a not a list item.");
					}
				}
				catch (ArgumentException)
				{
					writeStatus = WriteStatus.AccessDenied;
					ULS.SendTraceTag(22082715U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "User does not have permission to the pre-existing item.");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18372804U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncUtils.GetItemExistsStatus - Exception caught: {0}", new object[] { ex });
				}
			}
			return writeStatus;
		}

		// Token: 0x0601EF22 RID: 126754 RVA: 0x00AAAE98 File Offset: 0x00AA9098
		internal static Guid DeviceIdFromSyncRequestHeaders(SyncRequestContext syncRequestContext)
		{
			string empty = string.Empty;
			if (syncRequestContext != null && syncRequestContext.Headers.TryGetValue(HeaderType.XRequestStats, out empty))
			{
				char[] array = new char[] { ';' };
				string[] array2 = empty.Split(array);
				foreach (string text in array2)
				{
					Guid guid;
					if (text.StartsWith("did=", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(text.Substring("did=".Length), out guid))
					{
						return guid;
					}
				}
			}
			return Guid.Empty;
		}

		// Token: 0x0601EF23 RID: 126755 RVA: 0x00AAAF2B File Offset: 0x00AA912B
		internal static string ResourceIdFromSPFile(SPFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			return SyncUtils.ResourceIdFromUniqueId(file.UniqueId);
		}

		// Token: 0x0601EF24 RID: 126756 RVA: 0x00AAAF46 File Offset: 0x00AA9146
		internal static string ResourceIdFromSPFolder(SPFolder folder)
		{
			if (folder == null)
			{
				throw new ArgumentNullException("folder");
			}
			return SyncUtils.ResourceIdFromUniqueId(folder.UniqueId);
		}

		// Token: 0x0601EF25 RID: 126757 RVA: 0x00AAAF61 File Offset: 0x00AA9161
		internal static SPFile SPFileFromResourceId(SPWeb web, string resourceId)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.GetFile(SyncUtils.UniqueIdFromResourceId(resourceId));
		}

		// Token: 0x0601EF26 RID: 126758 RVA: 0x00AAAF7D File Offset: 0x00AA917D
		internal static SPFolder SPFolderFromResourceId(SPWeb web, string resourceId)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.GetFolder(SyncUtils.UniqueIdFromResourceId(resourceId));
		}

		// Token: 0x0601EF27 RID: 126759 RVA: 0x00AAAF99 File Offset: 0x00AA9199
		internal static Guid UniqueIdFromResourceId(string resourceId)
		{
			return Guid.ParseExact(resourceId, "n");
		}

		// Token: 0x0601EF28 RID: 126760 RVA: 0x00AAAFA6 File Offset: 0x00AA91A6
		internal static string ResourceIdFromUniqueId(Guid id)
		{
			return id.ToString("n");
		}

		// Token: 0x0601EF29 RID: 126761 RVA: 0x00AAAFB4 File Offset: 0x00AA91B4
		internal static void ThrowResyncExceptionOrLog(SecurityResyncReason reason, string message)
		{
			if (SPKillSwitch.IsActivated(SyncUtils.g_resyncKillSwitchMap[reason], "02/19/2017", "SecurityResyncKillswitch"))
			{
				ULS.SendTraceTag(19673550U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Security resync exception suppressed by the kill switch - Reason: {0} Message: {1}", new object[] { reason, message });
				return;
			}
			throw new SyncUnableToProcessQueryResultsException(3042, message, reason);
		}

		// Token: 0x0601EF2A RID: 126762 RVA: 0x00AAB015 File Offset: 0x00AA9215
		internal static uint GetResyncReasonTag(SecurityResyncReason reason)
		{
			return SyncUtils.g_resyncReasonTagMap[reason];
		}

		// Token: 0x0601EF2B RID: 126763 RVA: 0x00AAB024 File Offset: 0x00AA9224
		internal static void ValidateCheckOutState(SPFile file, string caller)
		{
			if (file.CheckedOutByUser != null && file.Web.CurrentUser.ID != file.CheckedOutByUser.ID)
			{
				ULS.SendTraceTag(22619739U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "{0} - Document is checked out by another user. FileId[{1}], CheckedOutByUserId[{2}] CurrentUserId[{3}]", new object[]
				{
					caller,
					file.UniqueId,
					file.CheckedOutByUser.ID,
					file.Web.CurrentUser.ID
				});
				throw new SyncException(3033, caller);
			}
		}

		// Token: 0x17009FE7 RID: 40935
		// (get) Token: 0x0601EF2C RID: 126764 RVA: 0x00AAB0C0 File Offset: 0x00AA92C0
		internal static bool ShouldSuppressNGSCFileModifiedFromLMTUpdate
		{
			get
			{
				return !SPKillSwitch.IsActivated(SyncUtils.s_SuppressNGSCFileModifiedFromLMTUPdateKillSwitch, "5/9/2017", "SNAP_ContentStore_SuppressNGSCFileModifiedAuditEvents");
			}
		}

		// Token: 0x0601EF2D RID: 126765 RVA: 0x00AAB0DC File Offset: 0x00AA92DC
		internal static bool IsOneNoteFile(SPResourcePath path)
		{
			string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(path));
			return extension != null && (extension.Equals(".one", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onetoc", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onetoc2", StringComparison.OrdinalIgnoreCase) || extension.Equals(".onepkg", StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0601EF2E RID: 126766 RVA: 0x00AAB134 File Offset: 0x00AA9334
		internal static bool IsWBXFile(SPResourcePath path)
		{
			string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(path));
			return extension != null && extension.Equals(".wbx", StringComparison.OrdinalIgnoreCase) && !SyncUtils.DisableOfficeMain3370612Fix;
		}

		// Token: 0x17009FE8 RID: 40936
		// (get) Token: 0x0601EF2F RID: 126767 RVA: 0x00AAB168 File Offset: 0x00AA9368
		private static bool DisableOfficeMain3370612Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncUtils.s_DisableOfficeMain3370612Fix, "06/30/2017", "DisableOfficeMain3370612Fix");
			}
		}

		// Token: 0x17009FE9 RID: 40937
		// (get) Token: 0x0601EF30 RID: 126768 RVA: 0x00AAB17E File Offset: 0x00AA937E
		internal static bool EnableViewFieldsOnly
		{
			get
			{
				return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncViewFieldsOnly);
			}
		}

		// Token: 0x0601EF31 RID: 126769 RVA: 0x00AAB198 File Offset: 0x00AA9398
		internal static int? GetErrorHandlingHint()
		{
			int? num = null;
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				try
				{
					num = new int?(SPContext.Current.Web.Request.GetErrorHandlingHint());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36491873U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "GetErrorHandlingHint - Exception while retrieving hint {0}", new object[] { ex });
				}
			}
			return num;
		}

		// Token: 0x0601EF32 RID: 126770 RVA: 0x00AAB214 File Offset: 0x00AA9414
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
					ULS.SendTraceTag(36491874U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SetErrorHandlingHint - Exception while setting hint {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x17009FEA RID: 40938
		// (get) Token: 0x0601EF33 RID: 126771 RVA: 0x00AAB280 File Offset: 0x00AA9480
		internal static bool ShouldThrottleSpecialFolderOperations
		{
			get
			{
				return !SPFarm.CheckFlag(ServerDebugFlags.DisableSpecialFolderThrottling) && (SPFarm.CheckFlag(ServerDebugFlags.EnableSpecialFolderThrottling) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSpecialFolderThrottling)));
			}
		}

		// Token: 0x0601EF34 RID: 126772 RVA: 0x00AAB2B6 File Offset: 0x00AA94B6
		internal static bool IsSpecialFolderToThrottle(string name)
		{
			return SyncUtils.SpecialFoldersToThrottle.Contains(name);
		}

		// Token: 0x17009FEB RID: 40939
		// (get) Token: 0x0601EF35 RID: 126773 RVA: 0x00AAB2C3 File Offset: 0x00AA94C3
		internal static bool DisableOfficeMain3418007Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncUtils.s_DisableOfficeMain3418007Fix, "03/30/2018", "DisableOfficeMain3418007Fix");
			}
		}

		// Token: 0x040198D3 RID: 104659
		private const int c_majorVersionMacBetaClient = 15;

		// Token: 0x040198D4 RID: 104660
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

		// Token: 0x040198D5 RID: 104661
		private static Dictionary<SecurityResyncReason, uint> g_resyncReasonTagMap = new Dictionary<SecurityResyncReason, uint>
		{
			{
				SecurityResyncReason.None,
				TaggingUtilities.ReserveTag(20009677U)
			},
			{
				SecurityResyncReason.SecurityStateTokenMismatch,
				TaggingUtilities.ReserveTag(20009678U)
			},
			{
				SecurityResyncReason.RoleAssignment,
				TaggingUtilities.ReserveTag(20009679U)
			},
			{
				SecurityResyncReason.RoleAdd,
				TaggingUtilities.ReserveTag(20009680U)
			},
			{
				SecurityResyncReason.RoleDelete,
				TaggingUtilities.ReserveTag(20009681U)
			},
			{
				SecurityResyncReason.RoleUpdate,
				TaggingUtilities.ReserveTag(20009682U)
			},
			{
				SecurityResyncReason.GroupLimitHit,
				TaggingUtilities.ReserveTag(20009683U)
			},
			{
				SecurityResyncReason.GroupDelete,
				TaggingUtilities.ReserveTag(20009684U)
			},
			{
				SecurityResyncReason.UserDelete,
				TaggingUtilities.ReserveTag(20009685U)
			},
			{
				SecurityResyncReason.SecurityPolicy,
				TaggingUtilities.ReserveTag(20009686U)
			},
			{
				SecurityResyncReason.GroupMemberAddDelete,
				TaggingUtilities.ReserveTag(20009687U)
			},
			{
				SecurityResyncReason.ScopeLimitHit,
				TaggingUtilities.ReserveTag(20009688U)
			},
			{
				SecurityResyncReason.ScopeChange,
				TaggingUtilities.ReserveTag(21611171U)
			},
			{
				SecurityResyncReason.SiteReadOnlyMode,
				TaggingUtilities.ReserveTag(23438370U)
			}
		};

		// Token: 0x040198D6 RID: 104662
		private static Guid s_SuppressNGSCFileModifiedFromLMTUPdateKillSwitch = new Guid("62c0a78c-9b08-4cbc-8151-c1bd317b338f");

		// Token: 0x040198D7 RID: 104663
		private static Guid s_DisableOfficeMain3370612Fix = new Guid("F4077FC8-78B0-4BF3-99C2-7865339AC73B");

		// Token: 0x040198D8 RID: 104664
		private static HashSet<string> SpecialFoldersToThrottle = new HashSet<string> { "Music", "Pictures", "Videos", "My Music", "My Pictures", "My Videos" };

		// Token: 0x040198D9 RID: 104665
		private static Guid s_DisableOfficeMain3418007Fix = new Guid("4ED42926-B4B6-48B3-852E-F8F19B2B5769");
	}
}
