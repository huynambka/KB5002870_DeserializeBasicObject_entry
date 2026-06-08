using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class GlobalPTCContext : IBinarySerializable
{
	internal struct AttachedFileInfo
	{
		internal byte[] rawData;

		internal string fileName;

		internal AttachedFileInfo(byte[] attachmentData, string attachmentName)
		{
			rawData = attachmentData;
			fileName = attachmentName;
		}
	}

	internal struct PartnerControlInfo
	{
		internal enum PTCSupportedPartnerControls
		{
			PeoplePicker,
			Unsupported
		}

		internal PTCSupportedPartnerControls pcType;

		internal InfoPathSupportImpl customControl;

		internal int webControlIndex;

		internal string xmlToEdit;

		internal PartnerControlInfo(InfoPathDataBoundControl dataBoundControl, Document document)
		{
			pcType = PTCSupportedPartnerControls.Unsupported;
			if (dataBoundControl.BoundNode != null)
			{
				webControlIndex = document.CustomControlsState.GetCustomControlIndex(dataBoundControl.BoundNode, dataBoundControl.SnippetElement);
			}
			else
			{
				webControlIndex = -1;
			}
			string value = string.Empty;
			if (dataBoundControl.SnippetElement != null && dataBoundControl.SnippetElement.BaseControl != null && dataBoundControl.SnippetElement.BaseControl.ObjectTagDictionary != null)
			{
				dataBoundControl.SnippetElement.BaseControl.ObjectTagDictionary.TryGetValue(PartnerControlNewNodeTemplate, out value);
			}
			if (string.IsNullOrEmpty(value))
			{
				xmlToEdit = dataBoundControl.XmlToEdit;
			}
			else
			{
				xmlToEdit = value;
			}
			customControl = null;
			if (dataBoundControl.InfoPathSupportControl is PeopleEditorIInfoPathSupportImpl)
			{
				pcType = PTCSupportedPartnerControls.PeoplePicker;
			}
		}
	}

	private static string PartnerControlNewNodeTemplate = "NewNodeTemplate";

	private Dictionary<string, AttachedFileInfo> _attachedFiles;

	private Dictionary<string, XmlDocument> _udcFiles;

	public List<PartnerControlInfo> _partnerControls;

	private Dictionary<string, ChildStateData> _stateDataItems;

	private int _currentCultureLcid;

	private int _currentUiCultureLcid;

	private ushort _localTimeZone = ushort.MaxValue;

	private string _currentUserAccountName;

	internal Dictionary<string, ChildStateData> StateDataItems => _stateDataItems;

	internal int CurrentCultureLcid => _currentCultureLcid;

	internal int CurrentUICultureLcid => _currentUiCultureLcid;

	internal ushort LocalTimeZone => _localTimeZone;

	internal string CurrentUserAccountName => _currentUserAccountName;

	internal GlobalPTCContext(EventLog eventLog, Document document)
	{
		_attachedFiles = new Dictionary<string, AttachedFileInfo>(StringComparer.Ordinal);
		SetFileAttachmentData(eventLog, document);
		_udcFiles = new Dictionary<string, XmlDocument>(StringComparer.Ordinal);
		SetUdcFilesData(document);
		_partnerControls = new List<PartnerControlInfo>();
		if (document.DataBoundControlList != null)
		{
			foreach (InfoPathDataBoundControl dataBoundControl in document.DataBoundControlList)
			{
				PartnerControlInfo item = new PartnerControlInfo(dataBoundControl, document);
				_partnerControls.Add(item);
			}
		}
		_stateDataItems = new Dictionary<string, ChildStateData>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, DocumentChildState.StateInfo> childStateKey in document.ChildStateKeys)
		{
			byte[] childState = DocumentChildState.GetChildState(document, childStateKey.Key);
			ChildStateData value = new ChildStateData(childState, ChildStateStatus.NoChange);
			_stateDataItems.Add(childStateKey.Key, value);
		}
		_currentCultureLcid = CultureInfo.CurrentCulture.LCID;
		_currentUiCultureLcid = CultureInfo.CurrentUICulture.LCID;
		_localTimeZone = DateFormattingInfo.GetCurrentTimeZoneId();
		_currentUserAccountName = UserHost.GetCurrentUserAccountName();
	}

	internal GlobalPTCContext(EnhancedBinaryReader reader)
	{
		_attachedFiles = new Dictionary<string, AttachedFileInfo>(StringComparer.Ordinal);
		reader.ReadObjectMap(_attachedFiles, delegate(EnhancedBinaryReader innerReader, out string key)
		{
			key = innerReader.ReadString();
		}, delegate(EnhancedBinaryReader innerReader, out AttachedFileInfo value)
		{
			value.fileName = innerReader.ReadString();
			value.rawData = innerReader.ReadByteArray();
		});
		_udcFiles = new Dictionary<string, XmlDocument>(StringComparer.Ordinal);
		reader.ReadObjectMap(_udcFiles, delegate(EnhancedBinaryReader innerReader, out string key)
		{
			key = innerReader.ReadString();
		}, delegate(EnhancedBinaryReader innerReader, out XmlDocument value)
		{
			byte[] buffer = innerReader.ReadByteArray();
			using MemoryStream input = new MemoryStream(buffer);
			value = new XmlDocument();
			XmlTextReader reader2 = new XmlTextReader(input)
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
			value.Load(reader2);
		});
		_partnerControls = new List<PartnerControlInfo>();
		reader.ReadObjectList(_partnerControls, delegate(EnhancedBinaryReader innerReader, out PartnerControlInfo newObject)
		{
			newObject = default(PartnerControlInfo);
			newObject.pcType = (PartnerControlInfo.PTCSupportedPartnerControls)innerReader.ReadInt32();
			newObject.webControlIndex = innerReader.ReadInt32();
			newObject.xmlToEdit = innerReader.ReadString();
			switch (newObject.pcType)
			{
			case PartnerControlInfo.PTCSupportedPartnerControls.PeoplePicker:
				newObject.customControl = new PeopleEditorIInfoPathSupportImpl();
				break;
			case PartnerControlInfo.PTCSupportedPartnerControls.Unsupported:
				newObject.customControl = null;
				break;
			}
		});
		_stateDataItems = new Dictionary<string, ChildStateData>(StringComparer.Ordinal);
		reader.ReadObjectMap(_stateDataItems);
		_currentCultureLcid = reader.ReadInt32();
		_currentUiCultureLcid = reader.ReadInt32();
		_localTimeZone = reader.ReadUInt16();
		_currentUserAccountName = reader.ReadStringOrNull();
		FormsServiceWrapper.GetLocal().DeserializeFromBinaryReader(reader);
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(_attachedFiles, delegate(EnhancedBinaryWriter innerWriter, string value)
		{
			innerWriter.Write(value);
		}, delegate(EnhancedBinaryWriter innerWriter, AttachedFileInfo value)
		{
			innerWriter.Write(value.fileName);
			innerWriter.WriteArray(value.rawData, value.rawData.Length);
		});
		writer.WriteObjectMap(_udcFiles, delegate(EnhancedBinaryWriter innerWriter, string value)
		{
			innerWriter.Write(value);
		}, delegate(EnhancedBinaryWriter innerWriter, XmlDocument value)
		{
			using MemoryStream memoryStream = new MemoryStream();
			value.Save(memoryStream);
			byte[] array = memoryStream.ToArray();
			innerWriter.WriteArray(array, array.Length);
		});
		writer.WriteObjectList(_partnerControls, delegate(EnhancedBinaryWriter innerWriter, PartnerControlInfo item)
		{
			innerWriter.Write((int)item.pcType);
			innerWriter.Write(item.webControlIndex);
			innerWriter.Write(item.xmlToEdit);
		});
		writer.WriteObjectMap(_stateDataItems);
		writer.Write(_currentCultureLcid);
		writer.Write(_currentUiCultureLcid);
		writer.Write(_localTimeZone);
		writer.WriteStringOrNull(_currentUserAccountName);
		FormsServiceWrapper.Serialize(writer);
	}

	internal bool TryGetFileAttachmentData(string key, out byte[] fileData, out string fileName)
	{
		fileData = null;
		fileName = string.Empty;
		if (_attachedFiles.TryGetValue(key, out var value))
		{
			fileData = value.rawData;
			fileName = value.fileName;
			return true;
		}
		return false;
	}

	internal bool TryGetUdcDocument(string key, out XmlDocument udcDocument)
	{
		if (_udcFiles.TryGetValue(key, out udcDocument))
		{
			return true;
		}
		return false;
	}

	private void SetFileAttachmentData(EventLog eventLog, Document document)
	{
		if (HttpContext.Current == null || HttpContext.Current.Request == null || eventLog == null || eventLog.Events == null)
		{
			return;
		}
		HttpRequest request = HttpContext.Current.Request;
		int num = 0;
		foreach (Event @event in eventLog.Events)
		{
			if (@event.Type != EventType.FileAttachment && @event.Type != EventType.InlinePicture)
			{
				continue;
			}
			EventFileAttachment eventFileAttachment = @event as EventFileAttachment;
			string controlId = eventFileAttachment.ControlId;
			if (request.Files != null && request.Files.Count - num != 0 && request.Files["FileAttachmentUpload"] != null)
			{
				num++;
				HttpPostedFile file = request.Files["FileAttachmentUpload"];
				string fileName = string.Empty;
				byte[] attachmentStream = eventFileAttachment.GetAttachmentStream(file, document, out fileName);
				if (attachmentStream != null && attachmentStream.Length != 0)
				{
					_attachedFiles.Add(controlId, new AttachedFileInfo(attachmentStream, fileName));
				}
			}
		}
	}

	private void SetUdcFilesData(Document document)
	{
		foreach (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter dataAdapter in document.Solution.DataAdapters)
		{
			if (dataAdapter.IsDcl)
			{
				SPSite spSite = ((document != null) ? document.ContextSite : SiteAndWebCache.Fetch().EnsureRequestSite());
				Uri uri = dataAdapter.ConstructUdcUrl(spSite);
				try
				{
					XmlDocument value = dataAdapter.RetrieveUdcFileNoAltDataSource(document, dataAdapter.UdcType, uri);
					_udcFiles.Add(dataAdapter.Name, value);
				}
				catch (DataAdapterException ex)
				{
					ULS.SendTraceTag(1831941483u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Failed to retrieve UDC file {0} before partial trust roundtrip {1}", uri, ex.ToString());
				}
			}
		}
	}
}
