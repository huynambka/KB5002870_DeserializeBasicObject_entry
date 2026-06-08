using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPEncryptAction : EncryptAction
{
	private List<string> irmFileSettings = new List<string>();

	public override bool IsReExecutable => true;

	public override bool IsUnExecutable => true;

	public SPEncryptAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		_ = base.TemplateId;
		if (base.TemplateId != Guid.Empty)
		{
			irmFileSettings.Add($"{EncryptArgumentIndex.TemplateId}:{base.TemplateId}");
		}
		else
		{
			irmFileSettings.Add($"{EncryptArgumentIndex.Permissions}:{base.Permissions}");
			irmFileSettings.Add($"{EncryptArgumentIndex.PolicyName}:{base.PolicyName}");
			irmFileSettings.Add($"{EncryptArgumentIndex.PolicyDescription}:{base.PolicyDescription}");
			irmFileSettings.Add($"{EncryptArgumentIndex.LicenseCacheExpireDays}:{base.LicenseCacheExpireDays}");
			irmFileSettings.Add($"{EncryptArgumentIndex.DocumentAccessExpireDays}:{base.DocumentAccessExpireDays}");
			irmFileSettings.Add($"{EncryptArgumentIndex.AdditionalGroup}:{base.AdditionalGroup}");
		}
		irmFileSettings.Sort();
	}

	public SPEncryptAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static SPEncryptAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPEncryptAction(actionData, creationContext);
	}

	public override int GetHashCode()
	{
		FVN1AHashAlgorithm fVN1AHashAlgorithm = new FVN1AHashAlgorithm();
		fVN1AHashAlgorithm.Initialize();
		byte[] array = CommonUtility.ObjectToBytes(irmFileSettings);
		fVN1AHashAlgorithm.TransformBlock(array, 0, array.Length, null, 0);
		return fVN1AHashAlgorithm.HashAsLong.GetHashCode();
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		//IL_00ae: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		try
		{
			if (!SPComplianceUtility.IsDLPEncryptActionEnabled())
			{
				ULS.SendTraceTag(18903584u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPEncryptionAction.OnExecute :: DLPEncryptAction is not enabled.");
				return ExecutionControl.SkipThis;
			}
			SPListItem spItem;
			SPWeb spWeb = SPComplianceUtility.GetSpWeb(context, out spItem);
			SPFile file = spWeb.GetFile(spItem.Path);
			SPInformationRightsManagementFileSettings val = GenerateAdminIrmSettings(file);
			if (val.IrmEnabled)
			{
				ULS.SendTraceTag(18903585u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPEncryptionAction.OnExecute :: Attempted to encrypt an item that was already encrypted.  Item id: {0}", context.SourceItem.Id);
			}
			else
			{
				val.IrmEnabled = true;
				GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
				try
				{
					val.Update();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			throw new PolicyEvaluationTransientException("SPEncryptionAction.OnExecute :: exception calling SPListItem.SetEncryption(true).", (Exception)(object)innerException, isPerObjectException: true);
		}
	}

	protected override ExecutionControl OnUnExecute(PolicyEvaluationContext context)
	{
		//IL_00ac: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		try
		{
			if (!SPComplianceUtility.IsDLPEncryptActionEnabled())
			{
				ULS.SendTraceTag(18903586u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPEncryptionAction.OnUnExecute :: DLPEncryptAction is not enabled.");
				return ExecutionControl.SkipThis;
			}
			SPListItem spItem;
			SPWeb spWeb = SPComplianceUtility.GetSpWeb(context, out spItem);
			SPFile file = spWeb.GetFile(spItem.Path);
			SPInformationRightsManagementFileSettings val = GenerateAdminIrmSettings(file);
			if (val.IrmEnabled)
			{
				val.IrmEnabled = false;
				GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
				try
				{
					val.Update();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(18903587u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPEncryptionAction.OnUnExecute :: Attempted decrypt an item that was not encrypted.  Item id: {0}", context.SourceItem.Id);
			}
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			throw new PolicyEvaluationTransientException("SPEncryptionAction.OnUnExecute :: exception calling SPListItem.SetEncryption(false).", (Exception)(object)innerException, isPerObjectException: true);
		}
	}

	private SPInformationRightsManagementFileSettings GenerateAdminIrmSettings(SPFile spFile)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPInformationRightsManagementFileSettings val = new SPInformationRightsManagementFileSettings(spFile, true);
		_ = base.TemplateId;
		if (base.TemplateId != Guid.Empty)
		{
			val.TemplateId = base.TemplateId.ToString();
		}
		else
		{
			val.EnableDocumentAccessExpire = base.DocumentAccessExpireDays > 0;
			val.DocumentAccessExpireDays = base.DocumentAccessExpireDays;
			val.EnableLicenseCacheExpire = base.LicenseCacheExpireDays > 0;
			val.LicenseCacheExpireDays = base.LicenseCacheExpireDays;
			val.PolicyTitle = base.PolicyName;
			val.PolicyDescription = base.PolicyDescription;
			switch (base.Permissions)
			{
			case EncryptRmsPermissions.EncryptAllowPrinting:
				val.AllowPrint = true;
				break;
			case EncryptRmsPermissions.EncryptAllowScripts:
				val.AllowScript = true;
				break;
			case EncryptRmsPermissions.EncryptAllowWriteCopy:
				val.AllowWriteCopy = true;
				break;
			case EncryptRmsPermissions.EncryptDocumentBrowserView:
				val.DisableDocumentBrowserView = false;
				break;
			}
		}
		return val;
	}
}
