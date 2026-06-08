using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface IServerToServerRequest<TResponse>
{
	Task<TResponse> ExecuteRequest();
}
