using System;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002155 RID: 8533
	public static class ExceptionExtensions
	{
		// Token: 0x06014DE7 RID: 85479 RVA: 0x0080A280 File Offset: 0x00808480
		public static string GetMessageWithoutDataContract(this SerializationException exception)
		{
			Regex regex = new Regex("with data contract name '.*?'|namespace '.*?'");
			return regex.Replace(exception.Message, string.Empty);
		}
	}
}
