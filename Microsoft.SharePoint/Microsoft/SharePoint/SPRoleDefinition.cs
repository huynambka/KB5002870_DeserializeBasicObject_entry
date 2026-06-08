using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200160B RID: 5643
	[ClientCallableType(Name = "RoleDefinition", ServerTypeId = "{aa7ecb4a-9c7e-4ad9-bd20-58a2775e5ad7}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/roledefinitions({roledefinitionid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRoleDefinition
	{
		// Token: 0x1700463E RID: 17982
		// (get) Token: 0x0600E603 RID: 58883 RVA: 0x005A60B0 File Offset: 0x005A42B0
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1073741824)]
		public int Id
		{
			get
			{
				return this.m_iId;
			}
		}

		// Token: 0x1700463F RID: 17983
		// (get) Token: 0x0600E604 RID: 58884 RVA: 0x005A60B8 File Offset: 0x005A42B8
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetRoleDefinitionCanonicalId(this);
			}
		}

		// Token: 0x17004640 RID: 17984
		// (get) Token: 0x0600E605 RID: 58885 RVA: 0x005A60C0 File Offset: 0x005A42C0
		// (set) Token: 0x0600E606 RID: 58886 RVA: 0x005A6100 File Offset: 0x005A4300
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
		[ClientCallableConstraint(FixedId = "InvalidChars", Type = ClientCallableConstraintType.Custom, Value = "MUST not contain any of the following characters: /\\[]:|<>+=;,?*'\"@", Sequence = 3)]
		public string Name
		{
			get
			{
				string text = this.m_strName;
				if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
				{
					text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "Role definition is inherited from a parent site")]
			set
			{
				this.ThrowIfNotUnique();
				this.m_strNameOld = this.m_strName;
				string text = value;
				if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
				{
					text = SPUtility.GetLocalizedString(value, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				SPGlobal.FilterBlankSize(text, 255, "Name");
				this.m_strName = value;
			}
		}

		// Token: 0x17004641 RID: 17985
		// (get) Token: 0x0600E607 RID: 58887 RVA: 0x005A6160 File Offset: 0x005A4360
		internal string NameInternal
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x17004642 RID: 17986
		// (get) Token: 0x0600E608 RID: 58888 RVA: 0x005A6168 File Offset: 0x005A4368
		// (set) Token: 0x0600E609 RID: 58889 RVA: 0x005A61A8 File Offset: 0x005A43A8
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
		[ClientCallable]
		public string Description
		{
			get
			{
				string text = this.m_strDescription;
				if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
				{
					text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return text;
			}
			[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
			set
			{
				this.ThrowIfNotUnique();
				if (!string.IsNullOrEmpty(value) && value.StartsWith("$Resources", StringComparison.Ordinal))
				{
					string localizedString = SPUtility.GetLocalizedString(value, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				SPGlobal.FilterSize(value, 512, "Description");
				this.m_strDescription = value;
			}
		}

		// Token: 0x17004643 RID: 17987
		// (get) Token: 0x0600E60A RID: 58890 RVA: 0x005A61FC File Offset: 0x005A43FC
		internal string DescriptionInternal
		{
			get
			{
				return this.m_strDescription;
			}
		}

		// Token: 0x17004644 RID: 17988
		// (get) Token: 0x0600E60B RID: 58891 RVA: 0x005A6204 File Offset: 0x005A4404
		[ClientCallable(Name = "RoleTypeKind")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = SPRoleType.Administrator)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = SPRoleType.None)]
		public SPRoleType Type
		{
			get
			{
				return this.m_RoleType;
			}
		}

		// Token: 0x17004645 RID: 17989
		// (get) Token: 0x0600E60C RID: 58892 RVA: 0x005A620C File Offset: 0x005A440C
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return this.m_bHidden;
			}
		}

		// Token: 0x17004646 RID: 17990
		// (get) Token: 0x0600E60D RID: 58893 RVA: 0x005A6214 File Offset: 0x005A4414
		// (set) Token: 0x0600E60E RID: 58894 RVA: 0x005A621C File Offset: 0x005A441C
		[ClientCallable]
		public int Order
		{
			get
			{
				return this.m_iOrder;
			}
			[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
			set
			{
				this.ThrowIfNotUnique();
				this.m_iOrder = value;
			}
		}

		// Token: 0x17004647 RID: 17991
		// (get) Token: 0x0600E60F RID: 58895 RVA: 0x005A622B File Offset: 0x005A442B
		// (set) Token: 0x0600E610 RID: 58896 RVA: 0x005A6233 File Offset: 0x005A4433
		public SPBasePermissions BasePermissions
		{
			get
			{
				return this.m_PermissionMask;
			}
			set
			{
				this.ThrowIfNotUnique();
				this.m_permissionMaskOld = this.m_PermissionMask;
				this.m_PermissionMask = value;
				this.m_bPermMaskChanged = true;
			}
		}

		// Token: 0x17004648 RID: 17992
		// (get) Token: 0x0600E611 RID: 58897 RVA: 0x005A6255 File Offset: 0x005A4455
		// (set) Token: 0x0600E612 RID: 58898 RVA: 0x005A6262 File Offset: 0x005A4462
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "BasePermissions")]
		internal SPBasePermissions_Client BasePermissions_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.BasePermissions);
			}
			[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
			set
			{
				this.BasePermissions = value.BasePermissions;
			}
		}

		// Token: 0x17004649 RID: 17993
		// (get) Token: 0x0600E613 RID: 58899 RVA: 0x005A6270 File Offset: 0x005A4470
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600E614 RID: 58900 RVA: 0x005A6278 File Offset: 0x005A4478
		internal void GetXml(XmlTextWriter w)
		{
			w.WriteStartElement("Role");
			w.WriteAttributeString("ID", this.Id.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("Name", this.Name);
			w.WriteAttributeString("Description", this.Description);
			w.WriteAttributeString("Order", this.Order.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("Hidden", this.Hidden.ToString());
			w.WriteAttributeString("Type", this.Type.ToString());
			w.WriteAttributeString("BasePermissions", this.BasePermissions.ToString());
			w.WriteEndElement();
		}

		// Token: 0x1700464A RID: 17994
		// (get) Token: 0x0600E615 RID: 58901 RVA: 0x005A6344 File Offset: 0x005A4544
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

		// Token: 0x0600E616 RID: 58902 RVA: 0x005A63A8 File Offset: 0x005A45A8
		private void ThrowIfNotUnique()
		{
			if (this.m_web != null && !this.m_web.HasUniqueRoleDefinitions)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
			}
		}

		// Token: 0x0600E617 RID: 58903 RVA: 0x005A63D8 File Offset: 0x005A45D8
		private void PermissionLevelAuditing()
		{
			if (this.m_web == null || !SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				SPAuditContext spauditContext = new SPAuditContext();
				if (this.m_strName != this.m_strNameOld)
				{
					spauditContext.ModifiedProperties.Add("Name", this.m_strNameOld, this.m_strName, null);
				}
				if (this.m_PermissionMask != this.m_permissionMaskOld)
				{
					spauditContext.ModifiedProperties.Add<SPBasePermissions>("BasePermissions", this.m_permissionMaskOld, this.m_PermissionMask, null);
				}
				spauditContext.EventData.Add("PermissionLevel", this.m_strName);
				if (spauditContext.ModifiedProperties.AuditData != null && spauditContext.ModifiedProperties.AuditData.Count > 0)
				{
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PermissionLevelModified, this.m_web, spauditContext, false, null, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, default(Guid), false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22913733U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelModified. Web: '{0}'. Permission Level: '{1}'. Exception: '{2}'.", new object[]
				{
					this.m_web.ID.ToString(),
					this.m_strName,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600E618 RID: 58904 RVA: 0x005A650C File Offset: 0x005A470C
		internal SPRoleDefinition(SPRoleDefinitionCollection parentCollection, SPWeb web, int id, string name, string description, bool hidden, int order, SPRoleType roleType, SPBasePermissions permissionMask, int webgroupid)
		{
			this.m_parentCollection = parentCollection;
			this.m_iId = id;
			this.m_strName = name;
			this.m_strDescription = description;
			this.m_RoleType = roleType;
			this.m_bHidden = hidden;
			this.m_iOrder = order;
			this.m_PermissionMask = permissionMask;
			this.m_web = web;
			this.m_webgroupid = webgroupid;
		}

		// Token: 0x0600E619 RID: 58905 RVA: 0x005A6585 File Offset: 0x005A4785
		public SPRoleDefinition()
		{
		}

		// Token: 0x0600E61A RID: 58906 RVA: 0x005A65A8 File Offset: 0x005A47A8
		public SPRoleDefinition(SPRoleDefinition def)
		{
			this.m_strName = def.Name;
			this.m_strDescription = def.Description;
			this.m_bHidden = def.Hidden;
			this.m_PermissionMask = def.BasePermissions;
		}

		// Token: 0x1700464B RID: 17995
		// (get) Token: 0x0600E61B RID: 58907 RVA: 0x005A6604 File Offset: 0x005A4804
		internal int LegacyWebGroupId
		{
			get
			{
				return this.m_webgroupid;
			}
		}

		// Token: 0x0600E61C RID: 58908 RVA: 0x005A660C File Offset: 0x005A480C
		[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "Role definition is inherited from a parent site")]
		[ClientCallable]
		public void Update()
		{
			if (this.m_web == null || this.m_parentCollection == null)
			{
				throw new ArgumentException(SPResource.GetString("CannotUpdateNewRoleDefinition", new object[0]));
			}
			this.ThrowIfNotUnique();
			this.m_web.Request.UpdateRoleDef(this.m_web.Url, this.Id, this.NameInternal, this.DescriptionInternal, this.Order, (byte)this.Type, (ulong)this.BasePermissions, this.m_bPermMaskChanged);
			this.m_bPermMaskChanged = false;
			this.PermissionLevelAuditing();
		}

		// Token: 0x0600E61D RID: 58909 RVA: 0x005A6698 File Offset: 0x005A4898
		[ClientCallableExceptionConstraint(FixedId = "SPException$COR_E_APPLICATION", ErrorType = typeof(SPException), Condition = "Role definition type is either Guest or Administrator")]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete()
		{
			if (this.m_web == null || this.m_parentCollection == null)
			{
				throw new ArgumentException(SPResource.GetString("CannotUpdateNewRoleDefinition", new object[0]));
			}
			this.m_parentCollection.Delete(this);
		}

		// Token: 0x0600E61E RID: 58910 RVA: 0x005A66CC File Offset: 0x005A48CC
		internal static byte DefaultTypeFromRoleId(int id, byte typeDefault)
		{
			byte b = typeDefault;
			switch (id)
			{
			case 1073741825:
				b = 1;
				break;
			case 1073741826:
				b = 2;
				break;
			case 1073741827:
				b = 3;
				break;
			case 1073741828:
				b = 4;
				break;
			case 1073741829:
				b = 5;
				break;
			case 1073741830:
				b = 6;
				break;
			case 1073741832:
				b = 8;
				break;
			}
			if (b != typeDefault)
			{
				ULS.SendTraceTag(17637895U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultTypeFromRoleId - remapping role. RoleId={0}, typeDefault={1}, typeNew={2}", new object[] { id, typeDefault, b });
			}
			return b;
		}

		// Token: 0x040090A0 RID: 37024
		internal const int ROLE_BASE = 1073741824;

		// Token: 0x040090A1 RID: 37025
		private int m_iId = -1;

		// Token: 0x040090A2 RID: 37026
		private string m_strName;

		// Token: 0x040090A3 RID: 37027
		private string m_strDescription;

		// Token: 0x040090A4 RID: 37028
		private SPRoleType m_RoleType;

		// Token: 0x040090A5 RID: 37029
		private bool m_bHidden;

		// Token: 0x040090A6 RID: 37030
		private int m_iOrder = int.MaxValue;

		// Token: 0x040090A7 RID: 37031
		private SPBasePermissions m_PermissionMask;

		// Token: 0x040090A8 RID: 37032
		private SPWeb m_web;

		// Token: 0x040090A9 RID: 37033
		private int m_webgroupid = -1;

		// Token: 0x040090AA RID: 37034
		private bool m_bPermMaskChanged;

		// Token: 0x040090AB RID: 37035
		private SPRoleDefinitionCollection m_parentCollection;

		// Token: 0x040090AC RID: 37036
		private string m_strNameOld;

		// Token: 0x040090AD RID: 37037
		private SPBasePermissions m_permissionMaskOld;
	}
}
