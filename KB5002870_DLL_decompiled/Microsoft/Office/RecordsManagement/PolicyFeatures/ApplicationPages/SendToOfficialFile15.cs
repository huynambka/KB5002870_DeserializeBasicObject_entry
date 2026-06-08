using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class SendToOfficialFile15 : SendToOfficialFile
{
	protected override OfficialFileResult PerformSubmission(SPOfficialFileHost targetHost, string submitter, out string strMoreInfo)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return EcmDocumentRouter.SubmitFile15(base.File, targetHost, (SPOfficialFileSubmissionMode)0, submitter, out strMoreInfo);
	}
}
