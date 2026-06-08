using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities;

public static class ExceptionExtensions
{
	public static string GetMessageWithoutDataContract(this SerializationException exception)
	{
		Regex regex = new Regex("with data contract name '.*?'|namespace '.*?'");
		return regex.Replace(exception.Message, string.Empty);
	}
}
