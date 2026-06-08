using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Workflow.Templates;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class OOBWorkflow
{
	internal enum TemplateType
	{
		Approval,
		CollectFeedback,
		CollectSignatures,
		PublishingApproval,
		Unknown
	}

	internal const string ApprovalWorklfowBaseIdInvariant = "8AD4D8F0-93A7-4941-9657-CF3706F0";

	internal const string FeedbackWorkflowBaseIdInvariant = "3BFB07CB-5C6A-4266-849B-8D671170";

	internal const string SignatureWorkflowBaseIdInvariant = "77C71F43-F403-484B-BCB2-303710E0";

	internal const string PublishingWorklfowBaseIdInvariant = "E43856D2-1BB4-40ef-B08B-016D89A0";

	internal static Guid GetTemplateBaseId(SPWeb web, TemplateType type)
	{
		if (web == null)
		{
			return Guid.Empty;
		}
		return GetTemplateBaseId(checked((int)web.Language), type);
	}

	internal static Guid GetTemplateBaseId(int lcid, TemplateType type)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0:X4}", new object[1] { lcid });
		return new Guid(type switch
		{
			TemplateType.Approval => "8AD4D8F0-93A7-4941-9657-CF3706F0" + text, 
			TemplateType.CollectFeedback => "3BFB07CB-5C6A-4266-849B-8D671170" + text, 
			TemplateType.CollectSignatures => "77C71F43-F403-484B-BCB2-303710E0" + text, 
			TemplateType.PublishingApproval => "E43856D2-1BB4-40ef-B08B-016D89A0" + text, 
			_ => string.Empty, 
		});
	}

	internal static TemplateType GetTemplateTypeFromBaseId(Guid baseId)
	{
		if (baseId == Guid.Empty)
		{
			throw new ArgumentException("baseId");
		}
		string text = baseId.ToString();
		TemplateType result = TemplateType.Unknown;
		if (text.StartsWith("8AD4D8F0-93A7-4941-9657-CF3706F0", StringComparison.OrdinalIgnoreCase))
		{
			result = TemplateType.Approval;
		}
		else if (text.StartsWith("3BFB07CB-5C6A-4266-849B-8D671170", StringComparison.OrdinalIgnoreCase))
		{
			result = TemplateType.CollectFeedback;
		}
		else if (text.StartsWith("77C71F43-F403-484B-BCB2-303710E0", StringComparison.OrdinalIgnoreCase))
		{
			result = TemplateType.CollectSignatures;
		}
		else if (text.StartsWith("E43856D2-1BB4-40ef-B08B-016D89A0", StringComparison.OrdinalIgnoreCase))
		{
			result = TemplateType.PublishingApproval;
		}
		return result;
	}
}
