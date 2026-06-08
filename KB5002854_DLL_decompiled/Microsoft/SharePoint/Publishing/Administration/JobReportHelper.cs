using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Administration;

internal class JobReportHelper : IDisposable
{
	private const string LocalReportFileName = "localreport{0}.xml";

	private const string ServerReportFileName = "serverreport{0}.xml";

	private const string XSLTFileName = "xslt{0}.xsl";

	private const string ResultFileName = "result{0}.xml";

	private const string RootElementName = "ArrayOfReportMessage";

	private string path;

	private FileInfo localFile;

	private FileStream localFileStream;

	private XmlTextWriter xmlWriter;

	private XmlSerializer xmlSerializer;

	private bool isDisposed;

	internal bool Initialized
	{
		get
		{
			if (localFile != null)
			{
				return xmlWriter != null;
			}
			return false;
		}
	}

	internal JobReportHelper()
	{
		path = GetFilePath("localreport{0}.xml", Guid.NewGuid().ToString("N"));
		localFile = new FileInfo(path);
	}

	internal void Initialize()
	{
		ULS.SendTraceTag(930046262u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.Initialize(): Start.");
		if (localFile.Exists)
		{
			localFile.Delete();
		}
		localFileStream = localFile.Open(FileMode.CreateNew, FileAccess.Write);
		xmlWriter = new XmlTextWriter(localFileStream, Encoding.UTF8);
		xmlWriter.Formatting = Formatting.Indented;
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("ArrayOfReportMessage");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		xmlSerializer = new XmlSerializer(typeof(ReportMessage));
		ULS.SendTraceTag(930046263u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.Initialize(): End.");
	}

	internal void CloseFile()
	{
		ULS.SendTraceTag(930046264u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.CloseFile(): Start.");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndDocument();
		xmlWriter.Close();
		xmlWriter = null;
		xmlSerializer = null;
		localFileStream = null;
		ULS.SendTraceTag(930046265u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.CloseFile(): End.");
	}

	internal void MergeFile(SPFile file)
	{
		ULS.SendTraceTag(930046305u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.MergeFile(): Start.");
		CommonUtilities.ConfirmNotNull(file, "file");
		string suffix = Guid.NewGuid().ToString("N");
		string filePath = GetFilePath("serverreport{0}.xml", suffix);
		string filePath2 = GetFilePath("result{0}.xml", suffix);
		string filePath3 = GetFilePath("xslt{0}.xsl", suffix);
		FileInfo fileInfo = new FileInfo(filePath);
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		checked
		{
			try
			{
				using (FileStream fileStream = fileInfo.OpenWrite())
				{
					using Stream stream = file.OpenBinaryStream();
					byte[] buffer = new byte[4096];
					long num = stream.Length;
					long num2 = 0L;
					while (num > 0)
					{
						int num3 = stream.Read(buffer, 0, 4096);
						if (num3 != 0)
						{
							fileStream.Write(buffer, 0, num3);
							num -= num3;
							num2 += num3;
							continue;
						}
						break;
					}
				}
				FileInfo fileInfo2 = new FileInfo(filePath3);
				if (fileInfo2.Exists)
				{
					fileInfo2.Delete();
				}
				using (StreamWriter streamWriter = new StreamWriter(filePath3))
				{
					streamWriter.Write(string.Format(CultureInfo.InvariantCulture, "<xsl:stylesheet xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" version=\"1.0\">\r\n<xsl:template match=\"/\">\r\n  <ArrayOfReportMessage xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">\r\n  <xsl:copy-of select=\"/ArrayOfReportMessage/ReportMessage\"/>\r\n  <xsl:copy-of select=\"document('{0}')/ArrayOfReportMessage/ReportMessage\"/>\r\n  </ArrayOfReportMessage>\r\n</xsl:template>\r\n</xsl:stylesheet>\r\n", new object[1] { path }));
				}
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
				XsltSettings settings = new XsltSettings(enableDocumentFunction: true, enableScript: false);
				xslCompiledTransform.Load(filePath3, settings, null);
				using (XmlTextReader xmlTextReader = new XmlTextReader(filePath))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					using XmlWriter results = XmlWriter.Create(filePath2);
					XmlSecureResolver documentResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.Unrestricted));
					xslCompiledTransform.Transform(xmlTextReader, null, results, documentResolver);
				}
				using (FileStream fileStream2 = File.OpenRead(filePath2))
				{
					file.SaveBinary((Stream)fileStream2);
				}
				file.Update();
			}
			finally
			{
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
				if (File.Exists(filePath3))
				{
					File.Delete(filePath3);
				}
				if (File.Exists(filePath2))
				{
					File.Delete(filePath2);
				}
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			ULS.SendTraceTag(930046306u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "JobReportHelper.MergeFile(): End.");
		}
	}

	internal void Serialize(ReportMessage message)
	{
		xmlSerializer.Serialize(xmlWriter, message);
	}

	private static string GetFilePath(string format, string suffix)
	{
		return Path.Combine(Environment.GetEnvironmentVariable("temp"), string.Format(CultureInfo.InvariantCulture, format, new object[1] { suffix }));
	}

	~JobReportHelper()
	{
		dispose(isDisposing: false);
	}

	public void Dispose()
	{
		dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected void dispose(bool isDisposing)
	{
		if (isDisposed || !isDisposing)
		{
			return;
		}
		isDisposed = true;
		if (xmlWriter != null)
		{
			xmlWriter.Close();
			xmlWriter = null;
		}
		if (localFileStream != null)
		{
			localFileStream.Close();
			localFileStream = null;
		}
		if (localFile != null)
		{
			if (localFile.Exists)
			{
				localFile.Delete();
			}
			localFile = null;
		}
	}
}
