using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002273 RID: 8819
	[ValidationProperty("InitialUserAccounts")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClientPeoplePicker : WebControl, IValidator, IPostBackDataHandler
	{
		// Token: 0x170066B3 RID: 26291
		// (get) Token: 0x060159DE RID: 88542 RVA: 0x0084BBB3 File Offset: 0x00849DB3
		// (set) Token: 0x060159DF RID: 88543 RVA: 0x0084BBBB File Offset: 0x00849DBB
		public bool Required { get; set; }

		// Token: 0x170066B4 RID: 26292
		// (get) Token: 0x060159E0 RID: 88544 RVA: 0x0084BBC4 File Offset: 0x00849DC4
		// (set) Token: 0x060159E1 RID: 88545 RVA: 0x0084BBCC File Offset: 0x00849DCC
		public bool AllowMultipleEntities
		{
			get
			{
				return this.m_bAllowMultipleEntities;
			}
			set
			{
				this.m_bAllowMultipleEntities = value;
			}
		}

		// Token: 0x170066B5 RID: 26293
		// (get) Token: 0x060159E2 RID: 88546 RVA: 0x0084BBD5 File Offset: 0x00849DD5
		// (set) Token: 0x060159E3 RID: 88547 RVA: 0x0084BBF2 File Offset: 0x00849DF2
		public int MaximumEntitySuggestions
		{
			get
			{
				if (this.m_iMaximumEntitySuggestions == null)
				{
					return 30;
				}
				return this.m_iMaximumEntitySuggestions.Value;
			}
			set
			{
				this.m_iMaximumEntitySuggestions = new int?(value);
			}
		}

		// Token: 0x170066B6 RID: 26294
		// (get) Token: 0x060159E4 RID: 88548 RVA: 0x0084BC00 File Offset: 0x00849E00
		// (set) Token: 0x060159E5 RID: 88549 RVA: 0x0084BC08 File Offset: 0x00849E08
		public bool AllowEmailAddresses { get; set; }

		// Token: 0x170066B7 RID: 26295
		// (get) Token: 0x060159E6 RID: 88550 RVA: 0x0084BC11 File Offset: 0x00849E11
		// (set) Token: 0x060159E7 RID: 88551 RVA: 0x0084BC19 File Offset: 0x00849E19
		public bool AllowOnlyEmailAddresses { get; set; }

		// Token: 0x170066B8 RID: 26296
		// (get) Token: 0x060159E8 RID: 88552 RVA: 0x0084BC22 File Offset: 0x00849E22
		// (set) Token: 0x060159E9 RID: 88553 RVA: 0x0084BC2A File Offset: 0x00849E2A
		public int SharePointGroupID
		{
			get
			{
				return this.m_sharePointGroupID;
			}
			set
			{
				this.m_sharePointGroupID = value;
			}
		}

		// Token: 0x170066B9 RID: 26297
		// (get) Token: 0x060159EA RID: 88554 RVA: 0x0084BC33 File Offset: 0x00849E33
		// (set) Token: 0x060159EB RID: 88555 RVA: 0x0084BC3B File Offset: 0x00849E3B
		public string PrincipalAccountType
		{
			get
			{
				return this.m_strPrincipalAccountType;
			}
			set
			{
				this.m_strPrincipalAccountType = value;
			}
		}

		// Token: 0x170066BA RID: 26298
		// (get) Token: 0x060159EC RID: 88556 RVA: 0x0084BC44 File Offset: 0x00849E44
		// (set) Token: 0x060159ED RID: 88557 RVA: 0x0084BC61 File Offset: 0x00849E61
		public SPPrincipalSource PrincipalSource
		{
			get
			{
				if (this.m_spPrincipalSource == null)
				{
					return SPPrincipalSource.All;
				}
				return this.m_spPrincipalSource.Value;
			}
			set
			{
				this.m_spPrincipalSource = new SPPrincipalSource?(value);
			}
		}

		// Token: 0x170066BB RID: 26299
		// (get) Token: 0x060159EE RID: 88558 RVA: 0x0084BC6F File Offset: 0x00849E6F
		// (set) Token: 0x060159EF RID: 88559 RVA: 0x0084BC77 File Offset: 0x00849E77
		public bool ValidationEnabled
		{
			get
			{
				return this.m_bValidationEnabled;
			}
			set
			{
				this.m_bValidationEnabled = value;
			}
		}

		// Token: 0x170066BC RID: 26300
		// (get) Token: 0x060159F0 RID: 88560 RVA: 0x0084BC80 File Offset: 0x00849E80
		// (set) Token: 0x060159F1 RID: 88561 RVA: 0x0084BC88 File Offset: 0x00849E88
		public bool AllUrlZones { get; set; }

		// Token: 0x170066BD RID: 26301
		// (get) Token: 0x060159F2 RID: 88562 RVA: 0x0084BC91 File Offset: 0x00849E91
		// (set) Token: 0x060159F3 RID: 88563 RVA: 0x0084BC99 File Offset: 0x00849E99
		public SPUrlZone? UrlZone { get; set; }

		// Token: 0x170066BE RID: 26302
		// (get) Token: 0x060159F4 RID: 88564 RVA: 0x0084BCA2 File Offset: 0x00849EA2
		// (set) Token: 0x060159F5 RID: 88565 RVA: 0x0084BCAA File Offset: 0x00849EAA
		public Guid WebApplicationID { get; set; }

		// Token: 0x170066BF RID: 26303
		// (get) Token: 0x060159F6 RID: 88566 RVA: 0x0084BCB3 File Offset: 0x00849EB3
		// (set) Token: 0x060159F7 RID: 88567 RVA: 0x0084BCBB File Offset: 0x00849EBB
		public string EnabledClaimProviders { get; set; }

		// Token: 0x170066C0 RID: 26304
		// (get) Token: 0x060159F8 RID: 88568 RVA: 0x0084BCC4 File Offset: 0x00849EC4
		// (set) Token: 0x060159F9 RID: 88569 RVA: 0x0084BCCC File Offset: 0x00849ECC
		public bool ForceClaims { get; set; }

		// Token: 0x170066C1 RID: 26305
		// (get) Token: 0x060159FA RID: 88570 RVA: 0x0084BCD5 File Offset: 0x00849ED5
		// (set) Token: 0x060159FB RID: 88571 RVA: 0x0084BCDD File Offset: 0x00849EDD
		public bool SetFocus { get; set; }

		// Token: 0x170066C2 RID: 26306
		// (get) Token: 0x060159FC RID: 88572 RVA: 0x0084BCE6 File Offset: 0x00849EE6
		// (set) Token: 0x060159FD RID: 88573 RVA: 0x0084BCEE File Offset: 0x00849EEE
		public string Title { get; set; }

		// Token: 0x170066C3 RID: 26307
		// (get) Token: 0x060159FE RID: 88574 RVA: 0x0084BCF7 File Offset: 0x00849EF7
		// (set) Token: 0x060159FF RID: 88575 RVA: 0x0084BCFF File Offset: 0x00849EFF
		public string Description { get; set; }

		// Token: 0x170066C4 RID: 26308
		// (get) Token: 0x06015A00 RID: 88576 RVA: 0x0084BD08 File Offset: 0x00849F08
		// (set) Token: 0x06015A01 RID: 88577 RVA: 0x0084BD10 File Offset: 0x00849F10
		public string Direction
		{
			get
			{
				return this.m_strDirection;
			}
			set
			{
				this.m_strDirection = value;
			}
		}

		// Token: 0x170066C5 RID: 26309
		// (get) Token: 0x06015A02 RID: 88578 RVA: 0x0084BD19 File Offset: 0x00849F19
		// (set) Token: 0x06015A03 RID: 88579 RVA: 0x0084BD21 File Offset: 0x00849F21
		public bool AutoFillEnabled
		{
			get
			{
				return this.m_bAutoFillEnabled;
			}
			set
			{
				this.m_bAutoFillEnabled = value;
			}
		}

		// Token: 0x170066C6 RID: 26310
		// (get) Token: 0x06015A04 RID: 88580 RVA: 0x0084BD2A File Offset: 0x00849F2A
		// (set) Token: 0x06015A05 RID: 88581 RVA: 0x0084BD32 File Offset: 0x00849F32
		public string OnValueChangedClientScript { get; set; }

		// Token: 0x170066C7 RID: 26311
		// (get) Token: 0x06015A06 RID: 88582 RVA: 0x0084BD3B File Offset: 0x00849F3B
		// (set) Token: 0x06015A07 RID: 88583 RVA: 0x0084BD43 File Offset: 0x00849F43
		public string OnUserResolvedClientScript { get; set; }

		// Token: 0x170066C8 RID: 26312
		// (get) Token: 0x06015A08 RID: 88584 RVA: 0x0084BD4C File Offset: 0x00849F4C
		// (set) Token: 0x06015A09 RID: 88585 RVA: 0x0084BD54 File Offset: 0x00849F54
		public string OnControlValidateClientScript { get; set; }

		// Token: 0x170066C9 RID: 26313
		// (get) Token: 0x06015A0A RID: 88586 RVA: 0x0084BD5D File Offset: 0x00849F5D
		// (set) Token: 0x06015A0B RID: 88587 RVA: 0x0084BD65 File Offset: 0x00849F65
		public int Rows { get; set; }

		// Token: 0x170066CA RID: 26314
		// (get) Token: 0x06015A0C RID: 88588 RVA: 0x0084BD6E File Offset: 0x00849F6E
		// (set) Token: 0x06015A0D RID: 88589 RVA: 0x0084BD76 File Offset: 0x00849F76
		public int VisibleSuggestions
		{
			get
			{
				return this.m_visibleSuggestions;
			}
			set
			{
				this.m_visibleSuggestions = value;
			}
		}

		// Token: 0x170066CB RID: 26315
		// (get) Token: 0x06015A0E RID: 88590 RVA: 0x0084BD7F File Offset: 0x00849F7F
		// (set) Token: 0x06015A0F RID: 88591 RVA: 0x0084BD87 File Offset: 0x00849F87
		public string InitialHelpText { get; set; }

		// Token: 0x170066CC RID: 26316
		// (get) Token: 0x06015A10 RID: 88592 RVA: 0x0084BD90 File Offset: 0x00849F90
		// (set) Token: 0x06015A11 RID: 88593 RVA: 0x0084BD98 File Offset: 0x00849F98
		public bool UseLocalSuggestionCache
		{
			get
			{
				return this.m_useLocalSuggestionCache;
			}
			set
			{
				this.m_useLocalSuggestionCache = value;
			}
		}

		// Token: 0x170066CD RID: 26317
		// (get) Token: 0x06015A12 RID: 88594 RVA: 0x0084BDA1 File Offset: 0x00849FA1
		// (set) Token: 0x06015A13 RID: 88595 RVA: 0x0084BDA9 File Offset: 0x00849FA9
		internal Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings PickerQuerySettings { get; set; }

		// Token: 0x170066CE RID: 26318
		// (get) Token: 0x06015A14 RID: 88596 RVA: 0x0084BDB4 File Offset: 0x00849FB4
		private Dictionary<string, object> ControlSchema
		{
			get
			{
				if (this.m_dictControlSchema == null)
				{
					this.m_dictControlSchema = new Dictionary<string, object>();
					this.m_dictControlSchema["UrlZone"] = this.UrlZone;
					this.m_dictControlSchema["AllUrlZones"] = this.AllUrlZones;
					this.m_dictControlSchema["ForceClaims"] = this.ForceClaims;
					this.m_dictControlSchema["WebApplicationID"] = this.WebApplicationID.ToString("B");
					this.m_dictControlSchema["SharePointGroupID"] = this.SharePointGroupID;
					this.m_dictControlSchema["AllowEmailAddresses"] = this.AllowEmailAddresses;
					this.m_dictControlSchema["AllowOnlyEmailAddresses"] = this.AllowOnlyEmailAddresses;
					this.m_dictControlSchema["PrincipalAccountType"] = this.PrincipalAccountType;
					this.m_dictControlSchema["EnabledClaimProviders"] = this.EnabledClaimProviders;
					this.m_dictControlSchema["SearchPrincipalSource"] = this.SearchPrincipalSource;
					this.m_dictControlSchema["ResolvePrincipalSource"] = this.ResolvePrincipalSource;
					this.m_dictControlSchema["MaximumEntitySuggestions"] = this.MaximumEntitySuggestions;
					this.m_dictControlSchema["Required"] = this.Required;
					this.m_dictControlSchema["AutoFillEnabled"] = this.AutoFillEnabled;
					this.m_dictControlSchema["VisibleSuggestions"] = this.VisibleSuggestions;
					this.m_dictControlSchema["AllowMultipleValues"] = this.AllowMultipleEntities;
					this.m_dictControlSchema["OnValueChangedClientScript"] = this.OnValueChangedClientScript;
					this.m_dictControlSchema["OnUserResolvedClientScript"] = this.OnUserResolvedClientScript;
					this.m_dictControlSchema["OnControlValidateClientScript"] = this.OnControlValidateClientScript;
					this.m_dictControlSchema["InitialSuggestions"] = this.m_initialSuggestions;
					this.m_dictControlSchema["UseLocalSuggestionCache"] = this.UseLocalSuggestionCache;
					this.m_dictControlSchema["Rows"] = this.Rows;
					this.m_dictControlSchema["Width"] = this.Width.ToString();
					this.m_dictControlSchema["Type"] = "User";
					this.m_dictControlSchema["Direction"] = this.Direction;
					this.m_dictControlSchema["FieldType"] = this.FieldType;
					this.m_dictControlSchema["Description"] = this.Description;
					this.m_dictControlSchema["Title"] = (this.m_dictControlSchema["Name"] = this.Title);
					this.m_dictControlSchema["SetFocus"] = this.SetFocus;
					this.m_dictControlSchema["ErrorMessage"] = this.ErrorMessage;
					this.m_dictControlSchema["ServerInputName"] = this.UniqueID;
					this.m_dictControlSchema["InitialHelpText"] = this.InitialHelpText;
					if (!SPKillSwitch.IsActivated(ClientPeoplePicker.IncludeQuerySettingsKSId, "11/28/2017", "IncludeQuerySettings"))
					{
						this.m_dictControlSchema["QuerySettings"] = this.PickerQuerySettings;
					}
				}
				return this.m_dictControlSchema;
			}
		}

		// Token: 0x170066CF RID: 26319
		// (get) Token: 0x06015A15 RID: 88597 RVA: 0x0084C146 File Offset: 0x0084A346
		private string FieldType
		{
			get
			{
				if (!this.AllowMultipleEntities)
				{
					return "User";
				}
				return "UserMulti";
			}
		}

		// Token: 0x170066D0 RID: 26320
		// (get) Token: 0x06015A16 RID: 88598 RVA: 0x0084C15B File Offset: 0x0084A35B
		private SPPrincipalSource SearchPrincipalSource
		{
			get
			{
				if (this.m_spPrincipalSource != null)
				{
					return this.m_spPrincipalSource.Value;
				}
				return SPPrincipalSource.All;
			}
		}

		// Token: 0x170066D1 RID: 26321
		// (get) Token: 0x06015A17 RID: 88599 RVA: 0x0084C178 File Offset: 0x0084A378
		private SPPrincipalSource ResolvePrincipalSource
		{
			get
			{
				if (this.m_spPrincipalSource != null)
				{
					return this.m_spPrincipalSource.Value;
				}
				if (this.Web != null && this.Web.IsADAccountCreationMode)
				{
					return SPPrincipalSource.UserInfoList;
				}
				return SPPrincipalSource.All;
			}
		}

		// Token: 0x170066D2 RID: 26322
		// (get) Token: 0x06015A18 RID: 88600 RVA: 0x0084C1AC File Offset: 0x0084A3AC
		private SPPrincipalType PrincipalType
		{
			get
			{
				bool[] array = new bool[4];
				array[0] = true;
				bool[] array2 = array;
				PeopleEditor.SetAccountSelection(this.PrincipalAccountType, ref array2);
				return PeopleEditor.ConvertAccountSelectionToPrincipalTypes(array2);
			}
		}

		// Token: 0x170066D3 RID: 26323
		// (get) Token: 0x06015A19 RID: 88601 RVA: 0x0084C1D9 File Offset: 0x0084A3D9
		private SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = SPControl.GetContextWeb(HttpContext.Current);
				}
				return this.m_web;
			}
		}

		// Token: 0x170066D4 RID: 26324
		// (get) Token: 0x06015A1A RID: 88602 RVA: 0x0084C1F9 File Offset: 0x0084A3F9
		// (set) Token: 0x06015A1B RID: 88603 RVA: 0x0084C201 File Offset: 0x0084A401
		public string InitialUserAccounts
		{
			get
			{
				return this.AllEntityKeysString;
			}
			set
			{
				if (this.m_initComplete)
				{
					this.AddEntitiesFromUserKeys(value);
					this.Validate();
					return;
				}
				this.m_initialUserAccounts = value;
			}
		}

		// Token: 0x170066D5 RID: 26325
		// (get) Token: 0x06015A1C RID: 88604 RVA: 0x0084C220 File Offset: 0x0084A420
		public List<PickerEntity> AllEntities
		{
			get
			{
				return this.m_listAllEntities;
			}
		}

		// Token: 0x170066D6 RID: 26326
		// (get) Token: 0x06015A1D RID: 88605 RVA: 0x0084C228 File Offset: 0x0084A428
		public ArrayList ResolvedEntities
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (PickerEntity pickerEntity in this.m_listAllEntities)
				{
					if (pickerEntity.IsResolved)
					{
						arrayList.Add(pickerEntity);
					}
				}
				return arrayList;
			}
		}

		// Token: 0x170066D7 RID: 26327
		// (get) Token: 0x06015A1E RID: 88606 RVA: 0x0084C28C File Offset: 0x0084A48C
		private string AllEntityKeysString
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (PickerEntity pickerEntity in this.m_listAllEntities)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(pickerEntity.Key);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06015A1F RID: 88607 RVA: 0x0084C308 File Offset: 0x0084A508
		public void SetPrincipalSource(SPPrincipalSource source)
		{
			this.m_spPrincipalSource = new SPPrincipalSource?(source);
		}

		// Token: 0x06015A20 RID: 88608 RVA: 0x0084C318 File Offset: 0x0084A518
		internal void SetPrincipalAsResolveEntity(SPPrincipal principal)
		{
			if (principal == null)
			{
				return;
			}
			ArrayList arrayList = PeopleEditor.ConvertSPPrincipalToPickerEntity(principal);
			List<PickerEntity> list = new List<PickerEntity>();
			foreach (object obj in arrayList)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				list.Add(pickerEntity);
			}
			this.AddEntities(list);
		}

		// Token: 0x06015A21 RID: 88609 RVA: 0x0084C388 File Offset: 0x0084A588
		public void AddEntities(List<PickerEntity> newEntities)
		{
			foreach (PickerEntity pickerEntity in newEntities)
			{
				string text = pickerEntity.Key.Trim();
				if (!string.IsNullOrEmpty(text) && !this.m_dictAllEntityKeys.ContainsKey(text))
				{
					this.m_listAllEntities.Add(pickerEntity);
					this.m_dictAllEntityKeys.Add(text, pickerEntity);
				}
			}
			this.Validate();
		}

		// Token: 0x06015A22 RID: 88610 RVA: 0x0084C410 File Offset: 0x0084A610
		public void SetInitialSuggestions(List<PickerEntity> suggestions)
		{
			this.m_initialSuggestions = suggestions;
		}

		// Token: 0x06015A23 RID: 88611 RVA: 0x0084C41C File Offset: 0x0084A61C
		private Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters GetQueryParams(bool bResolve)
		{
			SPGroup groupById = ClientPeoplePicker.GetGroupById(this.Web, this.SharePointGroupID);
			SPPrincipalSource spprincipalSource = (bResolve ? this.ResolvePrincipalSource : this.SearchPrincipalSource);
			if (bResolve && PeopleEditor.LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, this.WebApplicationID))
			{
				spprincipalSource = SPPrincipalSource.UserInfoList;
			}
			if (!bResolve && PeopleEditor.LimitSearchPrincipalSourceToSiteCollection(SPContext.Current, this.WebApplicationID))
			{
				spprincipalSource = SPPrincipalSource.UserInfoList;
			}
			return new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters
			{
				Web = this.Web,
				SharePointGroup = groupById,
				SharePointGroupUsers = ClientPeoplePicker.GetUsersFromGroup(groupById),
				Required = this.Required,
				AllowMultipleEntities = this.AllowMultipleEntities,
				PrincipalSource = spprincipalSource,
				UrlZone = ((this.UrlZone != null) ? this.UrlZone.Value : SPUrlZone.Default),
				UrlZoneSpecified = (this.UrlZone != null),
				ForceClaims = this.ForceClaims,
				AllUrlZones = this.AllUrlZones,
				PrincipalType = this.PrincipalType,
				WebApplicationID = this.WebApplicationID,
				SharePointGroupID = this.SharePointGroupID,
				AllowEmailAddresses = this.AllowEmailAddresses,
				AllowOnlyEmailAddresses = this.AllowOnlyEmailAddresses,
				EnabledClaimProviders = this.EnabledClaimProviders,
				MaximumEntitySuggestions = this.MaximumEntitySuggestions
			};
		}

		// Token: 0x06015A24 RID: 88612 RVA: 0x0084C56C File Offset: 0x0084A76C
		private static SPGroup GetGroupById(SPWeb web, int groupId)
		{
			try
			{
				if (web != null && groupId > 0)
				{
					return web.SiteGroups.GetByID(groupId);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06015A25 RID: 88613 RVA: 0x0084C5A8 File Offset: 0x0084A7A8
		private static SPUserCollection GetUsersFromGroup(SPGroup group)
		{
			if (group != null)
			{
				return group.Users;
			}
			return null;
		}

		// Token: 0x06015A26 RID: 88614 RVA: 0x0084C5B5 File Offset: 0x0084A7B5
		public static bool DoesUserHavePermissions(SPWeb web, SPGroup group)
		{
			return SPUtilityInternal.IsUserAuthenticated && web != null && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && (group == null || group.CanCurrentUserViewMembership);
		}

		// Token: 0x06015A27 RID: 88615 RVA: 0x0084C5E4 File Offset: 0x0084A7E4
		private static bool IsClaimsMode(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			try
			{
				if (qParams.ForceClaims)
				{
					return true;
				}
				Guid webApplicationID = qParams.WebApplicationID;
				if (webApplicationID != Guid.Empty)
				{
					SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(webApplicationID);
					if (spwebApplication != null)
					{
						return spwebApplication.UseClaimsAuthentication;
					}
				}
				SPWeb web = qParams.Web;
				if (web != null && web.Site != null && web.Site.WebApplication != null)
				{
					return web.Site.WebApplication.UseClaimsAuthentication;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06015A28 RID: 88616 RVA: 0x0084C684 File Offset: 0x0084A884
		private static bool AcceptAnyEmail(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			return qParams.AllowEmailAddresses && PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.User);
		}

		// Token: 0x06015A29 RID: 88617 RVA: 0x0084C69C File Offset: 0x0084A89C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
			if (!string.IsNullOrEmpty(this.m_initialUserAccounts))
			{
				this.AddEntitiesFromUserKeys(this.m_initialUserAccounts);
				this.Validate();
			}
			this.m_initComplete = true;
			this.m_initialUserAccounts = null;
		}

		// Token: 0x06015A2A RID: 88618 RVA: 0x0084C6F0 File Offset: 0x0084A8F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!ClientPeoplePicker.DoesUserHavePermissions(this.Web, ClientPeoplePicker.GetGroupById(this.Web, this.SharePointGroupID)))
			{
				return;
			}
			if (this.Page != null)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
			ScriptLink.RegisterOnDemand(this, this.Page, "autofill.js", false);
			ScriptLink.RegisterOnDemand(this, this.Page, "clientpeoplepicker.js", false);
			ScriptLink.RegisterOnDemand(this, this.Page, "SP.js", false);
			ScriptLink.Register(this, this.Page, "clienttemplates.js", false, false);
			ScriptLink.Register(this, this.Page, "clientforms.js", false, false);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SPClientPeoplePicker_InitStandaloneControlWrapper('");
			stringBuilder.Append(text);
			stringBuilder.Append("', ");
			stringBuilder.Append(javaScriptSerializer.Serialize(this.AllEntities));
			stringBuilder.Append(", ");
			stringBuilder.Append(javaScriptSerializer.Serialize(this.ControlSchema));
			stringBuilder.Append(");");
			string text2 = "InitPeoplePicker" + this.ClientID;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ClientPeoplePicker), text2))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ClientPeoplePicker), text2, stringBuilder.ToString());
			}
		}

		// Token: 0x06015A2B RID: 88619 RVA: 0x0084C850 File Offset: 0x0084AA50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (ClientPeoplePicker.DoesUserHavePermissions(this.Web, ClientPeoplePicker.GetGroupById(this.Web, this.SharePointGroupID)))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission", new object[0])));
			writer.RenderEndTag();
		}

		// Token: 0x06015A2C RID: 88620 RVA: 0x0084C8DC File Offset: 0x0084AADC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06015A2D RID: 88621 RVA: 0x0084C8DE File Offset: 0x0084AADE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool LoadPostData(string postDataKey, NameValueCollection values)
		{
			return this.LoadPostDataFromJSON(values[postDataKey]);
		}

		// Token: 0x06015A2E RID: 88622 RVA: 0x0084C8F0 File Offset: 0x0084AAF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		internal bool LoadPostDataFromJSON(string values)
		{
			this.AddEntitiesInternal(ClientPeoplePicker.LoadSerializedEntities(values));
			ClientPeoplePicker.ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ClientPeoplePicker.ValidateEntities(this.GetQueryParams(true), this.m_listAllEntities);
			this.m_listAllEntities = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
			this.m_dictAllEntityKeys = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys;
			return false;
		}

		// Token: 0x06015A2F RID: 88623 RVA: 0x0084C940 File Offset: 0x0084AB40
		private void AddEntitiesFromUserKeys(string userKeys)
		{
			ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult clientPeoplePickerEntityKeyParseResult = ClientPeoplePicker.ParseEntityKeys(userKeys);
			this.AddEntitiesInternal(clientPeoplePickerEntityKeyParseResult.AllEntities);
		}

		// Token: 0x06015A30 RID: 88624 RVA: 0x0084C960 File Offset: 0x0084AB60
		private void AddEntitiesInternal(List<PickerEntity> allEntities)
		{
			foreach (PickerEntity pickerEntity in allEntities)
			{
				if (!this.m_dictAllEntityKeys.ContainsKey(pickerEntity.Key))
				{
					this.m_listAllEntities.Add(pickerEntity);
					this.m_dictAllEntityKeys.Add(pickerEntity.Key, pickerEntity);
				}
			}
		}

		// Token: 0x170066D8 RID: 26328
		// (get) Token: 0x06015A31 RID: 88625 RVA: 0x0084C9D8 File Offset: 0x0084ABD8
		// (set) Token: 0x06015A32 RID: 88626 RVA: 0x0084C9F4 File Offset: 0x0084ABF4
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_bIsValid == null || this.m_bIsValid.Value;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_bIsValid = new bool?(value);
			}
		}

		// Token: 0x170066D9 RID: 26329
		// (get) Token: 0x06015A33 RID: 88627 RVA: 0x0084CA02 File Offset: 0x0084AC02
		// (set) Token: 0x06015A34 RID: 88628 RVA: 0x0084CA0A File Offset: 0x0084AC0A
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get;
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set;
		}

		// Token: 0x06015A35 RID: 88629 RVA: 0x0084CA14 File Offset: 0x0084AC14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Validate()
		{
			if (!this.ValidationEnabled)
			{
				return;
			}
			if (!this.Visible)
			{
				this.IsValid = true;
				return;
			}
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParams = this.GetQueryParams(true);
			ClientPeoplePicker.ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ClientPeoplePicker.ValidateEntities(queryParams, this.m_listAllEntities);
			this.m_listAllEntities = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
			this.m_dictAllEntityKeys = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys;
			this.IsValid = clientPeoplePickerEntityValidationResult.Valid;
			this.ErrorMessage = clientPeoplePickerEntityValidationResult.ErrorMessage;
		}

		// Token: 0x06015A36 RID: 88630 RVA: 0x0084CA8C File Offset: 0x0084AC8C
		public static List<PickerEntity> ValidateEntities(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams, List<PickerEntity> unresolvedEntities, bool bThrowOnValidationError)
		{
			ClientPeoplePicker.ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ClientPeoplePicker.ValidateEntities(qParams, unresolvedEntities);
			if (bThrowOnValidationError && !clientPeoplePickerEntityValidationResult.Valid)
			{
				throw new SPFieldUserValidationException(clientPeoplePickerEntityValidationResult.ErrorMessage, clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities);
			}
			return clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
		}

		// Token: 0x06015A37 RID: 88631 RVA: 0x0084CAD0 File Offset: 0x0084ACD0
		private static ClientPeoplePicker.ClientPeoplePickerEntityValidationResult ValidateEntities(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams, List<PickerEntity> unresolvedEntities)
		{
			ClientPeoplePicker.ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = new ClientPeoplePicker.ClientPeoplePickerEntityValidationResult();
			if (qParams == null || unresolvedEntities == null)
			{
				return clientPeoplePickerEntityValidationResult;
			}
			if (!ClientPeoplePicker.DoesUserHavePermissions(qParams.Web, qParams.SharePointGroup))
			{
				clientPeoplePickerEntityValidationResult.Valid = false;
				clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("PeoplePickerUnableToQueryUsers", new object[0]);
				return clientPeoplePickerEntityValidationResult;
			}
			foreach (PickerEntity pickerEntity in unresolvedEntities)
			{
				PickerEntity pickerEntity2 = pickerEntity;
				if (!pickerEntity2.IsResolved)
				{
					try
					{
						using (new SPMonitoredScope("Validate entity", 250U, new ISPScopedPerformanceMonitor[0]))
						{
							qParams.QueryString = pickerEntity.Key;
							pickerEntity2 = ClientPeoplePicker.ResolveEntity(qParams);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1635791U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Exception when resolving user. Error Message: {0}\n Callstack: {1}.", new object[] { ex.Message, ex.StackTrace });
					}
				}
				if (!clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys.ContainsKey(pickerEntity2.Key))
				{
					clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Add(pickerEntity2);
					clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys.Add(pickerEntity2.Key, pickerEntity2);
					clientPeoplePickerEntityValidationResult.Valid = clientPeoplePickerEntityValidationResult.Valid && pickerEntity2.IsResolved;
					if (!pickerEntity2.IsResolved && !string.IsNullOrEmpty(pickerEntity2.Description))
					{
						clientPeoplePickerEntityValidationResult.ErrorMessage = pickerEntity2.Description;
					}
				}
			}
			if (clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Count == 0 && qParams.Required)
			{
				clientPeoplePickerEntityValidationResult.Valid = false;
				clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ErrorMessageFriendlyRequiredField", new object[0]);
				return clientPeoplePickerEntityValidationResult;
			}
			if (clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Count > 1 && !qParams.AllowMultipleEntities)
			{
				clientPeoplePickerEntityValidationResult.Valid = false;
				clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ClientPeoplePickerSelectedTooMany", new object[0]);
				return clientPeoplePickerEntityValidationResult;
			}
			if (!clientPeoplePickerEntityValidationResult.Valid && string.IsNullOrEmpty(clientPeoplePickerEntityValidationResult.ErrorMessage))
			{
				clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ClientPeoplePickerEntityNotFound", new object[0]);
			}
			return clientPeoplePickerEntityValidationResult;
		}

		// Token: 0x06015A38 RID: 88632 RVA: 0x0084CD2C File Offset: 0x0084AF2C
		internal static List<PickerEntity> PickerEntityListFromUserCollection(SPFieldUserValueCollection users)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			if (users == null)
			{
				return list;
			}
			foreach (SPFieldUserValue spfieldUserValue in users)
			{
				list.Add(spfieldUserValue.ConvertToPickerEntity());
			}
			return list;
		}

		// Token: 0x06015A39 RID: 88633 RVA: 0x0084CD8C File Offset: 0x0084AF8C
		internal static List<PickerEntity> LoadSerializedEntities(string userStr)
		{
			if (string.IsNullOrEmpty(userStr))
			{
				return new List<PickerEntity>();
			}
			List<PickerEntity> list;
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				list = javaScriptSerializer.Deserialize<List<PickerEntity>>(userStr);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1856288U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Deserialize Failure: {0} - JSON: {1}\n", new object[] { ex.Message, userStr });
				list = new List<PickerEntity>();
			}
			return list;
		}

		// Token: 0x06015A3A RID: 88634 RVA: 0x0084CDFC File Offset: 0x0084AFFC
		private static ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult ParseEntityKeys(string strValue)
		{
			ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult clientPeoplePickerEntityKeyParseResult = new ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult();
			if (string.IsNullOrEmpty(strValue))
			{
				return clientPeoplePickerEntityKeyParseResult;
			}
			string[] array = strValue.Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length == 0)
			{
				return clientPeoplePickerEntityKeyParseResult;
			}
			foreach (string text in array)
			{
				text = text.Trim();
				if (!string.IsNullOrEmpty(text) && !clientPeoplePickerEntityKeyParseResult.AllEntityKeys.ContainsKey(text))
				{
					PickerEntity pickerEntity = new PickerEntity();
					pickerEntity.Key = text;
					pickerEntity.IsResolved = false;
					clientPeoplePickerEntityKeyParseResult.AllEntities.Add(pickerEntity);
					clientPeoplePickerEntityKeyParseResult.AllEntityKeys.Add(text, pickerEntity);
				}
			}
			return clientPeoplePickerEntityKeyParseResult;
		}

		// Token: 0x06015A3B RID: 88635 RVA: 0x0084CEA4 File Offset: 0x0084B0A4
		internal static Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters GetQueryParametersFromSPField(SPFieldUser fieldUser)
		{
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters();
			if (fieldUser == null)
			{
				return clientPeoplePickerQueryParameters;
			}
			clientPeoplePickerQueryParameters.Web = fieldUser.Fields.Web;
			clientPeoplePickerQueryParameters.Required = fieldUser.Required;
			clientPeoplePickerQueryParameters.AllowMultipleEntities = fieldUser.AllowMultipleValues;
			clientPeoplePickerQueryParameters.PrincipalSource = SPPrincipalSource.All;
			clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 30;
			SPGroup selectionGroupObject = fieldUser.SelectionGroupObject;
			if (selectionGroupObject != null)
			{
				clientPeoplePickerQueryParameters.SharePointGroup = selectionGroupObject;
				clientPeoplePickerQueryParameters.SharePointGroupID = selectionGroupObject.ID;
				clientPeoplePickerQueryParameters.SharePointGroupUsers = selectionGroupObject.Users;
			}
			bool[] array = new bool[4];
			bool[] array2 = array;
			PeopleEditor.SetAccountSelection(fieldUser.PrincipalAccountType, ref array2);
			clientPeoplePickerQueryParameters.PrincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(array2);
			return clientPeoplePickerQueryParameters;
		}

		// Token: 0x06015A3C RID: 88636 RVA: 0x0084CF44 File Offset: 0x0084B144
		internal static Dictionary<string, object> GetReliabilityProperties(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParameters)
		{
			if (queryParameters == null)
			{
				return null;
			}
			return new Dictionary<string, object>
			{
				{
					"queryTextLength",
					(queryParameters.QueryString != null) ? queryParameters.QueryString.Length : 0
				},
				{ "principalSource", queryParameters.PrincipalSource },
				{ "principalType", queryParameters.PrincipalType }
			};
		}

		// Token: 0x06015A3D RID: 88637 RVA: 0x0084CFB4 File Offset: 0x0084B1B4
		private static PickerEntity ResolveEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (!ClientPeoplePicker.ValidatePeoplePickerQueryParameters(qParams))
			{
				return ClientPeoplePicker.CreatePickerEntityNotFound(string.Empty);
			}
			List<PickerEntity> list;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) && SPUtility.ShouldUseFindPeopleInPeoplePicker())
			{
				list = ClientPeoplePicker.ResolveEntityUsingFindPeople(qParams);
			}
			else
			{
				list = ClientPeoplePicker.ExecuteResolveQuery(qParams);
			}
			if (list == null || list.Count == 0)
			{
				PickerEntity pickerEntity = new PickerEntity
				{
					IsResolved = false,
					Key = qParams.QueryString,
					Description = SPResource.GetString("ClientPeoplePickerEntityNotFound", new object[0])
				};
				if (!qParams.AllowEmailAddresses && ClientPeoplePicker.TryResolveSPEntityAsAnyEmail(new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams)
				{
					AllowEmailAddresses = true
				}) != null)
				{
					pickerEntity.Description = SPResource.GetString("ClientPeoplePickerCannotResolveEmailOnPrem", new object[0]);
				}
				return pickerEntity;
			}
			if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
			{
				if (list.Count == 1 && (list[0].IsResolved || list[0].IsBlocked))
				{
					return list[0];
				}
			}
			else if (list.Count == 1 && list[0].IsResolved)
			{
				return list[0];
			}
			return new PickerEntity
			{
				IsResolved = false,
				Key = qParams.QueryString,
				MultipleMatches = new ArrayList(list),
				Description = SPResource.GetString("PeoplePickerMoreResultsReturned", new object[0])
			};
		}

		// Token: 0x06015A3E RID: 88638 RVA: 0x0084D118 File Offset: 0x0084B318
		private static List<PickerEntity> ExecuteResolveQuery(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !ClientPeoplePicker.IsClaimsMode(qParams))
			{
				return ClientPeoplePicker.ResolveSharePointEntity(qParams);
			}
			return ClientPeoplePicker.ResolveClaimsEntity(qParams);
		}

		// Token: 0x06015A3F RID: 88639 RVA: 0x0084D138 File Offset: 0x0084B338
		private static List<PickerEntity> ResolveSharePointEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = ClientPeoplePicker.TryResolveUniqueSPEntity(qParams);
			if (list != null)
			{
				return list;
			}
			list = ClientPeoplePicker.TryResolveSPEntityAsAnyEmail(qParams);
			if (list != null)
			{
				return list;
			}
			return ClientPeoplePicker.SearchSharePointEntities(qParams);
		}

		// Token: 0x06015A40 RID: 88640 RVA: 0x0084D164 File Offset: 0x0084B364
		private static List<PickerEntity> TryResolveUniqueSPEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			ULS.SendTraceTag(1635792U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Resolving user against SP: {0}\n", new object[] { qParams.QueryString });
			SPPrincipalInfo spprincipalInfo;
			if (qParams.WebApplicationID == Guid.Empty)
			{
				spprincipalInfo = SPUtility.ResolvePrincipal(qParams.Web, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.SharePointGroupUsers, false);
			}
			else
			{
				SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(qParams.WebApplicationID);
				if (qParams.AllUrlZones)
				{
					spprincipalInfo = SPUtility.ResolveWindowsPrincipal(spwebApplication, qParams.QueryString, qParams.PrincipalType, false);
				}
				else
				{
					SPUrlZone? spurlZone = null;
					if (qParams.UrlZoneSpecified)
					{
						spurlZone = new SPUrlZone?(qParams.UrlZone);
					}
					spprincipalInfo = SPUtility.ResolvePrincipal(spwebApplication, spurlZone, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, false);
				}
			}
			if (spprincipalInfo != null)
			{
				PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
				pickerEntity.IsResolved = true;
				return new List<PickerEntity> { pickerEntity };
			}
			return null;
		}

		// Token: 0x06015A41 RID: 88641 RVA: 0x0084D268 File Offset: 0x0084B468
		private static List<PickerEntity> TryResolveSPEntityAsAnyEmail(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (ClientPeoplePicker.AcceptAnyEmail(qParams))
			{
				PickerEntity pickerEntity = new PickerEntity
				{
					IsResolved = false,
					Key = qParams.QueryString
				};
				PickerEntity pickerEntity2 = PeopleEditor.EntityTryEmailAddress(pickerEntity);
				if (pickerEntity2 != null)
				{
					if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
					{
						if (!pickerEntity2.IsBlocked)
						{
							pickerEntity2.IsResolved = true;
						}
					}
					else
					{
						pickerEntity2.IsResolved = true;
					}
					return new List<PickerEntity> { pickerEntity2 };
				}
			}
			return null;
		}

		// Token: 0x06015A42 RID: 88642 RVA: 0x0084D2EC File Offset: 0x0084B4EC
		private static List<PickerEntity> ResolveClaimsEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = ClientPeoplePicker.TryResolveClaimsEntityAsAnyEmail(qParams);
			if (clientPeoplePickerClaimsResolutionResult.IsResolved)
			{
				return clientPeoplePickerClaimsResolutionResult.EntityResults;
			}
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult2 = ClientPeoplePicker.TryResolveClaimsEntityMatchSPGroup(qParams);
			if (clientPeoplePickerClaimsResolutionResult2.IsResolved)
			{
				return clientPeoplePickerClaimsResolutionResult2.EntityResults;
			}
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult3 = ClientPeoplePicker.ResolveClaimsEntityCore(qParams);
			if (clientPeoplePickerClaimsResolutionResult3.IsResolved)
			{
				return clientPeoplePickerClaimsResolutionResult3.EntityResults;
			}
			List<PickerEntity> list = ClientPeoplePicker.MergeEntityResults(clientPeoplePickerClaimsResolutionResult2.EntityResults, clientPeoplePickerClaimsResolutionResult3.EntityResults);
			int num = list.Count - qParams.MaximumEntitySuggestions;
			if (num > 0)
			{
				list.RemoveRange(qParams.MaximumEntitySuggestions, num);
			}
			return list;
		}

		// Token: 0x06015A43 RID: 88643 RVA: 0x0084D370 File Offset: 0x0084B570
		private static ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult TryResolveUniqueClaimsEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = new ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult();
			ULS.SendTraceTag(1635793U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Resolving user in Claims Mode: {0}\n", new object[] { qParams.QueryString });
			try
			{
				SPUrlZone? spurlZone = null;
				if (qParams.UrlZoneSpecified)
				{
					spurlZone = new SPUrlZone?(qParams.UrlZone);
				}
				string enabledClaimProviders = qParams.EnabledClaimProviders;
				Uri context = PeopleEditor.GetContext(HttpContext.Current, qParams.WebApplicationID, spurlZone);
				SPClaimProviderOperationOptions spclaimProviderOperationOptions = PeopleEditor.DetermineClaimProviderOperationOption(qParams.ForceClaims, enabledClaimProviders, qParams.WebApplicationID, qParams.AllUrlZones, spurlZone);
				SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(qParams.AllUrlZones, spclaimProviderOperationOptions);
				string text = PeopleEditor.ConvertPrincipalTypeToSelectionSet(qParams.PrincipalType);
				string[] array = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, text);
				string[] array2 = PeopleEditor.ComputeClaimProviderNames(context, false, enabledClaimProviders, spclaimProviderOperationOptions, qParams.QuerySettings);
				PickerEntity[] array3 = null;
				if (SPClaimProviderManager.IsEncodedClaim(qParams.QueryString))
				{
					if (PeopleEditor.CanResolveEncodedClaim(qParams.QueryString))
					{
						SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(qParams.QueryString);
						array3 = SPClaimProviderOperations.Resolve(context, operationOptions, array2, array, spclaim);
					}
				}
				else
				{
					array3 = SPClaimProviderOperations.Resolve(context, operationOptions, array2, array, qParams.QueryString);
				}
				if (array3 != null && array3.Length != 0)
				{
					bool flag = true;
					foreach (PickerEntity pickerEntity in array3)
					{
						if (pickerEntity.IsResolved)
						{
							list.Add(pickerEntity);
						}
						else
						{
							flag = false;
							if (pickerEntity.MultipleMatches != null)
							{
								list.AddRange((PickerEntity[])pickerEntity.MultipleMatches.ToArray(typeof(PickerEntity)));
							}
						}
						int num = list.Count - qParams.MaximumEntitySuggestions;
						if (num >= 0)
						{
							list.RemoveRange(qParams.MaximumEntitySuggestions, num);
							break;
						}
					}
					clientPeoplePickerClaimsResolutionResult.EntityResults = list;
					clientPeoplePickerClaimsResolutionResult.IsResolved = flag && list.Count == 1;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1635794U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPeoplePicker: Exception resolving user in Claims mode.  Error message: {0} at {1}\n", new object[] { ex.Message, ex.StackTrace });
			}
			bool flag2 = qParams.SharePointGroupUsers != null;
			bool flag3 = list != null && list.Count > 0;
			if (flag2 && flag3)
			{
				SPUserCollection sharePointGroupUsers = qParams.SharePointGroupUsers;
				PickerEntity[] array5 = list.ToArray();
				PickerEntity[] array6 = PeopleEditor.ArrPickerEntityFilterBySPUserCollection(array5, sharePointGroupUsers);
				clientPeoplePickerClaimsResolutionResult.IsResolved &= array6 != null && array6.Length == 1;
				clientPeoplePickerClaimsResolutionResult.EntityResults = ((array6 == null) ? new List<PickerEntity>() : new List<PickerEntity>(array6));
			}
			return clientPeoplePickerClaimsResolutionResult;
		}

		// Token: 0x06015A44 RID: 88644 RVA: 0x0084D618 File Offset: 0x0084B818
		private static ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult TryResolveClaimsEntityAsAnyEmail(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (ClientPeoplePicker.AcceptAnyEmail(qParams))
			{
				Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams);
				clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
				List<PickerEntity> list = ClientPeoplePicker.ResolveSharePointEntity(clientPeoplePickerQueryParameters);
				if (list != null && list.Count == 1 && PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(list[0]))
				{
					return new ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult(true, list);
				}
			}
			return new ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult();
		}

		// Token: 0x06015A45 RID: 88645 RVA: 0x0084D670 File Offset: 0x0084B870
		private static ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult TryResolveClaimsEntityMatchSPGroup(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = new ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult();
			if (PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.SharePointGroup))
			{
				List<PickerEntity> list = ClientPeoplePicker.ResolveSharePointEntity(new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams)
				{
					PrincipalType = SPPrincipalType.SharePointGroup
				});
				clientPeoplePickerClaimsResolutionResult.EntityResults = list;
				if (ClientPeoplePicker.ClaimsResultMatchesExactSPGroup(qParams.QueryString, clientPeoplePickerClaimsResolutionResult.EntityResults))
				{
					clientPeoplePickerClaimsResolutionResult.IsResolved = true;
				}
			}
			return clientPeoplePickerClaimsResolutionResult;
		}

		// Token: 0x06015A46 RID: 88646 RVA: 0x0084D6C8 File Offset: 0x0084B8C8
		private static ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult ResolveClaimsEntityCore(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams);
			clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = ClientPeoplePicker.TryResolveUniqueClaimsEntity(clientPeoplePickerQueryParameters);
			if (clientPeoplePickerClaimsResolutionResult.IsResolved)
			{
				return clientPeoplePickerClaimsResolutionResult;
			}
			List<PickerEntity> list = null;
			if (PeopleEditor.PrincipalSourceSet(qParams.PrincipalSource, SPPrincipalSource.UserInfoList))
			{
				list = ClientPeoplePicker.SearchUserInfoListEntities(qParams);
			}
			clientPeoplePickerClaimsResolutionResult.EntityResults = ClientPeoplePicker.MergeEntityResults(clientPeoplePickerClaimsResolutionResult.EntityResults, list);
			return clientPeoplePickerClaimsResolutionResult;
		}

		// Token: 0x06015A47 RID: 88647 RVA: 0x0084D728 File Offset: 0x0084B928
		private static List<PickerEntity> SearchUserInfoListEntities(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			ULS.SendTraceTag(1635795U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Searching User Info List for entities in Claims Mode: {0}\n", new object[] { qParams.QueryString });
			List<PickerEntity> list = null;
			IList<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
			try
			{
				bool flag = false;
				list2 = SPUtility.SearchPrincipals(qParams.Web, qParams.QueryString, SPPrincipalType.User, SPPrincipalSource.UserInfoList, qParams.SharePointGroupUsers, qParams.MaximumEntitySuggestions, out flag);
			}
			catch
			{
			}
			foreach (SPPrincipalInfo spprincipalInfo in list2)
			{
				if (list == null)
				{
					list = new List<PickerEntity>();
				}
				if (spprincipalInfo.PrincipalId != -1)
				{
					PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
					list.Add(pickerEntity);
				}
			}
			return list;
		}

		// Token: 0x06015A48 RID: 88648 RVA: 0x0084D7F8 File Offset: 0x0084B9F8
		private static List<PickerEntity> MergeEntityResults(List<PickerEntity> listA, List<PickerEntity> listB)
		{
			if (listA == null && listB == null)
			{
				return new List<PickerEntity>();
			}
			if (listA == null)
			{
				return listB;
			}
			if (listB == null)
			{
				return listA;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (PickerEntity pickerEntity in listA)
			{
				hashSet.Add(pickerEntity.Key);
			}
			foreach (PickerEntity pickerEntity2 in listB)
			{
				if (!hashSet.Contains(pickerEntity2.Key))
				{
					listA.Add(pickerEntity2);
				}
			}
			return listA;
		}

		// Token: 0x06015A49 RID: 88649 RVA: 0x0084D8B8 File Offset: 0x0084BAB8
		private static bool ClaimsResultMatchesExactSPGroup(string originalKey, List<PickerEntity> results)
		{
			if (results == null || results.Count == 0)
			{
				return false;
			}
			bool flag = results.Count == 1;
			bool isResolved = results[0].IsResolved;
			bool flag2 = string.Compare(originalKey, results[0].Key, StringComparison.OrdinalIgnoreCase) == 0;
			return flag && isResolved && flag2;
		}

		// Token: 0x06015A4A RID: 88650 RVA: 0x0084D94C File Offset: 0x0084BB4C
		private static List<PickerEntity> SearchEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker))
			{
				List<PickerEntity> list = new List<PickerEntity>();
				if (SPUtility.ShouldUseFindPeopleInPeoplePicker())
				{
					ULS.SendTraceTag(18429383U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SearchEntity: Searching people using FindPeople.");
					list = ClientPeoplePicker.SearchEntityUsingFindPeople(qParams);
				}
				else
				{
					ULS.SendTraceTag(18429384U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SearchEntity: Searching people in SharePoint.");
					list = ClientPeoplePicker.SearchEntityInSharePoint(qParams);
				}
				return list;
			}
			List<PickerEntity> list2 = ((qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !ClientPeoplePicker.IsClaimsMode(qParams)) ? ClientPeoplePicker.SearchSharePointEntities(qParams) : ClientPeoplePicker.SearchClaimsEntity(qParams));
			if (list2.Count == 0 && qParams.AllowEmailAddresses)
			{
				List<PickerEntity> list3 = ClientPeoplePicker.TryResolveSPEntityAsAnyEmail(qParams);
				if (list3 != null)
				{
					list2 = list3;
				}
			}
			IEnumerable<PickerEntity> enumerable = null;
			bool isUserAuthenticated = SPUtilityInternal.IsUserAuthenticated;
			if (list2 != null && !isUserAuthenticated)
			{
				enumerable = list2.Select<PickerEntity, PickerEntity>(delegate(PickerEntity entity)
				{
					foreach (string text in ClientPeoplePicker.PickerEntityPIIFields)
					{
						if (!string.IsNullOrEmpty(entity.GetEntityData(text)))
						{
							entity.SetEntityData(text, string.Empty);
						}
					}
					return entity;
				});
			}
			if (enumerable != null)
			{
				list2 = enumerable.ToList<PickerEntity>();
			}
			return list2;
		}

		// Token: 0x06015A4B RID: 88651 RVA: 0x0084DA38 File Offset: 0x0084BC38
		private static bool IsFullEmailAddressQuery(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			bool flag = true;
			try
			{
				new MailAddress(qParams.QueryString);
			}
			catch (FormatException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06015A4C RID: 88652 RVA: 0x0084DA6C File Offset: 0x0084BC6C
		internal static List<PickerEntity> ResolveEntityUsingFindPeople(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = null;
			if (ClientPeoplePicker.IsFullEmailAddressQuery(qParams) || SPClaimProviderManager.IsEncodedClaim(qParams.QueryString))
			{
				ULS.SendTraceTag(19400065U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolve query is full email address or an encoded claim. Trying to resolve People out of ABP. Query string = {0}", new object[] { qParams.QueryString });
				list = ClientPeoplePicker.ResolveClaimsEntityForFindPeople(qParams);
				if (list == null || list.Count == 0)
				{
					ULS.SendTraceTag(19256152U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve unique SP Entity, trying to resolve PickerEntity as any email.");
					list = ClientPeoplePicker.TryResolveSPEntityAsAnyEmail(qParams);
				}
				else
				{
					PickerEntity pickerEntity = list[0];
					string text = pickerEntity.EntityData[PeopleEditorEntityDataKeys.PrincipalType] as string;
					if (text == "GUEST_USER" && !qParams.AllowEmailAddresses)
					{
						ULS.SendTraceTag(19400066U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve as Guest entity, removing this entity from suggestions list.");
						list = null;
					}
					else
					{
						ULS.SendTraceTag(19523093U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolved Unique internal SP user. Email Address: '{0}'. Key: '{1}'. Title: '{2}'.", new object[]
						{
							pickerEntity.Description,
							pickerEntity.Key,
							pickerEntity.EntityData[PeopleEditor.PeopleInfo.JobTitle]
						});
					}
				}
				if (list != null)
				{
					return list;
				}
			}
			else
			{
				List<PickerEntity> list2 = ClientPeoplePicker.SearchEntityUsingFindPeopleCore(qParams);
				if (list2 != null && list2.Count != 0)
				{
					list = new List<PickerEntity>();
					foreach (PickerEntity pickerEntity2 in list2)
					{
						if (ClientPeoplePicker.PersonTypePerson != pickerEntity2.EntityType)
						{
							ULS.SendTraceTag(19693891U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: This NOT user entity type, resolving this in SPODS.");
							qParams.QueryString = pickerEntity2.Key;
							List<PickerEntity> list3 = ClientPeoplePicker.ResolveClaimsEntity(qParams);
							if (list3 == null || list3.Count == 0)
							{
								ULS.SendTraceTag(19693892U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve unique SP Group Entity.");
							}
							else
							{
								ULS.SendTraceTag(19693893U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolved unique SP Group Entity.");
								list.Add(list3[0]);
							}
						}
						else
						{
							ULS.SendTraceTag(19693894U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: This is user entity.");
							list.Add(pickerEntity2);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06015A4D RID: 88653 RVA: 0x0084DC98 File Offset: 0x0084BE98
		internal static List<PickerEntity> SearchEntityUsingFindPeople(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = ClientPeoplePicker.SearchEntityUsingFindPeopleCore(qParams);
			if ((list == null || list.Count == 0) && ClientPeoplePicker.IsFullEmailAddressQuery(qParams))
			{
				ULS.SendTraceTag(19523094U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Try search unique internal SP user from SPClaimProvider.");
				list = ClientPeoplePicker.ResolveClaimsEntityForFindPeople(qParams);
				if (list == null || list.Count == 0)
				{
					ULS.SendTraceTag(19523095U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can NOT search unique internal SP user from SPClaimProvider.");
				}
				else
				{
					PickerEntity pickerEntity = list[0];
					string text = pickerEntity.EntityData[PeopleEditorEntityDataKeys.PrincipalType] as string;
					if (text == "GUEST_USER" && !qParams.AllowEmailAddresses)
					{
						ULS.SendTraceTag(19523096U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't search as Guest entity, removing this entity from suggestions list.");
						list = null;
					}
					else
					{
						ULS.SendTraceTag(19523097U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Searched Unique internal SP user. Email Address: '{0}'. Key: '{1}'. Title: '{2}'.", new object[]
						{
							pickerEntity.Description,
							pickerEntity.Key,
							pickerEntity.EntityData[PeopleEditor.PeopleInfo.JobTitle]
						});
					}
				}
			}
			return list;
		}

		// Token: 0x06015A4E RID: 88654 RVA: 0x0084DD9C File Offset: 0x0084BF9C
		private static List<PickerEntity> ResolveClaimsEntityForFindPeople(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams);
			clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
			ClientPeoplePicker.ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = ClientPeoplePicker.TryResolveUniqueClaimsEntity(clientPeoplePickerQueryParameters);
			if (clientPeoplePickerClaimsResolutionResult.IsResolved)
			{
				return clientPeoplePickerClaimsResolutionResult.EntityResults;
			}
			return null;
		}

		// Token: 0x06015A4F RID: 88655 RVA: 0x0084DDD8 File Offset: 0x0084BFD8
		private static string TransferSPClaimEntityTypesFromFindPeopleEntity(string personType)
		{
			string text = null;
			if (ClientPeoplePicker.PersonTypePerson == personType)
			{
				text = SPClaimEntityTypes.User;
			}
			else if (ClientPeoplePicker.PersonTypeModernGroup == personType)
			{
				text = SPClaimEntityTypes.DistributionList;
			}
			else if (ClientPeoplePicker.PersonTypeDistributionList == personType)
			{
				text = SPClaimEntityTypes.SecurityGroup;
			}
			return text;
		}

		// Token: 0x06015A50 RID: 88656 RVA: 0x0084DE28 File Offset: 0x0084C028
		private static List<PickerEntity> SearchEntityUsingFindPeopleCore(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			return new List<PickerEntity>();
		}

		// Token: 0x06015A51 RID: 88657 RVA: 0x0084DE3C File Offset: 0x0084C03C
		private static void LogAndThrowInvalidOperationException(string formatString, params object[] args)
		{
			string text = string.Empty;
			try
			{
				text = string.Format(CultureInfo.InvariantCulture, formatString, args);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18429393U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Format failed with exception. Format string: '{0}' Exception: '{1}'.", new object[]
				{
					formatString ?? "Null",
					ex
				});
				text = formatString ?? string.Empty;
			}
			ULS.SendTraceTag(18429394U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x06015A52 RID: 88658 RVA: 0x0084DEC4 File Offset: 0x0084C0C4
		private static bool ValidatePeoplePickerQueryParameters(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParams)
		{
			if (!SPKillSwitch.IsActivated(ClientPeoplePicker.ValidateQueryParamsKSId, "4/13/2018", "Validate people picker query params"))
			{
				if (queryParams == null)
				{
					ULS.SendTraceTag(36844554U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ValidatePeoplePickerQueryParameters. queryParams is null.");
					return false;
				}
				if (string.IsNullOrWhiteSpace(queryParams.QueryString))
				{
					ULS.SendTraceTag(36844555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ValidatePeoplePickerQueryParameters. queryParams.QueryString is null or empty.");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06015A53 RID: 88659 RVA: 0x0084DF28 File Offset: 0x0084C128
		private static PickerEntity CreatePickerEntityNotFound(string queryString)
		{
			return new PickerEntity
			{
				IsResolved = false,
				Key = queryString,
				Description = SPResource.GetString("ClientPeoplePickerEntityNotFound", new object[0])
			};
		}

		// Token: 0x06015A54 RID: 88660 RVA: 0x0084DF60 File Offset: 0x0084C160
		private static List<PickerEntity> SearchEntityInSharePoint(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = ((qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !ClientPeoplePicker.IsClaimsMode(qParams)) ? ClientPeoplePicker.SearchSharePointEntities(qParams) : ClientPeoplePicker.SearchClaimsEntity(qParams));
			if (list.Count == 0 && qParams.AllowEmailAddresses)
			{
				List<PickerEntity> list2 = ClientPeoplePicker.TryResolveSPEntityAsAnyEmail(qParams);
				if (list2 != null)
				{
					return list2;
				}
			}
			return list;
		}

		// Token: 0x06015A55 RID: 88661 RVA: 0x0084DFB4 File Offset: 0x0084C1B4
		private static List<PickerEntity> SearchSharePointEntities(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			ULS.SendTraceTag(1635796U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker. Searching for user within SP: {0}\n", new object[] { qParams.QueryString });
			bool flag = false;
			IList<SPPrincipalInfo> list;
			if (qParams.WebApplicationID == Guid.Empty)
			{
				list = SPUtility.SearchPrincipals(qParams.Web, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.SharePointGroupUsers, qParams.MaximumEntitySuggestions, out flag);
			}
			else
			{
				SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(qParams.WebApplicationID);
				if (qParams.AllUrlZones)
				{
					list = SPUtility.SearchWindowsPrincipals(spwebApplication, qParams.QueryString, qParams.PrincipalType, qParams.MaximumEntitySuggestions, out flag);
				}
				else
				{
					SPUrlZone? spurlZone = null;
					if (qParams.UrlZoneSpecified)
					{
						spurlZone = new SPUrlZone?(qParams.UrlZone);
					}
					list = SPUtility.SearchPrincipals(spwebApplication, spurlZone, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.MaximumEntitySuggestions, out flag);
				}
			}
			List<PickerEntity> list2 = new List<PickerEntity>();
			foreach (SPPrincipalInfo spprincipalInfo in list)
			{
				PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
				pickerEntity.IsResolved = false;
				list2.Add(pickerEntity);
			}
			return list2;
		}

		// Token: 0x06015A56 RID: 88662 RVA: 0x0084E118 File Offset: 0x0084C318
		private static List<PickerEntity> SearchClaimsEntity(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = null;
			if (PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.SharePointGroup))
			{
				list = ClientPeoplePicker.SearchSharePointEntities(new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters(qParams)
				{
					PrincipalType = SPPrincipalType.SharePointGroup
				});
			}
			List<PickerEntity> list2 = ClientPeoplePicker.SearchClaimsEntityCore(qParams);
			if (list != null)
			{
				list2.AddRange(list);
				list2.Sort((PickerEntity a, PickerEntity b) => string.Compare(a.DisplayText, b.DisplayText, StringComparison.CurrentCulture));
			}
			return list2;
		}

		// Token: 0x06015A57 RID: 88663 RVA: 0x0084E194 File Offset: 0x0084C394
		private static List<PickerEntity> SearchClaimsEntityCore(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			ULS.SendTraceTag(1635797U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Searching for user in Claims Mode: {0}\n", new object[] { qParams.QueryString });
			try
			{
				SPUrlZone? spurlZone = null;
				if (qParams.UrlZoneSpecified)
				{
					spurlZone = new SPUrlZone?(qParams.UrlZone);
				}
				string enabledClaimProviders = qParams.EnabledClaimProviders;
				Uri context = PeopleEditor.GetContext(HttpContext.Current, qParams.WebApplicationID, spurlZone);
				SPClaimProviderOperationOptions spclaimProviderOperationOptions = PeopleEditor.DetermineClaimProviderOperationOption(qParams.ForceClaims, enabledClaimProviders, qParams.WebApplicationID, qParams.AllUrlZones, spurlZone);
				SPClaimProviderOperationOptions spclaimProviderOperationOptions2 = PeopleEditor.GetOperationOptions(qParams.AllUrlZones, spclaimProviderOperationOptions);
				spclaimProviderOperationOptions2 |= SPClaimProviderOperationOptions.DisableHierarchyAugmentation;
				string text = PeopleEditor.ConvertPrincipalTypeToSelectionSet(qParams.PrincipalType);
				string[] array = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, text);
				string[] array2 = PeopleEditor.ComputeClaimProviderNames(context, false, enabledClaimProviders, spclaimProviderOperationOptions, qParams.QuerySettings);
				SPProviderHierarchyTree[] array3 = SPClaimProviderOperations.Search(context, spclaimProviderOperationOptions2, array2, array, qParams.QueryString, qParams.MaximumEntitySuggestions);
				if (array3 != null)
				{
					foreach (SPProviderHierarchyTree spproviderHierarchyTree in array3)
					{
						ClientPeoplePicker.FlattenSearchResultTree(spproviderHierarchyTree, list);
					}
				}
				list.Sort((PickerEntity a, PickerEntity b) => string.Compare(a.DisplayText, b.DisplayText, StringComparison.CurrentCulture));
			}
			catch
			{
			}
			bool flag = qParams.SharePointGroupUsers != null;
			bool flag2 = list != null && list.Count > 0;
			if (!flag || !flag2)
			{
				return list;
			}
			SPUserCollection sharePointGroupUsers = qParams.SharePointGroupUsers;
			PickerEntity[] array5 = list.ToArray();
			PickerEntity[] array6 = PeopleEditor.ArrPickerEntityFilterBySPUserCollection(array5, sharePointGroupUsers);
			if (array6 == null)
			{
				return new List<PickerEntity>();
			}
			return new List<PickerEntity>(array6);
		}

		// Token: 0x06015A58 RID: 88664 RVA: 0x0084E334 File Offset: 0x0084C534
		private static void FlattenSearchResultTree(SPProviderHierarchyElement elm, List<PickerEntity> result)
		{
			if (elm != null)
			{
				if (elm.EntityData != null && elm.EntityData.Count != 0)
				{
					if (!SPKillSwitch.IsActivated(ClientPeoplePicker.TestTreeForNullClaimKillSwitchId, "03/30/2017", "Test tree for children"))
					{
						SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389903U), ULSCat.msoulscat_WSS_WebControls, "result", result);
					}
					result.AddRange(elm.EntityData);
				}
				if (SPKillSwitch.IsActivated(ClientPeoplePicker.TestTreeForNullClaimKillSwitchId, "03/30/2017", "Test tree for children"))
				{
					foreach (SPProviderHierarchyNode spproviderHierarchyNode in elm.Children)
					{
						ClientPeoplePicker.FlattenSearchResultTree(spproviderHierarchyNode, result);
					}
					return;
				}
				if (elm.Children != null)
				{
					foreach (SPProviderHierarchyNode spproviderHierarchyNode2 in elm.Children)
					{
						ClientPeoplePicker.FlattenSearchResultTree(spproviderHierarchyNode2, result);
					}
				}
			}
		}

		// Token: 0x06015A59 RID: 88665 RVA: 0x0084E400 File Offset: 0x0084C600
		internal static bool TryFlattenSearchResultTree(SPProviderHierarchyElement elm, List<PickerEntity> list)
		{
			bool flag = false;
			try
			{
				ClientPeoplePicker.FlattenSearchResultTree(elm, list);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22389904U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to flatten search tree. Exception: '{0}'.", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06015A5A RID: 88666 RVA: 0x0084E454 File Offset: 0x0084C654
		internal static List<PickerEntity> ClientPeoplePickerSearchUser_Client(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParams)
		{
			if (!ClientPeoplePicker.ValidatePeoplePickerQueryParameters(queryParams))
			{
				return new List<PickerEntity>();
			}
			if (PeopleEditor.LimitSearchPrincipalSourceToSiteCollection(SPContext.Current, queryParams.WebApplicationID))
			{
				queryParams.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
			queryParams.SharePointGroup = ClientPeoplePicker.GetGroupById(queryParams.Web, queryParams.SharePointGroupID);
			queryParams.SharePointGroupUsers = ClientPeoplePicker.GetUsersFromGroup(queryParams.SharePointGroup);
			if (!ClientPeoplePicker.DoesUserHavePermissions(queryParams.Web, queryParams.SharePointGroup))
			{
				return new List<PickerEntity>();
			}
			return ClientPeoplePicker.SearchEntity(queryParams);
		}

		// Token: 0x06015A5B RID: 88667 RVA: 0x0084E4D0 File Offset: 0x0084C6D0
		internal static PickerEntity ClientPeoplePickerResolveUser_Client(Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParams)
		{
			if (!ClientPeoplePicker.ValidatePeoplePickerQueryParameters(queryParams))
			{
				return ClientPeoplePicker.CreatePickerEntityNotFound(string.Empty);
			}
			if (PeopleEditor.LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, queryParams.WebApplicationID))
			{
				queryParams.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
			queryParams.SharePointGroup = ClientPeoplePicker.GetGroupById(queryParams.Web, queryParams.SharePointGroupID);
			queryParams.SharePointGroupUsers = ClientPeoplePicker.GetUsersFromGroup(queryParams.SharePointGroup);
			if (!ClientPeoplePicker.DoesUserHavePermissions(queryParams.Web, queryParams.SharePointGroup))
			{
				return new PickerEntity
				{
					IsResolved = false,
					Key = queryParams.QueryString,
					Description = SPResource.GetString("PeoplePickerUnableToQueryUsers", new object[0])
				};
			}
			return ClientPeoplePicker.ResolveEntity(queryParams);
		}

		// Token: 0x06015A5C RID: 88668 RVA: 0x0084E57C File Offset: 0x0084C77C
		internal static string SerializePickerEntityListJSON(List<PickerEntity> entities, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (entities == null)
			{
				return "[]";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (PickerEntity pickerEntity in entities)
			{
				if (SPContext.Current == null || !SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing) || !pickerEntity.IsBlocked)
				{
					if (stringBuilder.Length > 1)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(ClientPeoplePicker.SerializePickerEntityJSON(pickerEntity, qParams));
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06015A5D RID: 88669 RVA: 0x0084E63C File Offset: 0x0084C83C
		internal static string SerializePickerEntityJSON(PickerEntity entity, Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters qParams)
		{
			if (entity == null || string.IsNullOrEmpty(entity.Key))
			{
				return "{}";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"Key\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.Key));
			stringBuilder.Append("\", \"Description\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.Description));
			stringBuilder.Append("\", \"DisplayText\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.DisplayText));
			stringBuilder.Append("\", \"EntityType\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.EntityType));
			stringBuilder.Append("\", \"ProviderDisplayName\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.ProviderDisplayName));
			stringBuilder.Append("\", \"ProviderName\" : \"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.ProviderName));
			stringBuilder.Append("\", \"IsResolved\" : ");
			stringBuilder.Append(entity.IsResolved ? "true" : "false");
			stringBuilder.Append(", \"EntityData\" : {");
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (Pair pair in entity.EntityDataElements)
			{
				object first = pair.First;
				string text = ((first == null) ? string.Empty : first.ToString());
				object second = pair.Second;
				string text2 = ((second == null) ? string.Empty : second.ToString());
				if (stringBuilder2.Length != 0)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append("\"");
				stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
				stringBuilder2.Append("\" : \"");
				stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
				stringBuilder2.Append("\"");
			}
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("}, \"MultipleMatches\" : [");
			StringBuilder stringBuilder3 = new StringBuilder();
			foreach (object obj in entity.MultipleMatches)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (stringBuilder3.Length != 0)
				{
					stringBuilder3.Append(", ");
				}
				stringBuilder3.Append(ClientPeoplePicker.SerializePickerEntityJSON(pickerEntity, qParams));
			}
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append("]}");
			return stringBuilder.ToString();
		}

		// Token: 0x0400DF55 RID: 57173
		private const int MAXIMUMENTITYSUGGESTIONS = 30;

		// Token: 0x0400DF56 RID: 57174
		private const string EwsApiEndpoint = "/EWS/Exchange.asmx";

		// Token: 0x0400DF57 RID: 57175
		private const string ConfigureExchangeOnlineDomain = "ExternalService_ExchangeOnlineDomain";

		// Token: 0x0400DF58 RID: 57176
		private const string MembershipProviderName = "membership";

		// Token: 0x0400DF59 RID: 57177
		private static readonly Guid IncludeQuerySettingsKSId = new Guid("0F4C8F40-AA51-4D9A-BDED-F4FF91A690A9");

		// Token: 0x0400DF5A RID: 57178
		private static readonly Guid ValidateQueryParamsKSId = new Guid("6FFB8C05-1B0E-498E-9363-E1D8EFCCEA04");

		// Token: 0x0400DF5B RID: 57179
		private static string[] PersonTypeAllowedList = new string[] { "Person", "ModernGroup", "DistributionList" };

		// Token: 0x0400DF5C RID: 57180
		private static string PersonTypePerson = "Person";

		// Token: 0x0400DF5D RID: 57181
		private static string PersonTypeDistributionList = "DistributionList";

		// Token: 0x0400DF5E RID: 57182
		private static string PersonTypeModernGroup = "ModernGroup";

		// Token: 0x0400DF5F RID: 57183
		private static readonly string[] PickerEntityPIIFields = new string[]
		{
			PeopleEditor.PeopleInfo.MobilePhone,
			PeopleEditor.PeopleInfo.JobTitle,
			PeopleEditor.PeopleInfo.SIPAddress,
			PeopleEditor.PeopleInfo.Department
		};

		// Token: 0x0400DF60 RID: 57184
		private static readonly Guid TestTreeForNullClaimKillSwitchId = new Guid("76ACC242-5D5B-42F2-A3D8-EBE0871F74C3");

		// Token: 0x0400DF61 RID: 57185
		private bool m_bAllowMultipleEntities = true;

		// Token: 0x0400DF62 RID: 57186
		private int? m_iMaximumEntitySuggestions;

		// Token: 0x0400DF63 RID: 57187
		private int m_sharePointGroupID;

		// Token: 0x0400DF64 RID: 57188
		private string m_strPrincipalAccountType = "User";

		// Token: 0x0400DF65 RID: 57189
		private SPPrincipalSource? m_spPrincipalSource = null;

		// Token: 0x0400DF66 RID: 57190
		private bool m_bValidationEnabled = true;

		// Token: 0x0400DF67 RID: 57191
		private string m_strDirection = "none";

		// Token: 0x0400DF68 RID: 57192
		private bool m_bAutoFillEnabled = true;

		// Token: 0x0400DF69 RID: 57193
		private int m_visibleSuggestions = 5;

		// Token: 0x0400DF6A RID: 57194
		private bool m_useLocalSuggestionCache = true;

		// Token: 0x0400DF6B RID: 57195
		private Dictionary<string, object> m_dictControlSchema;

		// Token: 0x0400DF6C RID: 57196
		private SPWeb m_web;

		// Token: 0x0400DF6D RID: 57197
		private bool m_initComplete;

		// Token: 0x0400DF6E RID: 57198
		private string m_initialUserAccounts;

		// Token: 0x0400DF6F RID: 57199
		private List<PickerEntity> m_listAllEntities = new List<PickerEntity>();

		// Token: 0x0400DF70 RID: 57200
		private Hashtable m_dictAllEntityKeys = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x0400DF71 RID: 57201
		private List<PickerEntity> m_initialSuggestions;

		// Token: 0x0400DF72 RID: 57202
		private bool? m_bIsValid;

		// Token: 0x02002274 RID: 8820
		internal class ClientPeoplePickerClaimsResolutionResult
		{
			// Token: 0x06015A63 RID: 88675 RVA: 0x0084E9EF File Offset: 0x0084CBEF
			internal ClientPeoplePickerClaimsResolutionResult()
			{
				this.IsResolved = false;
				this.EntityResults = new List<PickerEntity>();
			}

			// Token: 0x06015A64 RID: 88676 RVA: 0x0084EA09 File Offset: 0x0084CC09
			internal ClientPeoplePickerClaimsResolutionResult(bool bResolved, List<PickerEntity> results)
			{
				this.IsResolved = bResolved;
				this.EntityResults = results;
			}

			// Token: 0x170066DA RID: 26330
			// (get) Token: 0x06015A65 RID: 88677 RVA: 0x0084EA1F File Offset: 0x0084CC1F
			// (set) Token: 0x06015A66 RID: 88678 RVA: 0x0084EA27 File Offset: 0x0084CC27
			internal bool IsResolved { get; set; }

			// Token: 0x170066DB RID: 26331
			// (get) Token: 0x06015A67 RID: 88679 RVA: 0x0084EA30 File Offset: 0x0084CC30
			// (set) Token: 0x06015A68 RID: 88680 RVA: 0x0084EA38 File Offset: 0x0084CC38
			internal List<PickerEntity> EntityResults { get; set; }
		}

		// Token: 0x02002275 RID: 8821
		internal class ClientPeoplePickerEntityKeyParseResult
		{
			// Token: 0x06015A69 RID: 88681 RVA: 0x0084EA41 File Offset: 0x0084CC41
			internal ClientPeoplePickerEntityKeyParseResult()
			{
				this.AllEntities = new List<PickerEntity>();
				this.AllEntityKeys = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
			}

			// Token: 0x170066DC RID: 26332
			// (get) Token: 0x06015A6A RID: 88682 RVA: 0x0084EA64 File Offset: 0x0084CC64
			// (set) Token: 0x06015A6B RID: 88683 RVA: 0x0084EA6C File Offset: 0x0084CC6C
			internal List<PickerEntity> AllEntities { get; set; }

			// Token: 0x170066DD RID: 26333
			// (get) Token: 0x06015A6C RID: 88684 RVA: 0x0084EA75 File Offset: 0x0084CC75
			// (set) Token: 0x06015A6D RID: 88685 RVA: 0x0084EA7D File Offset: 0x0084CC7D
			internal Hashtable AllEntityKeys { get; set; }
		}

		// Token: 0x02002276 RID: 8822
		internal class ClientPeoplePickerEntityValidationResult
		{
			// Token: 0x06015A6E RID: 88686 RVA: 0x0084EA86 File Offset: 0x0084CC86
			internal ClientPeoplePickerEntityValidationResult()
			{
				this.Valid = true;
				this.ErrorMessage = string.Empty;
				this.AllEntityInfo = new ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult();
			}

			// Token: 0x170066DE RID: 26334
			// (get) Token: 0x06015A6F RID: 88687 RVA: 0x0084EAAB File Offset: 0x0084CCAB
			// (set) Token: 0x06015A70 RID: 88688 RVA: 0x0084EAB3 File Offset: 0x0084CCB3
			internal bool Valid { get; set; }

			// Token: 0x170066DF RID: 26335
			// (get) Token: 0x06015A71 RID: 88689 RVA: 0x0084EABC File Offset: 0x0084CCBC
			// (set) Token: 0x06015A72 RID: 88690 RVA: 0x0084EAC4 File Offset: 0x0084CCC4
			internal string ErrorMessage { get; set; }

			// Token: 0x170066E0 RID: 26336
			// (get) Token: 0x06015A73 RID: 88691 RVA: 0x0084EACD File Offset: 0x0084CCCD
			// (set) Token: 0x06015A74 RID: 88692 RVA: 0x0084EAD5 File Offset: 0x0084CCD5
			internal ClientPeoplePicker.ClientPeoplePickerEntityKeyParseResult AllEntityInfo { get; set; }
		}
	}
}
