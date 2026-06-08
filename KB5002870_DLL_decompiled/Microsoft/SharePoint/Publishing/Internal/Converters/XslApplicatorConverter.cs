using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Xsl;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class XslApplicatorConverter : BaseContentConverter
{
	protected override void Convert()
	{
		try
		{
			FileStream stream = new FileStream(base.ConfigFilePath, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(stream);
			string s = streamReader.ReadToEnd();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string xpath = "//FilePlaceHolder";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			if (xmlNodeList.Count < 1)
			{
				LogEntry logEntry = new LogEntry();
				logEntry.Message = Resources.GetString("ErrorXslConvXslNotFound");
				logEntry.WriteEventToLogFile();
				Console.WriteLine(logEntry.Message);
				Environment.ExitCode = 1;
				return;
			}
			byte[] array = System.Convert.FromBase64String(xmlNodeList[0].InnerXml);
			Decoder decoder = Encoding.UTF8.GetDecoder();
			int charCount = decoder.GetCharCount(array, 0, array.GetLength(0));
			char[] array2 = new char[charCount];
			decoder.GetChars(array, 0, array.GetLength(0), array2, 0);
			string s2 = new string(array2);
			StringReader input = new StringReader(s2);
			XmlTextReader xmlTextReader2 = new XmlTextReader(input);
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xmlTextReader2, null, null);
			using (XmlTextReader xmlTextReader3 = new XmlTextReader(base.InputFilePath))
			{
				xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
				using XmlWriter results = XmlWriter.Create(base.OutputFilePath);
				xslCompiledTransform.Transform(xmlTextReader3, null, results, null);
			}
			Environment.ExitCode = 0;
		}
		catch (XmlException ex)
		{
			LogException(ex);
		}
		catch (XsltException ex2)
		{
			LogException(ex2);
		}
		catch (Exception ex3)
		{
			LogException(ex3);
			throw;
		}
	}

	private static void LogException(Exception ex)
	{
		LogEntry logEntry = new LogEntry();
		logEntry.Message = ex.Message;
		logEntry.WriteEventToLogFile();
		Console.WriteLine(ex.Message);
		Environment.ExitCode = 1;
	}
}
