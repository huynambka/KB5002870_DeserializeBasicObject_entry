using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.DirectoryServices;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D63 RID: 3427
	[ValidationProperty("CommaSeparatedAccounts")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PeopleEditor : EntityEditorWithPicker
	{
		// Token: 0x17002C4B RID: 11339
		// (get) Token: 0x06009373 RID: 37747 RVA: 0x003F5696 File Offset: 0x003F3896
		internal static string MasterSID
		{
			get
			{
				if (SPWebService.ContentService != null)
				{
					return SPWebService.ContentService.PeoplePickerSearchReplicatedMasterSIDPropertyName;
				}
				return "msexchmasteraccountsid";
			}
		}

		// Token: 0x17002C4C RID: 11340
		// (get) Token: 0x06009374 RID: 37748 RVA: 0x003F56B5 File Offset: 0x003F38B5
		internal static PeopleEditor.SearchParameter[] SearchParametersToUse
		{
			get
			{
				if (SPWebService.ContentService.PeoplePickerSearchInMultipleForests)
				{
					return PeopleEditor.SearchParametersSequentialForestSearch;
				}
				return PeopleEditor.SearchParametersUsingReplicatedADSearch;
			}
		}

		// Token: 0x06009375 RID: 37749 RVA: 0x003F56D0 File Offset: 0x003F38D0
		public PeopleEditor()
		{
			bool[] array = new bool[4];
			this.AccountSelection = array;
			this.ExactMatch = true;
			this.m_validateResolvedEntity = true;
			base..ctor();
			base.Title = this.PickerDialogToolTip;
			PeopleEditor.CustomPropertySeparator = Convert.ToChar(SPResource.GetString("EntitySeparator", new object[0]), CultureInfo.InvariantCulture);
		}

		// Token: 0x06009376 RID: 37750 RVA: 0x003F5774 File Offset: 0x003F3974
		public void HandleObjectTags(Dictionary<string, string> dictObjTags)
		{
			bool flag = false;
			int num = 0;
			bool flag2 = false;
			string text;
			if (dictObjTags.TryGetValue("SearchPeopleOnly", out text) && bool.TryParse(text, out flag))
			{
				flag2 = flag;
			}
			if (!flag2)
			{
				this.SelectionSet = "User,SecGroup,SPGroup,DL";
			}
			bool flag3 = true;
			if (dictObjTags.TryGetValue("AllowMultiple", out text) && bool.TryParse(text, out flag))
			{
				flag3 = flag;
			}
			base.MultiSelect = flag3;
			int num2 = -1;
			if (dictObjTags.TryGetValue("SharePointGroup", out text) && int.TryParse(text, out num))
			{
				num2 = num;
			}
			if (num2 != -1)
			{
				this.SharePointGroupID = num2;
			}
			bool flag4 = false;
			if (dictObjTags.TryGetValue(PeopleEditor.StrAcceptAnyEmailAddressObjTag, out text) && bool.TryParse(text, out flag))
			{
				flag4 = flag;
			}
			this.AcceptAnyEmailAddresses = flag4;
		}

		// Token: 0x06009377 RID: 37751 RVA: 0x003F582A File Offset: 0x003F3A2A
		public static char[] GetCommaSeparatorCharArray()
		{
			return PeopleEditor.ms_arrChCommaSeparator;
		}

		// Token: 0x17002C4D RID: 11341
		// (get) Token: 0x06009378 RID: 37752 RVA: 0x003F5831 File Offset: 0x003F3A31
		public static char ChEntitySeparatorComma
		{
			get
			{
				return PeopleEditor.ms_arrChCommaSeparator[0];
			}
		}

		// Token: 0x17002C4E RID: 11342
		// (get) Token: 0x06009379 RID: 37753 RVA: 0x003F583A File Offset: 0x003F3A3A
		public static string StrAcceptAnyEmailAddressObjTag
		{
			get
			{
				return PeopleEditor.ms_strAcceptAnyEmailAddressObjTag;
			}
		}

		// Token: 0x17002C4F RID: 11343
		// (get) Token: 0x0600937A RID: 37754 RVA: 0x003F5841 File Offset: 0x003F3A41
		// (set) Token: 0x0600937B RID: 37755 RVA: 0x003F586C File Offset: 0x003F3A6C
		public bool ForceClaims
		{
			get
			{
				return this.ViewState["ISFORCECLAIM"] != null && (bool)this.ViewState["ISFORCECLAIM"];
			}
			set
			{
				this.ViewState["ISFORCECLAIM"] = value;
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C50 RID: 11344
		// (get) Token: 0x0600937C RID: 37756 RVA: 0x003F588A File Offset: 0x003F3A8A
		// (set) Token: 0x0600937D RID: 37757 RVA: 0x003F5892 File Offset: 0x003F3A92
		public bool AcceptAnyEmailAddresses
		{
			get
			{
				return this.m_fAcceptAnyEmailAddresses;
			}
			set
			{
				this.m_fAcceptAnyEmailAddresses = value;
			}
		}

		// Token: 0x17002C51 RID: 11345
		// (get) Token: 0x0600937E RID: 37758 RVA: 0x003F589B File Offset: 0x003F3A9B
		// (set) Token: 0x0600937F RID: 37759 RVA: 0x003F58C6 File Offset: 0x003F3AC6
		public bool IsClaimsDisabled
		{
			get
			{
				return this.ViewState["ISCLAIMSDISABLED"] != null && (bool)this.ViewState["ISCLAIMSDISABLED"];
			}
			set
			{
				this.ViewState["ISCLAIMSDISABLED"] = value;
			}
		}

		// Token: 0x17002C52 RID: 11346
		// (get) Token: 0x06009380 RID: 37760 RVA: 0x003F58DE File Offset: 0x003F3ADE
		// (set) Token: 0x06009381 RID: 37761 RVA: 0x003F590D File Offset: 0x003F3B0D
		public string EnabledClaimProviders
		{
			get
			{
				if (this.ViewState["ENABLEDCLAIMPROVIDERS"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["ENABLEDCLAIMPROVIDERS"];
			}
			set
			{
				this.ViewState["ENABLEDCLAIMPROVIDERS"] = value;
			}
		}

		// Token: 0x17002C53 RID: 11347
		// (get) Token: 0x06009382 RID: 37762 RVA: 0x003F5920 File Offset: 0x003F3B20
		// (set) Token: 0x06009383 RID: 37763 RVA: 0x003F5928 File Offset: 0x003F3B28
		public string SelectionSet
		{
			get
			{
				return this.m_strAccountTypes;
			}
			set
			{
				this.m_strAccountTypes = value;
				PeopleEditor.SetAccountSelection(value, ref this.AccountSelection);
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C54 RID: 11348
		// (get) Token: 0x06009384 RID: 37764 RVA: 0x003F5943 File Offset: 0x003F3B43
		internal SPClaimProviderOperationOptions ClaimProviderOperationOption
		{
			get
			{
				return PeopleEditor.DetermineClaimProviderOperationOption(this.ForceClaims, this.EnabledClaimProviders, this.WebApplicationId, this.AllUrlZones, this.UrlZone);
			}
		}

		// Token: 0x06009385 RID: 37765 RVA: 0x003F5968 File Offset: 0x003F3B68
		internal static SPClaimProviderOperationOptions DetermineClaimProviderOperationOption(bool bForceClaims, string strEnabledClaimProviders, Guid gWebApplicationId, bool bAllUrlZones, SPUrlZone? urlZone)
		{
			SPClaimProviderOperationOptions spclaimProviderOperationOptions = SPClaimProviderOperationOptions.None;
			if (bForceClaims || !string.IsNullOrEmpty(strEnabledClaimProviders))
			{
				spclaimProviderOperationOptions = SPClaimProviderOperationOptions.OverrideContextRules | SPClaimProviderOperationOptions.OverrideDefaultFlag;
			}
			if (gWebApplicationId != Guid.Empty && !bAllUrlZones && urlZone == null)
			{
				spclaimProviderOperationOptions |= SPClaimProviderOperationOptions.AllZones;
			}
			return spclaimProviderOperationOptions;
		}

		// Token: 0x06009386 RID: 37766 RVA: 0x003F59A4 File Offset: 0x003F3BA4
		internal List<string> EnabledClaimProviderList()
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(this.EnabledClaimProviders))
			{
				string[] array = this.EnabledClaimProviders.Split(PeopleEditor.GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x06009387 RID: 37767 RVA: 0x003F59F8 File Offset: 0x003F3BF8
		internal static string[] ProviderNames(Uri context, bool isPickingMode, SPClaimProviderOperationOptions claimProviderOperationOption, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings querySettings)
		{
			List<string> list = new List<string>();
			string[] array = null;
			try
			{
				IEnumerable<string> claimProviderNamesForContext = SPClaimProviderManager.Local.GetClaimProviderNamesForContext(context, claimProviderOperationOption);
				bool flag = false;
				foreach (string text in claimProviderNamesForContext)
				{
					try
					{
						if (PeopleEditor.IsUsableClaimProvider(context, text, querySettings, out flag) && (!isPickingMode || !flag))
						{
							if (string.Compare("System", text, StringComparison.OrdinalIgnoreCase) != 0)
							{
								list.Add(text);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1635798U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Invalid Claim Provider name passed to PeoplePicker. Error Message: {0}\n Callstack: {1}.", new object[] { ex.Message, ex.StackTrace });
					}
				}
				if (list.Count > 0)
				{
					array = list.ToArray();
				}
			}
			catch
			{
			}
			return array;
		}

		// Token: 0x06009388 RID: 37768 RVA: 0x003F5AEC File Offset: 0x003F3CEC
		internal string[] ClaimProviderNames(Uri context, bool isPickingMode)
		{
			SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(this.AllUrlZones, this.ClaimProviderOperationOption);
			return PeopleEditor.ComputeClaimProviderNames(context, isPickingMode, this.EnabledClaimProviders, operationOptions, null);
		}

		// Token: 0x06009389 RID: 37769 RVA: 0x003F5B1C File Offset: 0x003F3D1C
		internal static string[] ComputeClaimProviderNames(Uri context, bool isPickingMode, string enabledClaimProviders, SPClaimProviderOperationOptions claimProviderOptions, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings querySettings)
		{
			bool flag = !string.IsNullOrEmpty(enabledClaimProviders);
			if (flag)
			{
				return PeopleEditor.ProviderNames(context, isPickingMode, enabledClaimProviders, claimProviderOptions, querySettings);
			}
			return PeopleEditor.ProviderNames(context, isPickingMode, claimProviderOptions, querySettings);
		}

		// Token: 0x0600938A RID: 37770 RVA: 0x003F5B4C File Offset: 0x003F3D4C
		private static bool ShouldFilterActiveDirectoryClaimProvider()
		{
			bool flag = false;
			try
			{
				flag = SPGlobal.IsSPO && SPWebApplication.Context != null && !SPWebApplication.Context.IsAdministrationWebApplication;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17953303U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ShouldFilterActiveDirectoryClaimProvider: Unexpected exception when trying to detect if it is central admin web application. Exception: [{0}]", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0600938B RID: 37771 RVA: 0x003F5BB8 File Offset: 0x003F3DB8
		internal static bool IsUsableClaimProvider(Uri context, string strClaimProvider, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings querySettings, out bool isResolveOnly)
		{
			IEnumerable<SPClaimProvider> claimProvidersForContext = SPClaimProviderManager.Local.GetClaimProvidersForContext(context, SPClaimProviderOperationOptions.OverrideContextRules | SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones, new string[] { strClaimProvider });
			isResolveOnly = false;
			if (claimProvidersForContext.Count<SPClaimProvider>() != 1)
			{
				throw new ArgumentException(null, "strClaimProvider");
			}
			SPClaimProvider spclaimProvider = claimProvidersForContext.First<SPClaimProvider>();
			isResolveOnly = spclaimProvider.SupportsResolve && !spclaimProvider.SupportsSearch && !spclaimProvider.SupportsHierarchy;
			return (spclaimProvider.SupportsResolve || spclaimProvider.SupportsSearch || spclaimProvider.SupportsHierarchy) && (!(spclaimProvider is SPActiveDirectoryClaimProvider) || !PeopleEditor.ShouldFilterActiveDirectoryClaimProvider()) && (querySettings == null || !querySettings.ExcludeAllUsersOnTenantClaim || !(spclaimProvider.Name == "TenantAllUsers"));
		}

		// Token: 0x0600938C RID: 37772 RVA: 0x003F5C6C File Offset: 0x003F3E6C
		internal static string[] ProviderNames(Uri context, bool isPickingMode, string claimProviders, SPClaimProviderOperationOptions claimProviderOperationOption, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings querySettings)
		{
			if (string.IsNullOrEmpty(claimProviders))
			{
				return null;
			}
			List<string> list = new List<string>();
			string[] array = claimProviders.Split(PeopleEditor.GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries);
			bool flag = false;
			foreach (string text in array)
			{
				try
				{
					if (PeopleEditor.IsUsableClaimProvider(context, text, querySettings, out flag) && (!isPickingMode || !flag))
					{
						list.Add(text);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1635799U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Invalid Claim Provider name passed to PeoplePicker. Error Message: {0}\n Callstack: {1}.", new object[] { ex.Message, ex.StackTrace });
				}
			}
			List<string> list2 = new List<string>(SPClaimProviderManager.Local.GetClaimProviderNamesForContext(context, claimProviderOperationOption, list));
			return list2.ToArray();
		}

		// Token: 0x17002C55 RID: 11349
		// (get) Token: 0x0600938D RID: 37773 RVA: 0x003F5D3C File Offset: 0x003F3F3C
		private SPPrincipalSource DefaultPrincipalSource
		{
			get
			{
				if (this.m_defaultPrincipalSource == SPPrincipalSource.None)
				{
					this.m_defaultPrincipalSource = PeopleEditor.ComputeDefaultPrincipalSource(SPControl.GetContextWeb(this.Context));
				}
				return this.m_defaultPrincipalSource;
			}
		}

		// Token: 0x0600938E RID: 37774 RVA: 0x003F5D62 File Offset: 0x003F3F62
		internal static SPPrincipalSource ComputeDefaultPrincipalSource(SPWeb web)
		{
			if (web != null && web.IsADAccountCreationMode)
			{
				return SPPrincipalSource.UserInfoList;
			}
			return SPPrincipalSource.All;
		}

		// Token: 0x17002C56 RID: 11350
		// (get) Token: 0x0600938F RID: 37775 RVA: 0x003F5D74 File Offset: 0x003F3F74
		// (set) Token: 0x06009390 RID: 37776 RVA: 0x003F5DBA File Offset: 0x003F3FBA
		public SPPrincipalSource PrincipalSource
		{
			get
			{
				object obj = this.ViewState["PrincipalSource"];
				SPPrincipalSource spprincipalSource;
				if (obj == null)
				{
					spprincipalSource = this.DefaultPrincipalSource;
				}
				else
				{
					spprincipalSource = (SPPrincipalSource)obj;
				}
				if (PeopleEditor.LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, this.WebApplicationId))
				{
					spprincipalSource = SPPrincipalSource.UserInfoList;
				}
				return spprincipalSource;
			}
			set
			{
				this.ViewState["PrincipalSource"] = value;
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x06009391 RID: 37777 RVA: 0x003F5DD8 File Offset: 0x003F3FD8
		internal static bool LimitSearchPrincipalSourceToSiteCollection(SPContext context, Guid webAppId)
		{
			return (context != null && context.Web != null && context.Web.CurrentUser != null && context.Web.CurrentUser.IsShareByEmailGuestUser) || (webAppId == Guid.Empty && context != null && context.Web != null && context.Web.Site != null && context.Web.Site.WebApplication != null && context.Web.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection);
		}

		// Token: 0x06009392 RID: 37778 RVA: 0x003F5E6C File Offset: 0x003F406C
		internal static bool LimitResolvePrincipalSourceToSiteCollection(SPContext context, Guid webAppId)
		{
			return (context != null && context.Web != null && context.Web.CurrentUser != null && context.Web.CurrentUser.IsShareByEmailGuestUser) || (webAppId == Guid.Empty && context != null && context.Web != null && context.Web.Site != null && context.Web.Site.WebApplication != null && context.Web.Site.WebApplication.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection);
		}

		// Token: 0x17002C57 RID: 11351
		// (get) Token: 0x06009393 RID: 37779 RVA: 0x003F5F00 File Offset: 0x003F4100
		// (set) Token: 0x06009394 RID: 37780 RVA: 0x003F5F29 File Offset: 0x003F4129
		public bool ShowCreateButtonInActiveDirectoryAccountCreationMode
		{
			get
			{
				object obj = this.ViewState["ShowCreateButtonInActiveDirectoryAccountCreationMode"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowCreateButtonInActiveDirectoryAccountCreationMode"] = value;
			}
		}

		// Token: 0x17002C58 RID: 11352
		// (get) Token: 0x06009395 RID: 37781 RVA: 0x003F5F41 File Offset: 0x003F4141
		// (set) Token: 0x06009396 RID: 37782 RVA: 0x003F5F49 File Offset: 0x003F4149
		public string SharePointGroup
		{
			get
			{
				return this.m_strSPGroup;
			}
			set
			{
				this.ResolveSPObjects(value);
				this.m_strSPGroup = ((this.SPGroupValue != null) ? this.SPGroupValue.Name : string.Empty);
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C59 RID: 11353
		// (get) Token: 0x06009397 RID: 37783 RVA: 0x003F5F78 File Offset: 0x003F4178
		// (set) Token: 0x06009398 RID: 37784 RVA: 0x003F5F80 File Offset: 0x003F4180
		public bool AugmentEntitiesFromUserInfo
		{
			get
			{
				return this.m_fAugmentEntitiesFromUserInfo;
			}
			set
			{
				this.m_fAugmentEntitiesFromUserInfo = value;
			}
		}

		// Token: 0x17002C5A RID: 11354
		// (get) Token: 0x06009399 RID: 37785 RVA: 0x003F5F89 File Offset: 0x003F4189
		// (set) Token: 0x0600939A RID: 37786 RVA: 0x003F5F94 File Offset: 0x003F4194
		public int SharePointGroupID
		{
			get
			{
				return this.m_strSPGroupID;
			}
			set
			{
				try
				{
					this.m_strSPGroupID = value;
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					SPGroup byID = contextWeb.SiteGroups.GetByID(this.m_strSPGroupID);
					this.SharePointGroup = byID.Name;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1668102266U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Failed to get SPGroupName from GroupID", ex.Message, ex.StackTrace });
				}
			}
		}

		// Token: 0x17002C5B RID: 11355
		// (get) Token: 0x0600939B RID: 37787 RVA: 0x003F6020 File Offset: 0x003F4220
		// (set) Token: 0x0600939C RID: 37788 RVA: 0x003F604D File Offset: 0x003F424D
		public Guid WebApplicationId
		{
			get
			{
				object obj = this.ViewState["WebApplicationId"];
				if (obj == null)
				{
					return Guid.Empty;
				}
				return (Guid)obj;
			}
			set
			{
				this.ViewState["WebApplicationId"] = value;
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C5C RID: 11356
		// (get) Token: 0x0600939D RID: 37789 RVA: 0x003F606C File Offset: 0x003F426C
		// (set) Token: 0x0600939E RID: 37790 RVA: 0x003F609D File Offset: 0x003F429D
		public SPUrlZone? UrlZone
		{
			get
			{
				object obj = this.ViewState["UrlZone"];
				if (obj == null)
				{
					return null;
				}
				return (SPUrlZone?)obj;
			}
			set
			{
				this.ViewState["UrlZone"] = value;
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C5D RID: 11357
		// (get) Token: 0x0600939F RID: 37791 RVA: 0x003F60BC File Offset: 0x003F42BC
		// (set) Token: 0x060093A0 RID: 37792 RVA: 0x003F60E5 File Offset: 0x003F42E5
		public bool AllUrlZones
		{
			get
			{
				object obj = this.ViewState["AllUrlZones"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllUrlZones"] = value;
				this.UpdateCustomProperty();
			}
		}

		// Token: 0x17002C5E RID: 11358
		// (get) Token: 0x060093A1 RID: 37793 RVA: 0x003F6104 File Offset: 0x003F4304
		public ArrayList Accounts
		{
			get
			{
				ArrayList resolvedEntities = base.ResolvedEntities;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in resolvedEntities)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					arrayList.Add(pickerEntity.Key);
				}
				return arrayList;
			}
		}

		// Token: 0x17002C5F RID: 11359
		// (get) Token: 0x060093A2 RID: 37794 RVA: 0x003F6170 File Offset: 0x003F4370
		// (set) Token: 0x060093A3 RID: 37795 RVA: 0x003F6178 File Offset: 0x003F4378
		public string CommaSeparatedAccounts
		{
			get
			{
				return this.GetResolvedEntityAccounts();
			}
			set
			{
				if (this.m_onInitCalled)
				{
					base.UpdateEntities(this.GetAccountsEntities(value));
					return;
				}
				this.m_commaSeparatedAccountsDelayedUntilOnInit = value;
			}
		}

		// Token: 0x17002C60 RID: 11360
		// (get) Token: 0x060093A4 RID: 37796 RVA: 0x003F6198 File Offset: 0x003F4398
		public static bool HideInactiveProfiles
		{
			get
			{
				bool flag;
				try
				{
					SPPropertyBag propertyBag = new SPClusterPropertyBagger(SPAdministrationWebApplication.Local).PropertyBag;
					string text = propertyBag["HideInactiveProfiles"];
					if (!string.IsNullOrEmpty(text) && text == "true")
					{
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x060093A5 RID: 37797 RVA: 0x003F61F4 File Offset: 0x003F43F4
		public ArrayList ResolveAccountsByArrKeys(string[] arrStrKeys)
		{
			PeopleEditor.SetAccountSelection(this.SelectionSet, ref this.AccountSelection);
			base.UpdateEntities(this.GetAccountsEntities(arrStrKeys));
			return base.Entities;
		}

		// Token: 0x17002C61 RID: 11361
		// (get) Token: 0x060093A6 RID: 37798 RVA: 0x003F621A File Offset: 0x003F441A
		public static string StrPrincipalTypeUnvalidatedEmailAddress
		{
			get
			{
				return PeopleEditor.ms_sUnvalidatedEmailAddress;
			}
		}

		// Token: 0x060093A7 RID: 37799 RVA: 0x003F6224 File Offset: 0x003F4424
		internal static PickerEntity ConvertEmailAddressToEntity(string strEmail)
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.Key = strEmail;
			pickerEntity.DisplayText = strEmail;
			pickerEntity.Description = strEmail;
			pickerEntity.EntityData[PeopleEditor.PeopleInfo.AccountName] = strEmail;
			pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] = strEmail;
			pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPUserId] = strEmail;
			pickerEntity.EntityData[PeopleEditor.PeopleInfo.SIPAddress] = strEmail;
			pickerEntity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] = PeopleEditor.StrPrincipalTypeUnvalidatedEmailAddress;
			return pickerEntity;
		}

		// Token: 0x060093A8 RID: 37800 RVA: 0x003F62A8 File Offset: 0x003F44A8
		internal static PickerEntity ConvertPrincipalInfoToPickerEntity(SPPrincipalInfo principal)
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.Key = principal.LoginName;
			pickerEntity.DisplayText = principal.DisplayName;
			if (string.IsNullOrEmpty(pickerEntity.DisplayText))
			{
				pickerEntity.DisplayText = principal.LoginName;
			}
			pickerEntity.Description = principal.LoginName;
			if (!string.IsNullOrEmpty(principal.LoginName))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.AccountName] = principal.LoginName;
			}
			if (!string.IsNullOrEmpty(principal.JobTitle))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.JobTitle] = principal.JobTitle;
			}
			if (!string.IsNullOrEmpty(principal.Department))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.Department] = principal.Department;
			}
			if (!string.IsNullOrEmpty(principal.Email))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] = principal.Email;
			}
			if (!string.IsNullOrEmpty(principal.OtherMails))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.OtherMails] = principal.OtherMails;
			}
			if (!string.IsNullOrEmpty(principal.SIPAddress))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.SIPAddress] = principal.SIPAddress;
			}
			if (principal.PrincipalId != -1)
			{
				if (principal.IsSharePointGroup)
				{
					pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] = principal.PrincipalId.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					pickerEntity.EntityData[PeopleEditor.PeopleInfo.SPUserId] = principal.PrincipalId.ToString(CultureInfo.InvariantCulture);
				}
			}
			if (!string.IsNullOrEmpty(principal.SIPAddress))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.SIPAddress] = principal.SIPAddress;
			}
			if (principal.IsShareByEmailGuestUser)
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] = "GUEST_USER";
			}
			else
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] = principal.PrincipalType.ToString();
			}
			if (!string.IsNullOrEmpty(principal.Mobile))
			{
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.MobilePhone] = principal.Mobile;
			}
			return pickerEntity;
		}

		// Token: 0x060093A9 RID: 37801 RVA: 0x003F64AC File Offset: 0x003F46AC
		internal static SPPrincipalType ConvertAccountSelectionToPrincipalTypes(bool[] accountSelection)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (accountSelection[0])
			{
				spprincipalType |= SPPrincipalType.User;
			}
			if (accountSelection[1])
			{
				spprincipalType |= SPPrincipalType.DistributionList;
			}
			if (accountSelection[2])
			{
				spprincipalType |= SPPrincipalType.SecurityGroup;
			}
			if (accountSelection[3])
			{
				spprincipalType |= SPPrincipalType.SharePointGroup;
			}
			return spprincipalType;
		}

		// Token: 0x060093AA RID: 37802 RVA: 0x003F64E0 File Offset: 0x003F46E0
		internal static string ConvertPrincipalTypeToSelectionSet(SPPrincipalType type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (PeopleEditor.PrincipalTypeSet(type, SPPrincipalType.User))
			{
				stringBuilder.Append("User");
			}
			if (PeopleEditor.PrincipalTypeSet(type, SPPrincipalType.SecurityGroup))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("SecGroup");
			}
			if (PeopleEditor.PrincipalTypeSet(type, SPPrincipalType.DistributionList))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("DL");
			}
			if (PeopleEditor.PrincipalTypeSet(type, SPPrincipalType.SharePointGroup))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("SharePointGroup");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060093AB RID: 37803 RVA: 0x003F658C File Offset: 0x003F478C
		internal static bool PrincipalTypeSet(SPPrincipalType principalTypeValue, SPPrincipalType principalTypeTest)
		{
			return (principalTypeValue & principalTypeTest) == principalTypeTest;
		}

		// Token: 0x060093AC RID: 37804 RVA: 0x003F6594 File Offset: 0x003F4794
		internal static bool PrincipalSourceSet(SPPrincipalSource principalSourceValue, SPPrincipalSource principalSourceTest)
		{
			return (principalSourceValue & principalSourceTest) == principalSourceTest;
		}

		// Token: 0x060093AD RID: 37805 RVA: 0x003F659C File Offset: 0x003F479C
		internal static string[] ConvertAccountSelectionToEntityTypes(Uri context, string selectionSet)
		{
			if (!string.IsNullOrEmpty(selectionSet))
			{
				List<string> list = new List<string>(selectionSet.Split(PeopleEditor.GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries));
				if (selectionSet.IndexOf("SecGroup", StringComparison.OrdinalIgnoreCase) > -1)
				{
					list.AddRange(SPClaimEntityTypes.GetEntityTypesForSecurityGroupPrincipalType(context));
				}
				return list.ToArray();
			}
			return null;
		}

		// Token: 0x17002C62 RID: 11362
		// (get) Token: 0x060093AE RID: 37806 RVA: 0x003F65E6 File Offset: 0x003F47E6
		// (set) Token: 0x060093AF RID: 37807 RVA: 0x003F65EE File Offset: 0x003F47EE
		public bool ValidateResolvedEntity
		{
			get
			{
				return this.m_validateResolvedEntity;
			}
			set
			{
				this.m_validateResolvedEntity = value;
			}
		}

		// Token: 0x060093B0 RID: 37808 RVA: 0x003F65F8 File Offset: 0x003F47F8
		internal static ArrayList ConvertSPPrincipalToPickerEntity(SPPrincipal principal)
		{
			ArrayList arrayList = new ArrayList();
			SPUser spuser = principal as SPUser;
			SPPrincipalInfo spprincipalInfo;
			if (spuser != null)
			{
				spprincipalInfo = SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.User, spuser.LoginName, spuser);
			}
			else
			{
				SPGroup spgroup = principal as SPGroup;
				spprincipalInfo = SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.SharePointGroup, spgroup.Name, spgroup);
			}
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
			pickerEntity.IsResolved = true;
			arrayList.Add(pickerEntity);
			return arrayList;
		}

		// Token: 0x060093B1 RID: 37809 RVA: 0x003F6658 File Offset: 0x003F4858
		internal void SetPrincipalAsResolveEntity(SPPrincipal principal)
		{
			ArrayList arrayList = PeopleEditor.ConvertSPPrincipalToPickerEntity(principal);
			bool validateResolvedEntity = this.ValidateResolvedEntity;
			this.ValidateResolvedEntity = false;
			try
			{
				base.UpdateEntities(arrayList);
			}
			finally
			{
				this.ValidateResolvedEntity = validateResolvedEntity;
			}
		}

		// Token: 0x060093B2 RID: 37810 RVA: 0x003F669C File Offset: 0x003F489C
		private static PickerEntity[] MergeEntities(PickerEntity[] suggestions1, PickerEntity[] suggestions2)
		{
			if (suggestions1 == null || suggestions1.Length == 0)
			{
				return suggestions2;
			}
			if (suggestions2 == null || suggestions2.Length == 0)
			{
				return suggestions1;
			}
			PickerEntity[] array = new PickerEntity[suggestions1.Length + suggestions2.Length];
			suggestions1.CopyTo(array, 0);
			suggestions2.CopyTo(array, suggestions1.Length);
			return array;
		}

		// Token: 0x060093B3 RID: 37811 RVA: 0x003F66DD File Offset: 0x003F48DD
		public void SetCannotBeBlankErrorMessage(string errorMessage)
		{
			base.CannotBeBlankErrorMessage = errorMessage;
		}

		// Token: 0x060093B4 RID: 37812 RVA: 0x003F66E8 File Offset: 0x003F48E8
		public override PickerEntity ValidateEntity(PickerEntity entity)
		{
			PickerEntity[] array = null;
			bool[] array2 = new bool[this.AccountSelection.Length];
			if (!this.DoesUserHavePermissions)
			{
				entity.IsResolved = false;
				return entity;
			}
			if (entity.IsResolved && !this.ValidateResolvedEntity)
			{
				if (this.AugmentEntitiesFromUserInfo && this.IsClaimsMode())
				{
					this.AugmentEntityFromPrincipalInfo(entity);
				}
				return entity;
			}
			if (entity.Key.Contains("id=span"))
			{
				entity.Key = string.Empty;
				entity.Description = SPResource.GetString("MissingRequiredField", new object[0]);
				return entity;
			}
			if (entity.Key.Length > 100)
			{
				entity.Description = SPResource.GetString("PickerTooLong", new object[0]);
				return entity;
			}
			if (this.IsClaimsMode() && this.PrincipalSource != SPPrincipalSource.UserInfoList)
			{
				PickerEntity[] array3 = null;
				PickerEntity[] array4 = null;
				if (this.AccountSelection[0] && this.AcceptAnyEmailAddresses)
				{
					if (PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
					{
						array = new PickerEntity[] { entity };
					}
					else
					{
						this.AccountSelection.CopyTo(array2, 0);
						this.AccountSelection[1] = (this.AccountSelection[2] = (this.AccountSelection[3] = false));
						array = this.ResolveSPEntities(entity, false);
						array2.CopyTo(this.AccountSelection, 0);
						if (array == null || array.Length != 1 || !PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(array[0]))
						{
							array = null;
						}
					}
				}
				if (array == null)
				{
					if (this.AccountSelection[3])
					{
						this.AccountSelection.CopyTo(array2, 0);
						this.AccountSelection[0] = false;
						this.AccountSelection[1] = false;
						this.AccountSelection[2] = false;
						array3 = this.ResolveSPEntities(entity, false);
						array2.CopyTo(this.AccountSelection, 0);
						if (array3 != null && array3.Length == 1 && string.Compare(entity.Key, array3[0].Key, StringComparison.OrdinalIgnoreCase) == 0)
						{
							array = array3;
						}
					}
					if (array == null)
					{
						if ((!entity.IsResolved || SPClaimEncodingManager.IsEncodedClaim(entity.Key)) && (array3 == null || (array3 != null && array3.Length < 10)))
						{
							this.AccountSelection.CopyTo(array2, 0);
							this.AccountSelection[1] = false;
							this.AccountSelection[3] = false;
							array4 = this.ResolveClaimsEntities(entity);
							array2.CopyTo(this.AccountSelection, 0);
							if ((this.PrincipalSource & SPPrincipalSource.UserInfoList) == SPPrincipalSource.UserInfoList && (array4 == null || array4.Length == 0 || array4.Length > 1 || array4[0] == null || array4[0].MultipleMatches.Count > 0))
							{
								array4 = this.ArrEntityAppendEntitiesFromUserInfoList(entity, array4);
							}
						}
						array = PeopleEditor.MergeEntities(array3, array4);
					}
				}
				if (array != null && array.Length > 1)
				{
					string[] array5 = entity.Key.Split(new char[] { '\\' });
					if (array5 != null && array5.Length == 2)
					{
						ArrayList arrayList = new ArrayList();
						foreach (PickerEntity pickerEntity in array)
						{
							string[] array7 = pickerEntity.Key.Split(new char[] { '\\' });
							if (array7 != null && array7.Length == 2 && array7[0].Equals(array5[0], StringComparison.OrdinalIgnoreCase))
							{
								arrayList.Add(pickerEntity);
							}
						}
						if (arrayList.Count > 0)
						{
							array = new PickerEntity[arrayList.Count];
							arrayList.CopyTo(array);
							if (arrayList.Count == 1)
							{
								entity = arrayList[0] as PickerEntity;
								entity.IsResolved = true;
							}
						}
					}
					if (!entity.IsResolved)
					{
						foreach (PickerEntity pickerEntity2 in array)
						{
							if (!string.IsNullOrEmpty(pickerEntity2.ProviderDisplayName))
							{
								pickerEntity2.DisplayText = string.Format(CultureInfo.CurrentUICulture, "{0} [{1}]", new object[] { pickerEntity2.DisplayText, pickerEntity2.ProviderDisplayName });
							}
						}
					}
				}
			}
			else
			{
				array = this.ResolveSPEntities(entity, true);
			}
			if (array == null || (array != null && array.Length == 0))
			{
				entity.Description = SPResource.GetString("PeoplePickerEntryNotFound", new object[0]);
				entity.IsResolved = false;
			}
			else if (array.Length == 1 && this.ExactMatch)
			{
				entity = array[0];
				entity.IsResolved = true;
			}
			else
			{
				this.m_htMoreMatches[entity.Key] = array;
				if (base.IsIE55Plus())
				{
					entity.Description = SPResource.GetString("PeoplePickerMoreResultsReturned", new object[0]);
				}
				else
				{
					entity.Description = SPResource.GetString("PeoplePickerMoreResultsReturnedDownLevel", new object[0]);
				}
			}
			this.ExactMatch = true;
			if (this.AugmentEntitiesFromUserInfo && this.IsClaimsMode())
			{
				this.AugmentEntityFromPrincipalInfo(entity);
			}
			return entity;
		}

		// Token: 0x060093B5 RID: 37813 RVA: 0x003F6B48 File Offset: 0x003F4D48
		private PickerEntity[] ArrEntityAppendEntitiesFromUserInfoList(PickerEntity entity, PickerEntity[] arrEntity)
		{
			PickerEntity[] array = arrEntity;
			if (entity != null)
			{
				IList<SPPrincipalInfo> list = null;
				try
				{
					int num = 20;
					bool flag = false;
					list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(this.Context), entity.Key, SPPrincipalType.User, SPPrincipalSource.UserInfoList, this.SPUsers, num, out flag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731803512U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Ignoring failure to get additional UserInfo data for resolved claims entities in PeoplePicker. Error Message: {0}\n Callstack: {1}.", new object[] { ex.Message, ex.StackTrace });
				}
				List<PickerEntity> list2 = null;
				if (list != null)
				{
					list2 = new List<PickerEntity>();
					foreach (SPPrincipalInfo spprincipalInfo in list)
					{
						bool flag2 = false;
						if (spprincipalInfo != null && spprincipalInfo.PrincipalId != -1)
						{
							if (array != null)
							{
								foreach (PickerEntity pickerEntity in array)
								{
									if (string.Compare(pickerEntity.Key, spprincipalInfo.LoginName, StringComparison.Ordinal) == 0)
									{
										flag2 = true;
										break;
									}
								}
							}
							if (!flag2)
							{
								PickerEntity pickerEntity2 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
								list2.Add(pickerEntity2);
							}
						}
					}
				}
				if (list2 != null && list2.Count > 0)
				{
					int num2;
					if (array == null)
					{
						array = new PickerEntity[list2.Count];
						num2 = 0;
					}
					else
					{
						num2 = array.Length;
						Array.Resize<PickerEntity>(ref array, array.Length + list2.Count);
					}
					foreach (PickerEntity pickerEntity3 in list2)
					{
						array[num2++] = pickerEntity3;
					}
				}
			}
			return array;
		}

		// Token: 0x060093B6 RID: 37814 RVA: 0x003F6CFC File Offset: 0x003F4EFC
		private void AugmentEntityFromPrincipalInfo(PickerEntity entityToAugment)
		{
			if (entityToAugment != null && !string.IsNullOrEmpty(entityToAugment.Key) && PeopleEditor.FEntityNeedsAugmenting(entityToAugment))
			{
				int num = 20;
				bool flag = false;
				IList<SPPrincipalInfo> list = null;
				try
				{
					list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(this.Context), entityToAugment.Key, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.UserInfoList, this.SPUsers, num, out flag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731685689U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Ignoring failure to get additional UserInfo data for resolved claims entities in PeoplePicker. Error Message: {0}\n Callstack: {2}.", new object[] { ex.Message, ex.StackTrace });
				}
				if (list != null)
				{
					foreach (SPPrincipalInfo spprincipalInfo in list)
					{
						if (spprincipalInfo != null && spprincipalInfo.PrincipalId != -1 && string.Compare(entityToAugment.Key, spprincipalInfo.LoginName, StringComparison.Ordinal) == 0)
						{
							PeopleEditor.AugmentPickerEntityFieldsFromPrincipalInfo(entityToAugment, spprincipalInfo);
							break;
						}
					}
				}
			}
		}

		// Token: 0x060093B7 RID: 37815 RVA: 0x003F6E04 File Offset: 0x003F5004
		private static bool FEntityNeedsAugmenting(PickerEntity entity)
		{
			bool flag = false;
			if (entity != null)
			{
				flag = string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.UserId] as string) && string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.SharePointGroupId] as string);
				if (!flag)
				{
					foreach (string text in PeopleEditorEntityDataKeys.arrStrDataKeys)
					{
						if (text != PeopleEditorEntityDataKeys.UserId && text != PeopleEditorEntityDataKeys.SharePointGroupId && string.IsNullOrEmpty(entity.EntityData[text] as string))
						{
							flag = true;
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060093B8 RID: 37816 RVA: 0x003F6EA8 File Offset: 0x003F50A8
		private static void AugmentPickerEntityFieldsFromPrincipalInfo(PickerEntity entityToAugment, SPPrincipalInfo pinf)
		{
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(pinf);
			foreach (string text in PeopleEditorEntityDataKeys.arrStrDataKeys)
			{
				if (string.IsNullOrEmpty(entityToAugment.EntityData[text] as string))
				{
					entityToAugment.EntityData[text] = pickerEntity.EntityData[text];
				}
			}
		}

		// Token: 0x060093B9 RID: 37817 RVA: 0x003F6F04 File Offset: 0x003F5104
		internal static Uri GetContext(HttpContext httpContext, Guid webApplicationId, SPUrlZone? zone)
		{
			Uri uri;
			if (webApplicationId == Guid.Empty)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
				uri = new Uri(contextWeb.Url);
			}
			else
			{
				SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(webApplicationId);
				SPUrlZone spurlZone = SPUrlZone.Default;
				if (zone != null)
				{
					spurlZone = zone.Value;
				}
				uri = spwebApplication.GetResponseUri(spurlZone);
				SPThreadContext.Items["SPActiveDirectoryClaimProviderIgnoreContext"] = null;
			}
			return uri;
		}

		// Token: 0x060093BA RID: 37818 RVA: 0x003F6F74 File Offset: 0x003F5174
		internal static SPClaimProviderOperationOptions GetOperationOptions(bool allUrlZones, SPClaimProviderOperationOptions mode)
		{
			SPClaimProviderOperationOptions spclaimProviderOperationOptions = mode;
			if (allUrlZones)
			{
				spclaimProviderOperationOptions = spclaimProviderOperationOptions | SPClaimProviderOperationOptions.AllZones | SPClaimProviderOperationOptions.WindowsRequired;
			}
			return spclaimProviderOperationOptions;
		}

		// Token: 0x060093BB RID: 37819 RVA: 0x003F6F90 File Offset: 0x003F5190
		internal static bool FIsEntityFromAcceptAnyEmailAddress(PickerEntity entity)
		{
			string text = entity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] as string;
			return !string.IsNullOrEmpty(text) && string.CompareOrdinal(text, PeopleEditor.StrPrincipalTypeUnvalidatedEmailAddress) == 0;
		}

		// Token: 0x060093BC RID: 37820 RVA: 0x003F6FCC File Offset: 0x003F51CC
		internal static bool FIsGuestUserEntity(PickerEntity entity)
		{
			bool flag = false;
			string text = entity.EntityData[PeopleEditor.PeopleInfo.PrincipalType] as string;
			if (text != null && string.CompareOrdinal(text, "GUEST_USER") == 0)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060093BD RID: 37821 RVA: 0x003F7004 File Offset: 0x003F5204
		internal static bool FIsEntityPendingGuestUser(PickerEntity entity)
		{
			bool flag = false;
			bool flag2 = false;
			return flag && flag2;
		}

		// Token: 0x060093BE RID: 37822 RVA: 0x003F701C File Offset: 0x003F521C
		private PickerEntity[] ResolveClaimsEntities(PickerEntity entity)
		{
			PickerEntity[] array = null;
			try
			{
				Uri context = PeopleEditor.GetContext(this.Context, this.WebApplicationId, this.UrlZone);
				SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(this.AllUrlZones, this.ClaimProviderOperationOption);
				string[] array2 = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, this.SelectionSet);
				string[] array3 = this.ClaimProviderNames(context, false);
				PickerEntity[] array4 = null;
				if (entity.Claim != null)
				{
					if (PeopleEditor.CanResolveEncodedClaim(entity.Key))
					{
						array4 = SPClaimProviderOperations.Resolve(context, operationOptions, array3, array2, entity.Claim);
					}
				}
				else
				{
					array4 = SPClaimProviderOperations.Resolve(context, operationOptions, array3, array2, entity.Key);
				}
				if (array4 != null && array4.Length > 10)
				{
					array = new PickerEntity[10];
					for (int i = 0; i < 10; i++)
					{
						array[i] = array4[i];
					}
				}
				else
				{
					List<PickerEntity> list = new List<PickerEntity>();
					if (array4 != null)
					{
						foreach (PickerEntity pickerEntity in array4)
						{
							if (pickerEntity.IsResolved)
							{
								list.Add(pickerEntity);
							}
							else
							{
								this.ExactMatch = false;
								if (pickerEntity.MultipleMatches != null)
								{
									list.AddRange((PickerEntity[])pickerEntity.MultipleMatches.ToArray(typeof(PickerEntity)));
								}
							}
						}
					}
					array = list.ToArray();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633957239U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims Resolve call failed", ex.Message, ex.StackTrace });
			}
			if (this.SPUsers != null && this.SPUsers.Count > 0 && array != null && array.Length > 0)
			{
				array = PeopleEditor.ArrPickerEntityFilterBySPUserCollection(array, this.SPUsers);
			}
			return array;
		}

		// Token: 0x060093BF RID: 37823 RVA: 0x003F71E4 File Offset: 0x003F53E4
		internal static PickerEntity[] ArrPickerEntityFilterBySPUserCollection(PickerEntity[] entities, SPUserCollection spuc)
		{
			if (entities.Length == 1)
			{
				if (spuc.TryGetIdByLogin(entities[0].Key) == -1)
				{
					entities = null;
				}
			}
			else
			{
				int num = 0;
				List<PickerEntity> list = null;
				foreach (PickerEntity pickerEntity in entities)
				{
					if (spuc.TryGetIdByLogin(pickerEntity.Key) != -1)
					{
						if (list == null)
						{
							list = new List<PickerEntity>(entities.Length);
						}
						list.Add(pickerEntity);
						num++;
					}
				}
				if (list != null)
				{
					if (num != entities.Length)
					{
						entities = list.ToArray();
					}
				}
				else
				{
					entities = null;
				}
			}
			return entities;
		}

		// Token: 0x060093C0 RID: 37824 RVA: 0x003F7268 File Offset: 0x003F5468
		private PickerEntity[] ResolveSPEntities(PickerEntity entity, bool shouldSetExactMatch)
		{
			PickerEntity[] array = null;
			SPPrincipalType spprincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(this.AccountSelection);
			SPPrincipalInfo spprincipalInfo;
			if (this.WebApplicationId == Guid.Empty)
			{
				spprincipalInfo = SPUtility.ResolvePrincipal(SPControl.GetContextWeb(this.Context), entity.Key, spprincipalType, this.PrincipalSource, this.SPUsers, false);
			}
			else
			{
				SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(this.WebApplicationId);
				if (this.AllUrlZones)
				{
					spprincipalInfo = SPUtility.ResolveWindowsPrincipal(spwebApplication, entity.Key, spprincipalType, false);
				}
				else
				{
					spprincipalInfo = SPUtility.ResolvePrincipal(spwebApplication, this.UrlZone, entity.Key, spprincipalType, this.PrincipalSource, false);
				}
			}
			if (spprincipalInfo != null)
			{
				entity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
				entity.IsResolved = true;
				array = PeopleEditor.ArrEntityFromSingleEntity(entity);
			}
			if (array == null)
			{
				if ((spprincipalType & SPPrincipalType.User) == SPPrincipalType.User && this.AcceptAnyEmailAddresses && !string.IsNullOrEmpty(entity.Key))
				{
					PickerEntity pickerEntity = PeopleEditor.EntityTryEmailAddress(entity);
					if (pickerEntity != null)
					{
						if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
						{
							if (!pickerEntity.IsBlocked)
							{
								pickerEntity.IsResolved = true;
							}
						}
						else
						{
							pickerEntity.IsResolved = true;
						}
						array = PeopleEditor.ArrEntityFromSingleEntity(pickerEntity);
					}
				}
				if (array == null)
				{
					int num = 10;
					bool flag = false;
					if (shouldSetExactMatch)
					{
						this.ExactMatch = false;
					}
					IList<SPPrincipalInfo> list;
					if (this.WebApplicationId == Guid.Empty)
					{
						list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(this.Context), entity.Key, spprincipalType, this.PrincipalSource, this.SPUsers, num, out flag);
					}
					else
					{
						SPWebApplication spwebApplication2 = (SPWebApplication)SPFarm.Local.GetObject(this.WebApplicationId);
						if (this.AllUrlZones)
						{
							list = SPUtility.SearchWindowsPrincipals(spwebApplication2, entity.Key, spprincipalType, num, out flag);
						}
						else
						{
							list = SPUtility.SearchPrincipals(spwebApplication2, this.UrlZone, entity.Key, spprincipalType, this.PrincipalSource, num, out flag);
						}
					}
					List<PickerEntity> list2 = new List<PickerEntity>();
					for (int i = 0; i < list.Count; i++)
					{
						PickerEntity pickerEntity2 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(list[i]);
						pickerEntity2.IsResolved = true;
						list2.Add(pickerEntity2);
					}
					array = list2.ToArray();
				}
			}
			return array;
		}

		// Token: 0x060093C1 RID: 37825 RVA: 0x003F7480 File Offset: 0x003F5680
		private static PickerEntity[] ArrEntityFromSingleEntity(PickerEntity entity)
		{
			return new PickerEntity[] { entity };
		}

		// Token: 0x060093C2 RID: 37826 RVA: 0x003F749C File Offset: 0x003F569C
		internal static PickerEntity EntityTryEmailAddress(PickerEntity entity)
		{
			PickerEntity pickerEntity = null;
			MailAddress mailAddress = null;
			try
			{
				mailAddress = new MailAddress(entity.Key);
			}
			catch (FormatException)
			{
			}
			if (mailAddress != null)
			{
				pickerEntity = PeopleEditor.ConvertEmailAddressToEntity(entity.Key);
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
				{
					SPSite site = SPContext.Current.Web.Site;
					if (site != null && site.SiteSubscription != null)
					{
						bool flag = false;
						SPAllowDenyListManager manager = SPAllowDenyListManager.GetManager(site.SiteSubscription);
						bool flag2 = !manager.IsDomainAccessible(mailAddress.Host);
						if (flag || flag2)
						{
							ULS.SendTraceTag(16798817U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Email host name: {0} is not allowed because it's either being blocked at site [{1}] or blocked at tenant [{2}].", new object[]
							{
								mailAddress.Host,
								flag.ToString(),
								flag2.ToString()
							});
							pickerEntity.IsBlocked = true;
							pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEmailBlockedByAllowDenyList", new object[0]);
							if (flag2)
							{
								SPAuditContext spauditContext = new SPAuditContext();
								spauditContext.EventData.Add("Reason", "DomainBlockedOrNotAllowedByOrganization");
								SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingInvitationBlocked, site, spauditContext, false);
							}
							else if (flag)
							{
								SPAuditContext spauditContext2 = new SPAuditContext();
								spauditContext2.EventData.Add("Reason", "DomainBlockedOrNotAllowedBySiteCollection");
								SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingInvitationBlocked, site, spauditContext2, false);
							}
						}
					}
				}
			}
			return pickerEntity;
		}

		// Token: 0x060093C3 RID: 37827 RVA: 0x003F7614 File Offset: 0x003F5814
		internal static bool CanResolveEncodedClaim(string encodedClaim)
		{
			return true;
		}

		// Token: 0x060093C4 RID: 37828 RVA: 0x003F7624 File Offset: 0x003F5824
		protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
		{
			return (PickerEntity[])this.m_htMoreMatches[unresolvedText];
		}

		// Token: 0x060093C5 RID: 37829 RVA: 0x003F7638 File Offset: 0x003F5838
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			base.PickerDialogType = typeof(PeoplePickerDialog);
			this.UpdateCustomProperty();
			PeopleEditor.SetAccountSelection(this.SelectionSet, ref this.AccountSelection);
			this.m_onInitCalled = true;
			if (!string.IsNullOrEmpty(this.m_commaSeparatedAccountsDelayedUntilOnInit))
			{
				base.UpdateEntities(this.GetAccountsEntities(this.m_commaSeparatedAccountsDelayedUntilOnInit));
				this.m_commaSeparatedAccountsDelayedUntilOnInit = null;
			}
		}

		// Token: 0x060093C6 RID: 37830 RVA: 0x003F76A0 File Offset: 0x003F58A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb.IsADAccountCreationMode && this.ShowCreateButtonInActiveDirectoryAccountCreationMode)
			{
				string text = PeopleEditor.IE55PlusDialogFeature;
				if (!base.IsIE55Plus())
				{
					text = PeopleEditor.NoneIE55PlusDialogFeature;
				}
				string text2 = contextWeb.ServerRelativeUrl;
				if (!text2.EndsWith("/"))
				{
					text2 += "/";
				}
				text2 = text2 + SPUtility.ContextLayoutsFolder + "/CreateAdAccount.aspx?";
				string text3 = text2;
				text2 = string.Concat(new string[]
				{
					text3,
					"MultiSelect=",
					SPHttpUtility.UrlKeyValueEncode(base.MultiSelect.ToString()),
					"&ForceClaims=",
					SPHttpUtility.UrlKeyValueEncode(this.ForceClaims.ToString()),
					"&DisableClaims=",
					SPHttpUtility.UrlKeyValueEncode(this.IsClaimsDisabled.ToString()),
					"&EnabledClaimProviders=",
					SPHttpUtility.UrlKeyValueEncode(this.EnabledClaimProviders),
					"&MaximumHeight=",
					SPHttpUtility.UrlKeyValueEncode(base.MaximumHeight.ToString(CultureInfo.InvariantCulture))
				});
				if (base.EntitySeparator != '\0')
				{
					text2 = text2 + "&EntitySeparator=" + SPHttpUtility.UrlKeyValueEncode(base.EntitySeparator.ToString());
				}
				text2 = SPHttpUtility.UrlPathEncode(text2, false);
				string text4 = string.Concat(new string[]
				{
					"\r\n                function CreateAccountCallbackWrapper",
					this.ClientID,
					"(xml)\r\n                {\r\n                    if(xml==null)\r\n                        return;\r\n\r\n                    var ctx='",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
					"';\r\n                    EntityEditorCallback(xml,ctx);\r\n                }\r\n                \r\n                function CreateAccount",
					this.ClientID,
					"()\r\n                {\r\n                        var sDialogUrl = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
					"'\r\n                        var sFeatures='",
					text,
					"';\r\n\r\n                        var rv=commonShowModalDialog(sDialogUrl, sFeatures, CreateAccountCallbackWrapper",
					this.ClientID,
					");\r\n                }"
				});
				if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(PeopleEditor), "CreateAccount" + this.ClientID))
				{
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(PeopleEditor), "CreateAccount" + this.ClientID, text4);
				}
			}
			if (string.IsNullOrEmpty(this.DialogTitle))
			{
				this.DialogTitle = PeoplePickerDialog.ComposeDefaultTitle(this.AccountSelection);
			}
			base.OnPreRender(e);
		}

		// Token: 0x060093C7 RID: 37831 RVA: 0x003F7904 File Offset: 0x003F5B04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.DoesUserHavePermissions)
			{
				base.Render(writer);
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission", new object[0])));
			writer.RenderEndTag();
		}

		// Token: 0x17002C63 RID: 11363
		// (get) Token: 0x060093C8 RID: 37832 RVA: 0x003F7957 File Offset: 0x003F5B57
		protected override int DefaultMaximumEntities
		{
			get
			{
				return 200;
			}
		}

		// Token: 0x17002C64 RID: 11364
		// (get) Token: 0x060093C9 RID: 37833 RVA: 0x003F795E File Offset: 0x003F5B5E
		protected override string DefaultCheckButtonImageName
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/checknames.png";
			}
		}

		// Token: 0x17002C65 RID: 11365
		// (get) Token: 0x060093CA RID: 37834 RVA: 0x003F7974 File Offset: 0x003F5B74
		protected override bool DefaultPlaceButtonsUnderEntityEditor
		{
			get
			{
				return base.MultiSelect;
			}
		}

		// Token: 0x17002C66 RID: 11366
		// (get) Token: 0x060093CB RID: 37835 RVA: 0x003F797C File Offset: 0x003F5B7C
		protected override int DefaultRows
		{
			get
			{
				if (base.MultiSelect)
				{
					return 3;
				}
				return base.DefaultRows;
			}
		}

		// Token: 0x17002C67 RID: 11367
		// (get) Token: 0x060093CC RID: 37836 RVA: 0x003F7990 File Offset: 0x003F5B90
		// (set) Token: 0x060093CD RID: 37837 RVA: 0x003F79BB File Offset: 0x003F5BBB
		public override string CssClass
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string cssClass = base.CssClass;
				if (string.IsNullOrEmpty(cssClass) && !BaseFieldControl.IsInlineEditMode(this))
				{
					return "ms-usereditor";
				}
				return cssClass;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x17002C68 RID: 11368
		// (get) Token: 0x060093CE RID: 37838 RVA: 0x003F79C4 File Offset: 0x003F5BC4
		// (set) Token: 0x060093CF RID: 37839 RVA: 0x003F7A21 File Offset: 0x003F5C21
		public override string CreateButtonOnClientClick
		{
			get
			{
				string createButtonOnClientClick = base.CreateButtonOnClientClick;
				if (string.IsNullOrEmpty(createButtonOnClientClick))
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					if (contextWeb.IsADAccountCreationMode && contextWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && this.ShowCreateButtonInActiveDirectoryAccountCreationMode)
					{
						return "CreateAccount" + this.ClientID + "();";
					}
				}
				return createButtonOnClientClick;
			}
			set
			{
				base.CreateButtonOnClientClick = value;
			}
		}

		// Token: 0x17002C69 RID: 11369
		// (get) Token: 0x060093D0 RID: 37840 RVA: 0x003F7A2C File Offset: 0x003F5C2C
		// (set) Token: 0x060093D1 RID: 37841 RVA: 0x003F7A5E File Offset: 0x003F5C5E
		public override string DialogImage
		{
			get
			{
				string dialogImage = base.DialogImage;
				if (string.IsNullOrEmpty(dialogImage))
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif";
				}
				return dialogImage;
			}
			set
			{
				base.DialogImage = value;
			}
		}

		// Token: 0x060093D2 RID: 37842 RVA: 0x003F7A68 File Offset: 0x003F5C68
		internal bool IsClaimsMode()
		{
			if (this.IsClaimsDisabled)
			{
				return false;
			}
			if (this.ForceClaims)
			{
				return true;
			}
			bool flag;
			try
			{
				if (this.WebApplicationId != Guid.Empty)
				{
					SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(this.WebApplicationId);
					flag = spwebApplication.UseClaimsAuthentication;
				}
				else if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.WebApplication != null)
				{
					flag = SPContext.Current.Site.WebApplication.UseClaimsAuthentication;
				}
				else
				{
					flag = false;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x17002C6A RID: 11370
		// (get) Token: 0x060093D3 RID: 37843 RVA: 0x003F7B1C File Offset: 0x003F5D1C
		private bool DoesUserHavePermissions
		{
			get
			{
				return SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && (this.SPGroupValue == null || this.SPGroupValue.CanCurrentUserViewMembership);
			}
		}

		// Token: 0x060093D4 RID: 37844 RVA: 0x003F7B4C File Offset: 0x003F5D4C
		private string GetResolvedEntityAccounts()
		{
			ArrayList resolvedEntities = base.ResolvedEntities;
			StringBuilder stringBuilder = new StringBuilder(100);
			foreach (object obj in resolvedEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(PeopleEditor.GetCommaSeparatorCharArray());
				}
				stringBuilder.Append(pickerEntity.Key);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060093D5 RID: 37845 RVA: 0x003F7BD4 File Offset: 0x003F5DD4
		private string GetAllEntityAccounts()
		{
			ArrayList entities = base.Entities;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in entities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(PeopleEditor.GetCommaSeparatorCharArray());
				}
				stringBuilder.Append(pickerEntity.Key);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060093D6 RID: 37846 RVA: 0x003F7C5C File Offset: 0x003F5E5C
		private ArrayList GetAccountsEntities(string commaSeparatedAccounts)
		{
			if (!string.IsNullOrEmpty(commaSeparatedAccounts))
			{
				return this.GetAccountsEntities(commaSeparatedAccounts.Split(PeopleEditor.GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries));
			}
			return new ArrayList();
		}

		// Token: 0x060093D7 RID: 37847 RVA: 0x003F7C80 File Offset: 0x003F5E80
		private ArrayList GetAccountsEntities(string[] arrStrKeys)
		{
			ArrayList arrayList = new ArrayList();
			if (arrStrKeys != null && arrStrKeys.Length > 0)
			{
				foreach (string text in arrStrKeys)
				{
					string text2 = text.Trim();
					if (!string.IsNullOrEmpty(text2))
					{
						arrayList.Add(new PickerEntity
						{
							Key = text2
						});
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060093D8 RID: 37848 RVA: 0x003F7CE0 File Offset: 0x003F5EE0
		private void UpdateCustomProperty()
		{
			base.CustomProperty = string.Concat(new object[]
			{
				this.SelectionSet,
				PeopleEditor.CustomPropertySeparator,
				this.SharePointGroup,
				PeopleEditor.CustomPropertySeparator,
				((int)this.PrincipalSource).ToString(CultureInfo.InvariantCulture),
				PeopleEditor.CustomPropertySeparator,
				(this.WebApplicationId == Guid.Empty) ? string.Empty : this.WebApplicationId.ToString("N"),
				PeopleEditor.CustomPropertySeparator,
				(this.UrlZone == null) ? string.Empty : this.UrlZone.Value.ToString(),
				PeopleEditor.CustomPropertySeparator,
				this.AllUrlZones.ToString()
			});
		}

		// Token: 0x060093D9 RID: 37849 RVA: 0x003F7DE0 File Offset: 0x003F5FE0
		internal static void SetAccountSelection(string SelectionSet, ref bool[] AccountSelection)
		{
			if (SelectionSet == null)
			{
				return;
			}
			string[] array = SelectionSet.Split(PeopleEditor.GetCommaSeparatorCharArray());
			for (int i = array.GetLowerBound(0); i <= array.GetUpperBound(0); i++)
			{
				try
				{
					AccountSelection[(int)((PeopleEditor.AccountType)Enum.Parse(typeof(PeopleEditor.AccountType), array[i], true))] = true;
				}
				catch
				{
				}
			}
		}

		// Token: 0x060093DA RID: 37850 RVA: 0x003F7E48 File Offset: 0x003F6048
		internal void ResolveSPObjects(string groupName)
		{
			if (groupName != null && groupName.Length > 0)
			{
				this.SPGroupValue = PeopleEditor.ResolveSharePointGroup(groupName);
				this.SPUsers = ((this.SPGroupValue != null) ? this.SPGroupValue.Users : null);
				return;
			}
			this.SPGroupValue = null;
			this.SPUsers = null;
		}

		// Token: 0x060093DB RID: 37851 RVA: 0x003F7E98 File Offset: 0x003F6098
		internal static SPGroup ResolveSharePointGroup(string groupName)
		{
			SPGroup spgroup = null;
			try
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPGroupCollection siteGroups = contextWeb.SiteGroups;
				spgroup = siteGroups[groupName];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946614839U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[]
				{
					SPResource.GetString("PeoplePickerSPGroupResolveError", new object[] { groupName }),
					ex.Message,
					ex.StackTrace
				});
			}
			return spgroup;
		}

		// Token: 0x060093DC RID: 37852 RVA: 0x003F7F28 File Offset: 0x003F6128
		internal static string GetAccountDescription(PickerEntity entity)
		{
			return entity.Key;
		}

		// Token: 0x17002C6B RID: 11371
		// (get) Token: 0x060093DD RID: 37853 RVA: 0x003F7F30 File Offset: 0x003F6130
		internal static NameValueCollection MembershipProviderWildcards
		{
			get
			{
				NameValueCollection nameValueCollection = null;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						nameValueCollection = (NameValueCollection)ConfigurationManager.GetSection("SharePoint/PeoplePickerWildcards");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943224681U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Fail to retreive Web.Config ({0}. Exception: {1}.", new object[]
					{
						"SharePoint/PeoplePickerWildcards",
						ex.Message + ex.StackTrace
					}) });
				}
				if (nameValueCollection != null)
				{
					return nameValueCollection;
				}
				return new NameValueCollection();
			}
		}

		// Token: 0x060093DE RID: 37854 RVA: 0x003F7FE4 File Offset: 0x003F61E4
		internal static string GetMembershipProviderWildCard(NameValueCollection wildcards, string providerName)
		{
			if (wildcards == null)
			{
				throw new ArgumentNullException("wildcards");
			}
			if (providerName == null)
			{
				throw new ArgumentNullException("providerName");
			}
			string text = wildcards[providerName];
			if (text != null)
			{
				return text;
			}
			return "";
		}

		// Token: 0x060093DF RID: 37855 RVA: 0x003F801F File Offset: 0x003F621F
		internal static string GetMembershipProviderWildCard(string providerName)
		{
			return PeopleEditor.GetMembershipProviderWildCard(PeopleEditor.MembershipProviderWildcards, providerName);
		}

		// Token: 0x060093E0 RID: 37856 RVA: 0x003F802C File Offset: 0x003F622C
		internal static string GetAccountName(byte[] rgbySID)
		{
			string text = null;
			try
			{
				text = PeopleEditor.GetAccountFromSid(rgbySID);
			}
			catch
			{
			}
			return text;
		}

		// Token: 0x060093E1 RID: 37857 RVA: 0x003F8058 File Offset: 0x003F6258
		internal static byte[] GetSID(ResultPropertyCollection propcol)
		{
			if (propcol == null)
			{
				throw new ArgumentNullException("propcol");
			}
			string sidpropertyToUse = PeopleEditor.GetSIDPropertyToUse(propcol);
			ResultPropertyValueCollection resultPropertyValueCollection = propcol[sidpropertyToUse];
			if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0 && resultPropertyValueCollection[0] != null)
			{
				return (byte[])resultPropertyValueCollection[0];
			}
			return null;
		}

		// Token: 0x060093E2 RID: 37858 RVA: 0x003F80A8 File Offset: 0x003F62A8
		internal static string GetSIDPropertyToUse(ResultPropertyCollection propcol)
		{
			string text = "objectSID";
			if (propcol.Contains("userAccountControl"))
			{
				ResultPropertyValueCollection resultPropertyValueCollection = propcol["userAccountControl"];
				int num = (int)resultPropertyValueCollection[0];
				if ((num & 2) != 0)
				{
					return PeopleEditor.MasterSID;
				}
			}
			if (propcol.Contains("objectClass"))
			{
				ResultPropertyValueCollection resultPropertyValueCollection2 = propcol["objectClass"];
				if (resultPropertyValueCollection2.Contains("contact"))
				{
					return PeopleEditor.MasterSID;
				}
			}
			return text;
		}

		// Token: 0x060093E3 RID: 37859 RVA: 0x003F811C File Offset: 0x003F631C
		internal static string GetAccountName(ResultPropertyCollection propcol)
		{
			return PeopleEditor.GetAccountName(PeopleEditor.GetSID(propcol));
		}

		// Token: 0x060093E4 RID: 37860 RVA: 0x003F8138 File Offset: 0x003F6338
		internal static string GetAccountName(ResultPropertyCollection propcol, out SPAdvApi32.SID_NAME_USE sidNameUse)
		{
			string text = null;
			sidNameUse = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
			try
			{
				string text2;
				string text3;
				text = PeopleEditor.GetAccountFromSid(PeopleEditor.GetSID(propcol), out text2, out text3, out sidNameUse);
			}
			catch
			{
			}
			return text;
		}

		// Token: 0x060093E5 RID: 37861 RVA: 0x003F8174 File Offset: 0x003F6374
		internal static ResultPropertyCollection GetUserPropCollectionBySID(SPActiveDirectoryDomain gcPath, byte[] rgbySID, string[] rgstrProp, string customFilter)
		{
			if (rgbySID == null)
			{
				return null;
			}
			ResultPropertyCollection resultPropertyCollection = null;
			ArrayList arrayList = null;
			try
			{
				string text;
				if (string.IsNullOrEmpty(customFilter))
				{
					text = string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}))", new object[] { PeopleEditor.GetLDAPOctetString(rgbySID, true) });
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}){1})", new object[]
					{
						PeopleEditor.GetLDAPOctetString(rgbySID, true),
						customFilter
					});
				}
				PeopleEditor.SearchFromGC(gcPath, text, rgstrProp, SPUserUtility.DefaultActiveDirectorySearchTimeout, 0, null, out arrayList);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943224682U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Exception when search SID \"{0}\" from AD \"{1}\". Exception={2}", new object[]
				{
					PeopleEditor.GetSidHexRepresentation(rgbySID),
					gcPath.Name,
					ex.Message
				});
			}
			if (arrayList != null && arrayList.Count > 0)
			{
				resultPropertyCollection = ((PeopleEditor.SearchedADResult)arrayList[0]).ADResult;
			}
			return resultPropertyCollection;
		}

		// Token: 0x060093E6 RID: 37862 RVA: 0x003F8268 File Offset: 0x003F6468
		internal static int SearchFromGC(SPActiveDirectoryDomain domain, string strFilter, string[] rgstrProp, int nTimeout, int nSizeLimit, SPUserCollection spUsers, out ArrayList rgResults)
		{
			rgResults = new ArrayList(20);
			SearchResultCollection searchResultCollection = null;
			int num = 0;
			if (nSizeLimit <= 0)
			{
				nSizeLimit = 200;
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectorySearcher directorySearcher = domain.GetDirectorySearcher();
					directorySearcher.Filter = strFilter;
					directorySearcher.PageSize = 20;
					directorySearcher.SearchScope = SearchScope.Subtree;
					directorySearcher.SizeLimit = nSizeLimit + 1;
					if (rgstrProp != null)
					{
						directorySearcher.PropertiesToLoad.AddRange(rgstrProp);
					}
					directorySearcher.PropertiesToLoad.Add(PeopleEditor.MasterSID);
					TimeSpan timeSpan = new TimeSpan(0, 0, nTimeout);
					directorySearcher.ServerPageTimeLimit = timeSpan;
					directorySearcher.ServerTimeLimit = timeSpan;
					try
					{
						DateTime dateTime = DateTime.Now.AddSeconds((double)nTimeout);
						ULS.SendTraceTag(1718907185U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "SearchFromGC name = {0}. start ...", new object[] { domain.Name });
						ULS.SendTraceTag(4468831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SearchFromGC query = {0}", new object[] { strFilter });
						searchResultCollection = directorySearcher.FindAll();
						int num2 = 0;
						foreach (object obj in searchResultCollection)
						{
							SearchResult searchResult = (SearchResult)obj;
							string text = null;
							SPAdvApi32.SID_NAME_USE sid_NAME_USE;
							if (PeopleEditor.HideInactiveProfiles)
							{
								ResultPropertyValueCollection resultPropertyValueCollection = searchResult.Properties["distinguishedName"];
								if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count == 1)
								{
									string text2 = resultPropertyValueCollection[0] as string;
									text = SPNtDsApi32.TranslateUserName(text2, SPNtDsApi32.DS_NAME_FORMAT.DS_FQDN_1779_NAME, SPNtDsApi32.DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME);
								}
								PeopleEditor.GetAccountName(searchResult.Properties, out sid_NAME_USE);
							}
							else
							{
								text = PeopleEditor.GetAccountName(searchResult.Properties, out sid_NAME_USE);
							}
							if (!string.IsNullOrEmpty(text))
							{
								int num3 = -1;
								if (spUsers != null)
								{
									num3 = spUsers.TryGetIdByLogin(text);
								}
								if (spUsers == null || num3 != -1)
								{
									if (rgResults.Count < nSizeLimit)
									{
										rgResults.Add(new PeopleEditor.SearchedADResult(text, sid_NAME_USE, (num3 != -1) ? num3.ToString(CultureInfo.InvariantCulture) : string.Empty, searchResult.Properties));
									}
									else
									{
										num = 1;
									}
								}
								num2++;
								if (num2 > nSizeLimit || DateTime.Now > dateTime)
								{
									break;
								}
							}
						}
						ULS.SendTraceTag(1718907186U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "SearchFromGC name = {0}. returned. Result count = {1}", new object[] { domain.Name, num2 });
					}
					finally
					{
						if (searchResultCollection != null)
						{
							searchResultCollection.Dispose();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718907187U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "SearchFromGC name = {0}. Error Message: {1}", new object[] { domain.Name, ex.Message });
				throw;
			}
			return num;
		}

		// Token: 0x060093E7 RID: 37863 RVA: 0x003F8574 File Offset: 0x003F6774
		internal static string GetLDAPOctetString(byte[] rgbyBin, bool fWithByteSeperator)
		{
			char c = '\\';
			if (rgbyBin == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(86);
			for (int i = 0; i < rgbyBin.Length; i++)
			{
				if (fWithByteSeperator)
				{
					stringBuilder.Append(c);
				}
				if (rgbyBin[i] < 16)
				{
					stringBuilder.Append('0');
				}
				stringBuilder.Append(rgbyBin[i].ToString("X", CultureInfo.InvariantCulture));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060093E8 RID: 37864 RVA: 0x003F85E4 File Offset: 0x003F67E4
		public static string GetSidHexRepresentation(byte[] SID)
		{
			if (SID == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder("0x", 60);
			for (int i = 0; i < SID.Length; i++)
			{
				if (SID[i] < 16)
				{
					stringBuilder.Append('0');
				}
				stringBuilder.Append(SID[i].ToString("X", CultureInfo.InvariantCulture));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060093E9 RID: 37865 RVA: 0x003F8644 File Offset: 0x003F6844
		internal static byte[] GetSIDFromHexRepresentation(string sidHex)
		{
			if (sidHex == null)
			{
				return null;
			}
			if (sidHex.Length < 32 || !sidHex.Substring(0, 2).Equals("0x") || sidHex.Length % 2 != 0)
			{
				throw new ArgumentException("sidHex");
			}
			int num = (sidHex.Length - 2) / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = byte.Parse(sidHex.Substring((i + 1) * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			return array;
		}

		// Token: 0x060093EA RID: 37866 RVA: 0x003F86C8 File Offset: 0x003F68C8
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal static string GetAccountFromSid(byte[] bSid, out string domainName, out string userName, out SPAdvApi32.SID_NAME_USE sidUse)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			StringBuilder stringBuilder2 = new StringBuilder(256);
			sidUse = SPAdvApi32.SID_NAME_USE.SidTypeUnknown;
			int num = 256;
			int num2 = 256;
			ULS.SendTraceTag(1718907188U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "GetAccountNameFromSid \"{0}\" start ...", new object[] { PeopleEditor.GetSidHexRepresentation(bSid) });
			bool flag = PeopleEditor.NativeMethods.LookupAccountSid(null, bSid, stringBuilder2, ref num2, stringBuilder, ref num, ref sidUse);
			ULS.SendTraceTag(1718907189U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "GetAccountNameFromSid \"{0}\" returned. returnValue={1}", new object[]
			{
				PeopleEditor.GetSidHexRepresentation(bSid),
				flag
			});
			if (!flag)
			{
				throw new Win32Exception();
			}
			domainName = stringBuilder.ToString();
			userName = stringBuilder2.ToString().ToLowerInvariant();
			int num3 = userName.IndexOf('@');
			if (num3 > 0)
			{
				userName = userName.Substring(0, num3);
			}
			return domainName + '\\' + userName;
		}

		// Token: 0x060093EB RID: 37867 RVA: 0x003F87B4 File Offset: 0x003F69B4
		public static string GetAccountFromSid(byte[] bSid)
		{
			string text;
			string text2;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE;
			return PeopleEditor.GetAccountFromSid(bSid, out text, out text2, out sid_NAME_USE);
		}

		// Token: 0x060093EC RID: 37868 RVA: 0x003F87D0 File Offset: 0x003F69D0
		internal static bool SidIsGroup(byte[] bSid)
		{
			string text;
			string text2;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE;
			PeopleEditor.GetAccountFromSid(bSid, out text, out text2, out sid_NAME_USE);
			return SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup == sid_NAME_USE || SPAdvApi32.SID_NAME_USE.SidTypeGroup == sid_NAME_USE;
		}

		// Token: 0x04005207 RID: 20999
		internal const string DefaultMembershipProviderWildcard = "";

		// Token: 0x04005208 RID: 21000
		internal const string MembershipProviderWildcardsConfigNode = "SharePoint/PeoplePickerWildcards";

		// Token: 0x04005209 RID: 21001
		internal const string PrimaryDisplayName = "displayName";

		// Token: 0x0400520A RID: 21002
		internal const int MAXLen_SearchString = 50;

		// Token: 0x0400520B RID: 21003
		internal const int Timeout_UserSearch = 20;

		// Token: 0x0400520C RID: 21004
		internal const int MaxReturns_UserSearch = 1000;

		// Token: 0x0400520D RID: 21005
		private const string AllUsersOnTenantClaimProviderName = "TenantAllUsers";

		// Token: 0x0400520E RID: 21006
		private const string strIsForceClaim = "ISFORCECLAIM";

		// Token: 0x0400520F RID: 21007
		private const string strIsClaimsDisabled = "ISCLAIMSDISABLED";

		// Token: 0x04005210 RID: 21008
		private const string strEnabledClaimProviders = "ENABLEDCLAIMPROVIDERS";

		// Token: 0x04005211 RID: 21009
		private bool m_onInitCalled;

		// Token: 0x04005212 RID: 21010
		private string m_commaSeparatedAccountsDelayedUntilOnInit;

		// Token: 0x04005213 RID: 21011
		private string m_strAccountTypes = "User";

		// Token: 0x04005214 RID: 21012
		private string m_strTitle = string.Empty;

		// Token: 0x04005215 RID: 21013
		private string m_strDescription = string.Empty;

		// Token: 0x04005216 RID: 21014
		private string m_strSPGroup = string.Empty;

		// Token: 0x04005217 RID: 21015
		private int m_strSPGroupID = -1;

		// Token: 0x04005218 RID: 21016
		private SPPrincipalSource m_defaultPrincipalSource;

		// Token: 0x04005219 RID: 21017
		private Hashtable m_htMoreMatches = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));

		// Token: 0x0400521A RID: 21018
		private SPGroup SPGroupValue;

		// Token: 0x0400521B RID: 21019
		private SPUserCollection SPUsers;

		// Token: 0x0400521C RID: 21020
		private bool m_fAcceptAnyEmailAddresses;

		// Token: 0x0400521D RID: 21021
		private bool m_fAugmentEntitiesFromUserInfo;

		// Token: 0x0400521E RID: 21022
		internal static readonly PeopleEditor.SearchParameter[] SearchParametersSequentialForestSearch = new PeopleEditor.SearchParameter[]
		{
			new PeopleEditor.SearchParameter("(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0}*)(displayName={0}*)(cn={0}*)(mail={0}*)(sn={0}*)(SamAccountName={1}*)(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0}){2}))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0}*)(displayName={0}*)(cn={0}*)(mail={0}*)(sn={0}*)(SamAccountName={1}*)(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})(userPrincipalName={0}*){2}))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0})(displayName={0})(cn={0})(mail={0})(samAccountName={0})(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0})(displayName={0})(cn={0})(mail={0})(samAccountName={0})(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})(userPrincipalName={0})))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(mail={0})(proxyAddresses=SMTP:{0})))"),
			new PeopleEditor.SearchParameter("(&(objectCategory=group)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*)(mail={0}*)(proxyAddresses=SMTP:{0}){2}))", "(&(objectCategory=group)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*)(mail={0}*)(proxyAddresses=SMTP:{0}){2}))", "(&(objectCategory=group)(|(name={0})(displayname={0})(SamAccountName={0})(mail={0})(proxyAddresses=SMTP:{0})(objectSID={0})))", "(&(objectCategory=group)(|(name={0})(displayname={0})(SamAccountName={0})(mail={0})(proxyAddresses=SMTP:{0})(objectSID={0})))", "(&(objectCategory=group)(|(mail={0})(cn={0})(proxyAddresses=SMTP:{0})))"),
			new PeopleEditor.SearchParameter("(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0})(displayName={0})(cn={0})(samAccountName={0})(objectSID={0})))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0})(displayName={0})(cn={0})(samAccountName={0})(objectSID={0})))", null)
		};

		// Token: 0x0400521F RID: 21023
		internal static readonly PeopleEditor.SearchParameter[] SearchParametersUsingReplicatedADSearch = new PeopleEditor.SearchParameter[]
		{
			new PeopleEditor.SearchParameter("(&(objectCategory=person)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=person)(|(anr={0}*)(SamAccountName={1}*)(userPrincipalName={0}*){2}))", "(&(objectCategory=person)(anr={0}))", "(&(objectCategory=person)(|(anr={0})(userPrincipalName={0})))", "(&(objectCategory=person)(|(mail={0})(proxyAddresses=SMTP:{0})))"),
			new PeopleEditor.SearchParameter("(&(objectCategory=group)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(|(mail={0})(cn={0})(proxyAddresses=SMTP:{0})))"),
			new PeopleEditor.SearchParameter("(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0})(objectSID={0})))", null)
		};

		// Token: 0x04005220 RID: 21024
		private bool[] AccountSelection;

		// Token: 0x04005221 RID: 21025
		internal static char CustomPropertySeparator = ';';

		// Token: 0x04005222 RID: 21026
		private bool ExactMatch;

		// Token: 0x04005223 RID: 21027
		private static char[] ms_arrChCommaSeparator = new char[] { ',' };

		// Token: 0x04005224 RID: 21028
		private static string ms_strAcceptAnyEmailAddressObjTag = "AcceptAnyEmailAddress";

		// Token: 0x04005225 RID: 21029
		private static string ms_sUnvalidatedEmailAddress = "UNVALIDATED_EMAIL_ADDRESS";

		// Token: 0x04005226 RID: 21030
		private bool m_validateResolvedEntity;

		// Token: 0x04005227 RID: 21031
		private static string IE55PlusDialogFeature = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : 400pt; dialogHeight : 300pt;";

		// Token: 0x04005228 RID: 21032
		private static string NoneIE55PlusDialogFeature = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width=400,height=300";

		// Token: 0x02000D64 RID: 3428
		public enum AccountType
		{
			// Token: 0x0400522A RID: 21034
			User,
			// Token: 0x0400522B RID: 21035
			DL,
			// Token: 0x0400522C RID: 21036
			SecGroup,
			// Token: 0x0400522D RID: 21037
			SPGroup
		}

		// Token: 0x02000D65 RID: 3429
		internal struct PeopleInfo
		{
			// Token: 0x0400522E RID: 21038
			public static readonly string AccountName = "AccountName";

			// Token: 0x0400522F RID: 21039
			public static readonly string DisplayName = "DisplayName";

			// Token: 0x04005230 RID: 21040
			public static readonly string JobTitle = "Title";

			// Token: 0x04005231 RID: 21041
			public static readonly string Department = "Department";

			// Token: 0x04005232 RID: 21042
			public static readonly string Email = "Email";

			// Token: 0x04005233 RID: 21043
			public static readonly string SPUserId = "SPUserID";

			// Token: 0x04005234 RID: 21044
			public static readonly string SPGroupId = "SPGroupID";

			// Token: 0x04005235 RID: 21045
			public static readonly string SIPAddress = "SIPAddress";

			// Token: 0x04005236 RID: 21046
			public static readonly string PrincipalType = "PrincipalType";

			// Token: 0x04005237 RID: 21047
			public static readonly string MobilePhone = "MobilePhone";

			// Token: 0x04005238 RID: 21048
			public static readonly string WorkPhone = "WorkPhone";

			// Token: 0x04005239 RID: 21049
			public static readonly string Location = "Location";

			// Token: 0x0400523A RID: 21050
			public static readonly string OtherMails = "OtherMails";

			// Token: 0x0400523B RID: 21051
			public static readonly string UserState = "UserState";
		}

		// Token: 0x02000D66 RID: 3430
		internal class SearchParameter
		{
			// Token: 0x060093EF RID: 37871 RVA: 0x003F89B5 File Offset: 0x003F6BB5
			public SearchParameter(string nameSearchFilter, string nameSearchFilterWithUpn, string exactMatchFilter, string exactMatchFilterWithUpn, string emailOnlyExactMatchFilter)
			{
				this.NameSearchFilter = nameSearchFilter;
				this.NameSearchFilterWithUpn = nameSearchFilterWithUpn;
				this.ExactMatchFilter = exactMatchFilter;
				this.ExactMatchFilterWithUpn = exactMatchFilterWithUpn;
				this.EmailOnlyExactMatchFilter = emailOnlyExactMatchFilter;
			}

			// Token: 0x0400523C RID: 21052
			public string NameSearchFilter;

			// Token: 0x0400523D RID: 21053
			public string NameSearchFilterWithUpn;

			// Token: 0x0400523E RID: 21054
			public string ExactMatchFilter;

			// Token: 0x0400523F RID: 21055
			public string ExactMatchFilterWithUpn;

			// Token: 0x04005240 RID: 21056
			public string EmailOnlyExactMatchFilter;
		}

		// Token: 0x02000D67 RID: 3431
		internal class SearchedADResult
		{
			// Token: 0x060093F0 RID: 37872 RVA: 0x003F89E2 File Offset: 0x003F6BE2
			internal SearchedADResult(string accountName, SPAdvApi32.SID_NAME_USE sidNameUse, string spUserID, ResultPropertyCollection adResult)
			{
				this.AccountName = accountName;
				this.SidNameUse = sidNameUse;
				this.SPUserID = spUserID;
				this.ADResult = adResult;
			}

			// Token: 0x04005241 RID: 21057
			public string AccountName;

			// Token: 0x04005242 RID: 21058
			public SPAdvApi32.SID_NAME_USE SidNameUse;

			// Token: 0x04005243 RID: 21059
			public string SPUserID;

			// Token: 0x04005244 RID: 21060
			public ResultPropertyCollection ADResult;
		}

		// Token: 0x02000D68 RID: 3432
		internal static class NativeMethods
		{
			// Token: 0x060093F1 RID: 37873
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool LookupAccountSid(string SystemName, byte[] bSid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SPAdvApi32.SID_NAME_USE peUse);

			// Token: 0x04005245 RID: 21061
			public const uint ERROR_DS_GC_NOT_AVAILABLE = 8217U;
		}
	}
}
