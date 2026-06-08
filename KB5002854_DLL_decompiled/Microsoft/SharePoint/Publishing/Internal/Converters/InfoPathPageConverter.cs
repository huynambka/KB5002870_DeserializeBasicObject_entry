using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.Office.Server.Cabinet;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class InfoPathPageConverter : BaseContentConverter
{
	internal const string SettingsXmlName = "InfoPathPageConverterSettings";

	internal const string SettingsSelectedViewNode = "SelectedView";

	internal const string SettingsSelectedViewNameAttribute = "Name";

	protected override void Convert()
	{
		try
		{
			using FileStream stream = new FileStream(base.ConfigFilePath, FileMode.Open, FileAccess.Read);
			using StreamReader streamReader = new StreamReader(stream);
			string s = streamReader.ReadToEnd();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string xpath = "//FilePlaceHolder";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//SelectedView");
			string text = string.Empty;
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes["Name"];
				if (xmlAttribute != null && xmlAttribute.Value != null)
				{
					text = xmlAttribute.Value;
				}
			}
			if (xmlNodeList.Count < 1 || string.IsNullOrEmpty(text))
			{
				LogEntry logEntry = new LogEntry();
				logEntry.Message = Resources.GetString("InfoPathConverterFileNotFound");
				logEntry.WriteEventToLogFile();
				Console.WriteLine(logEntry.Message);
				Environment.ExitCode = 1;
				return;
			}
			byte[] buffer = System.Convert.FromBase64String(xmlNodeList[0].InnerXml);
			try
			{
				using MemoryStream stream2 = new MemoryStream(buffer, writable: false);
				using CabinetExtractor cabinetExtractor = new CabinetExtractor();
				using Stream input = cabinetExtractor.Extract(stream2, text);
				using XmlTextReader xmlTextReader2 = new XmlTextReader(input);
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
			catch (XmlException)
			{
				LogEntry logEntry2 = new LogEntry();
				logEntry2.Message = Resources.GetString("InfoPathConverterCorruptCab");
				logEntry2.WriteEventToLogFile();
				Console.WriteLine(logEntry2.Message);
				Environment.ExitCode = 1;
			}
		}
		catch (Exception ex2)
		{
			LogEntry logEntry3 = new LogEntry();
			logEntry3.Message = ex2.Message;
			logEntry3.WriteEventToLogFile();
			Console.WriteLine(ex2.Message);
			Environment.ExitCode = 1;
			throw;
		}
	}
}
