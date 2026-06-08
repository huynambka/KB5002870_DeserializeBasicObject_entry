using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class EventReceiverSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		XmlElement eventReceiverData = (XmlElement)info.GetValue("EventReceiver", typeof(XmlElement));
		SPEventReceiverDefinitionCollection eventReceiverCollection = GetEventReceiverCollection(eventReceiverData, obj);
		if (eventReceiverCollection != null)
		{
			if (eventReceiverCollection.HostType == SPEventHostType.List)
			{
				SPList sPList = (SPList)eventReceiverCollection.Host;
				if (sPList.HasExternalDataSource)
				{
					return null;
				}
			}
			SPEventReceiverDefinition sPEventReceiverDefinition = GetEventReceiver(eventReceiverCollection, eventReceiverData);
			if (sPEventReceiverDefinition == null)
			{
				sPEventReceiverDefinition = CreateEventReceiver(eventReceiverCollection, eventReceiverData);
			}
			UpdateEventReceiver(sPEventReceiverDefinition, eventReceiverData);
		}
		return null;
	}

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
			GetDataFromDataSet(obj, info, context);
			return;
		}
		if (obj is SPEventReceiverDefinition)
		{
			GetDataFromObjectModel(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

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

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = (SPEventReceiverDefinition)obj;
		info.AddValue("Id", sPEventReceiverDefinition.Id);
		info.AddValue("Name", sPEventReceiverDefinition.Name);
		info.AddValue("WebId", sPEventReceiverDefinition.WebId);
		info.AddValue("HostId", sPEventReceiverDefinition.HostId);
		info.AddValue("HostType", sPEventReceiverDefinition.HostType);
		info.AddValue("Synchronization", sPEventReceiverDefinition.Synchronization);
		info.AddValue("Type", sPEventReceiverDefinition.Type);
		info.AddValue("SequenceNumber", sPEventReceiverDefinition.SequenceNumber);
		info.AddValue("Url", sPEventReceiverDefinition.Url);
		info.AddValue("Assembly", sPEventReceiverDefinition.Assembly);
		info.AddValue("Class", sPEventReceiverDefinition.Class);
		if (sPEventReceiverDefinition.SolutionIdInWsp != Guid.Empty)
		{
			info.AddValue("SolutionId", sPEventReceiverDefinition.SolutionIdInWsp);
		}
		if (sPEventReceiverDefinition.Data != null)
		{
			info.AddValue("Data", sPEventReceiverDefinition.Data);
		}
		if (sPEventReceiverDefinition.Filter != null)
		{
			info.AddValue("Filter", sPEventReceiverDefinition.Filter);
		}
		info.AddValue("Credential", sPEventReceiverDefinition.Credential);
	}

	private SPEventReceiverDefinitionCollection GetEventReceiverCollection(XmlElement eventReceiverData, object obj)
	{
		SPEventReceiverDefinitionCollection sPEventReceiverDefinitionCollection = null;
		SPWeb sPWeb = obj as SPWeb;
		SPEventHostType sPEventHostType = (SPEventHostType)Enum.Parse(typeof(SPEventHostType), eventReceiverData.GetAttribute("HostType"));
		switch (sPEventHostType)
		{
		case SPEventHostType.List:
			if (obj is SPList sPList)
			{
				sPEventReceiverDefinitionCollection = sPList.EventReceivers;
			}
			break;
		case SPEventHostType.Web:
			if (sPWeb != null)
			{
				sPEventReceiverDefinitionCollection = sPWeb.EventReceivers;
			}
			break;
		case SPEventHostType.Site:
			if (sPWeb != null)
			{
				sPEventReceiverDefinitionCollection = sPWeb.Site.EventReceivers;
			}
			break;
		case SPEventHostType.ContentType:
			if (obj is SPContentType sPContentType)
			{
				sPEventReceiverDefinitionCollection = sPContentType.EventReceivers;
			}
			break;
		case SPEventHostType.ListItem:
			if (obj is SPListItem sPListItem)
			{
				sPEventReceiverDefinitionCollection = sPListItem.File.EventReceivers;
			}
			break;
		default:
			return null;
		}
		if (sPEventReceiverDefinitionCollection == null)
		{
			string attribute = eventReceiverData.GetAttribute("Name");
			string text = SPResource.GetString("InvalidEventReceiverHostType", attribute, sPEventHostType.ToString());
			SPImportObject sPImportObject = new SPImportObject();
			sPImportObject.SourceUrl = attribute;
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, text);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw new SPException(text);
			}
		}
		return sPEventReceiverDefinitionCollection;
	}

	private SPEventReceiverDefinition GetEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, XmlElement eventReceiverData)
	{
		SPEventReceiverDefinition result = null;
		Guid objectId = new Guid(eventReceiverData.GetAttribute("HostId"));
		SPEventHostType hostType = (SPEventHostType)Enum.Parse(typeof(SPEventHostType), eventReceiverData.GetAttribute("HostType"));
		if (base.ImportSettings.RetainObjectIdentity && !base.ImportObjectManager.IsSystemObject(objectId, ConvertHostTypeToSPObjectType(hostType)))
		{
			Guid eventReceiverId = new Guid(eventReceiverData.GetAttribute("Id"));
			if (eventReceivers.EventReceiverDefinitionExist(eventReceiverId))
			{
				result = eventReceivers[eventReceiverId];
			}
		}
		else
		{
			SPEventReceiverSynchronization sPEventReceiverSynchronization = SPEventReceiverDefinition.ParseEventReceiverSynchronization(eventReceiverData.GetAttribute("Synchronization"));
			SPEventReceiverType sPEventReceiverType = (SPEventReceiverType)Enum.Parse(typeof(SPEventReceiverType), eventReceiverData.GetAttribute("Type"));
			string attribute = eventReceiverData.GetAttribute("Url");
			string attribute2 = eventReceiverData.GetAttribute("Assembly");
			string attribute3 = eventReceiverData.GetAttribute("Class");
			string attribute4 = eventReceiverData.GetAttribute("SolutionId");
			Guid guid = (string.IsNullOrEmpty(attribute4) ? Guid.Empty : new Guid(attribute4));
			int num = int.Parse(eventReceiverData.GetAttribute("SequenceNumber"), NumberStyles.None, CultureInfo.InvariantCulture);
			foreach (SPEventReceiverDefinition eventReceiver in eventReceivers)
			{
				if (eventReceiver.Synchronization == sPEventReceiverSynchronization && eventReceiver.Type == sPEventReceiverType && (eventReceiver.Url == attribute || (string.IsNullOrEmpty(eventReceiver.Url) && string.IsNullOrEmpty(attribute))) && eventReceiver.Assembly == attribute2 && eventReceiver.Class == attribute3 && eventReceiver.SequenceNumber == num && eventReceiver.SolutionIdInWsp == guid)
				{
					result = eventReceiver;
					break;
				}
			}
		}
		return result;
	}

	private SPEventReceiverDefinition CreateEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, XmlElement eventReceiverData)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = null;
		Guid id = ((!base.ImportSettings.RetainObjectIdentity) ? Guid.NewGuid() : new Guid(eventReceiverData.GetAttribute("Id")));
		sPEventReceiverDefinition = eventReceivers.Add(id);
		sPEventReceiverDefinition.Type = (SPEventReceiverType)Enum.Parse(typeof(SPEventReceiverType), eventReceiverData.GetAttribute("Type"));
		return sPEventReceiverDefinition;
	}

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
			eventReceiver.UpdateInternal(isMigration: true);
		}
		catch (ArgumentException)
		{
		}
		catch (Exception ex2)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot update event receiver because: {0}", new object[1] { ex2.Message }));
			if (base.ImportSettings.HaltOnWarning)
			{
				throw;
			}
		}
	}

	private static SPObjectType ConvertHostTypeToSPObjectType(SPEventHostType hostType)
	{
		SPObjectType sPObjectType = SPObjectType.Invalid;
		return hostType switch
		{
			SPEventHostType.Site => SPObjectType.Min, 
			SPEventHostType.Web => SPObjectType.Web, 
			SPEventHostType.List => SPObjectType.List, 
			SPEventHostType.ListItem => SPObjectType.ListItem, 
			SPEventHostType.ContentType => SPObjectType.ContentType, 
			_ => SPObjectType.Invalid, 
		};
	}
}
