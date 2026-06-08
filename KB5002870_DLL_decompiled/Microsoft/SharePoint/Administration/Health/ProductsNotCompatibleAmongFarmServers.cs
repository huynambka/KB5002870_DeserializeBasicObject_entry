using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ProductsNotCompatibleAmongFarmServers : SPHealthAnalysisRule
{
	private const string c_newLines = "\n\n";

	private string m_explanation = "";

	private string m_remedy = "";

	public override string Summary => SPResource.GetString("HealthRule_Summary_ProductsNotCompatibleAmongFarmServers", new object[0]);

	public override string Explanation => m_explanation;

	public override string Remedy => m_remedy;

	public override long KnowledgeBaseArticleId => 142700L;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between I4 and Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between I4 and Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		m_explanation = "";
		m_remedy = "";
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
		SPFarm local = SPFarm.Local;
		Dictionary<string, SPServer> dictionary = default(Dictionary<string, SPServer>);
		List<string> list = default(List<string>);
		SPProductVersions.SortServersByName(local, ref dictionary, ref list);
		SPProductVersions productVersions = SPProductVersions.GetProductVersions(local);
		foreach (string item in list)
		{
			SPServer val3 = dictionary[item];
			SPServerProductInfo serverProductInfo = productVersions.GetServerProductInfo(((SPPersistedObject)val3).Id);
			if (serverProductInfo == null)
			{
				ULS.SendTraceTag(962884406u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Unable to find install info for {0}", new object[1] { item });
				continue;
			}
			StatusType val4 = serverProductInfo.InstallStatus;
			if ((int)val4 != 0)
			{
				val4 = serverProductInfo.GetUpgradeStatus(local, val3);
			}
			if (1 == (int)val4 || 5 == (int)val4)
			{
				continue;
			}
			StatusType val5 = val4;
			if ((int)val5 != 0)
			{
				if ((int)val5 == 3)
				{
					AppendString(val, SPResource.GetString("HealthRule_Explanation_ProductsNotCompatibleAmongFarmServers_UpgradeRequired", new object[1] { item }));
					AppendString(val2, RunUpgradeRemedy(item));
				}
			}
			else
			{
				AppendString(val, SPResource.GetString("HealthRule_Explanation_ProductsNotCompatibleAmongFarmServers_InstallRequired", new object[1] { item }));
			}
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			foreach (string requiredButMissingProduct in serverProductInfo.RequiredButMissingProducts)
			{
				AppendString(val2, SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_InstallProduct", new object[2] { item, requiredButMissingProduct }));
				dictionary2[requiredButMissingProduct] = 1;
			}
			foreach (SPPatchableUnitInfo requiredButMissingPatchableUnit in serverProductInfo.RequiredButMissingPatchableUnits)
			{
				foreach (SPProduct parent in requiredButMissingPatchableUnit.Parents)
				{
					if (!dictionary2.ContainsKey(parent.ProductName))
					{
						AppendString(val2, SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_InstallProduct", new object[2] { item, requiredButMissingPatchableUnit.DisplayName }));
					}
				}
			}
			List<string> products = serverProductInfo.Products;
			products.Sort();
			foreach (string item2 in products)
			{
				SPProduct singleProductInfo = serverProductInfo.GetSingleProductInfo(item2);
				List<string> patchableUnitDisplayNames = singleProductInfo.PatchableUnitDisplayNames;
				patchableUnitDisplayNames.Sort();
				foreach (string item3 in patchableUnitDisplayNames)
				{
					List<SPPatchableUnitInfo> patchableUnitInfoByDisplayName = singleProductInfo.GetPatchableUnitInfoByDisplayName(item3);
					foreach (SPPatchableUnitInfo item4 in patchableUnitInfoByDisplayName)
					{
						List<SPPatchInfo> missingPatches = item4.GetMissingPatches(serverProductInfo.ServerName);
						if (missingPatches == null || missingPatches.Count == 0)
						{
							continue;
						}
						foreach (SPPatchInfo item5 in missingPatches)
						{
							string patchName = item5.PatchName;
							string text = item5.Version.ToString();
							if (string.IsNullOrEmpty(patchName))
							{
								AppendString(val2, SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_InstallVersion", new object[3]
								{
									item,
									item5.Parent.DisplayName,
									text
								}));
							}
							else if (null != item5.Link)
							{
								AppendString(val2, SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_InstallPatchWithUrl", new object[4] { item, patchName, item5.Link, text }));
							}
							else
							{
								AppendString(val2, SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_InstallPatch", new object[3] { item, patchName, text }));
							}
						}
					}
				}
			}
		}
		if (0 < ((SPChunkedArrayList<char>)(object)val2).Length)
		{
			m_remedy = ((object)val2).ToString();
		}
		if (((SPChunkedArrayList<char>)(object)val).Length != 0)
		{
			m_explanation = SPResource.GetString("HealthRule_Explanation_ProductsNotCompatibleAmongFarmServers", new object[0]) + "\n\n" + ((object)val).ToString();
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	internal static string RunUpgradeRemedy(string serverName)
	{
		return SPResource.GetString("HealthRule_Remedy_ProductsNotCompatibleAmongFarmServers_RunUpgrade", new object[3]
		{
			serverName,
			"PSConfig.exe -cmd upgrade -inplace b2b -force -cmd applicationcontent -install -cmd installfeatures",
			new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/UpgradeStatus.aspx")
		});
	}

	internal static void AppendString(SPChunkedStringBuffer target, string appendMe)
	{
		if (0 < ((SPChunkedArrayList<char>)(object)target).Length)
		{
			target.Append("\n\n");
		}
		target.Append(appendMe);
	}
}
