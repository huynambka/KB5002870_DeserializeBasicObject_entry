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

namespace Microsoft.SharePoint
{
	// Token: 0x020013B3 RID: 5043
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPExternalListAlertData
	{
		// Token: 0x0600C9C4 RID: 51652 RVA: 0x0050B170 File Offset: 0x00509370
		internal static SPExternalListAlertData GetAlertData(SPItemEventProperties props)
		{
			return new SPExternalListAlertData(props);
		}

		// Token: 0x0600C9C5 RID: 51653 RVA: 0x0050B178 File Offset: 0x00509378
		internal string GetBdcIdentity()
		{
			if (this.bdcIdentity != null)
			{
				return this.bdcIdentity;
			}
			if (this.item != null)
			{
				this.bdcIdentity = (string)this.item["BdcIdentity"];
			}
			else
			{
				SPList list = this.itemProperties.List;
				SPListDataSource dataSource = list.DataSource;
				NotificationParser notificationParser = NotificationParserFactory.GetNotificationParser(dataSource.Entity, dataSource.LobSystemInstance, this.itemProperties.ExternalNotificationHeaders, this.itemProperties.ExternalNotificationMessage.ToArray<byte>());
				if (notificationParser == null)
				{
					ULS.SendTraceTag(1856157U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser was not be loaded. Failed to get BdcIdentity.");
					return null;
				}
				Identity identity = null;
				try
				{
					identity = notificationParser.ChangedItemIdentity;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1856158U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser failed to get Identity. Exception=" + ex.ToString());
					return null;
				}
				if (identity == null)
				{
					ULS.SendTraceTag(1856159U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "NotificationParser failed to get Identity.");
					return null;
				}
				object[] identifierValues = identity.GetIdentifierValues();
				this.bdcIdentity = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
			}
			IL_00F6:
			return this.bdcIdentity;
		}

		// Token: 0x0600C9C6 RID: 51654 RVA: 0x0050B294 File Offset: 0x00509494
		internal string GetEventData()
		{
			string text = string.Empty;
			if (this.item != null)
			{
				text = this.GetEventDataWithItem();
			}
			else
			{
				text = this.GetEventDataWithIdentity();
			}
			return text;
		}

		// Token: 0x0600C9C7 RID: 51655 RVA: 0x0050B2C0 File Offset: 0x005094C0
		internal byte[] GetAcl(int userId)
		{
			int num = 1;
			SPBasePermissions spbasePermissions = SPBasePermissions.FullMask;
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					uint num2 = 65267U;
					ulong num3 = 1UL;
					binaryWriter.Write(num2);
					binaryWriter.Write(num3);
					binaryWriter.Write(num);
					binaryWriter.Write(userId);
					binaryWriter.Write((ulong)spbasePermissions);
					binaryWriter.Flush();
					memoryStream.Flush();
					long length = memoryStream.Length;
					byte[] array = new byte[length];
					byte[] buffer = memoryStream.GetBuffer();
					Array.Copy(buffer, array, length);
					array2 = array;
				}
			}
			return array2;
		}

		// Token: 0x0600C9C8 RID: 51656 RVA: 0x0050B388 File Offset: 0x00509588
		internal int GetEventType()
		{
			int num = 4097;
			switch (this.itemProperties.EventType)
			{
			case SPEventReceiverType.ItemAdded:
				num = 4097;
				break;
			case SPEventReceiverType.ItemUpdated:
				num = 8194;
				break;
			case SPEventReceiverType.ItemDeleted:
				num = 16388;
				break;
			}
			return num;
		}

		// Token: 0x0600C9C9 RID: 51657 RVA: 0x0050B3D8 File Offset: 0x005095D8
		private string GetEventDataWithItem()
		{
			SPList list = this.itemProperties.List;
			string text;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Fields);
					foreach (object obj in list.Fields)
					{
						SPField spfield = (SPField)obj;
						object obj2 = this.item[spfield.InternalName];
						xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Field);
						if (spfield.InternalName.Equals("BdcIdentity"))
						{
							xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, "BdcIdentity");
							xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Hidden, bool.TrueString);
						}
						else
						{
							xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Name, spfield.Title);
						}
						xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.Type, SPExternalListNotificationConstants.StringType);
						xmlTextWriter.WriteAttributeString(SPExternalListNotificationConstants.New, (obj2 != null) ? obj2.ToString() : string.Empty);
						xmlTextWriter.WriteEndElement();
					}
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.Flush();
					stringWriter.Flush();
					text = stringWriter.GetStringBuilder().ToString();
				}
			}
			return text;
		}

		// Token: 0x0600C9CA RID: 51658 RVA: 0x0050B56C File Offset: 0x0050976C
		private string GetEventDataWithIdentity()
		{
			SPList list = this.itemProperties.List;
			string text = this.GetBdcIdentity();
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1856160U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Identity is not well formed.");
				throw new InvalidOperationException("Identity is not well formed");
			}
			object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
			Identity identity = new Identity(array);
			Dictionary<string, object> spfieldIdentifierValueMap = SPExternalList.GetSPFieldIdentifierValueMap(list, identity);
			spfieldIdentifierValueMap["BdcIdentity"] = text;
			string text4;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Fields);
					foreach (string text2 in spfieldIdentifierValueMap.Keys)
					{
						object obj = spfieldIdentifierValueMap[text2];
						SPField fieldByInternalName = list.Fields.GetFieldByInternalName(text2);
						xmlTextWriter.WriteStartElement(SPExternalListNotificationConstants.Field);
						if (text2.Equals("BdcIdentity"))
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
					string text3 = stringWriter.GetStringBuilder().ToString();
					text4 = text3;
				}
			}
			return text4;
		}

		// Token: 0x0600C9CB RID: 51659 RVA: 0x0050B764 File Offset: 0x00509964
		private SPExternalListAlertData(SPItemEventProperties props)
		{
			if (props == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856161U, ULSCat.msoulscat_WSS_DevEvents, "props", typeof(ArgumentNullException));
			}
			this.itemProperties = props;
			this.item = null;
			this.bdcIdentity = null;
			if (props.EventType != SPEventReceiverType.ItemDeleted)
			{
				try
				{
					this.item = props.ListItem;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1856162U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Failed to fetch ExternalListItem. Exception=" + ex.ToString());
					string @string = SPResource.GetString("BusinessData_AlertMailFetchExternalItemFailed", new object[] { ex.Message });
					SPTenantLogUtility.WriteLogEntry(1002, 1, @string);
				}
				if (this.item == null)
				{
					ULS.SendTraceTag(1856163U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Failed to fetch ExternalListItem.");
				}
			}
		}

		// Token: 0x04008230 RID: 33328
		private SPItemEventProperties itemProperties;

		// Token: 0x04008231 RID: 33329
		private SPListItem item;

		// Token: 0x04008232 RID: 33330
		private string bdcIdentity;
	}
}
