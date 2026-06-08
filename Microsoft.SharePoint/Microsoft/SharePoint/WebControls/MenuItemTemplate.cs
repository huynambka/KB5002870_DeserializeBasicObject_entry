using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022EC RID: 8940
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MenuItemTemplate : Control, IPreRenderOverride
	{
		// Token: 0x17006897 RID: 26775
		// (get) Token: 0x06015EEB RID: 89835 RVA: 0x00864FC4 File Offset: 0x008631C4
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return new ControlCollection(this);
			}
		}

		// Token: 0x17006898 RID: 26776
		// (get) Token: 0x06015EEC RID: 89836 RVA: 0x00864FCC File Offset: 0x008631CC
		// (set) Token: 0x06015EED RID: 89837 RVA: 0x00864FD4 File Offset: 0x008631D4
		[Category("Appearance")]
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_text = value;
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x17006899 RID: 26777
		// (get) Token: 0x06015EEE RID: 89838 RVA: 0x00864FF8 File Offset: 0x008631F8
		// (set) Token: 0x06015EEF RID: 89839 RVA: 0x00865000 File Offset: 0x00863200
		[DefaultValue("")]
		[Category("Appearance")]
		public string TextScript
		{
			get
			{
				return this.m_textScript;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_textScript = value;
				this.ViewState["TextScript"] = value;
			}
		}

		// Token: 0x1700689A RID: 26778
		// (get) Token: 0x06015EF0 RID: 89840 RVA: 0x00865024 File Offset: 0x00863224
		// (set) Token: 0x06015EF1 RID: 89841 RVA: 0x0086502C File Offset: 0x0086322C
		[DefaultValue("")]
		[Category("Appearance")]
		public string Title
		{
			get
			{
				return this.m_title;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_title = value;
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x1700689B RID: 26779
		// (get) Token: 0x06015EF2 RID: 89842 RVA: 0x00865050 File Offset: 0x00863250
		// (set) Token: 0x06015EF3 RID: 89843 RVA: 0x00865058 File Offset: 0x00863258
		[Category("Appearance")]
		[DefaultValue("")]
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_description = value;
				this.ViewState["Description"] = value;
			}
		}

		// Token: 0x1700689C RID: 26780
		// (get) Token: 0x06015EF4 RID: 89844 RVA: 0x0086507C File Offset: 0x0086327C
		// (set) Token: 0x06015EF5 RID: 89845 RVA: 0x00865084 File Offset: 0x00863284
		[DefaultValue("")]
		[Category("Appearance")]
		public string DescriptionScript
		{
			get
			{
				return this.m_descriptionScript;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_descriptionScript = value;
				this.ViewState["DescriptionScript"] = value;
			}
		}

		// Token: 0x1700689D RID: 26781
		// (get) Token: 0x06015EF6 RID: 89846 RVA: 0x008650A8 File Offset: 0x008632A8
		// (set) Token: 0x06015EF7 RID: 89847 RVA: 0x008650B0 File Offset: 0x008632B0
		[Category("Appearance")]
		[DefaultValue(false)]
		public string ImageUrl
		{
			get
			{
				return this.m_imageUrl;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_imageUrl = value;
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x1700689E RID: 26782
		// (get) Token: 0x06015EF8 RID: 89848 RVA: 0x008650D4 File Offset: 0x008632D4
		// (set) Token: 0x06015EF9 RID: 89849 RVA: 0x008650DC File Offset: 0x008632DC
		[Category("Appearance")]
		[DefaultValue(false)]
		public string ImageScript
		{
			get
			{
				return this.m_imageScript;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_imageScript = value;
				this.ViewState["ImageScript"] = value;
			}
		}

		// Token: 0x1700689F RID: 26783
		// (get) Token: 0x06015EFA RID: 89850 RVA: 0x00865100 File Offset: 0x00863300
		// (set) Token: 0x06015EFB RID: 89851 RVA: 0x00865108 File Offset: 0x00863308
		[Category("Appearance")]
		[DefaultValue(2147483647)]
		public int MenuGroupId
		{
			get
			{
				return this.m_menuGroupId;
			}
			set
			{
				this.m_menuGroupId = value;
				this.ViewState["MenuGroupId"] = value;
			}
		}

		// Token: 0x170068A0 RID: 26784
		// (get) Token: 0x06015EFC RID: 89852 RVA: 0x00865127 File Offset: 0x00863327
		// (set) Token: 0x06015EFD RID: 89853 RVA: 0x0086512F File Offset: 0x0086332F
		[DefaultValue(2147483647)]
		[Category("Appearance")]
		public int Sequence
		{
			get
			{
				return this.m_sequence;
			}
			set
			{
				this.m_sequence = value;
				this.ViewState["Sequence"] = value;
			}
		}

		// Token: 0x170068A1 RID: 26785
		// (get) Token: 0x06015EFE RID: 89854 RVA: 0x0086514E File Offset: 0x0086334E
		// (set) Token: 0x06015EFF RID: 89855 RVA: 0x00865156 File Offset: 0x00863356
		[Category("Appearance")]
		[DefaultValue("")]
		public string HiddenScript
		{
			get
			{
				return this.m_hiddenScript;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_hiddenScript = value;
				this.ViewState["HiddenScript"] = value;
			}
		}

		// Token: 0x170068A2 RID: 26786
		// (get) Token: 0x06015F00 RID: 89856 RVA: 0x0086517A File Offset: 0x0086337A
		// (set) Token: 0x06015F01 RID: 89857 RVA: 0x00865184 File Offset: 0x00863384
		[DefaultValue("")]
		[Category("Behavior")]
		public string ClientOnClickScript
		{
			get
			{
				return this.m_clientOnClickScript;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_clientOnClickScript = value;
				this.ViewState["ClientOnClickScript"] = value;
				this.m_clientOnClickNavigateUrl = null;
				this.ViewState["ClientOnClickNavigateUrl"] = null;
				this.m_clientOnClickScriptContainingPrefixedUrl = null;
				this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] = null;
				this.clientOnClickUsingPostBackEvent = null;
			}
		}

		// Token: 0x170068A3 RID: 26787
		// (get) Token: 0x06015F02 RID: 89858 RVA: 0x008651EA File Offset: 0x008633EA
		// (set) Token: 0x06015F03 RID: 89859 RVA: 0x008651F2 File Offset: 0x008633F2
		[Category("Behavior")]
		[DefaultValue("")]
		public string ClientOnClickScriptContainingPrefixedUrl
		{
			get
			{
				return this.m_clientOnClickScriptContainingPrefixedUrl;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				value = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(value, true);
				this.ClientOnClickScript = value;
				this.m_clientOnClickScriptContainingPrefixedUrl = value;
				this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] = value;
			}
		}

		// Token: 0x170068A4 RID: 26788
		// (get) Token: 0x06015F04 RID: 89860 RVA: 0x00865226 File Offset: 0x00863426
		// (set) Token: 0x06015F05 RID: 89861 RVA: 0x00865230 File Offset: 0x00863430
		[Category("Behavior")]
		[DefaultValue("")]
		public string ClientOnClickNavigateUrl
		{
			get
			{
				return this.m_clientOnClickNavigateUrl;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				value = SPUtility.GetServerRelativeUrlFromPrefixedUrl(value);
				value = value.Replace("'", "\\'");
				if (value.StartsWith("javascript:") || value.StartsWith("%") || value.StartsWith("?"))
				{
					this.ClientOnClickScript = "window.location = '" + value + "';";
				}
				else
				{
					this.ClientOnClickScript = "STSNavigate2(event,'" + value + "');";
				}
				this.m_clientOnClickNavigateUrl = value;
				this.ViewState["ClientOnClickNavigateUrl"] = value;
			}
		}

		// Token: 0x170068A5 RID: 26789
		// (get) Token: 0x06015F06 RID: 89862 RVA: 0x008652CE File Offset: 0x008634CE
		// (set) Token: 0x06015F07 RID: 89863 RVA: 0x008652D8 File Offset: 0x008634D8
		public string ClientOnClickUsingPostBackEvent
		{
			get
			{
				return this.clientOnClickUsingPostBackEvent;
			}
			set
			{
				if (!this.hasBeenInitialized)
				{
					this.temporaryClientOnClickUsingPostBackEvent = value;
					return;
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException("The value for this property cannot be null nor empty.");
				}
				string text = null;
				string text2 = Menu.SplitTwoWithOneRequired(value, Menu.AttributeListDelimiter, ref text);
				Control control = this.FindControl(text2);
				if (control == null)
				{
					if (text2.ToLowerInvariant() == "__page")
					{
						control = this.Page;
					}
					if (control == null)
					{
						throw new ArgumentException("A control with the specified ID could not be found within the scope of the current naming container.");
					}
				}
				string text3 = string.Empty;
				if (!string.IsNullOrEmpty(this.ClientOnClickPostBackConfirmation))
				{
					text3 = "if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientOnClickPostBackConfirmation) + "')) " + text3;
				}
				if (string.IsNullOrEmpty(text))
				{
					text3 += this.Page.ClientScript.GetPostBackEventReference(control, string.Empty);
				}
				else
				{
					text3 += this.Page.ClientScript.GetPostBackEventReference(control, text);
				}
				this.ClientOnClickScript = text3;
			}
		}

		// Token: 0x170068A6 RID: 26790
		// (get) Token: 0x06015F08 RID: 89864 RVA: 0x008653C0 File Offset: 0x008635C0
		// (set) Token: 0x06015F09 RID: 89865 RVA: 0x008653C8 File Offset: 0x008635C8
		public string ClientOnClickPostBackConfirmation
		{
			get
			{
				return this.clientOnClickPostBackConfirmation;
			}
			set
			{
				this.clientOnClickPostBackConfirmation = value;
			}
		}

		// Token: 0x170068A7 RID: 26791
		// (get) Token: 0x06015F0A RID: 89866 RVA: 0x008653D1 File Offset: 0x008635D1
		// (set) Token: 0x06015F0B RID: 89867 RVA: 0x008653D9 File Offset: 0x008635D9
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonContextualGroupCommand
		{
			get
			{
				return this.m_contextualGroupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_contextualGroupCommand = value;
				this.ViewState["RibbonContextualGroupCommand"] = value;
			}
		}

		// Token: 0x170068A8 RID: 26792
		// (get) Token: 0x06015F0C RID: 89868 RVA: 0x008653FD File Offset: 0x008635FD
		// (set) Token: 0x06015F0D RID: 89869 RVA: 0x00865405 File Offset: 0x00863605
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonTabCommand
		{
			get
			{
				return this.m_tabCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_tabCommand = value;
				this.ViewState["RibbonTabCommand"] = value;
			}
		}

		// Token: 0x170068A9 RID: 26793
		// (get) Token: 0x06015F0E RID: 89870 RVA: 0x00865429 File Offset: 0x00863629
		// (set) Token: 0x06015F0F RID: 89871 RVA: 0x00865431 File Offset: 0x00863631
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonGroupCommand
		{
			get
			{
				return this.m_groupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_groupCommand = value;
				this.ViewState["RibbonGroupCommand"] = value;
			}
		}

		// Token: 0x170068AA RID: 26794
		// (get) Token: 0x06015F10 RID: 89872 RVA: 0x00865455 File Offset: 0x00863655
		// (set) Token: 0x06015F11 RID: 89873 RVA: 0x0086545D File Offset: 0x0086365D
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x170068AB RID: 26795
		// (get) Token: 0x06015F12 RID: 89874 RVA: 0x00865481 File Offset: 0x00863681
		// (set) Token: 0x06015F13 RID: 89875 RVA: 0x00865489 File Offset: 0x00863689
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonCommandValueId
		{
			get
			{
				return this.m_commandValueId;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_commandValueId = value;
				this.ViewState["RibbonCommandValueId"] = value;
			}
		}

		// Token: 0x170068AC RID: 26796
		// (get) Token: 0x06015F14 RID: 89876 RVA: 0x008654AD File Offset: 0x008636AD
		// (set) Token: 0x06015F15 RID: 89877 RVA: 0x008654B5 File Offset: 0x008636B5
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonImage16by16
		{
			get
			{
				return this.m_ribbonImage16by16;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_ribbonImage16by16 = value;
				this.ViewState["RibbonImage16by16"] = value;
			}
		}

		// Token: 0x170068AD RID: 26797
		// (get) Token: 0x06015F16 RID: 89878 RVA: 0x008654D9 File Offset: 0x008636D9
		// (set) Token: 0x06015F17 RID: 89879 RVA: 0x008654E1 File Offset: 0x008636E1
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonImage32by32
		{
			get
			{
				return this.m_ribbonImage32by32;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_ribbonImage32by32 = value;
				this.ViewState["RibbonImage32by32"] = value;
			}
		}

		// Token: 0x170068AE RID: 26798
		// (get) Token: 0x06015F18 RID: 89880 RVA: 0x00865505 File Offset: 0x00863705
		public global::System.Web.UI.AttributeCollection Attributes
		{
			get
			{
				if (this.m_attributes == null)
				{
					this.m_attributes = new global::System.Web.UI.AttributeCollection(new StateBag(true));
				}
				return this.m_attributes;
			}
		}

		// Token: 0x170068AF RID: 26799
		// (get) Token: 0x06015F19 RID: 89881 RVA: 0x00865526 File Offset: 0x00863726
		// (set) Token: 0x06015F1A RID: 89882 RVA: 0x0086552E File Offset: 0x0086372E
		public bool ShowOnlyIfUIVersionConfigurationEnabled
		{
			get
			{
				return this.m_showOnlyIfUIVersionConfigurationEnabled;
			}
			set
			{
				this.m_showOnlyIfUIVersionConfigurationEnabled = value;
				this.ViewState["ShowOnlyIfUIVersionConfigurationEnabled"] = value;
			}
		}

		// Token: 0x170068B0 RID: 26800
		// (get) Token: 0x06015F1B RID: 89883 RVA: 0x0086554D File Offset: 0x0086374D
		// (set) Token: 0x06015F1C RID: 89884 RVA: 0x00865555 File Offset: 0x00863755
		public Guid VisibilityFeatureId
		{
			get
			{
				return this.m_visibilityFeatureId;
			}
			set
			{
				this.m_visibilityFeatureId = value;
				this.ViewState["VisibilityFeatureId"] = value;
			}
		}

		// Token: 0x170068B1 RID: 26801
		// (get) Token: 0x06015F1D RID: 89885 RVA: 0x00865574 File Offset: 0x00863774
		// (set) Token: 0x06015F1E RID: 89886 RVA: 0x00865583 File Offset: 0x00863783
		[Category("Behavior")]
		[DefaultValue("SPBasePermissions.EmptyMask")]
		public SPBasePermissions Permissions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissions(this.ViewState, SPBasePermissions.EmptyMask);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissions(this.ViewState, value);
			}
		}

		// Token: 0x170068B2 RID: 26802
		// (get) Token: 0x06015F1F RID: 89887 RVA: 0x00865591 File Offset: 0x00863791
		// (set) Token: 0x06015F20 RID: 89888 RVA: 0x0086559F File Offset: 0x0086379F
		[DefaultValue("PermissionMode.All")]
		[Category("Behavior")]
		public PermissionMode PermissionMode
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionMode(this.ViewState, PermissionMode.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionMode(this.ViewState, value);
			}
		}

		// Token: 0x170068B3 RID: 26803
		// (get) Token: 0x06015F21 RID: 89889 RVA: 0x008655AD File Offset: 0x008637AD
		// (set) Token: 0x06015F22 RID: 89890 RVA: 0x008655BF File Offset: 0x008637BF
		[DefaultValue("")]
		[Category("Behavior")]
		public string PermissionsString
		{
			get
			{
				return this.Permissions.ToString();
			}
			set
			{
				this.Permissions = SPUtility.ParsePermissions(value);
			}
		}

		// Token: 0x170068B4 RID: 26804
		// (get) Token: 0x06015F23 RID: 89891 RVA: 0x008655CD File Offset: 0x008637CD
		// (set) Token: 0x06015F24 RID: 89892 RVA: 0x008655DB File Offset: 0x008637DB
		[DefaultValue("PermissionContext.CurrentSite")]
		[Category("Behavior")]
		public PermissionContext PermissionContext
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionContext(this.ViewState, PermissionContext.CurrentSite);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionContext(this.ViewState, value);
			}
		}

		// Token: 0x170068B5 RID: 26805
		// (get) Token: 0x06015F25 RID: 89893 RVA: 0x008655E9 File Offset: 0x008637E9
		// (set) Token: 0x06015F26 RID: 89894 RVA: 0x008655FB File Offset: 0x008637FB
		[Category("Behavior")]
		[DefaultValue("PageModes.All")]
		public PageModes PageModes
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPageModes(this.ViewState, PageModes.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPageModes(this.ViewState, value);
			}
		}

		// Token: 0x170068B6 RID: 26806
		// (get) Token: 0x06015F27 RID: 89895 RVA: 0x00865609 File Offset: 0x00863809
		// (set) Token: 0x06015F28 RID: 89896 RVA: 0x0086561B File Offset: 0x0086381B
		[Category("Behavior")]
		[DefaultValue("AuthenticationRestrictions.AllUsers")]
		public AuthenticationRestrictions AuthenticationRestrictions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetAuthenticationRestrictions(this.ViewState, AuthenticationRestrictions.AllUsers);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetAuthenticationRestrictions(this.ViewState, value);
			}
		}

		// Token: 0x170068B7 RID: 26807
		// (get) Token: 0x06015F29 RID: 89897 RVA: 0x00865629 File Offset: 0x00863829
		// (set) Token: 0x06015F2A RID: 89898 RVA: 0x00865637 File Offset: 0x00863837
		[Category("Behavior")]
		[DefaultValue(null)]
		public string RequiredFeatures
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetRequiredFeatures(this.ViewState, null);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetRequiredFeatures(this.ViewState, value);
			}
		}

		// Token: 0x170068B8 RID: 26808
		// (get) Token: 0x06015F2B RID: 89899 RVA: 0x00865645 File Offset: 0x00863845
		// (set) Token: 0x06015F2C RID: 89900 RVA: 0x00865653 File Offset: 0x00863853
		[Category("Behavior")]
		[DefaultValue(null)]
		public string QueryStringParametersToInclude
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetQueryStringParametersToInclude(this.ViewState, null);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetQueryStringParametersToInclude(this.ViewState, value);
			}
		}

		// Token: 0x170068B9 RID: 26809
		// (get) Token: 0x06015F2D RID: 89901 RVA: 0x00865664 File Offset: 0x00863864
		private SPContext RenderContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					for (Control control = this.Parent; control != null; control = control.Parent)
					{
						ToolBarMenuButton toolBarMenuButton = control as ToolBarMenuButton;
						if (toolBarMenuButton != null)
						{
							this.m_renderContext = toolBarMenuButton.RenderContext;
						}
					}
				}
				return this.m_renderContext;
			}
		}

		// Token: 0x170068BA RID: 26810
		// (get) Token: 0x06015F2E RID: 89902 RVA: 0x008656A8 File Offset: 0x008638A8
		internal bool MenuItemTemplateHidden
		{
			get
			{
				bool flag;
				try
				{
					flag = !RightsSensitiveVisibilityHelper.ShouldBeVisible(this.PermissionContext, this.Permissions, this.PermissionMode, this.PageModes, this.AuthenticationRestrictions, this.RenderContext, null);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(6334336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RightsSensitiveVisibilityHelper.ShouldBeVisible call fails for MenuItemTemplateHidden: " + ex.ToString());
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x170068BB RID: 26811
		// (get) Token: 0x06015F2F RID: 89903 RVA: 0x0086571C File Offset: 0x0086391C
		// (set) Token: 0x06015F30 RID: 89904 RVA: 0x00865724 File Offset: 0x00863924
		public bool UseShortId
		{
			get
			{
				return this.m_useShortId;
			}
			set
			{
				this.m_useShortId = value;
			}
		}

		// Token: 0x170068BC RID: 26812
		// (get) Token: 0x06015F31 RID: 89905 RVA: 0x0086572D File Offset: 0x0086392D
		public override string ClientID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.UseShortId)
				{
					if (this.m_idPrefix == null)
					{
						this.m_idPrefix = SPUtility.GetNewIdPrefix(this.Context);
					}
					return SPUtility.GetShortId(this.m_idPrefix, this);
				}
				return base.ClientID;
			}
		}

		// Token: 0x06015F32 RID: 89906 RVA: 0x00865764 File Offset: 0x00863964
		public MenuItemTemplate()
		{
		}

		// Token: 0x06015F33 RID: 89907 RVA: 0x00865814 File Offset: 0x00863A14
		public MenuItemTemplate(string text)
		{
			this.m_textToInit = text;
		}

		// Token: 0x06015F34 RID: 89908 RVA: 0x008658C8 File Offset: 0x00863AC8
		public MenuItemTemplate(string text, string imageUrl)
		{
			this.m_textToInit = text;
			this.m_imageUrlToInit = imageUrl;
		}

		// Token: 0x06015F35 RID: 89909 RVA: 0x00865984 File Offset: 0x00863B84
		public MenuItemTemplate(string text, string imageUrl, string clientOnClickScript)
		{
			this.m_textToInit = text;
			this.m_imageUrlToInit = imageUrl;
			this.m_clientOnClickScriptToInit = clientOnClickScript;
		}

		// Token: 0x06015F36 RID: 89910 RVA: 0x00865A46 File Offset: 0x00863C46
		public void ClientOnClickUsingPostBackEventFromControl(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			this.ClientOnClickUsingPostBackEvent = control.ID;
		}

		// Token: 0x06015F37 RID: 89911 RVA: 0x00865A62 File Offset: 0x00863C62
		public void ClientOnClickUsingPostBackEventFromControl(Control control, string argument)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (argument == null)
			{
				throw new ArgumentNullException("argument");
			}
			this.ClientOnClickUsingPostBackEvent = control.ID + Menu.AttributeListDelimiter + argument;
		}

		// Token: 0x06015F38 RID: 89912 RVA: 0x00865A9C File Offset: 0x00863C9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs eventArgs)
		{
			base.OnInit(eventArgs);
			if (!string.IsNullOrEmpty(this.m_textToInit))
			{
				this.Text = this.m_textToInit;
			}
			if (!string.IsNullOrEmpty(this.m_imageUrlToInit))
			{
				this.ImageUrl = this.m_imageUrlToInit;
			}
			if (!string.IsNullOrEmpty(this.m_clientOnClickScriptToInit))
			{
				this.ClientOnClickScript = this.m_clientOnClickScriptToInit;
			}
			this.hasBeenInitialized = true;
			if (this.temporaryClientOnClickUsingPostBackEvent != null)
			{
				this.ClientOnClickUsingPostBackEvent = this.temporaryClientOnClickUsingPostBackEvent;
				this.temporaryClientOnClickUsingPostBackEvent = null;
			}
		}

		// Token: 0x06015F39 RID: 89913 RVA: 0x00865B20 File Offset: 0x00863D20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object savedState)
		{
			base.LoadViewState(savedState);
			this.m_text = this.ViewState["Text"] as string;
			if (this.m_text == null)
			{
				this.m_text = string.Empty;
			}
			this.m_textScript = this.ViewState["TextScript"] as string;
			if (this.m_textScript == null)
			{
				this.m_textScript = string.Empty;
			}
			this.m_title = this.ViewState["Title"] as string;
			if (this.m_title == null)
			{
				this.m_title = string.Empty;
			}
			this.m_description = this.ViewState["Description"] as string;
			if (this.m_description == null)
			{
				this.m_description = string.Empty;
			}
			this.m_descriptionScript = this.ViewState["DescriptionScript"] as string;
			if (this.m_descriptionScript == null)
			{
				this.m_descriptionScript = string.Empty;
			}
			this.m_imageUrl = this.ViewState["ImageUrl"] as string;
			if (this.m_imageUrl == null)
			{
				this.m_imageUrl = string.Empty;
			}
			this.m_imageScript = this.ViewState["ImageScript"] as string;
			if (this.m_imageScript == null)
			{
				this.m_imageScript = string.Empty;
			}
			this.m_contextualGroupCommand = this.ViewState["RibbonContextualGroupCommand"] as string;
			if (this.m_contextualGroupCommand == null)
			{
				this.m_contextualGroupCommand = string.Empty;
			}
			this.m_tabCommand = this.ViewState["RibbonTabCommand"] as string;
			if (this.m_tabCommand == null)
			{
				this.m_tabCommand = string.Empty;
			}
			this.m_groupCommand = this.ViewState["RibbonGroupCommand"] as string;
			if (this.m_groupCommand == null)
			{
				this.m_groupCommand = string.Empty;
			}
			this.m_command = this.ViewState["RibbonCommand"] as string;
			if (this.m_command == null)
			{
				this.m_command = string.Empty;
			}
			this.m_commandValueId = this.ViewState["RibbonCommandValueId"] as string;
			if (this.m_commandValueId == null)
			{
				this.m_commandValueId = string.Empty;
			}
			this.m_ribbonImage16by16 = this.ViewState["RibbonImage16by16"] as string;
			if (this.m_ribbonImage16by16 == null)
			{
				this.m_ribbonImage16by16 = string.Empty;
			}
			this.m_ribbonImage32by32 = this.ViewState["RibbonImage32by32"] as string;
			if (this.m_ribbonImage32by32 == null)
			{
				this.m_ribbonImage32by32 = string.Empty;
			}
			this.m_clientOnClickScript = this.ViewState["ClientOnClickScript"] as string;
			if (this.m_clientOnClickScript == null)
			{
				this.m_clientOnClickScript = string.Empty;
			}
			this.m_clientOnClickScriptContainingPrefixedUrl = this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] as string;
			if (this.m_clientOnClickScriptContainingPrefixedUrl == null)
			{
				this.m_clientOnClickScriptContainingPrefixedUrl = string.Empty;
			}
			this.m_clientOnClickNavigateUrl = this.ViewState["ClientOnClickNavigateUrl"] as string;
			if (this.m_clientOnClickNavigateUrl == null)
			{
				this.m_clientOnClickNavigateUrl = string.Empty;
			}
			this.m_hiddenScript = this.ViewState["HiddenScript"] as string;
			if (this.m_hiddenScript == null)
			{
				this.m_hiddenScript = string.Empty;
			}
			if (this.ViewState["MenuGroupId"] == null)
			{
				this.m_menuGroupId = int.MaxValue;
			}
			else
			{
				this.m_menuGroupId = (int)this.ViewState["MenuGroupId"];
			}
			if (this.ViewState["Sequence"] == null)
			{
				this.m_sequence = int.MaxValue;
			}
			else
			{
				this.m_sequence = (int)this.ViewState["Sequence"];
			}
			if (!bool.TryParse(this.ViewState["ShowOnlyIfUIVersionConfigurationEnabled"] as string, out this.m_showOnlyIfUIVersionConfigurationEnabled))
			{
				this.m_showOnlyIfUIVersionConfigurationEnabled = false;
			}
			object obj = this.ViewState["VisibilityFeatureId"];
			if (obj != null)
			{
				try
				{
					this.m_visibilityFeatureId = (Guid)obj;
				}
				catch (FormatException)
				{
					this.m_visibilityFeatureId = Guid.Empty;
				}
				catch (OverflowException)
				{
					this.m_visibilityFeatureId = Guid.Empty;
				}
			}
			if (this.ViewState["Attributes"] != null)
			{
				Dictionary<string, string> dictionary = (Dictionary<string, string>)this.ViewState["Attributes"];
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					this.Attributes[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x06015F3A RID: 89914 RVA: 0x00865FE4 File Offset: 0x008641E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveViewState()
		{
			if (this.m_attributes != null && this.m_attributes.Count > 0)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (object obj in this.m_attributes.Keys)
				{
					string text = (string)obj;
					dictionary.Add(text, this.m_attributes[text].ToString());
				}
				this.ViewState["Attributes"] = dictionary;
			}
			return base.SaveViewState();
		}

		// Token: 0x06015F3B RID: 89915 RVA: 0x00866088 File Offset: 0x00864288
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs args)
		{
			base.OnLoad(args);
			this.EnsureChildControls();
		}

		// Token: 0x06015F3C RID: 89916 RVA: 0x00866098 File Offset: 0x00864298
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			SPContext renderContext = this.RenderContext;
			SPContext spcontext = ((renderContext == null) ? SPContext.Current : renderContext);
			if (this.MenuItemTemplateHidden)
			{
				this.Visible = false;
			}
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand) && renderContext.CurrentPageComponent != null && renderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
			{
				((SPListViewWebPartPageComponent)renderContext.CurrentPageComponent).AddMenuItem(this);
			}
			SPWeb web = spcontext.Web;
			if (web != null)
			{
				if (this.m_showOnlyIfUIVersionConfigurationEnabled)
				{
					this.Visible = false;
				}
				if (this.m_visibilityFeatureId != Guid.Empty)
				{
					bool flag = true;
					List<SPFeatureDefinition> featureGuids = SPElementProvider.GetFeatureGuids(web, null, null);
					foreach (SPFeatureDefinition spfeatureDefinition in featureGuids)
					{
						if (spfeatureDefinition.FeatureId.Equals(this.m_visibilityFeatureId))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						this.Visible = false;
					}
				}
			}
		}

		// Token: 0x06015F3D RID: 89917 RVA: 0x008661A8 File Offset: 0x008643A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.Write("<ie:menuitem id=\"");
			output.Write(HttpUtility.HtmlEncode(this.ClientID));
			output.Write("\" type=\"option\"");
			if (!string.IsNullOrEmpty(this.ImageUrl))
			{
				output.Write(" iconSrc=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(this.ImageUrl, false)));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.ImageScript))
			{
				output.Write(" iconScript=\"");
				output.Write(HttpUtility.HtmlEncode(this.ImageScript));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.ClientOnClickScript))
			{
				output.Write(" onMenuClick=\"");
				output.Write(HttpUtility.HtmlEncode(this.ClientOnClickScript));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.HiddenScript))
			{
				output.Write(" hidden=\"");
				output.Write(HttpUtility.HtmlEncode(this.HiddenScript));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.Text))
			{
				output.Write(" text=\"");
				output.Write(HttpUtility.HtmlEncode(this.Text));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.TextScript))
			{
				output.Write(" textScript=\"");
				output.Write(HttpUtility.HtmlEncode(this.TextScript));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.Title))
			{
				output.Write(" title=\"");
				output.Write(HttpUtility.HtmlEncode(this.Title));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.Description))
			{
				output.Write(" description=\"");
				output.Write(HttpUtility.HtmlEncode(this.Description));
				output.Write('"');
			}
			if (this.Page.IsCallback)
			{
				output.Write(" callbackitem=\"true\"");
			}
			if (!string.IsNullOrEmpty(this.DescriptionScript))
			{
				output.Write(" descriptionScript=\"");
				output.Write(HttpUtility.HtmlEncode(this.DescriptionScript));
				output.Write('"');
			}
			output.Write(" menuGroupId=\"");
			output.Write(this.MenuGroupId);
			output.Write("\"");
			if (this.m_attributes != null && this.m_attributes.Count > 0)
			{
				foreach (object obj in this.m_attributes.Keys)
				{
					string text = (string)obj;
					output.Write(SPHttpUtility.NoEncode(text));
					output.Write("=\"");
					string text2 = this.m_attributes[text];
					if (!string.IsNullOrEmpty(text2))
					{
						output.Write(SPHttpUtility.HtmlEncode(text2));
					}
					output.Write("\"");
				}
			}
			output.Write('>');
			output.WriteLine("</ie:menuitem>");
		}

		// Token: 0x06015F3E RID: 89918 RVA: 0x00866490 File Offset: 0x00864690
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}

		// Token: 0x0400E10A RID: 57610
		private string m_text = string.Empty;

		// Token: 0x0400E10B RID: 57611
		private string m_textScript = string.Empty;

		// Token: 0x0400E10C RID: 57612
		private string m_title = string.Empty;

		// Token: 0x0400E10D RID: 57613
		private string m_description = string.Empty;

		// Token: 0x0400E10E RID: 57614
		private string m_descriptionScript = string.Empty;

		// Token: 0x0400E10F RID: 57615
		private string m_imageUrl = string.Empty;

		// Token: 0x0400E110 RID: 57616
		private string m_imageScript = string.Empty;

		// Token: 0x0400E111 RID: 57617
		private string m_clientOnClickScript = string.Empty;

		// Token: 0x0400E112 RID: 57618
		private string m_clientOnClickScriptContainingPrefixedUrl = string.Empty;

		// Token: 0x0400E113 RID: 57619
		private string m_clientOnClickNavigateUrl = string.Empty;

		// Token: 0x0400E114 RID: 57620
		private string m_hiddenScript = string.Empty;

		// Token: 0x0400E115 RID: 57621
		private int m_menuGroupId = int.MaxValue;

		// Token: 0x0400E116 RID: 57622
		private int m_sequence = int.MaxValue;

		// Token: 0x0400E117 RID: 57623
		private global::System.Web.UI.AttributeCollection m_attributes;

		// Token: 0x0400E118 RID: 57624
		private bool m_showOnlyIfUIVersionConfigurationEnabled;

		// Token: 0x0400E119 RID: 57625
		private Guid m_visibilityFeatureId = Guid.Empty;

		// Token: 0x0400E11A RID: 57626
		private string m_textToInit;

		// Token: 0x0400E11B RID: 57627
		private string m_imageUrlToInit;

		// Token: 0x0400E11C RID: 57628
		private string m_clientOnClickScriptToInit;

		// Token: 0x0400E11D RID: 57629
		private string clientOnClickUsingPostBackEvent;

		// Token: 0x0400E11E RID: 57630
		private string temporaryClientOnClickUsingPostBackEvent;

		// Token: 0x0400E11F RID: 57631
		private string clientOnClickPostBackConfirmation;

		// Token: 0x0400E120 RID: 57632
		private string m_contextualGroupCommand;

		// Token: 0x0400E121 RID: 57633
		private string m_tabCommand;

		// Token: 0x0400E122 RID: 57634
		private string m_groupCommand;

		// Token: 0x0400E123 RID: 57635
		private string m_command;

		// Token: 0x0400E124 RID: 57636
		private string m_commandValueId;

		// Token: 0x0400E125 RID: 57637
		private string m_ribbonImage16by16;

		// Token: 0x0400E126 RID: 57638
		private string m_ribbonImage32by32;

		// Token: 0x0400E127 RID: 57639
		private SPContext m_renderContext;

		// Token: 0x0400E128 RID: 57640
		private string m_idPrefix;

		// Token: 0x0400E129 RID: 57641
		private bool m_useShortId;

		// Token: 0x0400E12A RID: 57642
		private bool hasBeenInitialized;
	}
}
