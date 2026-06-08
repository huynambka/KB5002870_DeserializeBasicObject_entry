using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterSharePointDav : DataAdapter
{
	internal sealed class UntypedValue : IBinarySerializable
	{
		private string _value;

		internal string Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
			}
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(_value);
		}

		internal void Deserialize(EnhancedBinaryReader reader)
		{
			_value = reader.ReadStringOrNull();
		}
	}

	internal sealed class DavAdapterAttributes : IBinarySerializable
	{
		private string _name;

		private bool _overwriteAllowed;

		private bool _queryAllowed;

		private bool _submitAllowed;

		private UntypedValue _folderUrl;

		private TypedValue _filename;

		internal string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		internal bool OverwriteAllowed
		{
			get
			{
				return _overwriteAllowed;
			}
			set
			{
				_overwriteAllowed = value;
			}
		}

		internal bool QueryAllowed
		{
			get
			{
				return _queryAllowed;
			}
			set
			{
				_queryAllowed = value;
			}
		}

		internal bool SubmitAllowed
		{
			get
			{
				return _submitAllowed;
			}
			set
			{
				_submitAllowed = value;
			}
		}

		internal UntypedValue FolderUrl
		{
			get
			{
				return _folderUrl;
			}
			set
			{
				_folderUrl = value;
			}
		}

		internal TypedValue FileName
		{
			get
			{
				return _filename;
			}
			set
			{
				_filename = value;
			}
		}

		internal DavAdapterAttributes()
		{
			_folderUrl = new UntypedValue();
			_filename = new TypedValue();
		}

		internal DavAdapterAttributes(Solution solution, EnhancedBinaryReader reader)
		{
			Deserialize(reader, solution);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(_name);
			writer.Write(_overwriteAllowed);
			writer.Write(_queryAllowed);
			writer.Write(_submitAllowed);
			_folderUrl.Serialize(writer);
			_filename.Serialize(writer);
		}

		internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
		{
			_name = reader.ReadStringOrNull();
			_overwriteAllowed = reader.ReadBoolean();
			_queryAllowed = reader.ReadBoolean();
			_submitAllowed = reader.ReadBoolean();
			_folderUrl.Deserialize(reader);
			_filename.Deserialize(reader, solution);
		}
	}

	private DavAdapterAttributes _davAdapter;

	public override string Name => _davAdapter.Name;

	internal DavAdapterAttributes Properties => _davAdapter;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal override string UdcType => "SharePointLibrary";

	internal bool AllowOverwrite => _davAdapter.OverwriteAllowed;

	internal DataAdapterSharePointDav()
	{
		_davAdapter = new DavAdapterAttributes();
	}

	internal DataAdapterSharePointDav(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		_davAdapter.Serialize(writer);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_davAdapter.Deserialize(reader, _solution);
		BaseDeserialize(reader);
	}

	internal sealed override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_davAdapter.Name = dataAdapterNode.GetAttribute("name", string.Empty);
		_davAdapter.OverwriteAllowed = dataAdapterNode.GetAttribute("overwriteAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_davAdapter.QueryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_davAdapter.SubmitAllowed = dataAdapterNode.GetAttribute("submitAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode("xsf:folderURL", solutionNamespaceManager);
		_davAdapter.FolderUrl.Value = xPathNavigator.GetAttribute("value", string.Empty);
		xPathNavigator = dataAdapterNode.SelectSingleNode("xsf:fileName", solutionNamespaceManager);
		_davAdapter.FileName.SetValueFromNode(_solution, xPathNavigator);
		ReadDclInformation(serverConfigNode, "xsf2:davAdapterExtension", solutionNamespaceManager);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		try
		{
			return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterSharePointDav(this, document);
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	internal void Execute(XPathNavigator input, Uri folderUri, bool allowOverwrite, XPathTypedValue fileNameXpath, bool ensureXMLExtension, Document document, DataAdapterCredentials credentials, bool useDcl)
	{
		Canary.CheckCanaryPassedValidation();
		try
		{
			if (!_davAdapter.SubmitAllowed)
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSubmitNotAllowed);
				throw ex;
			}
			string text = ((XPathTypedValueHost)(object)fileNameXpath).EvaluateSingleNode().Trim();
			if (text == null || text.Length == 0)
			{
				DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitFileNameEmptyOrWhiteSpace);
				throw ex2;
			}
			Uri targetUri = GetTargetUri(folderUri, text, ensureXMLExtension);
			targetUri = DataAdapterUtil.GetDomainSafeUri(this, document, targetUri, useDcl);
			bool flag = IsUrlLocalSite(targetUri.OriginalString);
			PartialTrustExecutorHelper.DataConnectionSettingsSupported(this, credentials, flag, InfoPathResourceManager.Ids.UserCodeDocLibSubmitImpersonationNotSupported, InfoPathResourceManager.Ids.UserCodeDocLibSubmitNonLocalNotSupported);
			byte[] buffer = ProperOuterXml(input);
			if (flag)
			{
				UploadToLocalSite(targetUri, buffer, allowOverwrite, credentials);
			}
			else
			{
				Upload(targetUri, buffer, credentials, allowOverwrite);
			}
			document.WasSavedOrSubmitted = true;
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	internal bool IsUrlLocalSite(string targetUrl)
	{
		string stringUri = ((targetUrl[targetUrl.Length - 1] == '/') ? targetUrl.Substring(0, targetUrl.Length - 1) : targetUrl);
		return DatabaseHelper.SPSiteExists(CreateUriForDataConnection(null, stringUri, UriKind.Absolute));
	}

	private Uri GetTargetUri(Uri targetFolderUri, string fileName, bool ensureXMLExtension)
	{
		if (!targetFolderUri.IsAbsoluteUri)
		{
			throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitNotValidAbsoluteUrl, targetFolderUri.OriginalString);
		}
		if (fileName != null)
		{
			fileName = fileName.Trim();
		}
		if (fileName == null || fileName.Length == 0)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitFileNameEmptyOrWhiteSpace);
			throw ex;
		}
		if (ensureXMLExtension)
		{
			int num = fileName.LastIndexOf('.');
			if (num < 0 || num != fileName.Length - 4 || string.Compare(fileName, num + 1, "xml", 0, 3, ignoreCase: true, CultureInfo.CurrentUICulture) != 0)
			{
				fileName += ".xml";
			}
		}
		Uri uri = CreateUriForDataConnection(null, targetFolderUri.AbsoluteUri + (targetFolderUri.AbsoluteUri.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? "" : "/") + FixupFileName(fileName), UriKind.Absolute);
		if (uri.AbsoluteUri.IndexOf('#') >= 0)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUploadFailed, uri.AbsoluteUri, ". ", InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUnknownFailure);
			ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionWebServiceGenericSafeMessage);
			throw ex2;
		}
		return UrlUtils.GetAlternateUri(uri);
	}

	internal static string FixupFileName(string fileName)
	{
		char[] array = null;
		if (fileName != null)
		{
			for (int i = 0; i < fileName.Length; i++)
			{
				switch (fileName[i])
				{
				case '\t':
				case '\n':
				case '\r':
				case '"':
				case '#':
				case '$':
				case '%':
				case '&':
				case '*':
				case '+':
				case ',':
				case '/':
				case ':':
				case ';':
				case '<':
				case '=':
				case '>':
				case '?':
				case '@':
				case '\\':
				case '{':
				case '|':
				case '}':
				case '~':
					if (array == null)
					{
						array = fileName.ToCharArray();
					}
					array[i] = '_';
					break;
				}
			}
		}
		if (array == null)
		{
			return fileName;
		}
		return new string(array);
	}

	private void Upload(Uri targetUri, byte[] buffer, DataAdapterCredentials credentials, bool allowOverwrite)
	{
		CheckUdcDataRequireSsl(targetUri, credentials);
		if (!allowOverwrite && FileExists(targetUri, credentials))
		{
			throw CreateFileExistsException(targetUri);
		}
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(targetUri);
			httpWebRequest.Method = "PUT";
			httpWebRequest.Credentials = GetCredentials(targetUri, credentials);
			httpWebRequest.Headers.Add("Translate", "F");
			httpWebRequest.Timeout = DatabaseHelper.GetAdminOMTimeout();
			UploadHelperSync(httpWebRequest, buffer, credentials);
		}
		catch (WebException exception)
		{
			HandleExecuteException(exception, targetUri.AbsoluteUri, this);
		}
	}

	private static void UploadHelperSync(HttpWebRequest request, byte[] buffer, DataAdapterCredentials credentials)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			using (Stream stream = request.GetRequestStream())
			{
				stream.Write(buffer, 0, buffer.Length);
			}
			using ((HttpWebResponse)request.GetResponse())
			{
			}
			DataAdapter.LogSsoAttempted(credentials);
		}
		finally
		{
			DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
		}
	}

	private static void HandleExecuteException(WebException exception, object state, DataAdapter dataAdapter)
	{
		DataAdapterException ex = new DataAdapterException(dataAdapter, DataAdapterExceptionType.Internal, exception, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUploadFailed, state as string, ". ", (exception.Status == WebExceptionStatus.UnknownError) ? InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUnknownFailure : InfoPathResourceManager.Ids.DataAdapterSharePointSubmitSiteOffline);
		ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionWebServiceGenericSafeMessage);
		DataAdapter.EnsureSubmitCustomMessage(ex, dataAdapter);
		throw ex;
	}

	private void UploadToLocalSite(Uri targetUri, byte[] buffer, bool allowOverwrite, DataAdapterCredentials credentials)
	{
		string errorMessage = string.Empty;
		string safeErrorMessage = string.Empty;
		Exception innerException = null;
		DataAdapterUtil.Impersonate(new DataAdapterInformation(Name, Kind), credentials.UserName, credentials.Password, delegate(bool differentIdentity)
		{
			//IL_01af: Expected O, but got Unknown
			SPWeb web = null;
			SPSite siteToClose = null;
			SPWeb webToClose = null;
			try
			{
				if (differentIdentity)
				{
					try
					{
						DataAdapterUtil.RunWithoutHttpContext(delegate
						{
							//IL_0011: Unknown result type (might be due to invalid IL or missing references)
							//IL_001b: Expected O, but got Unknown
							siteToClose = new SPSite(targetUri.AbsoluteUri);
							webToClose = siteToClose.OpenWeb();
							web = webToClose;
						});
					}
					catch (UnauthorizedAccessException ex2)
					{
						errorMessage = ex2.Message;
						innerException = ex2;
						safeErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSubmitSPListAccessDenied);
					}
					catch (FileNotFoundException ex3)
					{
						errorMessage = ex3.Message;
						innerException = ex3;
					}
				}
				else
				{
					web = SiteAndWebCache.Fetch().EnsureWeb(targetUri.AbsoluteUri);
				}
				if (web != null)
				{
					using (new AllowAccessDeniedException(allowAccessDenied: true))
					{
						SPFile file = web.GetFile(targetUri.ToString());
						try
						{
							if (!allowOverwrite && file.Exists)
							{
								throw CreateFileExistsException(targetUri);
							}
							using (new AllowUnsafeUpdatesOnWeb(web, allowUnsafeUpdates: true))
							{
								try
								{
									file.SaveBinary(buffer);
									return;
								}
								catch (UnauthorizedAccessException ex4)
								{
									errorMessage = ex4.Message;
									innerException = ex4;
									safeErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSubmitSPListAccessDenied);
									return;
								}
								catch (PathTooLongException ex5)
								{
									errorMessage = ex5.Message;
									innerException = ex5;
									return;
								}
							}
						}
						catch (DirectoryNotFoundException ex6)
						{
							errorMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterSharePointSubmitFolderNotExist), new object[1] { FilePathUtils.GetFolderPath(targetUri) });
							safeErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSubmitSPListNotFound);
							innerException = ex6;
							return;
						}
						catch (SPException ex7)
						{
							SPException ex8 = ex7;
							errorMessage = ((Exception)(object)ex8).Message;
							innerException = (Exception)(object)ex8;
							return;
						}
						catch (UnauthorizedAccessException ex9)
						{
							safeErrorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSubmitSPListAccessDenied);
							errorMessage = ex9.Message;
							innerException = ex9;
							return;
						}
					}
				}
			}
			finally
			{
				if (webToClose != null)
				{
					webToClose.Dispose();
				}
				if (siteToClose != null)
				{
					siteToClose.Dispose();
				}
			}
		});
		if (!string.IsNullOrEmpty(errorMessage))
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUploadFailed, targetUri.AbsoluteUri, ". ", InfoPathResourceManager.Ids.DataAdapterSharePointSubmitSiteOffline);
			if (!string.IsNullOrEmpty(safeErrorMessage))
			{
				ex.SafeUserMessage = safeErrorMessage;
			}
			ex.SafeUserMessage = safeErrorMessage;
			throw ex;
		}
	}

	private static byte[] ProperOuterXml(XPathNavigator navigator)
	{
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = false;
		xmlWriterSettings.OmitXmlDeclaration = false;
		using (XmlWriter writer = XmlWriter.Create(memoryStream, xmlWriterSettings))
		{
			GenericUtils.WriteNode(writer, navigator);
		}
		return memoryStream.ToArray();
	}

	private DataAdapterException CreateFileExistsException(Uri fileUri)
	{
		FilePathUtils.SplitFilePath(fileUri.GetLeftPart(UriPartial.Path), out var filePath, out var fileName);
		DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUrlAlreadyExists, fileName, filePath);
		ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSubmitFailureCantOverwrite);
		return ex;
	}

	private bool FileExists(Uri targetUri, DataAdapterCredentials credentials)
	{
		bool result = false;
		HttpWebResponse httpWebResponse = null;
		HttpWebResponse httpWebResponse2 = null;
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(targetUri);
			httpWebRequest.Method = "HEAD";
			httpWebRequest.Credentials = GetCredentials(targetUri, credentials);
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			result = httpWebResponse.StatusCode == HttpStatusCode.OK;
		}
		catch (WebException ex)
		{
			httpWebResponse2 = (HttpWebResponse)ex.Response;
			if (httpWebResponse2 == null || httpWebResponse2.StatusCode != HttpStatusCode.NotFound)
			{
				DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, ex, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUploadFailed, targetUri.AbsoluteUri, ". ", (ex.Status == WebExceptionStatus.UnknownError) ? InfoPathResourceManager.Ids.DataAdapterSharePointSubmitUnknownFailure : InfoPathResourceManager.Ids.DataAdapterSharePointSubmitSiteOffline);
				ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionWebServiceGenericSafeMessage);
				throw ex2;
			}
		}
		finally
		{
			httpWebResponse?.Close();
			httpWebResponse2?.Close();
		}
		return result;
	}

	private static ICredentials GetCredentials(Uri targetUri, DataAdapterCredentials credentials)
	{
		return DataAdapter.CreateCredentialCache(targetUri, credentials);
	}
}
