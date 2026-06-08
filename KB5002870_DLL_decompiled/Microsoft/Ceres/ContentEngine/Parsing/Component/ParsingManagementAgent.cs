using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
internal sealed class ParsingManagementAgent : AbstractManagementAgent<IParsingManagementAgent>, IParsingManagementAgent
{
	private const string ComponentName = "ParsingManagementAgent - ";

	private readonly IParsingAdminService adminService;

	public ParsingManagementAgent(string name, IParsingAdminService adminService)
		: base(name)
	{
		this.adminService = adminService;
	}

	public IList<FileFormatInfo> ListSupportedFormats()
	{
		try
		{
			ULS.SendTraceTag(2216148u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Listing supported file formats.");
			return (from format in adminService.ListSupportedFormats()
				select ToFileFormatInfo(format)).ToList();
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2216149u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to list formats. {0}", new object[1] { LogUtils.FormatException(exc) });
			throw;
		}
	}

	public IList<FileFormatInfo> ListFormats()
	{
		try
		{
			ULS.SendTraceTag(2216150u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Listing file formats.");
			return (from format in adminService.ListFormats()
				select ToFileFormatInfo(format)).ToList();
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2216151u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to list formats. {0}", new object[1] { LogUtils.FormatException(exc) });
			throw;
		}
	}

	public void AddFilterBasedFormat(string id, string name, string mime, string extension)
	{
		try
		{
			ULS.SendTraceTag(2216152u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Registering new file format. Id: {0}, Name: {1}, Mime: {2}, Extension: {3},", new object[4] { id, name, mime, extension });
			adminService.AddFilterBasedFormat(id, name, mime, extension);
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2216153u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to add filter based format. {0}", new object[1] { LogUtils.FormatException(exc) });
			throw;
		}
	}

	public void RemoveFormat(string formatId)
	{
		try
		{
			ULS.SendTraceTag(2216154u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Unregistering file format: {0}.", new object[1] { formatId });
			adminService.RemoveFormat(formatId);
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2216155u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to unregister format. {0}", new object[1] { LogUtils.FormatException(exc) });
			throw;
		}
	}

	public FileFormatInfo ToFileFormatInfo(IFormatDescriptor format)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		string formatHandler = string.Empty;
		bool bindUserDefined = false;
		bool enabled = false;
		if (format.FormatHandlerBind != null)
		{
			formatHandler = format.FormatHandlerBind.Handler.ClassName;
			bindUserDefined = format.FormatHandlerBind.IsUserDefined;
			enabled = format.FormatHandlerBind.IsEnabled;
		}
		return new FileFormatInfo(format.FormatId, format.FormatName, format.MimeType, format.Extension, format.DocumentClass, format.IsUserDefined, formatHandler, bindUserDefined, enabled);
	}

	public FileFormatInfo GetFormat(string formatId)
	{
		try
		{
			ULS.SendTraceTag(2216156u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Retrieving file format information.");
			return ToFileFormatInfo(adminService.GetFormat(formatId));
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2216157u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to get format information. {0}", new object[1] { LogUtils.FormatException(exc) });
			throw;
		}
	}

	public void EnableParsing(string formatId, bool enable)
	{
		try
		{
			ULS.SendTraceTag(2422946u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Will {0} parsing of format {1}.", new object[2]
			{
				enable ? "enable" : "disable",
				formatId
			});
			adminService.EnableParsing(formatId, enable);
			ULS.SendTraceTag(2422947u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingManagementAgent - {0} parsing of format {1}.", new object[2]
			{
				enable ? "Enabled" : "Disabled",
				formatId
			});
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2422976u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to {0} parsing of format {1}. {2}", new object[3]
			{
				enable ? "enable" : "disable",
				formatId,
				LogUtils.FormatException(exc)
			});
			throw;
		}
	}

	public void SwitchParsing(string formatId, bool enable, bool parseWithIfilter)
	{
		try
		{
			ULS.SendTraceTag(8242697u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100, "ParsingManagementAgent - Will {0} parsing of format {1} with {2}.", new object[3]
			{
				enable ? "enable" : "disable",
				formatId,
				parseWithIfilter ? "an iFilter" : "a format handler"
			});
			adminService.SwitchParsing(formatId, enable, parseWithIfilter);
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(8242698u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingManagementAgent - Failed to {0} parsing of format {1} with {2}. {3}", new object[4]
			{
				enable ? "enable" : "disable",
				formatId,
				parseWithIfilter ? "an iFilter" : "a format handler",
				LogUtils.FormatException(exc)
			});
			throw;
		}
	}
}
