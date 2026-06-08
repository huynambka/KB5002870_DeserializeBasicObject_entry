using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

public interface IHostFileUploadAdapter
{
	bool IsBrsEnabled();

	bool CheckDestinationHostAuth(HttpContextBase context, out BaseUser destinationBaseUser);

	Task<FileUploadResult> UploadFile(HttpContextBase context, BaseUser baseUser, MemoryStream fileStream, string fileName, string fileExtension, string folder, FileUploadAppName appName = FileUploadAppName.Unknown);

	bool TrySignDataForHost(byte[] unsignedBytes, bool useOldKey, out string signedString);
}
