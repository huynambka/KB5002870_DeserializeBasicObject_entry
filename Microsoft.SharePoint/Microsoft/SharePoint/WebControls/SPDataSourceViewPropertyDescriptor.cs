using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A1 RID: 9121
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public sealed class SPDataSourceViewPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x17006AF6 RID: 27382
		// (get) Token: 0x060165E8 RID: 91624 RVA: 0x0089164D File Offset: 0x0088F84D
		public override Type ComponentType
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return typeof(SPDataSourceViewResultItem);
			}
		}

		// Token: 0x17006AF7 RID: 27383
		// (get) Token: 0x060165E9 RID: 91625 RVA: 0x00891659 File Offset: 0x0088F859
		public override Type PropertyType
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.propertyType;
			}
		}

		// Token: 0x17006AF8 RID: 27384
		// (get) Token: 0x060165EA RID: 91626 RVA: 0x00891661 File Offset: 0x0088F861
		internal string ColumnName
		{
			get
			{
				return this.columnName;
			}
		}

		// Token: 0x17006AF9 RID: 27385
		// (get) Token: 0x060165EB RID: 91627 RVA: 0x00891669 File Offset: 0x0088F869
		internal string ColumnNameLower
		{
			get
			{
				return this.columnNameLower;
			}
		}

		// Token: 0x17006AFA RID: 27386
		// (get) Token: 0x060165EC RID: 91628 RVA: 0x00891671 File Offset: 0x0088F871
		internal bool IsSystemProperty
		{
			get
			{
				return this.isSystemProperty;
			}
		}

		// Token: 0x17006AFB RID: 27387
		// (get) Token: 0x060165ED RID: 91629 RVA: 0x00891679 File Offset: 0x0088F879
		public override AttributeCollection Attributes
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return new AttributeCollection(null);
			}
		}

		// Token: 0x17006AFC RID: 27388
		// (get) Token: 0x060165EE RID: 91630 RVA: 0x00891681 File Offset: 0x0088F881
		public override bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x060165EF RID: 91631 RVA: 0x00891684 File Offset: 0x0088F884
		public SPDataSourceViewPropertyDescriptor(string columnName, Type propertyType)
			: base(columnName, null)
		{
			this.columnName = columnName;
			this.columnNameLower = columnName.ToLower(CultureInfo.InvariantCulture);
			this.propertyType = propertyType;
			this.isSystemProperty = SPDataSource.IsSystemPropertyName(columnName);
		}

		// Token: 0x060165F0 RID: 91632 RVA: 0x008916B9 File Offset: 0x0088F8B9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool CanResetValue(object component)
		{
			return true;
		}

		// Token: 0x060165F1 RID: 91633 RVA: 0x008916BC File Offset: 0x0088F8BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object GetValue(object component)
		{
			SPDataSourceViewResultItem spdataSourceViewResultItem = component as SPDataSourceViewResultItem;
			if (spdataSourceViewResultItem == null || spdataSourceViewResultItem.ResultItem == null)
			{
				return null;
			}
			if (spdataSourceViewResultItem.ResultItem is SPListItem)
			{
				return this.GetValue(spdataSourceViewResultItem.ResultItem as SPListItem);
			}
			if (spdataSourceViewResultItem.ResultItem is SPWeb)
			{
				return this.GetValue(spdataSourceViewResultItem.ResultItem as SPWeb);
			}
			if (spdataSourceViewResultItem.ResultItem is SPList)
			{
				return this.GetValue(spdataSourceViewResultItem.ResultItem as SPList);
			}
			throw new InvalidOperationException(SPResource.GetString("ObjectTypeNotCompatibleWithSPDataSourceViewPropertyDescriptor", new object[0]));
		}

		// Token: 0x060165F2 RID: 91634 RVA: 0x00891750 File Offset: 0x0088F950
		internal object GetValue(SPListItem listItem)
		{
			if (!this.IsSystemProperty)
			{
				return listItem[this.ColumnName];
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.CopySource.ColumnNameLower)
			{
				return listItem.CopySource;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.EffectiveBasePermissions.ColumnNameLower)
			{
				return listItem.EffectiveBasePermissionsForUI;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.FileSystemObjectType.ColumnNameLower)
			{
				return listItem.FileSystemObjectType;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.HasUniqueRoleAssignments.ColumnNameLower)
			{
				return listItem.HasUniqueRoleAssignments;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.ID.ColumnNameLower)
			{
				return listItem.ID;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.Index.ColumnNameLower)
			{
				return listItem.Index;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.IsNew.ColumnNameLower)
			{
				return listItem.IsNew;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.Name.ColumnNameLower)
			{
				return listItem.Name;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.RecurrenceID.ColumnNameLower)
			{
				return listItem.RecurrenceID;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.Title.ColumnNameLower)
			{
				return listItem.Title;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.UniqueId.ColumnNameLower)
			{
				return listItem.UniqueId;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.Url.ColumnNameLower)
			{
				return listItem.Url;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.Xml.ColumnNameLower)
			{
				return listItem.Xml;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.HasAttachments.ColumnNameLower)
			{
				if (listItem.Attachments.Count > 0)
				{
					return true;
				}
				return false;
			}
			else
			{
				if (!(this.ColumnNameLower == SPDataSourceViewResultItem.SPListItemSystemProperties.HasFile.ColumnNameLower))
				{
					ULS.SendTraceTag(590958741U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Error when trying to fetch ListItem with System property Name " + this.ColumnName);
					throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { this.ColumnName }));
				}
				if (listItem.File != null)
				{
					return true;
				}
				return false;
			}
		}

		// Token: 0x060165F3 RID: 91635 RVA: 0x008919BC File Offset: 0x0088FBBC
		internal object GetValue(SPWeb web)
		{
			if (SPDataSourceViewResultItem.SPWebSystemProperties.DescriptorDictionary[this.ColumnNameLower] == null)
			{
				throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { this.ColumnName }));
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AllowAnonymousAccess.ColumnNameLower)
			{
				return web.AllowAnonymousAccess;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AllowAnonymousAccess.ColumnNameLower)
			{
				return web.AllowAnonymousAccess;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AllowGlobalCatalog.ColumnNameLower)
			{
				return web.AllowGlobalCatalog;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AllowP2P.ColumnNameLower)
			{
				return web.AllowP2P;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AllProperties.ColumnNameLower)
			{
				return web.AllProperties;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AlternateCssUrl.ColumnNameLower)
			{
				return web.AlternateCssUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AlternateHeader.ColumnNameLower)
			{
				return web.AlternateHeader;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AnonymousPermMask64.ColumnNameLower)
			{
				return web.AnonymousPermMask64;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AnonymousState.ColumnNameLower)
			{
				return web.AnonymousState;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.AuthenticationMode.ColumnNameLower)
			{
				return AuthenticationMode.Windows;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Configuration.ColumnNameLower)
			{
				return web.Configuration;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Created.ColumnNameLower)
			{
				return web.Created;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.CurrencyLocaleID.ColumnNameLower)
			{
				return web.CurrencyLocaleID;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.CurrentChangeToken.ColumnNameLower)
			{
				return web.CurrentChangeToken;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.CustomJSUrl.ColumnNameLower)
			{
				return web.CustomJSUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.DataRetrievalServicesSettings.ColumnNameLower)
			{
				return web.DataRetrievalServicesSettings;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.DefaultUrl.ColumnNameLower)
			{
				return web.DefaultUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Description.ColumnNameLower)
			{
				return web.Description;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.EffectiveBasePermissions.ColumnNameLower)
			{
				return web.EffectiveBasePermissions;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.EffectivePresenceEnabled.ColumnNameLower)
			{
				return web.EffectivePresenceEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.EventHandlersEnabled.ColumnNameLower)
			{
				return web.EventHandlersEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ExecuteUrl.ColumnNameLower)
			{
				return web.ExecuteUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Exists.ColumnNameLower)
			{
				return web.Exists;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ExternalSecurityProviderSetting.ColumnNameLower)
			{
				return web.ExternalSecurityProviderSetting;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.HasExternalSecurityProvider.ColumnNameLower)
			{
				return web.HasExternalSecurityProvider;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.HasUniquePerm.ColumnNameLower)
			{
				return web.HasUniqueRoleAssignments;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.HasUniqueRoleAssignments.ColumnNameLower)
			{
				return web.HasUniqueRoleAssignments;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.HasUniqueRoleDefinitions.ColumnNameLower)
			{
				return web.HasUniqueRoleDefinitions;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ID.ColumnNameLower)
			{
				return web.ID;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.IgnoreCheckOutLock.ColumnNameLower)
			{
				return web.IgnoreCheckOutLock;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.IncludeSupportingFolders.ColumnNameLower)
			{
				return web.IncludeSupportingFolders;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.IsADAccountCreationMode.ColumnNameLower)
			{
				return web.IsADAccountCreationMode;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.IsADEmailEnabled.ColumnNameLower)
			{
				return web.IsADEmailEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.IsRootWeb.ColumnNameLower)
			{
				return web.IsRootWeb;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Language.ColumnNameLower)
			{
				return web.Language;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.LastItemModifiedDate.ColumnNameLower)
			{
				return web.LastItemModifiedDate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Locale.ColumnNameLower)
			{
				return web.Locale;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.MasterUrl.ColumnNameLower)
			{
				return web.MasterUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.CustomMasterUrl.ColumnNameLower)
			{
				return web.CustomMasterUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.MeetingCount.ColumnNameLower)
			{
				return web.MeetingCount;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Name.ColumnNameLower)
			{
				return web.Name;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ParentWebId.ColumnNameLower)
			{
				return web.ParentWebId;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.PortalMember.ColumnNameLower)
			{
				return web.PortalMember;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.PortalName.ColumnNameLower)
			{
				return web.PortalName;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.PortalSubscriptionUrl.ColumnNameLower)
			{
				return web.PortalSubscriptionUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.PortalUrl.ColumnNameLower)
			{
				return web.PortalUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.PresenceEnabled.ColumnNameLower)
			{
				return web.PresenceEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Properties.ColumnNameLower)
			{
				return web.Properties;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ServerNow.ColumnNameLower)
			{
				return web.ServerNow;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ServerRelativeUrl.ColumnNameLower)
			{
				return web.ServerRelativeUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.SyndicationEnabled.ColumnNameLower)
			{
				return web.SyndicationEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Theme.ColumnNameLower)
			{
				return null;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.ThemeCssUrl.ColumnNameLower)
			{
				return null;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Title.ColumnNameLower)
			{
				return web.Title;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.Url.ColumnNameLower)
			{
				return web.Url;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.UserInfoListId.ColumnNameLower)
			{
				return web.UserInfoListId;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.UserIsSiteAdmin.ColumnNameLower)
			{
				return web.UserIsSiteAdmin;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.UserIsWebAdmin.ColumnNameLower)
			{
				return web.UserIsWebAdmin;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.WebTemplate.ColumnNameLower)
			{
				return web.WebTemplate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPWebSystemProperties.WebTemplateId.ColumnNameLower)
			{
				return web.WebTemplateId;
			}
			ULS.SendTraceTag(590958740U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Error when trying to fetch Web with System property Name " + this.ColumnName);
			throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { this.ColumnName }));
		}

		// Token: 0x060165F4 RID: 91636 RVA: 0x008921EC File Offset: 0x008903EC
		internal object GetValue(SPList list)
		{
			if (SPDataSourceViewResultItem.SPListSystemProperties.DescriptorDictionary[this.ColumnNameLower] == null)
			{
				throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { this.ColumnName }));
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.AllowContentTypes.ColumnNameLower)
			{
				return list.AllowContentTypes;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.AllowDeletion.ColumnNameLower)
			{
				return list.AllowDeletion;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.AllowMultiResponses.ColumnNameLower)
			{
				return list.AllowMultiResponses;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.AnonymousPermMask.ColumnNameLower)
			{
				return list.AnonymousPermMask;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.AnonymousPermMask64.ColumnNameLower)
			{
				return list.AnonymousPermMask64;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.BaseTemplate.ColumnNameLower)
			{
				return list.BaseTemplate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.BaseType.ColumnNameLower)
			{
				return list.BaseType;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.CanReceiveEmail.ColumnNameLower)
			{
				return list.CanReceiveEmail;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ContentTypesEnabled.ColumnNameLower)
			{
				return list.ContentTypesEnabled;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Created.ColumnNameLower)
			{
				return list.Created;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.CurrentChangeToken.ColumnNameLower)
			{
				return list.CurrentChangeToken;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.DefaultViewUrl.ColumnNameLower)
			{
				return list.DefaultViewUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Description.ColumnNameLower)
			{
				return list.Description;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Direction.ColumnNameLower)
			{
				return list.Direction;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.DraftVersionVisibility.ColumnNameLower)
			{
				return list.DraftVersionVisibility;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EffectiveBasePermissions.ColumnNameLower)
			{
				return list.EffectiveBasePermissionsForUI;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EmailAlias.ColumnNameLower)
			{
				return list.EmailAlias;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableAssignToEmail.ColumnNameLower)
			{
				return list.EnableAssignToEmail;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableAttachments.ColumnNameLower)
			{
				return list.EnableAttachments;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableMinorVersions.ColumnNameLower)
			{
				return list.EnableMinorVersions;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableModeration.ColumnNameLower)
			{
				return list.EnableModeration;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableSyndication.ColumnNameLower)
			{
				return list.EnableSyndication;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EnableVersioning.ColumnNameLower)
			{
				return list.EnableVersioning;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EventSinkAssembly.ColumnNameLower)
			{
				return list.EventSinkAssembly;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EventSinkClass.ColumnNameLower)
			{
				return list.EventSinkClass;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.EventSinkData.ColumnNameLower)
			{
				return list.EventSinkData;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ExcludeFromTemplate.ColumnNameLower)
			{
				return list.ExcludeFromTemplate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.FirstUniqueAncestor.ColumnNameLower)
			{
				return list.FirstUniqueAncestor;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Flags.ColumnNameLower)
			{
				return list.Flags;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ForceCheckout.ColumnNameLower)
			{
				return list.ForceCheckout;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.HasExternalEmailHandler.ColumnNameLower)
			{
				return list.HasExternalEmailHandler;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.HasUniqueRoleAssignments.ColumnNameLower)
			{
				return list.HasUniqueRoleAssignments;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Hidden.ColumnNameLower)
			{
				return list.Hidden;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ID.ColumnNameLower)
			{
				return list.ID;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ImageUrl.ColumnNameLower)
			{
				return list.ImageUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.InternalName.ColumnNameLower)
			{
				return list.InternalName;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ItemCount.ColumnNameLower)
			{
				return list.ItemCount;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.LastItemDeletedDate.ColumnNameLower)
			{
				return list.LastItemDeletedDate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.LastItemModifiedDate.ColumnNameLower)
			{
				return list.LastItemModifiedDate;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.MultipleDataList.ColumnNameLower)
			{
				return list.MultipleDataList;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.OnQuickLaunch.ColumnNameLower)
			{
				return list.OnQuickLaunch;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Ordered.ColumnNameLower)
			{
				return list.Ordered;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ParentWebUrl.ColumnNameLower)
			{
				return list.ParentWebUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Properties.ColumnNameLower)
			{
				return list.Properties;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.PropertiesXml.ColumnNameLower)
			{
				return list.PropertiesXml;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ReadSecurity.ColumnNameLower)
			{
				return list.ReadSecurity;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ReusableAcl.ColumnNameLower)
			{
				return list.ReusableAcl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.RootFolderUrl.ColumnNameLower)
			{
				return list.RootFolderUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.SchemaXml.ColumnNameLower)
			{
				return list.SchemaXml;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.SendToLocationName.ColumnNameLower)
			{
				return list.SendToLocationName;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.SendToLocationUrl.ColumnNameLower)
			{
				return list.SendToLocationUrl;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.ShowUser.ColumnNameLower)
			{
				return list.ShowUser;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Title.ColumnNameLower)
			{
				return list.Title;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.Version.ColumnNameLower)
			{
				return list.Version;
			}
			if (this.ColumnNameLower == SPDataSourceViewResultItem.SPListSystemProperties.WriteSecurity.ColumnNameLower)
			{
				return list.WriteSecurity;
			}
			ULS.SendTraceTag(590958739U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Error when trying to fetch List with System property Name " + this.ColumnName);
			throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", new object[] { this.ColumnName }));
		}

		// Token: 0x060165F5 RID: 91637 RVA: 0x00892990 File Offset: 0x00890B90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void ResetValue(object component)
		{
		}

		// Token: 0x060165F6 RID: 91638 RVA: 0x00892992 File Offset: 0x00890B92
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x060165F7 RID: 91639 RVA: 0x00892994 File Offset: 0x00890B94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ShouldSerializeValue(object component)
		{
			return true;
		}

		// Token: 0x0400E531 RID: 58673
		private Type propertyType;

		// Token: 0x0400E532 RID: 58674
		private string columnName;

		// Token: 0x0400E533 RID: 58675
		private string columnNameLower;

		// Token: 0x0400E534 RID: 58676
		private bool isSystemProperty;
	}
}
