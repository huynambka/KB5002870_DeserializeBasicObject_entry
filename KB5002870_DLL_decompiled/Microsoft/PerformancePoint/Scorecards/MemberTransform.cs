using System;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberTransform
{
	public string GroupId { get; set; }

	public string CellPath { get; set; }

	public MemberTransformType Type { get; set; }

	public MemberTransformOperation Operation { get; set; }

	public string CustomData { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendIfNotNullOrEmpty(stringBuilder, GroupId);
		AppendIfNotNullOrEmpty(stringBuilder, Type.ToString());
		AppendIfNotNullOrEmpty(stringBuilder, CellPath);
		AppendIfNotNullOrEmpty(stringBuilder, Operation.ToString());
		AppendIfNotNullOrEmpty(stringBuilder, CustomData);
		return stringBuilder.ToString();
	}

	private void AppendIfNotNullOrEmpty(StringBuilder str, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			str.Append(value);
		}
	}
}
