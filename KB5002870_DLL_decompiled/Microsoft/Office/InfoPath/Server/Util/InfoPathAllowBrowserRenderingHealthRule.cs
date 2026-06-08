using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class InfoPathAllowBrowserRenderingHealthRule : BaseHealthRule
{
	public override long KnowledgeBaseArticleId => 142664L;

	public override InfoPathResourceManager.Ids DerivedExplanation => InfoPathResourceManager.Ids.AllowBrowserRenderingEnableExplanation;

	public override InfoPathResourceManager.Ids DerivedRemedy => InfoPathResourceManager.Ids.AllowBrowserRenderingRemedy;

	public override InfoPathResourceManager.Ids DerivedSummary => InfoPathResourceManager.Ids.AllowBrowserRenderingSummary;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)3;

	public override SPHealthCheckStatus Check()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			FormsService local = FormsService.GetLocal();
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && local.AllowUserFormBrowserRendering)
			{
				return (SPHealthCheckStatus)0;
			}
		}
		catch (InfoPathException)
		{
			throw;
		}
		return (SPHealthCheckStatus)1;
	}
}
