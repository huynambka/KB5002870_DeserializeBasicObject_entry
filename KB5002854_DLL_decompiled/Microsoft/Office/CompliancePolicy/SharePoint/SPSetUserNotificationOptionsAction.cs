using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPSetUserNotificationOptionsAction : Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action
{
	public override string Name => "SPSetUserNotificationFlags";

	public ComplianceUserNotificationOption ComplianceUserNotificationOptions { get; private set; }

	public override bool IsUnExecutable => false;

	public SPSetUserNotificationOptionsAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
		ComplianceUserNotificationOptions = (ComplianceUserNotificationOption)Enum.Parse(typeof(ComplianceUserNotificationOption), (string)base.Arguments[0].GetValue(null));
	}

	public SPSetUserNotificationOptionsAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
		ComplianceUserNotificationOptions = (ComplianceUserNotificationOption)Enum.Parse(typeof(ComplianceUserNotificationOption), (string)base.Arguments[0].GetValue(null));
	}

	public static SPSetUserNotificationOptionsAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPSetUserNotificationOptionsAction(actionData, creationContext);
	}

	public override void ValidateArguments(List<Argument> inputArguments)
	{
		if (inputArguments.Count < 1)
		{
			ULS.SendTraceTag(36558363u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SPSetUserNotificationOptionsAction argument validation failure. Expected 1 or more argument, Actual {0} ", new object[1] { inputArguments.Count }));
			throw new CompliancePolicyValidationException(Name + " action requires 1 or more arguments");
		}
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ULS.SendTraceTag(36558364u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"SPSetUserNotificationOptionsAction OnExecute for item id: {context.SourceItem.Id}. UIAction: {ComplianceUserNotificationOptions}", context.SourceItem.Id);
		try
		{
			SPComplianceUtility.GetSpWeb(context, out var spItem);
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
			try
			{
				if (SPComplianceUtility.EnsureComplianceFields(spItem.ParentList))
				{
					spItem = CommonUtilities.GetListItemFromWeb(spItem.Web, spItem.Url);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			spItem[IPFieldIds.UnifiedCompliancePolicyUIAction] = ((int)ComplianceUserNotificationOptions).ToString(CultureInfo.InvariantCulture);
			using (SPCompliancePropertiesUpdateSuppressionReceiver.GetDisabledCompliancePropertiesSuppressionScope())
			{
				spItem.SystemUpdate(false);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36558365u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to update item {0} while setting UnifiedCompliancePolicyUIAction. Exception {1}", context.SourceItem.Id, ex.ToString());
		}
		return ExecutionControl.Execute;
	}
}
