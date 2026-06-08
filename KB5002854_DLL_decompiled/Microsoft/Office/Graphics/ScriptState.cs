namespace Microsoft.Office.Graphics;

public struct ScriptState
{
	public byte uBidiLevel;

	public bool overrideDirection;

	public bool inhibitSymSwap;

	public bool charShape;

	public bool digitSubstitute;

	public bool inhibitLigate;

	public bool displayZWG;

	public bool arabicNumContext;

	public bool gcpClusters;

	public bool reserved;

	public byte engineReserved;
}
