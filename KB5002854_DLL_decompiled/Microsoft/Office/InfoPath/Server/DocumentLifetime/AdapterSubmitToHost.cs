using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class AdapterSubmitToHost : DataAdapter, IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.AdapterSubmitToHost _solnAdapterSubmitToHost;

	private string _name;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnAdapterSubmitToHost;

	internal override AdapterType Type => AdapterType.SubmitToHost;

	internal AdapterSubmitToHost(Microsoft.Office.InfoPath.Server.SolutionLifetime.AdapterSubmitToHost solnAdapterSubmitToHost, Document document)
		: base(document)
	{
		_solnAdapterSubmitToHost = solnAdapterSubmitToHost;
		_name = solnAdapterSubmitToHost.Name;
	}

	internal AdapterSubmitToHost(EnhancedBinaryReader reader)
	{
		if (reader.VersionTable[VersionTableEntryId.AdapterSubmitToHost] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.AdapterSubmitToHost);
		}
		_name = reader.ReadString();
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnAdapterSubmitToHost = (Microsoft.Office.InfoPath.Server.SolutionLifetime.AdapterSubmitToHost)_document.Solution.DataAdapters[Name];
	}

	internal override bool NeedsSerialization()
	{
		return true;
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.AdapterSubmitToHost] = 1;
		writer.Write(_name);
	}

	internal override void Execute()
	{
		DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, null);
		_document.UserMessages.ServerMessages.Add(new UserMessages.SubmitToHostServerMessage(Name));
	}
}
