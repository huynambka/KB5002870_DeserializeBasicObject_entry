using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterXmlFile : DataAdapter
{
	private const string XSolnNoServerScheme = "x-soln:///";

	private string _name;

	private string _fileUrl;

	private bool _queryOnLoad;

	private string _dataObjectName;

	private string _udcType;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	internal override string UdcType => _udcType;

	internal string FileUrl => _fileUrl;

	internal bool IsFileInSolution
	{
		get
		{
			string key = ComputeSolutionFileName();
			return _solution.Files.ContainsKey(key);
		}
	}

	internal string DataObjectName => _dataObjectName;

	internal DataAdapterXmlFile()
	{
	}

	internal DataAdapterXmlFile(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.Write(_fileUrl);
		writer.Write(_queryOnLoad);
		writer.WriteStringOrNull(_dataObjectName);
		writer.Write(_udcType);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_fileUrl = reader.ReadString();
		_queryOnLoad = reader.ReadBoolean();
		_dataObjectName = reader.ReadStringOrNull();
		_udcType = reader.ReadString();
		BaseDeserialize(reader);
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		_fileUrl = dataAdapterNode.GetAttribute("fileUrl", string.Empty);
		_solution = solution;
		_udcType = "XmlQuery";
		if (!string.IsNullOrEmpty(_fileUrl))
		{
			Uri uri = new Uri(_fileUrl, UriKind.RelativeOrAbsolute);
			if (uri.IsAbsoluteUri && (uri.IsFile || uri.IsUnc))
			{
				solution.ConverterLog.Add(ConverterLogId.XmlDataAdapterHasLocalOrUncFilePath, ConverterLogLocation.Create(dataAdapterNode.ToString()));
			}
		}
		XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode("../parent::*[local-name(.) = 'dataObject']", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_dataObjectName = xPathNavigator.GetAttribute("name", string.Empty);
			if (string.IsNullOrEmpty(_name))
			{
				_name = _dataObjectName;
			}
			_queryOnLoad = dataAdapterNode.GetAttribute("initOnLoad", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
		if (serverConfigNode != null)
		{
			XPathNavigator xPathNavigator2 = serverConfigNode.CreateNavigator().SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "*[local-name(.) = 'xmlFileAdapterExtension'][@ref={0}]", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(_name) }), solutionNamespaceManager);
			if (xPathNavigator2 != null && xPathNavigator2.GetAttribute("isRest", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase))
			{
				_udcType = "Rest";
			}
		}
		ReadDclInformation(serverConfigNode, "xsf2:xmlFileAdapterExtension", solutionNamespaceManager);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterXmlFile(this, document);
	}

	internal void Execute(string fileUrl, XPathNavigator output, Document document, DataAdapterCredentials credentials, bool useDcl, out long auxDomSize)
	{
		SolutionFile value = null;
		Canary.CheckCanaryPassedValidation();
		auxDomSize = 0L;
		if (fileUrl.StartsWith("x-soln:///", StringComparison.OrdinalIgnoreCase))
		{
			string key = fileUrl.Substring("x-soln:///".Length, fileUrl.Length - "x-soln:///".Length);
			if (!_solution.Files.TryGetValue(key, out value))
			{
				throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidXmlFileLocation, fileUrl);
			}
		}
		else if (_solution.Information.MinimalClientToOpen <= ClientVersion.InfoPath12)
		{
			_solution.Files.TryGetValue(fileUrl, out value);
		}
		if (value != null)
		{
			SafeXmlDocument safeXmlDocument = null;
			using (Stream stream = new DataAdapterCheckSizeStream(value.ReadFile(), this))
			{
				try
				{
					safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
					safeXmlDocument.PreserveWhitespace = true;
					safeXmlDocument.SafeLoad(stream);
					auxDomSize = stream.Length;
				}
				catch (XmlException exception)
				{
					HandleExecuteException(exception, string.Empty);
				}
				catch (WebException exception2)
				{
					HandleExecuteException(exception2, string.Empty);
				}
			}
			CommitIoResult(safeXmlDocument, output, document);
		}
		else
		{
			ExecuteNonSolutionFile(fileUrl, output, document, credentials, useDcl, out auxDomSize);
		}
	}

	private void ExecuteNonSolutionFile(string fileUrl, XPathNavigator output, Document document, DataAdapterCredentials credentials, bool useDcl, out long auxDomSize)
	{
		fileUrl = GetVerifiedUrlForNonSolutionFile(fileUrl, document, credentials, useDcl);
		Stopwatch stopwatch = null;
		auxDomSize = 0L;
		try
		{
			stopwatch = Stopwatch.StartNew();
			Stream adapterResponseStream = null;
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				if (!ProxyExecutorHelper.InvokeXmlAdapterHelper(new DataAdapterInformation(Name, Kind, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType.XmlFile), credentials, fileUrl, out adapterResponseStream, out var proxyException))
				{
					Exception ex = ((proxyException.InnerException != null) ? proxyException.InnerException : proxyException);
					if (ex is WebException)
					{
						throw ex;
					}
					throw new WebException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericExecuteFailure), ex);
				}
			}
			else if (!DataAdapterSharepointListQuery.IsUriLocal(fileUrl))
			{
				adapterResponseStream = GetXmlFileStreamThroughHttpRequest(new Uri(fileUrl), credentials);
			}
			else
			{
				DataAdapterUtil.Impersonate(new DataAdapterInformation(Name, Kind), credentials.UserName, credentials.Password, delegate(bool differentIdentity)
				{
					using WebHolder webHolder = new WebHolder();
					webHolder.Query(fileUrl, differentIdentity);
					SPFile file = webHolder.Web.GetFile(fileUrl);
					if (file.Exists)
					{
						byte[] buffer = file.OpenBinary();
						adapterResponseStream = new MemoryStream(buffer, writable: false);
					}
					else
					{
						adapterResponseStream = GetXmlFileStreamThroughHttpRequest(new Uri(fileUrl), credentials);
					}
				});
			}
			SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			using (adapterResponseStream)
			{
				using DataAdapterCheckSizeStream dataAdapterCheckSizeStream = new DataAdapterCheckSizeStream(adapterResponseStream, this);
				safeXmlDocument.PreserveWhitespace = true;
				safeXmlDocument.SafeLoad(dataAdapterCheckSizeStream);
				auxDomSize = dataAdapterCheckSizeStream.Size;
			}
			DataAdapter.LogSsoAttempted(credentials);
			CommitIoResult(safeXmlDocument, output, document);
		}
		catch (UnauthorizedAccessException exception)
		{
			HandleExecuteException(exception, string.Empty);
		}
		catch (XmlException exception2)
		{
			HandleExecuteException(exception2, string.Empty);
		}
		catch (WebException ex2)
		{
			if (ex2.Status == WebExceptionStatus.Timeout)
			{
				Monitoring.LogEventTag(1831953011u, MonitoringEvent.IpfsDataConnectionTimeout, base.Solution, DataObjectName);
			}
			if (ex2.Status == WebExceptionStatus.ProtocolError)
			{
				HandleExecuteException(ex2, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionXmlFileNotFound));
			}
			else
			{
				HandleExecuteException(ex2, string.Empty);
			}
		}
		finally
		{
			DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
		}
	}

	internal static Stream GetXmlFileStreamThroughHttpRequest(Uri fileUri, DataAdapterCredentials credentials)
	{
		Stream stream = null;
		WebRequest webRequest = DataAdapter.CreateWebRequestHelper(fileUri);
		webRequest.Credentials = DataAdapter.CreateCredentialCache(webRequest.RequestUri, credentials);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(fileUri.Query);
		if (nameValueCollection["noredirect"] == null || !nameValueCollection["noredirect"].Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			webRequest.Headers.Add("Translate", "F");
		}
		return webRequest.GetResponse().GetResponseStream();
	}

	private string GetVerifiedUrlForNonSolutionFile(string fileUrl, Document document, DataAdapterCredentials credentials, bool useDcl)
	{
		fileUrl = DataAdapterUtil.GetDomainSafeUrl(this, document, fileUrl, useDcl);
		Uri uri = null;
		try
		{
			uri = new Uri(fileUrl);
		}
		catch (UriFormatException innerException)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException, InfoPathResourceManager.Ids.DataAdapterConversionErrorInvalidXmlAdapterFile, fileUrl);
			throw ex;
		}
		if (uri.IsUnc || uri.IsFile)
		{
			DataAdapterException ex2 = ((!useDcl) ? new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidXmlFileLocation, fileUrl) : new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.InvalidConnectionFileLink));
			throw ex2;
		}
		CheckUdcDataRequireSsl(fileUrl, credentials);
		return fileUrl;
	}

	private void HandleExecuteException(Exception exception, string safeMessage)
	{
		DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, exception, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
		if (!string.IsNullOrEmpty(safeMessage))
		{
			ex.SafeUserMessage = safeMessage;
		}
		ex.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterQueryFailure);
		throw ex;
	}

	private static void CommitIoResult(XmlDocument result, XPathNavigator output, Document document)
	{
		WebServiceHelper.ReplaceChildren(result.CreateNavigator(), output, document);
	}

	internal string ComputeSolutionFileName()
	{
		if (_fileUrl.StartsWith("x-soln:///", StringComparison.OrdinalIgnoreCase))
		{
			return _fileUrl.Substring("x-soln:///".Length, _fileUrl.Length - "x-soln:///".Length);
		}
		return _fileUrl;
	}
}
