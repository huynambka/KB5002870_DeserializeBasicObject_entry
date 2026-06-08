using System;
using Cobalt;

namespace Microsoft.SharePoint.Utilities;

internal class StsCoauthExtensionsRequestProcessor : RequestExecutor
{
	private SPFile m_spFile;

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.CoauthExtensions;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (m_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason));
			return;
		}
		try
		{
			if (request is AmIAloneRequest amIAloneRequest)
			{
				bool flag = false;
				flag = !CobaltUtils.IsFileCoauthoring(SpFile);
				amIAloneRequest.Output = new AmIAloneRequest.OutputType
				{
					AmIAlone = flag
				};
				amIAloneRequest.SetCompletedSuccessfully();
			}
			else
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
			}
		}
		catch (Exception e)
		{
			HostServices.Instance.CompleteRequestWithError(request, e);
		}
	}
}
