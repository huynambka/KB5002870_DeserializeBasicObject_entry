using System;
using System.Globalization;
using Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FileUploadAdapterBase : IFileUploadAdapter
{
	public virtual IHostFileUploadAdapter GetFileUploadAdapterForHost(FileUploadHost host, string parentOperation)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "GetFileUploadAdapterForHost not implemented for [host: {0}] [Operation: {1}]", new object[2] { host, parentOperation });
		Log.ShipAssertTag(5903310u, (LogCategory)852, condition: false, text);
		throw new ArgumentException(text, "host");
	}

	public virtual IClientCreateNewAuthHelper GetClientCreateNewAuthHelperForHost(FileUploadHost host, string parentOperation)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "GetClientCreateNewAuthHelperForHost not implemented for [host: {0}] [Operation: {1}]", new object[2] { host, parentOperation });
		Log.ShipAssertTag(34456527u, (LogCategory)852, condition: false, text);
		throw new ArgumentException(text, "host");
	}
}
