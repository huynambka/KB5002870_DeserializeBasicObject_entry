using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.Serialization;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class EditorsTable : Dictionary<ArrayGuid, EditorsTableEntryNew>, IDiagnosticDumpable
{
	public const int MaxNumberOfKeyPairsPerEditor = 64;

	public const int MaxLengthOfMetadataKey = 256;

	public const int MaxSizeOfMetadataValue = 10240;

	public int ChangeCount { get; private set; }

	public FormattedString DiagnosticDumpName => "EditorsTable";

	public EditorsTable()
	{
	}

	public EditorsTable(int capacity)
		: base(capacity)
	{
	}

	public EditorsTable(IEqualityComparer<ArrayGuid> comparer)
		: base(comparer)
	{
	}

	public EditorsTable(int capacity, IEqualityComparer<ArrayGuid> comparer)
		: base(capacity, comparer)
	{
	}

	public EditorsTable(IDictionary<ArrayGuid, EditorsTableEntryNew> dictionary)
		: base(dictionary)
	{
	}

	public EditorsTable(IDictionary<ArrayGuid, EditorsTableEntryNew> dictionary, IEqualityComparer<ArrayGuid> comparer)
		: base(dictionary, comparer)
	{
	}

	public EditorsTable(EditorsTable copyFrom)
		: base((IDictionary<ArrayGuid, EditorsTableEntryNew>)copyFrom)
	{
		ChangeCount = copyFrom.ChangeCount;
	}

	protected EditorsTable(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public void AddEditor(CobaltUser user, ArrayGuid clientId, DateTime timeout, bool hasEditPermission)
	{
		ImmutableDictionary<string, PropertyValue> properties = null;
		if (TryGetValue(clientId, out var value))
		{
			properties = value.Properties;
		}
		checked
		{
			ChangeCount++;
			base[clientId] = new EditorsTableEntryNew(timeout, clientId, (user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName, (user != null) ? user.Login : "", (user != null) ? user.SipAddress : "", (user != null) ? user.Email : "", hasEditPermission, properties);
		}
	}

	public void RemoveEditor(ArrayGuid clientId)
	{
		checked
		{
			ChangeCount++;
			Remove(clientId);
		}
	}

	public void AddProperty(ArrayGuid clientId, string key, PropertyValue value)
	{
		if (!(value is BinaryPropertyValue binaryPropertyValue))
		{
			throw new ErrorExceptionTag(36455424u, ErrorValue.PropertyNotCorrectType);
		}
		EditorsTableEntryNew entry = GetEntry(clientId);
		if (entry.Properties.Count == 64 && !entry.Properties.ContainsKey(key))
		{
			throw new ErrorExceptionTag(18994052u, ErrorValue.EditorMetadataQuotaReached);
		}
		if (key.Length > 256)
		{
			throw new ErrorExceptionTag(18994053u, ErrorValue.EditorMetadataStringExceedsLengthLimit);
		}
		if (binaryPropertyValue.Value.Length > 10240)
		{
			throw new ErrorExceptionTag(18994054u, ErrorValue.EditorMetadataStringExceedsLengthLimit);
		}
		SetEntry(clientId, EditorsTableEntryNew.CreateFromCopy(entry, null, null, null, null, null, null, null, entry.Properties.SetItem(key, value)));
	}

	public void RemoveProperty(ArrayGuid clientId, string key)
	{
		EditorsTableEntryNew entry = GetEntry(clientId);
		SetEntry(clientId, EditorsTableEntryNew.CreateFromCopy(entry, null, null, null, null, null, null, null, entry.Properties.Remove(key)));
	}

	public int CountOfClients()
	{
		return base.Values.Count((EditorsTableEntryNew entry) => DateTime.UtcNow.CompareTo(entry.DtTimeout) < 0);
	}

	public CoauthStatusType GetCoauthoringStatus()
	{
		return CountOfClients() switch
		{
			0 => CoauthStatusType.None, 
			1 => CoauthStatusType.Alone, 
			_ => CoauthStatusType.Coauthoring, 
		};
	}

	private EditorsTableEntryNew GetEntry(ArrayGuid clientId)
	{
		if (TryGetValue(clientId, out var value))
		{
			return value;
		}
		throw new ErrorExceptionTag(18994055u, ErrorValue.EditorClientIdNotFound);
	}

	private void SetEntry(ArrayGuid clientId, EditorsTableEntryNew entry)
	{
		base[clientId] = entry;
		checked
		{
			ChangeCount++;
		}
	}

	public static Atom GetChangeToken(ulong changeCount, ArrayGuid guid)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		cobaltBinaryWriter.Write(guid);
		cobaltBinaryWriter.Write(changeCount);
		return atomBuilder.FinishBuild();
	}

	public static void GetChangeCountFromToken(Bytes changeToken, out ulong changeCount, out ArrayGuid guid)
	{
		if (changeToken == null || changeToken.Length != 24)
		{
			changeCount = 0uL;
			guid = ArrayGuid.Empty;
		}
		else
		{
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(changeToken);
			guid = cobaltBinaryReader.ReadGuid();
			changeCount = cobaltBinaryReader.ReadUInt64();
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<ArrayGuid, EditorsTableEntryNew> current = enumerator.Current;
			diagnosticDumpTable.AddRow(current.Key, current.Value);
		}
		return diagnosticDumpTable;
	}
}
