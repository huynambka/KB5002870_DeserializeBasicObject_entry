using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class IncludeFilter : DateResultFilter
{
	private const int MAX_TOKEN_COUNT = 8;

	internal override bool Check(List<DateExtractorRuleMatchInfo> infos, int i, string str)
	{
		int offset = infos[i].result.offset;
		int num = infos[i].Length();
		int num2 = offset + num;
		int num3 = infos[i].LineNumber();
		int tokenid = infos[i].tokenid;
		int num4 = i;
		while (num4 > 0 && infos[num4 - 1].LineNumber() == num3 && tokenid - infos[num4 - 1].tokenid <= 8)
		{
			if (infos[num4 - 1].Begin() <= offset && infos[num4 - 1].Begin() + infos[num4 - 1].Length() >= num2)
			{
				return true;
			}
			num4--;
		}
		for (int j = i + 1; j < infos.Count() && infos[j].LineNumber() == num3; j++)
		{
			int num5 = infos[j].Begin();
			int num6 = infos[j].Length() + num5;
			if (num5 > num2)
			{
				break;
			}
			if (num5 <= offset && num6 >= num2 && infos[j].Length() > num)
			{
				return true;
			}
		}
		return false;
	}
}
