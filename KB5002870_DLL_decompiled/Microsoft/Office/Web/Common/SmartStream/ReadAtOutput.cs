using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SmartStream;

public class ReadAtOutput
{
	[DataMember]
	public ReadAtInput Input;

	[DataMember]
	public byte[] BytesRead;
}
