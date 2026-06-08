using System.Globalization;
using System.Text;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class CamlHandler
{
	private const int EstimateCamlSize = 4096;

	private StringBuilder stringBuilder;

	internal CamlHandler()
	{
		stringBuilder = new StringBuilder(4096);
	}

	public override string ToString()
	{
		return stringBuilder.ToString();
	}

	internal void AppendFieldRef(string fieldName)
	{
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name='{0}'/>", new object[1] { fieldName });
	}
}
