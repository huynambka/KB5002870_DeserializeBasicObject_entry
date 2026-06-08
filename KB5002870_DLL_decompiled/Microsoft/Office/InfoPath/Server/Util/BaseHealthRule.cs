using System.Globalization;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.InfoPath.Server.Util;

internal abstract class BaseHealthRule : SPHealthAnalysisRule
{
	private static string _centralAdminUri;

	public abstract InfoPathResourceManager.Ids DerivedExplanation { get; }

	public abstract InfoPathResourceManager.Ids DerivedRemedy { get; }

	public abstract InfoPathResourceManager.Ids DerivedSummary { get; }

	private static string CentralAdminUri
	{
		get
		{
			if (string.IsNullOrEmpty(_centralAdminUri))
			{
				if ((SPPersistedObject)(object)SPAdministrationWebApplication.Local != (SPPersistedObject)null)
				{
					_centralAdminUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0).AbsoluteUri;
				}
				else
				{
					_centralAdminUri = "/";
					ULS.SendTraceTag(1831957354u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Medium, "The central admin server name and port was not retrieved because SPAdministrationWebApplication.Local was null.");
				}
			}
			return _centralAdminUri;
		}
	}

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override string Explanation => InfoPathResourceManager.GetString(DerivedExplanation);

	public override string Remedy => string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(DerivedRemedy), new object[1] { CentralAdminUri });

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override string Summary => string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(DerivedSummary));

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	protected internal static string FarmName
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				return ((SPPersistedObject)SPFarm.Local).Name;
			}
			return "localhost";
		}
	}
}
