using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class AddModifyGroupPageCallBack : PJServerCallBack
{
	private Guid _groupUid;

	private SecurityGroupsDataSet _group;

	private bool _create;

	protected override void ProcessRequest()
	{
		PJContext.Current.TryPSITag(1114528u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (TryExtractFormValues())
			{
				if (_create)
				{
					psi.SecurityWebService.CreateGroups(_group);
				}
				else
				{
					psi.SecurityWebService.SetGroups(_group);
				}
			}
			else
			{
				AppendErrorList(19028.ToString());
			}
		}, delegate(PSI psi, PSClientError err)
		{
			PSErrorInfo[] allErrors = err.GetAllErrors();
			for (int i = 0; i < allErrors.Length; i++)
			{
				AppendErrorList(((int)allErrors[i].ErrId).ToString(CultureInfo.InvariantCulture));
				if (allErrors[i].ErrId == PSErrorID.GeneralSecurityAccessDenied)
				{
					break;
				}
			}
		}, () => false);
	}

	private bool TryExtractFormValues()
	{
		try
		{
			string inputAsString = GetInputAsString("idGroupUid");
			string inputAsString2 = GetInputAsString("idGroupXml");
			string inputAsString3 = GetInputAsString("idGroupName");
			string inputAsString4 = GetInputAsString("idGroupDesc");
			string inputAsString5 = GetInputAsString("idPermissionsXml");
			string inputAsString6 = GetInputAsString("idGlobalPermissionsXml");
			string inputAsString7 = GetInputAsString("idUsers");
			string inputAsString8 = GetInputAsString("idCategories");
			string inputAsString9 = GetInputAsString("idCreate");
			string inputAsString10 = GetInputAsString("idADGroupAccountName");
			_groupUid = new Guid(inputAsString);
			_group = new SecurityGroupsDataSet();
			using (StringReader reader = new StringReader(inputAsString2))
			{
				_group.SecurityGroups.ReadXml(reader);
			}
			SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = _group.SecurityGroups.FindByWSEC_GRP_UID(_groupUid);
			if (securityGroupsRow != null)
			{
				securityGroupsRow.WSEC_GRP_NAME = inputAsString3;
				securityGroupsRow.WSEC_GRP_DESC = inputAsString4;
				PJUtility.SendTraceTag(5771912u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AddModifyGroup picker ResolvedEntities: {0}", PIIUtility.FormatForPIIScrub(inputAsString10));
				ActiveDirectoryGroup[] array = null;
				if (!string.IsNullOrEmpty(inputAsString10))
				{
					if (!SPClaimProviderManager.IsEncodedClaim(inputAsString10))
					{
						throw new InvalidOperationException("returned account is not claims encoded as expected");
					}
					array = base.PjContext.PSI.PWAWebService.AdminResolveActiveDirectoryGroups(new string[1] { inputAsString10 }, null);
				}
				if (array == null || (!array.Any() && array[0] != null))
				{
					securityGroupsRow.SetWSEC_GRP_AD_GUIDNull();
					securityGroupsRow.SetWSEC_GRP_AD_GROUPNull();
					securityGroupsRow.WSEC_GRP_AD_LOG = 0;
				}
				else
				{
					if (array[0] == null)
					{
						return false;
					}
					if (!securityGroupsRow.IsWSEC_GRP_AD_GUIDNull() && securityGroupsRow.WSEC_GRP_AD_GUID != array[0].Guid)
					{
						securityGroupsRow.WSEC_GRP_AD_LOG = 0;
					}
					securityGroupsRow.WSEC_GRP_AD_GUID = array[0].Guid;
					securityGroupsRow.WSEC_GRP_AD_GROUP = array[0].DisplayName;
				}
			}
			using (StringReader reader2 = new StringReader(inputAsString5))
			{
				_group.CategoryPermissions.ReadXml(reader2);
			}
			using (StringReader reader3 = new StringReader(inputAsString6))
			{
				_group.GlobalPermissions.ReadXml(reader3);
			}
			_group.AcceptChanges();
			_create = inputAsString9 == true.ToString();
			if (_create)
			{
				for (int i = 0; i < _group.Tables.Count; i++)
				{
					for (int j = 0; j < _group.Tables[i].Rows.Count; j++)
					{
						_group.Tables[i].Rows[j].AcceptChanges();
						_group.Tables[i].Rows[j].SetAdded();
					}
				}
			}
			PopulateGroupMembers(_groupUid, inputAsString7);
			PopulateCategoryRelations(_groupUid, inputAsString8);
		}
		catch (Exception ex)
		{
			throw new ArgumentException(ex.Message + "Invalid form input");
		}
		return true;
	}

	private void PopulateGroupMembers(Guid groupUid, string users)
	{
		if (!string.IsNullOrEmpty(users))
		{
			string[] array = users.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				SecurityGroupsDataSet.GroupMembersRow groupMembersRow = _group.GroupMembers.NewGroupMembersRow();
				groupMembersRow.WSEC_GRP_UID = groupUid;
				groupMembersRow.RES_UID = new Guid(array[i]);
				_group.GroupMembers.AddGroupMembersRow(groupMembersRow);
			}
		}
	}

	private void PopulateCategoryRelations(Guid groupUid, string categories)
	{
		if (!string.IsNullOrEmpty(categories))
		{
			string[] array = categories.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				SecurityGroupsDataSet.SecurityPrincipleCategoryRelationsRow securityPrincipleCategoryRelationsRow = _group.SecurityPrincipleCategoryRelations.NewSecurityPrincipleCategoryRelationsRow();
				securityPrincipleCategoryRelationsRow.WSEC_GRP_UID = groupUid;
				securityPrincipleCategoryRelationsRow.WSEC_CAT_UID = new Guid(array[i]);
				_group.SecurityPrincipleCategoryRelations.AddSecurityPrincipleCategoryRelationsRow(securityPrincipleCategoryRelationsRow);
			}
		}
	}
}
