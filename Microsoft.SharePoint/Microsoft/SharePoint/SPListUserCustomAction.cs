using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016DF RID: 5855
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPListUserCustomAction : SPUserCustomAction
	{
		// Token: 0x0600EE31 RID: 60977 RVA: 0x005D58BC File Offset: 0x005D3ABC
		internal SPListUserCustomAction(Guid id, SPList list, string xmlProperties, bool markupIsFromDataBase, string version, bool performFixup, SPUserCustomActionCollection parent, Guid solutionWebId)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565360U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
			}
			if (markupIsFromDataBase && performFixup)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603055U, ULSCat.msoulscat_WSS_General, "performFixup", typeof(ArgumentException));
			}
			this.actionList = list;
			base.InitializeFromMarkup(id, list.ID, list.ParentWeb.Site, list.ParentWeb, SPUserCustomActionScope.List, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
			if (this.actionRegistrationType != SPUserCustomActionRegistrationType.List)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1647603056U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", new object[]
				{
					"RegistrationType",
					base.Id.ToString("B"),
					"SPUserCustomActionRegistrationType.List"
				});
			}
			int num = string.Compare(this.actionRegistrationId, this.actionList.InternalName, StringComparison.OrdinalIgnoreCase);
			if (num != 0)
			{
				if (performFixup)
				{
					this.actionRegistrationId = this.actionList.InternalName;
					return;
				}
				SPUtility.ThrowSPExceptionWithTraceTag(892565361U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", new object[]
				{
					"RegistrationId",
					base.Id.ToString("B"),
					this.actionList.InternalName
				});
			}
		}

		// Token: 0x0600EE32 RID: 60978 RVA: 0x005D5A0C File Offset: 0x005D3C0C
		internal SPListUserCustomAction(SPList list, SPUserCustomActionCollection parent)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565364U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
			}
			this.actionList = list;
			base.InitializeNew(list.ID, list.ParentWeb.Site, list.ParentWeb, SPUserCustomActionScope.List, parent);
			SPListUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, list);
			this.actionRegistrationType = SPUserCustomActionRegistrationType.List;
			this.actionRegistrationId = list.InternalName;
		}

		// Token: 0x170048CB RID: 18635
		// (get) Token: 0x0600EE33 RID: 60979 RVA: 0x005D5A84 File Offset: 0x005D3C84
		public override SPUserResource TitleResource
		{
			get
			{
				if (this.actionList == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803242U, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
				}
				if (string.IsNullOrEmpty(this.titleResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803243U, ULSCat.msoulscat_WSS_General, "titleResourceKey", typeof(ArgumentException));
				}
				if (this.actionTitleResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
					{
						this.actionTitleResource = this.actionList.UserResources[this.titleResourceKey];
					}
					if (this.actionTitleResource == null)
					{
						this.actionTitleResource = new SPUserResource(this.titleResourceKey, this.actionTitle, SPResourceType.SingleLine, this.actionList);
					}
					this.actionTitleResource.Class = SPResourceCategory.UserCustomActionTitle;
				}
				return this.actionTitleResource;
			}
		}

		// Token: 0x170048CC RID: 18636
		// (get) Token: 0x0600EE34 RID: 60980 RVA: 0x005D5B5C File Offset: 0x005D3D5C
		public override SPUserResource DescriptionResource
		{
			get
			{
				if (this.actionList == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803244U, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
				}
				if (string.IsNullOrEmpty(this.descriptionResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803245U, ULSCat.msoulscat_WSS_General, "descriptionResourceKey", typeof(ArgumentException));
				}
				if (this.actionDescriptionResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
					{
						this.actionDescriptionResource = this.actionList.UserResources[this.descriptionResourceKey];
					}
					if (this.actionDescriptionResource == null)
					{
						this.actionDescriptionResource = new SPUserResource(this.descriptionResourceKey, this.actionDescription, SPResourceType.MultiLine, this.actionList);
					}
					this.actionDescriptionResource.Class = SPResourceCategory.UserCustomActionDescription;
				}
				return this.actionDescriptionResource;
			}
		}

		// Token: 0x170048CD RID: 18637
		// (get) Token: 0x0600EE35 RID: 60981 RVA: 0x005D5C34 File Offset: 0x005D3E34
		public override SPUserResource CommandUIExtensionResource
		{
			get
			{
				if (this.actionList == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1668100209U, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
				}
				if (string.IsNullOrEmpty(this.commandUIExtensionResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1668100210U, ULSCat.msoulscat_WSS_General, "commandUIExtensionResourceKey", typeof(ArgumentException));
				}
				if (this.actionCommandUIExtensionResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
					{
						this.actionCommandUIExtensionResource = this.actionList.UserResources[this.commandUIExtensionResourceKey];
					}
					if (this.actionCommandUIExtensionResource == null)
					{
						this.actionCommandUIExtensionResource = new SPUserResource(this.commandUIExtensionResourceKey, this.actionCommandUIXml, SPResourceType.MultiLine, this.actionList);
					}
					this.actionCommandUIExtensionResource.Class = SPResourceCategory.UserCustomActionCommandUIExtension;
				}
				return this.actionCommandUIExtensionResource;
			}
		}

		// Token: 0x170048CE RID: 18638
		// (get) Token: 0x0600EE37 RID: 60983 RVA: 0x005D5D45 File Offset: 0x005D3F45
		// (set) Token: 0x0600EE36 RID: 60982 RVA: 0x005D5D0C File Offset: 0x005D3F0C
		public override SPUserCustomActionRegistrationType RegistrationType
		{
			get
			{
				return this.actionRegistrationType;
			}
			set
			{
				string @string = SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", new object[] { this.actionRegistrationType.ToString() });
				throw new NotSupportedException(@string);
			}
		}

		// Token: 0x170048CF RID: 18639
		// (get) Token: 0x0600EE39 RID: 60985 RVA: 0x005D5D7F File Offset: 0x005D3F7F
		// (set) Token: 0x0600EE38 RID: 60984 RVA: 0x005D5D50 File Offset: 0x005D3F50
		public override string RegistrationId
		{
			get
			{
				return this.actionRegistrationId;
			}
			set
			{
				string @string = SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", new object[] { this.actionRegistrationId });
				throw new NotSupportedException(@string);
			}
		}

		// Token: 0x170048D0 RID: 18640
		// (get) Token: 0x0600EE3A RID: 60986 RVA: 0x005D5D87 File Offset: 0x005D3F87
		internal override Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this, this.actionScope, this.actionList);
			}
		}

		// Token: 0x170048D1 RID: 18641
		// (get) Token: 0x0600EE3B RID: 60987 RVA: 0x005D5D9B File Offset: 0x005D3F9B
		internal override string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetUserCustomActionCanonicalId(this, this.actionScope, this.actionList);
			}
		}

		// Token: 0x0600EE3C RID: 60988 RVA: 0x005D5DB0 File Offset: 0x005D3FB0
		public override void Update()
		{
			if (this.actionList == null || base.Web == null || base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565621U, ULSCat.msoulscat_WSS_General, "list | web | site", typeof(ArgumentException));
			}
			SPListUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, this.actionList);
			if (string.Compare(this.Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1714974057U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", new object[]
				{
					"Location",
					base.Id.ToString("B"),
					"!ScriptLink"
				});
			}
			bool isSavedYet = base.IsSavedYet;
			base.Update();
			if (!isSavedYet)
			{
				if (!base.Web.HasListScopedUserCustomActions)
				{
					base.Web.HasListScopedUserCustomActions = true;
				}
				if (!this.actionList.HasListScopedUserCustomActions)
				{
					this.actionList.HasListScopedUserCustomActions = true;
					this.actionList.Update();
				}
			}
		}

		// Token: 0x0600EE3D RID: 60989 RVA: 0x005D5EA4 File Offset: 0x005D40A4
		public override void Delete()
		{
			int num = 0;
			int num2 = 0;
			if (this.actionList == null || base.Web == null || base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565808U, ULSCat.msoulscat_WSS_General, "list | web | site", typeof(ArgumentException));
			}
			SPListUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, this.actionList);
			base.Delete(out num, out num2);
			if (num2 == 0)
			{
				base.Web.HasListScopedUserCustomActions = false;
			}
			if (num == 0)
			{
				this.actionList.HasListScopedUserCustomActions = false;
				this.actionList.Update();
			}
		}

		// Token: 0x0600EE3E RID: 60990 RVA: 0x005D5F2B File Offset: 0x005D412B
		internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPList list)
		{
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(926509673U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
			}
			SPSecurity.ValidateSecurityOnOperation(code, list);
		}

		// Token: 0x0600EE3F RID: 60991 RVA: 0x005D5F58 File Offset: 0x005D4158
		internal static void UpdateListUserCustomActionFlag(SPSite site, SPWeb web, SPList list)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365384U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
			}
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365385U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365386U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentNullException));
			}
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateListCustomActionFlag(new Guid?(site.ID), new Guid?(web.ID), new Guid?(list.ID), new bool?(true)))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2365387U, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", new object[] { "proc_UpdateListCustomActionFlag" });
				}
			}
		}

		// Token: 0x0600EE40 RID: 60992 RVA: 0x005D6054 File Offset: 0x005D4254
		internal override void CheckACPPermissionsForCurrentUser()
		{
			if (this.actionScope != SPUserCustomActionScope.List)
			{
				throw new ArgumentException("SPListUserCustomAction.CheckACPPermissionsForCurrentUser: Scope is not List, or actionList is null");
			}
			if (!this.actionList.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages, false))
			{
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x04009570 RID: 38256
		private SPList actionList;
	}
}
