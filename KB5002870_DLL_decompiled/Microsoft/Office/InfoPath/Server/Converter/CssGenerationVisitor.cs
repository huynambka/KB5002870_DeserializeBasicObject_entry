using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class CssGenerationVisitor : AspxDepthFirstWalkingVisitor, IDisposable
{
	private TextWriter _textWriter;

	private ConverterLog _converterLog;

	private Browser _browser;

	private View _view;

	internal CssGenerationVisitor(TextWriter textWriter, ConverterLog converterLog, Browser browser, View view)
	{
		_textWriter = textWriter;
		_converterLog = converterLog;
		_browser = browser;
		_view = view;
	}

	internal override void VisitDocument(AspxDocument document)
	{
		string[] array = new string[2] { "<style>", "</style>" };
		string strHtml;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			stringWriter.Write(array[0]);
			document.CssStyleSheet.Render(stringWriter);
			stringWriter.Write(array[1]);
			stringWriter.Flush();
			strHtml = stringWriter.ToString();
		}
		string text = SafeHtml.GetSafeHtmlStandardSecurity(strHtml);
		if (text == null)
		{
			_converterLog.Add(ConverterLogId.ConverterCssInvalid, ConverterLogLocation.NoInformation(), _view.Name);
			return;
		}
		if (_browser.Type == BrowserType.Netscape)
		{
			text = text.Replace("box-sizing", "-moz-box-sizing");
		}
		else if (_browser.Type == BrowserType.Safari)
		{
			text = text.Replace("box-sizing", "-webkit-box-sizing");
		}
		string[] array2 = text.Split(array, StringSplitOptions.RemoveEmptyEntries);
		if (array2.Length != 1)
		{
			_converterLog.Add(ConverterLogId.ConverterCssInvalid, ConverterLogLocation.NoInformation(), _view.Name);
		}
		else
		{
			_textWriter.Write(array2[0]);
		}
	}

	void IDisposable.Dispose()
	{
		((IDisposable)_textWriter).Dispose();
		_textWriter = null;
	}
}
