using System;
using System.IO;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class InOpenParams
{
	public string FilePath { get; set; }

	public bool FFullLoad { get; set; }

	public Stream FileStream { get; set; }

	public bool FSetupSparseSave { get; set; }
}
