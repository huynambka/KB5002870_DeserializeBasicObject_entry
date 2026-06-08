using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F86 RID: 3974
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PeoplePickerDialog : PickerDialog
	{
		// Token: 0x0600A1F7 RID: 41463 RVA: 0x004187D4 File Offset: 0x004169D4
		public PeoplePickerDialog()
		{
			bool[] array = new bool[4];
			this.AccountSelection = array;
			this.m_strAccountTypes = "User";
			this.m_strSPGroup = string.Empty;
			this.m_webApplicationId = Guid.Empty;
			base..ctor(new PeopleQueryControl(), new HierarchyResultControl(), new PeopleEditor(), true);
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				string text = HttpContext.Current.Request["ForceClaims"];
				if (text != null)
				{
					((PeopleEditor)base.EditorControl).ForceClaims = bool.Parse(text);
				}
				string text2 = HttpContext.Current.Request["DisableClaims"];
				if (text2 != null)
				{
					((PeopleEditor)base.EditorControl).IsClaimsDisabled = bool.Parse(text2);
				}
				string text3 = HttpContext.Current.Request["EnabledClaimProviders"];
				if (text3 != null)
				{
					((PeopleEditor)base.EditorControl).EnabledClaimProviders = text3;
				}
				string text4 = HttpContext.Current.Request["CustomProperty"];
				if (text4 != null)
				{
					base.CustomProperty = text4;
					this.UpdateCustomProperty();
				}
			}
			((HierarchyResultControl)base.ResultControl).PickerInitialData = this.GetInitialData();
			((HierarchyResultControl)base.ResultControl).PickerInitialData.DetailedViewEnabled = false;
		}

		// Token: 0x17003175 RID: 12661
		// (get) Token: 0x0600A1F8 RID: 41464 RVA: 0x00418917 File Offset: 0x00416B17
		// (set) Token: 0x0600A1F9 RID: 41465 RVA: 0x0041891F File Offset: 0x00416B1F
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
			}
		}

		// Token: 0x17003176 RID: 12662
		// (get) Token: 0x0600A1FA RID: 41466 RVA: 0x00418934 File Offset: 0x00416B34
		// (set) Token: 0x0600A1FB RID: 41467 RVA: 0x0041893C File Offset: 0x00416B3C
		public string SharePointGroup
		{
			get
			{
				return this.m_strSPGroup;
			}
			set
			{
				this.ResolveSPObjects(value);
				this.m_strSPGroup = ((this.m_SPGroup != null) ? this.m_SPGroup.Name : string.Empty);
			}
		}

		// Token: 0x17003177 RID: 12663
		// (get) Token: 0x0600A1FC RID: 41468 RVA: 0x00418965 File Offset: 0x00416B65
		// (set) Token: 0x0600A1FD RID: 41469 RVA: 0x0041896D File Offset: 0x00416B6D
		public SPPrincipalSource PrincipalSource
		{
			get
			{
				return this.m_principalSource;
			}
			set
			{
				this.m_principalSource = value;
			}
		}

		// Token: 0x17003178 RID: 12664
		// (get) Token: 0x0600A1FE RID: 41470 RVA: 0x00418976 File Offset: 0x00416B76
		// (set) Token: 0x0600A1FF RID: 41471 RVA: 0x0041897E File Offset: 0x00416B7E
		public Guid WebApplicationId
		{
			get
			{
				return this.m_webApplicationId;
			}
			set
			{
				this.m_webApplicationId = value;
			}
		}

		// Token: 0x17003179 RID: 12665
		// (get) Token: 0x0600A200 RID: 41472 RVA: 0x00418987 File Offset: 0x00416B87
		// (set) Token: 0x0600A201 RID: 41473 RVA: 0x0041898F File Offset: 0x00416B8F
		public SPUrlZone? UrlZone
		{
			get
			{
				return this.m_urlZone;
			}
			set
			{
				this.m_urlZone = value;
			}
		}

		// Token: 0x1700317A RID: 12666
		// (get) Token: 0x0600A202 RID: 41474 RVA: 0x00418998 File Offset: 0x00416B98
		// (set) Token: 0x0600A203 RID: 41475 RVA: 0x004189A0 File Offset: 0x00416BA0
		public bool AllUrlZones
		{
			get
			{
				return this.m_allUrlZones;
			}
			set
			{
				this.m_allUrlZones = value;
			}
		}

		// Token: 0x0600A204 RID: 41476 RVA: 0x004189AC File Offset: 0x00416BAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPWeb web = SPContext.Current.Web;
			if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				this.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
			base.DialogTitle = this.ComposeDefaultTitle();
			base.Description = this.ComposeDefaultDescription();
		}

		// Token: 0x0600A205 RID: 41477 RVA: 0x00418A3C File Offset: 0x00416C3C
		private void UpdateCustomProperty()
		{
			string[] array = base.CustomProperty.Split(new char[] { PeopleEditor.CustomPropertySeparator });
			this.SelectionSet = array[0];
			this.SharePointGroup = array[1];
			string text = array[2];
			int num = int.Parse(text, CultureInfo.InvariantCulture);
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection)
			{
				this.PrincipalSource = SPPrincipalSource.UserInfoList;
			}
			else
			{
				this.PrincipalSource = (SPPrincipalSource)num;
			}
			if (string.IsNullOrEmpty(array[3]))
			{
				this.WebApplicationId = Guid.Empty;
			}
			else
			{
				this.WebApplicationId = new Guid(array[3]);
			}
			if (string.IsNullOrEmpty(array[4]))
			{
				this.UrlZone = null;
			}
			else
			{
				this.UrlZone = new SPUrlZone?((SPUrlZone)Enum.Parse(typeof(SPUrlZone), array[4], true));
			}
			this.AllUrlZones = bool.Parse(array[5]);
			((PeopleEditor)base.EditorControl).SelectionSet = this.SelectionSet;
			((PeopleEditor)base.EditorControl).SharePointGroup = this.SharePointGroup;
			((PeopleEditor)base.EditorControl).PrincipalSource = this.PrincipalSource;
			((PeopleEditor)base.EditorControl).WebApplicationId = this.WebApplicationId;
			((PeopleEditor)base.EditorControl).UrlZone = this.UrlZone;
			((PeopleEditor)base.EditorControl).AllUrlZones = this.AllUrlZones;
		}

		// Token: 0x0600A206 RID: 41478 RVA: 0x00418BB4 File Offset: 0x00416DB4
		internal SPProviderInitialData GetInitialData()
		{
			SPProviderInitialData spproviderInitialData = new SPProviderInitialData();
			spproviderInitialData.Description = SPResource.GetString("PikcerEmptyResultText", new object[0]);
			spproviderInitialData.DefaultImageUrl = "Images/PICKERDEFAULT.GIF";
			spproviderInitialData.DefaultSipUrl = "images/SHAREPOINTFOUNDATION16.PNG";
			spproviderInitialData.PickerEnabled = true;
			spproviderInitialData.ResultTypeIsJson = true;
			base.ResultTypeIsJson = true;
			bool flag = ((PeopleEditor)base.EditorControl).IsClaimsMode();
			if (flag)
			{
				try
				{
					Uri context = PeopleEditor.GetContext(this.Context, this.WebApplicationId, this.UrlZone);
					spproviderInitialData.ContextUrl = ((null == context) ? string.Empty : context.ToString());
					string[] array = this.ClaimProviderNames(true);
					SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(((PeopleEditor)base.EditorControl).AllUrlZones, ((PeopleEditor)base.EditorControl).ClaimProviderOperationOption);
					SPProviderSchema[] array2 = SPClaimProviderOperations.ProviderSchemas(context, operationOptions, array);
					SPProviderSchema spproviderSchema = SPClaimProviderOperations.HierarchyProviderSchema();
					if (spproviderSchema != null)
					{
						if (array2 != null)
						{
							array2 = array2.Union<SPProviderSchema>(new SPProviderSchema[] { spproviderSchema }).ToArray<SPProviderSchema>();
						}
						else
						{
							array2 = new SPProviderSchema[] { spproviderSchema };
						}
					}
					if (this.AccountSelection[3])
					{
						array2 = array2.Union<SPProviderSchema>(new SPProviderSchema[]
						{
							new SPProviderSchema
							{
								ProviderName = "SPGroup",
								DisplayName = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0])
							}
						}).ToArray<SPProviderSchema>();
					}
					spproviderInitialData.InitialSchema = array2.ToArray<SPProviderSchema>();
					if (spproviderInitialData != null && (spproviderInitialData.InitialSchema.Length > 1 || (spproviderInitialData.InitialSchema.Length > 0 && this.SupportsHierarchy(spproviderInitialData.InitialSchema))))
					{
						spproviderInitialData.HierarchialDisplayEnabled = true;
						base.HierarchyDisplayEnabled = true;
					}
					spproviderInitialData.DetailedViewEnabled = true;
					base.DetailedViewEnabled = true;
					spproviderInitialData.ResultDisplay = SPDefaultResultDisplayType.TableView;
					string[] array3 = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, this.SelectionSet);
					SPProviderHierarchyTree[] array4 = SPClaimProviderOperations.GetHierarchy(context, operationOptions, array, array3, 2, true);
					if (this.AccountSelection[3])
					{
						SPProviderHierarchyTree spproviderHierarchyTree = new SPProviderHierarchyTree("SPGroup");
						spproviderHierarchyTree.Name = SPResource.GetString("PeoplePickerTitleSPGroup", new object[0]);
						if (array4 != null)
						{
							array4 = array4.Union<SPProviderHierarchyTree>(new SPProviderHierarchyTree[] { spproviderHierarchyTree }).ToArray<SPProviderHierarchyTree>();
						}
					}
					spproviderInitialData.InitialHierarchy = HierarchyResultControl.PopulateTreeWithName(array4);
					Dictionary<string, string> providerInitialColumns = PeoplePickerDialog.GetProviderInitialColumns(spproviderInitialData.InitialSchema);
					spproviderInitialData.TableViewColumns = providerInitialColumns;
					spproviderInitialData.TableIndexer = PeoplePickerDialog.GetColumnIndexer(providerInitialColumns);
					spproviderInitialData.ResultTypes = SPClaimProviderOperations.ClaimTypes(context, operationOptions, null);
					spproviderInitialData.EntityTypes = this.SelectionSet;
					if (!base.HierarchyDisplayEnabled)
					{
						PeoplePickerDialog.DisableHierarchyLoad(array4);
					}
					return spproviderInitialData;
				}
				catch (ArgumentNullException ex)
				{
					spproviderInitialData.PickerEnabled = false;
					((PeopleEditor)base.EditorControl).IsClaimsDisabled = true;
					ULS.SendTraceTag(1633957242U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims Mode call failed", ex.Message, ex.StackTrace });
					return spproviderInitialData;
				}
				catch (Exception ex2)
				{
					spproviderInitialData.PickerEnabled = false;
					((PeopleEditor)base.EditorControl).IsClaimsDisabled = true;
					ULS.SendTraceTag(1633957424U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims Mode call failed", ex2.Message, ex2.StackTrace });
					return spproviderInitialData;
				}
			}
			spproviderInitialData.TableIndexer = new List<string>
			{
				PeopleEditor.PeopleInfo.JobTitle,
				PeopleEditor.PeopleInfo.Department,
				PeopleEditor.PeopleInfo.Email,
				PeopleEditor.PeopleInfo.MobilePhone,
				PeopleEditor.PeopleInfo.AccountName
			}.ToArray();
			spproviderInitialData.TableViewColumns = new Dictionary<string, string>
			{
				{
					PeopleEditor.PeopleInfo.JobTitle,
					SPResource.GetString("PeoplePickerColumnTitle", new object[0])
				},
				{
					PeopleEditor.PeopleInfo.Department,
					SPResource.GetString("PeoplePickerColumnDepartment", new object[0])
				},
				{
					PeopleEditor.PeopleInfo.Email,
					SPResource.GetString("PeoplePickerColumnEmail", new object[0])
				},
				{
					PeopleEditor.PeopleInfo.MobilePhone,
					SPResource.GetString("PeoplePickerColumnMobilePhone", new object[0])
				},
				{
					PeopleEditor.PeopleInfo.AccountName,
					SPResource.GetString("PeoplePickerColumnAccountName", new object[0])
				}
			};
			spproviderInitialData.ResultTypes = new string[] { PickerDialog.DefaultTreeName };
			spproviderInitialData.ResultDisplay = SPDefaultResultDisplayType.TableView;
			spproviderInitialData.DetailedViewEnabled = false;
			spproviderInitialData.HierarchialDisplayEnabled = false;
			base.DetailedViewEnabled = false;
			base.HierarchyDisplayEnabled = false;
			return spproviderInitialData;
		}

		// Token: 0x0600A207 RID: 41479 RVA: 0x00419060 File Offset: 0x00417260
		private static void DisableHierarchyLoad(SPProviderHierarchyTree[] initialHierarchy)
		{
			for (int i = 0; i < initialHierarchy.Length; i++)
			{
				initialHierarchy[i].IsLeaf = true;
			}
		}

		// Token: 0x0600A208 RID: 41480 RVA: 0x00419084 File Offset: 0x00417284
		private bool SupportsHierarchy(SPProviderSchema[] schema)
		{
			for (int i = 0; i < schema.Length; i++)
			{
				if (schema[i].SupportsHierarchy)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600A209 RID: 41481 RVA: 0x004190AC File Offset: 0x004172AC
		internal SPProviderSchema[] GetFilteredProviderSchema(SPProviderSchema[] schema)
		{
			try
			{
				List<string> list = ((PeopleEditor)base.EditorControl).EnabledClaimProviderList();
				if (schema != null && list != null && schema.Length != 0 && list.Count != 0)
				{
					List<SPProviderSchema> list2 = new List<SPProviderSchema>();
					for (int i = 0; i < schema.Length; i++)
					{
						if (list.Contains(schema[i].ProviderName))
						{
							list2.Add(schema[i]);
						}
					}
					schema = list2.ToArray();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633957425U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Filter claims mode failed", ex.Message, ex.StackTrace });
			}
			return schema;
		}

		// Token: 0x0600A20A RID: 41482 RVA: 0x00419168 File Offset: 0x00417368
		internal string[] ClaimProviderNames(bool isPickingMode)
		{
			return ((PeopleEditor)base.EditorControl).ClaimProviderNames(PeopleEditor.GetContext(this.Context, this.WebApplicationId, this.UrlZone), isPickingMode);
		}

		// Token: 0x0600A20B RID: 41483 RVA: 0x00419194 File Offset: 0x00417394
		internal SPProviderHierarchyTree[] GetFilteredHierarchy(SPProviderHierarchyTree[] hierarchy)
		{
			try
			{
				List<string> list = ((PeopleEditor)base.EditorControl).EnabledClaimProviderList();
				if (hierarchy != null && list != null && hierarchy.Length != 0 && list.Count != 0)
				{
					List<SPProviderHierarchyTree> list2 = new List<SPProviderHierarchyTree>();
					for (int i = 0; i < hierarchy.Length; i++)
					{
						if (list.Contains(hierarchy[i].ProviderName))
						{
							list2.Add(hierarchy[i]);
						}
					}
					hierarchy = list2.ToArray();
				}
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(1633957426U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Filter hierarchy failed", ex.Message, ex.StackTrace });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1633957427U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Filter hierarchy failed", ex2.Message, ex2.StackTrace });
			}
			return hierarchy;
		}

		// Token: 0x0600A20C RID: 41484 RVA: 0x004192A0 File Offset: 0x004174A0
		internal static Dictionary<string, string> GetProviderInitialColumns(SPProviderSchema[] ProviderSchema)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < ProviderSchema.Length; i++)
			{
				SPSchemaElement[] providerSchema = ProviderSchema[i].ProviderSchema;
				for (int j = 0; j < providerSchema.Length; j++)
				{
					if ((providerSchema[j].Type == SPSchemaElementType.TableViewOnly || providerSchema[j].Type == SPSchemaElementType.Both) && !dictionary.ContainsKey(providerSchema[j].Name))
					{
						dictionary.Add(providerSchema[j].Name, providerSchema[j].DisplayName);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600A20D RID: 41485 RVA: 0x00419318 File Offset: 0x00417518
		internal static string[] GetColumnIndexer(Dictionary<string, string> columns)
		{
			List<string> list = new List<string>();
			if (columns != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in columns)
				{
					list.Add(keyValuePair.Key);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A20E RID: 41486 RVA: 0x0041937C File Offset: 0x0041757C
		internal void ResolveSPObjects(string groupName)
		{
			if (!string.IsNullOrEmpty(groupName) && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				this.m_SPGroup = PeopleEditor.ResolveSharePointGroup(groupName);
				this.m_SPUsers = ((this.m_SPGroup != null) ? this.m_SPGroup.Users : null);
				return;
			}
			this.m_SPGroup = null;
			this.m_SPUsers = null;
		}

		// Token: 0x0600A20F RID: 41487 RVA: 0x004193DF File Offset: 0x004175DF
		private string GetSelectionTitle(bool upcase)
		{
			return PeoplePickerDialog.GetSelectionTitle(this.AccountSelection, upcase);
		}

		// Token: 0x0600A210 RID: 41488 RVA: 0x004193F0 File Offset: 0x004175F0
		internal static string GetSelectionTitle(bool[] AccountSelection, bool upcase)
		{
			string text;
			if (AccountSelection[0] && !AccountSelection[2] && !AccountSelection[1] && !AccountSelection[3])
			{
				text = (upcase ? "PeoplePickerTitlePerson" : "PeoplePickerTitlePersonNormal");
			}
			else if (!AccountSelection[0] && !AccountSelection[2] && !AccountSelection[1] && AccountSelection[3])
			{
				text = (upcase ? "PeoplePickerTitleSPGroup" : "PeoplePickerTitleSPGroupNormal");
			}
			else if (!AccountSelection[0] && (AccountSelection[2] || AccountSelection[1]) && !AccountSelection[3])
			{
				text = (upcase ? "PeoplePickerTitleGroup" : "PeoplePickerTitleGroupNormal");
			}
			else
			{
				text = (upcase ? "PeoplePickerTitlePeopleAndGroup" : "PeoplePickerTitlePeopleAndGroupNormal");
			}
			return SPResource.GetString(text, new object[0]);
		}

		// Token: 0x0600A211 RID: 41489 RVA: 0x0041948D File Offset: 0x0041768D
		private string ComposeDefaultTitle()
		{
			return PeoplePickerDialog.ComposeDefaultTitle(this.AccountSelection);
		}

		// Token: 0x0600A212 RID: 41490 RVA: 0x0041949C File Offset: 0x0041769C
		internal static string ComposeDefaultTitle(bool[] AccountSelection)
		{
			string selectionTitle = PeoplePickerDialog.GetSelectionTitle(AccountSelection, true);
			return SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerTitleCombination1", new object[] { selectionTitle }));
		}

		// Token: 0x0600A213 RID: 41491 RVA: 0x004194CC File Offset: 0x004176CC
		private string ComposeDefaultDescription()
		{
			string selectionTitle = this.GetSelectionTitle(false);
			SPPrincipalSource spprincipalSource = this.PrincipalSource;
			if (this.WebApplicationId == Guid.Empty)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb.IsADAccountCreationMode || contextWeb.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection)
				{
					spprincipalSource = SPPrincipalSource.UserInfoList;
				}
			}
			string text;
			if (!this.AccountSelection[0] && !this.AccountSelection[2] && !this.AccountSelection[1] && this.AccountSelection[3])
			{
				text = SPResource.GetString("PeoplePickerSharePointSource", new object[0]);
			}
			else if (!string.IsNullOrEmpty(this.SharePointGroup))
			{
				text = SPResource.GetString("PeoplePickerSPGroupSource", new object[] { this.SharePointGroup });
			}
			else if (spprincipalSource == SPPrincipalSource.UserInfoList)
			{
				text = SPResource.GetString("PeoplePickerSharePointSource", new object[0]);
			}
			else
			{
				text = SPResource.GetString("PeoplePickerADSource", new object[0]);
			}
			string text2 = (base.EditorControl.MultiSelect ? "MultiPeoplePickerDescription" : "PeoplePickerDescription");
			return SPResource.GetString(text2, new object[] { selectionTitle, text });
		}

		// Token: 0x0600A214 RID: 41492 RVA: 0x004195F0 File Offset: 0x004177F0
		internal string StrJsonHierarchyTreeFromSPGroup()
		{
			string text = null;
			if (this.m_SPGroup != null && this.m_SPUsers != null && this.m_SPUsers.Count > 0)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				bool flag;
				List<SPPrincipalInfo> principalsInLocalGroup = SPUserUtility.GetPrincipalsInLocalGroup(contextWeb, this.m_SPGroup, base.EditorControl.MaximumEntities, out flag);
				List<PickerEntity> list = new List<PickerEntity>(principalsInLocalGroup.Count);
				foreach (SPPrincipalInfo spprincipalInfo in principalsInLocalGroup)
				{
					PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(spprincipalInfo);
					list.Add(pickerEntity);
				}
				SPProviderHierarchyTree[] array = new List<SPProviderHierarchyTree> { PeopleQueryControl.GetPlaceholderTree("", list, "0") }.ToArray();
				if (flag)
				{
					base.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults", new object[0]);
				}
				text = HierarchyResultControl.SerializeObjectToJson(array, typeof(SPProviderHierarchyTree[]));
			}
			return text;
		}

		// Token: 0x0600A215 RID: 41493 RVA: 0x004196FC File Offset: 0x004178FC
		internal static SPProviderHierarchyTree CreateClaimHierarchyProviderTree(SPClaimHierarchyProvider hierarchyProvider)
		{
			return new SPProviderHierarchyTree(SPClaimHierarchyProvider.ProviderNamePrefix + hierarchyProvider.Name)
			{
				Name = hierarchyProvider.GetLocalizedDisplayName()
			};
		}

		// Token: 0x0600A216 RID: 41494 RVA: 0x0041972C File Offset: 0x0041792C
		internal static bool IsClaimHierarchyProvider(string providerID)
		{
			return providerID.StartsWith(SPClaimHierarchyProvider.ProviderNamePrefix, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04005D18 RID: 23832
		internal const string SPGroupAccountTypeName = "SPGroup";

		// Token: 0x04005D19 RID: 23833
		internal bool[] AccountSelection;

		// Token: 0x04005D1A RID: 23834
		private string m_strAccountTypes;

		// Token: 0x04005D1B RID: 23835
		private string m_strSPGroup;

		// Token: 0x04005D1C RID: 23836
		private SPPrincipalSource m_principalSource;

		// Token: 0x04005D1D RID: 23837
		private Guid m_webApplicationId;

		// Token: 0x04005D1E RID: 23838
		private SPUrlZone? m_urlZone;

		// Token: 0x04005D1F RID: 23839
		private bool m_allUrlZones;

		// Token: 0x04005D20 RID: 23840
		internal SPGroup m_SPGroup;

		// Token: 0x04005D21 RID: 23841
		internal SPUserCollection m_SPUsers;
	}
}
