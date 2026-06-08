using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal sealed class CultureDataEntry : ServerScriptDataManagerEntry
{
	private string _scriptVariableName;

	private int _lcid;

	internal string ScriptVariableName => _scriptVariableName;

	internal int Lcid => _lcid;

	internal CultureDataEntry(CultureInfo culture)
	{
		_encoding = Encoding.UTF8;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (StreamWriter outputText = new StreamWriter(memoryStream, _encoding, 8192))
			{
				CultureDataBuilder.Generate(culture, outputText, out _scriptVariableName);
			}
			_scriptFileBuffer = memoryStream.ToArray();
		}
		_lcid = culture.LCID;
	}

	public override int GetHashCode()
	{
		return Lcid;
	}
}
