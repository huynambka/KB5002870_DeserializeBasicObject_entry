using System.Runtime.Serialization;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public class TraceRecord
{
	[DataMember]
	public uint Tag;

	[DataMember]
	public Log.Level Level;

	[DataMember]
	public LogCategory LogCategory;

	[DataMember]
	public string FormatString;

	[DataMember]
	public object[] Params;

	public TraceRecord(uint tag, LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Tag = tag;
		Level = (Log.Level)level;
		LogCategory = (LogCategory)category;
		FormatString = formatString;
		Params = data;
	}
}
