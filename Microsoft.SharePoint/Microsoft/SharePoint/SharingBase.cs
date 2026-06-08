using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E22 RID: 7714
	internal abstract class SharingBase : IDisposable
	{
		// Token: 0x17005B93 RID: 23443
		// (get) Token: 0x0601300B RID: 77835 RVA: 0x00752568 File Offset: 0x00750768
		// (set) Token: 0x0601300C RID: 77836 RVA: 0x00752570 File Offset: 0x00750770
		internal AclUIMode UIMode
		{
			get
			{
				return this.m_auim;
			}
			set
			{
				this.m_auim = value;
			}
		}

		// Token: 0x17005B94 RID: 23444
		// (get) Token: 0x0601300D RID: 77837 RVA: 0x0075257C File Offset: 0x0075077C
		internal bool SupportAclPropagation
		{
			get
			{
				return SPUtility.IsCompatibilityLevel15Up && this.Web != null && this.Web.Site != null && this.Web.Site.ContentDatabase != null && this.Web.Site.ContentDatabase.SupportsAclPropagation && (this.UIMode == AclUIMode.DOCLIBFOLDER || this.UIMode == AclUIMode.FOLDER || this.UIMode == AclUIMode.DOCLIB);
			}
		}

		// Token: 0x17005B95 RID: 23445
		// (get) Token: 0x0601300E RID: 77838 RVA: 0x007525F3 File Offset: 0x007507F3
		// (set) Token: 0x0601300F RID: 77839 RVA: 0x007525FB File Offset: 0x007507FB
		internal virtual SPSecurableObject Securable
		{
			get
			{
				return this.m_securable;
			}
			set
			{
				this.m_securable = value;
			}
		}

		// Token: 0x17005B96 RID: 23446
		// (get) Token: 0x06013010 RID: 77840 RVA: 0x00752604 File Offset: 0x00750804
		internal object[] ApplicationPolicies
		{
			get
			{
				if (this.appPolicies != null)
				{
					return this.appPolicies;
				}
				this.appPolicies = new object[3];
				this.appPolicies[0] = SPBasePermissions.FullMask;
				this.appPolicies[1] = SPBasePermissions.EmptyMask;
				this.appPolicies[2] = SPBasePermissions.EmptyMask;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						SPPolicyCollection sppolicyCollection = this.Web.Site.WebApplication.ZonePolicies(this.Web.Site.Zone);
						if (sppolicyCollection != null)
						{
							this.appPolicies = sppolicyCollection.PolicyCache;
						}
					}
					catch (UnauthorizedAccessException)
					{
						this.appPolicies[0] = SPBasePermissions.FullMask;
						this.appPolicies[1] = SPBasePermissions.EmptyMask;
						this.appPolicies[2] = SPBasePermissions.EmptyMask;
					}
				}
				return this.appPolicies;
			}
		}

		// Token: 0x17005B97 RID: 23447
		// (get) Token: 0x06013011 RID: 77841 RVA: 0x00752704 File Offset: 0x00750904
		internal ObjectSharingSettings SharingSettings
		{
			get
			{
				if (this.m_settings == null)
				{
					this.m_settings = new ObjectSharingSettings();
				}
				return this.m_settings;
			}
		}

		// Token: 0x17005B98 RID: 23448
		// (get) Token: 0x06013012 RID: 77842 RVA: 0x0075271F File Offset: 0x0075091F
		// (set) Token: 0x06013013 RID: 77843 RVA: 0x00752731 File Offset: 0x00750931
		internal PickerSettings PickerSettings
		{
			get
			{
				return this.SharingSettings.SharePointSettings.PickerProperties;
			}
			set
			{
				this.SharingSettings.SharePointSettings.PickerProperties = value;
			}
		}

		// Token: 0x17005B99 RID: 23449
		// (get) Token: 0x06013014 RID: 77844 RVA: 0x00752744 File Offset: 0x00750944
		internal SharingInput SharingInputs
		{
			get
			{
				return this.m_sharingInput;
			}
		}

		// Token: 0x17005B9A RID: 23450
		// (get) Token: 0x06013015 RID: 77845 RVA: 0x0075274C File Offset: 0x0075094C
		internal SPWeb Web
		{
			get
			{
				return this.m_sharingInput.Web;
			}
		}

		// Token: 0x06013016 RID: 77846 RVA: 0x00752759 File Offset: 0x00750959
		internal string GetResourceString(string strId, params object[] values)
		{
			return SPSharingUtility.GetResourceString(strId, values);
		}

		// Token: 0x06013017 RID: 77847 RVA: 0x00752762 File Offset: 0x00750962
		internal string GetVersionedResourceString15(string strId, params object[] values)
		{
			return SPSharingUtility.GetVersionedResourceString15(strId, values);
		}

		// Token: 0x17005B9B RID: 23451
		// (get) Token: 0x06013018 RID: 77848 RVA: 0x0075276B File Offset: 0x0075096B
		// (set) Token: 0x06013019 RID: 77849 RVA: 0x00752773 File Offset: 0x00750973
		protected internal SPSecurableObject PageTarget
		{
			get
			{
				return this.PageTargetSecurableObject;
			}
			set
			{
				this.PageTargetSecurableObject = value;
			}
		}

		// Token: 0x17005B9C RID: 23452
		// (get) Token: 0x0601301A RID: 77850 RVA: 0x0075277C File Offset: 0x0075097C
		// (set) Token: 0x0601301B RID: 77851 RVA: 0x00752798 File Offset: 0x00750998
		protected internal SPSecurableObject PageTargetSecurableObject
		{
			get
			{
				if (this.m_PageTarget == null)
				{
					this.m_PageTarget = this.Web;
				}
				return this.m_PageTarget;
			}
			set
			{
				this.m_PageTarget = value;
				SPContext.Current.UpdateContextFromTarget(value);
			}
		}

		// Token: 0x0601301C RID: 77852 RVA: 0x007527AC File Offset: 0x007509AC
		internal SharingBase(SharingInput sharingInput)
		{
			this.m_sharingInput = sharingInput;
		}

		// Token: 0x0601301D RID: 77853 RVA: 0x007527DC File Offset: 0x007509DC
		internal SharingBase(SPSecurableObject securableObject, bool useSimplifiedRoles)
		{
			this.m_sharingInput = new SharingInput(securableObject, 0, useSimplifiedRoles);
			this.m_securable = securableObject;
			this.m_auim = this.SharingInputs.AclMode;
			this.m_list = this.SharingInputs.List;
			this.SetupSecurable(this.SharingInputs.ListItem);
			if (this.Securable != null)
			{
				this.PageTarget = this.Securable;
			}
		}

		// Token: 0x0601301E RID: 77854 RVA: 0x00752869 File Offset: 0x00750A69
		protected internal void LoadAndInit()
		{
			this.ParseAclObjFromRequest();
			this.InitPage();
		}

		// Token: 0x0601301F RID: 77855
		protected internal abstract void InitPage();

		// Token: 0x06013020 RID: 77856 RVA: 0x00752877 File Offset: 0x00750A77
		protected internal virtual void SetupExternalSharingMembers()
		{
		}

		// Token: 0x17005B9D RID: 23453
		// (get) Token: 0x06013021 RID: 77857 RVA: 0x00752879 File Offset: 0x00750A79
		protected internal virtual SPBasePermissions RightsRequired
		{
			get
			{
				return SPBasePermissions.ManagePermissions;
			}
		}

		// Token: 0x06013022 RID: 77858 RVA: 0x00752884 File Offset: 0x00750A84
		protected internal void ParseAclObj(string str)
		{
			SPListItem splistItem = null;
			int num = str.LastIndexOf(',');
			if (num == -1)
			{
				throw new InvalidOperationException();
			}
			this.m_strAclId = str.Substring(0, num);
			string text = str.Substring(num + 1).ToUpper(CultureInfo.InvariantCulture);
			try
			{
				this.m_auim = (AclUIMode)Enum.Parse(typeof(AclUIMode), text);
				if (this.m_auim == AclUIMode.LIST || this.m_auim == AclUIMode.DOCLIB)
				{
					Guid guid = new Guid(this.m_strAclId);
					this.m_list = this.Web.Lists.GetList(guid, true);
				}
				else if (this.m_auim == AclUIMode.DOCUMENT || this.m_auim == AclUIMode.LISTITEM || this.m_auim == AclUIMode.FOLDER || this.m_auim == AclUIMode.DOCLIBFOLDER)
				{
					num = this.m_strAclId.LastIndexOf(',');
					if (num == -1)
					{
						throw new InvalidOperationException();
					}
					string text2 = this.m_strAclId.Substring(num + 1);
					int num2 = text2.IndexOf('.');
					if (num2 != -1)
					{
						text2 = text2.Substring(0, num2);
					}
					Guid guid2 = new Guid(this.m_strAclId.Substring(0, num));
					SPList splist = this.Web.Lists[guid2];
					this.m_list = splist;
					splistItem = this.FindItem(text2, splist);
					if (SPBaseType.DocumentLibrary == splist.BaseType)
					{
						if ((string)splistItem["FSObjType"] == "1")
						{
							string text3 = "";
							if (splistItem["HTML_x0020_File_x0020_Type"] != null)
							{
								text3 = splistItem["HTML_x0020_File_x0020_Type"].ToString();
							}
							string text4 = SPUtility.MapToControl(this.Web, splistItem.Url, text3);
							if (!string.IsNullOrEmpty(text4))
							{
								this.m_auim = AclUIMode.DOCUMENT;
							}
							else
							{
								this.m_auim = AclUIMode.DOCLIBFOLDER;
							}
						}
						else
						{
							this.m_auim = AclUIMode.DOCUMENT;
						}
					}
					else if ((string)splistItem["FSObjType"] == "1")
					{
						this.m_auim = AclUIMode.FOLDER;
					}
					else
					{
						this.m_auim = AclUIMode.LISTITEM;
					}
				}
			}
			catch
			{
				throw new InvalidOperationException();
			}
			this.SetupSecurable(splistItem);
			if (this.Securable != null)
			{
				this.PageTarget = this.Securable;
			}
		}

		// Token: 0x06013023 RID: 77859 RVA: 0x00752AB8 File Offset: 0x00750CB8
		private void ParseAclUrlObj(string sharingUrlObj)
		{
			SPListItem splistItem = null;
			try
			{
				string text = SPHttpUtility.UrlPathEncode(sharingUrlObj, false);
				Uri uri = new Uri(text);
				bool flag;
				SPSecurableObject itemFromWopiUrl = SPUtility.GetItemFromWopiUrl(uri, out flag, null);
				if (flag)
				{
					if (itemFromWopiUrl == null)
					{
						ULS.SendTraceTag(7115270U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Trying to parse wopiframe.aspx url to a document failed. We cannot display the sharing pages. {0}", new object[] { uri.ToString() });
						throw new InvalidOperationException();
					}
					splistItem = itemFromWopiUrl as SPListItem;
					this.SetupListItemContext(splistItem);
				}
				else
				{
					Guid empty = Guid.Empty;
					SPSite spsite = new SPSite(text);
					using (SPWeb spweb = spsite.OpenWeb())
					{
						object objectForUrl = spweb.GetObjectForUrl(text, out empty);
						splistItem = objectForUrl as SPListItem;
						if (splistItem != null)
						{
							this.SetupListItemContext(splistItem);
						}
						else if (empty != Guid.Empty)
						{
							string text2 = empty.ToString();
							Guid guid = new Guid(text2);
							this.m_list = this.Web.Lists.GetList(guid, true);
						}
					}
				}
				if (splistItem != null && splistItem.Web.ID != this.Web.ID)
				{
					throw new InvalidOperationException();
				}
				this.SetupSecurable(splistItem);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7115271U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while creating object for aclinv sharing page:" + ex.Message);
				throw;
			}
			if (this.Securable != null)
			{
				this.PageTarget = this.Securable;
			}
		}

		// Token: 0x06013024 RID: 77860 RVA: 0x00752C50 File Offset: 0x00750E50
		private void SetupListItemContext(SPListItem item)
		{
			SPList parentList = item.ParentList;
			this.m_list = parentList;
			if (SPBaseType.DocumentLibrary == this.m_list.BaseType)
			{
				if (!((string)item["FSObjType"] == "1"))
				{
					this.m_auim = AclUIMode.DOCUMENT;
					return;
				}
				string text = string.Empty;
				if (item["HTML_x0020_File_x0020_Type"] != null)
				{
					text = item["HTML_x0020_File_x0020_Type"].ToString();
				}
				string text2 = SPUtility.MapToControl(this.Web, item.Url, text);
				if (!string.IsNullOrEmpty(text2))
				{
					this.m_auim = AclUIMode.DOCUMENT;
					return;
				}
				this.m_auim = AclUIMode.DOCLIBFOLDER;
				return;
			}
			else
			{
				if ((string)item["FSObjType"] == "1")
				{
					this.m_auim = AclUIMode.FOLDER;
					return;
				}
				this.m_auim = AclUIMode.LISTITEM;
				return;
			}
		}

		// Token: 0x06013025 RID: 77861 RVA: 0x00752D18 File Offset: 0x00750F18
		protected internal void ParseAclObjFromRequest()
		{
			if (this.SharingInputs.PathInfo != null)
			{
				this.m_auim = this.SharingInputs.AclMode;
				this.m_list = this.SharingInputs.List;
				this.SetupSecurable(this.SharingInputs.ListItem);
				if (this.Securable != null)
				{
					this.PageTarget = this.Securable;
				}
			}
			else if (this.SharingInputs.ShareObjectType == ShareObjectType.ObjectName)
			{
				this.ParseAclObj(this.SharingInputs.ShareObjectString);
			}
			else
			{
				this.ParseAclUrlObj(this.SharingInputs.ShareObjectString);
			}
			this.SetupExternalSharingMembers();
		}

		// Token: 0x06013026 RID: 77862 RVA: 0x00752DB4 File Offset: 0x00750FB4
		protected internal static string StrGetRoles(SPRoleDefinitionBindingCollection roles, bool includeLimitedAccessUsers, out bool limitedAccessDetected)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			limitedAccessDetected = false;
			foreach (object obj in roles)
			{
				SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
				if (sproleDefinition.Type == SPRoleType.Guest)
				{
					limitedAccessDetected = true;
				}
				if (!SPUtility.IsCompatibilityLevel15Up || sproleDefinition.Type != SPRoleType.Guest || includeLimitedAccessUsers)
				{
					if (!flag)
					{
						stringBuilder.Append(SPResource.GetString("CommaSeparatorWithSpace", new object[0]));
					}
					stringBuilder.Append(sproleDefinition.Name);
					flag = false;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06013027 RID: 77863 RVA: 0x00752E60 File Offset: 0x00751060
		protected internal string GetWebAnony()
		{
			switch (this.Web.AnonymousState)
			{
			case SPWeb.WebAnonymousState.Enabled:
				return this.GetResourceString("setanon_anonacc_listsandlib", new object[0]);
			case SPWeb.WebAnonymousState.On:
				return this.GetResourceString("setanon_anonacc_entirewebsite", new object[0]);
			}
			return string.Empty;
		}

		// Token: 0x06013028 RID: 77864 RVA: 0x00752EB8 File Offset: 0x007510B8
		protected internal string GetPermissionString(SPBasePermissions permMaskForDisplay)
		{
			string text = string.Empty;
			foreach (SharingPerms.PermNameDescMap permNameDescMap in SharingPerms.permNameDesc)
			{
				if ((permNameDescMap.BasePerm & permMaskForDisplay) != SPBasePermissions.EmptyMask)
				{
					text = text + ", " + this.GetResourceString(permNameDescMap.PermName, new object[0]);
				}
			}
			return text.TrimStart(new char[] { ',' });
		}

		// Token: 0x06013029 RID: 77865 RVA: 0x00752F30 File Offset: 0x00751130
		protected internal SPBasePermissions GetItemAnonymousPermission(SPListItem listItem)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (listItem == null)
			{
				return spbasePermissions;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPSecurableObject firstUniqueAncestorSecurableObject = this.Securable.FirstUniqueAncestorSecurableObject;
					if ((firstUniqueAncestorSecurableObject is SPWeb || firstUniqueAncestorSecurableObject is SPList) && listItem.ParentList != null)
					{
						spbasePermissions = listItem.ParentList.AnonymousPermMask64;
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			return spbasePermissions;
		}

		// Token: 0x0601302A RID: 77866 RVA: 0x00752FAC File Offset: 0x007511AC
		protected internal string GetListAnony()
		{
			StringBuilder stringBuilder = new StringBuilder();
			SPBasePermissions spbasePermissions = ~SPBasePermissions.BrowseUserInfo & this.Web.RoleDefinitions.GetByType(SPRoleType.Guest).BasePermissions;
			if (this.m_auim == AclUIMode.DOCLIB)
			{
				spbasePermissions |= SPBasePermissions.ViewListItems;
			}
			else
			{
				spbasePermissions |= SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems;
			}
			SPBasePermissions spbasePermissions2 = this.m_list.AnonymousPermMask64;
			if ((spbasePermissions2 & (SPBasePermissions.AddListItems | SPBasePermissions.EditListItems)) != SPBasePermissions.EmptyMask)
			{
				spbasePermissions2 |= SPBasePermissions.ViewListItems;
			}
			spbasePermissions2 &= spbasePermissions;
			if (this.ShouldShortCircuitAnonListSettings(spbasePermissions, spbasePermissions2))
			{
				if ((spbasePermissions & SPBasePermissions.AddListItems) != SPBasePermissions.EmptyMask && (spbasePermissions2 & SPBasePermissions.AddListItems) != SPBasePermissions.EmptyMask)
				{
					stringBuilder.Append(this.GetResourceString("setanon_additems_display", new object[0]));
					stringBuilder.Append(", ");
				}
				if ((spbasePermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask && (spbasePermissions2 & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask)
				{
					stringBuilder.Append(this.GetResourceString("setanon_edititems_display", new object[0]));
					stringBuilder.Append(", ");
				}
				if ((spbasePermissions & SPBasePermissions.DeleteListItems) != SPBasePermissions.EmptyMask && (spbasePermissions2 & SPBasePermissions.DeleteListItems) != SPBasePermissions.EmptyMask)
				{
					stringBuilder.Append(this.GetResourceString("setanon_deleteitems_display", new object[0]));
					stringBuilder.Append(", ");
				}
				if ((spbasePermissions & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask && (spbasePermissions2 & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask)
				{
					stringBuilder.Append(this.GetResourceString("setanon_viewitems_display", new object[0]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601302B RID: 77867 RVA: 0x007530E8 File Offset: 0x007512E8
		protected internal bool ShouldShortCircuitAnonListSettings(SPBasePermissions nSiteAnonPerms, SPBasePermissions nListAnonPerms)
		{
			return this.Web.Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous && (this.Web.AnonymousState != SPWeb.WebAnonymousState.Disabled || (SPBasePermissions.FullMask & nListAnonPerms) > SPBasePermissions.EmptyMask) && (this.m_auim != AclUIMode.LIST || this.m_list.ReadSecurity == 1) && nSiteAnonPerms != SPBasePermissions.EmptyMask;
		}

		// Token: 0x0601302C RID: 77868 RVA: 0x0075314B File Offset: 0x0075134B
		protected internal string StrAclObj()
		{
			return this.m_strAclId + "," + this.m_auim.ToString();
		}

		// Token: 0x0601302D RID: 77869 RVA: 0x00753170 File Offset: 0x00751370
		internal void PageTitleUrl()
		{
			string text = this.m_cba.StrName;
			if (this.m_auim == AclUIMode.LISTITEM || this.m_auim == AclUIMode.FOLDER)
			{
				text = SPHttpUtility.HtmlEncode(this.GetResourceString("aclinv_pagetitleitem", new object[] { text }));
			}
			SPHttpUtility.NoEncode(string.Concat(new string[]
			{
				"<a href=\"",
				SPHttpUtility.UrlPathEncode(this.m_cba.StrMailUrl, true),
				"\" id=\"objlink\">",
				SPHttpUtility.HtmlEncode(text),
				"</a>"
			}), this.m_sharingInput.Context.Response.Output);
		}

		// Token: 0x0601302E RID: 77870 RVA: 0x00753214 File Offset: 0x00751414
		internal void PageTitle()
		{
			string text = this.m_cba.StrName;
			text = SPHttpUtility.HtmlEncode(text);
			SPHttpUtility.NoEncode(text, this.m_sharingInput.Context.Response.Output);
		}

		// Token: 0x0601302F RID: 77871 RVA: 0x0075324F File Offset: 0x0075144F
		internal string StrLenCheck(string str, int nMaxLength, bool fTruncate)
		{
			if (str == null)
			{
				return "";
			}
			if (str.Length <= nMaxLength)
			{
				return str;
			}
			if (fTruncate)
			{
				return str.Substring(0, nMaxLength);
			}
			throw new ArgumentException();
		}

		// Token: 0x06013030 RID: 77872 RVA: 0x00753278 File Offset: 0x00751478
		protected internal string GetUsersPage(string pageBase)
		{
			if (this.m_auim == AclUIMode.WEB)
			{
				return pageBase;
			}
			if (this.m_auim == AclUIMode.GROUP)
			{
				return "people.aspx?" + SPHttpUtility.UrlKeyValueEncode("Group") + "=" + SPHttpUtility.UrlKeyValueEncode(this.m_strAclId);
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.m_sharingInput.Context.Request, "List");
			if (value != null)
			{
				return string.Concat(new string[]
				{
					pageBase,
					"?obj=",
					SPEncode.UrlEncodeAsUrl(this.StrAclObj()),
					"&List=",
					SPHttpUtility.UrlKeyValueEncode(value)
				});
			}
			return pageBase + "?obj=" + SPEncode.UrlEncodeAsUrl(this.StrAclObj());
		}

		// Token: 0x17005B9E RID: 23454
		// (get) Token: 0x06013031 RID: 77873 RVA: 0x0075332A File Offset: 0x0075152A
		// (set) Token: 0x06013032 RID: 77874 RVA: 0x00753332 File Offset: 0x00751532
		protected internal SPRoleDefinitionBindingCollection RoleBindings14 { get; set; }

		// Token: 0x06013033 RID: 77875 RVA: 0x0075333B File Offset: 0x0075153B
		internal virtual SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
		{
			return this.RoleBindings14;
		}

		// Token: 0x17005B9F RID: 23455
		// (get) Token: 0x06013034 RID: 77876 RVA: 0x00753344 File Offset: 0x00751544
		internal string StrRoleBindings
		{
			get
			{
				string text = null;
				SPRoleDefinitionBindingCollection roleBindingsFromSelection = this.GetRoleBindingsFromSelection();
				foreach (object obj in roleBindingsFromSelection)
				{
					SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
					if (text != null)
					{
						text += ", ";
					}
					text += sproleDefinition.Name;
				}
				return text;
			}
		}

		// Token: 0x06013035 RID: 77877 RVA: 0x007533BC File Offset: 0x007515BC
		private void SetupSecurable(SPListItem item)
		{
			switch (this.m_auim)
			{
			case AclUIMode.WEB:
				this.Securable = this.Web;
				this.m_cba = new WebAcl(this);
				return;
			case AclUIMode.LIST:
				this.Securable = this.m_list;
				this.m_cba = new ListAcl(this);
				return;
			case AclUIMode.GROUP:
				break;
			case AclUIMode.DOCLIB:
				this.Securable = this.m_list;
				this.m_cba = new DocLibAcl(this);
				return;
			case AclUIMode.DOCUMENT:
				this.Securable = item;
				this.m_cba = new DocumentAcl(this);
				break;
			case AclUIMode.FOLDER:
				this.Securable = item;
				this.m_cba = new FolderAcl(this);
				return;
			case AclUIMode.LISTITEM:
				this.Securable = item;
				this.m_cba = new ItemAcl(this);
				return;
			case AclUIMode.DOCLIBFOLDER:
				this.Securable = item;
				this.m_cba = new DocLibFolderAcl(this);
				return;
			default:
				return;
			}
		}

		// Token: 0x06013036 RID: 77878 RVA: 0x00753494 File Offset: 0x00751694
		private SPListItem FindItem(string strid, SPList list)
		{
			int num = -1;
			Guid empty = Guid.Empty;
			SPListItem splistItem;
			if (int.TryParse(strid, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				splistItem = list.GetItemById(num);
			}
			else
			{
				if (!Guid.TryParse(strid, out empty) || !(empty != Guid.Empty))
				{
					throw new InvalidOperationException();
				}
				splistItem = list.GetItemByUniqueId(empty);
			}
			return splistItem;
		}

		// Token: 0x06013037 RID: 77879 RVA: 0x007534ED File Offset: 0x007516ED
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06013038 RID: 77880 RVA: 0x007534FC File Offset: 0x007516FC
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.m_sharingInput != null)
			{
				this.m_sharingInput.Dispose();
				this.m_sharingInput = null;
			}
		}

		// Token: 0x0400C72B RID: 50987
		protected const int MAX_RIGHTS_STR_TEXT = 2048;

		// Token: 0x0400C72C RID: 50988
		protected const int MAX_ADD_USER_TEXT = 1048576;

		// Token: 0x0400C72D RID: 50989
		protected const int MAX_EMAIL_LIST_TEXT = 4194304;

		// Token: 0x0400C72E RID: 50990
		protected const int MAX_EMAIL_LIST_SIZE = 104857;

		// Token: 0x0400C72F RID: 50991
		protected const int MAX_EMAIL_TO_LINE_SIZE = 1048576;

		// Token: 0x0400C730 RID: 50992
		protected const string OBJECT_FIELD_NAME = "obj";

		// Token: 0x0400C731 RID: 50993
		protected const string ACL_OBJECT_FIELD_NAME = "acl_obj";

		// Token: 0x0400C732 RID: 50994
		protected internal SPList m_list;

		// Token: 0x0400C733 RID: 50995
		protected internal string m_strAclId = string.Empty;

		// Token: 0x0400C734 RID: 50996
		protected int[] m_CheckedRoleIds = new int[0];

		// Token: 0x0400C735 RID: 50997
		private AclUIMode m_auim;

		// Token: 0x0400C736 RID: 50998
		internal IAcl m_cba;

		// Token: 0x0400C737 RID: 50999
		protected SPSecurableObject m_securable;

		// Token: 0x0400C738 RID: 51000
		private SPSecurableObject m_PageTarget;

		// Token: 0x0400C739 RID: 51001
		protected int AnonyPrincipalID = -1;

		// Token: 0x0400C73A RID: 51002
		private object[] appPolicies;

		// Token: 0x0400C73B RID: 51003
		private ObjectSharingSettings m_settings;

		// Token: 0x0400C73C RID: 51004
		private SharingInput m_sharingInput;
	}
}
