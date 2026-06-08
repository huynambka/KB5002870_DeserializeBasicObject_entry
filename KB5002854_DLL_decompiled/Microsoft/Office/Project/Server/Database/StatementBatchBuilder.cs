using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Project.Server.Database;

public static class StatementBatchBuilder
{
	public static IEnumerable<string> GetBatches(IEnumerable<string> lines, int maxSqlCommandSize, bool isDDL)
	{
		List<string> commandBatch = new List<string>();
		int batchSize = 0;
		StringBuilder currentCommandBuffer = new StringBuilder();
		string fullCurrentCommandText;
		foreach (string line in lines)
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
			{
				fullCurrentCommandText = (isDDL ? WrapSqlCommandTextInExec(currentCommandBuffer.ToString()) : currentCommandBuffer.ToString());
				if (batchSize + fullCurrentCommandText.Length > maxSqlCommandSize && batchSize > 0)
				{
					yield return string.Join(Environment.NewLine, commandBatch);
					commandBatch.Clear();
					batchSize = 0;
				}
				commandBatch.Add(fullCurrentCommandText);
				batchSize += currentCommandBuffer.Length;
				currentCommandBuffer.Clear();
			}
			else
			{
				currentCommandBuffer.AppendLine(line);
			}
		}
		fullCurrentCommandText = (isDDL ? WrapSqlCommandTextInExec(currentCommandBuffer.ToString()) : currentCommandBuffer.ToString());
		commandBatch.Add(fullCurrentCommandText);
		yield return string.Join(Environment.NewLine, commandBatch);
	}

	private static string WrapSqlCommandTextInExec(string sqlCommandText)
	{
		return "EXEC ('" + sqlCommandText.Replace("'", "''") + "')";
	}
}
