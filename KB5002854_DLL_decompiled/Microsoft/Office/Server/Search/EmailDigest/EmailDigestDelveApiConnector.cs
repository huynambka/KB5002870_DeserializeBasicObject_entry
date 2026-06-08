using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.UserProfiles;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class EmailDigestDelveApiConnector : DelveApiConnectorBase
{
	private const string ULSPrefix = "EmailDigestDelveApiConnector::";

	private readonly string docId;

	private readonly string targetUrl;

	private readonly string requestId;

	public EmailDigestDelveApiConnector(HttpContext context, UserProfile userProfile, string targetUrl = null, string requestId = null, string docId = null)
		: base(context, userProfile, "EmailDigestDelveApiConnector::")
	{
		this.docId = docId;
		this.targetUrl = targetUrl;
		this.requestId = requestId;
	}

	internal Task<bool> ExecuteSendShownSignalPostAsync()
	{
		RequestSignal requestSignal = new RequestSignal();
		requestSignal.ImpressionId = requestId;
		requestSignal.SourcePage = "EmailDigest";
		requestSignal.Items = new Dictionary<string, string> { { "0", docId } };
		RequestSignal requestSignal2 = requestSignal;
		string content = JsonConvert.SerializeObject((object)requestSignal2);
		return ExecuteDelveApiPostAsync(content, "/_vti_bin/DelveApi.ashx/v1/signals/shown");
	}

	internal Task<bool> ExecuteSendClickedSignalPostAsync()
	{
		RequestSignal requestSignal = new RequestSignal();
		requestSignal.ImpressionId = requestId;
		requestSignal.DocumentId = docId;
		requestSignal.DocumentUrl = targetUrl;
		requestSignal.DocumentPosition = "0";
		requestSignal.SourcePage = "EmailDigest";
		requestSignal.Items = new Dictionary<string, string> { { "0", docId } };
		RequestSignal requestSignal2 = requestSignal;
		string content = JsonConvert.SerializeObject((object)requestSignal2);
		return ExecuteDelveApiPostAsync(content, "/_vti_bin/DelveApi.ashx/v1/signals/clicked");
	}
}
