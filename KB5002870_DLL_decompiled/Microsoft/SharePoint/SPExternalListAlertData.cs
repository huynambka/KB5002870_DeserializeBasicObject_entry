using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPExternalListAlertData
{
	private SPItemEventProperties itemProperties;

	private SPListItem item;

	private string bdcIdentity;

	internal static SPExternalListAlertData GetAlertData(SPItemEventProperties props)
	{
		return new SPExternalListAlertData(props);
	}

	internal string GetBdcIdentity()
	{
		if (bdcIdentity != null)
		{
			return bdcIdentity;
		}
		if (item != null)
		{
			bdcIdentity = (string)item["BdcIdentity"];
		}
		else
		{
			SPList list = itemProperties.List;
			SPListDataSource dataSource = list.DataSource;
			NotificationParser notificationParser = NotificationParserFactory.GetNotificationParser(dataSource.Entity, dataSource.LobSystemInstance, itemProperties.ExternalNotificationHeaders, itemProperties.ExternalNotificationMessage.ToArray());
			if (notificationParser == null)
			{
				ULS.SendTraceTag(1856157u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser was not be loaded. Failed to get BdcIdentity.");
				return null;
			}
			Identity val = null;
			try
			{
				val = notificationParser.ChangedItemIdentity;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1856158u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser failed to get Identity. Exception=" + ex.ToString());
				return null;
			}
			if (val == null)
			{
				ULS.SendTraceTag(1856159u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser failed to get Identity.");
				return null;
			}
			object[] identifierValues = val.GetIdentifierValues();
			bdcIdentity = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
		}
		return bdcIdentity;
	}

	internal string GetEventData()
	{
		string empty = string.Empty;
		if (item != null)
		{
			return GetEventDataWithItem();
		}
		return GetEventDataWithIdentity();
	}

	internal byte[] GetAcl(int userId)
	{
		int value = 1;
		SPBasePermissions value2 = SPBasePermissions.FullMask;
		byte[] array = null;
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		uint value3 = 65267u;
		ulong value4 = 1uL;
		binaryWriter.Write(value3);
		binaryWriter.Write(value4);
		binaryWriter.Write(value);
		binaryWriter.Write(userId);
		binaryWriter.Write((ulong)value2);
		binaryWriter.Flush();
		memoryStream.Flush();
		long length = memoryStream.Length;
		array = new byte[length];
		byte[] buffer = memoryStream.GetBuffer();
		Array.Copy(buffer, array, length);
		return array;
	}

	internal int GetEventType()
	{
		int result = 4097;
		switch (itemProperties.EventType)
		{
		case SPEventReceiverType.ItemAdded:
			result = 4097;
			break;
		case SPEventReceiverType.ItemUpdated:
			result = 8194;
			break;
		case SPEventReceiverType.ItemDeleted:
			result = 16388;
			break;
		}
		return result;
	}

	private string GetEventDataWithItem()
	{
		SPList list = itemProperties.List;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Fields);
		foreach (SPField field in list.Fields)
		{
			object obj = item[field.InternalName];
			xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Field);
			if (field.InternalName.Equals("BdcIdentity"))
			{
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, "BdcIdentity");
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Hidden, bool.TrueString);
			}
			else
			{
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, field.Title);
			}
			xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Type, SPExternalListNotificationConstants.StringType);
			xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.New, (obj != null) ? obj.ToString() : string.Empty);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		stringWriter.Flush();
		return stringWriter.GetStringBuilder().ToString();
	}

	private string GetEventDataWithIdentity()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		SPList list = itemProperties.List;
		string text = GetBdcIdentity();
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1856160u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Identity is not well formed.");
			throw new InvalidOperationException("Identity is not well formed");
		}
		object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
		Identity identity = new Identity(array);
		Dictionary<string, object> sPFieldIdentifierValueMap = SPExternalList.GetSPFieldIdentifierValueMap(list, identity);
		sPFieldIdentifierValueMap["BdcIdentity"] = text;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Fields);
		foreach (string key in sPFieldIdentifierValueMap.Keys)
		{
			object obj = sPFieldIdentifierValueMap[key];
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(key);
			xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Field);
			if (key.Equals("BdcIdentity"))
			{
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, "BdcIdentity");
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Hidden, bool.TrueString);
			}
			else
			{
				xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, fieldByInternalName.Title);
			}
			xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Type, SPExternalListNotificationConstants.StringType);
			xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.New, (obj != null) ? obj.ToString() : string.Empty);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		stringWriter.Flush();
		return stringWriter.GetStringBuilder().ToString();
	}

	private SPExternalListAlertData(SPItemEventProperties props)
	{
		if (props == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1856161u, ULSCat.msoulscat_WSS_DevEvents, "props", typeof(ArgumentNullException));
		}
		itemProperties = props;
		item = null;
		bdcIdentity = null;
		if (props.EventType != SPEventReceiverType.ItemDeleted)
		{
			try
			{
				item = props.ListItem;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1856162u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Failed to fetch ExternalListItem. Exception=" + ex.ToString());
				string message = SPResource.GetString("BusinessData_AlertMailFetchExternalItemFailed", ex.Message);
				SPTenantLogUtility.WriteLogEntry(1002, 1, message);
			}
			if (item == null)
			{
				ULS.SendTraceTag(1856163u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Failed to fetch ExternalListItem.");
			}
		}
	}
}
