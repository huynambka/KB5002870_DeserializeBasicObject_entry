using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200177B RID: 6011
	internal class EventReceiverSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F935 RID: 63797 RVA: 0x00617098 File Offset: 0x00615298
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			XmlElement xmlElement = (XmlElement)info.GetValue("EventReceiver", typeof(XmlElement));
			SPEventReceiverDefinitionCollection eventReceiverCollection = this.GetEventReceiverCollection(xmlElement, obj);
			if (eventReceiverCollection != null)
			{
				if (eventReceiverCollection.HostType == SPEventHostType.List)
				{
					SPList splist = (SPList)eventReceiverCollection.Host;
					if (splist.HasExternalDataSource)
					{
						return null;
					}
				}
				SPEventReceiverDefinition speventReceiverDefinition = this.GetEventReceiver(eventReceiverCollection, xmlElement);
				if (speventReceiverDefinition == null)
				{
					speventReceiverDefinition = this.CreateEventReceiver(eventReceiverCollection, xmlElement);
				}
				this.UpdateEventReceiver(speventReceiverDefinition, xmlElement);
			}
			return null;
		}

		// Token: 0x0600F936 RID: 63798 RVA: 0x0061711C File Offset: 0x0061531C
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			if (obj is SPEventReceiverDefinition)
			{
				this.GetDataFromObjectModel(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600F937 RID: 63799 RVA: 0x00617174 File Offset: 0x00615374
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			if ((SPEventReceiverSource)dataRow.ItemArray[13] == SPEventReceiverSource.Generic)
			{
				info.AddValue("Id", dataRow.ItemArray[0]);
				info.AddValue("Name", dataRow.ItemArray[3]);
				info.AddValue("WebId", dataRow.ItemArray[2]);
				info.AddValue("HostId", dataRow.ItemArray[1]);
				info.AddValue("HostType", (SPEventHostType)dataRow.ItemArray[4]);
				if (!(dataRow.ItemArray[5] is DBNull))
				{
					info.AddValue("ItemId", dataRow.ItemArray[5]);
				}
				info.AddValue("Synchronization", (SPEventReceiverSynchronization)dataRow.ItemArray[6]);
				info.AddValue("Type", (SPEventReceiverType)dataRow.ItemArray[7]);
				info.AddValue("SequenceNumber", dataRow.ItemArray[8]);
				info.AddValue("Url", dataRow.ItemArray[9]);
				info.AddValue("Assembly", dataRow.ItemArray[10]);
				info.AddValue("Class", dataRow.ItemArray[11]);
				if (!(dataRow.ItemArray[14] is DBNull))
				{
					info.AddValue("SolutionId", dataRow.ItemArray[14]);
				}
				if (!(dataRow.ItemArray[15] is DBNull))
				{
					info.AddValue("Data", dataRow.ItemArray[15]);
				}
				if (!(dataRow.ItemArray[16] is DBNull))
				{
					info.AddValue("Filter", dataRow.ItemArray[16]);
				}
				info.AddValue("Credential", dataRow.ItemArray[17]);
			}
		}

		// Token: 0x0600F938 RID: 63800 RVA: 0x00617334 File Offset: 0x00615534
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
			info.AddValue("Id", speventReceiverDefinition.Id);
			info.AddValue("Name", speventReceiverDefinition.Name);
			info.AddValue("WebId", speventReceiverDefinition.WebId);
			info.AddValue("HostId", speventReceiverDefinition.HostId);
			info.AddValue("HostType", speventReceiverDefinition.HostType);
			info.AddValue("Synchronization", speventReceiverDefinition.Synchronization);
			info.AddValue("Type", speventReceiverDefinition.Type);
			info.AddValue("SequenceNumber", speventReceiverDefinition.SequenceNumber);
			info.AddValue("Url", speventReceiverDefinition.Url);
			info.AddValue("Assembly", speventReceiverDefinition.Assembly);
			info.AddValue("Class", speventReceiverDefinition.Class);
			if (speventReceiverDefinition.SolutionIdInWsp != Guid.Empty)
			{
				info.AddValue("SolutionId", speventReceiverDefinition.SolutionIdInWsp);
			}
			if (speventReceiverDefinition.Data != null)
			{
				info.AddValue("Data", speventReceiverDefinition.Data);
			}
			if (speventReceiverDefinition.Filter != null)
			{
				info.AddValue("Filter", speventReceiverDefinition.Filter);
			}
			info.AddValue("Credential", speventReceiverDefinition.Credential);
		}

		// Token: 0x0600F939 RID: 63801 RVA: 0x0061748C File Offset: 0x0061568C
		private SPEventReceiverDefinitionCollection GetEventReceiverCollection(XmlElement eventReceiverData, object obj)
		{
			SPEventReceiverDefinitionCollection speventReceiverDefinitionCollection = null;
			SPWeb spweb = obj as SPWeb;
			SPEventHostType speventHostType = (SPEventHostType)Enum.Parse(typeof(SPEventHostType), eventReceiverData.GetAttribute("HostType"));
			if (speventHostType == SPEventHostType.List)
			{
				SPList splist = obj as SPList;
				if (splist != null)
				{
					speventReceiverDefinitionCollection = splist.EventReceivers;
				}
			}
			else if (speventHostType == SPEventHostType.Web)
			{
				if (spweb != null)
				{
					speventReceiverDefinitionCollection = spweb.EventReceivers;
				}
			}
			else if (speventHostType == SPEventHostType.Site)
			{
				if (spweb != null)
				{
					speventReceiverDefinitionCollection = spweb.Site.EventReceivers;
				}
			}
			else if (speventHostType == SPEventHostType.ContentType)
			{
				SPContentType spcontentType = obj as SPContentType;
				if (spcontentType != null)
				{
					speventReceiverDefinitionCollection = spcontentType.EventReceivers;
				}
			}
			else
			{
				if (speventHostType != SPEventHostType.ListItem)
				{
					return null;
				}
				SPListItem splistItem = obj as SPListItem;
				if (splistItem != null)
				{
					speventReceiverDefinitionCollection = splistItem.File.EventReceivers;
				}
			}
			if (speventReceiverDefinitionCollection == null)
			{
				string attribute = eventReceiverData.GetAttribute("Name");
				string @string = SPResource.GetString("InvalidEventReceiverHostType", new object[]
				{
					attribute,
					speventHostType.ToString()
				});
				SPImportObject spimportObject = new SPImportObject();
				spimportObject.SourceUrl = attribute;
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, @string);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw new SPException(@string);
				}
			}
			return speventReceiverDefinitionCollection;
		}

		// Token: 0x0600F93A RID: 63802 RVA: 0x006175B0 File Offset: 0x006157B0
		private SPEventReceiverDefinition GetEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, XmlElement eventReceiverData)
		{
			SPEventReceiverDefinition speventReceiverDefinition = null;
			Guid guid = new Guid(eventReceiverData.GetAttribute("HostId"));
			SPEventHostType speventHostType = (SPEventHostType)Enum.Parse(typeof(SPEventHostType), eventReceiverData.GetAttribute("HostType"));
			if (base.ImportSettings.RetainObjectIdentity && !base.ImportObjectManager.IsSystemObject(guid, EventReceiverSerializer.ConvertHostTypeToSPObjectType(speventHostType)))
			{
				Guid guid2 = new Guid(eventReceiverData.GetAttribute("Id"));
				if (eventReceivers.EventReceiverDefinitionExist(guid2))
				{
					speventReceiverDefinition = eventReceivers[guid2];
				}
			}
			else
			{
				SPEventReceiverSynchronization speventReceiverSynchronization = SPEventReceiverDefinition.ParseEventReceiverSynchronization(eventReceiverData.GetAttribute("Synchronization"));
				SPEventReceiverType speventReceiverType = (SPEventReceiverType)Enum.Parse(typeof(SPEventReceiverType), eventReceiverData.GetAttribute("Type"));
				string attribute = eventReceiverData.GetAttribute("Url");
				string attribute2 = eventReceiverData.GetAttribute("Assembly");
				string attribute3 = eventReceiverData.GetAttribute("Class");
				string attribute4 = eventReceiverData.GetAttribute("SolutionId");
				Guid guid3 = (string.IsNullOrEmpty(attribute4) ? Guid.Empty : new Guid(attribute4));
				int num = int.Parse(eventReceiverData.GetAttribute("SequenceNumber"), NumberStyles.None, CultureInfo.InvariantCulture);
				foreach (object obj in eventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition2 = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition2.Synchronization == speventReceiverSynchronization && speventReceiverDefinition2.Type == speventReceiverType && (speventReceiverDefinition2.Url == attribute || (string.IsNullOrEmpty(speventReceiverDefinition2.Url) && string.IsNullOrEmpty(attribute))) && speventReceiverDefinition2.Assembly == attribute2 && speventReceiverDefinition2.Class == attribute3 && speventReceiverDefinition2.SequenceNumber == num && speventReceiverDefinition2.SolutionIdInWsp == guid3)
					{
						speventReceiverDefinition = speventReceiverDefinition2;
						break;
					}
				}
			}
			return speventReceiverDefinition;
		}

		// Token: 0x0600F93B RID: 63803 RVA: 0x006177A4 File Offset: 0x006159A4
		private SPEventReceiverDefinition CreateEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, XmlElement eventReceiverData)
		{
			Guid guid;
			if (base.ImportSettings.RetainObjectIdentity)
			{
				guid = new Guid(eventReceiverData.GetAttribute("Id"));
			}
			else
			{
				guid = Guid.NewGuid();
			}
			SPEventReceiverDefinition speventReceiverDefinition = eventReceivers.Add(guid);
			speventReceiverDefinition.Type = (SPEventReceiverType)Enum.Parse(typeof(SPEventReceiverType), eventReceiverData.GetAttribute("Type"));
			return speventReceiverDefinition;
		}

		// Token: 0x0600F93C RID: 63804 RVA: 0x00617808 File Offset: 0x00615A08
		private void UpdateEventReceiver(SPEventReceiverDefinition eventReceiver, XmlElement eventReceiverData)
		{
			string attribute = eventReceiverData.GetAttribute("SolutionId");
			if (!string.IsNullOrEmpty(attribute) && attribute != Guid.Empty.ToString())
			{
				return;
			}
			eventReceiver.Synchronization = SPEventReceiverDefinition.ParseEventReceiverSynchronization(eventReceiverData.GetAttribute("Synchronization"));
			eventReceiver.Url = eventReceiverData.GetAttribute("Url");
			eventReceiver.Assembly = eventReceiverData.GetAttribute("Assembly");
			eventReceiver.Class = eventReceiverData.GetAttribute("Class");
			eventReceiver.SolutionIdInWsp = Guid.Empty;
			eventReceiver.SequenceNumber = int.Parse(eventReceiverData.GetAttribute("SequenceNumber"), NumberStyles.None, CultureInfo.InvariantCulture);
			eventReceiver.Name = eventReceiverData.GetAttribute("Name");
			if (eventReceiverData.HasAttribute("Data"))
			{
				eventReceiver.Data = eventReceiverData.GetAttribute("Data");
			}
			if (eventReceiverData.HasAttribute("Filter"))
			{
				eventReceiver.Filter = eventReceiverData.GetAttribute("Filter");
			}
			eventReceiver.Credential = int.Parse(eventReceiverData.GetAttribute("Credential"), NumberStyles.None, CultureInfo.InvariantCulture);
			try
			{
				eventReceiver.UpdateInternal(true);
			}
			catch (ArgumentException)
			{
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot update event receiver because: {0}", new object[] { ex.Message }));
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}

		// Token: 0x0600F93D RID: 63805 RVA: 0x0061798C File Offset: 0x00615B8C
		private static SPObjectType ConvertHostTypeToSPObjectType(SPEventHostType hostType)
		{
			SPObjectType spobjectType;
			switch (hostType)
			{
			case SPEventHostType.Site:
				spobjectType = SPObjectType.Min;
				break;
			case SPEventHostType.Web:
				spobjectType = SPObjectType.Web;
				break;
			case SPEventHostType.List:
				spobjectType = SPObjectType.List;
				break;
			case SPEventHostType.ListItem:
				spobjectType = SPObjectType.ListItem;
				break;
			case SPEventHostType.ContentType:
				spobjectType = SPObjectType.ContentType;
				break;
			default:
				spobjectType = SPObjectType.Invalid;
				break;
			}
			return spobjectType;
		}
	}
}
