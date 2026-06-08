using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using Microsoft.Ceres.ContentEngine.Parsing.Component;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;

namespace Microsoft.Office.Server.Search.Administration;

internal class DocumentParserAdmin
{
	private SearchServiceApplication searchApp;

	private SystemClient systemClient;

	private IParsingManagementAgent managementClient;

	public DocumentParserAdmin(SearchServiceApplication searchApp)
	{
		this.searchApp = searchApp;
	}

	private void Connect()
	{
		systemClient = searchApp.GetSystemClient();
		managementClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IParsingManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "Parsing/Admin");
	}

	private void Disconnect()
	{
		((AbstractSystemClient)systemClient).Disconnect();
	}

	private DocumentParserFileFormat GetFileFormatInternal(string formatId)
	{
		if (string.IsNullOrEmpty(formatId))
		{
			throw new ArgumentException("formatId");
		}
		FileFormatInfo format;
		try
		{
			format = managementClient.GetFormat(formatId);
		}
		catch (FaultException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.GetDocumentParserFileFormatExceptionMessage), new object[1] { formatId }));
		}
		if (format == null || string.IsNullOrEmpty(format.FormatHandler))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.GetDocumentParserFileFormatExceptionMessage), new object[1] { formatId }));
		}
		return ToDocumentParserFileFormat(format);
	}

	private static DocumentParserFileFormat ToDocumentParserFileFormat(FileFormatInfo format)
	{
		bool useIFilter = format.FormatHandler.StartsWith("Microsoft.Ceres.DocParsing.FormatHandlers.Filter", StringComparison.InvariantCultureIgnoreCase);
		DocumentParserFileFormat documentParserFileFormat = new DocumentParserFileFormat();
		documentParserFileFormat.Identity = format.Id;
		documentParserFileFormat.Name = format.Name;
		documentParserFileFormat.MimeType = format.Mime;
		documentParserFileFormat.Extension = format.Extension;
		documentParserFileFormat.BuiltIn = !format.IsBindUserDefined;
		documentParserFileFormat.Enabled = format.Enabled;
		documentParserFileFormat.UseIFilter = useIFilter;
		return documentParserFileFormat;
	}

	public DocumentParserFileFormat GetFileFormat(string formatId)
	{
		Connect();
		try
		{
			return GetFileFormatInternal(formatId);
		}
		finally
		{
			Disconnect();
		}
	}

	public IEnumerable<DocumentParserFileFormat> GetSupportedFormats()
	{
		List<DocumentParserFileFormat> list = new List<DocumentParserFileFormat>();
		Connect();
		try
		{
			List<FileFormatInfo> source = new List<FileFormatInfo>(managementClient.ListSupportedFormats());
			list.AddRange(source.Select(ToDocumentParserFileFormat));
			list.Sort(CompareFormatsById);
			return list;
		}
		finally
		{
			Disconnect();
		}
	}

	private static int CompareFormatsById(DocumentParserFileFormat a, DocumentParserFileFormat b)
	{
		return string.Compare(a.Identity, b.Identity, StringComparison.InvariantCulture);
	}

	public DocumentParserFileFormat AddFileFormat(string formatId, string formatName, string mimeType)
	{
		Connect();
		if (string.IsNullOrEmpty(formatId))
		{
			throw new ArgumentException("formatId");
		}
		formatId = formatId.ToLowerInvariant();
		string extension = string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { formatId });
		try
		{
			managementClient.AddFilterBasedFormat(formatId, formatName, mimeType, extension);
			return GetFileFormatInternal(formatId);
		}
		catch (FaultException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.AddDocumentParserFileFormatExceptionMessage), new object[1] { formatId }));
		}
		finally
		{
			Disconnect();
		}
	}

	public void RemoveFileFormat(DocumentParserFileFormat fileFormat)
	{
		if (fileFormat.BuiltIn)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.RemoveDocumentParserFileFormatExceptionMessage));
		}
		Connect();
		try
		{
			managementClient.RemoveFormat(fileFormat.Identity);
		}
		finally
		{
			Disconnect();
		}
	}

	public void EnableParsing(string formatId, bool enable)
	{
		Connect();
		if (string.IsNullOrEmpty(formatId))
		{
			throw new ArgumentException("formatId");
		}
		formatId = formatId.ToLowerInvariant();
		try
		{
			managementClient.EnableParsing(formatId, enable);
		}
		catch (FaultException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.AddDocumentParserFileFormatExceptionMessage), new object[1] { formatId }));
		}
		finally
		{
			Disconnect();
		}
	}

	public void SwitchParsing(string formatId, bool enable, bool parseWithIfilter)
	{
		Connect();
		if (string.IsNullOrEmpty(formatId))
		{
			throw new ArgumentException("formatId");
		}
		formatId = formatId.ToLowerInvariant();
		try
		{
			managementClient.SwitchParsing(formatId, enable, parseWithIfilter);
		}
		catch (FaultException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.AddDocumentParserFileFormatExceptionMessage), new object[1] { formatId }));
		}
		finally
		{
			Disconnect();
		}
	}
}
