using Microsoft.Ceres.CoreServices.Utils.Azure;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;

internal interface IReply : IAzureRequest
{
	ResultState State { get; }
}
