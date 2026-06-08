using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x02001689 RID: 5769
	[ClientCallableType(Name = "UserCustomAction", ServerTypeId = "{232F8709-5DFD-44cf-A35B-7D8538C9336E}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/UserCustomActions({usercustomactionid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUserCustomAction
	{
		// Token: 0x0600EA59 RID: 59993 RVA: 0x005BAE64 File Offset: 0x005B9064
		internal SPUserCustomAction()
		{
		}

		// Token: 0x17004798 RID: 18328
		// (get) Token: 0x0600EA5A RID: 59994 RVA: 0x005BAEC0 File Offset: 0x005B90C0
		public Version VersionOfUserCustomAction
		{
			get
			{
				return SPUtility.CanonicalizeVersion(this.versionOfAction);
			}
		}

		// Token: 0x17004799 RID: 18329
		// (get) Token: 0x0600EA5C RID: 59996 RVA: 0x005BAED6 File Offset: 0x005B90D6
		// (set) Token: 0x0600EA5B RID: 59995 RVA: 0x005BAECD File Offset: 0x005B90CD
		[ClientCallableProperty]
		public string Name
		{
			get
			{
				return this.actionName;
			}
			set
			{
				this.actionName = value;
			}
		}

		// Token: 0x1700479A RID: 18330
		// (get) Token: 0x0600EA5E RID: 59998 RVA: 0x005BAF30 File Offset: 0x005B9130
		// (set) Token: 0x0600EA5D RID: 59997 RVA: 0x005BAEE0 File Offset: 0x005B90E0
		[ClientCallableProperty]
		public string Title
		{
			get
			{
				if (this.actionWeb == null || CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					return this.actionTitle;
				}
				return this.TitleResource.Value;
			}
			set
			{
				this.TitleResource.Value = value;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					this.actionTitle = value;
				}
				if (string.IsNullOrEmpty(this.actionTitle))
				{
					this.actionTitle = value;
				}
			}
		}

		// Token: 0x1700479B RID: 18331
		// (get) Token: 0x0600EA5F RID: 59999 RVA: 0x005BAF68 File Offset: 0x005B9168
		[ClientCallable]
		public virtual SPUserResource TitleResource
		{
			get
			{
				if (string.IsNullOrEmpty(this.titleResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803246U, ULSCat.msoulscat_WSS_General, "titleResourceKey", typeof(ArgumentException));
				}
				if (this.actionTitleResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID)
					{
						this.actionTitleResource = this.Web.UserResources[this.titleResourceKey];
					}
					if (this.actionTitleResource == null)
					{
						this.actionTitleResource = new SPUserResource(this.titleResourceKey, this.actionTitle, SPResourceType.SingleLine, this.Web);
					}
					this.actionTitleResource.Class = SPResourceCategory.UserCustomActionTitle;
				}
				return this.actionTitleResource;
			}
		}

		// Token: 0x1700479C RID: 18332
		// (get) Token: 0x0600EA61 RID: 60001 RVA: 0x005BB068 File Offset: 0x005B9268
		// (set) Token: 0x0600EA60 RID: 60000 RVA: 0x005BB018 File Offset: 0x005B9218
		[ClientCallableProperty]
		public string Description
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					return this.actionDescription;
				}
				return this.DescriptionResource.Value;
			}
			set
			{
				this.DescriptionResource.Value = value;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					this.actionDescription = value;
				}
				if (string.IsNullOrEmpty(this.actionDescription))
				{
					this.actionDescription = value;
				}
			}
		}

		// Token: 0x1700479D RID: 18333
		// (get) Token: 0x0600EA62 RID: 60002 RVA: 0x005BB098 File Offset: 0x005B9298
		[ClientCallable]
		public virtual SPUserResource DescriptionResource
		{
			get
			{
				if (string.IsNullOrEmpty(this.descriptionResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803247U, ULSCat.msoulscat_WSS_General, "descriptionResourceKey", typeof(ArgumentException));
				}
				if (this.actionDescriptionResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID)
					{
						this.actionDescriptionResource = this.Web.UserResources[this.descriptionResourceKey];
					}
					if (this.actionDescriptionResource == null)
					{
						this.actionDescriptionResource = new SPUserResource(this.descriptionResourceKey, this.actionDescription, SPResourceType.MultiLine, this.Web);
					}
					this.actionDescriptionResource.Class = SPResourceCategory.UserCustomActionDescription;
				}
				return this.actionDescriptionResource;
			}
		}

		// Token: 0x1700479E RID: 18334
		// (get) Token: 0x0600EA63 RID: 60003 RVA: 0x005BB148 File Offset: 0x005B9348
		[ClientCallableProperty]
		public SPUserCustomActionScope Scope
		{
			get
			{
				return this.actionScope;
			}
		}

		// Token: 0x1700479F RID: 18335
		// (get) Token: 0x0600EA65 RID: 60005 RVA: 0x005BB1A6 File Offset: 0x005B93A6
		// (set) Token: 0x0600EA64 RID: 60004 RVA: 0x005BB150 File Offset: 0x005B9350
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 65536)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
		[ClientCallableProperty]
		public int Sequence
		{
			get
			{
				return this.actionSequence;
			}
			set
			{
				if (!this.IsValidSequence(value))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(892566067U, ULSCat.msoulscat_WSS_General, "ValueRangeValidationError", new object[]
					{
						"0",
						65536.ToString(CultureInfo.InvariantCulture)
					});
				}
				this.actionSequence = value;
			}
		}

		// Token: 0x170047A0 RID: 18336
		// (get) Token: 0x0600EA66 RID: 60006 RVA: 0x005BB1AE File Offset: 0x005B93AE
		[ClientCallableProperty]
		public Guid Id
		{
			get
			{
				if (this.actionId.Equals(Guid.Empty))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803248U, ULSCat.msoulscat_WSS_General, "actionId", typeof(ArgumentException));
				}
				return this.actionId;
			}
		}

		// Token: 0x170047A1 RID: 18337
		// (get) Token: 0x0600EA68 RID: 60008 RVA: 0x005BB1EF File Offset: 0x005B93EF
		// (set) Token: 0x0600EA67 RID: 60007 RVA: 0x005BB1E6 File Offset: 0x005B93E6
		[ClientCallableConstraint(FixedId = "validUrl", Type = ClientCallableConstraintType.Custom, Value = "MUST be NULL or a server-relative URL or an absolute URL.")]
		[ClientCallableProperty]
		public virtual string ImageUrl
		{
			get
			{
				return this.actionImageUrl;
			}
			set
			{
				this.actionImageUrl = value;
			}
		}

		// Token: 0x170047A2 RID: 18338
		// (get) Token: 0x0600EA6A RID: 60010 RVA: 0x005BB200 File Offset: 0x005B9400
		// (set) Token: 0x0600EA69 RID: 60009 RVA: 0x005BB1F7 File Offset: 0x005B93F7
		[ClientCallableProperty]
		public virtual SPUserCustomActionRegistrationType RegistrationType
		{
			get
			{
				return this.actionRegistrationType;
			}
			set
			{
				this.actionRegistrationType = value;
			}
		}

		// Token: 0x170047A3 RID: 18339
		// (get) Token: 0x0600EA6C RID: 60012 RVA: 0x005BB211 File Offset: 0x005B9411
		// (set) Token: 0x0600EA6B RID: 60011 RVA: 0x005BB208 File Offset: 0x005B9408
		[ClientCallableProperty]
		public virtual string RegistrationId
		{
			get
			{
				return this.actionRegistrationId;
			}
			set
			{
				this.actionRegistrationId = value;
			}
		}

		// Token: 0x170047A4 RID: 18340
		// (get) Token: 0x0600EA6E RID: 60014 RVA: 0x005BB222 File Offset: 0x005B9422
		// (set) Token: 0x0600EA6D RID: 60013 RVA: 0x005BB219 File Offset: 0x005B9419
		[ClientCallableConstraint(FixedId = "validUrlorNull", Type = ClientCallableConstraintType.Custom, Value = "It MUST be NULL or a server-relative url.")]
		[ClientCallableProperty]
		public virtual string Url
		{
			get
			{
				return this.actionUrl;
			}
			set
			{
				this.actionUrl = value;
			}
		}

		// Token: 0x170047A5 RID: 18341
		// (get) Token: 0x0600EA70 RID: 60016 RVA: 0x005BB233 File Offset: 0x005B9433
		// (set) Token: 0x0600EA6F RID: 60015 RVA: 0x005BB22A File Offset: 0x005B942A
		[ClientCallableProperty]
		public virtual string Location
		{
			get
			{
				return this.actionLocation;
			}
			set
			{
				this.actionLocation = value;
			}
		}

		// Token: 0x170047A6 RID: 18342
		// (get) Token: 0x0600EA71 RID: 60017 RVA: 0x005BB23C File Offset: 0x005B943C
		// (set) Token: 0x0600EA72 RID: 60018 RVA: 0x005BB2B8 File Offset: 0x005B94B8
		[ClientCallableProperty(IsBeta = true)]
		public virtual Guid ClientSideComponentId
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(this.clientSideComponentId))
				{
					Guid guid;
					if (Guid.TryParse(this.clientSideComponentId, out guid))
					{
						return guid;
					}
					ULS.SendTraceTag(21607906U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to Get SPUserCustomAction.ClientSideComponentId for user custom action {0}, id '{1} at web {2}', it has invalid value as Guid.", new object[]
					{
						this.Title,
						this.Id.ToString(),
						this.Web.Url
					});
				}
				return Guid.Empty;
			}
			set
			{
				try
				{
					this.clientSideComponentId = value.ToString();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21607907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to Set SPUserCustomAction.ClientSideComponentId for user custom action {0}, id '{1}' at web {2}, exception: {3}", new object[]
					{
						this.Title,
						this.Id.ToString(),
						this.Web.Url,
						ex
					});
					throw;
				}
			}
		}

		// Token: 0x170047A7 RID: 18343
		// (get) Token: 0x0600EA73 RID: 60019 RVA: 0x005BB340 File Offset: 0x005B9540
		// (set) Token: 0x0600EA74 RID: 60020 RVA: 0x005BB351 File Offset: 0x005B9551
		[ClientCallableProperty(IsBeta = true)]
		public virtual string ClientSideComponentProperties
		{
			get
			{
				return this.clientSideComponentProperties ?? "";
			}
			set
			{
				this.clientSideComponentProperties = value ?? "";
			}
		}

		// Token: 0x170047A8 RID: 18344
		// (get) Token: 0x0600EA76 RID: 60022 RVA: 0x005BB36C File Offset: 0x005B956C
		// (set) Token: 0x0600EA75 RID: 60021 RVA: 0x005BB363 File Offset: 0x005B9563
		[ClientCallableProperty]
		[ClientCallableConstraint(FixedId = "validUrl", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a server-relative url.")]
		public virtual string ScriptSrc
		{
			get
			{
				return this.actionScriptSrc;
			}
			set
			{
				this.actionScriptSrc = value;
			}
		}

		// Token: 0x170047A9 RID: 18345
		// (get) Token: 0x0600EA78 RID: 60024 RVA: 0x005BB37D File Offset: 0x005B957D
		// (set) Token: 0x0600EA77 RID: 60023 RVA: 0x005BB374 File Offset: 0x005B9574
		[ClientCallableProperty]
		public virtual string ScriptBlock
		{
			get
			{
				return this.actionScriptBlock;
			}
			set
			{
				this.actionScriptBlock = value;
			}
		}

		// Token: 0x170047AA RID: 18346
		// (get) Token: 0x0600EA7A RID: 60026 RVA: 0x005BB38E File Offset: 0x005B958E
		// (set) Token: 0x0600EA79 RID: 60025 RVA: 0x005BB385 File Offset: 0x005B9585
		[ClientCallableProperty]
		public virtual string Group
		{
			get
			{
				return this.actionGroup;
			}
			set
			{
				this.actionGroup = value;
			}
		}

		// Token: 0x170047AB RID: 18347
		// (get) Token: 0x0600EA7C RID: 60028 RVA: 0x005BB39F File Offset: 0x005B959F
		// (set) Token: 0x0600EA7B RID: 60027 RVA: 0x005BB396 File Offset: 0x005B9596
		public virtual SPBasePermissions Rights
		{
			get
			{
				return this.actionRights;
			}
			set
			{
				this.actionRights = value;
			}
		}

		// Token: 0x170047AC RID: 18348
		// (get) Token: 0x0600EA7E RID: 60030 RVA: 0x005BB410 File Offset: 0x005B9610
		// (set) Token: 0x0600EA7D RID: 60029 RVA: 0x005BB3A8 File Offset: 0x005B95A8
		[ClientCallableProperty]
		[ClientCallableConstraint(FixedId = "validXML", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid XML document.")]
		public string CommandUIExtension
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					return this.actionCommandUIXml;
				}
				return this.CommandUIExtensionResource.Value;
			}
			set
			{
				XmlDocument xmlDocument = this.LoadCommandUIXmlFromString(value);
				if (xmlDocument == null)
				{
					this.actionCommandUIXml = null;
					return;
				}
				this.CommandUIExtensionResource.Value = xmlDocument.OuterXml;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID)
				{
					this.actionCommandUIXml = value;
				}
				if (string.IsNullOrEmpty(this.actionCommandUIXml))
				{
					this.actionCommandUIXml = value;
				}
			}
		}

		// Token: 0x170047AD RID: 18349
		// (get) Token: 0x0600EA7F RID: 60031 RVA: 0x005BB440 File Offset: 0x005B9640
		public virtual SPUserResource CommandUIExtensionResource
		{
			get
			{
				if (string.IsNullOrEmpty(this.commandUIExtensionResourceKey))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1652109928U, ULSCat.msoulscat_WSS_General, "commandUIExtensionResourceKey", typeof(ArgumentException));
				}
				if (this.actionCommandUIExtensionResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID)
					{
						this.actionCommandUIExtensionResource = this.Web.UserResources[this.commandUIExtensionResourceKey];
					}
					if (this.actionCommandUIExtensionResource == null)
					{
						this.actionCommandUIExtensionResource = new SPUserResource(this.commandUIExtensionResourceKey, this.actionCommandUIXml, SPResourceType.MultiLine, this.Web);
					}
					this.actionCommandUIExtensionResource.Class = SPResourceCategory.UserCustomActionCommandUIExtension;
				}
				return this.actionCommandUIExtensionResource;
			}
		}

		// Token: 0x170047AE RID: 18350
		// (set) Token: 0x0600EA80 RID: 60032 RVA: 0x005BB4F0 File Offset: 0x005B96F0
		internal Guid FeatureId
		{
			set
			{
				this.actionFeatureId = value;
			}
		}

		// Token: 0x170047AF RID: 18351
		// (set) Token: 0x0600EA81 RID: 60033 RVA: 0x005BB4F9 File Offset: 0x005B96F9
		internal Guid AppInstanceId
		{
			set
			{
				this.appInstanceId = value;
			}
		}

		// Token: 0x170047B0 RID: 18352
		// (get) Token: 0x0600EA82 RID: 60034 RVA: 0x005BB502 File Offset: 0x005B9702
		// (set) Token: 0x0600EA83 RID: 60035 RVA: 0x005BB50A File Offset: 0x005B970A
		internal Guid? SolutionWebId
		{
			get
			{
				return this.solutionWebId;
			}
			set
			{
				this.solutionWebId = value;
			}
		}

		// Token: 0x170047B1 RID: 18353
		// (set) Token: 0x0600EA84 RID: 60036 RVA: 0x005BB513 File Offset: 0x005B9713
		internal Guid? SolutionId
		{
			set
			{
				this.solutionId = value;
			}
		}

		// Token: 0x170047B2 RID: 18354
		// (set) Token: 0x0600EA85 RID: 60037 RVA: 0x005BB51C File Offset: 0x005B971C
		internal SPSolutionLevel SolutionLevel
		{
			set
			{
				this.solutionLevel = value;
			}
		}

		// Token: 0x170047B3 RID: 18355
		// (get) Token: 0x0600EA86 RID: 60038 RVA: 0x005BB525 File Offset: 0x005B9725
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "VersionOfUserCustomAction")]
		internal string VersionOfUserCustomAction_Client
		{
			get
			{
				return this.VersionOfUserCustomAction.ToString();
			}
		}

		// Token: 0x170047B4 RID: 18356
		// (get) Token: 0x0600EA87 RID: 60039 RVA: 0x005BB532 File Offset: 0x005B9732
		// (set) Token: 0x0600EA88 RID: 60040 RVA: 0x005BB53F File Offset: 0x005B973F
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "Rights")]
		internal SPBasePermissions_Client Rights_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.actionRights);
			}
			set
			{
				this.actionRights = value.BasePermissions;
			}
		}

		// Token: 0x170047B5 RID: 18357
		// (get) Token: 0x0600EA89 RID: 60041 RVA: 0x005BB54D File Offset: 0x005B974D
		internal virtual Uri ObjectUrlPath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170047B6 RID: 18358
		// (get) Token: 0x0600EA8A RID: 60042 RVA: 0x005BB554 File Offset: 0x005B9754
		internal virtual string CanonicalId
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170047B7 RID: 18359
		// (get) Token: 0x0600EA8B RID: 60043 RVA: 0x005BB55B File Offset: 0x005B975B
		internal Guid SiteId
		{
			get
			{
				if (this.actionSite == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892566068U, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
				}
				return this.actionSite.ID;
			}
		}

		// Token: 0x170047B8 RID: 18360
		// (get) Token: 0x0600EA8C RID: 60044 RVA: 0x005BB590 File Offset: 0x005B9790
		internal Guid WebId
		{
			get
			{
				if (this.actionWeb == null)
				{
					if (SPUserCustomActionScope.Site != this.actionScope)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(963803249U, ULSCat.msoulscat_WSS_General, "actionScope", typeof(ArgumentException));
					}
					if (this.actionSite == null)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(963803250U, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
					}
					return Guid.Empty;
				}
				return this.actionWeb.ID;
			}
		}

		// Token: 0x170047B9 RID: 18361
		// (get) Token: 0x0600EA8D RID: 60045 RVA: 0x005BB603 File Offset: 0x005B9803
		internal bool IsSavedYet
		{
			get
			{
				return this.saved;
			}
		}

		// Token: 0x170047BA RID: 18362
		// (get) Token: 0x0600EA8E RID: 60046 RVA: 0x005BB60B File Offset: 0x005B980B
		internal SPSite Site
		{
			get
			{
				if (this.actionSite == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803251U, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
				}
				return this.actionSite;
			}
		}

		// Token: 0x170047BB RID: 18363
		// (get) Token: 0x0600EA8F RID: 60047 RVA: 0x005BB63C File Offset: 0x005B983C
		internal SPWeb Web
		{
			get
			{
				if (this.actionWeb == null)
				{
					if (SPUserCustomActionScope.Site != this.actionScope)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(963803252U, ULSCat.msoulscat_WSS_General, "actionScope", typeof(ArgumentException));
					}
					if (this.actionSite == null)
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(963803253U, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
					}
					return this.actionSite.RootWeb;
				}
				return this.actionWeb;
			}
		}

		// Token: 0x170047BC RID: 18364
		// (get) Token: 0x0600EA90 RID: 60048 RVA: 0x005BB6B0 File Offset: 0x005B98B0
		internal bool IsClientSide
		{
			get
			{
				return !string.IsNullOrWhiteSpace(this.Location) && this.Location.StartsWith("ClientSideExtension.", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x0600EA91 RID: 60049 RVA: 0x005BB6D4 File Offset: 0x005B98D4
		[ClientCallableMethod(ReturnThisObjectState = true)]
		[ClientCallableExceptionConstraint(Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
		public virtual void Update()
		{
			if (!this.IsClientSide)
			{
				this.CheckACPPermissionsForCurrentUser();
			}
			this.ValidateClientSideAction();
			int num = 0;
			if (string.Compare(this.Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0 && (!string.IsNullOrEmpty(this.RegistrationId) || this.RegistrationType != SPUserCustomActionRegistrationType.None || !string.IsNullOrEmpty(this.CommandUIExtension) || !string.IsNullOrEmpty(this.RegistrationId)))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1714974058U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfScriptLink", new object[0]);
			}
			this.currentCustomActionElement = null;
			this.defaultWebLanguageXmlProperties = null;
			string text = this.Validate();
			Version version = SPUtility.CanonicalizeVersion(this.versionOfAction);
			int num2 = 0;
			if (2147483647 != version.Build)
			{
				num2 = version.Build + 1;
			}
			Version version2 = new Version(version.Major, version.Minor, num2, version.Revision);
			this.versionOfAction = SPUtility.CanonicalizeVersion(version2).ToString();
			SqlSession sqlSession = this.actionSite.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddOrUpdateCustomAction(new Guid?(this.actionId), new Guid?(this.actionScopeId), new Guid?(this.SiteId), new Guid?(this.WebId), new Guid?(this.actionFeatureId), this.solutionId, this.solutionWebId, new int?((int)this.solutionLevel), new int?((int)this.actionScope), text, this.versionOfAction))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				num = spsqlCommand.ReturnValue;
			}
			if (num != 0)
			{
				if (212 == num)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(943011681U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSaveSiteCollectionLocked", new object[] { this.actionId.ToString("B") });
				}
				else if (1816 == num)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(943011682U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSaveSiteCollectionQuota", new object[] { this.actionId.ToString("B") });
				}
				else
				{
					SPUtility.ThrowSPExceptionWithTraceTag(892566069U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSave", new object[]
					{
						this.actionId.ToString("B"),
						num
					});
				}
			}
			if (this.actionTitleResource != null)
			{
				this.actionTitleResource.UpdateInternal();
			}
			if (this.actionDescriptionResource != null)
			{
				this.actionDescriptionResource.UpdateInternal();
			}
			if (this.actionCommandUIExtensionResource != null)
			{
				this.actionCommandUIExtensionResource.UpdateInternal();
			}
			this.saved = true;
			ULS.SendTraceTag(20301218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserCustomAction updated. Id: {0}. ScopeId: {1}. ScopeType: {2}. Feature: {3}. Solution: {4}. SolutionWeb: {5}. SolutionLevel: {6}.", new object[] { this.actionId, this.actionScopeId, this.actionScope, this.actionFeatureId, this.solutionId, this.solutionWebId, this.solutionLevel });
		}

		// Token: 0x0600EA92 RID: 60050 RVA: 0x005BB9E8 File Offset: 0x005B9BE8
		[ClientCallableExceptionConstraint(Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public virtual void Delete()
		{
			int num = 0;
			int num2 = 0;
			this.Delete(out num, out num2);
		}

		// Token: 0x0600EA93 RID: 60051 RVA: 0x005BBA04 File Offset: 0x005B9C04
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual string Validate()
		{
			if (this.actionSite == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566070U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			if (this.actionScopeId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566071U, ULSCat.msoulscat_WSS_General, "scopeId", typeof(ArgumentException));
			}
			if (this.actionId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566113U, ULSCat.msoulscat_WSS_General, "id", typeof(ArgumentException));
			}
			if (SPUserCustomActionScope.List != this.actionScope && SPUserCustomActionScope.Web != this.actionScope && SPUserCustomActionScope.Site != this.actionScope)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566114U, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(this.actionLocation))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892566116U, ULSCat.msoulscat_WSS_General, "PropertyRequired", new object[] { "Location" });
			}
			if (!string.IsNullOrEmpty(this.ScriptSrc) && string.Compare(this.actionLocation, "ScriptLink", StringComparison.Ordinal) != 0)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1633955938U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionScriptUsage", new object[] { "ScriptSrc", "ScriptLink" });
			}
			if (!string.IsNullOrEmpty(this.ScriptBlock) && string.Compare(this.actionLocation, "ScriptLink", StringComparison.Ordinal) != 0)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1633955939U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionScriptUsage", new object[] { "ScriptBlock", "ScriptLink" });
			}
			if (string.IsNullOrEmpty(this.versionOfAction))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566117U, ULSCat.msoulscat_WSS_General, "versionOfAction", typeof(ArgumentException));
			}
			string text = this.SerializePropertiesToXml(this.Web.UICulture);
			this.ValidateSerializedXmlProperties(text);
			return text;
		}

		// Token: 0x0600EA94 RID: 60052 RVA: 0x005BBBE0 File Offset: 0x005B9DE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMemberOutParam)]
		protected void Delete(out int scopeRecordsRemaining, out int parentScopeRecordsRemaining)
		{
			if (this.actionSite == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566118U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			if (this.actionParent == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566119U, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
			}
			scopeRecordsRemaining = -1;
			parentScopeRecordsRemaining = -1;
			if (this.saved)
			{
				SqlSession sqlSession = this.actionSite.SqlSession;
				bool flag = false;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteCustomAction(new Guid?(this.actionId), new Guid?(this.actionScopeId), new Guid?(this.SiteId), new Guid?(this.WebId), new int?((int)this.solutionLevel), new Guid?(this.Web.ID), new int?((int)this.actionScope)))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (2 != sqlDataReader.FieldCount)
							{
								sqlDataReader.NextResult();
							}
							else
							{
								if (flag)
								{
									ULS.SendTraceTag(892566120U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The remaining book keeping variables have already been set after deleting a SPUserCustomAction");
									SPUtility.ThrowSPExceptionWithTraceTag(892566122U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", new object[] { this.actionId.ToString("B") });
								}
								if (!sqlDataReader.HasRows)
								{
									ULS.SendTraceTag(892566123U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The row indicating the remaining records was not returned after deleting a SPUserCustomAction");
									SPUtility.ThrowSPExceptionWithTraceTag(892566125U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", new object[] { this.actionId.ToString("B") });
								}
								if (string.Compare(sqlDataReader.GetName(0), "ScopeCount", true, CultureInfo.InvariantCulture) != 0)
								{
									ULS.SendTraceTag(892566130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The ScopeCount column was not found after deleting a SPUserCustomAction");
									SPUtility.ThrowSPExceptionWithTraceTag(892612713U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", new object[] { this.actionId.ToString("B") });
								}
								if (string.Compare(sqlDataReader.GetName(1), "ParentScopeCount", true, CultureInfo.InvariantCulture) != 0)
								{
									ULS.SendTraceTag(892612717U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The ParentScopeCount column was not found after deleting a SPUserCustomAction");
									SPUtility.ThrowSPExceptionWithTraceTag(892612718U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", new object[] { this.actionId.ToString("B") });
								}
								scopeRecordsRemaining = (int)sqlDataReader[0];
								parentScopeRecordsRemaining = (int)sqlDataReader[1];
								flag = true;
							}
						}
					}
					if (spsqlCommand.ReturnValue != 0)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(892612726U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToDelete", new object[]
						{
							this.actionId.ToString("B"),
							spsqlCommand.ReturnValue
						});
					}
				}
				this.saved = false;
			}
			this.actionParent.Dirty = true;
		}

		// Token: 0x0600EA95 RID: 60053 RVA: 0x005BBF08 File Offset: 0x005BA108
		internal void CopyFrom(SPUserCustomAction toCopy)
		{
			if (toCopy == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603057U, ULSCat.msoulscat_WSS_General, "toCopy", typeof(ArgumentException));
			}
			this.actionDescription = toCopy.actionDescription;
			this.actionTitle = toCopy.actionTitle;
			this.actionGroup = toCopy.actionGroup;
			this.actionImageUrl = toCopy.actionImageUrl;
			this.actionLocation = toCopy.actionLocation;
			this.actionScriptSrc = toCopy.actionScriptSrc;
			this.actionScriptBlock = toCopy.actionScriptBlock;
			this.actionRegistrationType = toCopy.actionRegistrationType;
			this.actionRegistrationId = toCopy.actionRegistrationId;
			this.actionName = toCopy.actionName;
			this.actionSequence = toCopy.actionSequence;
			this.actionUrl = toCopy.actionUrl;
			this.clientSideComponentId = toCopy.clientSideComponentId;
			this.clientSideComponentProperties = toCopy.clientSideComponentProperties;
			this.actionRights = toCopy.actionRights;
			this.actionCommandUIXml = toCopy.actionCommandUIXml;
		}

		// Token: 0x0600EA96 RID: 60054 RVA: 0x005BBFF8 File Offset: 0x005BA1F8
		internal void InitializeNew(Guid scopeId, SPSite site, SPWeb web, SPUserCustomActionScope scope, SPUserCustomActionCollection parent)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612729U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			if (parent == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612730U, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
			}
			if (SPUserCustomActionScope.List != scope && SPUserCustomActionScope.Site != scope && SPUserCustomActionScope.Web != scope)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612961U, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
			}
			this.actionSite = site;
			this.actionWeb = web;
			this.actionId = Guid.NewGuid();
			this.titleResourceKey = this.BuildResourceKey("_Title");
			this.descriptionResourceKey = this.BuildResourceKey("_Description");
			this.commandUIExtensionResourceKey = this.BuildResourceKey("_CUIExtension");
			this.actionScopeId = scopeId;
			this.actionScope = scope;
			this.actionParent = parent;
			this.saved = false;
			this.versionOfAction = SPUtility.CanonicalizeVersion(Assembly.GetExecutingAssembly().GetName().Version).ToString();
			this.actionRights = SPBasePermissions.EmptyMask;
		}

		// Token: 0x0600EA97 RID: 60055 RVA: 0x005BC108 File Offset: 0x005BA308
		internal void InitializeFromMarkup(Guid id, Guid scopeId, SPSite site, SPWeb web, SPUserCustomActionScope scope, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid initialSolutionWebId)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612962U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			if (id.Equals(Guid.Empty))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892612963U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", new object[]
				{
					"Id",
					string.Empty,
					typeof(Guid).ToString()
				});
			}
			if (scopeId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1681290593U, ULSCat.msoulscat_WSS_General, "scopeId", typeof(ArgumentException));
			}
			if (parent == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612970U, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(version))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1681290594U, ULSCat.msoulscat_WSS_General, "version", typeof(ArgumentException));
			}
			this.actionSite = site;
			this.actionWeb = web;
			this.actionId = id;
			this.titleResourceKey = this.BuildResourceKey("_Title");
			this.actionScopeId = scopeId;
			this.actionScope = scope;
			this.descriptionResourceKey = this.BuildResourceKey("_Description");
			this.actionParent = parent;
			this.versionOfAction = version;
			this.commandUIExtensionResourceKey = this.BuildResourceKey("_CUIExtension");
			this.DeserializePropertiesFromXml(xmlProperties);
			this.saved = markupIsFromDataBase;
			this.solutionWebId = new Guid?(initialSolutionWebId);
		}

		// Token: 0x0600EA98 RID: 60056 RVA: 0x005BC27C File Offset: 0x005BA47C
		internal SPCustomActionElement CreateSPCustomActionElementFromSPUserCustomAction(CultureInfo culture)
		{
			if (this.currentCustomActionElement != null)
			{
				return this.currentCustomActionElement;
			}
			XmlDocument xmlDocument = null;
			string text = string.Concat(new object[]
			{
				this.actionId,
				"|",
				this.versionOfAction,
				"|",
				culture.ToString()
			});
			SPXmlDocCache.TryGetValue(text, out xmlDocument);
			if (xmlDocument == null)
			{
				int num = 0;
				xmlDocument = new XmlDocument();
				if (!string.IsNullOrEmpty(this.defaultWebLanguageXmlProperties) && (CultureInfo.InvariantCulture == culture || culture.LCID == this.Web.UICulture.LCID))
				{
					num = this.defaultWebLanguageXmlProperties.Length;
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.defaultWebLanguageXmlProperties)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
						goto IL_0115;
					}
				}
				string text2 = this.SerializePropertiesToXml(culture);
				num = text2.Length;
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text2)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
				IL_0115:
				num = (num + text.Length) * 2;
				SPXmlDocCache.Add(text, xmlDocument, true, true, num);
			}
			this.currentCustomActionElement = new SPCustomActionElement
			{
				XmlDefinition = xmlDocument.DocumentElement.ChildNodes[0]
			};
			return this.currentCustomActionElement;
		}

		// Token: 0x0600EA99 RID: 60057 RVA: 0x005BC3FC File Offset: 0x005BA5FC
		private XmlDocument LoadCommandUIXmlFromString(string commandUI)
		{
			XmlDocument xmlDocument = null;
			if (!string.IsNullOrEmpty(commandUI))
			{
				StringReader stringReader = new StringReader(commandUI);
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument = new XmlDocument();
				XmlNodeType xmlNodeType = xmlTextReader.MoveToContent();
				if (xmlNodeType != XmlNodeType.Element)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(896101432U, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootElementNotFound", new object[] { "CommandUIExtension" });
				}
				XmlNode xmlNode = xmlDocument.ReadNode(xmlTextReader);
				if (xmlNode == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(896101433U, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootElementNotFound", new object[] { "CommandUIExtension" });
				}
				if (string.Compare("CommandUIExtension", xmlNode.Name, StringComparison.OrdinalIgnoreCase) != 0)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(896101473U, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootTagMismatchFromXmlData", new object[] { xmlNode.Name, "CommandUIExtension", "CommandUIExtension" });
				}
				xmlDocument.AppendChild(xmlNode);
			}
			return xmlDocument;
		}

		// Token: 0x0600EA9A RID: 60058 RVA: 0x005BC518 File Offset: 0x005BA718
		internal string SerializePropertiesToXml(CultureInfo culture)
		{
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.Unicode))
				{
					using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(streamWriter, new XmlWriterSettings
					{
						Encoding = Encoding.Unicode
					}), null))
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "Elements", "http://schemas.microsoft.com/sharepoint/"))
						{
							this.WritePropertiesToXml(scopedXmlWriter.Value, culture, null);
						}
					}
					using (StreamReader streamReader = new StreamReader(memoryStream, Encoding.Unicode))
					{
						memoryStream.Position = 0L;
						text = streamReader.ReadToEnd();
					}
				}
			}
			return text;
		}

		// Token: 0x0600EA9B RID: 60059 RVA: 0x005BC630 File Offset: 0x005BA830
		internal void WritePropertiesToXml(XmlWriter writer, CultureInfo culture, bool? isRootWebOnly)
		{
			writer.WriteStartElement("CustomAction");
			string valueForUICulture;
			string valueForUICulture2;
			string valueForUICulture3;
			if (CultureInfo.InvariantCulture == culture || culture.LCID == this.Web.UICulture.LCID)
			{
				valueForUICulture = this.actionDescription;
				valueForUICulture2 = this.actionTitle;
				valueForUICulture3 = this.actionCommandUIXml;
			}
			else
			{
				valueForUICulture = this.DescriptionResource.GetValueForUICulture(culture);
				valueForUICulture2 = this.TitleResource.GetValueForUICulture(culture);
				valueForUICulture3 = this.CommandUIExtensionResource.GetValueForUICulture(culture);
				if (string.IsNullOrEmpty(valueForUICulture))
				{
					valueForUICulture = this.actionDescription;
				}
				if (string.IsNullOrEmpty(valueForUICulture2))
				{
					valueForUICulture2 = this.actionTitle;
				}
				if (string.IsNullOrEmpty(valueForUICulture3))
				{
					valueForUICulture3 = this.actionCommandUIXml;
				}
			}
			if (!string.IsNullOrEmpty(valueForUICulture))
			{
				writer.WriteAttributeString("Description", valueForUICulture);
			}
			if (!string.IsNullOrEmpty(valueForUICulture2))
			{
				writer.WriteAttributeString("Title", valueForUICulture2);
			}
			if (!string.IsNullOrEmpty(this.actionGroup))
			{
				writer.WriteAttributeString("GroupId", this.actionGroup);
			}
			if (!string.IsNullOrEmpty(this.actionName))
			{
				writer.WriteAttributeString("Id", this.actionName);
			}
			else
			{
				writer.WriteAttributeString("Id", this.actionId.ToString("B"));
			}
			if (!string.IsNullOrEmpty(this.actionImageUrl))
			{
				writer.WriteAttributeString("ImageUrl", this.actionImageUrl);
			}
			writer.WriteAttributeString("Location", this.actionLocation);
			if (!string.IsNullOrEmpty(this.actionScriptSrc))
			{
				writer.WriteAttributeString("ScriptSrc", this.actionScriptSrc);
			}
			if (!string.IsNullOrEmpty(this.actionScriptBlock))
			{
				writer.WriteAttributeString("ScriptBlock", this.actionScriptBlock);
			}
			if (!string.IsNullOrEmpty(this.actionRegistrationId))
			{
				writer.WriteAttributeString("RegistrationId", this.actionRegistrationId);
			}
			if (!string.IsNullOrEmpty(this.clientSideComponentId))
			{
				writer.WriteAttributeString("ClientSideComponentId", this.clientSideComponentId);
			}
			if (!string.IsNullOrEmpty(this.clientSideComponentProperties))
			{
				writer.WriteAttributeString("ClientSideComponentProperties", this.clientSideComponentProperties);
			}
			if (this.actionRegistrationType != SPUserCustomActionRegistrationType.None)
			{
				writer.WriteAttributeString("RegistrationType", this.actionRegistrationType.ToString());
			}
			if (SPBasePermissions.EmptyMask != this.actionRights)
			{
				writer.WriteAttributeString("Rights", this.actionRights.ToString());
			}
			writer.WriteAttributeString("Sequence", this.actionSequence.ToString(CultureInfo.InvariantCulture));
			if (isRootWebOnly != null && isRootWebOnly.Value)
			{
				writer.WriteAttributeString("RootWebOnly", "TRUE");
			}
			string empty = string.Empty;
			string text;
			SPUserCustomActionFormatter.FixAppCustomActionIfNeeded(valueForUICulture3, out empty, this.appInstanceId, this.Web, this.hostWebDialog, this.hostWebDialogWidth, this.hostWebDialogHeight, this.actionTitle, this.actionUrl, out text);
			this.actionUrl = text;
			if (!string.IsNullOrEmpty(this.actionUrl))
			{
				writer.WriteStartElement("UrlAction");
				writer.WriteAttributeString("Url", this.actionUrl);
				writer.WriteEndElement();
			}
			if (!string.IsNullOrEmpty(valueForUICulture3))
			{
				writer.WriteRaw(empty);
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600EA9C RID: 60060 RVA: 0x005BC92C File Offset: 0x005BAB2C
		internal void DeserializePropertiesFromXml(string xmlProperties)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(xmlProperties))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612965U, ULSCat.msoulscat_WSS_General, "xmlProperties", typeof(ArgumentException));
			}
			using (StringReader stringReader = new StringReader(xmlProperties))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					while (xmlReader.Read())
					{
						if (xmlReader.IsStartElement("CustomAction"))
						{
							this.actionDescription = xmlReader.GetAttribute("Description");
							this.actionTitle = xmlReader.GetAttribute("Title");
							this.actionGroup = xmlReader.GetAttribute("GroupId");
							this.actionImageUrl = xmlReader.GetAttribute("ImageUrl");
							this.actionLocation = xmlReader.GetAttribute("Location");
							this.actionScriptSrc = xmlReader.GetAttribute("ScriptSrc");
							this.actionScriptBlock = xmlReader.GetAttribute("ScriptBlock");
							this.actionRegistrationId = xmlReader.GetAttribute("RegistrationId");
							this.actionName = xmlReader.GetAttribute("Id");
							this.clientSideComponentId = xmlReader.GetAttribute("ClientSideComponentId");
							this.clientSideComponentProperties = xmlReader.GetAttribute("ClientSideComponentProperties");
							string attribute = xmlReader.GetAttribute("HostWebDialog");
							if (!string.IsNullOrEmpty(attribute) && bool.TryParse(attribute, out this.hostWebDialog) && this.hostWebDialog)
							{
								this.hostWebDialogWidth = xmlReader.GetAttribute("HostWebDialogWidth");
								this.hostWebDialogHeight = xmlReader.GetAttribute("HostWebDialogHeight");
								int num;
								if (string.IsNullOrEmpty(this.hostWebDialogWidth))
								{
									this.hostWebDialogWidth = "null";
								}
								else if (!int.TryParse(this.hostWebDialogWidth, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num))
								{
									throw new SPException(SPResource.GetString("DialogWidthIsNotValid", new object[0]));
								}
								if (string.IsNullOrEmpty(this.hostWebDialogHeight))
								{
									this.hostWebDialogHeight = "null";
								}
								else if (!int.TryParse(this.hostWebDialogHeight, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num))
								{
									throw new SPException(SPResource.GetString("DialogHeightIsNotValid", new object[0]));
								}
							}
							string attribute2 = xmlReader.GetAttribute("Sequence");
							int num2 = 0;
							if (int.TryParse(attribute2, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num2))
							{
								if (!this.IsValidSequence(num2))
								{
									this.actionSequence = 65536;
								}
								else
								{
									this.actionSequence = num2;
								}
							}
							else
							{
								this.actionSequence = 65536;
							}
							string attribute3 = xmlReader.GetAttribute("RegistrationType");
							if (string.IsNullOrEmpty(attribute3))
							{
								this.actionRegistrationType = SPUserCustomActionRegistrationType.None;
							}
							else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.ContentType.ToString(), true, CultureInfo.InvariantCulture) == 0)
							{
								this.actionRegistrationType = SPUserCustomActionRegistrationType.ContentType;
							}
							else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.FileType.ToString(), true, CultureInfo.InvariantCulture) == 0)
							{
								this.actionRegistrationType = SPUserCustomActionRegistrationType.FileType;
							}
							else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.List.ToString(), true, CultureInfo.InvariantCulture) == 0)
							{
								this.actionRegistrationType = SPUserCustomActionRegistrationType.List;
							}
							else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.ProgId.ToString(), true, CultureInfo.InvariantCulture) == 0)
							{
								this.actionRegistrationType = SPUserCustomActionRegistrationType.ProgId;
							}
							else
							{
								SPUtility.ThrowSPExceptionWithTraceTag(963803254U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", new object[]
								{
									"RegistrationType",
									this.actionId.ToString("B"),
									typeof(SPUserCustomActionRegistrationType).ToString()
								});
							}
							string attribute4 = xmlReader.GetAttribute("Rights");
							if (string.IsNullOrEmpty(attribute4))
							{
								this.actionRights = SPBasePermissions.EmptyMask;
							}
							else
							{
								try
								{
									this.actionRights = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), attribute4, true);
								}
								catch (Exception)
								{
									SPUtility.ThrowSPExceptionWithTraceTag(1681290595U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", new object[]
									{
										"Rights",
										this.actionId.ToString("B"),
										typeof(SPBasePermissions).ToString()
									});
								}
							}
							flag = true;
						}
						else if (xmlReader.IsStartElement("UrlAction"))
						{
							this.actionUrl = xmlReader.GetAttribute("Url");
						}
						else if (xmlReader.IsStartElement("CommandUIExtension"))
						{
							this.actionCommandUIXml = xmlReader.ReadOuterXml();
						}
					}
				}
			}
			if (!flag)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803256U, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredCustomActionElementTag", new object[] { "CustomAction" });
			}
			this.defaultWebLanguageXmlProperties = xmlProperties;
		}

		// Token: 0x0600EA9D RID: 60061 RVA: 0x005BCDE8 File Offset: 0x005BAFE8
		private void ValidateSerializedXmlProperties(string serializedXmlProperties)
		{
			if (string.IsNullOrEmpty(serializedXmlProperties))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612973U, ULSCat.msoulscat_WSS_General, "serializedXmlProperties", typeof(ArgumentException));
			}
			using (StringReader stringReader = new StringReader(serializedXmlProperties))
			{
				SPUtility.XsdValidateXml(new XmlTextReader(stringReader)
				{
					DtdProcessing = DtdProcessing.Prohibit
				}, string.Empty, null, "Elements", new ValidationEventHandler(this.CustomActionXmlValidationCallBack));
			}
		}

		// Token: 0x0600EA9E RID: 60062 RVA: 0x005BCE6C File Offset: 0x005BB06C
		private void CustomActionXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string @string = SPResource.GetString("UserCustomActionFailedXmlValidationWithDetails", new object[] { evtargs.Message });
			ULS.SendTraceTag(892612974U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, @string);
			throw new XmlSchemaException(@string, exception);
		}

		// Token: 0x0600EA9F RID: 60063 RVA: 0x005BCEB8 File Offset: 0x005BB0B8
		private string BuildResourceKey(string toAppend)
		{
			if (this.actionId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803257U, ULSCat.msoulscat_WSS_General, "actionId", typeof(ArgumentException));
			}
			return this.actionId.ToString("B").ToLower() + toAppend;
		}

		// Token: 0x0600EAA0 RID: 60064 RVA: 0x005BCF10 File Offset: 0x005BB110
		internal static SPUserCustomActionScope StringToUserCustomActionScope(string scope)
		{
			if (string.IsNullOrEmpty(scope))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892612975U, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
			}
			if (string.Compare("Site", scope, true, CultureInfo.InvariantCulture) == 0)
			{
				return SPUserCustomActionScope.Site;
			}
			if (string.Compare("Web", scope, true, CultureInfo.InvariantCulture) == 0)
			{
				return SPUserCustomActionScope.Web;
			}
			if (string.Compare("List", scope, true, CultureInfo.InvariantCulture) == 0)
			{
				return SPUserCustomActionScope.List;
			}
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612976U, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
			return SPUserCustomActionScope.Unknown;
		}

		// Token: 0x0600EAA1 RID: 60065 RVA: 0x005BCFA1 File Offset: 0x005BB1A1
		private bool IsValidSequence(int sequence)
		{
			return 0 <= sequence && 65536 >= sequence;
		}

		// Token: 0x0600EAA2 RID: 60066 RVA: 0x005BCFB4 File Offset: 0x005BB1B4
		internal virtual void CheckACPPermissionsForCurrentUser()
		{
			switch (this.Scope)
			{
			case SPUserCustomActionScope.Site:
				if (!this.Site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					throw new UnauthorizedAccessException();
				}
				break;
			case SPUserCustomActionScope.Web:
				if (!this.Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					throw new UnauthorizedAccessException();
				}
				break;
			default:
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x0600EAA3 RID: 60067 RVA: 0x005BD018 File Offset: 0x005BB218
		private void ValidateClientSideAction()
		{
			if (!this.IsClientSide)
			{
				if (this.ClientSideComponentId != Guid.Empty || !string.IsNullOrWhiteSpace(this.ClientSideComponentProperties))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(24240855U, ULSCat.msoulscat_WSS_General, "UnsupportedClientSidePropertyForClassicAction", new object[0]);
					return;
				}
			}
			else
			{
				if (!string.Equals(this.Location, "ClientSideExtension.ApplicationCustomizer", StringComparison.OrdinalIgnoreCase) && !string.Equals(this.Location, "ClientSideExtension.ListViewCommandSet", StringComparison.OrdinalIgnoreCase) && !string.Equals(this.Location, "ClientSideExtension.ListViewCommandSet.ContextMenu", StringComparison.OrdinalIgnoreCase) && !string.Equals(this.Location, "ClientSideExtension.ListViewCommandSet.CommandBar", StringComparison.OrdinalIgnoreCase))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(24240856U, ULSCat.msoulscat_WSS_General, "InvalidLocationValueForClientSideAction", new object[0]);
				}
				if (this.RegistrationType != SPUserCustomActionRegistrationType.None && this.RegistrationType != SPUserCustomActionRegistrationType.List)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(24240857U, ULSCat.msoulscat_WSS_General, "UnsupportedRegistrationTypeForClientSideAction", new object[0]);
				}
				List<string> list = new List<string>();
				if (!string.IsNullOrWhiteSpace(this.ImageUrl))
				{
					list.Add("ImageUrl");
				}
				if (!string.IsNullOrWhiteSpace(this.Url))
				{
					list.Add("Url");
				}
				if (!string.IsNullOrWhiteSpace(this.ScriptSrc))
				{
					list.Add("ScriptSrc");
				}
				if (!string.IsNullOrWhiteSpace(this.ScriptBlock))
				{
					list.Add("ScriptBlock");
				}
				if (!string.IsNullOrWhiteSpace(this.Group))
				{
					list.Add("Group");
				}
				if (!string.IsNullOrWhiteSpace(this.CommandUIExtension))
				{
					list.Add("CommandUIExtension");
				}
				if (list.Count > 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(24240858U, ULSCat.msoulscat_WSS_General, "UnsupportedPropertyForClientSideAction", new object[] { string.Join(",", list.ToArray()) });
				}
				if (string.Equals(this.Location, "ClientSideExtension.ApplicationCustomizer", StringComparison.OrdinalIgnoreCase) && (!string.IsNullOrWhiteSpace(this.RegistrationId) || this.RegistrationType != SPUserCustomActionRegistrationType.None))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(24240859U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfApplicationCustomizer", new object[0]);
				}
				if (!string.IsNullOrWhiteSpace(this.ClientSideComponentProperties))
				{
					try
					{
						JsonConvert.DeserializeObject(this.ClientSideComponentProperties);
					}
					catch (Exception ex)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(24240860U, ULSCat.msoulscat_WSS_General, "InvalidJSONPropertyValue", new object[] { "ClientSideComponentProperties", ex });
					}
				}
			}
		}

		// Token: 0x0400932D RID: 37677
		internal const string SiteScopeName = "Site";

		// Token: 0x0400932E RID: 37678
		internal const string WebScopeName = "Web";

		// Token: 0x0400932F RID: 37679
		internal const string ListScopeName = "List";

		// Token: 0x04009330 RID: 37680
		private const string AppendTitleResource = "_Title";

		// Token: 0x04009331 RID: 37681
		private const string AppendDescriptionResource = "_Description";

		// Token: 0x04009332 RID: 37682
		private const string AppendCommandUIExtensionResource = "_CUIExtension";

		// Token: 0x04009333 RID: 37683
		internal const string ScriptLinkLocation = "ScriptLink";

		// Token: 0x04009334 RID: 37684
		internal const string ClientSideExtensionLocation = "ClientSideExtension.";

		// Token: 0x04009335 RID: 37685
		internal const string ClientSideExtensionApplicationLocation = "ClientSideExtension.ApplicationCustomizer";

		// Token: 0x04009336 RID: 37686
		internal const string ClientSideExtensionListViewCommandSetLocation = "ClientSideExtension.ListViewCommandSet";

		// Token: 0x04009337 RID: 37687
		internal const string ClientSideExtensionListViewCommandSetContextMenuLocation = "ClientSideExtension.ListViewCommandSet.ContextMenu";

		// Token: 0x04009338 RID: 37688
		internal const string ClientSideExtensionListViewCommandSetCommandBarLocation = "ClientSideExtension.ListViewCommandSet.CommandBar";

		// Token: 0x04009339 RID: 37689
		internal SPUserResource actionTitleResource;

		// Token: 0x0400933A RID: 37690
		internal SPUserResource actionDescriptionResource;

		// Token: 0x0400933B RID: 37691
		internal SPUserResource actionCommandUIExtensionResource;

		// Token: 0x0400933C RID: 37692
		internal string titleResourceKey;

		// Token: 0x0400933D RID: 37693
		internal string descriptionResourceKey;

		// Token: 0x0400933E RID: 37694
		internal string commandUIExtensionResourceKey;

		// Token: 0x0400933F RID: 37695
		internal SPSite actionSite;

		// Token: 0x04009340 RID: 37696
		internal SPWeb actionWeb;

		// Token: 0x04009341 RID: 37697
		internal Guid actionScopeId = Guid.Empty;

		// Token: 0x04009342 RID: 37698
		internal Guid actionFeatureId = Guid.Empty;

		// Token: 0x04009343 RID: 37699
		internal Guid appInstanceId = Guid.Empty;

		// Token: 0x04009344 RID: 37700
		internal Guid? solutionWebId;

		// Token: 0x04009345 RID: 37701
		internal Guid? solutionId;

		// Token: 0x04009346 RID: 37702
		internal SPSolutionLevel solutionLevel = SPSolutionLevel.Active;

		// Token: 0x04009347 RID: 37703
		internal SPUserCustomActionScope actionScope;

		// Token: 0x04009348 RID: 37704
		internal string actionName;

		// Token: 0x04009349 RID: 37705
		internal string actionTitle;

		// Token: 0x0400934A RID: 37706
		internal string actionDescription;

		// Token: 0x0400934B RID: 37707
		internal SPBasePermissions actionRights;

		// Token: 0x0400934C RID: 37708
		internal string actionImageUrl;

		// Token: 0x0400934D RID: 37709
		internal SPUserCustomActionRegistrationType actionRegistrationType;

		// Token: 0x0400934E RID: 37710
		internal string actionRegistrationId;

		// Token: 0x0400934F RID: 37711
		internal string actionUrl;

		// Token: 0x04009350 RID: 37712
		internal string actionGroup;

		// Token: 0x04009351 RID: 37713
		internal string actionLocation;

		// Token: 0x04009352 RID: 37714
		internal string clientSideComponentId;

		// Token: 0x04009353 RID: 37715
		internal string clientSideComponentProperties;

		// Token: 0x04009354 RID: 37716
		internal string actionScriptSrc;

		// Token: 0x04009355 RID: 37717
		internal string actionScriptBlock;

		// Token: 0x04009356 RID: 37718
		internal int actionSequence;

		// Token: 0x04009357 RID: 37719
		internal string actionCommandUIXml;

		// Token: 0x04009358 RID: 37720
		internal SPUserCustomActionCollection actionParent;

		// Token: 0x04009359 RID: 37721
		internal string versionOfAction;

		// Token: 0x0400935A RID: 37722
		internal bool saved;

		// Token: 0x0400935B RID: 37723
		internal Guid actionId = Guid.Empty;

		// Token: 0x0400935C RID: 37724
		private SPCustomActionElement currentCustomActionElement;

		// Token: 0x0400935D RID: 37725
		private string defaultWebLanguageXmlProperties;

		// Token: 0x0400935E RID: 37726
		private bool hostWebDialog;

		// Token: 0x0400935F RID: 37727
		private string hostWebDialogWidth = "null";

		// Token: 0x04009360 RID: 37728
		private string hostWebDialogHeight = "null";
	}
}
