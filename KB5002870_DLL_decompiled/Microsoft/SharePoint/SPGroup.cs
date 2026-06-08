using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Group", ServerTypeId = "{e54ad5f1-ce4e-453b-b7f7-aea6556c9c40}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/sitegroups({groupid})")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPGroup : SPPrincipal
{
	[Flags]
	internal enum SPGroupFlags
	{
		None = 0,
		OnlyAllowMembersViewMembership = 1,
		AllowMembersEditMembership = 2,
		AllowRequestToJoinLeave = 4,
		AutoAcceptRequestToJoinLeave = 8,
		Hidden = 0x10
	}

	[Flags]
	private enum SPDistributionGroupStatus
	{
		None = 0,
		Pending = 1,
		Dirty = 2,
		PendingJobIsRename = 4
	}

	internal enum SPDirectoryReturnCode
	{
		Okay,
		Pending,
		Error
	}

	internal class SPDirectoryResult
	{
		private SPDirectoryReturnCode m_ReturnCode;

		private string m_ErrorMessage;

		public SPDirectoryReturnCode ReturnCode => m_ReturnCode;

		public string ErrorMessage => m_ErrorMessage;

		public SPDirectoryResult(SPDirectoryReturnCode returnCode, string errorMessage)
		{
			m_ReturnCode = returnCode;
			m_ErrorMessage = errorMessage;
		}
	}

	private const int NoPendingJob = 0;

	private SPUser m_user;

	private string m_strInternalGroupName;

	private SPMember m_Owner;

	private string m_strByParamID;

	private SPGroupCollectionType m_groupCollectionType;

	private bool m_DistributionGroupNeedsPropertyUpdate;

	private bool m_DistributionGroupNeedsMemberResync;

	private int m_nCurrentGroupOwnerId;

	private bool m_bMembershipSecuirtyInited;

	private bool m_bCanCurrentUserViewMembership;

	private bool m_bCanCurrentUserEditMembership;

	private bool m_bCanCurrentUserManageGroup;

	private bool m_bIsCurrentUserInMembership;

	private bool m_bIsCurrentUserInDirectMembership;

	private Dictionary<uint, string> m_ChangedValues;

	private SPGroupCollection.GroupFields? m_maxFieldIndex;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private static readonly Guid AuditAddingWebTemplateIdKillSwitch = new Guid("047DCF5B-2160-4994-ACD8-E216A7EB2304");

	private string m_ownerEmail;

	private Dictionary<string, string> Details => m_Details.Value;

	internal string CanonicalId => SPObjectFactory.GetGroupCanonicalId(this);

	internal override SPPrincipalType PrincipalType => SPPrincipalType.SharePointGroup;

	public override string Name
	{
		get
		{
			return (string)GetField(1u);
		}
		set
		{
			if (Name == SPConstants.FarmAdministratorsGroupId)
			{
				throw new ArgumentException(SPResource.GetString("CannotDeleteSharePointAdministratorsSiteGroup"));
			}
			SetChangedProperty(1u, Name);
			SPGlobal.FilterBlankSize(value, 255, "Name");
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			if (Name != value)
			{
				Details["Name"] = value;
			}
			SetField(1u, value);
			m_DistributionGroupNeedsPropertyUpdate = true;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
	[ClientCallable]
	public override string LoginName => Name;

	[ClientCallable(Name = "Owner")]
	internal SPPrincipal Owner_Client
	{
		get
		{
			return Owner as SPPrincipal;
		}
		set
		{
			Owner = value;
		}
	}

	[ClientCallable(Name = "OwnerTitle")]
	internal string OwnerTitle
	{
		get
		{
			SPPrincipal sPPrincipal = Owner as SPPrincipal;
			return sPPrincipal.Name;
		}
	}

	public SPMember Owner
	{
		get
		{
			if (!m_bDataInitialized)
			{
				InitMember();
			}
			if (m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			if (m_Owner == null)
			{
				if ((bool)m_arrMembersData[5u, m_index])
				{
					if (m_arrMembersData[10u, m_index] != null)
					{
						object[,] array = new object[8u, 1];
						array[0u, 0u] = m_arrMembersData[10u, m_index];
						array[1u, 0u] = m_arrMembersData[11u, m_index];
						array[2u, 0u] = m_arrMembersData[12u, m_index];
						array[3u, 0u] = m_arrMembersData[13u, m_index];
						array[4u, 0u] = m_arrMembersData[14u, m_index];
						array[5u, 0u] = m_arrMembersData[15u, m_index];
						array[6u, 0u] = m_arrMembersData[16u, m_index];
						array[7u, 0u] = m_arrMembersData[17u, m_index];
						m_Owner = new SPUser(m_web, null, null, array, 0u, 0, null, null, SPUserCollectionType.UCT_SiteUsers);
					}
					else
					{
						m_Owner = new SPUser(m_web, null, null, null, 0u, (int)m_arrMembersData[4u, m_index], null, null, SPUserCollectionType.UCT_SiteUsers);
					}
				}
				else
				{
					if (!(bool)m_arrMembersData[6u, m_index])
					{
						throw new ArgumentException();
					}
					if (m_arrMembersData[19u, m_index] != null)
					{
						object[,] array2 = new object[32u, 1];
						array2[0u, 0u] = m_arrMembersData[19u, m_index];
						array2[1u, 0u] = m_arrMembersData[20u, m_index];
						array2[2u, 0u] = m_arrMembersData[21u, m_index];
						array2[3u, 0u] = m_arrMembersData[22u, m_index];
						array2[4u, 0u] = m_arrMembersData[23u, m_index];
						array2[5u, 0u] = m_arrMembersData[24u, m_index];
						array2[6u, 0u] = !(bool)m_arrMembersData[24u, m_index];
						array2[7u, 0u] = m_arrMembersData[7u, m_index];
						array2[8u, 0u] = m_arrMembersData[8u, m_index];
						array2[9u, 0u] = m_arrMembersData[22u, m_index];
						m_Owner = new SPGroup(m_web, null, null, null, array2, 0u, (int)m_arrMembersData[19u, m_index], m_groupCollectionType, SPGroupCollection.GroupFields.MaxGroupDescription);
					}
					else
					{
						m_Owner = new SPGroup(m_web, null, null, null, null, 0u, (int)m_arrMembersData[4u, m_index], m_groupCollectionType, null);
					}
				}
			}
			return m_Owner;
		}
		set
		{
			if (!m_bDataInitialized)
			{
				InitMember();
			}
			if (m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			if (value == null)
			{
				throw new ArgumentException();
			}
			if (Owner != value)
			{
				Details["Owner"] = value.ToString();
			}
			m_Owner = value;
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			if (value is SPUser sPUser)
			{
				if (sPUser.IsDomainGroup)
				{
					throw new SPException(SPResource.GetString("GroupNoDomainGroupOwner"));
				}
				m_arrMembersData[4u, m_index] = sPUser.ID;
				m_arrMembersData[5u, m_index] = true;
				m_arrMembersData[6u, m_index] = false;
			}
			else
			{
				if (!(value is SPGroup sPGroup))
				{
					throw new SPException(SPResource.GetString("GroupNoRoleOwner"));
				}
				m_arrMembersData[4u, m_index] = sPGroup.ID;
				m_arrMembersData[5u, m_index] = false;
				m_arrMembersData[6u, m_index] = true;
			}
			m_Owner = value;
		}
	}

	internal int CurrentGroupOwnerId => m_nCurrentGroupOwnerId;

	[ClientCallable]
	public SPUserCollection Users
	{
		[ClientCallableExceptionConstraint(FixedId = "SPExcption", ErrorType = typeof(SPException), Condition = "Can not initialize group data.")]
		get
		{
			if (!m_bDataInitialized)
			{
				InitMember();
			}
			if (m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			return new SPUserCollection(m_web, this, null, null, SPUserCollectionType.UCT_GroupUsers);
		}
	}

	[ClientCallable]
	public string Description
	{
		get
		{
			return (string)GetField(2u);
		}
		set
		{
			SetChangedProperty(2u, Description);
			SPGlobal.FilterNullSize(value, 512, "Description");
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			if (Description != value)
			{
				Details["Description"] = value;
			}
			SetField(2u, value);
			m_DistributionGroupNeedsPropertyUpdate = true;
		}
	}

	public string DistributionGroupEmail
	{
		get
		{
			SPIncomingEmailService value = m_web.Site.WebApplication.Farm.Services.GetValue<SPIncomingEmailService>();
			if (value.UseDirectoryManagementService && value.DistributionGroupsEnabled && !string.IsNullOrEmpty(DistributionGroupAlias) && !string.IsNullOrEmpty(value.ServerDisplayAddress))
			{
				return DistributionGroupAlias + "@" + value.ServerDisplayAddress;
			}
			return string.Empty;
		}
	}

	public string DistributionGroupAlias
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			string text = (string)GetField(25u);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return null;
		}
		private set
		{
			string text = (string.IsNullOrEmpty(value) ? null : value);
			if (value != null)
			{
				SPEmailMap.ValidateAlias(value);
			}
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			if (DistributionGroupAlias != text)
			{
				SetField(25u, text);
				Details["DistributionGroupAlias"] = text;
			}
		}
	}

	public string DistributionGroupErrorMessage
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			return (string)GetField(26u);
		}
		private set
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			SetField(26u, value);
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	[ClientCallable(Name = "Id")]
	public override int ID => (int)GetField(0u);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPDistributionGroupJobData DistributionGroupPendingJobData
	{
		get
		{
			if (DistributionGroupHasJobPending)
			{
				return new SPDistributionGroupJobData(DistributionGroupPendingJobId, DistributionGroupPendingJobType);
			}
			return null;
		}
	}

	private int Flags
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			return (int)GetField(31u);
		}
		set
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			SetField(31u, value);
		}
	}

	[ClientCallable]
	public bool OnlyAllowMembersViewMembership
	{
		get
		{
			return (Flags & 1) != 0;
		}
		set
		{
			if (OnlyAllowMembersViewMembership != value)
			{
				Details["OnlyAllowMembersViewMembership"] = Convert.ToString(value);
				Flags = SetBit(Flags, 1, value);
			}
		}
	}

	[ClientCallable]
	public bool AllowMembersEditMembership
	{
		get
		{
			return (Flags & 2) != 0;
		}
		set
		{
			if (AllowMembersEditMembership != value)
			{
				Details["AllowMembersEditMembership"] = Convert.ToString(value);
				Flags = SetBit(Flags, 2, value);
			}
		}
	}

	[ClientCallable]
	public bool AllowRequestToJoinLeave
	{
		get
		{
			return (Flags & 4) != 0;
		}
		set
		{
			if (AllowRequestToJoinLeave != value)
			{
				Details["AllowRequestToJoinLeave"] = Convert.ToString(value);
				Flags = SetBit(Flags, 4, value);
			}
		}
	}

	[ClientCallable]
	public bool AutoAcceptRequestToJoinLeave
	{
		get
		{
			if (!AllowRequestToJoinLeave)
			{
				return false;
			}
			return (Flags & 8) != 0;
		}
		set
		{
			if (AutoAcceptRequestToJoinLeave != value)
			{
				Details["AutoAcceptRequestToJoinLeave"] = Convert.ToString(value);
				Flags = SetBit(Flags, 8, value);
			}
		}
	}

	[ClientCallable]
	public string RequestToJoinLeaveEmailSetting
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			return (string)GetField(30u);
		}
		set
		{
			SPGlobal.FilterSize(value, 255, "RequestToJoinLeaveEmailSetting");
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			if (RequestToJoinLeaveEmailSetting != value)
			{
				Details["RequestToJoinLeaveEmailSetting"] = value;
				SetField(30u, value);
			}
		}
	}

	internal bool Hidden
	{
		get
		{
			return (Flags & 0x10) != 0;
		}
		set
		{
			if (Hidden != value)
			{
				Details["Hidden"] = Convert.ToString(value);
				Flags = SetBit(Flags, 16, value);
			}
		}
	}

	private SPDistributionGroupStatus DistributionGroupStatus
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			object field = GetField(27u);
			if (field == null)
			{
				return SPDistributionGroupStatus.None;
			}
			return (SPDistributionGroupStatus)field;
		}
		set
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			SetField(27u, value);
		}
	}

	private bool DistributionGroupIsDirty
	{
		get
		{
			return (DistributionGroupStatus & SPDistributionGroupStatus.Dirty) != 0;
		}
		set
		{
			DistributionGroupStatus = (SPDistributionGroupStatus)SetBit((int)DistributionGroupStatus, 2, value);
		}
	}

	internal bool DistributionGroupHasJobPending
	{
		get
		{
			return (DistributionGroupStatus & SPDistributionGroupStatus.Pending) != 0;
		}
		set
		{
			if (value != DistributionGroupHasJobPending)
			{
				DistributionGroupStatus = (SPDistributionGroupStatus)SetBit((int)DistributionGroupStatus, 1, value);
				if (value)
				{
					new SPEmailMap().PutPendingDistributionGroup(this);
				}
				else
				{
					new SPEmailMap().DropPendingDistributionGroup(this);
				}
			}
		}
	}

	private int DistributionGroupPendingJobId
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			object field = GetField(28u);
			if (field == null)
			{
				return 0;
			}
			return (int)field;
		}
		set
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			SetField(28u, value);
		}
	}

	private SPDistributionGroupJobType DistributionGroupPendingJobType
	{
		get
		{
			if ((DistributionGroupStatus & SPDistributionGroupStatus.PendingJobIsRename) != SPDistributionGroupStatus.None)
			{
				return SPDistributionGroupJobType.Rename;
			}
			return SPDistributionGroupJobType.Create;
		}
		set
		{
			DistributionGroupStatus = (SPDistributionGroupStatus)SetBit((int)DistributionGroupStatus, 4, value == SPDistributionGroupJobType.Rename);
		}
	}

	internal string DistributionGroupArchives
	{
		get
		{
			EnsureInitMember(SPGroupCollection.GroupFields.Max);
			return GetField(29u) as string;
		}
		private set
		{
			if (!(value == DistributionGroupArchives))
			{
				EnsureInitMember(SPGroupCollection.GroupFields.Max);
				SetField(29u, value);
				m_DistributionGroupNeedsMemberResync = true;
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool CanCurrentUserViewMembership
	{
		get
		{
			EnsureMembershipSecurityInited();
			return m_bCanCurrentUserViewMembership;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool CanCurrentUserEditMembership
	{
		get
		{
			EnsureMembershipSecurityInited();
			return m_bCanCurrentUserEditMembership;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool CanCurrentUserManageGroup
	{
		get
		{
			EnsureMembershipSecurityInited();
			return m_bCanCurrentUserManageGroup;
		}
	}

	public bool ContainsCurrentUser
	{
		get
		{
			EnsureMembershipSecurityInited();
			return m_bIsCurrentUserInMembership;
		}
	}

	public bool ExplicitlyContainsCurrentUser
	{
		get
		{
			EnsureMembershipSecurityInited();
			return m_bIsCurrentUserInDirectMembership;
		}
	}

	internal string OwnerEmail
	{
		get
		{
			if (m_ownerEmail == null)
			{
				if (Owner is SPUser sPUser)
				{
					m_ownerEmail = sPUser.Email;
				}
				else if (Owner is SPGroup sPGroup)
				{
					m_ownerEmail = sPGroup.DistributionGroupEmail;
				}
				if (m_ownerEmail == null)
				{
					m_ownerEmail = string.Empty;
				}
			}
			return m_ownerEmail;
		}
	}

	internal SPGroup(SPWeb web, SPSecurableObject scope, SPUser user, string GroupName, object[,] arrGroupsData, uint index, int iByParamId, SPGroupCollectionType groupCollectionType)
		: this(web, scope, user, GroupName, arrGroupsData, index, iByParamId, groupCollectionType, null)
	{
	}

	internal SPGroup(SPWeb web, SPSecurableObject scope, SPUser user, string GroupName, object[,] arrGroupsData, uint index, int iByParamId, SPGroupCollectionType groupCollectionType, SPGroupCollection.GroupFields? maxFieldIndex)
		: base(web, scope, arrGroupsData, index)
	{
		m_user = user;
		SPGlobal.FilterSize(GroupName, 255, "GroupName");
		m_strInternalGroupName = GroupName;
		m_Owner = null;
		if (iByParamId != 0)
		{
			m_strByParamID = iByParamId.ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			m_strByParamID = null;
		}
		m_groupCollectionType = groupCollectionType;
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		m_nCurrentGroupOwnerId = (int)m_arrMembersData[4u, m_index];
		if (maxFieldIndex.HasValue && (iByParamId == 0 || maxFieldIndex.Value < SPGroupCollection.GroupFields.MaxGroupDescription))
		{
			ULS.SendTraceTag(1622735u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The group id is not available or the maxFieldIndex value {0} is out of range.", maxFieldIndex.Value);
			throw SPUtility.GetStandardArgumentException("maxFieldIndex");
		}
		m_maxFieldIndex = maxFieldIndex;
	}

	internal void GetXml(XmlTextWriter w)
	{
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		if (m_arrMembersData == null)
		{
			throw new ArgumentException();
		}
		w.WriteStartElement("Group");
		for (uint num = 0u; num < 10; num++)
		{
			string localName = Convert.ToString((SPGroupCollection.GroupFields)num);
			string text = "";
			SPGroupCollection.GroupFields groupFields = (SPGroupCollection.GroupFields)num;
			if (groupFields != SPGroupCollection.GroupFields.SiteWebID && groupFields != SPGroupCollection.GroupFields.OwnerGlobal && groupFields != SPGroupCollection.GroupFields.Type && groupFields != SPGroupCollection.GroupFields.Global && groupFields != SPGroupCollection.GroupFields.SiteID)
			{
				text = Convert.ToString(m_arrMembersData[num, m_index]);
				w.WriteAttributeString(localName, text);
			}
		}
		w.WriteEndElement();
	}

	internal static void WriteGroupXml(XmlTextWriter w, int id, string name, string description, int ownerId, bool ownerIsUser)
	{
		w.WriteStartElement("Group");
		w.WriteAttributeString("ID", id.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Name", name);
		w.WriteAttributeString("Description", description);
		w.WriteAttributeString("OwnerID", ownerId.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("OwnerIsUser", ownerIsUser.ToString());
		w.WriteEndElement();
	}

	private void AppendList(StringBuilder sb, SPList list)
	{
		sb.Append(list.ParentWeb.ID.ToString("N"));
		sb.Append(',');
		sb.Append(list.ID.ToString("N"));
		sb.Append(";");
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public void SetDistributionGroupArchives(ReadOnlyCollection<SPList> lists, SPWeb filterWeb)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (filterWeb != null)
		{
			foreach (SPList distributionGroupArchive in GetDistributionGroupArchives(null))
			{
				if (distributionGroupArchive.ParentWeb.ID != filterWeb.ID)
				{
					AppendList(stringBuilder, distributionGroupArchive);
				}
			}
		}
		foreach (SPList list in lists)
		{
			AppendList(stringBuilder, list);
		}
		DistributionGroupArchives = stringBuilder.ToString();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public ReadOnlyCollection<SPList> GetDistributionGroupArchives(SPWeb filterWeb)
	{
		List<SPList> list = new List<SPList>();
		string distributionGroupArchives = DistributionGroupArchives;
		if (!string.IsNullOrEmpty(distributionGroupArchives))
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				for (int i = 0; i < distributionGroupArchives.Length; i += 66)
				{
					Guid guid = new Guid(distributionGroupArchives.Substring(i, 32));
					Guid uniqueID = new Guid(distributionGroupArchives.Substring(i + 33, 32));
					if (filterWeb == null)
					{
						try
						{
							if (guid == m_web.ID)
							{
								list.Add(m_web.Lists[uniqueID]);
							}
							else
							{
								list.Add(base.ParentWeb.Site.AllWebs[guid].Lists[uniqueID]);
							}
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
					else if (filterWeb.ID == guid)
					{
						list.Add(filterWeb.Lists[uniqueID]);
					}
				}
			}
		}
		return new ReadOnlyCollection<SPList>(list);
	}

	internal bool HasArchiveListsOnOtherWebs(SPWeb thisWeb)
	{
		Guid iD = thisWeb.ID;
		string distributionGroupArchives = DistributionGroupArchives;
		if (!string.IsNullOrEmpty(distributionGroupArchives))
		{
			for (int i = 0; i < distributionGroupArchives.Length; i += 66)
			{
				Guid guid = new Guid(distributionGroupArchives.Substring(i, 32));
				if (guid != iD)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void EnsureMembershipSecurityInited()
	{
		if (!m_bMembershipSecuirtyInited)
		{
			m_web.Request.GetCurrentUserPermissionOnGroup(m_web.Url, ID, out m_bCanCurrentUserViewMembership, out m_bCanCurrentUserEditMembership, out m_bCanCurrentUserManageGroup, out m_bIsCurrentUserInMembership, out m_bIsCurrentUserInDirectMembership);
			m_bMembershipSecuirtyInited = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Name;
	}

	[ClientCallableExceptionConstraint(FixedId = "DistributionException", ErrorType = typeof(SPDistributionGroupException), Condition = "Distribution group member resync or properties update fails.")]
	[ClientCallable]
	public void Update()
	{
		SPIncomingEmailService value = m_web.Site.WebApplication.Farm.Services.GetValue<SPIncomingEmailService>();
		if (Details.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Update", Name, Details);
		}
		try
		{
			m_web.Request.UpdateGroup(m_web.Url, ID, Name, Description, (int)m_arrMembersData[4u, m_index], (bool)m_arrMembersData[5u, m_index], CurrentGroupOwnerId, DistributionGroupAlias, value.ServerDisplayAddress, DistributionGroupErrorMessage, (int)DistributionGroupStatus, DistributionGroupPendingJobId, DistributionGroupArchives, RequestToJoinLeaveEmailSetting, Flags);
			if (SPAuditLog.Enabled && m_ChangedValues != null)
			{
				SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
				sharePointAuditRecord.Operation = SharePointAuditOperation.GroupUpdated.ToString();
				sharePointAuditRecord.ItemType = ItemType.Site.ToString();
				SPSite site = m_web.Site;
				if (site != null)
				{
					sharePointAuditRecord.ObjectId = site.Url.ToString();
					sharePointAuditRecord.Site = site.SiteId;
				}
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				list.Add(new ModifiedProperty
				{
					Name = "Name",
					NewValue = Name
				});
				sharePointAuditRecord.ModifiedProperties = list;
				Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
				if (!SPKillSwitch.IsActivated(AuditAddingWebTemplateIdKillSwitch, "2017/09/12", "AuditAddingWebTemplateIdKillSwitch"))
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, m_web.WebTemplateId.ToString()));
				}
				if (site != null)
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, site.ContentDatabaseId.ToString()));
				}
				SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
			}
		}
		catch (Exception)
		{
			m_bDataInitialized = false;
			throw;
		}
		m_web.InvalidatePermsCollections();
		m_nCurrentGroupOwnerId = (int)m_arrMembersData[4u, m_index];
		m_bMembershipSecuirtyInited = false;
		try
		{
			if (m_DistributionGroupNeedsMemberResync)
			{
				m_DistributionGroupNeedsMemberResync = false;
				if (!string.IsNullOrEmpty(DistributionGroupAlias))
				{
					ResynchronizeDistributionGroup();
				}
			}
			if (m_DistributionGroupNeedsPropertyUpdate)
			{
				m_DistributionGroupNeedsPropertyUpdate = false;
				if (!string.IsNullOrEmpty(DistributionGroupAlias))
				{
					UpdateDistributionGroupProperties();
				}
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDLException(e);
			throw;
		}
	}

	public void AddUser(SPUser user)
	{
		if (user.IsShareByLinkGuestUser || (!SPKillSwitch.IsActivated(new Guid("236EB867-D779-45E6-88A7-527D2F7E3B5E"), "3/19/2018", "SPGroup.AddUser Perf improvement for Sharing") && (user.IsEmailAuthenticationGuestUser || user.IsSharingLinkClaim)))
		{
			Users.AddUser(user);
		}
		else
		{
			AddUser(user.LoginName, user.Email, user.Name, user.Notes);
		}
	}

	public void AddUser(string loginName, string email, string name, string notes)
	{
		Users.Add(loginName, email, name, notes);
	}

	public void RemoveUser(SPUser user)
	{
		Users.RemoveByID(user.ID);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected override void InitMember()
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		SPRequest sPRequest = null;
		string url = m_web.Url;
		sPRequest = m_web.Request;
		if (m_strByParamID != null)
		{
			sPRequest.GetGroupsDataAsSafeArray(url, 4u, m_strByParamID, 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		else
		{
			sPRequest.GetGroupsDataAsSafeArray(url, 3u, m_strInternalGroupName, 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		m_arrMembersData = (object[,])pvarDataSet;
		m_index = 0u;
		m_bDataInitialized = true;
		if (m_arrMembersData == null)
		{
			m_bDataInitialized = false;
			SPException ex = new SPException(SPResource.GetString("CannotFindGroup"));
			ULS.SendTraceTag(947284324u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not initialize group data from {0}: {1}", url, ex.ToString());
			throw ex;
		}
		m_nCurrentGroupOwnerId = (int)m_arrMembersData[4u, m_index];
	}

	private void EnsureInitMember(SPGroupCollection.GroupFields fieldIndex)
	{
		if (m_maxFieldIndex.HasValue && fieldIndex > m_maxFieldIndex.Value)
		{
			InitMember();
			m_maxFieldIndex = null;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void CreateDistributionGroup(string dlAlias)
	{
		try
		{
			if (!string.IsNullOrEmpty(DistributionGroupAlias))
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLExistsError"));
			}
			if (string.IsNullOrEmpty(dlAlias))
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLNeedsAliasError"));
			}
			if (dlAlias.Length > 128)
			{
				throw new SPDistributionGroupException(SPResource.GetString("AliasTooLong", dlAlias, 128));
			}
			try
			{
				int jobId;
				SPDirectoryResult sPDirectoryResult = CreateDMS(dlAlias, Name, string.IsNullOrEmpty(Description) ? "-" : Description, UserNames(Users), base.ParentWeb.CurrentUser.Email, "-", out jobId);
				switch (sPDirectoryResult.ReturnCode)
				{
				case SPDirectoryReturnCode.Okay:
					DistributionGroupAlias = dlAlias;
					RefreshMembersDMS(DistributionGroupAlias, Users);
					break;
				case SPDirectoryReturnCode.Pending:
					DistributionGroupAlias = dlAlias;
					DistributionGroupHasJobPending = true;
					DistributionGroupPendingJobId = jobId;
					DistributionGroupPendingJobType = SPDistributionGroupJobType.Create;
					DistributionGroupIsDirty = true;
					break;
				default:
					throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
				}
			}
			finally
			{
				Update();
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDLException(e);
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RenameDistributionGroup(string newAlias)
	{
		try
		{
			if (DistributionGroupHasJobPending)
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLPendingError"));
			}
			if (string.IsNullOrEmpty(newAlias))
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLNeedsAliasError"));
			}
			if (newAlias.Length > 128)
			{
				throw new SPDistributionGroupException(SPResource.GetString("AliasTooLong", newAlias, 128));
			}
			int jobId;
			SPDirectoryResult sPDirectoryResult = RenameDMS(DistributionGroupAlias, newAlias, base.ParentWeb.CurrentUser.Email, "-", out jobId);
			switch (sPDirectoryResult.ReturnCode)
			{
			case SPDirectoryReturnCode.Okay:
				DistributionGroupAlias = newAlias;
				break;
			case SPDirectoryReturnCode.Pending:
				DistributionGroupAlias = newAlias;
				DistributionGroupHasJobPending = true;
				DistributionGroupPendingJobId = jobId;
				DistributionGroupPendingJobType = SPDistributionGroupJobType.Rename;
				break;
			default:
				throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDLException(e);
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void DeleteDistributionGroup()
	{
		try
		{
			try
			{
				SPDirectoryResult sPDirectoryResult = DeleteDMS(DistributionGroupAlias, base.ParentWeb.CurrentUser.Email);
				if (sPDirectoryResult.ReturnCode == SPDirectoryReturnCode.Error)
				{
					throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
				}
			}
			catch
			{
				new SPEmailMap().PutDistributionGroupToDelete(DistributionGroupAlias);
				throw;
			}
			finally
			{
				DistributionGroupAlias = null;
				Update();
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDLException(e);
			throw;
		}
	}

	public void ResynchronizeDistributionGroup()
	{
		try
		{
			if (DirtyDLIfPending())
			{
				return;
			}
			SPDirectoryResult sPDirectoryResult = RefreshMembersDMS(DistributionGroupAlias, Users);
			if (sPDirectoryResult.ReturnCode == SPDirectoryReturnCode.Error)
			{
				throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
			}
			foreach (SPList distributionGroupArchive in GetDistributionGroupArchives(null))
			{
				string emailAlias = distributionGroupArchive.EmailAlias;
				if (!string.IsNullOrEmpty(emailAlias))
				{
					sPDirectoryResult = AddMemberListDMS(DistributionGroupAlias, distributionGroupArchive.EmailAlias);
					if (sPDirectoryResult.ReturnCode == SPDirectoryReturnCode.Error)
					{
						throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
					}
				}
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDLException(e);
			throw;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void UpdateDistributionGroupStatus()
	{
		int distributionGroupPendingJobId = DistributionGroupPendingJobId;
		if (!DistributionGroupHasJobPending || distributionGroupPendingJobId == 0)
		{
			return;
		}
		string oldAlias;
		SPDirectoryResult sPDirectoryResult = UpdateStatusDMS(distributionGroupPendingJobId, out oldAlias);
		switch (sPDirectoryResult.ReturnCode)
		{
		default:
			return;
		case SPDirectoryReturnCode.Error:
			DistributionGroupErrorMessage = sPDirectoryResult.ErrorMessage;
			switch (DistributionGroupPendingJobType)
			{
			case SPDistributionGroupJobType.Create:
				DistributionGroupAlias = null;
				DistributionGroupIsDirty = false;
				break;
			case SPDistributionGroupJobType.Rename:
				if (!string.IsNullOrEmpty(oldAlias))
				{
					DistributionGroupAlias = oldAlias;
				}
				break;
			case SPDistributionGroupJobType.Modify:
				DistributionGroupIsDirty = false;
				break;
			}
			break;
		case SPDirectoryReturnCode.Okay:
			break;
		}
		try
		{
			DistributionGroupHasJobPending = false;
			DistributionGroupPendingJobId = 0;
			if (DistributionGroupIsDirty)
			{
				DistributionGroupIsDirty = false;
				ResynchronizeDistributionGroup();
			}
		}
		finally
		{
			Update();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void ClearDistributionGroupErrorMessage()
	{
		DistributionGroupErrorMessage = null;
	}

	internal void UpdateDistributionGroupProperties()
	{
		if (!DirtyDLIfPending())
		{
			int jobId;
			SPDirectoryResult sPDirectoryResult = ChangeDMS(DistributionGroupAlias, Name, Description, base.ParentWeb.CurrentUser.Email, out jobId);
			if (sPDirectoryResult.ReturnCode == SPDirectoryReturnCode.Error)
			{
				throw new SPDistributionGroupException(sPDirectoryResult.ErrorMessage);
			}
			if (sPDirectoryResult.ReturnCode == SPDirectoryReturnCode.Pending)
			{
				DistributionGroupHasJobPending = true;
				DistributionGroupPendingJobId = jobId;
				DistributionGroupPendingJobType = SPDistributionGroupJobType.Modify;
			}
		}
	}

	private void TryAddModifiedProperty(string name, uint property, List<ModifiedProperty> modifiedProperties)
	{
		if (m_ChangedValues.ContainsKey(property))
		{
			ModifiedProperty modifiedProperty = new ModifiedProperty();
			modifiedProperty.Name = name;
			modifiedProperty.NewValue = (string)GetField(property);
			modifiedProperty.OldValue = m_ChangedValues[property];
			modifiedProperties.Add(modifiedProperty);
		}
	}

	private void SetChangedProperty(uint propertyId, string value)
	{
		if (m_ChangedValues == null)
		{
			m_ChangedValues = new Dictionary<uint, string>();
		}
		if (!m_ChangedValues.ContainsKey(propertyId))
		{
			m_ChangedValues[propertyId] = value;
		}
	}

	private bool DirtyDLIfPending()
	{
		if (DistributionGroupHasJobPending)
		{
			DistributionGroupIsDirty = true;
			return true;
		}
		return false;
	}

	private static int SetBit(int bitField, int mask, bool newValue)
	{
		if (newValue)
		{
			return bitField | mask;
		}
		return bitField & ~mask;
	}

	private static void WrapExceptionWithDLException(Exception e)
	{
		if (!(e is SPDistributionGroupException))
		{
			throw new SPDistributionGroupException(SPResource.GetString("DLExceptionWrapper", e.Message), e);
		}
	}

	private static SPDirectoryResult CreateDMS(string dlAlias, string friendlyName, string description, string[] members, string requestor, string justification, out int jobId)
	{
		try
		{
			DistributionGroupFlags flags = (GetEmailService().DLsRequireAuthenticatedSenders ? DistributionGroupFlags.OnlyAllowAuthenticatedEmail : DistributionGroupFlags.None);
			using (SecurityContext.RevertToSelf())
			{
				RequestResponse requestResponse = GetDirectoryService().CreateDistributionGroup(dlAlias, friendlyName, description, null, GenerateRequestInfo(requestor, justification), flags);
				jobId = requestResponse.JobID;
				return TranslateDirectoryStatus(requestResponse.JobStatus);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static SPDirectoryResult RenameDMS(string oldAlias, string newAlias, string requestor, string justification, out int jobId)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				RequestResponse requestResponse = GetDirectoryService().RenameDistributionGroup(oldAlias, newAlias, GenerateRequestInfo(requestor, justification));
				jobId = requestResponse.JobID;
				return TranslateDirectoryStatus(requestResponse.JobStatus);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static SPDirectoryResult ChangeDMS(string dlAlias, string newFriendlyName, string newDescription, string requestor, out int jobId)
	{
		try
		{
			DistributionGroupFlags flags = (GetEmailService().DLsRequireAuthenticatedSenders ? DistributionGroupFlags.OnlyAllowAuthenticatedEmail : DistributionGroupFlags.None);
			using (SecurityContext.RevertToSelf())
			{
				RequestResponse requestResponse = GetDirectoryService().ModifyDistributionGroup(dlAlias, newFriendlyName, newDescription, null, GenerateRequestInfo(requestor, "-"), flags);
				jobId = requestResponse.JobID;
				return TranslateDirectoryStatus(requestResponse.JobStatus);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	internal static SPDirectoryResult DeleteDMS(string dlAlias, string requestor)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				RequestResponse requestResponse = GetDirectoryService().DeleteDistributionGroup(dlAlias, GenerateRequestInfo(requestor, "-"));
				return TranslateDirectoryStatus(requestResponse.JobStatus);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static SPDirectoryResult RefreshMembersDMS(string dlAlias, SPUserCollection allMembers)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				RequestStatus status = GetDirectoryService().ChangeUsersMembershipInDistributionGroup(dlAlias, UserNames(allMembers), new string[0], DeleteAllCurrentMembers: true);
				return TranslateDirectoryStatus(status);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static SPDirectoryResult AddMemberListDMS(string dlAlias, string memberListAlias)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				RequestStatus status = GetDirectoryService().ChangeContactsMembershipInDistributionGroup(dlAlias, new string[1] { memberListAlias }, new string[0], DeleteAllCurrentMembers: false);
				return TranslateDirectoryStatus(status);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static SPDirectoryResult UpdateStatusDMS(int jobId, out string oldAlias)
	{
		oldAlias = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				RequestResponse jobStatus = GetDirectoryService().GetJobStatus(jobId);
				oldAlias = jobStatus.Alias;
				return TranslateDirectoryStatus(jobStatus.JobStatus);
			}
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static void WrapExceptionWithDMSException(Exception e)
	{
		if (!(e is SPDistributionGroupException))
		{
			throw new SPDistributionGroupException(SPResource.GetString("DMSExceptionWrapper", e.Message), e);
		}
	}

	private static string[] UserNames(SPUserCollection users)
	{
		try
		{
			string[] array = new string[users.Count];
			int num = 0;
			foreach (SPUser user in users)
			{
				array[num++] = user.LoginName;
			}
			return array;
		}
		catch (Exception e)
		{
			WrapExceptionWithDMSException(e);
			throw;
		}
	}

	private static RequestInfo GenerateRequestInfo(string requestor, string justification)
	{
		RequestInfo requestInfo = new RequestInfo();
		requestInfo.RequestorEmail = requestor;
		requestInfo.Justification = justification;
		requestInfo.RequestId = Guid.NewGuid();
		return requestInfo;
	}

	private static SPDirectoryResult TranslateDirectoryStatus(RequestStatus status)
	{
		return status switch
		{
			RequestStatus.Success => new SPDirectoryResult(SPDirectoryReturnCode.Okay, null), 
			RequestStatus.PendingApproval => new SPDirectoryResult(SPDirectoryReturnCode.Pending, null), 
			RequestStatus.ApprovalDenied => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSApprovalDeniedError"))), 
			RequestStatus.DuplicateAlias => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSDuplicateAliasError"))), 
			RequestStatus.InvalidArgument => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSInvalidArgumentError"))), 
			RequestStatus.ServiceNotConfigured => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSServiceNotConfiguredError"))), 
			RequestStatus.AccessDenied => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSAccessDeniedError"))), 
			RequestStatus.ServerUnavailable => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSServiceUnavailableError"))), 
			RequestStatus.ObjectNotFound => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", SPResource.GetString("DMSObjectNotFoundError"))), 
			_ => new SPDirectoryResult(SPDirectoryReturnCode.Error, SPResource.GetString("DMSUnknownError")), 
		};
	}

	private static SPIncomingEmailService GetEmailService()
	{
		return SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
	}

	private static SPDirectoryManagementProxy GetDirectoryService()
	{
		SPIncomingEmailService emailService = GetEmailService();
		if (!emailService.UseDirectoryManagementService || !emailService.DistributionGroupsEnabled)
		{
			throw new SPDistributionGroupException(SPResource.GetString("DLsNotSupported"));
		}
		return emailService.DirectoryManagementService;
	}
}
