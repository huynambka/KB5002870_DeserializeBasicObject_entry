using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.IO.Packaging;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public abstract class ARequestLogger
{
	private const string RequestFilename = "Request.txt";

	private const string ResponseFilename = "Response.txt";

	private const string MetadataFilename = "Metadata.xml";

	private const int MaxDirectoryLength = 245;

	private const int MaxFullFilenameLength = 260;

	private const string RequestZipFilename = "raw\\0000_c.txt";

	private const string ResponseZipFilename = "raw\\0000_s.txt";

	private const string MetadataZipFilename = "raw\\0000_m.xml";

	private const string FiddlerExtension = ".saz";

	private const string XmlEncodingAttribute = "utf-8";

	private const string XmlSessionElement = "Session";

	private const string XmlSidAttribute = "SID";

	private const string XmlSidAttributeValue = "0";

	private const string XmlBitFlagsAttribute = "BitFlags";

	private const string XmlBitFlagsAttributeValue = "18";

	private const string XmlSessionTimersElement = "SessionTimers";

	private const string XmlClientConnectedAttribute = "ClientConnected";

	private const string XmlClientDoneRequestAttribute = "ClientDoneRequest";

	private const string XmlServerGotRequestAttribute = "ServerGotRequest";

	private const string XmlServerDoneResponseAttribute = "ServerDoneResponse";

	private const string XmlClientBeginResponseAttribute = "ClientBeginResponse";

	private const string XmlClientDoneResponseAttribute = "ClientDoneResponse";

	private static readonly Regex InvalidFilenameChars = new Regex("[^[A-Z0-9 .-]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly string HostRequestLogDirectory = Path.Combine(Config.DataDirectory, "RestrictedLogs", "HostRequests");

	protected const string HttpPost = "POST";

	protected const string HttpGet = "GET";

	protected abstract string Protocol { get; }

	protected List<string> PreHeadersRequest(string httpMethod, string url)
	{
		List<string> list = new List<string>();
		list.Add($"{httpMethod} {url} HTTP/1.1");
		if (Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out var result))
		{
			list.Add($"Host: {result.Host}");
		}
		return list;
	}

	protected List<string> PreHeadersResponse(HttpStatusCode status)
	{
		return new List<string> { $"HTTP/1.1 {(int)status} {status}" };
	}

	protected bool CanLog(bool isRequest, string extraInfo, string sessionId, ref Guid token)
	{
		if (!Config.GetValue("AllowHostRequestLogging", defaultValue: false))
		{
			Log.TraceTag(4034629u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Not logging because the feature is disabled. [ExtraInfo: {0}] [IsRequest: {1}] [Protocol: {2}]", extraInfo, isRequest, Protocol);
			return false;
		}
		if (string.IsNullOrEmpty(sessionId))
		{
			Log.ShipAssertTag(4034630u, (LogCategory)670, false, "LogHostRequests: Not logging. No sessionId was provided. [ExtraInfo: {0}] [IsRequest: {1}] [Protocol: {2}]", extraInfo, isRequest, Protocol);
			return false;
		}
		if (!Guid.TryParseExact(sessionId, "D", out var _))
		{
			Log.ShipAssertTag(4034583u, (LogCategory)670, false, "LogHostRequests: Not logging. SessionId wasn't parsable as a \"D\" formatted Guid. [SessionId: {0}]", sessionId);
			return false;
		}
		Directory.CreateDirectory(HostRequestLogDirectory);
		ulong value = Config.GetValue("LogHostRequestMinimumFreeSpace", 10737418240uL);
		ulong? freeBytesAvailableToCaller = IOUtil.GetFreeBytesAvailableToCaller(HostRequestLogDirectory);
		if (!freeBytesAvailableToCaller.HasValue || freeBytesAvailableToCaller < value)
		{
			Log.TraceTag(4034584u, (LogCategory)670, Log.Level.Error, "LogHostRequests: Not logging. Insufficient disk space. [ActualFreeSpace: {0}] [MinimumFreeSpaceResired: {1}]", freeBytesAvailableToCaller, value);
			return false;
		}
		if (isRequest)
		{
			token = Guid.NewGuid();
		}
		Log.ShipAssertTag(4034631u, (LogCategory)670, Log.CorrelationGet().ToString() != Guid.Empty.ToString(), "LogHostRequests: No correlationId was provided.  We will log, but it will not be easily mappable to the roundtrip that caused it. [ExtraInfo: {0}] [IsRequest: {1}] [Protocol: {2}] [Token: {3}]", extraInfo, isRequest, Protocol, token);
		Log.TraceTag(4034632u, (LogCategory)670, Log.Level.Info, "LogHostRequests: This is loggable. [ExtraInfo: {0}] [IsRequest: {1}] [Protocol: {2}] [Token: {3}]", extraInfo, isRequest, Protocol, token);
		return true;
	}

	protected virtual void CreateSazFile(DirectoryInfo directory, string requestFilename, string responseFilename, DateTime startedUtc, HttpStatusCode status)
	{
		DirectoryInfo parent = directory.Parent;
		string text = Path.Combine(directory.FullName, "Metadata.xml");
		Uri partUriDocument = PackUriHelper.CreatePartUri(new Uri("raw\\0000_c.txt", UriKind.Relative));
		Uri partUriDocument2 = PackUriHelper.CreatePartUri(new Uri("raw\\0000_s.txt", UriKind.Relative));
		Uri partUriDocument3 = PackUriHelper.CreatePartUri(new Uri("raw\\0000_m.xml", UriKind.Relative));
		string text2 = string.Format("{0} {1}{2}", directory.Name, status, ".saz");
		string text3 = Path.Combine(parent.FullName, text2);
		checked
		{
			if (text3.Length > 260 && parent.FullName.Length + 1 + ".saz".Length < 260)
			{
				int num = text3.Length - 260 + ".saz".Length;
				string text4 = text2.Substring(0, text2.Length - num) + ".saz";
				Log.TraceTag(4034633u, (LogCategory)670, Log.Level.Warning, "LogHostRequests: Desired saz filename [{0}] is too long.  Shortning to [{1}]", text3, text4);
				text3 = text4;
			}
			if (!File.Exists(requestFilename))
			{
				Log.ShipAssertTag(4034587u, (LogCategory)670, false, "LogHostRequests: Not creating saz file because the request file was missing. [RequestFilename: {0}]", requestFilename);
				return;
			}
			if (!File.Exists(responseFilename))
			{
				Log.ShipAssertTag(4034588u, (LogCategory)670, false, "LogHostRequests: Not creating saz file because the response file was missing. [ResponseFilename: {0}]", responseFilename);
				return;
			}
			CreateMetadataFile(text, startedUtc);
			Log.TraceTag(4034589u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Creating saz file.");
			using (Package package = Package.Open(text3, FileMode.Create))
			{
				AddPartToZipPackage(package, partUriDocument, requestFilename, "text/plain");
				AddPartToZipPackage(package, partUriDocument2, responseFilename, "text/plain");
				AddPartToZipPackage(package, partUriDocument3, text, "text/xml");
			}
			Log.TraceTag(4034590u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Deleting files.");
			Directory.Delete(directory.FullName, recursive: true);
			Log.TraceTag(4034591u, (LogCategory)670, Log.Level.Info, "LogHostRequests: Finished creating saz file for roundtrip.");
		}
	}

	private void CreateMetadataFile(string metadataFilename, DateTime startedUtc)
	{
		Log.TraceTag(4034592u, (LogCategory)670, Log.Level.Verbose, "LogHostRequests: Creating XML metadata file.");
		XmlDocument xmlDocument = new XmlDocument();
		XmlDeclaration xmlDeclaration = xmlDocument.CreateNode(XmlNodeType.XmlDeclaration, "", "") as XmlDeclaration;
		xmlDeclaration.Encoding = "utf-8";
		xmlDocument.AppendChild(xmlDeclaration);
		XmlElement xmlElement = xmlDocument.CreateElement("Session");
		xmlElement.SetAttribute("SID", "0");
		xmlElement.SetAttribute("BitFlags", "18");
		string value = startedUtc.ToString("o");
		string value2 = DateTime.UtcNow.ToString("o");
		XmlElement xmlElement2 = xmlDocument.CreateElement("SessionTimers");
		xmlElement2.SetAttribute("ClientConnected", value);
		xmlElement2.SetAttribute("ClientDoneRequest", value);
		xmlElement2.SetAttribute("ServerGotRequest", value);
		xmlElement2.SetAttribute("ServerDoneResponse", value);
		xmlElement2.SetAttribute("ClientBeginResponse", value);
		xmlElement2.SetAttribute("ClientDoneResponse", value2);
		xmlElement.AppendChild(xmlElement2);
		xmlDocument.AppendChild(xmlElement);
		xmlDocument.Save(metadataFilename);
	}

	private void AddPartToZipPackage(Package package, Uri partUriDocument, string documentPath, string contentType)
	{
		if (!File.Exists(documentPath))
		{
			Log.ShipAssertTag(4034593u, (LogCategory)670, false, "LogHostRequests: Not adding file to zip package because it was not present. [DocumentPath: {0}]", documentPath);
			return;
		}
		PackagePart packagePart = package.CreatePart(partUriDocument, contentType);
		using (FileStream fileStream = new FileStream(documentPath, FileMode.Open, FileAccess.Read))
		{
			fileStream.CopyTo(packagePart.GetStream());
		}
		package.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://schemas.openxmlformats.org/package/2006/relationships/meta data/core-properties");
	}

	protected bool GetPaths(string extraInfo, DateTime startedUtc, string sessionId, Guid token, out DirectoryInfo directory, out string requestFilename, out string responseFilename)
	{
		string text = InvalidFilenameChars.Replace(extraInfo, "_");
		string path = string.Format("{0} {1} {2} {3}", startedUtc.ToString("HH\\hmm\\mss\\sffff"), Log.CorrelationGet().ToString("D"), text, token.ToString("N")).Trim();
		string text2 = Path.Combine(HostRequestLogDirectory, sessionId ?? Guid.Empty.ToString(), Protocol);
		string text3 = Path.Combine(text2, path);
		if (text3.Length >= 245 && text2.Length < 245)
		{
			string text4 = text3.Substring(0, 245).Trim();
			Log.TraceTag(4034634u, (LogCategory)670, Log.Level.Warning, "LogHostRequests: Desired directory name: [{0}] too long.  Shortning to [{1}]", text3, text4);
			text3 = text4;
		}
		try
		{
			directory = Directory.CreateDirectory(text3);
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(4034594u, (LogCategory)670, ex, "");
			requestFilename = null;
			responseFilename = null;
			directory = null;
			return false;
		}
		requestFilename = Path.Combine(text3, "Request.txt");
		responseFilename = Path.Combine(text3, "Response.txt");
		return true;
	}

	protected virtual void LogToDisk(Stream stream, NameValueCollection headers, string filePath, List<string> preHeaders, long streamLength = 0L, bool addContentLength = false)
	{
		bool flag = stream != null;
		if (flag && (!stream.CanSeek || !stream.CanRead))
		{
			Log.TraceTag(4034595u, (LogCategory)670, Log.Level.Warning, "LogHostRequests: Unable to Generate trace for stream. [CanSeek: {0}] [CanRead: {1}] [Desired File: {2}]", stream.CanSeek, stream.CanRead, filePath);
			return;
		}
		if (File.Exists(filePath))
		{
			Log.ShipAssertTag(4034624u, (LogCategory)670, !File.Exists(filePath), "LogHostRequests: Attempted to overwrite file with [Desired File Name: {0}]", filePath);
			return;
		}
		if (flag && !addContentLength)
		{
			streamLength = stream.Length;
		}
		using StreamWriter streamWriter = File.CreateText(filePath);
		foreach (string preHeader in preHeaders)
		{
			streamWriter.WriteLine(preHeader);
		}
		if (headers != null)
		{
			string[] allKeys = headers.AllKeys;
			foreach (string text in allKeys)
			{
				string arg = headers[text];
				streamWriter.WriteLine("{0}: {1}", text, arg);
			}
		}
		if (addContentLength)
		{
			streamWriter.WriteLine("Content-Length: {0}", streamLength);
		}
		streamWriter.WriteLine();
		if (flag)
		{
			long position = stream.Position;
			stream.Seek(0L, SeekOrigin.Begin);
			streamWriter.Flush();
			stream.CopyTo(streamWriter.BaseStream);
			stream.Seek(position, SeekOrigin.Begin);
		}
	}

	protected Stream ConvertToJsonStream(object obj)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(obj.GetType());
		MemoryStream memoryStream = null;
		MemoryStream memoryStream2 = null;
		try
		{
			memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, obj);
			memoryStream2 = memoryStream;
			memoryStream = null;
			return memoryStream2;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	protected Stream ConvertToStringStream(string s)
	{
		return new MemoryStream(Encoding.ASCII.GetBytes(s));
	}
}
