using System;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.FileDownload;

public interface IHostFileDownloadAdapter
{
	Task<Stream> DownloadFile(Uri source, string nameId, long maxSize);

	Task<Stream> DownloadFile(Uri source, string nameId, string upn, long maxSize);
}
