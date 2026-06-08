using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class InSaveParams
{
	public string FilePath { get; set; }

	public bool FFullSave { get; set; }

	public bool FSaveAsStrict { get; set; }

	public bool FWireFormat { get; set; }

	public bool FGenerateContextualMergeHashes { get; set; }

	public InSaveParams()
	{
		FFullSave = true;
	}
}
