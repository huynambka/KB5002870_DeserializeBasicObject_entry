using System.Text;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ImpactEntry
{
	public ImpactType Type { get; set; }

	public string[] OldObject { get; set; }

	public string[] NewObject { get; set; }

	public override string ToString()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(((object)Type).ToString());
		stringBuilder.Append(", ");
		if (OldObject == null)
		{
			stringBuilder.Append("null");
		}
		else
		{
			stringBuilder.Append("'" + string.Join("\\", OldObject) + "'");
		}
		stringBuilder.Append(", ");
		if (NewObject == null)
		{
			stringBuilder.Append("null");
		}
		else
		{
			stringBuilder.Append("'" + string.Join("\\", NewObject) + "'");
		}
		return stringBuilder.ToString();
	}
}
