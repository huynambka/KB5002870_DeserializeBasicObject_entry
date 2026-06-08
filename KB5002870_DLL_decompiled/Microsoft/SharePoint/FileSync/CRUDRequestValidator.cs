using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities.Mime;

namespace Microsoft.SharePoint.FileSync;

internal class CRUDRequestValidator : SyncRequestValidator
{
	private const string CreateWriteMode = "Create";

	private const string UpdateWriteMode = "Update";

	private const string DeleteWriteMode = "Delete";

	private const string DeleteIfEmptyWriteMode = "DeleteIfEmpty";

	private const string DocumentStreamSelector = "DocumentStreams/DocumentStream";

	private const string StreamSegmentSelector = "StreamSegments/StreamSegment";

	private static Guid s_DisableFileCopy = new Guid("36723C56-C63E-45FC-AEF3-BCF6AA4DF83C");

	private static bool DisableFileCopy => SPKillSwitch.IsActivated(s_DisableFileCopy, "02/16/2017", "DisableFileCopy");

	protected override bool IsRequestValid()
	{
		if (!IsCrudRequest(out var isMultipart) || !IsValidPayload(isMultipart))
		{
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}
		base.IsDiffGram = base.RequestHeaders.ContainsKey(HeaderType.ContentType) && base.RequestHeaders[HeaderType.ContentType].Equals("application/Delta", StringComparison.OrdinalIgnoreCase);
		base.StatusCode = HttpStatusCode.OK;
		return true;
	}

	private bool IsValidPayload(bool isMultipart)
	{
		if (isMultipart)
		{
			return IsValidMultipartPayload();
		}
		return IsValidPayloadXml(base.RequestPayload);
	}

