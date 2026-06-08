using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities.Mime;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340E RID: 13326
	internal class CRUDRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1DE RID: 127454 RVA: 0x00AB4300 File Offset: 0x00AB2500
		protected override bool IsRequestValid()
		{
			bool flag;
			if (!base.IsCrudRequest(out flag) || !this.IsValidPayload(flag))
			{
				throw new ClientSyncBadRequestException(base.ErrorMessage);
			}
			base.IsDiffGram = base.RequestHeaders.ContainsKey(HeaderType.ContentType) && base.RequestHeaders[HeaderType.ContentType].Equals("application/Delta", StringComparison.OrdinalIgnoreCase);
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}

		// Token: 0x0601F1DF RID: 127455 RVA: 0x00AB4366 File Offset: 0x00AB2566
		private bool IsValidPayload(bool isMultipart)
		{
			if (isMultipart)
			{
				return this.IsValidMultipartPayload();
			}
			return this.IsValidPayloadXml(base.RequestPayload);
		}

		// Token: 0x0601F1E0 RID: 127456 RVA: 0x00AB4380 File Offset: 0x00AB2580
		private bool IsValidMultipartPayload()
		{
			MimeReader mimeReader = null;
			try
			{
				string mimeBoundary = CRUDRequestValidator.GetMimeBoundary(base.RequestHeaders[HeaderType.ContentType]);
				if (!string.IsNullOrEmpty(mimeBoundary))
				{
					mimeReader = new MimeReader(base.RequestPayload, mimeBoundary);
					if (mimeReader.ReadNextPart())
					{
						int num = 2048;
						int num2 = num;
						MimeHeaders mimeHeaders = mimeReader.ReadHeaders(num, ref num2);
						if (mimeHeaders.ContentType != null && "Application/Web3s+xml".Equals(mimeHeaders.ContentType.Value, StringComparison.OrdinalIgnoreCase))
						{
							if (this.IsValidPayloadXml(mimeReader.GetContentStream()))
							{
								while (mimeReader.ReadNextPart())
								{
									MimeHeaders mimeHeaders2 = mimeReader.ReadHeaders(num, ref num2);
									if (mimeHeaders2.ContentID == null || string.IsNullOrEmpty(mimeHeaders2.ContentID.Value))
									{
										base.ErrorMessage = "Content-ID is missing from MIME part.";
										break;
									}
									string text = mimeHeaders2.ContentID.Value;
									if (!text.StartsWith("<", StringComparison.Ordinal) || !text.EndsWith(":Default>", StringComparison.Ordinal))
									{
										base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Content-ID: {0}", new object[] { mimeHeaders2.ContentID.Value });
										break;
									}
									MemoryStream memoryStream = null;
									text = text.Substring(1, text.Length - "<".Length - ":Default>".Length).Trim(new char[] { '"' });
									Guid guid;
									if (Guid.TryParse(text, out guid))
									{
										foreach (SyncRecordBase syncRecordBase in base.SyncChanges)
										{
											SyncChange syncChange = (SyncChange)syncRecordBase;
											if (syncChange.ItemType == SyncItemType.Document && (syncChange.WriteMode == WriteMode.Create || syncChange.WriteMode == WriteMode.Update) && guid == syncChange.FragmentSessionID)
											{
												Stream contentStream = mimeReader.GetContentStream();
												if (contentStream != null)
												{
													memoryStream = new MemoryStream();
													contentStream.CopyTo(memoryStream);
													memoryStream.Position = 0L;
													syncChange.DocumentContent = memoryStream;
													break;
												}
											}
										}
									}
									if (memoryStream == null)
									{
										base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Stream with Content-ID: '{0}' is not related to any change in the request XML.", new object[] { mimeHeaders2.ContentID.Value });
										break;
									}
									if (memoryStream.Length > 26214400L)
									{
										base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Stream with Content-ID: '{0}' is too large. Allowed maximum size is {1} bytes.", new object[]
										{
											mimeHeaders2.ContentID.Value,
											26214400L
										});
										break;
									}
								}
							}
							else
							{
								base.ErrorMessage = "Invalid CRUD payload Xml in multipart MIME request.";
							}
						}
						else
						{
							base.ErrorMessage = "Content-Type of the first part of the multipart message is wrong.";
						}
					}
					else
					{
						base.ErrorMessage = "Request content is empty.";
					}
				}
				else
				{
					base.ErrorMessage = "Missing MIME multipart boundary in Content-Type header.";
				}
			}
			catch (Exception ex)
			{
				base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Failed to parse multipart MIME request. Error: {0}", new object[] { ex });
			}
			finally
			{
				if (mimeReader != null)
				{
					mimeReader.Close();
				}
			}
			return string.IsNullOrEmpty(base.ErrorMessage);
		}

		// Token: 0x0601F1E1 RID: 127457 RVA: 0x00AB46E8 File Offset: 0x00AB28E8
		private bool IsValidPayloadXml(Stream stream)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (!this.LoadPayloadXml(xmlDocument, stream))
			{
				base.ErrorMessage = "Loading payload Xml failed.";
				return false;
			}
			base.SyncChanges = this.GetSyncChanges(xmlDocument);
			if (base.SyncChanges != null)
			{
				return true;
			}
			base.ErrorMessage = "Invalid CRUD payload Xml.";
			return false;
		}

		// Token: 0x0601F1E2 RID: 127458 RVA: 0x00AB4738 File Offset: 0x00AB2938
		private bool LoadPayloadXml(XmlDocument payloadXmlDoc, Stream stream)
		{
			try
			{
				SyncUtils.LoadXmlDoc(payloadXmlDoc, stream);
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendExceptionTag(4248656U, ULSCat.msoulscat_WSS_SkySync, ex);
				return false;
			}
			catch (XmlException ex2)
			{
				ULS.SendExceptionTag(4248657U, ULSCat.msoulscat_WSS_SkySync, ex2);
				return false;
			}
			return true;
		}

		// Token: 0x0601F1E3 RID: 127459 RVA: 0x00AB4798 File Offset: 0x00AB2998
		private SyncChangeBatch GetSyncChanges(XmlDocument payloadXmlDoc)
		{
			XmlNode documentElement = payloadXmlDoc.DocumentElement;
			if (!SyncUtils.HasChildElement(documentElement))
			{
				return null;
			}
			SyncChangeBatch syncChangeBatch = new SyncChangeBatch(base.SyncToken, base.SyncViewType);
			foreach (object obj in documentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (SyncUtils.IsElementNode(xmlNode) && !this.AddChange(syncChangeBatch, xmlNode, base.ModifierIdentity))
				{
					return null;
				}
			}
			return syncChangeBatch;
		}

		// Token: 0x0601F1E4 RID: 127460 RVA: 0x00AB4834 File Offset: 0x00AB2A34
		private bool AddChange(SyncChangeBatch changeList, XmlNode changeNode, KeyValuePair<string, string> modifierIdentity)
		{
			SyncChange syncChange = new SyncChange(changeList.View);
			if (!this.SetItemType(syncChange, changeNode) || !this.SetWriteMode(syncChange, changeNode))
			{
				return false;
			}
			bool flag;
			switch (syncChange.WriteMode)
			{
			case WriteMode.Delete:
			case WriteMode.DeleteIfEmpty:
				flag = this.GetDeleteProperties(syncChange, changeNode);
				break;
			case WriteMode.Create:
				flag = this.GetCreateProperties(syncChange, changeNode);
				break;
			case WriteMode.Update:
				flag = this.GetUpdateProperties(syncChange, changeNode);
				break;
			default:
				ULS.SendTraceTag(4485470U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: invalid write mode. WriteMode={0}", new object[] { syncChange.WriteMode });
				return false;
			}
			syncChange[SyncRecordField.ModifierIdentity] = modifierIdentity;
			if (flag)
			{
				changeList.Add(syncChange);
			}
			return flag;
		}

		// Token: 0x0601F1E5 RID: 127461 RVA: 0x00AB48F0 File Offset: 0x00AB2AF0
		private bool SetItemType(SyncChange change, XmlNode changeNode)
		{
			if (string.Equals(changeNode.Name, "Folder", StringComparison.OrdinalIgnoreCase))
			{
				change.ItemType = SyncItemType.Folder;
			}
			else
			{
				if (!string.Equals(changeNode.Name, "Document", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(4485471U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: Invalid item type. changeNode.Name:[{0}]", new object[] { changeNode.Name });
					return false;
				}
				change.ItemType = SyncItemType.Document;
			}
			return true;
		}

		// Token: 0x0601F1E6 RID: 127462 RVA: 0x00AB4960 File Offset: 0x00AB2B60
		private bool SetWriteMode(SyncChange change, XmlNode changeNode)
		{
			string elementValue = SyncUtils.GetElementValue(changeNode, "WriteMode");
			if (string.Equals(elementValue, "Create", StringComparison.OrdinalIgnoreCase))
			{
				change.WriteMode = WriteMode.Create;
			}
			else if (string.Equals(elementValue, "Update", StringComparison.OrdinalIgnoreCase))
			{
				change.WriteMode = WriteMode.Update;
			}
			else if (string.Equals(elementValue, "DeleteIfEmpty", StringComparison.OrdinalIgnoreCase))
			{
				change.WriteMode = WriteMode.DeleteIfEmpty;
			}
			else
			{
				if (!string.Equals(elementValue, "Delete", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(4485472U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: invalid write mode. writeMode:{0}", new object[] { elementValue });
					return false;
				}
				change.WriteMode = WriteMode.Delete;
			}
			return true;
		}

		// Token: 0x0601F1E7 RID: 127463 RVA: 0x00AB49FC File Offset: 0x00AB2BFC
		private bool GetCreateProperties(SyncChange change, XmlNode changeNode)
		{
			change.ResourceID = SyncUtils.GetElementValue(changeNode, "ResourceID");
			change.ParentResourceID = SyncUtils.GetElementValue(changeNode, "ParentResourceID");
			string elementValue = SyncUtils.GetElementValue(changeNode, "RelationshipName");
			change.RelationshipName = SPResourcePath.FromDecodedUrl(elementValue);
			change.ETag = SyncUtils.GetElementValue(changeNode, "ETag");
			if (string.IsNullOrWhiteSpace(change.ParentResourceID) || string.IsNullOrWhiteSpace(elementValue))
			{
				if (string.IsNullOrWhiteSpace(change.ResourceID))
				{
					return false;
				}
				if (string.IsNullOrWhiteSpace(change.ETag))
				{
					return false;
				}
			}
			if (change.ItemType == SyncItemType.Document)
			{
				this.GetDocumentStreams(change, changeNode);
			}
			this.GetChangeDateTime(change, changeNode);
			return true;
		}

		// Token: 0x0601F1E8 RID: 127464 RVA: 0x00AB4AA4 File Offset: 0x00AB2CA4
		private bool GetUpdateProperties(SyncChange change, XmlNode changeNode)
		{
			change.ResourceID = SyncUtils.GetElementValue(changeNode, "ResourceID");
			change.ParentResourceID = SyncUtils.GetElementValue(changeNode, "ParentResourceID");
			string elementValue = SyncUtils.GetElementValue(changeNode, "RelationshipName");
			change.RelationshipName = SPResourcePath.FromDecodedUrl(elementValue);
			change.ETag = SyncUtils.GetElementValue(changeNode, "ETag");
			if (string.IsNullOrWhiteSpace(change.ResourceID) || string.IsNullOrWhiteSpace(change.ETag))
			{
				return false;
			}
			this.GetChangeDateTime(change, changeNode);
			if (change.ItemType == SyncItemType.Document)
			{
				this.GetDocumentStreams(change, changeNode);
			}
			return true;
		}

		// Token: 0x0601F1E9 RID: 127465 RVA: 0x00AB4B34 File Offset: 0x00AB2D34
		private bool GetDocumentStreams(SyncChange change, XmlNode changeNode)
		{
			XmlNodeList xmlNodeList = changeNode.SelectNodes("DocumentStreams/DocumentStream");
			if (xmlNodeList == null || xmlNodeList.Count < 1)
			{
				return false;
			}
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				DocumentStream documentStream = this.GetDocumentStream(change, xmlNode);
				if (documentStream == null)
				{
					return false;
				}
				change.DefaultStream = documentStream;
			}
			return change.DefaultStream != null;
		}

		// Token: 0x0601F1EA RID: 127466 RVA: 0x00AB4BC8 File Offset: 0x00AB2DC8
		private DocumentStream GetDocumentStream(SyncChange change, XmlNode node)
		{
			string elementValue = SyncUtils.GetElementValue(node, "DocumentStreamName");
			if (string.IsNullOrWhiteSpace(elementValue))
			{
				return null;
			}
			XmlNodeList xmlNodeList = node.SelectNodes("StreamSegments/StreamSegment");
			if (xmlNodeList.Count == 0)
			{
				string elementValue2 = SyncUtils.GetElementValue(node, "MimeType");
				string elementValue3 = SyncUtils.GetElementValue(node, "FragmentSessionId");
				string elementValue4 = SyncUtils.GetElementValue(node, "DataSize");
				string elementValue5 = SyncUtils.GetElementValue(node, "XORHash");
				long num = SyncUtils.ToInt64(elementValue4);
				if (string.IsNullOrWhiteSpace(elementValue3))
				{
					return null;
				}
				Guid guid;
				if (!Guid.TryParse(elementValue3, out guid))
				{
					throw new ClientSyncBadRequestException("Fragment ID not recognized");
				}
				return new DocumentStream(elementValue, elementValue2, num, guid, (elementValue5 != null) ? Convert.FromBase64String(elementValue5) : null);
			}
			else
			{
				if (CRUDRequestValidator.DisableFileCopy)
				{
					throw new ClientSyncNotImplementedException("File copy is disabled");
				}
				if (change.WriteMode != WriteMode.Create)
				{
					throw new ClientSyncBadRequestException("File copy is only supported for WriteMode.Create");
				}
				if (change.ItemType != SyncItemType.Document)
				{
					throw new ClientSyncBadRequestException("Copy is supported only for documents");
				}
				if (xmlNodeList.Count > 1)
				{
					throw new ClientSyncBadRequestException("Multiple stream segments not supported");
				}
				XmlNode xmlNode = xmlNodeList[0];
				string elementValue6 = SyncUtils.GetElementValue(xmlNode, "Offset");
				if (string.IsNullOrEmpty(elementValue6) || !elementValue6.Equals("0", StringComparison.OrdinalIgnoreCase))
				{
					throw new ClientSyncBadRequestException("Offset must be 0");
				}
				string elementValue7 = SyncUtils.GetElementValue(xmlNode, "Length");
				long num2 = 0L;
				if (string.IsNullOrEmpty(elementValue7) || !long.TryParse(elementValue7, out num2))
				{
					throw new ClientSyncBadRequestException(string.Format("Invalid stream segment length [{0}]", elementValue7));
				}
				string elementValue8 = SyncUtils.GetElementValue(xmlNode, "SourceResourceID");
				if (string.IsNullOrEmpty(elementValue8))
				{
					throw new ClientSyncBadRequestException("Empty source resource id");
				}
				string elementValue9 = SyncUtils.GetElementValue(xmlNode, "SourceETag");
				if (string.IsNullOrEmpty(elementValue9))
				{
					throw new ClientSyncBadRequestException("Empty source ETag");
				}
				string elementValue10 = SyncUtils.GetElementValue(xmlNode, "SourceStreamName");
				if (string.IsNullOrEmpty(elementValue10) || !elementValue10.Equals("Default", StringComparison.OrdinalIgnoreCase))
				{
					throw new ClientSyncBadRequestException("Invalid source stream name");
				}
				StreamSegment streamSegment = new StreamSegment
				{
					Length = num2,
					SourceResourceId = elementValue8,
					SourceETag = elementValue9
				};
				return new DocumentStream(elementValue, streamSegment);
			}
		}

		// Token: 0x1700A07D RID: 41085
		// (get) Token: 0x0601F1EB RID: 127467 RVA: 0x00AB4DD6 File Offset: 0x00AB2FD6
		private static bool DisableFileCopy
		{
			get
			{
				return SPKillSwitch.IsActivated(CRUDRequestValidator.s_DisableFileCopy, "02/16/2017", "DisableFileCopy");
			}
		}

		// Token: 0x0601F1EC RID: 127468 RVA: 0x00AB4DEC File Offset: 0x00AB2FEC
		private bool GetDeleteProperties(SyncChange change, XmlNode changeNode)
		{
			change.ResourceID = SyncUtils.GetElementValue(changeNode, "ResourceID");
			change.ParentResourceID = SyncUtils.GetElementValue(changeNode, "ParentResourceID");
			string elementValue = SyncUtils.GetElementValue(changeNode, "RelationshipName");
			change.RelationshipName = SPResourcePath.FromDecodedUrl(elementValue);
			change.ETag = SyncUtils.GetElementValue(changeNode, "ETag");
			if (string.IsNullOrWhiteSpace(change.ResourceID) || string.IsNullOrWhiteSpace(change.ETag))
			{
				return false;
			}
			this.GetChangeDateTime(change, changeNode);
			return true;
		}

		// Token: 0x0601F1ED RID: 127469 RVA: 0x00AB4E6C File Offset: 0x00AB306C
		private void GetChangeDateTime(SyncChange change, XmlNode changeNode)
		{
			DateTime dateTime;
			if (this.GetChangeDateTime(changeNode, "DateCreatedOnClient", out dateTime))
			{
				change[SyncRecordField.DateCreatedOnClient] = dateTime;
			}
			if (this.GetChangeDateTime(changeNode, "DateModifiedOnClient", out dateTime))
			{
				change[SyncRecordField.DateModifiedOnClient] = dateTime;
			}
		}

		// Token: 0x0601F1EE RID: 127470 RVA: 0x00AB4EB4 File Offset: 0x00AB30B4
		private bool GetChangeDateTime(XmlNode changeNode, string dateTimeElementName, out DateTime dateTime)
		{
			dateTime = default(DateTime);
			string elementValue = SyncUtils.GetElementValue(changeNode, dateTimeElementName);
			return !string.IsNullOrWhiteSpace(elementValue) && DateTime.TryParse(elementValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime);
		}

		// Token: 0x0601F1EF RID: 127471 RVA: 0x00AB4EF0 File Offset: 0x00AB30F0
		private static string GetMimeBoundary(string contentType)
		{
			string text = null;
			if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("multipart/related", StringComparison.OrdinalIgnoreCase))
			{
				int num = contentType.IndexOf("boundary=\"", StringComparison.OrdinalIgnoreCase);
				if (num > 0)
				{
					num += "boundary=\"".Length;
					int num2 = contentType.IndexOf('"', num);
					if (num2 > 0)
					{
						text = contentType.Substring(num, num2 - num);
					}
				}
			}
			return text;
		}

		// Token: 0x04019A07 RID: 104967
		private const string CreateWriteMode = "Create";

		// Token: 0x04019A08 RID: 104968
		private const string UpdateWriteMode = "Update";

		// Token: 0x04019A09 RID: 104969
		private const string DeleteWriteMode = "Delete";

		// Token: 0x04019A0A RID: 104970
		private const string DeleteIfEmptyWriteMode = "DeleteIfEmpty";

		// Token: 0x04019A0B RID: 104971
		private const string DocumentStreamSelector = "DocumentStreams/DocumentStream";

		// Token: 0x04019A0C RID: 104972
		private const string StreamSegmentSelector = "StreamSegments/StreamSegment";

		// Token: 0x04019A0D RID: 104973
		private static Guid s_DisableFileCopy = new Guid("36723C56-C63E-45FC-AEF3-BCF6AA4DF83C");
	}
}
