using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("F12A463D-AC10-4a56-8FB7-2F4498EA24F3")]
public sealed class RestoreFolder
{
	private string original;

	private string newFolder;

	[XmlElement(IsNullable = false)]
	public string Original
	{
		get
		{
			return original;
		}
		set
		{
			Utils.CheckValidPath(value);
			original = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string New
	{
		get
		{
			return newFolder;
		}
		set
		{
			Utils.CheckValidPath(value);
			newFolder = Utils.Trim(value);
		}
	}

	public RestoreFolder()
	{
	}

	public RestoreFolder(string originalFolder, string newFolder)
	{
		Original = originalFolder;
		New = newFolder;
	}
}
