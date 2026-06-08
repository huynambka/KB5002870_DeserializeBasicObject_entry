using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public delegate Task<string> QosErrorMapper(Request request, HttpResponseMessage response, string errorCode);
