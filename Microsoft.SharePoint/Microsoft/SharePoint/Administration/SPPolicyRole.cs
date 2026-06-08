using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000979 RID: 2425
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPolicyRole : SPAutoSerializingObject
	{
		// Token: 0x17001C6A RID: 7274
		// (get) Token: 0x06006453 RID: 25683 RVA: 0x002F52E1 File Offset: 0x002F34E1
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17001C6B RID: 7275
		// (get) Token: 0x06006454 RID: 25684 RVA: 0x002F52E9 File Offset: 0x002F34E9
		// (set) Token: 0x06006455 RID: 25685 RVA: 0x002F52F4 File Offset: 0x002F34F4
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_Name != null && this.m_Name.Equals(value, StringComparison.CurrentCulture))
				{
					return;
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new SPException(SPResource.GetString("PolicyRoleNameEmpty", new object[] { value }));
				}
				if (value.Length > 255)
				{
					throw new SPException(SPResource.GetString("PropertyLengthExceeded", new object[] { "Name", 255 }));
				}
				if (!value.Equals(this.Name, StringComparison.CurrentCultureIgnoreCase) && this.m_Parent[value] != null)
				{
					throw new SPException(SPResource.GetString("PolicyRoleNameExists", new object[] { value }));
				}
				this.m_Name = value;
				this.m_Parent.EventLogAdd(this, PolicyChangeType.Modify);
			}
		}

		// Token: 0x17001C6C RID: 7276
		// (get) Token: 0x06006456 RID: 25686 RVA: 0x002F53F1 File Offset: 0x002F35F1
		// (set) Token: 0x06006457 RID: 25687 RVA: 0x002F53FC File Offset: 0x002F35FC
		public string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value == null)
				{
					value = string.Empty;
				}
				else if (value.Length > 512)
				{
					throw new SPException(SPResource.GetString("PropertyLengthExceeded", new object[] { "Description", 512 }));
				}
				this.m_Description = value;
			}
		}

		// Token: 0x17001C6D RID: 7277
		// (get) Token: 0x06006458 RID: 25688 RVA: 0x002F5483 File Offset: 0x002F3683
		// (set) Token: 0x06006459 RID: 25689 RVA: 0x002F548C File Offset: 0x002F368C
		public SPBasePermissions DenyRightsMask
		{
			get
			{
				return this.m_DenyRightsMask;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_Parent == null || this.m_DenyRightsMask == value)
				{
					return;
				}
				this.m_DenyRightsMask = value;
				this.m_Parent.EventLogAdd(this, PolicyChangeType.Modify);
				foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.Parent.m_SecurityPolicies.Values)
				{
					foreach (object obj in sppolicyCollection)
					{
						SPPolicy sppolicy = (SPPolicy)obj;
						sppolicy.PolicyRoleBindings.RecalculatePolicyRights();
					}
				}
			}
		}

		// Token: 0x17001C6E RID: 7278
		// (get) Token: 0x0600645A RID: 25690 RVA: 0x002F5584 File Offset: 0x002F3784
		// (set) Token: 0x0600645B RID: 25691 RVA: 0x002F558C File Offset: 0x002F378C
		public SPBasePermissions GrantRightsMask
		{
			get
			{
				return this.m_GrantRightsMask;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_Parent == null || this.m_GrantRightsMask == value)
				{
					return;
				}
				this.m_GrantRightsMask = value;
				this.m_Parent.EventLogAdd(this, PolicyChangeType.Modify);
				foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.Parent.m_SecurityPolicies.Values)
				{
					foreach (object obj in sppolicyCollection)
					{
						SPPolicy sppolicy = (SPPolicy)obj;
						sppolicy.PolicyRoleBindings.RecalculatePolicyRights();
					}
				}
			}
		}

		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x0600645C RID: 25692 RVA: 0x002F5684 File Offset: 0x002F3884
		// (set) Token: 0x0600645D RID: 25693 RVA: 0x002F568C File Offset: 0x002F388C
		public bool IsSiteAdmin
		{
			get
			{
				return this.m_IsSiteAdmin;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IsSiteAdmin = value;
				if (this.m_IsSiteAdmin)
				{
					this.m_IsSiteAuditor = true;
				}
				this.m_Parent.EventLogAdd(this, PolicyChangeType.Modify);
				if (this.m_Parent.Parent.m_SecurityPolicies != null)
				{
					foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.Parent.m_SecurityPolicies.Values)
					{
						foreach (object obj in sppolicyCollection)
						{
							SPPolicy sppolicy = (SPPolicy)obj;
							sppolicy.PolicyRoleBindings.RecalculatePolicyRights();
						}
					}
				}
			}
		}

		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x0600645E RID: 25694 RVA: 0x002F5794 File Offset: 0x002F3994
		// (set) Token: 0x0600645F RID: 25695 RVA: 0x002F579C File Offset: 0x002F399C
		public bool IsSiteAuditor
		{
			get
			{
				return this.m_IsSiteAuditor;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IsSiteAuditor = value;
				if (!this.m_IsSiteAuditor)
				{
					this.m_IsSiteAdmin = false;
				}
				this.m_Parent.EventLogAdd(this, PolicyChangeType.Modify);
				if (this.m_Parent.Parent.m_SecurityPolicies != null)
				{
					foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.Parent.m_SecurityPolicies.Values)
					{
						foreach (object obj in sppolicyCollection)
						{
							SPPolicy sppolicy = (SPPolicy)obj;
							sppolicy.PolicyRoleBindings.RecalculatePolicyRights();
						}
					}
				}
			}
		}

		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x06006460 RID: 25696 RVA: 0x002F58A4 File Offset: 0x002F3AA4
		public SPPolicyRoleType Type
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x06006461 RID: 25697 RVA: 0x002F58AC File Offset: 0x002F3AAC
		public string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("PolicyRole");
				xmlTextWriter.WriteAttributeString("Name", this.Name);
				xmlTextWriter.WriteAttributeString("Description", this.Description);
				xmlTextWriter.WriteAttributeString("DenyRightsMask", this.DenyRightsMask.ToString());
				xmlTextWriter.WriteAttributeString("GrantRightsMask", this.GrantRightsMask.ToString());
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.Close();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x002F5945 File Offset: 0x002F3B45
		public SPPolicyRole()
		{
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x002F594D File Offset: 0x002F3B4D
		internal SPPolicyRole(string name, string description, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask, SPPolicyRoleCollection parent)
		{
			this.m_Parent = parent;
			this.Description = description;
			this.Name = name;
			this.m_GrantRightsMask = grantRightsMask;
			this.m_DenyRightsMask = denyRightsMask;
			this.m_Id = Guid.NewGuid();
			this.m_Type = SPPolicyRoleType.None;
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x002F598C File Offset: 0x002F3B8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.Id.GetHashCode();
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x002F59B0 File Offset: 0x002F3BB0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SPPolicyRole sppolicyRole = o as SPPolicyRole;
			return sppolicyRole != null && this.Id == sppolicyRole.Id;
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x002F59DF File Offset: 0x002F3BDF
		internal void Initialize(SPPolicyRoleCollection parent)
		{
			this.m_Parent = parent;
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x002F59E8 File Offset: 0x002F3BE8
		internal void DefineType(SPPolicyRoleType type)
		{
			this.m_Type = type;
		}

		// Token: 0x04003BD8 RID: 15320
		private const int MaxLengthName = 255;

		// Token: 0x04003BD9 RID: 15321
		private const int MaxLengthDescription = 512;

		// Token: 0x04003BDA RID: 15322
		[Persisted]
		private string m_Name;

		// Token: 0x04003BDB RID: 15323
		[Persisted]
		private string m_Description;

		// Token: 0x04003BDC RID: 15324
		[Persisted]
		private SPBasePermissions m_DenyRightsMask;

		// Token: 0x04003BDD RID: 15325
		[Persisted]
		private SPBasePermissions m_GrantRightsMask;

		// Token: 0x04003BDE RID: 15326
		[Persisted]
		private Guid m_Id;

		// Token: 0x04003BDF RID: 15327
		[Persisted]
		private bool m_IsSiteAdmin;

		// Token: 0x04003BE0 RID: 15328
		[Persisted]
		private bool m_IsSiteAuditor;

		// Token: 0x04003BE1 RID: 15329
		[Persisted]
		private SPPolicyRoleType m_Type;

		// Token: 0x04003BE2 RID: 15330
		private SPPolicyRoleCollection m_Parent;
	}
}
