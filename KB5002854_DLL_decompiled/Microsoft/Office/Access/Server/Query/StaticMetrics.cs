using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query;

internal class StaticMetrics : ICustomSerializable
{
	public int TotalSources { get; set; }

	public int MostOutputsPerSource { get; set; }

	public int TotalSortColumns { get; set; }

	public int TotalCalculatedColumns { get; set; }

	public bool OuterJoins { get; set; }

	public bool NonRemotableQueries { get; set; }

	public void Serialize(CustomBinaryWriter writer)
	{
		writer.Write(TotalSources);
		writer.Write(MostOutputsPerSource);
		writer.Write(TotalSortColumns);
		writer.Write(TotalCalculatedColumns);
		writer.Write(OuterJoins);
		writer.Write(NonRemotableQueries);
	}

	public void Deserialize(CustomBinaryReader reader)
	{
		TotalSources = reader.ReadInt32();
		MostOutputsPerSource = reader.ReadInt32();
		TotalSortColumns = reader.ReadInt32();
		TotalCalculatedColumns = reader.ReadInt32();
		OuterJoins = reader.ReadBoolean();
		NonRemotableQueries = reader.ReadBoolean();
	}
}
