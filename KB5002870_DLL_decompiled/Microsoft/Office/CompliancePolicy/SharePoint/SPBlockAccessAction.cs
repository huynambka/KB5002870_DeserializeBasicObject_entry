using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPBlockAccessAction : BlockAccessAction
{
	public override bool IsUnExecutable => true;

	public SPBlockAccessAction(List<Argument> arguments, string externalName)
		: base(arguments, externalName)
	{
	}

	public SPBlockAccessAction(ActionData actionData, CreationContext creationContext)
		: base(actionData, creationContext)
	{
	}

	public new static SPBlockAccessAction Create(ActionData actionData, CreationContext creationContext)
	{
		return new SPBlockAccessAction(actionData, creationContext);
	}

	protected override ExecutionControl OnExecute(PolicyEvaluationContext context)
	{
		//IL_009b: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.TraceAndLogInformation("BlockAccess action OnExecute for item [{0}]", context.SourceItem.Id);
		try
		{
			SPComplianceUtility.GetSpWeb(context, out var spItem);
			if (spItem.IsRestricted)
			{
				ULS.SendTraceTag(18903574u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPBlockAccessAction.OnExecute :: Attempted to restrict an item that was already restricted.  Item id: {0}", context.SourceItem.Id);
			}
			else
			{
				GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
				try
				{
					spItem.SetAccessRestriction(true);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			throw new PolicyEvaluationTransientException("SPBlockAccessAction.OnExecute :: exception calling SPListItem.SetAccessRestriction(true).", (Exception)(object)innerException, isPerObjectException: true);
		}
	}

	protected override ExecutionControl OnUnExecute(PolicyEvaluationContext context)
	{
		//IL_0099: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.TraceAndLogInformation("BlockAccess action OnUnExecutefor item [{0}]", context.SourceItem.Id);
		try
		{
			SPComplianceUtility.GetSpWeb(context, out var spItem);
			if (spItem.IsRestricted)
			{
				GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
				try
				{
					spItem.SetAccessRestriction(false);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(18903575u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPBlockAccessAction.OnUnExecute :: Attempted unrestrict an item that was not restricted.  Item id: {0}", context.SourceItem.Id);
			}
			return ExecutionControl.Execute;
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			throw new PolicyEvaluationTransientException("SPBlockAccessAction.OnUnExecute :: exception calling SPListItem.SetAccessRestriction(false).", (Exception)(object)innerException, isPerObjectException: true);
		}
	}
}