	private bool IsValidMultipartPayload()
	{
		MimeReader mimeReader = null;
		try
		{
			string mimeBoundary = GetMimeBoundary(base.RequestHeaders[HeaderType.ContentType]);
			if (!string.IsNullOrEmpty(mimeBoundary))
			{
				mimeReader = new MimeReader(base.RequestPayload, mimeBoundary);
				if (mimeReader.ReadNextPart())
				{
					int num = 2048;
					int remaining = num;
					MimeHeaders mimeHeaders = mimeReader.ReadHeaders(num, ref remaining);
					if (mimeHeaders.ContentType != null && "Application/Web3s+xml".Equals(mimeHeaders.ContentType.Value, StringComparison.OrdinalIgnoreCase))
					{
						if (IsValidPayloadXml(mimeReader.GetContentStream()))
						{
							while (mimeReader.ReadNextPart())
							{
								MimeHeaders mimeHeaders2 = mimeReader.ReadHeaders(num, ref remaining);
								if (mimeHeaders2.ContentID != null && !string.IsNullOrEmpty(mimeHeaders2.ContentID.Value))
								{
									string value = mimeHeaders2.ContentID.Value;
									if (value.StartsWith("<", StringComparison.Ordinal) && value.EndsWith(":Default>", StringComparison.Ordinal))
									{
										MemoryStream memoryStream = null;
										value = value.Substring(1, value.Length - "<".Length - ":Default>".Length).Trim('"');
										if (Guid.TryParse(value, out var result))
										{
											foreach (SyncChange syncChange in base.SyncChanges)
											{
												if (syncChange.ItemType == SyncItemType.Document && (syncChange.WriteMode == WriteMode.Create || syncChange.WriteMode == WriteMode.Update) && result == syncChange.FragmentSessionID)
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
											base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Stream with Content-ID: '{0}' is not related to any change in the request XML.", new object[1] { mimeHeaders2.ContentID.Value });
											break;
										}
										if (memoryStream.Length > 26214400)
										{
											base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Stream with Content-ID: '{0}' is too large. Allowed maximum size is {1} bytes.", new object[2]
											{
												mimeHeaders2.ContentID.Value,
												26214400L
											});
											break;
										}
										continue;
									}
									base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Invalid Content-ID: {0}", new object[1] { mimeHeaders2.ContentID.Value });
									break;
								}
								base.ErrorMessage = "Content-ID is missing from MIME part.";
								break;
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
			base.ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Failed to parse multipart MIME request. Error: {0}", new object[1] { ex });
		}
		finally
		{
			mimeReader?.Close();
		}
		return string.IsNullOrEmpty(base.ErrorMessage);
	}

	private bool IsValidPayloadXml(Stream stream)
	{
		XmlDocument payloadXmlDoc = new XmlDocument();
		if (!LoadPayloadXml(payloadXmlDoc, stream))
		{
			base.ErrorMessage = "Loading payload Xml failed.";
			return false;
		}
		base.SyncChanges = GetSyncChanges(payloadXmlDoc);
		if (base.SyncChanges != null)
		{
			return true;
		}
		base.ErrorMessage = "Invalid CRUD payload Xml.";
		return false;
	}

	private bool LoadPayloadXml(XmlDocument payloadXmlDoc, Stream stream)
	{
		try
		{
			SyncUtils.LoadXmlDoc(payloadXmlDoc, stream);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendExceptionTag(4248656u, ULSCat.msoulscat_WSS_SkySync, ex);
			return false;
		}
		catch (XmlException ex2)
		{
			ULS.SendExceptionTag(4248657u, ULSCat.msoulscat_WSS_SkySync, ex2);
			return false;
		}
		return true;
	}

	private SyncChangeBatch GetSyncChanges(XmlDocument payloadXmlDoc)
	{
		XmlNode documentElement = payloadXmlDoc.DocumentElement;
		if (!SyncUtils.HasChildElement(documentElement))
		{
			return null;
		}
		SyncChangeBatch syncChangeBatch = new SyncChangeBatch(base.SyncToken, base.SyncViewType);
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			if (SyncUtils.IsElementNode(childNode) && !AddChange(syncChangeBatch, childNode, base.ModifierIdentity))
			{
				return null;
			}
		}
		return syncChangeBatch;
	}

	private bool AddChange(SyncChangeBatch changeList, XmlNode changeNode, KeyValuePair<string, string> modifierIdentity)
	{
		SyncChange syncChange = new SyncChange(changeList.View);
		if (!SetItemType(syncChange, changeNode) || !SetWriteMode(syncChange, changeNode))
		{
			return false;
		}
		bool flag = false;
		switch (syncChange.WriteMode)
		{
		case WriteMode.Create:
			flag = GetCreateProperties(syncChange, changeNode);
			break;
		case WriteMode.Update:
			flag = GetUpdateProperties(syncChange, changeNode);
			break;
		case WriteMode.Delete:
		case WriteMode.DeleteIfEmpty:
			flag = GetDeleteProperties(syncChange, changeNode);
			break;
		default:
			ULS.SendTraceTag(4485470u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: invalid write mode. WriteMode={0}", syncChange.WriteMode);
			return false;
		}
		syncChange[SyncRecordField.ModifierIdentity] = modifierIdentity;
		if (flag)
		{
			changeList.Add(syncChange);
		}
		return flag;
	}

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
				ULS.SendTraceTag(4485471u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: Invalid item type. changeNode.Name:[{0}]", changeNode.Name);
				return false;
			}
			change.ItemType = SyncItemType.Document;
		}
		return true;
	}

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
				ULS.SendTraceTag(4485472u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CRUDRequestValidator.IsRequestValid: invalid write mode. writeMode:{0}", elementValue);
				return false;
			}
			change.WriteMode = WriteMode.Delete;
		}
		return true;
	}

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
			GetDocumentStreams(change, changeNode);
		}
		GetChangeDateTime(change, changeNode);
		return true;
	}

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
		GetChangeDateTime(change, changeNode);
		if (change.ItemType == SyncItemType.Document)
		{
			GetDocumentStreams(change, changeNode);
		}
		return true;
	}

	private bool GetDocumentStreams(SyncChange change, XmlNode changeNode)
	{
		XmlNodeList xmlNodeList = changeNode.SelectNodes("DocumentStreams/DocumentStream");
		if (xmlNodeList == null || xmlNodeList.Count < 1)
		{
			return false;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			DocumentStream documentStream = GetDocumentStream(change, item);
			if (documentStream == null)
			{
				return false;
			}
			change.DefaultStream = documentStream;
		}
		return change.DefaultStream != null;
	}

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
			long size = SyncUtils.ToInt64(elementValue4);
			if (string.IsNullOrWhiteSpace(elementValue3))
			{
				return null;
			}
			if (!Guid.TryParse(elementValue3, out var result))
			{
				throw new ClientSyncBadRequestException("Fragment ID not recognized");
			}
			return new DocumentStream(elementValue, elementValue2, size, result, (elementValue5 != null) ? Convert.FromBase64String(elementValue5) : null);
		}
		if (DisableFileCopy)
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
		XmlNode parentElem = xmlNodeList[0];
		string elementValue6 = SyncUtils.GetElementValue(parentElem, "Offset");
		if (string.IsNullOrEmpty(elementValue6) || !elementValue6.Equals("0", StringComparison.OrdinalIgnoreCase))
		{
			throw new ClientSyncBadRequestException("Offset must be 0");
		}
		string elementValue7 = SyncUtils.GetElementValue(parentElem, "Length");
		long result2 = 0L;
		if (string.IsNullOrEmpty(elementValue7) || !long.TryParse(elementValue7, out result2))
		{
			throw new ClientSyncBadRequestException($"Invalid stream segment length [{elementValue7}]");
		}
		string elementValue8 = SyncUtils.GetElementValue(parentElem, "SourceResourceID");
		if (string.IsNullOrEmpty(elementValue8))
		{
			throw new ClientSyncBadRequestException("Empty source resource id");
		}
		string elementValue9 = SyncUtils.GetElementValue(parentElem, "SourceETag");
		if (string.IsNullOrEmpty(elementValue9))
		{
			throw new ClientSyncBadRequestException("Empty source ETag");
		}
		string elementValue10 = SyncUtils.GetElementValue(parentElem, "SourceStreamName");
		if (string.IsNullOrEmpty(elementValue10) || !elementValue10.Equals("Default", StringComparison.OrdinalIgnoreCase))
		{
			throw new ClientSyncBadRequestException("Invalid source stream name");
		}
		StreamSegment streamSegment = new StreamSegment();
		streamSegment.Length = result2;
		streamSegment.SourceResourceId = elementValue8;
		streamSegment.SourceETag = elementValue9;
		StreamSegment segment = streamSegment;
		return new DocumentStream(elementValue, segment);
	}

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
		GetChangeDateTime(change, changeNode);
		return true;
	}

	private void GetChangeDateTime(SyncChange change, XmlNode changeNode)
	{
		if (GetChangeDateTime(changeNode, "DateCreatedOnClient", out var dateTime))
		{
			change[SyncRecordField.DateCreatedOnClient] = dateTime;
		}
		if (GetChangeDateTime(changeNode, "DateModifiedOnClient", out dateTime))
		{
			change[SyncRecordField.DateModifiedOnClient] = dateTime;
		}
	}

	private bool GetChangeDateTime(XmlNode changeNode, string dateTimeElementName, out DateTime dateTime)
	{
		dateTime = default(DateTime);
		string elementValue = SyncUtils.GetElementValue(changeNode, dateTimeElementName);
		if (string.IsNullOrWhiteSpace(elementValue) || !DateTime.TryParse(elementValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime))
		{
			return false;
		}
		return true;
	}

	private static string GetMimeBoundary(string contentType)
	{
		string result = null;
		if (!string.IsNullOrEmpty(contentType) && contentType.StartsWith("multipart/related", StringComparison.OrdinalIgnoreCase))
		{
			int num = contentType.IndexOf("boundary=\"", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				num += "boundary=\"".Length;
				int num2 = contentType.IndexOf('"', num);
				if (num2 > 0)
				{
					result = contentType.Substring(num, num2 - num);
				}
			}
		}
		return result;
	}
}
