using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.Vroom.Helpers;

internal class BatchResponseSplitter
{
	private const string HeaderSeparator = "\r\n\r\n";

	private const string TknRgx = "[^\\(\\),/:;<=>?@\\[\\\\\\]\\{\\}\\s]+";

	private const string MultiTypeRegEx = "\\s*Content-Type:\\s*multipart/mixed\\s*;\\s*boundary\\s*=\\s*(?<boundary>[^\\(\\),/:;<=>?@\\[\\\\\\]\\{\\}\\s]+)";

	public IEnumerable<string> Content { get; private set; }

	public BatchResponseSplitter(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			Content = Enumerable.Empty<string>();
			return;
		}
		int num = body.IndexOf("\r\n");
		int num2 = body.IndexOf("--");
		if (num < 0 || num2 < 0)
		{
			Content = Enumerable.Empty<string>();
			return;
		}
		string text = body.Substring(num2 + 2, num - 1).Trim();
		string boundary = "--" + text;
		Content = SplitContent(body, boundary);
	}

	private static bool TryGetBoundary(string header, out string boundary)
	{
		boundary = null;
		Match match = Regex.Match(header, "\\s*Content-Type:\\s*multipart/mixed\\s*;\\s*boundary\\s*=\\s*(?<boundary>[^\\(\\),/:;<=>?@\\[\\\\\\]\\{\\}\\s]+)");
		if (match.Success)
		{
			boundary = match.Groups["boundary"].Value;
		}
		return match.Success;
	}

	private static int FindHeaderEnd(string content, int startIdx)
	{
		int num = content.IndexOf("\r\n\r\n", startIdx);
		if (num == -1)
		{
			return 0;
		}
		return num + "\r\n\r\n".Length;
	}

	private IEnumerable<string> SplitContent(string body, string boundary)
	{
		int idx = body.IndexOf(boundary);
		if (idx == -1)
		{
			throw new ArgumentException("no response parts found.");
		}
		idx += boundary.Length;
		do
		{
			int num;
			int newIdx = (num = body.IndexOf(boundary, idx));
			if (num == -1)
			{
				break;
			}
			string part = body.Substring(idx, newIdx - idx);
			int headerEnd = FindHeaderEnd(part, 0);
			if (TryGetBoundary(part.Substring(0, headerEnd), out var innerBoundary))
			{
				string innerBody = part.Substring(headerEnd);
				string innerDashBoundary = "--" + innerBoundary;
				foreach (string item in SplitContent(innerBody, innerDashBoundary))
				{
					yield return item;
				}
			}
			else
			{
				headerEnd = FindHeaderEnd(part, headerEnd);
				yield return part.Substring(headerEnd);
			}
			idx = newIdx + boundary.Length;
		}
		while (body.Length > idx + 1 && !(body.Substring(idx, 2) == "--"));
	}
}
