using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[ClientCallableObjectFactory(ServerTypeId = "F16EFCDA-9E47-40b2-9BCA-6B704946AC6E")]
internal sealed class ProjectPolicyObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)objectId, "objectId");
		ProjectPolicy result = null;
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(objectId);
		SPContentType val2 = SPContext.Current.Site.RootWeb.ContentTypes[val];
		if (val2 != null)
		{
			result = ProjectPolicy.GetProjectPolicy(val2);
		}
		return result;
	}

	internal static string GetCanonicalId(ProjectPolicy projectPolicy)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((object)projectPolicy.ContentTypeId/*cast due to .constrained prefix*/).ToString();
	}
}
