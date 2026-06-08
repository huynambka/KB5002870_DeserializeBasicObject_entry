namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

public sealed class ReplaceObjectPreProcessOutput
{
	public byte[] FileStream { get; set; }

	public uint MainMasterId { get; set; }

	public uint LayoutMasterId { get; set; }

	public bool FNeedCallService { get; set; }
}
