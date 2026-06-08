using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[DataContract]
internal class EptInfoCollection
{
	protected WorkflowDataSet workflowDataSet;

	private IPlatformContext _context;

	protected Dictionary<int, string> pdpUrlsMaps;

	private Dictionary<Guid, int> eptToCreatePDPs;

	[DataMember]
	public IList<EptInfo> EptInfoList { get; private set; }

	public static EptInfoCollection GetInstance(Func<WorkflowDataSet> eptDataSetProvider, IPlatformContext context)
	{
		WorkflowDataSet workflowDS = eptDataSetProvider();
		return new EptInfoCollection(workflowDS, context);
	}

	protected EptInfoCollection(WorkflowDataSet workflowDS, IPlatformContext context)
	{
		EptInfoList = new List<EptInfo>();
		_context = context;
		workflowDataSet = workflowDS;
		ReadPDPUrls();
		FillInEptInfoList();
	}

	private void ReadPDPUrls()
	{
		WorkflowDataSet.EnterpriseProjectTypePDPsRow[] source = (from row in workflowDataSet.EnterpriseProjectTypePDPs.Rows.OfType<WorkflowDataSet.EnterpriseProjectTypePDPsRow>()
			where row.IS_CREATE_PDP
			select row).ToArray();
		eptToCreatePDPs = source.ToDictionary((WorkflowDataSet.EnterpriseProjectTypePDPsRow row) => row.ENTERPRISE_PROJECT_TYPE_UID, (WorkflowDataSet.EnterpriseProjectTypePDPsRow row) => row.PDP_ID);
		pdpUrlsMaps = new Dictionary<int, string>();
		HashSet<int> pdpIds = source.Select((WorkflowDataSet.EnterpriseProjectTypePDPsRow row) => row.PDP_ID).ToSet();
		GeneratePDPUrlDictionary(pdpIds);
	}

	protected virtual void GeneratePDPUrlDictionary(ISet<int> pdpIds)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone, SPUserToken.SystemAccount);
		try
		{
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaWeb)
			{
				SPList pDPListObject = PDPUtility.GetPDPListObject(pwaWeb);
				if (pDPListObject == null)
				{
					_context.Error.AddGeneralErrorTag(6150024u, ULSCat.msoulscat_PS_PWAWorkflow, "Workflow: Cannot access Project Detail Pages Library", PSErrorID.WorkflowCannotAccessPDPLibrary, null);
				}
				else
				{
					PDPListItem[] allPdpListItems = PDPListItem.GetAllPdpListItems(pDPListObject);
					string text = pwaWeb.ServerRelativeUrl;
					if (string.Compare(text, "/", StringComparison.OrdinalIgnoreCase) == 0)
					{
						text = string.Empty;
					}
					PDPListItem[] array = allPdpListItems;
					foreach (PDPListItem pDPListItem in array)
					{
						if (pdpIds.Contains(pDPListItem.ID))
						{
							string value = SPUrlUtility.CombineUrl(text, HttpUtility.UrlPathEncode(pDPListItem.Url));
							pdpUrlsMaps.Add(pDPListItem.ID, value);
						}
					}
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void FillInEptInfoList()
	{
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in from row in workflowDataSet.EnterpriseProjectType.Rows.OfType<WorkflowDataSet.EnterpriseProjectTypeRow>()
			orderby row.ENTERPRISE_PROJECT_TYPE_ORDER
			select row)
		{
			if (!eptToCreatePDPs.TryGetValue(item.ENTERPRISE_PROJECT_TYPE_UID, out var value))
			{
				_context.Error.SendTraceTag(6150025u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Unexpected, "Workflow: EPT does not have a create PDP. EptUid = {0}, EptName = {1}", item.ENTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(item.ENTERPRISE_PROJECT_TYPE_NAME));
				continue;
			}
			string eptDescription = (item.IsENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull() ? string.Empty : item.ENTERPRISE_PROJECT_TYPE_DESCRIPTION);
			string eptImageUrl = (item.IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull() ? string.Empty : item.ENTERPRISE_PROJECT_TYPE_IMAGE_URL);
			string value2 = string.Empty;
			if (!pdpUrlsMaps.TryGetValue(value, out value2))
			{
				_context.Error.SendTraceTag(6150026u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Unexpected, "Workflow: EPT does not have a create PDP URL. EptUid = {0}, EptName = {1}", item.ENTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(item.ENTERPRISE_PROJECT_TYPE_NAME));
				continue;
			}
			EptInfoList.Add(new EptInfo
			{
				EptUid = item.ENTERPRISE_PROJECT_TYPE_UID,
				EptName = item.ENTERPRISE_PROJECT_TYPE_NAME,
				EptDescription = eptDescription,
				EptImageUrl = eptImageUrl,
				CreatePdpUrl = value2,
				IsDefaultEpt = item.IS_DEFAULT_PROJECT_TYPE,
				IsManaged = item.IS_MANAGED_PROJECT,
				HasWorkflow = !item.IsWORKFLOW_ASSOCIATION_UIDNull()
			});
		}
	}
}
