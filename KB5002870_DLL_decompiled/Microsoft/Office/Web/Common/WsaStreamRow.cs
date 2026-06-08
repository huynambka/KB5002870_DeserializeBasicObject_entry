using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
internal class WsaStreamRow
{
	[DataMember(IsRequired = true)]
	internal uint Tic;

	[DataMember(IsRequired = true)]
	internal uint[] Vals;
}
