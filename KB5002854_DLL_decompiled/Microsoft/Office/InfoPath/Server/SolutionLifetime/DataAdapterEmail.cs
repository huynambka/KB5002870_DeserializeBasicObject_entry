using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net.Mime;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterEmail : DataAdapter
{
	internal enum FieldOffsets
	{
		To,
		CC,
		Bcc,
		Subject,
		AttachmentFileName,
		Size
	}

	private enum XslResourceFile
	{
		ExportHtml,
		XmlHtmlToHtml
	}

	private class CachedXslTransform
	{
		private Microsoft.Office.InfoPath.Server.Util.XslTransform _xslTransform;

		internal Microsoft.Office.InfoPath.Server.Util.XslTransform XslTransform => _xslTransform;

		internal CachedXslTransform(Microsoft.Office.InfoPath.Server.Util.XslTransform xsl)
		{
			_xslTransform = xsl;
		}
	}

	private sealed class CabinetCreatorHelper : ICabinetCreateStreamContext
	{
		private Stream _stream;

		private Dictionary<string, CabinetFileInfo> _cabFileInfos;

		private CabinetExtractor _originalCabinet;

		private Stream _originalFileStream;

		private string _publishUrl;

		internal CabinetCreatorHelper(Stream stream, Dictionary<string, CabinetFileInfo> cabFileInfos, CabinetExtractor originalCabinet, Stream originalFileStream, string publishUrl)
		{
			_stream = stream;
			_cabFileInfos = cabFileInfos;
			_originalCabinet = originalCabinet;
			_originalFileStream = originalFileStream;
			_publishUrl = publishUrl;
		}

		public string GetCabinetName(int cabinetNumber)
		{
			return string.Empty;
		}

		public Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
		{
			return _stream;
		}

		public void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
		{
		}

		public Stream OpenFileReadStream(string name, out FileAttributes attributes, out DateTime lastWriteTime)
		{
			CabinetFileInfo cabinetFileInfo = _cabFileInfos[name];
			attributes = cabinetFileInfo.Attributes;
			lastWriteTime = cabinetFileInfo.LastWriteTime;
			if (string.Compare(name, "manifest.xsf", StringComparison.OrdinalIgnoreCase) == 0)
			{
				SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				using (Stream inStream = _originalCabinet.Extract(_originalFileStream, name))
				{
					safeXmlDocument.SafeLoad(inStream);
				}
				XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode("/xsf:xDocumentClass", XPathNamespaceManager.GetBuiltInManifestNamespaceManager());
				if (!string.IsNullOrEmpty(xPathNavigator.GetAttribute("publishUrl", string.Empty)))
				{
					XPathNavigator xPathNavigator2 = xPathNavigator.CreateNavigator();
					xPathNavigator2.MoveToAttribute("publishUrl", string.Empty);
					xPathNavigator2.DeleteSelf();
				}
				xPathNavigator.CreateAttribute(string.Empty, "publishUrl", string.Empty, _publishUrl);
				MemoryStream memoryStream = new MemoryStream();
				using (XmlWriter xmlWriter = XmlWriter.Create(new StreamWriter(memoryStream)))
				{
					safeXmlDocument.WriteTo(xmlWriter);
					xmlWriter.Flush();
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				return memoryStream;
			}
			return _originalCabinet.Extract(_originalFileStream, name);
		}

		public void CloseFileReadStream(string path, Stream stream)
		{
			stream.Close();
		}
	}

	private const string _contentTypeField = "Content-Type";

	private const string _multiplePartValue = "multipart/related; boundary=\"{0}\"";

	private const string _charset = "iso-8859-1";

	private const string _toField = "To";

	private const string _fromField = "From";

	private const string _subjectField = "Subject";

	private const string _ccField = "Cc";

	private const string _bccField = "Bcc";

	private const string _replyToField = "Reply-To";

	private const string _originatingIPAddressField = "X-Originating-IP";

	private const int _softLineMaxLength = 500;

	private const int _hardLineMaxLength = 2000;

	private const double _WssLineBreakBufferFactor = 1.05;

	private const int _quotePrintableMaxLength = 75;

	private const double _quotePrintableBufferFactor = 1.3;

	private const string _contentClassField = "content-class";

	private const string _contentClassPrefix = "InfoPathForm.";

	private const string _xmlAttachmentContentType = "application/x-microsoft-InfoPathForm";

	private const string _xsnAttachmentContentType = "application/x-microsoft-InfoPathFormTemplate";

	private const string _xsnAttachmentNonInfoMailContentType = "text/xml";

	private const string _resourceStreamName = "Microsoft.Office.InfoPath.Server.resources";

	private const string _exportHtmlXsl = "ExportHtml.xsl";

	private const string _exportHtmlCacheId = "Microsoft.Office.InfoPath.Server.SolutionLifetime.ExportHtml";

	private const string _exportHtmlNamespace = "urn:office.microsoft.com:export:html";

	private const string _xmlHtmlCacheId = "Microsoft.Office.InfoPath.Server.SolutionLifetime.XmlHtml";

	private const string _xmlHtmlXsl = "XmlHtmlToHtml.xsl";

	private const int _subjectMaxLength = 255;

	private const int _messageClassMaxLength = 128;

	private const int _mailBodyOverheadLength = 400;

	private const string _mailBodyPreamble = "\r\nThis is a multi-part message in MIME format.\r\n\r\n";

	private const string _mailBodyNewLine = "\r\n";

	private const string _mailBodyDashes = "--";

	private const string _viewHtmlContentTypeCharsetPrefix = "Content-Type: text/html;\r\n        charset=\"";

	private const string _viewHtmlCharsetSuffixTransferEncoding = "\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n";

	private const string _xmlAttachmentTemplate = "--{0}\r\nContent-Type: {3};\r\n        name = \"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-Disposition: attachment;\r\n        filename=\"{1}\"\r\n\r\n{2}\r\n";

	private const string _xsnAttachmentTemplate = "--{0}\r\nContent-Type: {3};\r\n        name = \"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-Disposition: attachment;\r\n        filename=\"{1}\"\r\n\r\n{2}\r\n";

	private const string _imageContentType = "image/gif";

	private const TransferEncoding _imageContentTransferEncoding = TransferEncoding.Base64;

	private const string _imageFragmentTemplate = "--{0}\r\nContent-Type: image/gif;\r\n        name=\"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-ID: <{2}>\r\n\r\n{3}\r\n\r\n";

	private static string[] _xsfFieldXPaths = new string[5] { "xsf:to", "xsf:cc", "xsf:bcc", "xsf:subject", "xsf:attachmentFileName" };

	private string _name;

	private TypedValue[] _fields = new TypedValue[5];

	private string _intro;

	private bool _submitAllowed;

	private bool _disableEmailForms;

	private byte[] _fixedUpXsn;

	private static object _fixedUpXsnLock = new object();

	private static object _cachedXslLock = new object();

	private EmailAttachmentType _emailAttachmentType;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal TypedValue To => _fields[0];

	internal TypedValue CC => _fields[1];

	internal TypedValue Bcc => _fields[2];

	internal TypedValue Subject => _fields[3];

	internal string Intro => _intro;

	internal TypedValue AttachmentFileName => _fields[4];

	internal EmailAttachmentType EmailAttachmentType => _emailAttachmentType;

	internal DataAdapterEmail()
	{
	}

	internal DataAdapterEmail(Solution solution, EnhancedBinaryReader reader)
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		writer.Write(_name);
		writer.WriteObjectArray(_fields);
		writer.Write(_intro);
		writer.Write(_submitAllowed);
		writer.Write(_disableEmailForms);
		writer.Write((int)_emailAttachmentType);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		_name = reader.ReadString();
		_fields = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out TypedValue item)
		{
			item = new TypedValue();
			item.Deserialize(reader, _solution);
		});
		_intro = reader.ReadString();
		_submitAllowed = reader.ReadBoolean();
		_disableEmailForms = reader.ReadBoolean();
		_emailAttachmentType = (EmailAttachmentType)reader.ReadInt32();
	}

	internal sealed override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		for (int i = 0; i < _fields.Length; i++)
		{
			XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode(_xsfFieldXPaths[i], solutionNamespaceManager);
			_fields[i] = new TypedValue();
			if (xPathNavigator != null)
			{
				_fields[i].SetValueFromNode(solution, xPathNavigator);
				continue;
			}
			_fields[i].ValueType = string.Empty;
			_fields[i].Value = string.Empty;
		}
		XPathNavigator xPathNavigator2 = dataAdapterNode.SelectSingleNode("xsf:intro", solutionNamespaceManager);
		_intro = ((xPathNavigator2 != null) ? xPathNavigator2.GetAttribute("value", string.Empty) : string.Empty);
		_submitAllowed = dataAdapterNode.GetAttribute("submitAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_emailAttachmentType = (EmailAttachmentType)1;
		if (serverConfigNode == null)
		{
			return;
		}
		_disableEmailForms = serverConfigNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:sendByMail[@disableEmailForms='yes']", solutionNamespaceManager) != null;
		XPathNavigator xPathNavigator3 = serverConfigNode.CreateNavigator().SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "*[local-name(.) = 'emailAdapterExtension'][@ref={0}]", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(_name) }), solutionNamespaceManager);
		if (xPathNavigator3 != null)
		{
			switch (xPathNavigator3.GetAttribute("emailAttachmentType", string.Empty))
			{
			case "none":
				_emailAttachmentType = (EmailAttachmentType)0;
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILHTML_DESIGNSET);
				break;
			case "xml":
				_emailAttachmentType = (EmailAttachmentType)1;
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILXML_DESIGNSET);
				break;
			case "xmlXsn":
				_emailAttachmentType = (EmailAttachmentType)2;
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILXMLXSN_DESIGNSET);
				break;
			}
		}
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		try
		{
			return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterEmail(this, document);
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	private string GetViewHtml(XmlDocument input, string viewName, XsltContext xsltContext, Solution solution, bool cleanUpFormatting, string intro, string introSubmittedBy, ImageAttachmentHelper imageAttachmentHelper)
	{
		View view = solution.Views[viewName];
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			if (view == null)
			{
				throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterEmailSubmitIncorrectViewName, ULSEvent.eventIpfsDataAdapterSubmitFailure);
			}
			XsltArgumentList xsltArgumentList = ExtensionObjects.CreateXslArgumentList(input, xsltContext);
			xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/office/infopath/2003/xslt/formatting", new ExtensionFormattingObjectForXsltCommand());
			Microsoft.Office.InfoPath.Server.Util.XslTransform compiledXsltCommand;
			try
			{
				compiledXsltCommand = view.CompiledXsltCommand;
			}
			catch (XsltException ex)
			{
				ULS.ShipAssertTag(1831942200u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "Email data adapter XSL apply failed");
				DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, ex, InfoPathResourceManager.Ids.DataAdapterEmailSubmitXslError, ex.Message);
				ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterEmailSubmitXslErrorSafeError);
				ex2.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterSubmitFailure);
				throw ex2;
			}
			compiledXsltCommand.Transform(input, xsltArgumentList, stringWriter);
			SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			Microsoft.Office.InfoPath.Server.Util.XslTransform xslTransform = GetXslTransform((!cleanUpFormatting) ? XslResourceFile.XmlHtmlToHtml : XslResourceFile.ExportHtml);
			string text = stringWriter.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("&nbsp;", "&#160;");
			}
			safeXmlDocument.SafeLoadXml(text);
			stringWriter.Dispose();
			stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			xsltArgumentList.AddExtensionObject("urn:office.microsoft.com:export:html", new ExtensionExportHtmlObject(intro, introSubmittedBy, imageAttachmentHelper, input));
			xslTransform.Transform(safeXmlDocument, xsltArgumentList, stringWriter);
			if (!cleanUpFormatting)
			{
				stringWriter.GetStringBuilder().Replace("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-16\">", "");
			}
			return StripUnsafeHtml(stringWriter.ToString());
		}
		finally
		{
			stringWriter?.Dispose();
		}
	}

	private static string GenerateBoundaryDelimiter()
	{
		return Guid.NewGuid().ToString();
	}

	private static string BreakUpLinesLongerThan2048AndFixNbsp(string input)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder((int)((double)input.Length * 1.05));
		char c = '\0';
		foreach (char c2 in input)
		{
			if ((byte)c2 == 160)
			{
				stringBuilder.Append("&nbsp;");
				num += 6;
			}
			else
			{
				stringBuilder.Append(c2);
				num++;
			}
			if ((c2 == '\n' && c == '\r') || (c2 == '\r' && c == '\n'))
			{
				num = 0;
			}
			else if (num > 2000 || (num > 500 && c2 == ' '))
			{
				stringBuilder.Append("\r\n");
				num = 0;
			}
			c = c2;
		}
		return stringBuilder.ToString();
	}

	private static string EncodeQuotedPrintable(string input)
	{
		StringBuilder stringBuilder = new StringBuilder((int)((double)input.Length * 1.3));
		int num = 0;
		foreach (char c in input)
		{
			if (c > '~' || c < ' ' || c == '=' || c == '?' || c == '_')
			{
				if (c > 'ÿ')
				{
					string text = EncodeQuotedPrintable("&#" + Convert.ToString(c, 10) + ";");
					if (num + text.Length > 75)
					{
						stringBuilder.Append("=\r\n");
						num = 0;
					}
					stringBuilder.Append(text);
					num += text.Length;
				}
				else
				{
					if (num + 3 > 75)
					{
						stringBuilder.Append("=\r\n");
						num = 0;
					}
					stringBuilder.Append('=');
					stringBuilder.Append(Uri.HexEscape(c).Substring(1));
					num += 3;
				}
			}
			else
			{
				if (num + 1 > 75)
				{
					stringBuilder.Append("=\r\n");
					num = 0;
				}
				stringBuilder.Append(c);
				num++;
			}
		}
		return stringBuilder.ToString();
	}

	private static void AddHeaderField(StringDictionary headers, string headerName, string headerValue)
	{
		headers.Add(headerName, headerValue);
	}

	private static AttachedEmailResourceDefinition CreateXMLAttachment(string attachmentFileName, string xml, string contentType, Solution solution)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		Stream xMLAttachmentStream = GetXMLAttachmentStream(xml, solution);
		ContentType contentType2 = new ContentType(contentType);
		contentType2.Name = attachmentFileName;
		return new AttachedEmailResourceDefinition(xMLAttachmentStream, contentType2, TransferEncoding.Base64);
	}

	private static string CreateXMLAttachment(string boundaryDelimiter, string attachmentFileName, string xml, string contentType, Solution solution)
	{
		string[] array = new string[4] { boundaryDelimiter, attachmentFileName, null, null };
		using (Stream stream = GetXMLAttachmentStream(xml, solution))
		{
			array[2] = ImageAttachmentHelper.EncodeStreamToBase64(stream);
		}
		array[3] = contentType;
		return string.Format(CultureInfo.InvariantCulture, "--{0}\r\nContent-Type: {3};\r\n        name = \"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-Disposition: attachment;\r\n        filename=\"{1}\"\r\n\r\n{2}\r\n", array);
	}

	private static Stream GetXMLAttachmentStream(string xml, Solution solution)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.PreserveWhitespace = true;
		safeXmlDocument.SafeLoadXml(xml);
		MemoryStream memoryStream = new MemoryStream();
		safeXmlDocument.PreserveWhitespace = true;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942201u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering Xml document save. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			safeXmlDocument.Save(memoryStream);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831942241u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: :Leaving Xml document save. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
			}
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	private AttachedEmailResourceDefinition CreateXSNAttachment(string xsnFullPath, string contentType)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		string fileNameFromUriNoEncoding = FilePathUtils.GetFileNameFromUriNoEncoding(xsnFullPath);
		Stream attachmentStream = null;
		GetXSNAttachmentStream(delegate(Stream fileStream)
		{
			attachmentStream = CreateNewFixUpCabinetStream(fileStream, xsnFullPath);
		});
		AttachedEmailResourceDefinition result = null;
		if (attachmentStream != null)
		{
			ContentType contentType2 = new ContentType(contentType);
			contentType2.Name = fileNameFromUriNoEncoding;
			result = new AttachedEmailResourceDefinition(attachmentStream, contentType2, TransferEncoding.Base64);
		}
		return result;
	}

	private string CreateXSNAttachment(string xsnFullPath, string boundaryDelimiter, string contentType)
	{
		string[] xsnAttachmentParams = new string[4];
		string fileNameFromUriNoEncoding = FilePathUtils.GetFileNameFromUriNoEncoding(xsnFullPath);
		xsnAttachmentParams[0] = boundaryDelimiter;
		xsnAttachmentParams[1] = fileNameFromUriNoEncoding;
		xsnAttachmentParams[2] = string.Empty;
		GetXSNAttachmentStream(delegate(Stream fileStream)
		{
			using Stream stream = CreateNewFixUpCabinetStream(fileStream, xsnFullPath);
			xsnAttachmentParams[2] = ImageAttachmentHelper.EncodeStreamToBase64(stream);
		});
		xsnAttachmentParams[3] = contentType;
		return string.Format(CultureInfo.InvariantCulture, "--{0}\r\nContent-Type: {3};\r\n        name = \"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-Disposition: attachment;\r\n        filename=\"{1}\"\r\n\r\n{2}\r\n", xsnAttachmentParams);
	}

	private void GetXSNAttachmentStream(Action<Stream> streamHandler)
	{
		switch (base.Solution.Information.SolutionId.Model)
		{
		case SolutionDeploymentModel.Admin:
		{
			FormsService local = FormsService.GetLocal();
			FormTemplate formTemplate = local.FormTemplates.Item(base.Solution.Information.SolutionId.Id);
			FormTemplate.TemplateInformation templateInformation = formTemplate.SolutionVersions[base.Solution.Information.SolutionId.Version];
			string manifestPath = templateInformation.PhysicalFilePath;
			SecurityContext.RunAsProcess(delegate
			{
				using Stream obj2 = new FileStream(manifestPath, FileMode.Open, FileAccess.Read);
				streamHandler(obj2);
			});
			break;
		}
		case SolutionDeploymentModel.IW:
		{
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			SPWeb val2 = val.OpenWeb(base.Solution.Information.SolutionId.ServerRelativeUrlForIwSolution, false);
			try
			{
				SPFile xsnFile = NonAdminSolution.GetXsnFile(val2, base.Solution.Information.SolutionId, allowAccessDeniedException: true);
				string url = xsnFile.Url;
				ULS.SendTraceTag(1831942242u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "EmailAdapter got file for sending as XSN:{0}", url);
				using Stream obj = xsnFile.OpenBinaryStream();
				streamHandler(obj);
				break;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		}
	}

	private string GetSolutionName()
	{
		return _solution.Information.Name.ToString();
	}

	private string GetSolutionCaption()
	{
		return _solution.Information.Caption;
	}

	private static string EncodeFormCaption(string caption, int maxEncodedLength)
	{
		int num = caption.Length;
		int num2 = caption.Length;
		int num3 = 0;
		char[] chars = caption.ToCharArray();
		while (true)
		{
			int byteCount = Encoding.UTF7.GetByteCount(chars, 0, num);
			if (byteCount < maxEncodedLength)
			{
				if (num == num3)
				{
					break;
				}
				num3 = num;
				num = (num2 + num3) / 2;
			}
			else
			{
				if (byteCount <= maxEncodedLength)
				{
					break;
				}
				num2 = num;
				num = (num2 + num3) / 2;
			}
		}
		byte[] bytes = Encoding.UTF7.GetBytes(caption.Substring(0, num));
		StringBuilder stringBuilder = new StringBuilder(maxEncodedLength);
		byte[] array = bytes;
		foreach (byte value in array)
		{
			stringBuilder.Append((char)value);
		}
		return stringBuilder.ToString();
	}

	private static bool IsWSSEmailSet(out string from, out string replyTo)
	{
		from = string.Empty;
		replyTo = string.Empty;
		SPWebApplication webApplication;
		if (HttpContext.Current != null)
		{
			webApplication = SPControl.GetContextSite(HttpContext.Current).WebApplication;
		}
		else
		{
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			webApplication = val.WebApplication;
		}
		from = webApplication.OutboundMailSenderAddress;
		replyTo = webApplication.OutboundMailReplyToAddress;
		if (string.IsNullOrEmpty(from))
		{
			return !string.IsNullOrEmpty(replyTo);
		}
		return true;
	}

	internal static string EncodeID(string bstrID, bool makeUpperCase)
	{
		Encoding unicode = Encoding.Unicode;
		byte[] buffer;
		using (SHA512Managed sHA512Managed = new SHA512Managed())
		{
			string s = ((!makeUpperCase) ? bstrID : bstrID.ToUpperInvariant());
			buffer = sHA512Managed.ComputeHash(unicode.GetBytes(s));
		}
		using MemoryStream input = new MemoryStream(buffer, 0, 8);
		using BinaryReader binaryReader = new BinaryReader(input, unicode);
		int num = binaryReader.ReadInt32();
		int num2 = binaryReader.ReadInt32();
		return Convert.ToString(num, 16) + Convert.ToString(num2, 16);
	}

	private static string FixSolutionUrlForHashGeneration(string solutionUrl)
	{
		if (solutionUrl.StartsWith("file:///", StringComparison.OrdinalIgnoreCase))
		{
			solutionUrl = solutionUrl.Substring(0, 8) + solutionUrl.Substring(8).Replace('/', '\\');
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = solutionUrl;
		foreach (char c in text)
		{
			if (c == ' ')
			{
				stringBuilder.Append(Uri.HexEscape(c));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static Microsoft.Office.InfoPath.Server.Util.XslTransform GetXslTransform(XslResourceFile resource)
	{
		CachedXslTransform cachedXslTransform = null;
		Microsoft.Office.InfoPath.Server.Util.XslTransform xslTransform = null;
		string xslResource = null;
		string cacheEntryId = null;
		switch (resource)
		{
		case XslResourceFile.ExportHtml:
			xslResource = "ExportHtml.xsl";
			cacheEntryId = "Microsoft.Office.InfoPath.Server.SolutionLifetime.ExportHtml";
			break;
		case XslResourceFile.XmlHtmlToHtml:
			xslResource = "XmlHtmlToHtml.xsl";
			cacheEntryId = "Microsoft.Office.InfoPath.Server.SolutionLifetime.XmlHtml";
			break;
		}
		if (CacheManager.GetItem(cacheEntryId) is CachedXslTransform cachedXslTransform2)
		{
			xslTransform = cachedXslTransform2.XslTransform;
		}
		if (xslTransform == null)
		{
			xslTransform = LoadExportHtmlXsl(xslResource);
			ULS.SendTraceTag(1831942246u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[DataAdapterEmail] Taking lock for GetXslTransform()");
			lock (_cachedXslLock)
			{
				CacheManager.Add(cacheEntryId, new CachedXslTransform(xslTransform));
			}
			ULS.SendTraceTag(1831942247u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "[DataAdapterEmail] Releasing lock for GetXslTransform()");
		}
		return xslTransform;
	}

	private static Microsoft.Office.InfoPath.Server.Util.XslTransform LoadExportHtmlXsl(string xslResource)
	{
		Microsoft.Office.InfoPath.Server.Util.XslTransform xslTransform = null;
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Microsoft.Office.InfoPath.Server.resources"))
		{
			if (stream != null)
			{
				using ResourceReader resourceReader = new ResourceReader(stream);
				IDictionaryEnumerator enumerator = resourceReader.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (!(enumerator.Key.ToString() == xslResource))
					{
						continue;
					}
					XmlReaderSettings settings = SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput);
					using (MemoryStream input = new MemoryStream(enumerator.Value as byte[]))
					{
						using XmlReader reader = XmlReader.Create(input, settings);
						xslTransform = new Microsoft.Office.InfoPath.Server.Util.XslTransform();
						xslTransform.Load(reader);
					}
					break;
				}
			}
		}
		return xslTransform;
	}

	private void GenerateContentAndMessageIds(string xsnUrl, out string contentClass)
	{
		contentClass = string.Empty;
		string solutionName = GetSolutionName();
		string solutionUrl = xsnUrl;
		string solutionCaption = GetSolutionCaption();
		solutionCaption = EncodeFormCaption(solutionCaption, 128 - "InfoPathForm.".Length);
		solutionCaption = solutionCaption.TrimEnd('.');
		if (!string.IsNullOrEmpty(solutionCaption))
		{
			solutionUrl = FixSolutionUrlForHashGeneration(solutionUrl);
			string text = EncodeID(solutionUrl, makeUpperCase: true) + "$" + EncodeID(solutionName, makeUpperCase: true);
			contentClass = "InfoPathForm." + text + "." + solutionCaption;
		}
	}

	private static void BeginTagIndices(string html, string tagName, ref int indexStart, out int indexEnd)
	{
		indexEnd = -1;
		CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		indexStart = compareInfo.IndexOf(html, "<" + tagName, indexStart, CompareOptions.IgnoreCase);
		if (indexStart != -1)
		{
			indexEnd = compareInfo.IndexOf(html, ">", indexStart, CompareOptions.IgnoreCase);
		}
	}

	private static string StripUnsafeHtml(string unsafeHtml)
	{
		string safeHtmlStandardSecurity = SafeHtml.GetSafeHtmlStandardSecurity(unsafeHtml);
		StringBuilder stringBuilder = new StringBuilder(safeHtmlStandardSecurity);
		int indexStart = 0;
		while (true)
		{
			BeginTagIndices(stringBuilder.ToString(), "meta", ref indexStart, out var indexEnd);
			if (indexStart == -1)
			{
				break;
			}
			stringBuilder = stringBuilder.Remove(indexStart, indexEnd - indexStart + 1);
		}
		int indexStart2 = 0;
		while (true)
		{
			BeginTagIndices(stringBuilder.ToString(), "body", ref indexStart2, out var indexEnd2);
			if (indexStart2 == -1)
			{
				break;
			}
			stringBuilder = stringBuilder.Replace("background=\"cid_", "background=\"cid:", indexStart2, indexEnd2 - indexStart2);
			indexStart2 += 5;
		}
		int indexStart3 = 0;
		while (true)
		{
			BeginTagIndices(stringBuilder.ToString(), "img", ref indexStart3, out var indexEnd3);
			if (indexStart3 == -1)
			{
				break;
			}
			stringBuilder = stringBuilder.Replace("src=\"cid_", "src=\"cid:", indexStart3, indexEnd3 - indexStart3);
			indexStart3 += 4;
		}
		return stringBuilder.ToString();
	}

	internal void Execute(XPathNavigator input, string to, string cc, string bcc, string subject, string intro, string attachmentFileName, string viewName, bool sendAsInfoMail, EmailAttachmentType emailAttachmentType, XsltContext xsltContext, string xsnUrl)
	{
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Invalid comparison between Unknown and I4
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Invalid comparison between Unknown and I4
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Invalid comparison between Unknown and I4
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Invalid comparison between Unknown and I4
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Invalid comparison between Unknown and I4
		Canary.CheckCanaryPassedValidation();
		try
		{
			if (!_submitAllowed)
			{
				DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSubmitNotAllowed);
				throw ex;
			}
			List<AttachedEmailResourceDefinition> list = new List<AttachedEmailResourceDefinition>();
			List<EmbeddedEmailResourceDefinition> list2 = null;
			SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
			bool flag = SPMailMessageHelper.IsManagedSmtpClientRequired(((SPPersistedObject)val.Site.ContentDatabase).Farm);
			string from;
			string replyTo;
			if (flag)
			{
				from = null;
				replyTo = null;
			}
			else
			{
				if (!IsWSSEmailSet(out from, out replyTo))
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterEmailSubmitMailServerNotSetup, ULSEvent.eventIpfsDataAdapterSubmitFailure);
				}
				if (string.IsNullOrEmpty(from))
				{
					from = replyTo;
				}
			}
			string text = ((val.CurrentUser != null) ? val.CurrentUser.Email : string.Empty);
			string introSubmittedBy;
			if (!string.IsNullOrEmpty(text))
			{
				introSubmittedBy = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterEmailSubmitSubjectTemplate), new object[2]
				{
					text,
					string.Empty
				});
			}
			else
			{
				string text2 = string.Empty;
				if (HttpContext.Current != null)
				{
					IIdentity identity = HttpContext.Current.User.Identity;
					if (identity.IsAuthenticated)
					{
						text2 = identity.Name;
						string[] array = text2.Split('\\');
						if (array.Length > 1)
						{
							text2 = array[array.Length - 1];
						}
					}
				}
				introSubmittedBy = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterEmailSubmitSubjectTemplate), new object[2]
				{
					string.IsNullOrEmpty(text2) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterEmailSubmitAnonymousUser) : text2,
					string.Empty
				});
			}
			string[] array2 = new string[5];
			string[] array3 = new string[3];
			string text3 = (array2[0] = GenerateBoundaryDelimiter());
			if (sendAsInfoMail)
			{
				string text4 = string.Empty;
				ImageAttachmentHelper imageAttachmentHelper = null;
				if (input is IGetXmlDocument getXmlDocument)
				{
					XmlDocument owningDocument = getXmlDocument.OwningDocument;
					imageAttachmentHelper = new ImageAttachmentHelper(_solution, "--{0}\r\nContent-Type: image/gif;\r\n        name=\"{1}\"\r\nContent-Transfer-Encoding: base64\r\nContent-ID: <{2}>\r\n\r\n{3}\r\n\r\n", text3, "Microsoft.Office.InfoPath.Server.resources", handleLinkedImages: false, flag, "image/gif", TransferEncoding.Base64);
					text4 = GetViewHtml(owningDocument, viewName, xsltContext, _solution, cleanUpFormatting: true, intro, introSubmittedBy, imageAttachmentHelper);
					if (!flag)
					{
						text4 = EncodeQuotedPrintable(text4);
					}
				}
				array3[0] = text3;
				array3[1] = text4;
				array3[2] = "iso-8859-1";
				if (flag)
				{
					if (imageAttachmentHelper != null)
					{
						list2 = imageAttachmentHelper.ImageAttachmentDefinitions;
					}
				}
				else if (imageAttachmentHelper != null)
				{
					array2[4] = imageAttachmentHelper.ImageAttachments;
				}
			}
			else
			{
				array3[0] = text3;
				array3[1] = ExtensionExportHtmlObject.GetPreBody(intro, introSubmittedBy);
				array3[2] = "iso-8859-1";
			}
			if (!sendAsInfoMail || (int)emailAttachmentType == 1 || (int)emailAttachmentType == 2)
			{
				if (flag)
				{
					list.Add(CreateXMLAttachment(attachmentFileName, input.OuterXml, (sendAsInfoMail && !_disableEmailForms) ? "application/x-microsoft-InfoPathForm" : "text/xml", _solution));
				}
				else
				{
					array2[2] = CreateXMLAttachment(text3, attachmentFileName, input.OuterXml, (sendAsInfoMail && !_disableEmailForms) ? "application/x-microsoft-InfoPathForm" : "text/xml", _solution);
				}
			}
			if (sendAsInfoMail && (int)emailAttachmentType == 2)
			{
				if (flag)
				{
					AttachedEmailResourceDefinition val2 = CreateXSNAttachment(xsnUrl, (!_disableEmailForms) ? "application/x-microsoft-InfoPathFormTemplate" : "text/xml");
					if (val2 != null)
					{
						list.Add(val2);
					}
				}
				else
				{
					array2[3] = CreateXSNAttachment(xsnUrl, text3, (!_disableEmailForms) ? "application/x-microsoft-InfoPathFormTemplate" : "text/xml");
				}
			}
			string text5 = ((!flag) ? BuildMailBody(array3, array2) : array3[1]);
			StringDictionary stringDictionary = new StringDictionary();
			string text6 = ((subject.Length > 255) ? subject.Substring(0, 255) : subject);
			if (!flag)
			{
				AddHeaderField(stringDictionary, "To", to);
				AddHeaderField(stringDictionary, "From", from);
				AddHeaderField(stringDictionary, "Content-Type", string.Format(CultureInfo.InvariantCulture, "multipart/related; boundary=\"{0}\"", new object[1] { text3 }));
				AddHeaderField(stringDictionary, "Subject", text6);
				AddHeaderField(stringDictionary, "Cc", cc);
				AddHeaderField(stringDictionary, "Bcc", bcc);
			}
			string text7 = null;
			if (!string.IsNullOrEmpty(text))
			{
				text7 = text;
			}
			else if (!string.IsNullOrEmpty(replyTo))
			{
				text7 = replyTo;
			}
			if (!flag && !string.IsNullOrEmpty(text7))
			{
				AddHeaderField(stringDictionary, "Reply-To", text7);
			}
			if (sendAsInfoMail && !_disableEmailForms && ((int)emailAttachmentType == 2 || (int)emailAttachmentType == 1))
			{
				GenerateContentAndMessageIds(xsnUrl, out var contentClass);
				if (!string.IsNullOrEmpty(contentClass))
				{
					AddHeaderField(stringDictionary, "content-class", contentClass);
				}
			}
			if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				AddHeaderField(stringDictionary, "X-Originating-IP", "[" + HttpContext.Current.Request.UserHostAddress + "]");
			}
			if (flag)
			{
				string[] array4 = null;
				if (to != null)
				{
					array4 = to.Split(';');
				}
				string[] array5 = null;
				if (cc != null)
				{
					array5 = cc.Split(';');
				}
				string[] array6 = null;
				if (bcc != null)
				{
					array6 = bcc.Split(';');
				}
				if (!SPUtility.SendEmail(val, text7, array4, array5, array6, text6, stringDictionary, text5, (IEnumerable<AttachedEmailResourceDefinition>)list, (IEnumerable<EmbeddedEmailResourceDefinition>)list2))
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterEmailSubmitSendEmailError, ULSEvent.eventIpfsDataAdapterSubmitFailure);
				}
			}
			else
			{
				text5 = BreakUpLinesLongerThan2048AndFixNbsp(text5);
				if (!SPUtility.SendEmail(val, stringDictionary, text5))
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterEmailSubmitSendEmailError, ULSEvent.eventIpfsDataAdapterSubmitFailure);
				}
			}
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	private static string BuildMailBody(string[] viewHtmlParams, string[] bodyParams)
	{
		int num = 400;
		if (viewHtmlParams != null && !string.IsNullOrEmpty(viewHtmlParams[1]))
		{
			num += viewHtmlParams[1].Length;
		}
		for (int i = 0; i < 5; i++)
		{
			if (!string.IsNullOrEmpty(bodyParams[i]))
			{
				num += bodyParams[i].Length;
			}
		}
		StringBuilder stringBuilder = new StringBuilder("\r\nThis is a multi-part message in MIME format.\r\n\r\n", num);
		if (viewHtmlParams != null)
		{
			stringBuilder.Append("--");
			stringBuilder.Append(viewHtmlParams[0]);
			stringBuilder.Append("\r\n");
			stringBuilder.Append("Content-Type: text/html;\r\n        charset=\"");
			stringBuilder.Append(viewHtmlParams[2]);
			stringBuilder.Append("\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n");
			stringBuilder.Append(viewHtmlParams[1]);
			stringBuilder.Append("\r\n");
		}
		stringBuilder.Append("\r\n");
		stringBuilder.Append(bodyParams[2]);
		stringBuilder.Append("\r\n");
		stringBuilder.Append(bodyParams[3]);
		stringBuilder.Append("\r\n");
		stringBuilder.Append(bodyParams[4]);
		stringBuilder.Append("\r\n");
		stringBuilder.Append("--");
		stringBuilder.Append(bodyParams[0]);
		stringBuilder.Append("--");
		stringBuilder.Append("\r\n");
		return stringBuilder.ToString();
	}

	private Stream CreateNewFixUpCabinetStream(Stream originalFileStream, string publishUrl)
	{
		if (_fixedUpXsn == null)
		{
			lock (_fixedUpXsnLock)
			{
				if (_fixedUpXsn == null)
				{
					using CabinetExtractor cabinetExtractor = new CabinetExtractor();
					IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(originalFileStream);
					Dictionary<string, CabinetFileInfo> dictionary = new Dictionary<string, CabinetFileInfo>(fileInfo.Count, StringComparer.OrdinalIgnoreCase);
					List<string> list = new List<string>(fileInfo.Count);
					foreach (CabinetFileInfo item in fileInfo)
					{
						dictionary.Add(item.Name, item);
						list.Add(item.Name);
					}
					using MemoryStream memoryStream = new MemoryStream();
					using CabinetCreator cabinetCreator = new CabinetCreator();
					cabinetCreator.UseTempFiles = false;
					cabinetCreator.Create(new CabinetCreatorHelper(memoryStream, dictionary, cabinetExtractor, originalFileStream, publishUrl), list.ToArray());
					_fixedUpXsn = memoryStream.ToArray();
				}
			}
		}
		return new MemoryStream(_fixedUpXsn);
	}
}
