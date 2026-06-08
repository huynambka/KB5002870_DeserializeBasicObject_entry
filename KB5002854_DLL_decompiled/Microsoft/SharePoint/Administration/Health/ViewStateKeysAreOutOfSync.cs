using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health;

internal class ViewStateKeysAreOutOfSync : SPRepairableHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_ViewStateKeysAreOutOfSync", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_ViewStateKeysAreOutOfSync", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ViewStateKeysAreOutOfSync", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPWebService);
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 163440L;

	public override SPHealthCheckStatus Check()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		string a = default(string);
		string a2 = default(string);
		string a3 = default(string);
		foreach (WebConfigInfo localWebConfigFile in GetLocalWebConfigFiles())
		{
			SPAspConfigurationFile.GetMachineKeysFromWebConfigXmlDocument(localWebConfigFile.Document, ref a, ref a2, ref a3);
			if (!string.Equals(a, localWebConfigFile.Application.ViewStateValidationKey))
			{
				return (SPHealthCheckStatus)1;
			}
			if (!string.Equals(a2, localWebConfigFile.Application.ViewStateDecryptionKey))
			{
				return (SPHealthCheckStatus)1;
			}
			if (!string.Equals(a3, "HMACSHA256"))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		foreach (WebConfigInfo localWebConfigFile in GetLocalWebConfigFiles())
		{
			try
			{
				SPAspConfigurationFile.UpdateMachineKeysInWebConfigXmlDocument(localWebConfigFile.Document, string.Empty, localWebConfigFile.Application.ViewStateValidationKey, localWebConfigFile.Application.ViewStateDecryptionKey);
				localWebConfigFile.Document.Save(localWebConfigFile.Path);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647929397u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "An unexpected exception occured while attempting to parse a web.config file at {0}.  The exception contained the following additional information: {1}.", new object[2] { localWebConfigFile.Path, ex.Message });
				result = (SPHealthRepairStatus)1;
			}
		}
		return result;
	}

	internal static IEnumerable<WebConfigInfo> GetLocalWebConfigFiles()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (!((SPPersistedObject)(object)contentService != (SPPersistedObject)null))
		{
			yield break;
		}
		foreach (SPWebApplication webApp in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
		{
			foreach (SPIisSettings site in webApp.IisSettings.Values)
			{
				string webConfig = Path.Combine(site.Path.FullName, "web.config");
				XmlDocument xd = new XmlDocument();
				try
				{
					xd.Load(webConfig);
				}
				catch (DirectoryNotFoundException ex)
				{
					ULS.SendTraceTag(1681422903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "The directory containing the web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the directory is being created.  If this problem persists, it might indicate a significant problem.  The exception contained the following additional information: {1}.", new object[2] { webConfig, ex.Message });
					continue;
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendTraceTag(1681422904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "The web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the file is being created.  If this problem persists, it might indicate a significant problem.  The exception contained the following additional information: {1}.", new object[2] { webConfig, ex2.Message });
					continue;
				}
				yield return new WebConfigInfo
				{
					Application = webApp,
					Path = webConfig,
					Document = xd
				};
			}
		}
	}
}
