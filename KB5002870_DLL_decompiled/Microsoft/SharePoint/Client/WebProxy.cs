using System;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebProxy", ServerTypeId = "{656a77c4-1634-415c-bf85-c6c0cb286e0e}")]
public static class WebProxy
{
	[Remote]
	public static ClientResult<WebResponseInfo> Invoke(ClientRuntimeContext context, WebRequestInfo requestInfo)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient && requestInfo != null)
		{
			if (requestInfo.Url != null && !Uri.TryCreate(requestInfo.Url, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("requestInfo.Url");
			}
			if (requestInfo.Url != null && requestInfo.Url.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("requestInfo.Url");
			}
			if (requestInfo.Method != null && requestInfo.Method.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("requestInfo.Method");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{656a77c4-1634-415c-bf85-c6c0cb286e0e}", "Invoke", new object[1] { requestInfo });
		context.AddQuery(val);
		ClientResult<WebResponseInfo> val2 = new ClientResult<WebResponseInfo>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
