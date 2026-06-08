using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001763 RID: 5987
	internal class AlertSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F81D RID: 63517 RVA: 0x0060CF44 File Offset: 0x0060B144
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			Guid guid = new Guid(info.GetString("Id"));
			string @string = info.GetString("ObjectUrl");
			string string2 = info.GetString("ListUrl");
			base.InitializeLoggerObject(SPDeploymentObjectType.Alert, "ObjectUrl");
			Guid guid2 = new Guid(info.GetString("WebId"));
			SPWeb web = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid2));
			string string3 = info.GetString("Title");
			SPAlertType spalertType;
			Enum.TryParse<SPAlertType>(info.GetString("AlertType"), true, out spalertType);
			SPEventType speventType;
			Enum.TryParse<SPEventType>(info.GetString("EventType"), true, out speventType);
			SPAlertFrequency spalertFrequency;
			Enum.TryParse<SPAlertFrequency>(info.GetString("NotifyFrequency"), true, out spalertFrequency);
			DateTime dateTime = ((spalertFrequency == SPAlertFrequency.Immediate) ? DateTime.Now : DateTime.SpecifyKind(info.GetDateTime("NotifyTime"), DateTimeKind.Utc).ToLocalTime());
			SPAlertDeliveryChannels spalertDeliveryChannels = SPAlertDeliveryChannels.Email;
			if (base.InfoHelper.Contains("DeliveryChannel") && !Enum.TryParse<SPAlertDeliveryChannels>(info.GetString("DeliveryChannel"), true, out spalertDeliveryChannels))
			{
				spalertDeliveryChannels = SPAlertDeliveryChannels.Email;
			}
			SPAlertStatus spalertStatus;
			if (!Enum.TryParse<SPAlertStatus>(info.GetString("Status"), true, out spalertStatus))
			{
				spalertStatus = SPAlertStatus.On;
			}
			bool boolean = info.GetBoolean("AlwaysNotify");
			SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, web, "UserId");
			if (user != null)
			{
				Guid guid3 = Guid.Empty;
				SPList splist = null;
				int num = 0;
				string text = null;
				if (base.InfoHelper.Contains("ListId"))
				{
					Guid guid4 = new Guid(info.GetString("ListId"));
					guid3 = base.ImportObjectManager.GetTargetId(guid4);
					splist = base.ImportObjectManager.GetList(web, guid3);
					if (splist == null)
					{
						SPException ex = new SPException(SPResource.GetString("AlertMigrationListNotAvailable", new object[0]));
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
						if (base.ImportSettings.HaltOnWarning)
						{
							throw ex;
						}
						return null;
					}
					else if (spalertType == SPAlertType.Item)
					{
						int @int = info.GetInt32("ListItemIntId");
						num = base.ImportObjectManager.GetTargetListItemId(guid3, @int);
						SPListItem itemById = splist.GetItemById(num);
						if (itemById == null)
						{
							SPException ex2 = new SPException(SPResource.GetString("AlertMigrationItemNotAvailable", new object[0]));
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, false);
							if (base.ImportSettings.HaltOnWarning)
							{
								throw ex2;
							}
							return null;
						}
						else
						{
							string text2;
							if (spalertType == SPAlertType.Item && splist.BaseType == SPBaseType.DocumentLibrary)
							{
								text = web.GetServerRelativeUrlFromUrl(itemById["FileRef"].ToString());
								text2 = text;
							}
							else
							{
								text2 = web.GetServerRelativeUrlFromUrl(itemById.Url);
							}
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { text2 }));
						}
					}
					else if (spalertType == SPAlertType.List)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { web.GetServerRelativeUrlFromUrl(splist.RootFolderUrl) }));
					}
				}
				string text3 = ((splist != null && splist.AlertTemplate != null) ? splist.AlertTemplate.Name : "");
				if (base.InfoHelper.Contains("AlertTemplateName"))
				{
					text3 = info.GetString("AlertTemplateName");
				}
				string text4 = null;
				if (base.InfoHelper.Contains("Filter"))
				{
					string string4 = info.GetString("Filter");
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(string4)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("Filter");
					this.DecodeFilterUserIdsToLogins(xmlElement);
					if (splist != null)
					{
						this.FixupFilterUrls(xmlElement, string2, splist.RootFolderUrl);
					}
					text4 = AlertSerializer.GetAlertFilter(xmlElement);
				}
				string text5 = null;
				if (base.InfoHelper.Contains("Properties"))
				{
					ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
					if (arrayList != null)
					{
						StringDictionary stringDictionary = new StringDictionary();
						foreach (object obj2 in arrayList)
						{
							SerializationInfo serializationInfo = (SerializationInfo)obj2;
							SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
							DictionarySerializer dictionarySerializer = new DictionarySerializer();
							DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionarySerializer.SetObjectData(null, serializationInfo, context, selector);
							if (!serializationInfoHelper.Contains("NoFixup") || !serializationInfo.GetBoolean("NoFixup"))
							{
								MetaInfoProperty metaInfoProperty = dictionaryEntry.Value as MetaInfoProperty;
								string text6;
								if ((text6 = dictionaryEntry.Key.ToString().ToLowerInvariant()) != null)
								{
									if (!(text6 == "dispformurl"))
									{
										if (!(text6 == "filterpath"))
										{
											if (!(text6 == "mobileurl"))
											{
												if (!(text6 == "siteurl"))
												{
													if (text6 == "viewid")
													{
														if (splist.DefaultView != null)
														{
															metaInfoProperty.Value = splist.DefaultView.ID;
														}
													}
												}
												else
												{
													metaInfoProperty.Value = web.Site.ServerUrl;
												}
											}
											else
											{
												metaInfoProperty.Value = base.ImportObjectManager.CombineUrl(web.Url, "/_layouts/mobile/");
											}
										}
										else
										{
											string text7 = metaInfoProperty.Value.ToString();
											if (text7.StartsWith(string2.TrimStart(new char[] { '/' }), StringComparison.OrdinalIgnoreCase))
											{
												metaInfoProperty.Value = base.ImportObjectManager.CombineUrl(splist.RootFolderUrl.TrimStart(new char[] { '/' }), text7.Substring(string2.TrimStart(new char[] { '/' }).Length));
											}
										}
									}
									else
									{
										string defaultDisplayFormUrl = splist.DefaultDisplayFormUrl;
										if (!string.IsNullOrWhiteSpace(defaultDisplayFormUrl))
										{
											metaInfoProperty.Value = defaultDisplayFormUrl.Substring(splist.ParentWebUrl.Length);
										}
									}
								}
							}
							stringDictionary.Add(dictionaryEntry.Key.ToString(), ((MetaInfoProperty)dictionaryEntry.Value).Value.ToString());
						}
						text5 = SPAlert.ToMiscXml(stringDictionary);
					}
				}
				int num2 = (int)spalertType;
				if (boolean)
				{
					num2 &= 1073741824;
				}
				if (base.ImportSettings.RetainObjectIdentity && web.Alerts.Contains(guid))
				{
					web.Alerts.Delete(guid);
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("AlertImportExport", new object[]
				{
					SPResource.GetString("Importing", new object[0]),
					@string,
					user.LoginName,
					string3
				}));
				Guid guid5 = web.Alerts.Add(string3, guid3, (uint)num, (int)speventType, spalertFrequency, dateTime, spalertStatus, user, text, num2, text3, text4, text5, false, spalertDeliveryChannels, (!base.ImportSettings.RetainObjectIdentity) ? Guid.Empty : guid);
				return web.Alerts[guid5];
			}
			SPException ex3 = new SPException(SPResource.GetString("AlertMigrationUserNotAvailable", new object[0]));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex3, false);
			if (base.ImportSettings.HaltOnWarning)
			{
				throw ex3;
			}
			return null;
		}

		// Token: 0x0600F81E RID: 63518 RVA: 0x0060D738 File Offset: 0x0060B938
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			base.ImportObjectManager.EnsureParentWebId(deployObject);
			if (deployObject.ParentWebId != Guid.Empty)
			{
				SPWeb parentWeb = this.GetParentWeb(deployObject);
				SPAlert spalert = parentWeb.Alerts[deployObject.Id];
				if (spalert == null)
				{
					return;
				}
				try
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem", new object[0]));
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
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("AlertObject", new object[0]),
				deployObject.Id.ToString()
			}));
		}

		// Token: 0x0600F81F RID: 63519 RVA: 0x0060D858 File Offset: 0x0060BA58
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			ExportObject exportObject = obj as ExportObject;
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			string url = exportObject.Url;
			string text = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
			base.InitializeLoggerObject(SPDeploymentObjectType.Alert, exportObject);
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("AlertImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				(string)dataRow.ItemArray[1],
				((int)dataRow.ItemArray[8]).ToString(CultureInfo.InvariantCulture),
				(string)dataRow.ItemArray[13]
			}));
			info.AddValue("Id", new Guid(dataRow.ItemArray[0].ToString()));
			info.AddValue("Title", dataRow.ItemArray[13]);
			info.AddValue("AlertTemplateName", dataRow.ItemArray[16]);
			SPAlertType spalertType = (SPAlertType)Convert.ToInt32((byte)dataRow.ItemArray[14]);
			info.AddValue("AlertType", spalertType);
			SPEventType speventType = (SPEventType)Convert.ToInt32((int)dataRow.ItemArray[15]);
			info.AddValue("EventType", speventType);
			info.AddValue("UserId", dataRow.ItemArray[8]);
			info.AddValue("WebId", new Guid(dataRow.ItemArray[4].ToString()));
			Guid empty = Guid.Empty;
			if (Guid.TryParse(dataRow.ItemArray[5].ToString(), out empty))
			{
				info.AddValue("ListId", empty);
				info.AddValue("ListItemIntId", dataRow.ItemArray[7]);
				Guid empty2;
				if (!Guid.TryParse(dataRow.ItemArray[6].ToString(), out empty2))
				{
					empty2 = Guid.Empty;
				}
				info.AddValue("DocId", empty2);
			}
			info.AddValue("ParentId", dataRow.ItemArray[3]);
			if (empty != Guid.Empty)
			{
				SPList list = web.Lists.GetList(empty, false);
				info.AddValue("ListUrl", (list != null) ? list.RootFolderUrl.ToString() : "");
			}
			info.AddValue("ObjectUrl", text);
			SPAlertFrequency spalertFrequency = (SPAlertFrequency)Convert.ToInt32((int)dataRow.ItemArray[17]);
			info.AddValue("NotifyFrequency", spalertFrequency);
			info.AddValue("NotifyTime", dataRow.ItemArray[19]);
			info.AddValue("AlwaysNotify", dataRow.ItemArray[20]);
			SPAlertDeliveryChannels spalertDeliveryChannels = (SPAlertDeliveryChannels)Convert.ToInt32((int)dataRow.ItemArray[25]);
			info.AddValue("DeliveryChannel", spalertDeliveryChannels);
			SPAlertStatus spalertStatus = (SPAlertStatus)Convert.ToInt32((byte)dataRow.ItemArray[26]);
			info.AddValue("Status", spalertStatus);
			if (!(dataRow.ItemArray[22] is DBNull))
			{
				string text2 = dataRow.ItemArray[22].ToString();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					XmlString xmlString = new XmlString(this.EncodeFilterLoginsToUserIds(text2), XmlStringType.Fragment);
					info.AddValue("Filter", xmlString, typeof(XmlString));
				}
			}
			if (dataRow.ItemArray[24] != DBNull.Value)
			{
				StringDictionary properties = this.GetProperties(dataRow.ItemArray[24].ToString());
				info.AddValue("Properties", properties, typeof(Hashtable));
			}
		}

		// Token: 0x0600F820 RID: 63520 RVA: 0x0060DC1C File Offset: 0x0060BE1C
		private string EncodeFilterLoginsToUserIds(string alertFilterXML)
		{
			string text = ".//Value[@type='string' and parent::*[child::FieldRef[(starts-with(@Name, 'Author/') or starts-with(@Name, 'Editor/'))]]]";
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(alertFilterXML)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("Query");
			foreach (object obj in xmlElement.SelectNodes(text))
			{
				XmlNode xmlNode = (XmlNode)obj;
				SPUser userByLogin = base.ExportObjectManager.GetUserByLogin(xmlNode.InnerText);
				xmlNode.Attributes["type"].Value = "int";
				xmlNode.InnerText = userByLogin.ID.ToString(CultureInfo.InvariantCulture);
			}
			return xmlDocument.InnerXml;
		}

		// Token: 0x0600F821 RID: 63521 RVA: 0x0060DD18 File Offset: 0x0060BF18
		private void DecodeFilterUserIdsToLogins(XmlElement alertFilterXML)
		{
			string text = ".//Value[@type='int' and parent::*[child::FieldRef[(starts-with(@Name, 'Author/') or starts-with(@Name, 'Editor/'))]]]";
			XmlElement xmlElement = (XmlElement)alertFilterXML.SelectSingleNode("Query");
			foreach (object obj in xmlElement.SelectNodes(text))
			{
				XmlNode xmlNode = (XmlNode)obj;
				int num = 0;
				if (int.TryParse(xmlNode.InnerText, out num))
				{
					ImportObjectManager.ImportUser importUser = base.ImportObjectManager.GetImportUser(num);
					xmlNode.Attributes["type"].Value = "string";
					xmlNode.InnerText = importUser.Login;
				}
			}
		}

		// Token: 0x0600F822 RID: 63522 RVA: 0x0060DDD0 File Offset: 0x0060BFD0
		private void FixupFilterUrls(XmlElement alertFilterXML, string sourceListUrl, string targetListUrl)
		{
			string text = ".//Value[parent::*[child::FieldRef[(starts-with(@Name, 'ItemFullUrl'))]]]";
			string text2 = sourceListUrl.TrimStart(new char[] { '/' });
			string text3 = targetListUrl.TrimStart(new char[] { '/' });
			XmlElement xmlElement = (XmlElement)alertFilterXML.SelectSingleNode("Query");
			foreach (object obj in xmlElement.SelectNodes(text))
			{
				XmlNode xmlNode = (XmlNode)obj;
				bool flag = false;
				XmlAttribute xmlAttribute = xmlNode.Attributes["NoFixup"];
				if (xmlAttribute != null && xmlAttribute.Specified)
				{
					if (!bool.TryParse(xmlAttribute.Value, out flag))
					{
						flag = false;
					}
					xmlNode.Attributes.Remove(xmlAttribute);
				}
				if (!flag)
				{
					if (xmlNode.InnerText.StartsWith(sourceListUrl, StringComparison.OrdinalIgnoreCase))
					{
						xmlNode.InnerText = targetListUrl + xmlNode.InnerText.Substring(sourceListUrl.Length);
					}
					else if (xmlNode.InnerText.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
					{
						xmlNode.InnerText = text3 + xmlNode.InnerText.Substring(text2.Length);
					}
				}
			}
		}

		// Token: 0x0600F823 RID: 63523 RVA: 0x0060DF20 File Offset: 0x0060C120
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

		// Token: 0x0600F824 RID: 63524 RVA: 0x0060DF60 File Offset: 0x0060C160
		protected SPWeb GetParentWeb(DeploymentObject deployObject)
		{
			SPWeb spweb;
			if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				Guid targetId = base.ImportObjectManager.GetTargetId(deployObject.ParentWebId);
				spweb = base.ImportObjectManager.GetWeb(targetId);
			}
			else
			{
				string targetParentUrl = base.ImportObjectManager.GetTargetParentUrl(deployObject.Id, deployObject.ParentId);
				if (targetParentUrl != null)
				{
					spweb = base.ImportObjectManager.GetParentWeb(targetParentUrl, typeof(SPFolder));
				}
				else
				{
					spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl));
				}
			}
			if (spweb == null)
			{
				string @string = SPResource.GetString("WebObject", new object[0]);
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					@string,
					deployObject.Url,
					string.Empty
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw ex;
				}
			}
			return spweb;
		}

		// Token: 0x0600F825 RID: 63525 RVA: 0x0060E074 File Offset: 0x0060C274
		private static string GetAlertFilter(XmlElement filterData)
		{
			string text = null;
			if (!string.IsNullOrEmpty(filterData.InnerXml))
			{
				text = filterData.InnerXml;
			}
			return text;
		}

		// Token: 0x04009A01 RID: 39425
		internal const int g_AlertTypeBits = 255;

		// Token: 0x04009A02 RID: 39426
		internal const int g_AlwaysNotifyBit = 1073741824;
	}
}
