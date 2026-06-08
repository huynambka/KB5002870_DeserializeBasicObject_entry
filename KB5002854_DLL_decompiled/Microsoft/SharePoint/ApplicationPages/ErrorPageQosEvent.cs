using System;
using System.Collections.Generic;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal sealed class ErrorPageQosEvent : QosEventBase
{
	private const string DefaultGenevaTenant = "DEFAULT_SERVER_ACCOUNT";

	private const string GenevaPPEAccountSuffix = "_PPE";

	private static readonly Dictionary<string, HashSet<string>> ClientWorkLoadDictionary;

	private static readonly HashSet<string> PPEEnvironmentHashSet;

	public string BrowserMajVer { get; set; }

	public string BrowserName { get; set; }

	public string IsAuthenticated { get; set; }

	public string Name { get; set; }

	public string Workload { get; set; }

	public string DeviceOsName { get; set; }

	public string Language { get; set; }

	public string Alias { get; set; }

	public string IsInternal { get; set; }

	public string Country { get; set; }

	public string APPInfo_Version { get; set; }

	public string RequestUrl { get; set; }

	public string CallingFunction { get; set; }

	public string CallStack { get; set; }

	public string UserAgent { get; set; }

	public string GenevaClientAccount { get; set; }

	public ErrorPageQosEvent(string workload, string name, bool trackDuration)
		: base(NullableEnum.op_Implicit((Enum)(object)(SPScenarioId)1), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)11), NullableEnum.op_Implicit((Enum)(object)(SPPropertyId)1), trackDuration, (string)null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Workload = workload;
		Name = name;
		GenevaClientAccount = FindGenevaTenantForWorkload(workload);
	}

	private static string FindGenevaTenantForWorkload(string workload)
	{
		string text = null;
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable("MONITORING_ENVIRONMENT", EnvironmentVariableTarget.Machine);
			if (string.IsNullOrWhiteSpace(environmentVariable) || string.Equals(environmentVariable, "DevBox", StringComparison.OrdinalIgnoreCase))
			{
				return "DEFAULT_SERVER_ACCOUNT";
			}
			foreach (KeyValuePair<string, HashSet<string>> item in ClientWorkLoadDictionary)
			{
				HashSet<string> value = item.Value;
				if (value.Contains(workload))
				{
					text = item.Key;
					break;
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "DEFAULT_SERVER_ACCOUNT";
			}
			else if (PPEEnvironmentHashSet.Contains(environmentVariable))
			{
				text += "_PPE";
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(34436357u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Finding Geneva tenant for workload failed", new object[0]);
			text = "DEFAULT_SERVER_ACCOUNT";
		}
		return text;
	}

	static ErrorPageQosEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		Dictionary<string, HashSet<string>> dictionary = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
		SPCaseInsensitveStringHashSet val = new SPCaseInsensitveStringHashSet();
		((HashSet<string>)(object)val).Add("ClassicPageWebPartApplication");
		((HashSet<string>)(object)val).Add("ListViewHostApplication");
		((HashSet<string>)(object)val).Add("SPHomeNext");
		((HashSet<string>)(object)val).Add("SPPages");
		((HashSet<string>)(object)val).Add("TenantAdmin");
		((HashSet<string>)(object)val).Add("WebPartWorkbench");
		dictionary.Add("ODSP_SPPPLATWeb", (HashSet<string>)(object)val);
		SPCaseInsensitveStringHashSet val2 = new SPCaseInsensitveStringHashSet();
		((HashSet<string>)(object)val2).Add("AnnouncementNext");
		((HashSet<string>)(object)val2).Add("CreateSite");
		((HashSet<string>)(object)val2).Add("DocsNext");
		((HashSet<string>)(object)val2).Add("GroupsV2");
		((HashSet<string>)(object)val2).Add("ListItemForm");
		((HashSet<string>)(object)val2).Add("ListNext");
		((HashSet<string>)(object)val2).Add("PicLibNext");
		((HashSet<string>)(object)val2).Add("RecycleBin");
		((HashSet<string>)(object)val2).Add("SiteAnalytics");
		((HashSet<string>)(object)val2).Add("Sitehub");
		((HashSet<string>)(object)val2).Add("SPList");
		dictionary.Add("ODSP_STSWeb", (HashSet<string>)(object)val2);
		SPCaseInsensitveStringHashSet val3 = new SPCaseInsensitveStringHashSet();
		((HashSet<string>)(object)val3).Add("ODB");
		((HashSet<string>)(object)val3).Add("ODBNext");
		dictionary.Add("ODSP_ODBWeb", (HashSet<string>)(object)val3);
		ClientWorkLoadDictionary = dictionary;
		SPCaseInsensitveStringHashSet val4 = new SPCaseInsensitveStringHashSet();
		((HashSet<string>)(object)val4).Add("Edog");
		((HashSet<string>)(object)val4).Add("DDog");
		((HashSet<string>)(object)val4).Add("ProdBubble");
		PPEEnvironmentHashSet = (HashSet<string>)(object)val4;
	}
}
