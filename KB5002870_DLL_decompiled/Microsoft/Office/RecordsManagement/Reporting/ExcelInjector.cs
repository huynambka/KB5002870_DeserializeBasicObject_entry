using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class ExcelInjector : IReportingInjection
{
	public const string strParamNamedRangePrefix = "NamedRange_";

	public const string strParamReplaceStringResources = "ReplaceStringResources";

	public const string strParamHiddenSheetPrefix = "Hidden_";

	public const string strParamSheetNamePrefix = "Name_";

	private const string strResourceMarker = "$Resources:";

	private const int cchResourceMarker = 11;

	public byte[] InjectData(byte[] template, object[][,] data, Hashtable parameters)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		int num = 0;
		ExcelXml excelXml = null;
		excelXml = ((!parameters.Contains("ReplaceStringResources")) ? new ExcelXml(template) : new ExcelXml(ReplaceStringResources(template)));
		string text = (string)parameters["FileName"];
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidParametersException(string.Format(CultureInfo.InvariantCulture, "Missing {0} parameter", new object[1] { "FileName" }));
		}
		excelXml.SetFileName(text);
		num = 0;
		string text2 = (string)parameters["NamedRange_" + num.ToString(CultureInfo.InvariantCulture)];
		while (num < data.Length && !string.IsNullOrEmpty(text2))
		{
			bool bHiddenSheet = parameters.Contains("Hidden_" + num.ToString(CultureInfo.InvariantCulture));
			string sheetName = (parameters.Contains("Name_" + num.ToString(CultureInfo.InvariantCulture)) ? ((string)parameters["Name_" + num.ToString(CultureInfo.InvariantCulture)]) : null);
			excelXml.AddDataAsSheetWithNamedRange(text2, data[num], bHiddenSheet, sheetName);
			num++;
			text2 = (string)parameters["NamedRange_" + num.ToString(CultureInfo.InvariantCulture)];
		}
		if (num != data.Length)
		{
			throw new InvalidParametersException(string.Format(CultureInfo.InvariantCulture, "Missing {0} parameter", new object[1] { "NamedRange_" + num.ToString(CultureInfo.InvariantCulture) }));
		}
		return excelXml.GetBytes();
	}

	private static string ReplaceStringResources(byte[] rgbTemplate)
	{
		StreamReader streamReader = new StreamReader(new MemoryStream(rgbTemplate));
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
			{
				int num = 0;
				int num2;
				for (num2 = text.IndexOf("$Resources:", num, StringComparison.Ordinal); num2 > 0; num2 = text.IndexOf("$Resources:", num2, StringComparison.Ordinal))
				{
					stringBuilder.Append(text.Substring(num, num2 - num));
					StringBuilder stringBuilder2 = new StringBuilder();
					int num3 = num2 + 11;
					char c = ((num3 < text.Length) ? text[num3] : ' ');
					while (num3 < text.Length && (char.IsLetterOrDigit(c) || c == '_'))
					{
						stringBuilder2.Append(c);
						num3++;
						c = ((num3 < text.Length) ? text[num3] : ' ');
					}
					stringBuilder.Append(SPHttpUtility.HtmlEncode(Utility.GetResourceString(stringBuilder2.ToString())));
					num2 += stringBuilder2.Length + 11;
					num = num2;
				}
				stringBuilder.Append(text.Substring(num));
				stringBuilder.Append("\r\n");
			}
		}
		catch
		{
			throw;
		}
		finally
		{
			streamReader?.Close();
		}
		return stringBuilder.ToString();
	}
}
