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

namespace Microsoft.SharePoint
{
	// Token: 0x020014A4 RID: 5284
	[ClientCallableType(Name = "Group", ServerTypeId = "{e54ad5f1-ce4e-453b-b7f7-aea6556c9c40}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/sitegroups({groupid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPGroup : SPPrincipal
	{
		// Token: 0x0600D617 RID: 54807 RVA: 0x0054A4CC File Offset: 0x005486CC
		internal SPGroup(SPWeb web, SPSecurableObject scope, SPUser user, string GroupName, object[,] arrGroupsData, uint index, int iByParamId, SPGroupCollectionType groupCollectionType)
			: this(web, scope, user, GroupName, arrGroupsData, index, iByParamId, groupCollectionType, null)
		{
		}

		// Token: 0x0600D618 RID: 54808 RVA: 0x0054A4FC File Offset: 0x005486FC
		internal SPGroup(SPWeb web, SPSecurableObject scope, SPUser user, string GroupName, object[,] arrGroupsData, uint index, int iByParamId, SPGroupCollectionType groupCollectionType, SPGroupCollection.GroupFields? maxFieldIndex)
			: base(web, scope, arrGroupsData, index)
		{
			this.m_user = user;
			SPGlobal.FilterSize(GroupName, 255, "GroupName");
			this.m_strInternalGroupName = GroupName;
			this.m_Owner = null;
			if (iByParamId != 0)
			{
				this.m_strByParamID = iByParamId.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				this.m_strByParamID = null;
			}
			this.m_groupCollectionType = groupCollectionType;
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			this.m_nCurrentGroupOwnerId = (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)];
			if (maxFieldIndex != null && (iByParamId == 0 || maxFieldIndex.Value < SPGroupCollection.GroupFields.MaxGroupDescription))
			{
				ULS.SendTraceTag(1622735U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The group id is not available or the maxFieldIndex value {0} is out of range.", new object[] { maxFieldIndex.Value });
				throw SPUtility.GetStandardArgumentException("maxFieldIndex");
			}
			this.m_maxFieldIndex = maxFieldIndex;
		}

		// Token: 0x17004173 RID: 16755
		// (get) Token: 0x0600D619 RID: 54809 RVA: 0x0054A610 File Offset: 0x00548810
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x17004174 RID: 16756
		// (get) Token: 0x0600D61A RID: 54810 RVA: 0x0054A61D File Offset: 0x0054881D
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetGroupCanonicalId(this);
			}
		}

		// Token: 0x17004175 RID: 16757
		// (get) Token: 0x0600D61B RID: 54811 RVA: 0x0054A625 File Offset: 0x00548825
		internal override SPPrincipalType PrincipalType
		{
			get
			{
				return SPPrincipalType.SharePointGroup;
			}
		}

		// Token: 0x17004176 RID: 16758
		// (get) Token: 0x0600D61C RID: 54812 RVA: 0x0054A628 File Offset: 0x00548828
		// (set) Token: 0x0600D61D RID: 54813 RVA: 0x0054A638 File Offset: 0x00548838
		public override string Name
		{
			get
			{
				return (string)base.GetField(1U);
			}
			set
			{
				if (this.Name == SPConstants.FarmAdministratorsGroupId)
				{
					throw new ArgumentException(SPResource.GetString("CannotDeleteSharePointAdministratorsSiteGroup", new object[0]));
				}
				this.SetChangedProperty(1U, this.Name);
				SPGlobal.FilterBlankSize(value, 255, "Name");
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				if (this.Name != value)
				{
					this.Details["Name"] = value;
				}
				base.SetField(1U, value);
				this.m_DistributionGroupNeedsPropertyUpdate = true;
			}
		}

		// Token: 0x17004177 RID: 16759
		// (get) Token: 0x0600D61E RID: 54814 RVA: 0x0054A6C0 File Offset: 0x005488C0
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
		public override string LoginName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17004178 RID: 16760
		// (get) Token: 0x0600D61F RID: 54815 RVA: 0x0054A6C8 File Offset: 0x005488C8
		// (set) Token: 0x0600D620 RID: 54816 RVA: 0x0054A6D5 File Offset: 0x005488D5
		[ClientCallable(Name = "Owner")]
		internal SPPrincipal Owner_Client
		{
			get
			{
				return this.Owner as SPPrincipal;
			}
			set
			{
				this.Owner = value;
			}
		}

		// Token: 0x17004179 RID: 16761
		// (get) Token: 0x0600D621 RID: 54817 RVA: 0x0054A6E0 File Offset: 0x005488E0
		[ClientCallable(Name = "OwnerTitle")]
		internal string OwnerTitle
		{
			get
			{
				SPPrincipal spprincipal = this.Owner as SPPrincipal;
				return spprincipal.Name;
			}
		}

		// Token: 0x1700417A RID: 16762
		// (get) Token: 0x0600D622 RID: 54818 RVA: 0x0054A700 File Offset: 0x00548900
		// (set) Token: 0x0600D623 RID: 54819 RVA: 0x0054AAD0 File Offset: 0x00548CD0
		public SPMember Owner
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.InitMember();
				}
				if (this.m_arrMembersData == null)
				{
					throw new ArgumentException();
				}
				if (this.m_Owner == null)
				{
					if ((bool)this.m_arrMembersData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)])
					{
						if (this.m_arrMembersData[(int)((UIntPtr)10), (int)((UIntPtr)this.m_index)] != null)
						{
							object[,] array = new object[(int)((UIntPtr)8), 1];
							array[(int)((UIntPtr)0), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)10), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)1), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)11), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)2), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)3), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)4), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)14), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)5), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)15), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)6), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)7), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)17), (int)((UIntPtr)this.m_index)];
							this.m_Owner = new SPUser(this.m_web, null, null, array, 0U, 0, null, null, SPUserCollectionType.UCT_SiteUsers);
						}
						else
						{
							this.m_Owner = new SPUser(this.m_web, null, null, null, 0U, (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)], null, null, SPUserCollectionType.UCT_SiteUsers);
						}
					}
					else
					{
						if (!(bool)this.m_arrMembersData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_index)])
						{
							throw new ArgumentException();
						}
						if (this.m_arrMembersData[(int)((UIntPtr)19), (int)((UIntPtr)this.m_index)] != null)
						{
							object[,] array2 = new object[(int)((UIntPtr)32), 1];
							array2[(int)((UIntPtr)0), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)19), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)1), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)20), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)2), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)21), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)3), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)22), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)4), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)23), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)5), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)24), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)6), (int)((UIntPtr)0)] = !(bool)this.m_arrMembersData[(int)((UIntPtr)24), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)7), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)8), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)8), (int)((UIntPtr)this.m_index)];
							array2[(int)((UIntPtr)9), (int)((UIntPtr)0)] = this.m_arrMembersData[(int)((UIntPtr)22), (int)((UIntPtr)this.m_index)];
							this.m_Owner = new SPGroup(this.m_web, null, null, null, array2, 0U, (int)this.m_arrMembersData[(int)((UIntPtr)19), (int)((UIntPtr)this.m_index)], this.m_groupCollectionType, new SPGroupCollection.GroupFields?(SPGroupCollection.GroupFields.MaxGroupDescription));
						}
						else
						{
							this.m_Owner = new SPGroup(this.m_web, null, null, null, null, 0U, (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)], this.m_groupCollectionType, null);
						}
					}
				}
				return this.m_Owner;
			}
			set
			{
				if (!this.m_bDataInitialized)
				{
					this.InitMember();
				}
				if (this.m_arrMembersData == null)
				{
					throw new ArgumentException();
				}
				if (value == null)
				{
					throw new ArgumentException();
				}
				if (this.Owner != value)
				{
					this.Details["Owner"] = value.ToString();
				}
				this.m_Owner = value;
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				SPUser spuser = value as SPUser;
				if (spuser != null)
				{
					if (spuser.IsDomainGroup)
					{
						throw new SPException(SPResource.GetString("GroupNoDomainGroupOwner", new object[0]));
					}
					this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)] = spuser.ID;
					this.m_arrMembersData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)] = true;
					this.m_arrMembersData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_index)] = false;
				}
				else
				{
					SPGroup spgroup = value as SPGroup;
					if (spgroup == null)
					{
						throw new SPException(SPResource.GetString("GroupNoRoleOwner", new object[0]));
					}
					this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)] = spgroup.ID;
					this.m_arrMembersData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)] = false;
					this.m_arrMembersData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_index)] = true;
				}
				this.m_Owner = value;
			}
		}

		// Token: 0x1700417B RID: 16763
		// (get) Token: 0x0600D624 RID: 54820 RVA: 0x0054AC29 File Offset: 0x00548E29
		internal int CurrentGroupOwnerId
		{
			get
			{
				return this.m_nCurrentGroupOwnerId;
			}
		}

		// Token: 0x1700417C RID: 16764
		// (get) Token: 0x0600D625 RID: 54821 RVA: 0x0054AC31 File Offset: 0x00548E31
		[ClientCallable]
		public SPUserCollection Users
		{
			[ClientCallableExceptionConstraint(FixedId = "SPExcption", ErrorType = typeof(SPException), Condition = "Can not initialize group data.")]
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.InitMember();
				}
				if (this.m_arrMembersData == null)
				{
					throw new ArgumentException();
				}
				return new SPUserCollection(this.m_web, this, null, null, SPUserCollectionType.UCT_GroupUsers);
			}
		}

		// Token: 0x1700417D RID: 16765
		// (get) Token: 0x0600D626 RID: 54822 RVA: 0x0054AC5E File Offset: 0x00548E5E
		// (set) Token: 0x0600D627 RID: 54823 RVA: 0x0054AC6C File Offset: 0x00548E6C
		[ClientCallable]
		public string Description
		{
			get
			{
				return (string)base.GetField(2U);
			}
			set
			{
				this.SetChangedProperty(2U, this.Description);
				SPGlobal.FilterNullSize(value, 512, "Description");
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				if (this.Description != value)
				{
					this.Details["Description"] = value;
				}
				base.SetField(2U, value);
				this.m_DistributionGroupNeedsPropertyUpdate = true;
			}
		}

		// Token: 0x1700417E RID: 16766
		// (get) Token: 0x0600D628 RID: 54824 RVA: 0x0054ACCC File Offset: 0x00548ECC
		public string DistributionGroupEmail
		{
			get
			{
				SPIncomingEmailService value = this.m_web.Site.WebApplication.Farm.Services.GetValue<SPIncomingEmailService>();
				bool flag = value.UseDirectoryManagementService && value.DistributionGroupsEnabled;
				if (flag && !string.IsNullOrEmpty(this.DistributionGroupAlias) && !string.IsNullOrEmpty(value.ServerDisplayAddress))
				{
					return this.DistributionGroupAlias + "@" + value.ServerDisplayAddress;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700417F RID: 16767
		// (get) Token: 0x0600D629 RID: 54825 RVA: 0x0054AD44 File Offset: 0x00548F44
		// (set) Token: 0x0600D62A RID: 54826 RVA: 0x0054AD74 File Offset: 0x00548F74
		public string DistributionGroupAlias
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				string text = (string)base.GetField(25U);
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
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				if (this.DistributionGroupAlias != text)
				{
					base.SetField(25U, text);
					this.Details["DistributionGroupAlias"] = text;
				}
			}
		}

		// Token: 0x17004180 RID: 16768
		// (get) Token: 0x0600D62B RID: 54827 RVA: 0x0054ADC7 File Offset: 0x00548FC7
		// (set) Token: 0x0600D62C RID: 54828 RVA: 0x0054ADDE File Offset: 0x00548FDE
		public string DistributionGroupErrorMessage
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				return (string)base.GetField(26U);
			}
			private set
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				base.SetField(26U, value);
			}
		}

		// Token: 0x17004181 RID: 16769
		// (get) Token: 0x0600D62D RID: 54829 RVA: 0x0054ADF4 File Offset: 0x00548FF4
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600D62E RID: 54830 RVA: 0x0054AE58 File Offset: 0x00549058
		internal void GetXml(XmlTextWriter w)
		{
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			if (this.m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			w.WriteStartElement("Group");
			for (uint num = 0U; num < 10U; num += 1U)
			{
				string text = Convert.ToString((SPGroupCollection.GroupFields)num);
				SPGroupCollection.GroupFields groupFields = (SPGroupCollection.GroupFields)num;
				if (groupFields != SPGroupCollection.GroupFields.SiteWebID && groupFields != SPGroupCollection.GroupFields.OwnerGlobal && groupFields != SPGroupCollection.GroupFields.Type && groupFields != SPGroupCollection.GroupFields.Global && groupFields != SPGroupCollection.GroupFields.SiteID)
				{
					string text2 = Convert.ToString(this.m_arrMembersData[(int)((UIntPtr)num), (int)((UIntPtr)this.m_index)]);
					w.WriteAttributeString(text, text2);
				}
			}
			w.WriteEndElement();
		}

		// Token: 0x0600D62F RID: 54831 RVA: 0x0054AEEC File Offset: 0x005490EC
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

		// Token: 0x17004182 RID: 16770
		// (get) Token: 0x0600D630 RID: 54832 RVA: 0x0054AF62 File Offset: 0x00549162
		[ClientCallable(Name = "Id")]
		public override int ID
		{
			get
			{
				return (int)base.GetField(0U);
			}
		}

		// Token: 0x17004183 RID: 16771
		// (get) Token: 0x0600D631 RID: 54833 RVA: 0x0054AF70 File Offset: 0x00549170
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPDistributionGroupJobData DistributionGroupPendingJobData
		{
			get
			{
				if (this.DistributionGroupHasJobPending)
				{
					return new SPDistributionGroupJobData(this.DistributionGroupPendingJobId, this.DistributionGroupPendingJobType);
				}
				return null;
			}
		}

		// Token: 0x0600D632 RID: 54834 RVA: 0x0054AF90 File Offset: 0x00549190
		private void AppendList(StringBuilder sb, SPList list)
		{
			sb.Append(list.ParentWeb.ID.ToString("N"));
			sb.Append(',');
			sb.Append(list.ID.ToString("N"));
			sb.Append(";");
		}

		// Token: 0x0600D633 RID: 54835 RVA: 0x0054AFEC File Offset: 0x005491EC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public void SetDistributionGroupArchives(ReadOnlyCollection<SPList> lists, SPWeb filterWeb)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (filterWeb != null)
			{
				foreach (SPList splist in this.GetDistributionGroupArchives(null))
				{
					if (splist.ParentWeb.ID != filterWeb.ID)
					{
						this.AppendList(stringBuilder, splist);
					}
				}
			}
			foreach (SPList splist2 in lists)
			{
				this.AppendList(stringBuilder, splist2);
			}
			this.DistributionGroupArchives = stringBuilder.ToString();
		}

		// Token: 0x0600D634 RID: 54836 RVA: 0x0054B0A8 File Offset: 0x005492A8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public ReadOnlyCollection<SPList> GetDistributionGroupArchives(SPWeb filterWeb)
		{
			List<SPList> list = new List<SPList>();
			string distributionGroupArchives = this.DistributionGroupArchives;
			if (!string.IsNullOrEmpty(distributionGroupArchives))
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					int i = 0;
					while (i < distributionGroupArchives.Length)
					{
						Guid guid = new Guid(distributionGroupArchives.Substring(i, 32));
						Guid guid2 = new Guid(distributionGroupArchives.Substring(i + 33, 32));
						if (filterWeb == null)
						{
							try
							{
								if (guid == this.m_web.ID)
								{
									list.Add(this.m_web.Lists[guid2]);
								}
								else
								{
									list.Add(base.ParentWeb.Site.AllWebs[guid].Lists[guid2]);
								}
								goto IL_00C7;
							}
							catch (UnauthorizedAccessException)
							{
								goto IL_00C7;
							}
							goto IL_00A6;
						}
						goto IL_00A6;
						IL_00C7:
						i += 66;
						continue;
						IL_00A6:
						if (filterWeb.ID == guid)
						{
							list.Add(filterWeb.Lists[guid2]);
							goto IL_00C7;
						}
						goto IL_00C7;
					}
				}
			}
			return new ReadOnlyCollection<SPList>(list);
		}

		// Token: 0x0600D635 RID: 54837 RVA: 0x0054B1C0 File Offset: 0x005493C0
		internal bool HasArchiveListsOnOtherWebs(SPWeb thisWeb)
		{
			Guid id = thisWeb.ID;
			string distributionGroupArchives = this.DistributionGroupArchives;
			if (!string.IsNullOrEmpty(distributionGroupArchives))
			{
				for (int i = 0; i < distributionGroupArchives.Length; i += 66)
				{
					Guid guid = new Guid(distributionGroupArchives.Substring(i, 32));
					if (guid != id)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17004184 RID: 16772
		// (get) Token: 0x0600D636 RID: 54838 RVA: 0x0054B211 File Offset: 0x00549411
		// (set) Token: 0x0600D637 RID: 54839 RVA: 0x0054B228 File Offset: 0x00549428
		private int Flags
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				return (int)base.GetField(31U);
			}
			set
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				base.SetField(31U, value);
			}
		}

		// Token: 0x17004185 RID: 16773
		// (get) Token: 0x0600D638 RID: 54840 RVA: 0x0054B240 File Offset: 0x00549440
		// (set) Token: 0x0600D639 RID: 54841 RVA: 0x0054B250 File Offset: 0x00549450
		[ClientCallable]
		public bool OnlyAllowMembersViewMembership
		{
			get
			{
				return (this.Flags & 1) != 0;
			}
			set
			{
				if (this.OnlyAllowMembersViewMembership != value)
				{
					this.Details["OnlyAllowMembersViewMembership"] = Convert.ToString(value);
					this.Flags = SPGroup.SetBit(this.Flags, 1, value);
				}
			}
		}

		// Token: 0x17004186 RID: 16774
		// (get) Token: 0x0600D63A RID: 54842 RVA: 0x0054B284 File Offset: 0x00549484
		// (set) Token: 0x0600D63B RID: 54843 RVA: 0x0054B294 File Offset: 0x00549494
		[ClientCallable]
		public bool AllowMembersEditMembership
		{
			get
			{
				return (this.Flags & 2) != 0;
			}
			set
			{
				if (this.AllowMembersEditMembership != value)
				{
					this.Details["AllowMembersEditMembership"] = Convert.ToString(value);
					this.Flags = SPGroup.SetBit(this.Flags, 2, value);
				}
			}
		}

		// Token: 0x17004187 RID: 16775
		// (get) Token: 0x0600D63C RID: 54844 RVA: 0x0054B2C8 File Offset: 0x005494C8
		// (set) Token: 0x0600D63D RID: 54845 RVA: 0x0054B2D8 File Offset: 0x005494D8
		[ClientCallable]
		public bool AllowRequestToJoinLeave
		{
			get
			{
				return (this.Flags & 4) != 0;
			}
			set
			{
				if (this.AllowRequestToJoinLeave != value)
				{
					this.Details["AllowRequestToJoinLeave"] = Convert.ToString(value);
					this.Flags = SPGroup.SetBit(this.Flags, 4, value);
				}
			}
		}

		// Token: 0x17004188 RID: 16776
		// (get) Token: 0x0600D63E RID: 54846 RVA: 0x0054B30C File Offset: 0x0054950C
		// (set) Token: 0x0600D63F RID: 54847 RVA: 0x0054B326 File Offset: 0x00549526
		[ClientCallable]
		public bool AutoAcceptRequestToJoinLeave
		{
			get
			{
				return this.AllowRequestToJoinLeave && (this.Flags & 8) != 0;
			}
			set
			{
				if (this.AutoAcceptRequestToJoinLeave != value)
				{
					this.Details["AutoAcceptRequestToJoinLeave"] = Convert.ToString(value);
					this.Flags = SPGroup.SetBit(this.Flags, 8, value);
				}
			}
		}

		// Token: 0x17004189 RID: 16777
		// (get) Token: 0x0600D640 RID: 54848 RVA: 0x0054B35A File Offset: 0x0054955A
		// (set) Token: 0x0600D641 RID: 54849 RVA: 0x0054B374 File Offset: 0x00549574
		[ClientCallable]
		public string RequestToJoinLeaveEmailSetting
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				return (string)base.GetField(30U);
			}
			set
			{
				SPGlobal.FilterSize(value, 255, "RequestToJoinLeaveEmailSetting");
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				if (this.RequestToJoinLeaveEmailSetting != value)
				{
					this.Details["RequestToJoinLeaveEmailSetting"] = value;
					base.SetField(30U, value);
				}
			}
		}

		// Token: 0x1700418A RID: 16778
		// (get) Token: 0x0600D642 RID: 54850 RVA: 0x0054B3C1 File Offset: 0x005495C1
		// (set) Token: 0x0600D643 RID: 54851 RVA: 0x0054B3D2 File Offset: 0x005495D2
		internal bool Hidden
		{
			get
			{
				return (this.Flags & 16) != 0;
			}
			set
			{
				if (this.Hidden != value)
				{
					this.Details["Hidden"] = Convert.ToString(value);
					this.Flags = SPGroup.SetBit(this.Flags, 16, value);
				}
			}
		}

		// Token: 0x0600D644 RID: 54852 RVA: 0x0054B408 File Offset: 0x00549608
		private void EnsureMembershipSecurityInited()
		{
			if (!this.m_bMembershipSecuirtyInited)
			{
				this.m_web.Request.GetCurrentUserPermissionOnGroup(this.m_web.Url, this.ID, out this.m_bCanCurrentUserViewMembership, out this.m_bCanCurrentUserEditMembership, out this.m_bCanCurrentUserManageGroup, out this.m_bIsCurrentUserInMembership, out this.m_bIsCurrentUserInDirectMembership);
				this.m_bMembershipSecuirtyInited = true;
			}
		}

		// Token: 0x1700418B RID: 16779
		// (get) Token: 0x0600D645 RID: 54853 RVA: 0x0054B464 File Offset: 0x00549664
		// (set) Token: 0x0600D646 RID: 54854 RVA: 0x0054B48D File Offset: 0x0054968D
		private SPGroup.SPDistributionGroupStatus DistributionGroupStatus
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				object field = base.GetField(27U);
				if (field == null)
				{
					return SPGroup.SPDistributionGroupStatus.None;
				}
				return (SPGroup.SPDistributionGroupStatus)field;
			}
			set
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				base.SetField(27U, value);
			}
		}

		// Token: 0x1700418C RID: 16780
		// (get) Token: 0x0600D647 RID: 54855 RVA: 0x0054B4A5 File Offset: 0x005496A5
		// (set) Token: 0x0600D648 RID: 54856 RVA: 0x0054B4B5 File Offset: 0x005496B5
		private bool DistributionGroupIsDirty
		{
			get
			{
				return (this.DistributionGroupStatus & SPGroup.SPDistributionGroupStatus.Dirty) != SPGroup.SPDistributionGroupStatus.None;
			}
			set
			{
				this.DistributionGroupStatus = (SPGroup.SPDistributionGroupStatus)SPGroup.SetBit((int)this.DistributionGroupStatus, 2, value);
			}
		}

		// Token: 0x1700418D RID: 16781
		// (get) Token: 0x0600D649 RID: 54857 RVA: 0x0054B4CA File Offset: 0x005496CA
		// (set) Token: 0x0600D64A RID: 54858 RVA: 0x0054B4DA File Offset: 0x005496DA
		internal bool DistributionGroupHasJobPending
		{
			get
			{
				return (this.DistributionGroupStatus & SPGroup.SPDistributionGroupStatus.Pending) != SPGroup.SPDistributionGroupStatus.None;
			}
			set
			{
				if (value == this.DistributionGroupHasJobPending)
				{
					return;
				}
				this.DistributionGroupStatus = (SPGroup.SPDistributionGroupStatus)SPGroup.SetBit((int)this.DistributionGroupStatus, 1, value);
				if (value)
				{
					new SPEmailMap().PutPendingDistributionGroup(this);
					return;
				}
				new SPEmailMap().DropPendingDistributionGroup(this);
			}
		}

		// Token: 0x1700418E RID: 16782
		// (get) Token: 0x0600D64B RID: 54859 RVA: 0x0054B514 File Offset: 0x00549714
		// (set) Token: 0x0600D64C RID: 54860 RVA: 0x0054B53D File Offset: 0x0054973D
		private int DistributionGroupPendingJobId
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				object field = base.GetField(28U);
				if (field == null)
				{
					return 0;
				}
				return (int)field;
			}
			set
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				base.SetField(28U, value);
			}
		}

		// Token: 0x1700418F RID: 16783
		// (get) Token: 0x0600D64D RID: 54861 RVA: 0x0054B555 File Offset: 0x00549755
		// (set) Token: 0x0600D64E RID: 54862 RVA: 0x0054B564 File Offset: 0x00549764
		private SPDistributionGroupJobType DistributionGroupPendingJobType
		{
			get
			{
				if ((this.DistributionGroupStatus & SPGroup.SPDistributionGroupStatus.PendingJobIsRename) != SPGroup.SPDistributionGroupStatus.None)
				{
					return SPDistributionGroupJobType.Rename;
				}
				return SPDistributionGroupJobType.Create;
			}
			set
			{
				this.DistributionGroupStatus = (SPGroup.SPDistributionGroupStatus)SPGroup.SetBit((int)this.DistributionGroupStatus, 4, value == SPDistributionGroupJobType.Rename);
			}
		}

		// Token: 0x17004190 RID: 16784
		// (get) Token: 0x0600D64F RID: 54863 RVA: 0x0054B57C File Offset: 0x0054977C
		// (set) Token: 0x0600D650 RID: 54864 RVA: 0x0054B593 File Offset: 0x00549793
		internal string DistributionGroupArchives
		{
			get
			{
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				return base.GetField(29U) as string;
			}
			private set
			{
				if (value == this.DistributionGroupArchives)
				{
					return;
				}
				this.EnsureInitMember(SPGroupCollection.GroupFields.Max);
				base.SetField(29U, value);
				this.m_DistributionGroupNeedsMemberResync = true;
			}
		}

		// Token: 0x17004191 RID: 16785
		// (get) Token: 0x0600D651 RID: 54865 RVA: 0x0054B5BC File Offset: 0x005497BC
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool CanCurrentUserViewMembership
		{
			get
			{
				this.EnsureMembershipSecurityInited();
				return this.m_bCanCurrentUserViewMembership;
			}
		}

		// Token: 0x17004192 RID: 16786
		// (get) Token: 0x0600D652 RID: 54866 RVA: 0x0054B5CA File Offset: 0x005497CA
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool CanCurrentUserEditMembership
		{
			get
			{
				this.EnsureMembershipSecurityInited();
				return this.m_bCanCurrentUserEditMembership;
			}
		}

		// Token: 0x17004193 RID: 16787
		// (get) Token: 0x0600D653 RID: 54867 RVA: 0x0054B5D8 File Offset: 0x005497D8
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool CanCurrentUserManageGroup
		{
			get
			{
				this.EnsureMembershipSecurityInited();
				return this.m_bCanCurrentUserManageGroup;
			}
		}

		// Token: 0x17004194 RID: 16788
		// (get) Token: 0x0600D654 RID: 54868 RVA: 0x0054B5E6 File Offset: 0x005497E6
		public bool ContainsCurrentUser
		{
			get
			{
				this.EnsureMembershipSecurityInited();
				return this.m_bIsCurrentUserInMembership;
			}
		}

		// Token: 0x17004195 RID: 16789
		// (get) Token: 0x0600D655 RID: 54869 RVA: 0x0054B5F4 File Offset: 0x005497F4
		public bool ExplicitlyContainsCurrentUser
		{
			get
			{
				this.EnsureMembershipSecurityInited();
				return this.m_bIsCurrentUserInDirectMembership;
			}
		}

		// Token: 0x17004196 RID: 16790
		// (get) Token: 0x0600D656 RID: 54870 RVA: 0x0054B604 File Offset: 0x00549804
		internal string OwnerEmail
		{
			get
			{
				if (this.m_ownerEmail == null)
				{
					SPUser spuser = this.Owner as SPUser;
					if (spuser != null)
					{
						this.m_ownerEmail = spuser.Email;
					}
					else
					{
						SPGroup spgroup = this.Owner as SPGroup;
						if (spgroup != null)
						{
							this.m_ownerEmail = spgroup.DistributionGroupEmail;
						}
					}
					if (this.m_ownerEmail == null)
					{
						this.m_ownerEmail = string.Empty;
					}
				}
				return this.m_ownerEmail;
			}
		}

		// Token: 0x0600D657 RID: 54871 RVA: 0x0054B66A File Offset: 0x0054986A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0600D658 RID: 54872 RVA: 0x0054B674 File Offset: 0x00549874
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "DistributionException", ErrorType = typeof(SPDistributionGroupException), Condition = "Distribution group member resync or properties update fails.")]
		public void Update()
		{
			SPIncomingEmailService value = this.m_web.Site.WebApplication.Farm.Services.GetValue<SPIncomingEmailService>();
			if (this.Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Update", this.Name, this.Details);
			}
			try
			{
				this.m_web.Request.UpdateGroup(this.m_web.Url, this.ID, this.Name, this.Description, (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)], (bool)this.m_arrMembersData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)], this.CurrentGroupOwnerId, this.DistributionGroupAlias, value.ServerDisplayAddress, this.DistributionGroupErrorMessage, (int)this.DistributionGroupStatus, this.DistributionGroupPendingJobId, this.DistributionGroupArchives, this.RequestToJoinLeaveEmailSetting, this.Flags);
				if (SPAuditLog.Enabled && this.m_ChangedValues != null)
				{
					SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
					sharePointAuditRecord.Operation = SharePointAuditOperation.GroupUpdated.ToString();
					sharePointAuditRecord.ItemType = ItemType.Site.ToString();
					SPSite site = this.m_web.Site;
					if (site != null)
					{
						sharePointAuditRecord.ObjectId = site.Url.ToString();
						sharePointAuditRecord.Site = new Guid?(site.SiteId);
					}
					sharePointAuditRecord.ModifiedProperties = new List<ModifiedProperty>
					{
						new ModifiedProperty
						{
							Name = "Name",
							NewValue = this.Name
						}
					};
					Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
					if (!SPKillSwitch.IsActivated(SPGroup.AuditAddingWebTemplateIdKillSwitch, "2017/09/12", "AuditAddingWebTemplateIdKillSwitch"))
					{
						dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, this.m_web.WebTemplateId.ToString()));
					}
					if (site != null)
					{
						dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, site.ContentDatabaseId.ToString()));
					}
					SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
				}
			}
			catch (Exception)
			{
				this.m_bDataInitialized = false;
				throw;
			}
			this.m_web.InvalidatePermsCollections();
			this.m_nCurrentGroupOwnerId = (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)];
			this.m_bMembershipSecuirtyInited = false;
			try
			{
				if (this.m_DistributionGroupNeedsMemberResync)
				{
					this.m_DistributionGroupNeedsMemberResync = false;
					if (!string.IsNullOrEmpty(this.DistributionGroupAlias))
					{
						this.ResynchronizeDistributionGroup();
					}
				}
				if (this.m_DistributionGroupNeedsPropertyUpdate)
				{
					this.m_DistributionGroupNeedsPropertyUpdate = false;
					if (!string.IsNullOrEmpty(this.DistributionGroupAlias))
					{
						this.UpdateDistributionGroupProperties();
					}
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDLException(ex);
				throw;
			}
		}

		// Token: 0x0600D659 RID: 54873 RVA: 0x0054B938 File Offset: 0x00549B38
		public void AddUser(SPUser user)
		{
			if (user.IsShareByLinkGuestUser || (!SPKillSwitch.IsActivated(new Guid("236EB867-D779-45E6-88A7-527D2F7E3B5E"), "3/19/2018", "SPGroup.AddUser Perf improvement for Sharing") && (user.IsEmailAuthenticationGuestUser || user.IsSharingLinkClaim)))
			{
				this.Users.AddUser(user);
				return;
			}
			this.AddUser(user.LoginName, user.Email, user.Name, user.Notes);
		}

		// Token: 0x0600D65A RID: 54874 RVA: 0x0054B9A3 File Offset: 0x00549BA3
		public void AddUser(string loginName, string email, string name, string notes)
		{
			this.Users.Add(loginName, email, name, notes);
		}

		// Token: 0x0600D65B RID: 54875 RVA: 0x0054B9B5 File Offset: 0x00549BB5
		public void RemoveUser(SPUser user)
		{
			this.Users.RemoveByID(user.ID);
		}

		// Token: 0x0600D65C RID: 54876 RVA: 0x0054B9C8 File Offset: 0x00549BC8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected override void InitMember()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			string url = this.m_web.Url;
			SPRequest request = this.m_web.Request;
			if (this.m_strByParamID != null)
			{
				request.GetGroupsDataAsSafeArray(url, 4U, this.m_strByParamID, 0U, out num, out num2, out obj);
			}
			else
			{
				request.GetGroupsDataAsSafeArray(url, 3U, this.m_strInternalGroupName, 0U, out num, out num2, out obj);
			}
			this.m_arrMembersData = (object[,])obj;
			this.m_index = 0U;
			this.m_bDataInitialized = true;
			if (this.m_arrMembersData == null)
			{
				this.m_bDataInitialized = false;
				SPException ex = new SPException(SPResource.GetString("CannotFindGroup", new object[0]));
				ULS.SendTraceTag(947284324U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not initialize group data from {0}: {1}", new object[]
				{
					url,
					ex.ToString()
				});
				throw ex;
			}
			this.m_nCurrentGroupOwnerId = (int)this.m_arrMembersData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)];
		}

		// Token: 0x0600D65D RID: 54877 RVA: 0x0054BABF File Offset: 0x00549CBF
		private void EnsureInitMember(SPGroupCollection.GroupFields fieldIndex)
		{
			if (this.m_maxFieldIndex != null && fieldIndex > this.m_maxFieldIndex.Value)
			{
				this.InitMember();
				this.m_maxFieldIndex = null;
			}
		}

		// Token: 0x0600D65E RID: 54878 RVA: 0x0054BAF0 File Offset: 0x00549CF0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void CreateDistributionGroup(string dlAlias)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.DistributionGroupAlias))
				{
					throw new SPDistributionGroupException(SPResource.GetString("DLExistsError", new object[0]));
				}
				if (string.IsNullOrEmpty(dlAlias))
				{
					throw new SPDistributionGroupException(SPResource.GetString("DLNeedsAliasError", new object[0]));
				}
				if (dlAlias.Length > 128)
				{
					throw new SPDistributionGroupException(SPResource.GetString("AliasTooLong", new object[] { dlAlias, 128 }));
				}
				try
				{
					int num;
					SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.CreateDMS(dlAlias, this.Name, string.IsNullOrEmpty(this.Description) ? "-" : this.Description, SPGroup.UserNames(this.Users), base.ParentWeb.CurrentUser.Email, "-", out num);
					switch (spdirectoryResult.ReturnCode)
					{
					case SPGroup.SPDirectoryReturnCode.Okay:
						this.DistributionGroupAlias = dlAlias;
						SPGroup.RefreshMembersDMS(this.DistributionGroupAlias, this.Users);
						goto IL_0129;
					case SPGroup.SPDirectoryReturnCode.Pending:
						this.DistributionGroupAlias = dlAlias;
						this.DistributionGroupHasJobPending = true;
						this.DistributionGroupPendingJobId = num;
						this.DistributionGroupPendingJobType = SPDistributionGroupJobType.Create;
						this.DistributionGroupIsDirty = true;
						goto IL_0129;
					}
					throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
					IL_0129:;
				}
				finally
				{
					this.Update();
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDLException(ex);
				throw;
			}
		}

		// Token: 0x0600D65F RID: 54879 RVA: 0x0054BC70 File Offset: 0x00549E70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RenameDistributionGroup(string newAlias)
		{
			try
			{
				if (this.DistributionGroupHasJobPending)
				{
					throw new SPDistributionGroupException(SPResource.GetString("DLPendingError", new object[0]));
				}
				if (string.IsNullOrEmpty(newAlias))
				{
					throw new SPDistributionGroupException(SPResource.GetString("DLNeedsAliasError", new object[0]));
				}
				if (newAlias.Length > 128)
				{
					throw new SPDistributionGroupException(SPResource.GetString("AliasTooLong", new object[] { newAlias, 128 }));
				}
				int num;
				SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.RenameDMS(this.DistributionGroupAlias, newAlias, base.ParentWeb.CurrentUser.Email, "-", out num);
				switch (spdirectoryResult.ReturnCode)
				{
				case SPGroup.SPDirectoryReturnCode.Okay:
					this.DistributionGroupAlias = newAlias;
					goto IL_00E6;
				case SPGroup.SPDirectoryReturnCode.Pending:
					this.DistributionGroupAlias = newAlias;
					this.DistributionGroupHasJobPending = true;
					this.DistributionGroupPendingJobId = num;
					this.DistributionGroupPendingJobType = SPDistributionGroupJobType.Rename;
					goto IL_00E6;
				}
				throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
				IL_00E6:;
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDLException(ex);
				throw;
			}
		}

		// Token: 0x0600D660 RID: 54880 RVA: 0x0054BD80 File Offset: 0x00549F80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void DeleteDistributionGroup()
		{
			try
			{
				try
				{
					SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.DeleteDMS(this.DistributionGroupAlias, base.ParentWeb.CurrentUser.Email);
					if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Error)
					{
						throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
					}
				}
				catch
				{
					new SPEmailMap().PutDistributionGroupToDelete(this.DistributionGroupAlias);
					throw;
				}
				finally
				{
					this.DistributionGroupAlias = null;
					this.Update();
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDLException(ex);
				throw;
			}
		}

		// Token: 0x0600D661 RID: 54881 RVA: 0x0054BE18 File Offset: 0x0054A018
		public void ResynchronizeDistributionGroup()
		{
			try
			{
				if (!this.DirtyDLIfPending())
				{
					SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.RefreshMembersDMS(this.DistributionGroupAlias, this.Users);
					if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Error)
					{
						throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
					}
					foreach (SPList splist in this.GetDistributionGroupArchives(null))
					{
						string emailAlias = splist.EmailAlias;
						if (!string.IsNullOrEmpty(emailAlias))
						{
							spdirectoryResult = SPGroup.AddMemberListDMS(this.DistributionGroupAlias, splist.EmailAlias);
							if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Error)
							{
								throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDLException(ex);
				throw;
			}
		}

		// Token: 0x0600D662 RID: 54882 RVA: 0x0054BEE4 File Offset: 0x0054A0E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void UpdateDistributionGroupStatus()
		{
			int distributionGroupPendingJobId = this.DistributionGroupPendingJobId;
			if (!this.DistributionGroupHasJobPending || distributionGroupPendingJobId == 0)
			{
				return;
			}
			string text;
			SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.UpdateStatusDMS(distributionGroupPendingJobId, out text);
			switch (spdirectoryResult.ReturnCode)
			{
			case SPGroup.SPDirectoryReturnCode.Okay:
				break;
			default:
				return;
			case SPGroup.SPDirectoryReturnCode.Error:
				this.DistributionGroupErrorMessage = spdirectoryResult.ErrorMessage;
				switch (this.DistributionGroupPendingJobType)
				{
				case SPDistributionGroupJobType.Create:
					this.DistributionGroupAlias = null;
					this.DistributionGroupIsDirty = false;
					break;
				case SPDistributionGroupJobType.Rename:
					if (!string.IsNullOrEmpty(text))
					{
						this.DistributionGroupAlias = text;
					}
					break;
				case SPDistributionGroupJobType.Modify:
					this.DistributionGroupIsDirty = false;
					break;
				}
				break;
			}
			try
			{
				this.DistributionGroupHasJobPending = false;
				this.DistributionGroupPendingJobId = 0;
				if (this.DistributionGroupIsDirty)
				{
					this.DistributionGroupIsDirty = false;
					this.ResynchronizeDistributionGroup();
				}
			}
			finally
			{
				this.Update();
			}
		}

		// Token: 0x0600D663 RID: 54883 RVA: 0x0054BFB4 File Offset: 0x0054A1B4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void ClearDistributionGroupErrorMessage()
		{
			this.DistributionGroupErrorMessage = null;
		}

		// Token: 0x0600D664 RID: 54884 RVA: 0x0054BFC0 File Offset: 0x0054A1C0
		internal void UpdateDistributionGroupProperties()
		{
			if (!this.DirtyDLIfPending())
			{
				int num;
				SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.ChangeDMS(this.DistributionGroupAlias, this.Name, this.Description, base.ParentWeb.CurrentUser.Email, out num);
				if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Error)
				{
					throw new SPDistributionGroupException(spdirectoryResult.ErrorMessage);
				}
				if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Pending)
				{
					this.DistributionGroupHasJobPending = true;
					this.DistributionGroupPendingJobId = num;
					this.DistributionGroupPendingJobType = SPDistributionGroupJobType.Modify;
				}
			}
		}

		// Token: 0x0600D665 RID: 54885 RVA: 0x0054C034 File Offset: 0x0054A234
		private void TryAddModifiedProperty(string name, uint property, List<ModifiedProperty> modifiedProperties)
		{
			if (this.m_ChangedValues.ContainsKey(property))
			{
				modifiedProperties.Add(new ModifiedProperty
				{
					Name = name,
					NewValue = (string)base.GetField(property),
					OldValue = this.m_ChangedValues[property]
				});
			}
		}

		// Token: 0x0600D666 RID: 54886 RVA: 0x0054C087 File Offset: 0x0054A287
		private void SetChangedProperty(uint propertyId, string value)
		{
			if (this.m_ChangedValues == null)
			{
				this.m_ChangedValues = new Dictionary<uint, string>();
			}
			if (!this.m_ChangedValues.ContainsKey(propertyId))
			{
				this.m_ChangedValues[propertyId] = value;
			}
		}

		// Token: 0x0600D667 RID: 54887 RVA: 0x0054C0B7 File Offset: 0x0054A2B7
		private bool DirtyDLIfPending()
		{
			if (this.DistributionGroupHasJobPending)
			{
				this.DistributionGroupIsDirty = true;
				return true;
			}
			return false;
		}

		// Token: 0x0600D668 RID: 54888 RVA: 0x0054C0CB File Offset: 0x0054A2CB
		private static int SetBit(int bitField, int mask, bool newValue)
		{
			if (newValue)
			{
				return bitField | mask;
			}
			return bitField & ~mask;
		}

		// Token: 0x0600D669 RID: 54889 RVA: 0x0054C0D8 File Offset: 0x0054A2D8
		private static void WrapExceptionWithDLException(Exception e)
		{
			if (!(e is SPDistributionGroupException))
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLExceptionWrapper", new object[] { e.Message }), e);
			}
		}

		// Token: 0x0600D66A RID: 54890 RVA: 0x0054C110 File Offset: 0x0054A310
		private static SPGroup.SPDirectoryResult CreateDMS(string dlAlias, string friendlyName, string description, string[] members, string requestor, string justification, out int jobId)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				DistributionGroupFlags distributionGroupFlags;
				if (SPGroup.GetEmailService().DLsRequireAuthenticatedSenders)
				{
					distributionGroupFlags = DistributionGroupFlags.OnlyAllowAuthenticatedEmail;
				}
				else
				{
					distributionGroupFlags = DistributionGroupFlags.None;
				}
				using (SecurityContext.RevertToSelf())
				{
					RequestResponse requestResponse = SPGroup.GetDirectoryService().CreateDistributionGroup(dlAlias, friendlyName, description, null, SPGroup.GenerateRequestInfo(requestor, justification), distributionGroupFlags);
					jobId = requestResponse.JobID;
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestResponse.JobStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D66B RID: 54891 RVA: 0x0054C198 File Offset: 0x0054A398
		private static SPGroup.SPDirectoryResult RenameDMS(string oldAlias, string newAlias, string requestor, string justification, out int jobId)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RequestResponse requestResponse = SPGroup.GetDirectoryService().RenameDistributionGroup(oldAlias, newAlias, SPGroup.GenerateRequestInfo(requestor, justification));
					jobId = requestResponse.JobID;
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestResponse.JobStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D66C RID: 54892 RVA: 0x0054C208 File Offset: 0x0054A408
		private static SPGroup.SPDirectoryResult ChangeDMS(string dlAlias, string newFriendlyName, string newDescription, string requestor, out int jobId)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				DistributionGroupFlags distributionGroupFlags;
				if (SPGroup.GetEmailService().DLsRequireAuthenticatedSenders)
				{
					distributionGroupFlags = DistributionGroupFlags.OnlyAllowAuthenticatedEmail;
				}
				else
				{
					distributionGroupFlags = DistributionGroupFlags.None;
				}
				using (SecurityContext.RevertToSelf())
				{
					RequestResponse requestResponse = SPGroup.GetDirectoryService().ModifyDistributionGroup(dlAlias, newFriendlyName, newDescription, null, SPGroup.GenerateRequestInfo(requestor, "-"), distributionGroupFlags);
					jobId = requestResponse.JobID;
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestResponse.JobStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D66D RID: 54893 RVA: 0x0054C294 File Offset: 0x0054A494
		internal static SPGroup.SPDirectoryResult DeleteDMS(string dlAlias, string requestor)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RequestResponse requestResponse = SPGroup.GetDirectoryService().DeleteDistributionGroup(dlAlias, SPGroup.GenerateRequestInfo(requestor, "-"));
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestResponse.JobStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D66E RID: 54894 RVA: 0x0054C2FC File Offset: 0x0054A4FC
		private static SPGroup.SPDirectoryResult RefreshMembersDMS(string dlAlias, SPUserCollection allMembers)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RequestStatus requestStatus = SPGroup.GetDirectoryService().ChangeUsersMembershipInDistributionGroup(dlAlias, SPGroup.UserNames(allMembers), new string[0], true);
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D66F RID: 54895 RVA: 0x0054C364 File Offset: 0x0054A564
		private static SPGroup.SPDirectoryResult AddMemberListDMS(string dlAlias, string memberListAlias)
		{
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RequestStatus requestStatus = SPGroup.GetDirectoryService().ChangeContactsMembershipInDistributionGroup(dlAlias, new string[] { memberListAlias }, new string[0], false);
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(requestStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D670 RID: 54896 RVA: 0x0054C3D4 File Offset: 0x0054A5D4
		private static SPGroup.SPDirectoryResult UpdateStatusDMS(int jobId, out string oldAlias)
		{
			oldAlias = null;
			SPGroup.SPDirectoryResult spdirectoryResult;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					RequestResponse jobStatus = SPGroup.GetDirectoryService().GetJobStatus(jobId);
					oldAlias = jobStatus.Alias;
					spdirectoryResult = SPGroup.TranslateDirectoryStatus(jobStatus.JobStatus);
				}
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return spdirectoryResult;
		}

		// Token: 0x0600D671 RID: 54897 RVA: 0x0054C43C File Offset: 0x0054A63C
		private static void WrapExceptionWithDMSException(Exception e)
		{
			if (!(e is SPDistributionGroupException))
			{
				throw new SPDistributionGroupException(SPResource.GetString("DMSExceptionWrapper", new object[] { e.Message }), e);
			}
		}

		// Token: 0x0600D672 RID: 54898 RVA: 0x0054C474 File Offset: 0x0054A674
		private static string[] UserNames(SPUserCollection users)
		{
			string[] array2;
			try
			{
				string[] array = new string[users.Count];
				int num = 0;
				foreach (object obj in users)
				{
					SPUser spuser = (SPUser)obj;
					array[num++] = spuser.LoginName;
				}
				array2 = array;
			}
			catch (Exception ex)
			{
				SPGroup.WrapExceptionWithDMSException(ex);
				throw;
			}
			return array2;
		}

		// Token: 0x0600D673 RID: 54899 RVA: 0x0054C500 File Offset: 0x0054A700
		private static RequestInfo GenerateRequestInfo(string requestor, string justification)
		{
			return new RequestInfo
			{
				RequestorEmail = requestor,
				Justification = justification,
				RequestId = Guid.NewGuid()
			};
		}

		// Token: 0x0600D674 RID: 54900 RVA: 0x0054C530 File Offset: 0x0054A730
		private static SPGroup.SPDirectoryResult TranslateDirectoryStatus(RequestStatus status)
		{
			switch (status)
			{
			case RequestStatus.Success:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Okay, null);
			case RequestStatus.PendingApproval:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Pending, null);
			case RequestStatus.ApprovalDenied:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSApprovalDeniedError", new object[0]) }));
			case RequestStatus.DuplicateAlias:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSDuplicateAliasError", new object[0]) }));
			case RequestStatus.InvalidArgument:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSInvalidArgumentError", new object[0]) }));
			case RequestStatus.ServiceNotConfigured:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSServiceNotConfiguredError", new object[0]) }));
			case RequestStatus.AccessDenied:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSAccessDeniedError", new object[0]) }));
			case RequestStatus.ServerUnavailable:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSServiceUnavailableError", new object[0]) }));
			case RequestStatus.ObjectNotFound:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSErrorWrapper", new object[] { SPResource.GetString("DMSObjectNotFoundError", new object[0]) }));
			default:
				return new SPGroup.SPDirectoryResult(SPGroup.SPDirectoryReturnCode.Error, SPResource.GetString("DMSUnknownError", new object[0]));
			}
		}

		// Token: 0x0600D675 RID: 54901 RVA: 0x0054C6D4 File Offset: 0x0054A8D4
		private static SPIncomingEmailService GetEmailService()
		{
			return SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
		}

		// Token: 0x0600D676 RID: 54902 RVA: 0x0054C6EC File Offset: 0x0054A8EC
		private static SPDirectoryManagementProxy GetDirectoryService()
		{
			SPIncomingEmailService emailService = SPGroup.GetEmailService();
			if (!emailService.UseDirectoryManagementService || !emailService.DistributionGroupsEnabled)
			{
				throw new SPDistributionGroupException(SPResource.GetString("DLsNotSupported", new object[0]));
			}
			return emailService.DirectoryManagementService;
		}

		// Token: 0x04008739 RID: 34617
		private const int NoPendingJob = 0;

		// Token: 0x0400873A RID: 34618
		private SPUser m_user;

		// Token: 0x0400873B RID: 34619
		private string m_strInternalGroupName;

		// Token: 0x0400873C RID: 34620
		private SPMember m_Owner;

		// Token: 0x0400873D RID: 34621
		private string m_strByParamID;

		// Token: 0x0400873E RID: 34622
		private SPGroupCollectionType m_groupCollectionType;

		// Token: 0x0400873F RID: 34623
		private bool m_DistributionGroupNeedsPropertyUpdate;

		// Token: 0x04008740 RID: 34624
		private bool m_DistributionGroupNeedsMemberResync;

		// Token: 0x04008741 RID: 34625
		private int m_nCurrentGroupOwnerId;

		// Token: 0x04008742 RID: 34626
		private bool m_bMembershipSecuirtyInited;

		// Token: 0x04008743 RID: 34627
		private bool m_bCanCurrentUserViewMembership;

		// Token: 0x04008744 RID: 34628
		private bool m_bCanCurrentUserEditMembership;

		// Token: 0x04008745 RID: 34629
		private bool m_bCanCurrentUserManageGroup;

		// Token: 0x04008746 RID: 34630
		private bool m_bIsCurrentUserInMembership;

		// Token: 0x04008747 RID: 34631
		private bool m_bIsCurrentUserInDirectMembership;

		// Token: 0x04008748 RID: 34632
		private Dictionary<uint, string> m_ChangedValues;

		// Token: 0x04008749 RID: 34633
		private SPGroupCollection.GroupFields? m_maxFieldIndex;

		// Token: 0x0400874A RID: 34634
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x0400874B RID: 34635
		private static readonly Guid AuditAddingWebTemplateIdKillSwitch = new Guid("047DCF5B-2160-4994-ACD8-E216A7EB2304");

		// Token: 0x0400874C RID: 34636
		private string m_ownerEmail;

		// Token: 0x020014A5 RID: 5285
		[Flags]
		internal enum SPGroupFlags
		{
			// Token: 0x0400874F RID: 34639
			None = 0,
			// Token: 0x04008750 RID: 34640
			OnlyAllowMembersViewMembership = 1,
			// Token: 0x04008751 RID: 34641
			AllowMembersEditMembership = 2,
			// Token: 0x04008752 RID: 34642
			AllowRequestToJoinLeave = 4,
			// Token: 0x04008753 RID: 34643
			AutoAcceptRequestToJoinLeave = 8,
			// Token: 0x04008754 RID: 34644
			Hidden = 16
		}

		// Token: 0x020014A6 RID: 5286
		[Flags]
		private enum SPDistributionGroupStatus
		{
			// Token: 0x04008756 RID: 34646
			None = 0,
			// Token: 0x04008757 RID: 34647
			Pending = 1,
			// Token: 0x04008758 RID: 34648
			Dirty = 2,
			// Token: 0x04008759 RID: 34649
			PendingJobIsRename = 4
		}

		// Token: 0x020014A7 RID: 5287
		internal enum SPDirectoryReturnCode
		{
			// Token: 0x0400875B RID: 34651
			Okay,
			// Token: 0x0400875C RID: 34652
			Pending,
			// Token: 0x0400875D RID: 34653
			Error
		}

		// Token: 0x020014A8 RID: 5288
		internal class SPDirectoryResult
		{
			// Token: 0x17004197 RID: 16791
			// (get) Token: 0x0600D679 RID: 54905 RVA: 0x0054C73C File Offset: 0x0054A93C
			public SPGroup.SPDirectoryReturnCode ReturnCode
			{
				get
				{
					return this.m_ReturnCode;
				}
			}

			// Token: 0x17004198 RID: 16792
			// (get) Token: 0x0600D67A RID: 54906 RVA: 0x0054C744 File Offset: 0x0054A944
			public string ErrorMessage
			{
				get
				{
					return this.m_ErrorMessage;
				}
			}

			// Token: 0x0600D67B RID: 54907 RVA: 0x0054C74C File Offset: 0x0054A94C
			public SPDirectoryResult(SPGroup.SPDirectoryReturnCode returnCode, string errorMessage)
			{
				this.m_ReturnCode = returnCode;
				this.m_ErrorMessage = errorMessage;
			}

			// Token: 0x0400875E RID: 34654
			private SPGroup.SPDirectoryReturnCode m_ReturnCode;

			// Token: 0x0400875F RID: 34655
			private string m_ErrorMessage;
		}
	}
}
