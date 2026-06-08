using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class InfoPathStateServiceConfigurationHealthRule : BaseHealthRule
{
	private List<string> webApplicationsWithErrors = new List<string>();

	public override long KnowledgeBaseArticleId => 142645L;

	public override InfoPathResourceManager.Ids DerivedExplanation
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string Explanation => string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.StateServiceConfigurationExplanation), new object[1] { string.Join(", ", webApplicationsWithErrors.ToArray()) });

	public override InfoPathResourceManager.Ids DerivedRemedy => InfoPathResourceManager.Ids.StateServiceConfigurationRemedy;

	public override InfoPathResourceManager.Ids DerivedSummary => InfoPathResourceManager.Ids.StateServiceConfigurationSummary;

	public override SPHealthCheckStatus Check()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SPHealthCheckStatus status = (SPHealthCheckStatus)1;
		SecurityContext.RunAsProcess(delegate
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications)
			{
				bool flag = false;
				IEnumerator<SPServiceApplicationProxy> enumerator2 = item.ServiceApplicationProxyGroup.Proxies.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					StateServiceApplicationProxy stateServiceApplicationProxy = enumerator2.Current as StateServiceApplicationProxy;
					if ((SPPersistedObject)(object)stateServiceApplicationProxy != (SPPersistedObject)null)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					webApplicationsWithErrors.Add(((SPPersistedObject)item).Name);
				}
			}
			if (webApplicationsWithErrors.Count == 0)
			{
				status = (SPHealthCheckStatus)0;
			}
		});
		return status;
	}
}
