using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.SmartStream;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public class OutBatchedReadAtParams
{
	[DataMember]
	public ReadAtOutput[] ReadAtOutputs;
}
