using System;
using System.Collections.Generic;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPAuditHelper
{
	private const int defRetentionNoView = 90;

	private const int defRetentionView = 30;

	private const bool defTrimAudit = true;

	public const string AuditPolicyAppliedPropetyKey = "dlc_auditpolicyapplied";

	private static SPAuditMaskType defAuditMask = (SPAuditMaskType)0;

	private static readonly Dictionary<AuditableOperations, SPAuditMaskType> auditMaskMap = new Dictionary<AuditableOperations, SPAuditMaskType>
	{
		{
			AuditableOperations.None,
			(SPAuditMaskType)0
		},
		{
			AuditableOperations.Administrate,
			(SPAuditMaskType)0
		},
		{
			AuditableOperations.CreateUpdate,
			(SPAuditMaskType)16
		},
		{
			AuditableOperations.View,
			(SPAuditMaskType)4
		},
		{
			AuditableOperations.MoveCopy,
			(SPAuditMaskType)6144
		},
		{
			AuditableOperations.Delete,
			(SPAuditMaskType)584
		},
		{
			AuditableOperations.Forward,
			(SPAuditMaskType)0
		},
		{
			AuditableOperations.SendAsOthers,
			(SPAuditMaskType)0
		},
		{
			AuditableOperations.PermissionChange,
			(SPAuditMaskType)256
		},
		{
			AuditableOperations.CheckOut,
			(SPAuditMaskType)1
		},
		{
			AuditableOperations.CheckIn,
			(SPAuditMaskType)2
		},
		{
			AuditableOperations.Workflow,
			(SPAuditMaskType)1024
		},
		{
			AuditableOperations.Search,
			(SPAuditMaskType)8192
		},
		{
			AuditableOperations.SchemaChange,
			(SPAuditMaskType)128
		},
		{
			AuditableOperations.ProfileChange,
			(SPAuditMaskType)32
		}
	};

	public static void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules, SPSite spSite)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		if (rules == null)
		{
			throw new ArgumentNullException("rules");
		}
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite");
		}
		if (!rules.TryGetValue(PolicyScenario.AuditSettings, out var value))
		{
			removeAppliedPolicy(spSite);
			return;
		}
		if (value.Count > 1)
		{
			ULS.SendTraceTag(5903258u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Can't apply multiple audit policies to site collection \"{0}\"", spSite.OriginalUri.ToString());
			return;
		}
		if (value.Count == 0 || value[0] == null)
		{
			removeAppliedPolicy(spSite);
			return;
		}
		PolicyRuleConfig policyRuleConfig = value[0];
		PolicyRule policyRule = SPComplianceUtility.DeSerializePolicyRule(policyRuleConfig.RuleBlob);
		if (policyRule != null)
		{
			if (policyRule.Condition is AuditOperationsPredicate auditOperationsPredicate)
			{
				object parsedValue = auditOperationsPredicate.Value.ParsedValue;
				List<string> list = parsedValue as List<string>;
				if (list == null && parsedValue is string item)
				{
					List<string> list2 = new List<string>();
					list2.Add(item);
					list = list2;
				}
				SPAuditMaskType val = mapAuditMask(list);
				try
				{
					updateAuditSettings(spSite, val);
					setAuditPolicyAppliedFlag(spSite, newFlag: true);
					if (SPAuditLog.Enabled)
					{
						SharePointAuditRecord val2 = new SharePointAuditRecord();
						((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)16).ToString();
						if (spSite.RootWeb != null && spSite.RootWeb.CurrentUser != null)
						{
							((SharePointBaseAuditRecord)val2).SetUserProperties(((SPPrincipal)spSite.RootWeb.CurrentUser).LoginName, spSite.RootWeb.CurrentUser.SystemUserKey);
						}
						((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)7).ToString();
						((AuditRecord)val2).ObjectId = spSite.RootWeb.Url;
						SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
					}
					ULS.SendTraceTag(5903259u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Audit policy [{0}] applied to \"{1}\" Ok. AuditMask set to {2:X}", policyRuleConfig.Identity.ToString(), spSite.OriginalUri.ToString(), val);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5903260u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "UpdateAuditSettings for \"{0}\" failed with \"{1}\"", spSite.OriginalUri.ToString(), ex.Message);
					return;
				}
			}
			ULS.SendTraceTag(5903261u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Malformed audit rule condition {0}", policyRuleConfig.RuleBlob);
		}
		else
		{
			ULS.SendTraceTag(5903262u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Audit rule parse error {0}", policyRuleConfig.RuleBlob);
		}
	}

	public static bool FetchAuditPolicyAppliedFlag(SPSite spSite)
	{
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite");
		}
		string text = spSite.RootWeb.AllProperties["dlc_auditpolicyapplied"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return string.Compare(text, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	private static void removePolicy(SPSite spSite)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		try
		{
			updateAuditSettings(spSite, defAuditMask);
			setAuditPolicyAppliedFlag(spSite, newFlag: false);
			if (SPAuditLog.Enabled)
			{
				SharePointAuditRecord val = new SharePointAuditRecord();
				((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)15).ToString();
				if (spSite.RootWeb != null && spSite.RootWeb.CurrentUser != null)
				{
					((SharePointBaseAuditRecord)val).SetUserProperties(((SPPrincipal)spSite.RootWeb.CurrentUser).LoginName, spSite.RootWeb.CurrentUser.SystemUserKey);
				}
				((SharePointBaseAuditRecord)val).ItemType = ((object)(ItemType)7).ToString();
				((AuditRecord)val).ObjectId = spSite.RootWeb.Url;
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
			}
			ULS.SendTraceTag(5903263u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "RemoveAuditPolicy for \"{0}\" Ok", spSite.OriginalUri.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5903264u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "RemoveAuditPolicy for \"{0}\" failed with \"{1}\"", spSite.OriginalUri.ToString(), ex.Message);
		}
	}

	private static void removeAppliedPolicy(SPSite spSite)
	{
		if (FetchAuditPolicyAppliedFlag(spSite))
		{
			removePolicy(spSite);
		}
	}

	private static void updateAuditSettings(SPSite spSite, SPAuditMaskType newMask)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!spSite.TrimAuditLog)
		{
			spSite.TrimAuditLog = true;
		}
		int num = (((newMask & 4) != 0) ? 30 : 90);
		if (num != spSite.AuditLogTrimmingRetention)
		{
			spSite.AuditLogTrimmingRetention = num;
		}
		if (spSite.Audit.AuditFlags != newMask)
		{
			spSite.Audit.AuditFlags = newMask;
			spSite.Audit.Update();
		}
	}

	private static SPAuditMaskType mapAuditMask(List<string> rawAuditOperations)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		SPAuditMaskType val = (SPAuditMaskType)0;
		if (rawAuditOperations != null || rawAuditOperations.Count == 0)
		{
			foreach (string rawAuditOperation in rawAuditOperations)
			{
				if (Enum.TryParse<AuditableOperations>(rawAuditOperation, out var result))
				{
					SPAuditMaskType value = (SPAuditMaskType)0;
					if (auditMaskMap.TryGetValue(result, out value))
					{
						val |= value;
						ULS.SendTraceTag(5903265u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Audit flag {0} added", ((object)value).ToString());
					}
					else
					{
						ULS.SendTraceTag(5903266u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Unexpected auditable operation {0}", result.ToString());
					}
				}
				else
				{
					ULS.SendTraceTag(5903267u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Unexpected auditable operation {0}", rawAuditOperation);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(5903296u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Audit policy provides empty list of audit operations.");
		}
		return val;
	}

	private static void setAuditPolicyAppliedFlag(SPSite spSite, bool newFlag)
	{
		if (newFlag != FetchAuditPolicyAppliedFlag(spSite))
		{
			spSite.RootWeb.AllProperties["dlc_auditpolicyapplied"] = newFlag.ToString();
			spSite.RootWeb.Update();
		}
	}
}
