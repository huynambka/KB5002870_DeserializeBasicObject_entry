namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

public sealed class SuggestionPostProcessParams
{
	public string CorrelationId { get; set; }

	public int MaxThumbCount { get; set; }

	public byte[] SuggestionStream { get; set; }

	public uint EditChannelMaxReceiveSizeInMB { get; set; }
}
