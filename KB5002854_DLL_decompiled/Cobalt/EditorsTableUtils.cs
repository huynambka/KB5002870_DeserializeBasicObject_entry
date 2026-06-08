using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public static class EditorsTableUtils
{
	public enum EditorsTableAction
	{
		AddOrRefreshMyself,
		RemoveMyself,
		NotCoherent,
		NoAction
	}

	public sealed class EditorsPartitionCellProcessor : RequestExecutor
	{
		private readonly HostLockingStore _hostLockingStore;

		public EditorsPartitionCellProcessor(HostLockingStore hostLockingStore)
		{
			_hostLockingStore = hostLockingStore;
		}

		public override bool HandlesRequest(Request request)
		{
			if (request.PartitionId == FilePartitionId.O14EditorsTable)
			{
				return request.RequestCategory == RequestCategory.Cell;
			}
			return false;
		}

		protected override void OnExecuteRequest(Request request)
		{
			if (request.PartitionId != FilePartitionId.O14EditorsTable)
			{
				throw new ErrorExceptionTag(18994058u, ErrorValue.RequestNotSupported);
			}
			try
			{
				if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker != null)
				{
					request.ResponseDataElementCollection.CurrentGroupId = request.RequestBatch.LastRequestIdTracker.GetGroupForRequest(request);
				}
				if (request is QueryChangesRequest queryChanges)
				{
					DoEditorsTableQuery(queryChanges);
				}
				else if (request is PutChangesRequest putChanges)
				{
					DoEditorsTablePut(putChanges);
				}
			}
			finally
			{
				if (request.ResponseDataElementCollection.TrackingGroupIds && request.RequestBatch.LastRequestIdTracker != null)
				{
					request.ResponseDataElementCollection.CurrentGroupId = uint.MaxValue;
				}
			}
		}

		private void DoEditorsTablePut(PutChangesRequest putChanges)
		{
			DataElementCollection requestDataElementCollection = putChanges.CellRequestBatchOption.Input.RequestDataElementCollection;
			EditorsTable editorsTable = DeserializeEditorsTableFromDataElementCollection(requestDataElementCollection, putChanges.Input.StorageIndexId);
			EditorsTable serverTable = _hostLockingStore.QueryEditorsTable();
			ArrayGuid clientIdOfUpdatedEditor;
			switch (InterpretIntendedEditorsTableAction(editorsTable, serverTable, out clientIdOfUpdatedEditor))
			{
			case EditorsTableAction.AddOrRefreshMyself:
			{
				EditorsTableEntryNew editorsTableEntryNew = editorsTable[clientIdOfUpdatedEditor];
				uint timeout = 3600u;
				double totalSeconds = editorsTableEntryNew.DtTimeout.Subtract(DateTime.UtcNow).TotalSeconds;
				if (totalSeconds > 0.0)
				{
					timeout = checked((uint)totalSeconds);
				}
				JoinEditingSessionRequest.InputType inputType2 = new JoinEditingSessionRequest.InputType();
				inputType2.AsEditor = editorsTableEntryNew.HasEditPermission;
				inputType2.ClientId = clientIdOfUpdatedEditor;
				inputType2.Timeout = timeout;
				JoinEditingSessionRequest.InputType input2 = inputType2;
				_hostLockingStore.HandleJoinEditingSession(input2);
				break;
			}
			case EditorsTableAction.RemoveMyself:
			{
				LeaveEditingSessionRequest.InputType inputType = new LeaveEditingSessionRequest.InputType();
				inputType.ClientId = clientIdOfUpdatedEditor;
				LeaveEditingSessionRequest.InputType input = inputType;
				_hostLockingStore.HandleLeaveEditingSession(input);
				break;
			}
			default:
				Log.WriteTag(7640223u, ComponentId.CoherencyFailure, Log.Level.Info, "Editors Table is not coherent; returning coherency failure.");
				throw new ErrorExceptionTag(18998686u, ErrorValue.CoherencyFailure);
			case EditorsTableAction.NoAction:
				break;
			}
			putChanges.Output = new PutChangesRequest.OutputType
			{
				ResultantKnowledge = null
			};
			putChanges.SetCompletedSuccessfully();
		}

		private void DoEditorsTableQuery(QueryChangesRequest queryChanges)
		{
			DataElementCollection responseDataElementCollection = queryChanges.CellRequestBatchOption.Output.ResponseDataElementCollection;
			Knowledge knowledge = queryChanges.Input.Knowledge;
			ulong editorsTableWaterline = _hostLockingStore.GetEditorsTableWaterline();
			if (knowledge != null)
			{
				ulong value = 0uL;
				knowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(StaticGuids.EditorsTableWaterlineExtendedGuid, out value);
				if (editorsTableWaterline == value)
				{
					queryChanges.NoChanges();
					queryChanges.SetCompletedSuccessfully();
					return;
				}
			}
			EditorsTable editorsTable = _hostLockingStore.QueryEditorsTable();
			DataElementCollection dataElementCollection = new DataElementCollection();
			WriteEditorsTableToDataElementCollection(editorsTable, dataElementCollection, out var storageIndexId);
			responseDataElementCollection.AddDataElements(dataElementCollection);
			queryChanges.Output = new QueryChangesRequest.OutputType
			{
				StorageIndexId = storageIndexId
			};
			Knowledge.Builder builder = new Knowledge.Builder();
			WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
			builder2.SetWaterline(StaticGuids.EditorsTableWaterlineExtendedGuid, editorsTableWaterline);
			builder.AddContainedKnowledge(builder2.FinishBuild());
			queryChanges.Output.LearnedKnowledge = builder.FinishBuild();
			queryChanges.SetCompletedSuccessfully();
		}
	}

	private const string EditorsTable = "EditorsTable";

	private const string Editor = "Editor";

	private const string CacheId = "CacheID";

	private const string Timeout = "Timeout";

	private const string LoginName = "LoginName";

	private const string FriendlyName = "FriendlyName";

	private const string SipAddress = "SIPAddress";

	private const string EmailAddress = "EmailAddress";

	private const string HasEditorPermission = "HasEditorPermission";

	private const string Metadata = "Metadata";

	public static readonly Atom CobaltZHeader = Atom.CreateFromArray(new byte[8] { 26, 90, 58, 48, 0, 0, 0, 0 });

	public static readonly ArrayGuid EditorsTableWaterlineId = new ArrayGuid("a1042299-0d5b-4229-919d-d2857a2abee0");

	private static readonly ArrayGuid KillSwitchId = new ArrayGuid("44ebff5a-e0f7-4ba5-8562-5475b6e6a384");

	public static EditorsTable DeserializeXmlEditorsTable(Stream xmlStream)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.MaxCharactersInDocument = 1048576L;
		XmlReaderSettings settings = xmlReaderSettings;
		XmlReader reader = XmlReader.Create(xmlStream, settings);
		EditorsTable editorsTable = new EditorsTable();
		ReadTable(reader, editorsTable);
		return editorsTable;
	}

	public static EditorsTable DeserializeEditorsTableFromDataElementCollection(DataElementCollection dataElementCollection, DataElementId storageIndexId)
	{
		using DisposalEscrow disposal = new DisposalEscrow();
		CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateTemporaryCobaltEndpoint(disposal);
		GenericFda genericFda = new GenericFda(cobaltEndpoint);
		genericFda.GetStream(GenericFda.ContentStreamId).CopyFrom(Atom.CreateZeroAtom(1uL), out var _);
		genericFda.CommitChanges();
		Roundtrip roundtrip = cobaltEndpoint.CreateRoundtrip();
		PutChangesRequest putChangesRequest = roundtrip.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType();
		putChangesRequest.Input.StorageIndexId = storageIndexId;
		putChangesRequest.Input.StorageIndexIdExpected = DataElementId.Nil;
		putChangesRequest.Input.ImplyNullExpectedIfNoMapping = false;
		roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(dataElementCollection);
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		GenericFda genericFda2 = new GenericFda(cobaltEndpoint);
		StreamFromBytes streamFromBytes = new StreamFromBytes(genericFda2.GetContentStream());
		if (streamFromBytes.Length == 0)
		{
			return null;
		}
		byte[] array = new byte[8];
		streamFromBytes.Read(array, 0, 8);
		Atom bytes = Atom.CreateFromArray(array);
		if (!Bytes.AreEqualBytes(bytes, CobaltZHeader))
		{
			throw new ErrorExceptionTag(18994056u, ErrorValue.RequestStreamSchemaError);
		}
		streamFromBytes.Seek(8L, SeekOrigin.Begin);
		using DeflateStream xmlStream = new DeflateStream(streamFromBytes, CompressionMode.Decompress);
		return DeserializeXmlEditorsTable(xmlStream);
	}

	public static EditorsTableAction InterpretIntendedEditorsTableAction(EditorsTable clientTable, EditorsTable serverTable, out ArrayGuid clientIdOfUpdatedEditor)
	{
		clientIdOfUpdatedEditor = ArrayGuid.Empty;
		List<ArrayGuid> list = new List<ArrayGuid>();
		List<ArrayGuid> list2 = new List<ArrayGuid>();
		int num = clientTable.Count;
		checked
		{
			foreach (EditorsTableEntryNew value in serverTable.Values)
			{
				if (clientTable.ContainsKey(value.ClientId))
				{
					EditorsTableEntryNew editorsTableEntryNew = clientTable[value.ClientId];
					if (editorsTableEntryNew.DtTimeout == value.DtTimeout && !list2.Contains(editorsTableEntryNew.ClientId))
					{
						num--;
						list2.Add(editorsTableEntryNew.ClientId);
					}
				}
				else if (!list.Contains(value.ClientId) && DateTime.UtcNow.CompareTo(value.DtTimeout) < 0)
				{
					list.Add(value.ClientId);
				}
			}
			if (num == 0 && list.Count == 0)
			{
				return EditorsTableAction.NoAction;
			}
			if (num + list.Count > 1)
			{
				return EditorsTableAction.NotCoherent;
			}
			if (num == 1)
			{
				foreach (EditorsTableEntryNew value2 in clientTable.Values)
				{
					if (!list2.Contains(value2.ClientId))
					{
						clientIdOfUpdatedEditor = value2.ClientId;
						return EditorsTableAction.AddOrRefreshMyself;
					}
				}
				Log.WriteTag(7640222u, ComponentId.CoherencyFailure, Log.Level.Error, "Failed to find editor that only client knows about; this is definitely a bug. Returning coherency failure.");
				throw new ErrorExceptionTag(18998685u, ErrorValue.CoherencyFailure, "Failed to find editor that only client knows about; this is definitely a bug. Returning coherency failure.");
			}
			clientIdOfUpdatedEditor = list[0];
			return EditorsTableAction.RemoveMyself;
		}
	}

	public static void WriteEditorsTableToDataElementCollection(EditorsTable editorsTable, DataElementCollection dataElementCollection, out DataElementId storageIndexId)
	{
		if (editorsTable == null)
		{
			IndexEntry entry = IndexEntry.ForRoot(DataElementGraphNodeId.Nil, SerialNumber.Nil);
			StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
			builder.AddEntry(entry);
			StorageIndex storageIndex = builder.FinishBuild();
			dataElementCollection.AddDataElement(storageIndex);
			storageIndexId = storageIndex.Id;
			return;
		}
		using DisposalEscrow disposal = new DisposalEscrow();
		CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateTemporaryCobaltEndpoint(disposal);
		GenericFda genericFda = new GenericFda(cobaltEndpoint);
		StreamFromBytes streamFromBytes = new StreamFromBytes(genericFda.GetContentStream());
		CobaltZHeader.CopyTo(streamFromBytes);
		using (DeflateStream writeStream = new DeflateStream(streamFromBytes, CompressionMode.Compress))
		{
			WriteEditorsTableToStream(editorsTable, writeStream);
		}
		genericFda.CommitChanges();
		Roundtrip roundtrip = cobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		roundtrip.Execute();
		storageIndexId = queryChangesRequest.Output.StorageIndexId;
		dataElementCollection.AddDataElements(roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection);
	}

	public static void WriteEditorsTableToStream(EditorsTable editorsTable, Stream writeStream)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "\t";
		xmlWriterSettings.Encoding = Encoding.UTF8;
		XmlWriterSettings settings = xmlWriterSettings;
		XmlWriter xmlWriter = XmlWriter.Create(writeStream, settings);
		if (editorsTable == null || editorsTable.Count == 0)
		{
			EmitEmptyTable(xmlWriter);
		}
		else
		{
			EmitTable(xmlWriter, editorsTable);
		}
		xmlWriter.Flush();
	}

	private static void ReadTable(XmlReader reader, EditorsTable xmlEditors)
	{
		reader.Read();
		if (!reader.IsEmptyElement)
		{
			while (reader.ReadToFollowing("Editor"))
			{
				XmlReader reader2 = reader.ReadSubtree();
				ReadEditor(reader2, xmlEditors);
			}
		}
	}

	private static void ReadEditor(XmlReader reader, EditorsTable xmlEditors)
	{
		if (reader.IsEmptyElement)
		{
			return;
		}
		reader.ReadToFollowing("Editor");
		DateTime dateTime = DateTime.MinValue;
		ArrayGuid result = ArrayGuid.Empty;
		string userName = null;
		string userLogin = null;
		string sipAddress = null;
		string emailAddress = null;
		bool hasEditPermission = false;
		Builder<string, PropertyValue> val = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
		bool flag = false;
		while (!flag)
		{
			if (reader.NodeType == XmlNodeType.Element)
			{
				switch (reader.Name)
				{
				case "CacheID":
					ArrayGuid.TryParse(reader.ReadElementContentAsString(), out result);
					break;
				case "Timeout":
				{
					long ticks = reader.ReadElementContentAsLong();
					dateTime = new DateTime(ticks);
					break;
				}
				case "FriendlyName":
					userName = reader.ReadElementContentAsString();
					break;
				case "LoginName":
					userLogin = reader.ReadElementContentAsString();
					break;
				case "SIPAddress":
					sipAddress = reader.ReadElementContentAsString();
					break;
				case "EmailAddress":
					emailAddress = reader.ReadElementContentAsString();
					break;
				case "HasEditorPermission":
				{
					string text = reader.ReadElementContentAsString();
					hasEditPermission = bool.Parse(text.ToLower());
					break;
				}
				case "Metadata":
				{
					XmlReader reader2 = reader.ReadSubtree();
					ReadMetadata(reader2, val);
					break;
				}
				default:
					flag = !reader.Read();
					break;
				}
			}
			else
			{
				flag = !reader.Read();
			}
		}
		if (!(dateTime != DateTime.MinValue))
		{
			throw new XmlException("Editor lacked clientID and/or timeout value");
		}
		if (!xmlEditors.ContainsKey(result))
		{
			EditorsTableEntryNew value = new EditorsTableEntryNew(dateTime, result, userName, userLogin, sipAddress, emailAddress, hasEditPermission, val.ToImmutable());
			xmlEditors.Add(result, value);
		}
	}

	private static void ReadMetadata(XmlReader reader, Builder<string, PropertyValue> propertiesBuilder)
	{
		reader.ReadToFollowing("Metadata");
		while (reader.Read())
		{
			if (reader.NodeType == XmlNodeType.Element)
			{
				string name = reader.Name;
				reader.MoveToContent();
				propertiesBuilder[name] = new BinaryPropertyValue(XmlUtils.CopyXmlContentToAtom(reader));
			}
		}
	}

	private static void EmitTable(XmlWriter writer, EditorsTable clientTable)
	{
		writer.WriteStartElement("EditorsTable");
		foreach (EditorsTableEntryNew value in clientTable.Values)
		{
			if (DateTime.UtcNow.CompareTo(value.DtTimeout) < 0)
			{
				EmitEditor(writer, value);
			}
		}
		writer.WriteEndElement();
	}

	private static void EmitEditor(XmlWriter writer, EditorsTableEntryNew editor)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		writer.WriteStartElement("Editor");
		if (editor.ClientId != ArrayGuid.Empty)
		{
			writer.WriteElementString("CacheID", editor.ClientId.ToString("B"));
		}
		if (!string.IsNullOrEmpty(editor.UserName))
		{
			writer.WriteElementString("FriendlyName", editor.UserName);
		}
		if (!string.IsNullOrEmpty(editor.UserLogin))
		{
			writer.WriteElementString("LoginName", editor.UserLogin);
		}
		if (!string.IsNullOrEmpty(editor.SipAddress))
		{
			writer.WriteElementString("SIPAddress", editor.SipAddress);
		}
		if (!string.IsNullOrEmpty(editor.EmailAddress))
		{
			writer.WriteElementString("EmailAddress", editor.EmailAddress);
		}
		if (!KillSwitch.IsActive(KillSwitchId.ToGuid(), "8/21/2017", "Cobalt_AlwaysEmitHasEditorPermissions"))
		{
			writer.WriteElementString("HasEditorPermission", editor.HasEditPermission.ToString(CultureInfo.InvariantCulture).ToLower());
		}
		else if (editor.HasEditPermission)
		{
			writer.WriteElementString("HasEditorPermission", editor.HasEditPermission.ToString(CultureInfo.InvariantCulture).ToLower());
		}
		writer.WriteElementString("Timeout", editor.DtTimeout.Ticks.ToString(CultureInfo.InvariantCulture));
		if (editor.Properties != null && editor.Properties.Count > 0)
		{
			writer.WriteStartElement("Metadata");
			Enumerator<string, PropertyValue> enumerator = editor.Properties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, PropertyValue> current = enumerator.Current;
					if (!(current.Value is BinaryPropertyValue binaryPropertyValue))
					{
						throw new ErrorExceptionTag(36455426u, ErrorValue.PropertyNotCorrectType);
					}
					writer.WriteStartElement(current.Key);
					byte[] array = new byte[4096];
					StreamFromBytes streamFromBytes = new StreamFromBytes(binaryPropertyValue.Value);
					int num;
					do
					{
						num = streamFromBytes.Read(array, 0, array.Length);
						writer.WriteBase64(array, 0, num);
					}
					while (num > 0);
					writer.WriteEndElement();
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	private static void EmitEmptyTable(XmlWriter writer)
	{
		writer.WriteStartElement("EditorsTable");
		writer.WriteEndElement();
	}
}
