using System.Collections.Generic;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.IOBuffer.Utf8;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Journal;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;

internal sealed class ProgressTrackingEntry : IJournalEntry
{
	private IEnumerable<KeyValuePair<string, UniqueGeneration>> progress;

	public GenerationId Generation { get; set; }

	public long JournalSequence { get; set; }

	public bool RecoveryOnly => false;

	public int MemoryPressure => 20;

	public IEnumerable<KeyValuePair<string, UniqueGeneration>> Progress
	{
		get
		{
			return progress;
		}
		set
		{
			progress = value;
		}
	}

	public void Read(DataBuffer buffer, IJournalRefSerializer serializer)
	{
		List<KeyValuePair<string, UniqueGeneration>> list = (List<KeyValuePair<string, UniqueGeneration>>)(progress = new List<KeyValuePair<string, UniqueGeneration>>());
		while (buffer.GetBoolean())
		{
			SafeString val = SafeString.Read(buffer, buffer.GetInt32());
			list.Add(new KeyValuePair<string, UniqueGeneration>(((object)val).ToString(), UniqueGeneration.Get(buffer)));
		}
	}

	public void Write(DataBuffer buffer, IJournalRefSerializer serializer)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		foreach (KeyValuePair<string, UniqueGeneration> item in Progress)
		{
			buffer.PutBoolean(true);
			SafeString val = new SafeString(item.Key);
			buffer.PutInt32(val.WriteSize());
			val.Write(buffer);
			item.Value.Put(buffer);
		}
		buffer.PutBoolean(false);
	}
}
