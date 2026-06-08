using System;
using System.Web.Services;
using Cobalt;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class SharedAccessImpl : SPBaseImpl, ISharedAccess
{
	private static readonly Guid KillSwitchId = new Guid("68387e02-9290-4049-b0d1-29f29c5c8ab5");

	public SharedAccessImpl(WebService webService)
		: base(webService)
	{
	}

	public bool IsOnlyClient(Guid id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		CodeToRunWithElevatedSite val = null;
		bool isFileCoauthoring = true;
		SPMonitoredScope val2 = new SPMonitoredScope("Cobalt: SharedAccessRequest-IsOnlyClient");
		try
		{
			SPWeb web = base.Web;
			if (val == null)
			{
				val = (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					SPFile file = elevatedWeb.GetFile(id);
					if (!SPKillSwitch.IsActivated(KillSwitchId, "04/11/2018", "SharedAccessAsmxDoesCobaltRequest"))
					{
						using (DisposalEscrow disposalEscrow = new DisposalEscrow())
						{
							RequestBatch requestBatch = new RequestBatch
							{
								UserAgent = UserAgent.NotSpecified
							};
							GetCoauthoringStatusRequest getCoauthoringStatusRequest = requestBatch.CreateRequest<GetCoauthoringStatusRequest>();
							getCoauthoringStatusRequest.Input = new GetCoauthoringStatusRequest.InputType();
							SPUtility.ExecuteCobaltRequestBatch(requestBatch, disposalEscrow, file, (string)null, (SPFileSaveBinaryParameters)null, (SPFileLevel?)null);
							requestBatch.ThrowIfAnyError();
							CoauthStatusType coauthStatus = getCoauthoringStatusRequest.Output.CoauthStatus;
							isFileCoauthoring = coauthStatus == CoauthStatusType.Coauthoring;
							return;
						}
					}
					isFileCoauthoring = CobaltUtils.IsFileCoauthoring(file);
				};
			}
			SPSecurity.RunWithElevatedSiteAndWeb(web, val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return !isFileCoauthoring;
	}
}
