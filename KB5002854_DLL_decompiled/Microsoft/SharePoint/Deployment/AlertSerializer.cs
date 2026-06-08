using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class AlertSerializer : DeploymentSerializationSurrogate
{
	internal const int g_AlertTypeBits = 255;

	internal const int g_AlwaysNotifyBit = 1073741824;

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		Guid guid = new Guid(info.GetString("Id"));
		string text = info.GetString("ObjectUrl");
		string text2 = info.GetString("ListUrl");
		InitializeLoggerObject(SPDeploymentObjectType.Alert, "ObjectUrl");
		Guid objectId = new Guid(info.GetString("WebId"));
		SPWeb web = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(objectId));
		string text3 = info.GetString("Title");
		Enum.TryParse<SPAlertType>(info.GetString("AlertType"), ignoreCase: true, out var result);
		Enum.TryParse<SPEventType>(info.GetString("EventType"), ignoreCase: true, out var result2);
		Enum.TryParse<SPAlertFrequency>(info.GetString("NotifyFrequency"), ignoreCase: true, out var result3);
		DateTime alertTime = ((result3 == SPAlertFrequency.Immediate) ? DateTime.Now : DateTime.SpecifyKind(info.GetDateTime("NotifyTime"), DateTimeKind.Utc).ToLocalTime());
		SPAlertDeliveryChannels result4 = SPAlertDeliveryChannels.Email;
		if (base.InfoHelper.Contains("DeliveryChannel") && !Enum.TryParse<SPAlertDeliveryChannels>(info.GetString("DeliveryChannel"), ignoreCase: true, out result4))
		{
			result4 = SPAlertDeliveryChannels.Email;
		}
		if (!Enum.TryParse<SPAlertStatus>(info.GetString("Status"), ignoreCase: true, out var result5))
		{
			result5 = SPAlertStatus.On;
		}
		bool boolean = info.GetBoolean("AlwaysNotify");
		SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, web, "UserId");
		if (user == null)
		{
			SPException ex = new SPException(SPResource.GetString("AlertMigrationUserNotAvailable"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw ex;
			}
			return null;
		}
		Guid guid2 = Guid.Empty;
		SPList sPList = null;
		SPListItem sPListItem = null;
		int num = 0;
		string text4 = null;
		if (base.InfoHelper.Contains("ListId"))
		{
			Guid objectId2 = new Guid(info.GetString("ListId"));
			guid2 = base.ImportObjectManager.GetTargetId(objectId2);
			sPList = base.ImportObjectManager.GetList(web, guid2);
			if (sPList == null)
			{
				SPException ex2 = new SPException(SPResource.GetString("AlertMigrationListNotAvailable"));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, throwNewException: false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw ex2;
				}
				return null;
			}
			switch (result)
			{
			case SPAlertType.Item:
			{
				string text5 = null;
				int @int = info.GetInt32("ListItemIntId");
				num = base.ImportObjectManager.GetTargetListItemId(guid2, @int);
				sPListItem = sPList.GetItemById(num);
				if (sPListItem == null)
				{
					SPException ex3 = new SPException(SPResource.GetString("AlertMigrationItemNotAvailable"));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex3, throwNewException: false);
					if (base.ImportSettings.HaltOnWarning)
					{
						throw ex3;
					}
					return null;
				}
				if (result == SPAlertType.Item && sPList.BaseType == SPBaseType.DocumentLibrary)
				{
					text4 = web.GetServerRelativeUrlFromUrl(sPListItem["FileRef"].ToString());
					text5 = text4;
				}
				else
				{
					text5 = web.GetServerRelativeUrlFromUrl(sPListItem.Url);
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", text5));
				break;
			}
			case SPAlertType.List:
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", web.GetServerRelativeUrlFromUrl(sPList.RootFolderUrl)));
				break;
			}
		}
		string strAlertTemplateName = ((sPList != null && sPList.AlertTemplate != null) ? sPList.AlertTemplate.Name : "");
		if (base.InfoHelper.Contains("AlertTemplateName"))
		{
			strAlertTemplateName = info.GetString("AlertTemplateName");
		}
		string filter = null;
		if (base.InfoHelper.Contains("Filter"))
		{
			string s = info.GetString("Filter");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("Filter");
			DecodeFilterUserIdsToLogins(xmlElement);
			if (sPList != null)
			{
				FixupFilterUrls(xmlElement, text2, sPList.RootFolderUrl);
			}
			filter = GetAlertFilter(xmlElement);
		}
		string bstrProperties = null;
		if (base.InfoHelper.Contains("Properties"))
		{
			ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
			if (arrayList != null)
			{
				StringDictionary stringDictionary = new StringDictionary();
				foreach (object item in arrayList)
				{
					SerializationInfo serializationInfo = (SerializationInfo)item;
					SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
					DictionarySerializer dictionarySerializer = new DictionarySerializer();
					DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionarySerializer.SetObjectData(null, serializationInfo, context, selector);
					if (!serializationInfoHelper.Contains("NoFixup") || !serializationInfo.GetBoolean("NoFixup"))
					{
						MetaInfoProperty metaInfoProperty = dictionaryEntry.Value as MetaInfoProperty;
						switch (dictionaryEntry.Key.ToString().ToLowerInvariant())
						{
						case "dispformurl":
						{
							string defaultDisplayFormUrl = sPList.DefaultDisplayFormUrl;
							if (!string.IsNullOrWhiteSpace(defaultDisplayFormUrl))
							{
								metaInfoProperty.Value = defaultDisplayFormUrl.Substring(sPList.ParentWebUrl.Length);
							}
							break;
						}
						case "filterpath":
						{
							string text6 = metaInfoProperty.Value.ToString();
							if (text6.StartsWith(text2.TrimStart('/'), StringComparison.OrdinalIgnoreCase))
							{
								metaInfoProperty.Value = base.ImportObjectManager.CombineUrl(sPList.RootFolderUrl.TrimStart('/'), text6.Substring(text2.TrimStart('/').Length));
							}
							break;
						}
						case "mobileurl":
							metaInfoProperty.Value = base.ImportObjectManager.CombineUrl(web.Url, "/_layouts/mobile/");
							break;
						case "siteurl":
							metaInfoProperty.Value = web.Site.ServerUrl;
							break;
						case "viewid":
							if (sPList.DefaultView != null)
							{
								metaInfoProperty.Value = sPList.DefaultView.ID;
							}
							break;
						}
					}
					stringDictionary.Add(dictionaryEntry.Key.ToString(), ((MetaInfoProperty)dictionaryEntry.Value).Value.ToString());
				}
				bstrProperties = SPAlert.ToMiscXml(stringDictionary);
			}
		}
		int num2 = (int)result;
		if (boolean)
		{
			num2 &= 0x40000000;
		}
		if (base.ImportSettings.RetainObjectIdentity && web.Alerts.Contains(guid))
		{
			web.Alerts.Delete(guid);
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("AlertImportExport", SPResource.GetString("Importing"), text, user.LoginName, text3));
		Guid idAlert = web.Alerts.Add(text3, guid2, (uint)num, (int)result2, result3, alertTime, result5, user, text4, num2, strAlertTemplateName, filter, bstrProperties, bSendMail: false, result4, (!base.ImportSettings.RetainObjectIdentity) ? Guid.Empty : guid);
		return web.Alerts[idAlert];
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPAlert sPAlert = null;
		base.ImportObjectManager.EnsureParentWebId(deployObject);
		if (deployObject.ParentWebId != Guid.Empty)
		{
			SPWeb parentWeb = GetParentWeb(deployObject);
			sPAlert = parentWeb.Alerts[deployObject.Id];
			if (sPAlert == null)
			{
				return;
			}
			try
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem"));
				parentWeb.Alerts.Delete(deployObject.Id);
				return;
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex.Message);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
				return;
			}
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("AlertObject"), deployObject.Id.ToString()));
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		InitializeExport(info, context.Context as ExportStreamingContext);
		ExportObject exportObject = obj as ExportObject;
		DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		string url = exportObject.Url;
		string value = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
		InitializeLoggerObject(SPDeploymentObjectType.Alert, exportObject);
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("AlertImportExport", SPResource.GetString("Exporting"), (string)dataRow.ItemArray[1], ((int)dataRow.ItemArray[8]).ToString(CultureInfo.InvariantCulture), (string)dataRow.ItemArray[13]));
		info.AddValue("Id", new Guid(dataRow.ItemArray[0].ToString()));
		info.AddValue("Title", dataRow.ItemArray[13]);
		info.AddValue("AlertTemplateName", dataRow.ItemArray[16]);
		SPAlertType sPAlertType = (SPAlertType)Convert.ToInt32((byte)dataRow.ItemArray[14]);
		info.AddValue("AlertType", sPAlertType);
		SPEventType sPEventType = (SPEventType)Convert.ToInt32((int)dataRow.ItemArray[15]);
		info.AddValue("EventType", sPEventType);
		info.AddValue("UserId", dataRow.ItemArray[8]);
		info.AddValue("WebId", new Guid(dataRow.ItemArray[4].ToString()));
		Guid result = Guid.Empty;
		if (Guid.TryParse(dataRow.ItemArray[5].ToString(), out result))
		{
			info.AddValue("ListId", result);
			info.AddValue("ListItemIntId", dataRow.ItemArray[7]);
			if (!Guid.TryParse(dataRow.ItemArray[6].ToString(), out var result2))
			{
				result2 = Guid.Empty;
			}
			info.AddValue("DocId", result2);
		}
		info.AddValue("ParentId", dataRow.ItemArray[3]);
		if (result != Guid.Empty)
		{
			SPList list = web.Lists.GetList(result, fetchMetadata: false);
			info.AddValue("ListUrl", (list != null) ? list.RootFolderUrl.ToString() : "");
		}
		info.AddValue("ObjectUrl", value);
		SPAlertFrequency sPAlertFrequency = (SPAlertFrequency)Convert.ToInt32((int)dataRow.ItemArray[17]);
		info.AddValue("NotifyFrequency", sPAlertFrequency);
		info.AddValue("NotifyTime", dataRow.ItemArray[19]);
		info.AddValue("AlwaysNotify", dataRow.ItemArray[20]);
		SPAlertDeliveryChannels sPAlertDeliveryChannels = (SPAlertDeliveryChannels)Convert.ToInt32((int)dataRow.ItemArray[25]);
		info.AddValue("DeliveryChannel", sPAlertDeliveryChannels);
		SPAlertStatus sPAlertStatus = (SPAlertStatus)Convert.ToInt32((byte)dataRow.ItemArray[26]);
		info.AddValue("Status", sPAlertStatus);
		if (!(dataRow.ItemArray[22] is DBNull))
		{
			string text = dataRow.ItemArray[22].ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				XmlString value2 = new XmlString(EncodeFilterLoginsToUserIds(text), XmlStringType.Fragment);
				info.AddValue("Filter", value2, typeof(XmlString));
			}
		}
		if (dataRow.ItemArray[24] != DBNull.Value)
		{
			StringDictionary properties = GetProperties(dataRow.ItemArray[24].ToString());
			info.AddValue("Properties", properties, typeof(Hashtable));
		}
	}

	private string EncodeFilterLoginsToUserIds(string alertFilterXML)
	{
		string xpath = ".//Value[@type='string' and parent::*[child::FieldRef[(starts-with(@Name, 'Author/') or starts-with(@Name, 'Editor/'))]]]";
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(alertFilterXML)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("Query");
		foreach (XmlNode item in xmlElement.SelectNodes(xpath))
		{
			SPUser userByLogin = base.ExportObjectManager.GetUserByLogin(item.InnerText);
			item.Attributes["type"].Value = "int";
			item.InnerText = userByLogin.ID.ToString(CultureInfo.InvariantCulture);
		}
		return xmlDocument.InnerXml;
	}

	private void DecodeFilterUserIdsToLogins(XmlElement alertFilterXML)
	{
		string xpath = ".//Value[@type='int' and parent::*[child::FieldRef[(starts-with(@Name, 'Author/') or starts-with(@Name, 'Editor/'))]]]";
		XmlElement xmlElement = (XmlElement)alertFilterXML.SelectSingleNode("Query");
		foreach (XmlNode item in xmlElement.SelectNodes(xpath))
		{
			int result = 0;
			if (int.TryParse(item.InnerText, out result))
			{
				ImportObjectManager.ImportUser importUser = base.ImportObjectManager.GetImportUser(result);
				item.Attributes["type"].Value = "string";
				item.InnerText = importUser.Login;
			}
		}
	}

	private void FixupFilterUrls(XmlElement alertFilterXML, string sourceListUrl, string targetListUrl)
	{
		string xpath = ".//Value[parent::*[child::FieldRef[(starts-with(@Name, 'ItemFullUrl'))]]]";
		string text = sourceListUrl.TrimStart('/');
		string text2 = targetListUrl.TrimStart('/');
		XmlElement xmlElement = (XmlElement)alertFilterXML.SelectSingleNode("Query");
		foreach (XmlNode item in xmlElement.SelectNodes(xpath))
		{
			bool result = false;
			XmlAttribute xmlAttribute = item.Attributes["NoFixup"];
			if (xmlAttribute != null && xmlAttribute.Specified)
			{
				if (!bool.TryParse(xmlAttribute.Value, out result))
				{
					result = false;
				}
				item.Attributes.Remove(xmlAttribute);
			}
			if (!result)
			{
				if (item.InnerText.StartsWith(sourceListUrl, StringComparison.OrdinalIgnoreCase))
				{
					item.InnerText = targetListUrl + item.InnerText.Substring(sourceListUrl.Length);
				}
				else if (item.InnerText.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					item.InnerText = text2 + item.InnerText.Substring(text.Length);
				}
			}
		}
	}

	private StringDictionary GetProperties(string propertyBagString)
	{
		StringDictionary stringDictionary = null;
		if (!string.IsNullOrEmpty(propertyBagString))
		{
			try
			{
				stringDictionary = SPAlert.ParseMiscXml(propertyBagString);
			}
			catch (XmlException)
			{
			}
		}
		if (stringDictionary == null)
		{
			stringDictionary = new StringDictionary();
		}
		return stringDictionary;
	}

	protected SPWeb GetParentWeb(DeploymentObject deployObject)
	{
		SPWeb sPWeb = null;
		if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			Guid targetId = base.ImportObjectManager.GetTargetId(deployObject.ParentWebId);
			sPWeb = base.ImportObjectManager.GetWeb(targetId);
		}
		else
		{
			string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
			sPWeb = ((targetParentUrl == null) ? base.ImportObjectManager.GetWeb(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl)) : base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder)));
		}
		if (sPWeb == null)
		{
			string text = SPResource.GetString("WebObject");
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text, deployObject.Url, string.Empty));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw ex;
			}
		}
		return sPWeb;
	}

	private static string GetAlertFilter(XmlElement filterData)
	{
		string result = null;
		if (!string.IsNullOrEmpty(filterData.InnerXml))
		{
			result = filterData.InnerXml;
		}
		return result;
	}
}
