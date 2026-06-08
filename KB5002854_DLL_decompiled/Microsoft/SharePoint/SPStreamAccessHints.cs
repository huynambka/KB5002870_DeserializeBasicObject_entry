using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPStreamAccessHints
{
	public static readonly SPStreamAccessHints Default = new SPStreamAccessHints();

	public SPStreamUpdateMode UpdateModeHint { get; private set; }

	public SPStreamReadMode ReadModeHint { get; private set; }

	public SPInterval ReadRange { get; private set; }

	public uint ReadLatencyPriority { get; private set; }

	public SPStreamAccessHints(SPStreamUpdateMode updateModeHint = SPStreamUpdateMode.Unknown, SPStreamReadMode readModeHint = SPStreamReadMode.Unknown, uint readLatencyPriority = uint.MaxValue, SPInterval readRange = null)
	{
		UpdateModeHint = updateModeHint;
		ReadModeHint = readModeHint;
		ReadLatencyPriority = readLatencyPriority;
		ReadRange = readRange;
	}

	public StreamAccessHints ToCobaltStreamAccessHints()
	{
		StreamUpdateMode streamUpdateMode = UpdateModeHint switch
		{
			SPStreamUpdateMode.Random => StreamUpdateMode.Random, 
			SPStreamUpdateMode.Never => StreamUpdateMode.Never, 
			SPStreamUpdateMode.Replaced => StreamUpdateMode.Replaced, 
			SPStreamUpdateMode.Append => StreamUpdateMode.Append, 
			_ => StreamUpdateMode.Unknown, 
		};
		StreamReadMode streamReadMode = ReadModeHint switch
		{
			SPStreamReadMode.Random => StreamReadMode.Random, 
			SPStreamReadMode.Sequential => StreamReadMode.Sequential, 
			_ => StreamReadMode.Unknown, 
		};
		return new StreamAccessHints(streamUpdateMode, streamReadMode, readRange: (ReadRange != null) ? Range.CreateFromFirstAndSize(ReadRange.OffsetLeft, ReadRange.Count) : Range.Nil, readLatencyPriority: ReadLatencyPriority);
	}
}
