using System.Collections;
using System.Text;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CodeScript
{
	internal ArrayList Statements { get; private set; }

	internal CodeScript()
	{
		Statements = new ArrayList();
	}

	internal void AddStatement(string statement)
	{
		Statements.Add(statement);
	}

	internal string GetStatementsCollectionToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Statements.Count; i++)
		{
			string text = Statements[i].ToString();
			if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(text.Trim());
				stringBuilder.Append(";");
			}
		}
		return stringBuilder.ToString();
	}
}
