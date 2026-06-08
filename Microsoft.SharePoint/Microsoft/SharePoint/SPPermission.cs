using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B2 RID: 5554
	[Obsolete("Use the SPRoleAssignment class instead")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPermission
	{
		// Token: 0x0600E29F RID: 58015 RVA: 0x00594362 File Offset: 0x00592562
		internal SPPermission(SPWeb web, SPPermissionCollection permissions, object[,] arrPermsData, uint index)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_permissions = permissions;
			this.m_member = null;
			this.m_arrPermsData = arrPermsData;
			this.m_index = index;
			SQM.DpIncrementOne(SQMDP.DATAID_SPPERMISSIONCOUNT);
		}

		// Token: 0x17004514 RID: 17684
		// (get) Token: 0x0600E2A0 RID: 58016 RVA: 0x005943A4 File Offset: 0x005925A4
		public SPMember Member
		{
			get
			{
				if (this.m_arrPermsData == null)
				{
					throw new ArgumentException();
				}
				if (this.m_member == null)
				{
					if ((bool)this.m_arrPermsData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)])
					{
						if (this.m_arrPermsData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_index)] != null)
						{
							object[,] array = new object[(int)((UIntPtr)8), 1];
							array[(int)((UIntPtr)0), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)6), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)1), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)7), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)2), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)8), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)3), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)9), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)4), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)10), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)5), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)11), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)6), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)12), (int)((UIntPtr)this.m_index)];
							array[(int)((UIntPtr)7), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)13), (int)((UIntPtr)this.m_index)];
							this.m_member = new SPUser(this.m_web, null, null, array, 0U, 0, null, null, SPUserCollectionType.UCT_SiteUsers);
						}
						else
						{
							this.m_member = new SPUser(this.m_web, null, null, null, 0U, (int)this.m_arrPermsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_index)], null, null, SPUserCollectionType.UCT_SiteUsers);
						}
					}
					else if (this.m_arrPermsData[(int)((UIntPtr)14), (int)((UIntPtr)this.m_index)] != null)
					{
						object[,] array2 = new object[(int)((UIntPtr)32), 1];
						array2[(int)((UIntPtr)0), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)14), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)1), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)15), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)2), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)16), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)3), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)0), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)4), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)17), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)5), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)18), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)6), (int)((UIntPtr)0)] = !(bool)this.m_arrPermsData[(int)((UIntPtr)18), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)7), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)19), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)8), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)];
						array2[(int)((UIntPtr)9), (int)((UIntPtr)0)] = this.m_arrPermsData[(int)((UIntPtr)0), (int)((UIntPtr)this.m_index)];
						this.m_member = new SPGroup(this.m_web, null, null, null, array2, 0U, 0, SPGroupCollectionType.GRCT_SiteWeb);
					}
					else
					{
						this.m_member = new SPGroup(this.m_web, null, null, null, null, 0U, (int)this.m_arrPermsData[(int)((UIntPtr)2), (int)((UIntPtr)this.m_index)], SPGroupCollectionType.GRCT_SiteWeb);
					}
				}
				return this.m_member;
			}
		}

		// Token: 0x17004515 RID: 17685
		// (get) Token: 0x0600E2A1 RID: 58017 RVA: 0x00594708 File Offset: 0x00592908
		// (set) Token: 0x0600E2A2 RID: 58018 RVA: 0x00594714 File Offset: 0x00592914
		public SPRights PermissionMask
		{
			get
			{
				return (SPRights)this.BasePermissions;
			}
			set
			{
				if (value == this.PermissionMask)
				{
					return;
				}
				ISecurableObject securableObject = (ISecurableObject)this.Parent;
				if (!securableObject.HasUniqueRoleAssignments)
				{
					securableObject.BreakRoleInheritance(true);
				}
				SPRoleDefinition sproleDefinition = this.m_permissions.FindRoleDef(value);
				SPRoleAssignment assignmentByPrincipal = securableObject.RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)this.Member);
				assignmentByPrincipal.ImportRoleDefinitionBindings(new SPRoleDefinitionBindingCollection { sproleDefinition });
				assignmentByPrincipal.Update();
			}
		}

		// Token: 0x17004516 RID: 17686
		// (get) Token: 0x0600E2A3 RID: 58019 RVA: 0x00594784 File Offset: 0x00592984
		public SPBasePermissions BasePermissions
		{
			get
			{
				if (this.m_arrPermsData == null)
				{
					throw new ArgumentException();
				}
				return (SPBasePermissions)SPUtility.ConvertInt32PairToULong((int)this.m_arrPermsData[(int)((UIntPtr)21), (int)((UIntPtr)this.m_index)], (int)this.m_arrPermsData[(int)((UIntPtr)20), (int)((UIntPtr)this.m_index)]);
			}
		}

		// Token: 0x0600E2A4 RID: 58020 RVA: 0x005947D8 File Offset: 0x005929D8
		internal void GetXml(XmlTextWriter w)
		{
			if (this.m_arrPermsData == null)
			{
				throw new ArgumentException();
			}
			w.WriteStartElement("Permission");
			for (uint num = 0U; num < 6U; num += 1U)
			{
				string text = Convert.ToString((SPPermissionCollection.PermFields)num);
				if (num != 0U && num != 1U)
				{
					string text2 = Convert.ToString(this.m_arrPermsData[(int)((UIntPtr)num), (int)((UIntPtr)this.m_index)]);
					w.WriteAttributeString(text, text2);
				}
			}
			if ((bool)this.m_arrPermsData[(int)((UIntPtr)4), (int)((UIntPtr)this.m_index)])
			{
				w.WriteAttributeString(Convert.ToString(SPPermissionCollection.PermFields.UserLogin), Convert.ToString(this.m_arrPermsData[(int)((UIntPtr)9), (int)((UIntPtr)this.m_index)]));
			}
			else if ((bool)this.m_arrPermsData[(int)((UIntPtr)5), (int)((UIntPtr)this.m_index)])
			{
				w.WriteAttributeString(Convert.ToString(SPPermissionCollection.PermFields.GroupName), Convert.ToString(this.m_arrPermsData[(int)((UIntPtr)15), (int)((UIntPtr)this.m_index)]));
			}
			else
			{
				w.WriteAttributeString("RoleName", Convert.ToString(this.m_arrPermsData[(int)((UIntPtr)15), (int)((UIntPtr)this.m_index)]));
			}
			w.WriteEndElement();
		}

		// Token: 0x17004517 RID: 17687
		// (get) Token: 0x0600E2A5 RID: 58021 RVA: 0x00594904 File Offset: 0x00592B04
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

		// Token: 0x17004518 RID: 17688
		// (get) Token: 0x0600E2A6 RID: 58022 RVA: 0x00594968 File Offset: 0x00592B68
		public object Parent
		{
			get
			{
				return this.m_permissions.Parent;
			}
		}

		// Token: 0x0600E2A7 RID: 58023 RVA: 0x00594978 File Offset: 0x00592B78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Member.ID.ToString();
		}

		// Token: 0x04008E9A RID: 36506
		private SPWeb m_web;

		// Token: 0x04008E9B RID: 36507
		private SPPermissionCollection m_permissions;

		// Token: 0x04008E9C RID: 36508
		private SPMember m_member;

		// Token: 0x04008E9D RID: 36509
		private object[,] m_arrPermsData;

		// Token: 0x04008E9E RID: 36510
		private uint m_index;
	}
}
