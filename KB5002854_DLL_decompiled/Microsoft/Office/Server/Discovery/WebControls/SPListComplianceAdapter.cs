using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

internal class SPListComplianceAdapter : Control, IFormDelegateControlSource
{
	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected I4, but got Unknown
		if (objOfInterest is KeyValuePair<object, object> keyValuePair)
		{
			object key = keyValuePair.Key;
			SPListItem val = (SPListItem)((key is SPListItem) ? key : null);
			object[] array = keyValuePair.Value as object[];
			if (val == null)
			{
				ULS.SendTraceTag(6944835u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OnFormInit called without providing a SPListItem object.");
				throw new ArgumentException("listItem");
			}
			if (array == null || array.Length == 0)
			{
				ULS.SendTraceTag(6944836u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OnFormInit called without providing any arguments.");
				throw new ArgumentException("No arguments passed to SPListItemComplicanceAdapter");
			}
			if (!(array[0] is SPPolicyTipListItemOperation))
			{
				ULS.SendTraceTag(6944837u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OnFormInit called without providing a SPPolicyTipListItemOperation as the first parameter.");
			}
			SPPolicyTipListItemOperation val2 = (SPPolicyTipListItemOperation)array[0];
			switch ((int)val2)
			{
			case 0:
				val.DlpPolicyTip = GetSPDlpPolicyTip(val, array);
				break;
			case 1:
				OverridePolicyTip(val, array);
				break;
			default:
				ULS.SendTraceTag(6944838u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OnFormInit called with invalid SPCompolianceListItemOperation value.");
				throw new ArgumentException("Invalid arguments passed to SPListItemComplicanceAdapter:" + array[0]);
			}
			return;
		}
		ULS.SendTraceTag(6944839u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OnFormInit called with invalid object type.");
		throw new ArgumentException("Invalid object type passed to SPListItemComplicanceAdapter");
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		throw new NotImplementedException();
	}

	private SPDlpPolicyTip GetSPDlpPolicyTip(SPListItem listItem, object[] args)
	{
		if (args.Length != 2)
		{
			ULS.SendTraceTag(17441158u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - GetSPDlpPolicyTip was called without passing the correct number of arguments.");
			throw new ArgumentException("Invalid number of arguments passed to SPListItemComplicanceAdapter.GetSPDlpPolicyTip:" + args.Length);
		}
		string languageCultureName = (string)args[1];
		SPPolicyStoreProxy sPPolicyStoreProxy = new SPPolicyStoreProxy(listItem.Web);
		return sPPolicyStoreProxy.GetComplianceItemPolicyTip(listItem, languageCultureName);
	}

	private void OverridePolicyTip(SPListItem listItem, object[] args)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (args.Length != 3)
		{
			ULS.SendTraceTag(6944840u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPListComplianceAdapter - OverridePolicyTip was called without passing the correct number of arguments.");
			throw new ArgumentException("Invalid number of arguments passed to SPListItemComplicanceAdapter.OverridePolicyTip:" + args.Length);
		}
		SPPolicyTipUserAction spUserAction = (SPPolicyTipUserAction)args[1];
		string justification = args[2] as string;
		SPPolicyStoreProxy sPPolicyStoreProxy = new SPPolicyStoreProxy(listItem.Web);
		DlpOverrideHelper.DlpOverrideResult overrideResult = sPPolicyStoreProxy.SetComplianceItemUserAction(listItem, ConvertToOverrideUserAction(spUserAction), justification);
		listItem.OverridePolicyTipResult = ConvertToSPDlpOverrideResult(overrideResult);
	}

	private static SPPolicyTipOverrideUserAction ConvertToOverrideUserAction(SPPolicyTipUserAction spUserAction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return (int)spUserAction switch
		{
			1 => SPPolicyTipOverrideUserAction.ReportFalsePositive, 
			0 => SPPolicyTipOverrideUserAction.Override, 
			_ => throw new NotSupportedException(string.Concat(spUserAction, " is not supported for user action!")), 
		};
	}

	private static SPPolicyTipUserActionResult ConvertToSPDlpOverrideResult(DlpOverrideHelper.DlpOverrideResult overrideResult)
	{
		return (SPPolicyTipUserActionResult)(overrideResult switch
		{
			DlpOverrideHelper.DlpOverrideResult.None => 0, 
			DlpOverrideHelper.DlpOverrideResult.FalsePositiveReported => 1, 
			DlpOverrideHelper.DlpOverrideResult.Overridden => 2, 
			DlpOverrideHelper.DlpOverrideResult.FalsePositiveReportedAndOverridden => 3, 
			_ => throw new NotSupportedException(string.Concat(overrideResult, " is not supported for override result!")), 
		});
	}
}
