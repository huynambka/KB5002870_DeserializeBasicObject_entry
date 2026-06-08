using Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IFileUploadAdapter
{
	IHostFileUploadAdapter GetFileUploadAdapterForHost(FileUploadHost host, string parentOperation);

	IClientCreateNewAuthHelper GetClientCreateNewAuthHelperForHost(FileUploadHost host, string parentOperation);
}
