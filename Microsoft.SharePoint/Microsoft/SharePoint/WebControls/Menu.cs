using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022EB RID: 8939
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Menu : WebControl, ICallbackEventHandler, IPreRenderOverride
	{
		// Token: 0x17006858 RID: 26712
		// (get) Token: 0x06015E5F RID: 89695 RVA: 0x00862109 File Offset: 0x00860309
		// (set) Token: 0x06015E60 RID: 89696 RVA: 0x00862111 File Offset: 0x00860311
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

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06015E61 RID: 89697 RVA: 0x0086211C File Offset: 0x0086031C
		// (remove) Token: 0x06015E62 RID: 89698 RVA: 0x00862154 File Offset: 0x00860354
		public event EventHandler<CallbackMenuGenerationEventArgs> CallbackMenuGeneration;

		// Token: 0x06015E63 RID: 89699 RVA: 0x00862189 File Offset: 0x00860389
		protected virtual void OnCallbackMenuGeneration(CallbackMenuGenerationEventArgs arguments)
		{
			if (this.CallbackMenuGeneration != null)
			{
				this.CallbackMenuGeneration(this, arguments);
			}
		}

		// Token: 0x17006859 RID: 26713
		// (get) Token: 0x06015E64 RID: 89700 RVA: 0x008621A0 File Offset: 0x008603A0
		public override string ClientID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!string.IsNullOrEmpty(this.ClientIdOverride))
				{
					return this.ClientIdOverride;
				}
				if (this.CallbackMenuGeneration == null && this.UseShortId)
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

		// Token: 0x1700685A RID: 26714
		// (get) Token: 0x06015E65 RID: 89701 RVA: 0x008621FD File Offset: 0x008603FD
		// (set) Token: 0x06015E66 RID: 89702 RVA: 0x00862205 File Offset: 0x00860405
		public string ClientIdOverride
		{
			get
			{
				return this.clientIdOverride;
			}
			set
			{
				this.clientIdOverride = value;
			}
		}

		// Token: 0x1700685B RID: 26715
		// (get) Token: 0x06015E67 RID: 89703 RVA: 0x0086220E File Offset: 0x0086040E
		// (set) Token: 0x06015E68 RID: 89704 RVA: 0x00862216 File Offset: 0x00860416
		public string GetMenuFromIdClientFunction
		{
			get
			{
				return this.getMenuFromIdClientFunction;
			}
			set
			{
				this.getMenuFromIdClientFunction = value;
			}
		}

		// Token: 0x1700685C RID: 26716
		// (get) Token: 0x06015E69 RID: 89705 RVA: 0x0086221F File Offset: 0x0086041F
		// (set) Token: 0x06015E6A RID: 89706 RVA: 0x00862227 File Offset: 0x00860427
		[Category("Appearance")]
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x1700685D RID: 26717
		// (get) Token: 0x06015E6B RID: 89707 RVA: 0x00862230 File Offset: 0x00860430
		// (set) Token: 0x06015E6C RID: 89708 RVA: 0x00862238 File Offset: 0x00860438
		[Category("Appearance")]
		[DefaultValue("")]
		public string TextCssClass
		{
			get
			{
				return this.textCssClass;
			}
			set
			{
				this.textCssClass = value;
			}
		}

		// Token: 0x1700685E RID: 26718
		// (get) Token: 0x06015E6D RID: 89709 RVA: 0x00862241 File Offset: 0x00860441
		// (set) Token: 0x06015E6E RID: 89710 RVA: 0x00862249 File Offset: 0x00860449
		[Category("Appearance")]
		[DefaultValue(ContentDirection.NotSet)]
		internal ContentDirection TextDirection
		{
			get
			{
				return this.m_textDirection;
			}
			set
			{
				this.m_textDirection = value;
			}
		}

		// Token: 0x1700685F RID: 26719
		// (get) Token: 0x06015E6F RID: 89711 RVA: 0x00862252 File Offset: 0x00860452
		// (set) Token: 0x06015E70 RID: 89712 RVA: 0x00862274 File Offset: 0x00860474
		[DefaultValue("")]
		[Category("Appearance")]
		public string HoverCellActiveCssClass
		{
			get
			{
				if (this.MenuFormat == MenuFormat.ArrowAlwaysVisibleWithAlternateHover)
				{
					return "ms-menu-althov-active " + this.hoverCellActiveCssClass;
				}
				return this.hoverCellActiveCssClass;
			}
			set
			{
				this.hoverCellActiveCssClass = value;
			}
		}

		// Token: 0x17006860 RID: 26720
		// (get) Token: 0x06015E71 RID: 89713 RVA: 0x0086227D File Offset: 0x0086047D
		// (set) Token: 0x06015E72 RID: 89714 RVA: 0x0086229F File Offset: 0x0086049F
		[DefaultValue("")]
		[Category("Appearance")]
		public string HoverCellInActiveCssClass
		{
			get
			{
				if (this.MenuFormat == MenuFormat.ArrowAlwaysVisibleWithAlternateHover)
				{
					return "ms-menu-althov " + this.hoverCellInActiveCssClass;
				}
				return this.hoverCellInActiveCssClass;
			}
			set
			{
				this.hoverCellInActiveCssClass = value;
				if (!string.IsNullOrEmpty(value))
				{
					this.m_useDivForMenu = true;
					return;
				}
				this.m_useDivForMenu = false;
			}
		}

		// Token: 0x17006861 RID: 26721
		// (get) Token: 0x06015E73 RID: 89715 RVA: 0x008622BF File Offset: 0x008604BF
		// (set) Token: 0x06015E74 RID: 89716 RVA: 0x008622C7 File Offset: 0x008604C7
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool UseDivForMenu
		{
			get
			{
				return this.m_useDivForMenu;
			}
			set
			{
				this.m_useDivForMenu = value;
			}
		}

		// Token: 0x17006862 RID: 26722
		// (get) Token: 0x06015E75 RID: 89717 RVA: 0x008622D0 File Offset: 0x008604D0
		// (set) Token: 0x06015E76 RID: 89718 RVA: 0x008622D8 File Offset: 0x008604D8
		[DefaultValue("")]
		[Category("Appearance")]
		public string PrefixHtml
		{
			get
			{
				return this.prefixHtml;
			}
			set
			{
				this.prefixHtml = value;
			}
		}

		// Token: 0x17006863 RID: 26723
		// (get) Token: 0x06015E77 RID: 89719 RVA: 0x008622E1 File Offset: 0x008604E1
		// (set) Token: 0x06015E78 RID: 89720 RVA: 0x008622E9 File Offset: 0x008604E9
		[Category("Appearance")]
		[DefaultValue("")]
		public string SuffixHtml
		{
			get
			{
				return this.suffixHtml;
			}
			set
			{
				this.suffixHtml = value;
			}
		}

		// Token: 0x17006864 RID: 26724
		// (get) Token: 0x06015E79 RID: 89721 RVA: 0x008622F2 File Offset: 0x008604F2
		// (set) Token: 0x06015E7A RID: 89722 RVA: 0x008622FA File Offset: 0x008604FA
		[DefaultValue("")]
		[Category("Appearance")]
		public string MenuNotVisibleHtml
		{
			get
			{
				return this.m_menuNotVisibleHtml;
			}
			set
			{
				this.m_menuNotVisibleHtml = value;
			}
		}

		// Token: 0x17006865 RID: 26725
		// (get) Token: 0x06015E7B RID: 89723 RVA: 0x00862303 File Offset: 0x00860503
		// (set) Token: 0x06015E7C RID: 89724 RVA: 0x0086230B File Offset: 0x0086050B
		[DefaultValue("")]
		[Category("Appearance")]
		public string ImageUrl
		{
			get
			{
				return this.m_imageUrl;
			}
			set
			{
				this.m_imageUrl = value;
			}
		}

		// Token: 0x17006866 RID: 26726
		// (get) Token: 0x06015E7D RID: 89725 RVA: 0x00862314 File Offset: 0x00860514
		// (set) Token: 0x06015E7E RID: 89726 RVA: 0x0086231C File Offset: 0x0086051C
		public string ImageSpanCssClass
		{
			get
			{
				return this.m_imageSpanCssClass;
			}
			set
			{
				this.m_imageSpanCssClass = value;
			}
		}

		// Token: 0x17006867 RID: 26727
		// (get) Token: 0x06015E7F RID: 89727 RVA: 0x00862325 File Offset: 0x00860525
		// (set) Token: 0x06015E80 RID: 89728 RVA: 0x0086232D File Offset: 0x0086052D
		[DefaultValue("")]
		[Category("Appearance")]
		public string RightImageUrl
		{
			get
			{
				return this.m_rightImageUrl;
			}
			set
			{
				this.m_rightImageUrl = value;
			}
		}

		// Token: 0x17006868 RID: 26728
		// (get) Token: 0x06015E81 RID: 89729 RVA: 0x00862336 File Offset: 0x00860536
		// (set) Token: 0x06015E82 RID: 89730 RVA: 0x0086233E File Offset: 0x0086053E
		public Unit ImageTextSpacing
		{
			get
			{
				return this.imageTextSpacing;
			}
			set
			{
				this.imageTextSpacing = value;
			}
		}

		// Token: 0x17006869 RID: 26729
		// (get) Token: 0x06015E83 RID: 89731 RVA: 0x00862347 File Offset: 0x00860547
		// (set) Token: 0x06015E84 RID: 89732 RVA: 0x0086234F File Offset: 0x0086054F
		public string ImageAlternativeText
		{
			get
			{
				return this.imageAlternativeText;
			}
			set
			{
				this.imageAlternativeText = value;
			}
		}

		// Token: 0x1700686A RID: 26730
		// (get) Token: 0x06015E85 RID: 89733 RVA: 0x00862358 File Offset: 0x00860558
		// (set) Token: 0x06015E86 RID: 89734 RVA: 0x00862360 File Offset: 0x00860560
		[Category("Appearance")]
		[DefaultValue("")]
		public string ArrowImageUrl
		{
			get
			{
				return this.arrowImageUrl;
			}
			set
			{
				this.arrowImageUrl = value;
			}
		}

		// Token: 0x1700686B RID: 26731
		// (get) Token: 0x06015E87 RID: 89735 RVA: 0x0086236C File Offset: 0x0086056C
		// (set) Token: 0x06015E88 RID: 89736 RVA: 0x00862395 File Offset: 0x00860595
		public int ArrowImageOffsetX
		{
			get
			{
				object obj = this.ViewState["ArrowImageOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_ArrowImageIsClustered = true;
				this.ViewState["ArrowImageOffsetX"] = value;
			}
		}

		// Token: 0x1700686C RID: 26732
		// (get) Token: 0x06015E89 RID: 89737 RVA: 0x008623B4 File Offset: 0x008605B4
		// (set) Token: 0x06015E8A RID: 89738 RVA: 0x008623DD File Offset: 0x008605DD
		public int ArrowImageOffsetY
		{
			get
			{
				object obj = this.ViewState["ArrowImageOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_ArrowImageIsClustered = true;
				this.ViewState["ArrowImageOffsetY"] = value;
			}
		}

		// Token: 0x1700686D RID: 26733
		// (get) Token: 0x06015E8B RID: 89739 RVA: 0x008623FC File Offset: 0x008605FC
		// (set) Token: 0x06015E8C RID: 89740 RVA: 0x00862425 File Offset: 0x00860625
		public int ArrowImageHeight
		{
			get
			{
				object obj = this.ViewState["ArrowImageHeight"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_ArrowImageIsClustered = true;
				this.ViewState["ArrowImageHeight"] = value;
			}
		}

		// Token: 0x1700686E RID: 26734
		// (get) Token: 0x06015E8D RID: 89741 RVA: 0x00862444 File Offset: 0x00860644
		// (set) Token: 0x06015E8E RID: 89742 RVA: 0x0086246D File Offset: 0x0086066D
		public int ArrowImageWidth
		{
			get
			{
				object obj = this.ViewState["ArrowImageWidth"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_ArrowImageIsClustered = true;
				this.ViewState["ArrowImageWidth"] = value;
			}
		}

		// Token: 0x1700686F RID: 26735
		// (get) Token: 0x06015E8F RID: 89743 RVA: 0x0086248C File Offset: 0x0086068C
		// (set) Token: 0x06015E90 RID: 89744 RVA: 0x00862494 File Offset: 0x00860694
		[Category("Appearance")]
		[DefaultValue("")]
		public string HoverArrowImageUrl
		{
			get
			{
				return this.hoverArrowImageUrl;
			}
			set
			{
				this.hoverArrowImageUrl = value;
			}
		}

		// Token: 0x17006870 RID: 26736
		// (get) Token: 0x06015E91 RID: 89745 RVA: 0x008624A0 File Offset: 0x008606A0
		// (set) Token: 0x06015E92 RID: 89746 RVA: 0x008624C9 File Offset: 0x008606C9
		public int HoverArrowImageOffsetX
		{
			get
			{
				object obj = this.ViewState["HoverArrowImageOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_HoverArrowImageIsClustered = true;
				this.ViewState["HoverArrowImageOffsetX"] = value;
			}
		}

		// Token: 0x17006871 RID: 26737
		// (get) Token: 0x06015E93 RID: 89747 RVA: 0x008624E8 File Offset: 0x008606E8
		// (set) Token: 0x06015E94 RID: 89748 RVA: 0x00862511 File Offset: 0x00860711
		public int HoverArrowImageOffsetY
		{
			get
			{
				object obj = this.ViewState["HoverArrowImageOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_HoverArrowImageIsClustered = true;
				this.ViewState["HoverArrowImageOffsetY"] = value;
			}
		}

		// Token: 0x17006872 RID: 26738
		// (get) Token: 0x06015E95 RID: 89749 RVA: 0x00862530 File Offset: 0x00860730
		// (set) Token: 0x06015E96 RID: 89750 RVA: 0x00862559 File Offset: 0x00860759
		public int HoverArrowImageHeight
		{
			get
			{
				object obj = this.ViewState["HoverArrowImageHeight"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_HoverArrowImageIsClustered = true;
				this.ViewState["HoverArrowImageHeight"] = value;
			}
		}

		// Token: 0x17006873 RID: 26739
		// (get) Token: 0x06015E97 RID: 89751 RVA: 0x00862578 File Offset: 0x00860778
		// (set) Token: 0x06015E98 RID: 89752 RVA: 0x008625A1 File Offset: 0x008607A1
		public int HoverArrowImageWidth
		{
			get
			{
				object obj = this.ViewState["HoverArrowImageWidth"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.m_HoverArrowImageIsClustered = true;
				this.ViewState["HoverArrowImageWidth"] = value;
			}
		}

		// Token: 0x17006874 RID: 26740
		// (get) Token: 0x06015E99 RID: 89753 RVA: 0x008625C0 File Offset: 0x008607C0
		// (set) Token: 0x06015E9A RID: 89754 RVA: 0x008625C8 File Offset: 0x008607C8
		[Category("Appearance")]
		[DefaultValue(MenuFormat.ArrowOnHover)]
		public MenuFormat MenuFormat
		{
			get
			{
				return this.menuFormat;
			}
			set
			{
				this.menuFormat = value;
			}
		}

		// Token: 0x17006875 RID: 26741
		// (get) Token: 0x06015E9B RID: 89755 RVA: 0x008625D1 File Offset: 0x008607D1
		// (set) Token: 0x06015E9C RID: 89756 RVA: 0x008625D9 File Offset: 0x008607D9
		[Category("Appearance")]
		[DefaultValue(MenuAlignment.Default)]
		public MenuAlignment MenuAlignment
		{
			get
			{
				return this.menuAlignment;
			}
			set
			{
				this.menuAlignment = value;
			}
		}

		// Token: 0x17006876 RID: 26742
		// (get) Token: 0x06015E9D RID: 89757 RVA: 0x008625E2 File Offset: 0x008607E2
		// (set) Token: 0x06015E9E RID: 89758 RVA: 0x008625EA File Offset: 0x008607EA
		public string AlignmentElementOverrideClientId
		{
			get
			{
				return this.alignmentElementOverrideClientId;
			}
			set
			{
				this.alignmentElementOverrideClientId = value;
			}
		}

		// Token: 0x17006877 RID: 26743
		// (get) Token: 0x06015E9F RID: 89759 RVA: 0x008625F3 File Offset: 0x008607F3
		private string AlignmentElementOverrideClientIdParameter
		{
			get
			{
				if (!string.IsNullOrEmpty(this.AlignmentElementOverrideClientId))
				{
					return ", '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.AlignmentElementOverrideClientId) + "'";
				}
				return ", null";
			}
		}

		// Token: 0x17006878 RID: 26744
		// (get) Token: 0x06015EA0 RID: 89760 RVA: 0x00862622 File Offset: 0x00860822
		private string MenuOpenDelayParameter
		{
			get
			{
				if (this.CallbackMenuGeneration != null)
				{
					return ", 300";
				}
				return ", 0";
			}
		}

		// Token: 0x17006879 RID: 26745
		// (get) Token: 0x06015EA1 RID: 89761 RVA: 0x00862638 File Offset: 0x00860838
		private string IsRightAligned
		{
			get
			{
				bool flag = false;
				switch (this.MenuAlignment)
				{
				case MenuAlignment.Default:
					switch (this.MenuFormat)
					{
					case MenuFormat.ArrowOnHover:
						flag = true;
						break;
					case MenuFormat.ArrowAlwaysVisible:
						flag = true;
						break;
					case MenuFormat.ArrowAlwaysVisibleDark:
						flag = true;
						break;
					case MenuFormat.ArrowSplitButton:
						flag = false;
						break;
					case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
						flag = true;
						break;
					}
					break;
				case MenuAlignment.Left:
					flag = false;
					break;
				case MenuAlignment.Right:
					flag = true;
					break;
				}
				if (flag)
				{
					return "true";
				}
				return "false";
			}
		}

		// Token: 0x1700687A RID: 26746
		// (get) Token: 0x06015EA2 RID: 89762 RVA: 0x008626AF File Offset: 0x008608AF
		// (set) Token: 0x06015EA3 RID: 89763 RVA: 0x008626B7 File Offset: 0x008608B7
		[Category("Behavior")]
		[DefaultValue("")]
		public override string ToolTip
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.toolTip;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.toolTip = value;
			}
		}

		// Token: 0x1700687B RID: 26747
		// (get) Token: 0x06015EA4 RID: 89764 RVA: 0x008626C0 File Offset: 0x008608C0
		// (set) Token: 0x06015EA5 RID: 89765 RVA: 0x008626C8 File Offset: 0x008608C8
		public string NavigateUrl
		{
			get
			{
				return this.navigateUrl;
			}
			set
			{
				this.navigateUrl = value;
			}
		}

		// Token: 0x1700687C RID: 26748
		// (get) Token: 0x06015EA6 RID: 89766 RVA: 0x008626D1 File Offset: 0x008608D1
		// (set) Token: 0x06015EA7 RID: 89767 RVA: 0x008626D9 File Offset: 0x008608D9
		public string ClientOnClickScript
		{
			get
			{
				return this.clientOnClickScript;
			}
			set
			{
				this.clientOnClickScript = value;
			}
		}

		// Token: 0x1700687D RID: 26749
		// (get) Token: 0x06015EA8 RID: 89768 RVA: 0x008626E2 File Offset: 0x008608E2
		// (set) Token: 0x06015EA9 RID: 89769 RVA: 0x008626EA File Offset: 0x008608EA
		public string ClientAlternativeOnClickScript
		{
			get
			{
				return this.clientAlternativeOnClickScript;
			}
			set
			{
				this.clientAlternativeOnClickScript = value;
			}
		}

		// Token: 0x1700687E RID: 26750
		// (get) Token: 0x06015EAA RID: 89770 RVA: 0x008626F3 File Offset: 0x008608F3
		// (set) Token: 0x06015EAB RID: 89771 RVA: 0x008626FB File Offset: 0x008608FB
		public bool EnableTreeViewClickToOpen
		{
			get
			{
				return this.enableTreeViewClickToOpen;
			}
			set
			{
				this.enableTreeViewClickToOpen = value;
			}
		}

		// Token: 0x1700687F RID: 26751
		// (get) Token: 0x06015EAC RID: 89772 RVA: 0x00862704 File Offset: 0x00860904
		// (set) Token: 0x06015EAD RID: 89773 RVA: 0x0086270C File Offset: 0x0086090C
		public bool SuppressBubbleIfPostback
		{
			get
			{
				return this.suppressBubbleIfPostback;
			}
			set
			{
				this.suppressBubbleIfPostback = value;
			}
		}

		// Token: 0x17006880 RID: 26752
		// (get) Token: 0x06015EAE RID: 89774 RVA: 0x00862715 File Offset: 0x00860915
		// (set) Token: 0x06015EAF RID: 89775 RVA: 0x0086271D File Offset: 0x0086091D
		public bool CancelOnclickEvent
		{
			get
			{
				return this.cancelOnclickEvent;
			}
			set
			{
				this.cancelOnclickEvent = value;
			}
		}

		// Token: 0x17006881 RID: 26753
		// (get) Token: 0x06015EB0 RID: 89776 RVA: 0x00862726 File Offset: 0x00860926
		// (set) Token: 0x06015EB1 RID: 89777 RVA: 0x0086272E File Offset: 0x0086092E
		public bool UseMaximumWidth
		{
			get
			{
				return this.useMaximumWidth;
			}
			set
			{
				this.useMaximumWidth = value;
			}
		}

		// Token: 0x17006882 RID: 26754
		// (get) Token: 0x06015EB2 RID: 89778 RVA: 0x00862738 File Offset: 0x00860938
		// (set) Token: 0x06015EB3 RID: 89779 RVA: 0x0086284B File Offset: 0x00860A4B
		public virtual string ClientOnClickPreMenuOpen
		{
			get
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.clientOnClickPreMenuOpen))
				{
					text += this.clientOnClickPreMenuOpen;
				}
				if (this.CallbackMenuGeneration != null)
				{
					text = text.TrimEnd(new char[0]);
					if (text.Length > 0)
					{
						char c = text[text.Length - 1];
						if (c != '}' && c != ';')
						{
							text += " ;";
						}
					}
					string text2 = this.CallbackArgument;
					string @string = SPResource.GetString("CallbackTimeout", new object[0]);
					string text3 = text;
					text = string.Concat(new string[]
					{
						text3,
						"MMU_CallbackPreMenuOpen('%TEMPLATECLIENTID%', '%MENUCLIENTID%', '",
						this.Page.ClientScript.GetCallbackEventReference(this, "'" + SPHttpUtility.HtmlEncode(text2) + "'", "MMU_CallbackHandler", "'__CALLBACKCONTEXT__'", "MMU_CallbackErrHandler", true).Replace("'", "\\'"),
						"', 60000, '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(@string),
						"', event); "
					});
				}
				return text;
			}
			set
			{
				this.clientOnClickPreMenuOpen = value;
			}
		}

		// Token: 0x17006883 RID: 26755
		// (get) Token: 0x06015EB4 RID: 89780 RVA: 0x00862854 File Offset: 0x00860A54
		// (set) Token: 0x06015EB5 RID: 89781 RVA: 0x0086285C File Offset: 0x00860A5C
		public string CallbackArgument
		{
			get
			{
				return this.callbackArgument;
			}
			set
			{
				this.callbackArgument = value;
			}
		}

		// Token: 0x17006884 RID: 26756
		// (get) Token: 0x06015EB6 RID: 89782 RVA: 0x00862865 File Offset: 0x00860A65
		// (set) Token: 0x06015EB7 RID: 89783 RVA: 0x0086286D File Offset: 0x00860A6D
		[Browsable(false)]
		public MenuTemplate Template
		{
			get
			{
				return this.template;
			}
			set
			{
				this.template = value;
			}
		}

		// Token: 0x17006885 RID: 26757
		// (get) Token: 0x06015EB8 RID: 89784 RVA: 0x00862876 File Offset: 0x00860A76
		// (set) Token: 0x06015EB9 RID: 89785 RVA: 0x0086289C File Offset: 0x00860A9C
		public string TemplateId
		{
			get
			{
				if (!this.hasBeenInitialized)
				{
					return this.temporaryTemplateId;
				}
				if (this.Template == null)
				{
					return null;
				}
				return this.Template.ClientID;
			}
			set
			{
				if (!this.hasBeenInitialized)
				{
					this.temporaryTemplateId = value;
					return;
				}
				Control control = Microsoft.SharePoint.WebControls.Menu.FindControlByWalking(this.namingContainerScope, value);
				if (control == null)
				{
					throw new ArgumentException(SPResource.GetString("ControlIdNotFound", new object[] { value }));
				}
				MenuTemplate menuTemplate = control as MenuTemplate;
				if (menuTemplate == null)
				{
					throw new ArgumentException(SPResource.GetString("ControlTypeIncorrect", new object[] { value, "MenuTemplate" }));
				}
				this.Template = menuTemplate;
			}
		}

		// Token: 0x17006886 RID: 26758
		// (get) Token: 0x06015EBA RID: 89786 RVA: 0x0086291A File Offset: 0x00860B1A
		public Collection<MenuItemTemplate> DisabledMenuItems
		{
			get
			{
				if (this.disabledMenuItems == null)
				{
					this.disabledMenuItems = new Collection<MenuItemTemplate>();
				}
				return this.disabledMenuItems;
			}
		}

		// Token: 0x17006887 RID: 26759
		// (get) Token: 0x06015EBB RID: 89787 RVA: 0x00862935 File Offset: 0x00860B35
		// (set) Token: 0x06015EBC RID: 89788 RVA: 0x00862951 File Offset: 0x00860B51
		public string DisabledMenuItemIds
		{
			get
			{
				if (!this.hasBeenInitialized)
				{
					return this.temporaryDisabledMenuItemIds;
				}
				return Microsoft.SharePoint.WebControls.Menu.ConcatenateMenuItemTemplateIds(this.DisabledMenuItems);
			}
			set
			{
				if (!this.hasBeenInitialized)
				{
					this.temporaryDisabledMenuItemIds = value;
					return;
				}
				Microsoft.SharePoint.WebControls.Menu.ParseControlIdsAsMenuItemTemplates(this.namingContainerScope, this.DisabledMenuItems, value);
			}
		}

		// Token: 0x17006888 RID: 26760
		// (get) Token: 0x06015EBD RID: 89789 RVA: 0x00862975 File Offset: 0x00860B75
		public Collection<MenuItemTemplate> HiddenMenuItems
		{
			get
			{
				if (this.hiddenMenuItems == null)
				{
					this.hiddenMenuItems = new Collection<MenuItemTemplate>();
				}
				return this.hiddenMenuItems;
			}
		}

		// Token: 0x17006889 RID: 26761
		// (get) Token: 0x06015EBE RID: 89790 RVA: 0x00862990 File Offset: 0x00860B90
		// (set) Token: 0x06015EBF RID: 89791 RVA: 0x008629AC File Offset: 0x00860BAC
		public string HiddenMenuItemIds
		{
			get
			{
				if (!this.hasBeenInitialized)
				{
					return this.temporaryHiddenMenuItemIds;
				}
				return Microsoft.SharePoint.WebControls.Menu.ConcatenateMenuItemTemplateIds(this.HiddenMenuItems);
			}
			set
			{
				if (!this.hasBeenInitialized)
				{
					this.temporaryHiddenMenuItemIds = value;
					return;
				}
				Microsoft.SharePoint.WebControls.Menu.ParseControlIdsAsMenuItemTemplates(this.namingContainerScope, this.HiddenMenuItems, value);
			}
		}

		// Token: 0x1700688A RID: 26762
		// (get) Token: 0x06015EC0 RID: 89792 RVA: 0x008629D0 File Offset: 0x00860BD0
		public Collection<MenuItemTemplate> CheckedMenuItems
		{
			get
			{
				if (this.checkedMenuItems == null)
				{
					this.checkedMenuItems = new Collection<MenuItemTemplate>();
				}
				return this.checkedMenuItems;
			}
		}

		// Token: 0x1700688B RID: 26763
		// (get) Token: 0x06015EC1 RID: 89793 RVA: 0x008629EB File Offset: 0x00860BEB
		// (set) Token: 0x06015EC2 RID: 89794 RVA: 0x00862A07 File Offset: 0x00860C07
		public string CheckedMenuItemIds
		{
			get
			{
				if (!this.hasBeenInitialized)
				{
					return this.temporaryCheckedMenuItemIds;
				}
				return Microsoft.SharePoint.WebControls.Menu.ConcatenateMenuItemTemplateIds(this.CheckedMenuItems);
			}
			set
			{
				if (!this.hasBeenInitialized)
				{
					this.temporaryCheckedMenuItemIds = value;
					return;
				}
				Microsoft.SharePoint.WebControls.Menu.ParseControlIdsAsMenuItemTemplates(this.namingContainerScope, this.CheckedMenuItems, value);
			}
		}

		// Token: 0x1700688C RID: 26764
		// (get) Token: 0x06015EC3 RID: 89795 RVA: 0x00862A2B File Offset: 0x00860C2B
		public Dictionary<string, string> TokenNamesAndValues
		{
			get
			{
				ULS.ShipAssertTag(943224628U, ULSCat.msoulscat_WSS_WebControls, this.tokenNamesAndValues != null, "The private member variable \"tokenNamesAndValues\" cannot be null.", new object[0]);
				return this.tokenNamesAndValues;
			}
		}

		// Token: 0x1700688D RID: 26765
		// (get) Token: 0x06015EC4 RID: 89796 RVA: 0x00862A59 File Offset: 0x00860C59
		public Dictionary<string, string> SystemTokenNamesAndValues
		{
			get
			{
				return this.systemTokenNamesAndValues;
			}
		}

		// Token: 0x1700688E RID: 26766
		// (get) Token: 0x06015EC5 RID: 89797 RVA: 0x00862A61 File Offset: 0x00860C61
		public bool SystemTokenNamesAndValuesInitialized
		{
			get
			{
				return this.systemTokenNamesAndValues != null;
			}
		}

		// Token: 0x1700688F RID: 26767
		// (get) Token: 0x06015EC6 RID: 89798 RVA: 0x00862A70 File Offset: 0x00860C70
		// (set) Token: 0x06015EC7 RID: 89799 RVA: 0x00862ABB File Offset: 0x00860CBB
		public string TokenValues
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				Microsoft.SharePoint.WebControls.Menu.AppendTokenNamesAndValues(stringBuilder, this.TokenNamesAndValues, this.SystemTokenNamesAndValues);
				if (this.SystemTokenNamesAndValuesInitialized)
				{
					Microsoft.SharePoint.WebControls.Menu.EnsureOnlyValidSystemTokenNames(this.SystemTokenNamesAndValues);
					Microsoft.SharePoint.WebControls.Menu.AppendTokenNamesAndValues(stringBuilder, this.SystemTokenNamesAndValues, null);
				}
				return stringBuilder.ToString();
			}
			set
			{
				Microsoft.SharePoint.WebControls.Menu.ParseNameValuePairs(this.TokenNamesAndValues, value);
			}
		}

		// Token: 0x06015EC8 RID: 89800 RVA: 0x00862ACC File Offset: 0x00860CCC
		public Menu()
		{
		}

		// Token: 0x06015EC9 RID: 89801 RVA: 0x00862C04 File Offset: 0x00860E04
		public Menu(string text)
		{
			this.Text = text;
		}

		// Token: 0x06015ECA RID: 89802 RVA: 0x00862D44 File Offset: 0x00860F44
		public Menu(string text, string navigateUrl)
		{
			this.Text = text;
			this.NavigateUrl = navigateUrl;
		}

		// Token: 0x06015ECB RID: 89803 RVA: 0x00862E8C File Offset: 0x0086108C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs eventArgs)
		{
			ULS.SendTraceTag(946824810U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "Menu::OnLoad() - Was called. ID=\"{0}\"", new object[] { this.ID });
			base.OnLoad(eventArgs);
			HtcMenuClientFiles.RegisterScript(this.Page);
			this.InitializeControlIds(this);
		}

		// Token: 0x06015ECC RID: 89804 RVA: 0x00862EDC File Offset: 0x008610DC
		public void InitializeControlIds(Control namingContainerScope)
		{
			this.hasBeenInitialized = true;
			this.namingContainerScope = namingContainerScope;
			if (this.temporaryTemplateId != null)
			{
				this.TemplateId = this.temporaryTemplateId;
				this.temporaryTemplateId = null;
			}
			if (this.temporaryDisabledMenuItemIds != null)
			{
				this.DisabledMenuItemIds = this.temporaryDisabledMenuItemIds;
				this.temporaryDisabledMenuItemIds = null;
			}
			if (this.temporaryHiddenMenuItemIds != null)
			{
				this.HiddenMenuItemIds = this.temporaryHiddenMenuItemIds;
				this.temporaryHiddenMenuItemIds = null;
			}
			if (this.temporaryCheckedMenuItemIds != null)
			{
				this.CheckedMenuItemIds = this.temporaryCheckedMenuItemIds;
				this.temporaryCheckedMenuItemIds = null;
			}
		}

		// Token: 0x17006890 RID: 26768
		// (get) Token: 0x06015ECD RID: 89805 RVA: 0x00862F64 File Offset: 0x00861164
		// (set) Token: 0x06015ECE RID: 89806 RVA: 0x00862FC4 File Offset: 0x008611C4
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return (this.Template == null || !this.PermissionTrimButton || (SPContext.Current != null && SPContext.Current.IsDesignTime) || this.HasVisibleMenuItems(this.Template.Controls) || this.CallbackMenuGeneration != null || !string.IsNullOrEmpty(this.ClientAlternativeOnClickScript)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006891 RID: 26769
		// (get) Token: 0x06015ECF RID: 89807 RVA: 0x00862FCD File Offset: 0x008611CD
		// (set) Token: 0x06015ED0 RID: 89808 RVA: 0x00862FD5 File Offset: 0x008611D5
		public bool PermissionTrimButton
		{
			get
			{
				return this.securityTrimButton;
			}
			set
			{
				this.securityTrimButton = value;
			}
		}

		// Token: 0x06015ED1 RID: 89809 RVA: 0x00862FE0 File Offset: 0x008611E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			ULS.SendTraceTag(946824811U, ULSCat.msoulscat_WSS_SPDataSource, ULSTraceLevel.Verbose, "Menu::Render() - Was called. ID=\"{0}\"", new object[] { this.ID });
			if (!this.Visible)
			{
				output.Write(this.MenuNotVisibleHtml);
				return;
			}
			this.systemTokenNamesAndValues = new Dictionary<string, string>();
			this.systemTokenNamesAndValues.Add("MENUCLIENTID", this.ClientID);
			if (this.Template == null && SPContext.Current != null && !SPContext.Current.IsDesignTime)
			{
				ULS.SendTraceTag(943224629U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Rendering menu control with id={0}, Text=\"{1}\"", new object[] { this.ID, this.Text });
				throw new SPException(SPResource.GetString("TemplatePropertyMustBeInitialized", new object[0]));
			}
			if (this.Template != null)
			{
				this.systemTokenNamesAndValues.Add("TEMPLATECLIENTID", this.Template.ClientID);
			}
			ULS.SendTraceTag(943224630U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Rendering menu control with id={0}, Text=\"{1}\"", new object[] { this.ID, this.Text });
			output.Write(this.PrefixHtml);
			output.Write(this.PreLinkHtml);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("<a class=\"ms-menu-a\" id=\"");
			}
			else
			{
				output.Write("<a class=\"ms-core-menu-root");
				if (!string.IsNullOrEmpty(this.TextCssClass))
				{
					output.Write(" ");
					output.Write(SPHttpUtility.HtmlEncode(this.TextCssClass));
				}
				output.Write("\" id=\"");
			}
			output.Write(this.ClientID);
			output.Write('"');
			if (!string.IsNullOrEmpty(this.AccessKey))
			{
				output.Write(" accesskey=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(this.AccessKey));
				output.Write('"');
			}
			if (!string.IsNullOrEmpty(this.NavigateUrl) && this.MenuFormat == MenuFormat.ArrowOnHover)
			{
				output.Write(" href=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(this.NavigateUrl));
				output.Write('"');
			}
			else
			{
				if (this.MenuFormat != MenuFormat.ArrowSplitButton)
				{
					output.Write(" href=\"javascript:;\"");
				}
				if (this.MenuFormat == MenuFormat.ArrowSplitButton)
				{
					output.Write(" onclick=\"javascript:return false;\"");
				}
			}
			if (!string.IsNullOrEmpty(this.ToolTip))
			{
				output.Write(" title=\"");
				output.Write(SPHttpUtility.HtmlEncode(this.ToolTip));
				output.Write('"');
			}
			if (SPUtility.IsCompatibilityLevel15Up && this.TextDirection != ContentDirection.NotSet)
			{
				if (this.TextDirection == ContentDirection.LeftToRight)
				{
					output.Write(" dir=\"ltr\"");
				}
				else if (this.TextDirection == ContentDirection.RightToLeft)
				{
					output.Write(" dir=\"rtl\"");
				}
			}
			output.Write(this.LinkExtraAttributes);
			output.Write('>');
			if (!string.IsNullOrEmpty(this.ImageUrl))
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					output.Write("<img border=\"0\" align=\"absmiddle\" src=\"");
				}
				else
				{
					output.Write("<span");
					if (!string.IsNullOrEmpty(this.m_imageSpanCssClass))
					{
						output.Write(" class=\"");
						output.Write(this.m_imageSpanCssClass);
						output.Write("\"");
					}
					output.Write(">");
					output.Write("<img class=\"ms-core-menu-buttonIcon\" src=\"");
				}
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(this.ImageUrl));
				output.Write("\"");
				Unit unit = this.ImageTextSpacing;
				if (!this.ImageTextSpacing.IsEmpty)
				{
					output.Write(" style=\"margin-");
					output.Write(SPResource.GetString("AlignRight", new object[0]));
					output.Write(": ");
					output.Write(this.ImageTextSpacing.ToString());
					output.Write("\"");
				}
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.ImageAlternativeText))
				{
					text = SPHttpUtility.HtmlEncode(this.ImageAlternativeText);
				}
				output.Write(" alt=\"");
				output.Write(text);
				output.Write("\" title=\"");
				output.Write(text);
				output.Write("\" />");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					output.Write("</span>");
				}
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("<span");
				if (this.TextDirection != ContentDirection.NotSet)
				{
					if (this.TextDirection == ContentDirection.LeftToRight)
					{
						output.Write(" dir=\"ltr\"");
					}
					else if (this.TextDirection == ContentDirection.RightToLeft)
					{
						output.Write(" dir=\"rtl\"");
					}
				}
				if (!string.IsNullOrEmpty(this.TextCssClass))
				{
					output.Write(" class=\"");
					output.Write(SPHttpUtility.HtmlEncode(this.TextCssClass));
					output.Write("\"");
				}
				output.Write(">");
			}
			if (this.HasControls())
			{
				using (IEnumerator enumerator = this.Controls.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Control control = (Control)obj;
						control.RenderControl(output);
					}
					goto IL_04E4;
				}
			}
			output.Write(SPHttpUtility.HtmlEncode(this.Text));
			IL_04E4:
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("</span>");
			}
			if (!string.IsNullOrEmpty(this.RightImageUrl))
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					output.Write("<img border=\"0\" align=\"absmiddle\" src=\"");
				}
				else
				{
					output.Write("<img src=\"");
				}
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(this.RightImageUrl));
				output.Write("\"");
				Unit unit2 = this.ImageTextSpacing;
				if (!this.ImageTextSpacing.IsEmpty)
				{
					output.Write(" style=\"margin-");
					output.Write(SPResource.GetString("AlignLeft", new object[0]));
					output.Write(": ");
					output.Write(this.ImageTextSpacing.ToString());
					output.Write("\"");
				}
				output.Write(" alt=\"\"/>");
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" style='border:0px' alt=\"");
			}
			else
			{
				output.Write("<span class='ms-accessible'>");
			}
			string text2;
			if (SPContext.Current != null)
			{
				text2 = SPContext.Current.OpenMenuKeyAccessibleString;
			}
			else
			{
				text2 = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,OpenMenuKeyAccessible;", null, (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			}
			output.Write(text2);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.Write("\"/></a>");
			}
			else
			{
				output.Write("</span></a>");
			}
			output.Write(this.PostLinkHtml);
			output.Write(this.SuffixHtml);
		}

		// Token: 0x06015ED2 RID: 89810 RVA: 0x00863654 File Offset: 0x00861854
		private bool HasVisibleMenuItems(ControlCollection controls)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				if (!(control is LiteralControl) && control.Visible)
				{
					if (control is MenuItemTemplate || control is SubMenuTemplate)
					{
						if (control.Visible)
						{
							return true;
						}
					}
					else if (this.HasVisibleMenuItems(control.Controls))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17006892 RID: 26770
		// (get) Token: 0x06015ED3 RID: 89811 RVA: 0x008636E4 File Offset: 0x008618E4
		public string PreLinkHtml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				switch (this.MenuFormat)
				{
				case MenuFormat.ArrowOnHover:
					stringBuilder.Append("<table height=\"100%\" cellspacing=\"0\" class=\"ms-unselectedtitle\" id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_t\" foa=\"");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" onmouseover=\"MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"ms-selectedtitle\" hoverinactive=\"ms-unselectedtitle\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" menuformat=\"");
					stringBuilder.Append(this.MenuFormat.ToString());
					stringBuilder.Append("\" ");
					if (!string.IsNullOrEmpty(this.ToolTip))
					{
						stringBuilder.Append(" downArrowTitle=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.ToolTip));
						stringBuilder.Append('"');
					}
					stringBuilder.Append("><tr><td");
					if (this.UseMaximumWidth)
					{
						stringBuilder.Append(" width=\"100%\"");
					}
					stringBuilder.Append(" class=\"ms-vb\">");
					break;
				case MenuFormat.ArrowAlwaysVisible:
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						if (this.m_useDivForMenu)
						{
							stringBuilder.Append("<div ");
						}
						else
						{
							stringBuilder.Append("<span ");
						}
						stringBuilder.Append(" id=\"");
						stringBuilder.Append(this.ClientID);
						stringBuilder.Append("_t\" class=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
						if (!string.IsNullOrEmpty(this.ToolTip))
						{
							stringBuilder.Append("\" title=\"");
							stringBuilder.Append(HttpUtility.HtmlAttributeEncode(this.ToolTip));
						}
						stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellActiveCssClass));
						stringBuilder.Append("\" hoverinactive=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
						stringBuilder.Append("\" onclick=\"");
						this.AppendMenuOpenClientScript(stringBuilder, false);
						stringBuilder.Append("\" foa=\"");
						stringBuilder.Append(this.GetMenuFromIdClientFunction);
						stringBuilder.Append("('");
						stringBuilder.Append(this.ClientID);
						stringBuilder.Append("')");
						stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" style=\"white-space:nowrap\">");
					}
					else
					{
						stringBuilder.Append("<span id=\"");
						stringBuilder.Append(this.ClientID);
						stringBuilder.Append("_t\" class=\"ms-core-menu-button ");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
						stringBuilder.Append("\"");
						if (!string.IsNullOrEmpty(this.ToolTip))
						{
							stringBuilder.Append(" title=\"");
							stringBuilder.Append(HttpUtility.HtmlAttributeEncode(this.ToolTip));
							stringBuilder.Append("\"");
						}
						stringBuilder.Append(" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"ms-core-menu-button ");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellActiveCssClass));
						stringBuilder.Append("\" hoverinactive=\"ms-core-menu-button ");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
						stringBuilder.Append("\" onclick=\"");
						this.AppendMenuOpenClientScript(stringBuilder, false);
						stringBuilder.Append("\" foa=\"");
						stringBuilder.Append(this.GetMenuFromIdClientFunction);
						stringBuilder.Append("('");
						stringBuilder.Append(this.ClientID);
						stringBuilder.Append("')");
						stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\">");
					}
					break;
				case MenuFormat.ArrowAlwaysVisibleDark:
					stringBuilder.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"ms-viewselector\" id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_t\" foa=\"");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"><tr><td style=\"white-space:nowrap\" class=\"ms-viewselectortext\">");
					break;
				case MenuFormat.ArrowSplitButton:
					stringBuilder.Append("<table height=\"100%\" cellspacing=\"0\" id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_t\" foa=\"");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" class=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this.rows[0].cells[1]);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellActiveCssClass));
					stringBuilder.Append("\" hoverinactive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					stringBuilder.Append("\"");
					if (!string.IsNullOrEmpty(this.ToolTip))
					{
						stringBuilder.Append(" downArrowTitle=\"");
						stringBuilder.Append(HttpUtility.HtmlEncode(this.ToolTip));
						stringBuilder.Append('"');
					}
					stringBuilder.Append("><tr><td");
					if (this.UseMaximumWidth)
					{
						stringBuilder.Append(" width=\"100%\"");
					}
					stringBuilder.Append(" valign=\"middle\" class=\"ms-splitbuttontext\" onclick=\"" + HttpUtility.HtmlEncode(this.ClientOnClickScript) + "\">");
					break;
				case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
					if (this.m_useDivForMenu)
					{
						stringBuilder.Append("<div ");
					}
					else
					{
						stringBuilder.Append("<span ");
					}
					stringBuilder.Append(" id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_t\" class=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					if (!string.IsNullOrEmpty(this.ToolTip))
					{
						stringBuilder.Append("\" title=\"");
						stringBuilder.Append(HttpUtility.HtmlAttributeEncode(this.ToolTip));
					}
					stringBuilder.Append("\" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellActiveCssClass));
					stringBuilder.Append("\" hoverinactive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					stringBuilder.Append("\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" foa=\"");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" style=\"white-space:nowrap\" data-accessibility-nocheck=\"true\">");
					break;
				case MenuFormat.NoArrow:
					stringBuilder.Append("<span id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_t\" class=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					stringBuilder.Append("\"");
					if (!string.IsNullOrEmpty(this.ToolTip))
					{
						stringBuilder.Append(" title=\"");
						stringBuilder.Append(HttpUtility.HtmlAttributeEncode(this.ToolTip));
						stringBuilder.Append("\"");
					}
					stringBuilder.Append(" onmouseover=\"MMU_PopMenuIfShowing(this);MMU_EcbTableMouseOverOut(this, true)\" hoveractive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellActiveCssClass));
					stringBuilder.Append("\" hoverinactive=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.HoverCellInActiveCssClass));
					stringBuilder.Append("\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" foa=\"");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("')");
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" data-accessibility-nocheck=\"true\">");
					break;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006893 RID: 26771
		// (get) Token: 0x06015ED4 RID: 89812 RVA: 0x00863E60 File Offset: 0x00862060
		public string LinkExtraAttributes
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID);
				string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.TemplateId);
				switch (this.MenuFormat)
				{
				case MenuFormat.ArrowOnHover:
					if (this.EnableTreeViewClickToOpen)
					{
						stringBuilder.Append(" onclick=\"byid('");
						stringBuilder.Append(text);
						stringBuilder.Append("_t').click()\"");
					}
					else if (!string.IsNullOrEmpty(this.NavigateUrl))
					{
						stringBuilder.Append(" onclick=\"event.cancelBubble=true\"");
					}
					stringBuilder.Append(" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'),this,true);\" onkeydown=\"return MMU_HandleArrowOnHoverKeyDown(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'),byid('");
					stringBuilder.Append(text);
					stringBuilder.Append("_t'),event);\" ");
					break;
				case MenuFormat.ArrowAlwaysVisible:
				case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						stringBuilder.Append(" style=\"cursor:");
						stringBuilder.Append(Utility.GetPointerCursor(this.Context));
						stringBuilder.Append(";white-space:nowrap;\"");
					}
					stringBuilder.Append(" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'), this, true);\" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'), ");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(text);
					stringBuilder.Append("'), event);\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"");
					break;
				case MenuFormat.ArrowAlwaysVisibleDark:
					stringBuilder.Append(" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'), ");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(text);
					stringBuilder.Append("'));\" onclick=\"");
					this.AppendMenuOpenClientScript(stringBuilder, false);
					stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\"");
					break;
				case MenuFormat.ArrowSplitButton:
					stringBuilder.Append(" style=\"cursor:");
					stringBuilder.Append(Utility.GetPointerCursor(this.Context));
					stringBuilder.Append(";white-space:nowrap;\" onfocus=\"MMU_EcbLinkOnFocusBlur(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'),this,true);\" onkeydown=\"return MMU_HandleArrowSplitButtonKeyDown(event,'");
					stringBuilder.Append(text2);
					stringBuilder.Append("',byid('");
					stringBuilder.Append(text);
					stringBuilder.Append("_ti'),this);\" ");
					stringBuilder.Append("href = \"javascript:;\"");
					break;
				case MenuFormat.NoArrow:
					stringBuilder.Append(" onkeydown=\"MMU_EcbLinkOnKeyDown(byid('");
					stringBuilder.Append(text2);
					stringBuilder.Append("'), ");
					stringBuilder.Append(this.GetMenuFromIdClientFunction);
					stringBuilder.Append("('");
					stringBuilder.Append(text);
					stringBuilder.Append("'));\"");
					break;
				}
				this.AppendAttributeIfValueExists(stringBuilder, "menuitemsdisabled", this.DisabledMenuItemIds);
				this.AppendAttributeIfValueExists(stringBuilder, "menuitemshidden", this.HiddenMenuItemIds);
				this.AppendAttributeIfValueExists(stringBuilder, "menuitemschecked", this.CheckedMenuItemIds);
				this.AppendAttributeIfValueExists(stringBuilder, "menutokenvalues", this.TokenValues);
				if (this.SuppressBubbleIfPostback)
				{
					stringBuilder.Append(" suppressbubbleifpostback=\"1\"");
				}
				stringBuilder.Append(" serverclientid=\"");
				stringBuilder.Append(this.ClientID);
				stringBuilder.Append("\"");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006894 RID: 26772
		// (get) Token: 0x06015ED5 RID: 89813 RVA: 0x008641A8 File Offset: 0x008623A8
		public Dictionary<string, string> LinkExtraAttributesDictionary
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				StringReader stringReader = new StringReader("<tag " + this.LinkExtraAttributes + " />");
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				while (xmlTextReader.Read())
				{
					ULS.ShipAssertTag(943224631U, ULSCat.msoulscat_WSS_WebControls, xmlTextReader.HasAttributes, "Invalid attribute list. It must have at least one attribute.", new object[0]);
					while (xmlTextReader.MoveToNextAttribute())
					{
						dictionary.Add(xmlTextReader.Name, xmlTextReader.Value);
					}
				}
				return dictionary;
			}
		}

		// Token: 0x17006895 RID: 26773
		// (get) Token: 0x06015ED6 RID: 89814 RVA: 0x00864224 File Offset: 0x00862424
		public string PostLinkHtml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				switch (this.MenuFormat)
				{
				case MenuFormat.ArrowOnHover:
					stringBuilder.Append("</td>");
					stringBuilder.Append("<td class=\"ms-menuimagecell\" style=\"visibility:hidden\" id=\"");
					stringBuilder.Append(this.ClientID);
					stringBuilder.Append("_ti\">");
					stringBuilder.Append(this.ArrowImageHtml);
					stringBuilder.Append("</td>");
					stringBuilder.Append("</tr></table>");
					break;
				case MenuFormat.ArrowAlwaysVisible:
				case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
					stringBuilder.Append(this.ArrowImageHtml);
					if (!SPUtility.IsCompatibilityLevel15Up && this.m_useDivForMenu)
					{
						stringBuilder.Append("</div>");
					}
					else
					{
						stringBuilder.Append("</span>");
					}
					break;
				case MenuFormat.ArrowAlwaysVisibleDark:
					stringBuilder.Append("</td><td style=\"white-space:nowrap\" align=\"right\">");
					stringBuilder.Append(this.ArrowImageHtml);
					stringBuilder.Append("</td></tr></table>");
					break;
				case MenuFormat.ArrowSplitButton:
					stringBuilder.Append("</td>");
					if (this.HasVisibleMenuItems(this.Template.Controls) || this.CallbackMenuGeneration != null || !string.IsNullOrEmpty(this.ClientAlternativeOnClickScript))
					{
						stringBuilder.Append("<td class=\"ms-splitbuttondropdown\" onclick=\"");
						this.AppendMenuOpenClientScript(stringBuilder, false);
						stringBuilder.Append("\" oncontextmenu=\"ClkElmt(this); return false;\" id=\"");
						stringBuilder.Append(this.ClientID);
						stringBuilder.Append("_ti\">");
						stringBuilder.Append(this.ArrowImageHtml);
						stringBuilder.Append("</td>");
					}
					stringBuilder.Append("</tr></table>");
					break;
				case MenuFormat.NoArrow:
					stringBuilder.Append("</span>");
					break;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06015ED7 RID: 89815 RVA: 0x008643C8 File Offset: 0x008625C8
		private void AppendMenuOpenClientScript(StringBuilder builder, bool menuLinkElementIsParent)
		{
			string text = this.ClientOnClickPreMenuOpen;
			if (!string.IsNullOrEmpty(text))
			{
				builder.Append(SPEncode.HtmlEncode(Microsoft.SharePoint.WebControls.Menu.ReplaceNamesWithValues(text, this.TokenNamesAndValues, this.SystemTokenNamesAndValues)));
			}
			string text2 = this.ClientAlternativeOnClickScript;
			if (!string.IsNullOrEmpty(this.ClientAlternativeOnClickScript))
			{
				builder.Append(SPEncode.HtmlEncode(text2));
				return;
			}
			builder.Append(" CoreInvoke('MMU_Open',byid('");
			builder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.TemplateId));
			builder.Append("'), ");
			builder.Append(this.GetMenuFromIdClientFunction);
			builder.Append("('");
			builder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID));
			builder.Append("')");
			if (menuLinkElementIsParent)
			{
				builder.Append(".parentNode");
			}
			builder.Append(",event,");
			builder.Append(this.IsRightAligned);
			builder.Append(this.AlignmentElementOverrideClientIdParameter);
			builder.Append(this.MenuOpenDelayParameter);
			builder.Append(");");
			if (this.CancelOnclickEvent)
			{
				builder.Append(" return false;");
			}
		}

		// Token: 0x17006896 RID: 26774
		// (get) Token: 0x06015ED8 RID: 89816 RVA: 0x008644E8 File Offset: 0x008626E8
		public string ArrowImageHtml
		{
			get
			{
				string text = "";
				if (string.IsNullOrEmpty(this.ArrowImageUrl))
				{
					return text;
				}
				Image image = null;
				string text2 = "";
				bool flag = false;
				string @string = SPResource.GetString("OpenMenu", new object[0]);
				Image image2;
				if (this.m_ArrowImageIsClustered)
				{
					image2 = new ClusteredImage
					{
						OffsetX = this.ArrowImageOffsetX,
						OffsetY = this.ArrowImageOffsetY,
						Height = this.ArrowImageHeight,
						Width = this.ArrowImageWidth
					};
				}
				else
				{
					image2 = new Image();
				}
				image2.AlternateText = HttpUtility.HtmlAttributeEncode(@string);
				image2.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.ArrowImageUrl);
				switch (this.MenuFormat)
				{
				case MenuFormat.ArrowOnHover:
					image2.Width = 13;
					break;
				case MenuFormat.ArrowAlwaysVisible:
				case MenuFormat.ArrowAlwaysVisibleDark:
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						text2 = "ms-viewselector-arrow";
					}
					else
					{
						text2 = "ms-core-menu-arrow";
					}
					break;
				case MenuFormat.ArrowSplitButton:
					if (!string.IsNullOrEmpty(this.NavigateUrl))
					{
						image2.TabIndex = 0;
					}
					break;
				case MenuFormat.ArrowAlwaysVisibleWithAlternateHover:
				{
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						text2 = "ms-viewselector-arrow ms-menu-stdarw";
					}
					else
					{
						text2 = "ms-viewselector-arrow ms-menu-stdarw ms-core-menu-arrow";
					}
					flag = true;
					string text3;
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						text3 = "ms-viewselector-arrow ms-menu-hovarw";
					}
					else
					{
						text3 = "ms-core-menu-arrow ms-viewselector-arrow ms-menu-hovarw";
					}
					if (this.m_HoverArrowImageIsClustered)
					{
						image = new ClusteredImage
						{
							OffsetX = this.HoverArrowImageOffsetX,
							OffsetY = this.HoverArrowImageOffsetY,
							Height = this.HoverArrowImageHeight,
							Width = this.HoverArrowImageWidth,
							ClassName = text3
						};
					}
					else
					{
						image = new Image();
						image.CssClass = text3;
					}
					image.AlternateText = HttpUtility.HtmlAttributeEncode(@string);
					image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.HoverArrowImageUrl);
					break;
				}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					if (this.m_ArrowImageIsClustered)
					{
						((ClusteredImage)image2).ClassName = text2;
					}
					else
					{
						image2.CssClass = text2;
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
				{
					using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter))
					{
						image2.RenderControl(htmlTextWriter);
						if (flag)
						{
							image.RenderControl(htmlTextWriter);
						}
						text = stringBuilder.ToString();
					}
				}
				return text;
			}
		}

		// Token: 0x06015ED9 RID: 89817 RVA: 0x00864768 File Offset: 0x00862968
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.callbackEventArgument = eventArgument;
			ULS.SendTraceTag(959473968U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.RaiseCallbackEvent() - was called, eventArgument = \"{0}\"", new object[] { (eventArgument == null) ? string.Empty : eventArgument });
		}

		// Token: 0x06015EDA RID: 89818 RVA: 0x008647A8 File Offset: 0x008629A8
		public string GetCallbackResult()
		{
			return this.GenerateCallbackResultInternal();
		}

		// Token: 0x06015EDB RID: 89819 RVA: 0x008647B0 File Offset: 0x008629B0
		protected virtual string GenerateCallbackResultInternal()
		{
			ULS.SendTraceTag(959473969U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.GenerateCallbackResultInternal() - was called, this.callbackEventArgument = \"{0}\"", new object[] { (this.callbackEventArgument == null) ? string.Empty : this.callbackEventArgument });
			SPControl.PreRenderControlTree(this.Page);
			MenuTemplate menuTemplate = new MenuTemplate();
			CallbackMenuGenerationEventArgs e = new CallbackMenuGenerationEventArgs(menuTemplate, this.callbackEventArgument);
			this.OnCallbackMenuGeneration(e);
			this.Controls.Add(menuTemplate);
			StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			menuTemplate.RenderChildrenOnly = true;
			menuTemplate.RenderControl(htmlTextWriter);
			string text = string.Empty;
			text = text + this.DisabledMenuItemIds.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded) + Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString;
			text = text + this.HiddenMenuItemIds.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded) + Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString;
			text = text + this.CheckedMenuItemIds.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded) + Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString;
			text = text + this.TokenValues.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded) + Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString;
			text += stringWriter.ToString().Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded);
			ULS.SendTraceTag(959473970U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Menu.GenerateCallbackResultInternal() - results.Length = {0}", new object[] { text.Length.ToString(CultureInfo.InvariantCulture) });
			return text;
		}

		// Token: 0x06015EDC RID: 89820 RVA: 0x00864938 File Offset: 0x00862B38
		public void OnPreRenderOverride(EventArgs arguments)
		{
			this.OnPreRender(arguments);
		}

		// Token: 0x06015EDD RID: 89821 RVA: 0x00864944 File Offset: 0x00862B44
		public static bool IsValidSystemTokenName(string tokenName)
		{
			if (tokenName == null)
			{
				throw new ArgumentNullException("tokenName");
			}
			foreach (string text in Microsoft.SharePoint.WebControls.Menu.SystemTokenNames)
			{
				if (text.ToLowerInvariant() == tokenName.ToLowerInvariant())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06015EDE RID: 89822 RVA: 0x00864994 File Offset: 0x00862B94
		public static void EnsureOnlyValidSystemTokenNames(Dictionary<string, string> namesAndValues)
		{
			if (namesAndValues == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> keyValuePair in namesAndValues)
			{
				if (!Microsoft.SharePoint.WebControls.Menu.IsValidSystemTokenName(keyValuePair.Key))
				{
					throw new SPException(SPResource.GetString("InvalidSystemTokenNameEncountered", new object[0]));
				}
			}
		}

		// Token: 0x06015EDF RID: 89823 RVA: 0x00864A04 File Offset: 0x00862C04
		private static string ConcatenateMenuItemTemplateIds(Collection<MenuItemTemplate> listMenuItemTemplates)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (MenuItemTemplate menuItemTemplate in listMenuItemTemplates)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiter);
				}
				stringBuilder.Append(Microsoft.SharePoint.WebControls.Menu.EncodeClientTokenValue(menuItemTemplate.ClientID));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06015EE0 RID: 89824 RVA: 0x00864A78 File Offset: 0x00862C78
		private static void ParseControlIdsAsMenuItemTemplates(Control scope, Collection<MenuItemTemplate> listMenuItemTemplates, string controlIds)
		{
			listMenuItemTemplates.Clear();
			string[] array = controlIds.Split(new char[] { Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiter });
			foreach (string text in array)
			{
				string text2 = Microsoft.SharePoint.WebControls.Menu.DecodeClientTokenValue(text.Trim());
				Control control = Microsoft.SharePoint.WebControls.Menu.FindControlByWalking(scope, text2);
				if (control == null)
				{
					throw new ArgumentException("A control with the specified ID could not be found within the scope of the current naming container: " + text2);
				}
				MenuItemTemplate menuItemTemplate = control as MenuItemTemplate;
				if (menuItemTemplate == null)
				{
					throw new ArgumentException("A control with the specified ID is not of the type MenuItemTemplate: " + text2);
				}
				listMenuItemTemplates.Add(menuItemTemplate);
			}
		}

		// Token: 0x06015EE1 RID: 89825 RVA: 0x00864B10 File Offset: 0x00862D10
		internal static void AppendTokenNamesAndValues(StringBuilder builder, Dictionary<string, string> namesAndValues, Dictionary<string, string> systemNamesAndValues)
		{
			if (systemNamesAndValues != null)
			{
				Microsoft.SharePoint.WebControls.Menu.EnsureOnlyValidSystemTokenNames(systemNamesAndValues);
			}
			foreach (KeyValuePair<string, string> keyValuePair in namesAndValues)
			{
				if (systemNamesAndValues == null || !systemNamesAndValues.ContainsKey(keyValuePair.Key))
				{
					if (builder.Length > 0)
					{
						builder.Append(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiter);
					}
					builder.Append(keyValuePair.Key);
					builder.Append('=');
					if (keyValuePair.Value != null)
					{
						builder.Append(Microsoft.SharePoint.WebControls.Menu.EncodeClientTokenValue(keyValuePair.Value));
					}
				}
			}
		}

		// Token: 0x06015EE2 RID: 89826 RVA: 0x00864BBC File Offset: 0x00862DBC
		internal static string ReplaceNamesWithValues(string value, Dictionary<string, string> nameValuePairs, Dictionary<string, string> systemNameValuePairs)
		{
			string text = value;
			foreach (KeyValuePair<string, string> keyValuePair in nameValuePairs)
			{
				text = text.Replace(Microsoft.SharePoint.WebControls.Menu.TokenWrapperAsString + keyValuePair.Key + Microsoft.SharePoint.WebControls.Menu.TokenWrapperAsString, keyValuePair.Value);
			}
			Microsoft.SharePoint.WebControls.Menu.EnsureOnlyValidSystemTokenNames(systemNameValuePairs);
			if (systemNameValuePairs != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair2 in systemNameValuePairs)
				{
					text = text.Replace(Microsoft.SharePoint.WebControls.Menu.TokenWrapperAsString + keyValuePair2.Key + Microsoft.SharePoint.WebControls.Menu.TokenWrapperAsString, keyValuePair2.Value);
				}
			}
			return text;
		}

		// Token: 0x06015EE3 RID: 89827 RVA: 0x00864C90 File Offset: 0x00862E90
		internal static void ParseNameValuePairs(Dictionary<string, string> tokenNamesAndValues, string nameValuePairs)
		{
			tokenNamesAndValues.Clear();
			string[] array = nameValuePairs.Split(new char[] { Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiter });
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = null;
					string text3 = Microsoft.SharePoint.WebControls.Menu.SplitTwoWithOneRequired(text, '=', ref text2);
					if (string.IsNullOrEmpty(text3))
					{
						throw new ArgumentException("A name/value pair in the specified list is not formatted correctly: " + text);
					}
					if (!Microsoft.SharePoint.WebControls.Menu.IsValidSystemTokenName(text3))
					{
						tokenNamesAndValues.Add(text3, Microsoft.SharePoint.WebControls.Menu.DecodeClientTokenValue(text2));
					}
				}
			}
		}

		// Token: 0x06015EE4 RID: 89828 RVA: 0x00864D1E File Offset: 0x00862F1E
		public static string DecodeClientTokenValue(string encodedValue)
		{
			if (string.IsNullOrEmpty(encodedValue))
			{
				return string.Empty;
			}
			return encodedValue.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListSecondaryEncodedDelimiterEncoded, Microsoft.SharePoint.WebControls.Menu.AttributeListSecondaryEncodedDelimiterAsString).Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString);
		}

		// Token: 0x06015EE5 RID: 89829 RVA: 0x00864D4D File Offset: 0x00862F4D
		public static string EncodeClientTokenValue(string decodedValue)
		{
			if (string.IsNullOrEmpty(decodedValue))
			{
				return string.Empty;
			}
			return decodedValue.Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiterEncoded).Replace(Microsoft.SharePoint.WebControls.Menu.AttributeListSecondaryEncodedDelimiterAsString, Microsoft.SharePoint.WebControls.Menu.AttributeListSecondaryEncodedDelimiterEncoded);
		}

		// Token: 0x06015EE6 RID: 89830 RVA: 0x00864D7C File Offset: 0x00862F7C
		private void AppendAttributeIfValueExists(StringBuilder builder, string attributeName, string attributeValue)
		{
			if (!string.IsNullOrEmpty(attributeValue))
			{
				builder.Append(' ');
				builder.Append(attributeName);
				builder.Append("=\"");
				builder.Append(HttpUtility.HtmlEncode(attributeValue));
				builder.Append('"');
			}
		}

		// Token: 0x06015EE7 RID: 89831 RVA: 0x00864DBC File Offset: 0x00862FBC
		internal static string SplitTwoWithOneRequired(string value, char delimiter, ref string secondPart)
		{
			ULS.ShipAssertTag(943224674U, ULSCat.msoulscat_WSS_WebControls, value != null, "value cannot be null", new object[0]);
			string[] array = value.Split(new char[] { delimiter }, 2);
			ULS.ShipAssertTag(943224675U, ULSCat.msoulscat_WSS_WebControls, array != null, "Split() returned null.", new object[0]);
			ULS.ShipAssertTag(943224676U, ULSCat.msoulscat_WSS_WebControls, array.Length == 1 || array.Length == 2, "Invalid input string format. Split() did not return 1 or 2 parts.", new object[0]);
			string text = array[0];
			if (array.Length == 2)
			{
				secondPart = array[1];
			}
			return text;
		}

		// Token: 0x06015EE8 RID: 89832 RVA: 0x00864E58 File Offset: 0x00863058
		internal static Control FindControlByWalking(Control namingContainer, string id)
		{
			ULS.ShipAssertTag(943224677U, ULSCat.msoulscat_WSS_WebControls, namingContainer != null, "The namingContainer parameter cannot be null", new object[0]);
			ULS.ShipAssertTag(943224678U, ULSCat.msoulscat_WSS_WebControls, !string.IsNullOrEmpty(id), "The id parameter cannot be null or empty", new object[0]);
			Control control = namingContainer.FindControl(id);
			if (control != null)
			{
				return control;
			}
			return Microsoft.SharePoint.WebControls.Menu.FindControlByWalkingInner(namingContainer.Page, id);
		}

		// Token: 0x06015EE9 RID: 89833 RVA: 0x00864EC4 File Offset: 0x008630C4
		internal static Control FindControlByWalkingInner(Control rootControl, string id)
		{
			if (string.Compare(rootControl.ID, id, true, CultureInfo.InvariantCulture) == 0)
			{
				return rootControl;
			}
			foreach (object obj in rootControl.Controls)
			{
				Control control = (Control)obj;
				Control control2 = Microsoft.SharePoint.WebControls.Menu.FindControlByWalkingInner(control, id);
				if (control2 != null)
				{
					return control2;
				}
			}
			return null;
		}

		// Token: 0x0400E0CD RID: 57549
		private const bool MenuLinkElementIsParent = true;

		// Token: 0x0400E0CE RID: 57550
		private const bool MenuLinkElementIsNotParent = false;

		// Token: 0x0400E0CF RID: 57551
		public static readonly char AttributeListDelimiter = ',';

		// Token: 0x0400E0D0 RID: 57552
		public static readonly string AttributeListDelimiterAsString = Microsoft.SharePoint.WebControls.Menu.AttributeListDelimiter.ToString();

		// Token: 0x0400E0D1 RID: 57553
		public static readonly string AttributeListDelimiterEncoded = "%2c";

		// Token: 0x0400E0D2 RID: 57554
		public static readonly char AttributeListSecondaryEncodedDelimiter = '%';

		// Token: 0x0400E0D3 RID: 57555
		public static readonly string AttributeListSecondaryEncodedDelimiterAsString = Microsoft.SharePoint.WebControls.Menu.AttributeListSecondaryEncodedDelimiter.ToString();

		// Token: 0x0400E0D4 RID: 57556
		public static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";

		// Token: 0x0400E0D5 RID: 57557
		private static readonly char TokenWrapper = '%';

		// Token: 0x0400E0D6 RID: 57558
		private static readonly string TokenWrapperAsString = Microsoft.SharePoint.WebControls.Menu.TokenWrapper.ToString();

		// Token: 0x0400E0D7 RID: 57559
		private static readonly string[] SystemTokenNames = new string[] { "TEMPLATECLIENTID", "MENUCLIENTID" };

		// Token: 0x0400E0D8 RID: 57560
		private string m_idPrefix;

		// Token: 0x0400E0D9 RID: 57561
		private bool m_useShortId;

		// Token: 0x0400E0DB RID: 57563
		private string clientIdOverride = string.Empty;

		// Token: 0x0400E0DC RID: 57564
		private string getMenuFromIdClientFunction = "MMU_GetMenuFromClientId";

		// Token: 0x0400E0DD RID: 57565
		private string text = string.Empty;

		// Token: 0x0400E0DE RID: 57566
		private string textCssClass = string.Empty;

		// Token: 0x0400E0DF RID: 57567
		private ContentDirection m_textDirection;

		// Token: 0x0400E0E0 RID: 57568
		private string hoverCellActiveCssClass = "ms-SPLink ms-HoverCellActive";

		// Token: 0x0400E0E1 RID: 57569
		private string hoverCellInActiveCssClass = "ms-SPLink ms-HoverCellInactive";

		// Token: 0x0400E0E2 RID: 57570
		private bool m_useDivForMenu;

		// Token: 0x0400E0E3 RID: 57571
		private string prefixHtml = string.Empty;

		// Token: 0x0400E0E4 RID: 57572
		private string suffixHtml = string.Empty;

		// Token: 0x0400E0E5 RID: 57573
		private string m_menuNotVisibleHtml = string.Empty;

		// Token: 0x0400E0E6 RID: 57574
		private string m_imageUrl = string.Empty;

		// Token: 0x0400E0E7 RID: 57575
		private string m_imageSpanCssClass = "";

		// Token: 0x0400E0E8 RID: 57576
		private string m_rightImageUrl = string.Empty;

		// Token: 0x0400E0E9 RID: 57577
		private Unit imageTextSpacing;

		// Token: 0x0400E0EA RID: 57578
		private string imageAlternativeText = string.Empty;

		// Token: 0x0400E0EB RID: 57579
		private string arrowImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/menudark.gif";

		// Token: 0x0400E0EC RID: 57580
		private bool m_ArrowImageIsClustered;

		// Token: 0x0400E0ED RID: 57581
		private bool m_HoverArrowImageIsClustered;

		// Token: 0x0400E0EE RID: 57582
		private string hoverArrowImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/menudark.gif";

		// Token: 0x0400E0EF RID: 57583
		private MenuFormat menuFormat = MenuFormat.ArrowOnHover;

		// Token: 0x0400E0F0 RID: 57584
		private MenuAlignment menuAlignment;

		// Token: 0x0400E0F1 RID: 57585
		private string alignmentElementOverrideClientId;

		// Token: 0x0400E0F2 RID: 57586
		private string toolTip = SPResource.GetString("OpenMenu", new object[0]);

		// Token: 0x0400E0F3 RID: 57587
		private string navigateUrl = string.Empty;

		// Token: 0x0400E0F4 RID: 57588
		private string clientOnClickScript = string.Empty;

		// Token: 0x0400E0F5 RID: 57589
		private string clientAlternativeOnClickScript = string.Empty;

		// Token: 0x0400E0F6 RID: 57590
		private bool enableTreeViewClickToOpen;

		// Token: 0x0400E0F7 RID: 57591
		private bool suppressBubbleIfPostback;

		// Token: 0x0400E0F8 RID: 57592
		private bool cancelOnclickEvent = true;

		// Token: 0x0400E0F9 RID: 57593
		private bool useMaximumWidth;

		// Token: 0x0400E0FA RID: 57594
		private string clientOnClickPreMenuOpen = string.Empty;

		// Token: 0x0400E0FB RID: 57595
		private string callbackArgument;

		// Token: 0x0400E0FC RID: 57596
		private MenuTemplate template;

		// Token: 0x0400E0FD RID: 57597
		private string temporaryTemplateId;

		// Token: 0x0400E0FE RID: 57598
		private Collection<MenuItemTemplate> disabledMenuItems;

		// Token: 0x0400E0FF RID: 57599
		private string temporaryDisabledMenuItemIds;

		// Token: 0x0400E100 RID: 57600
		private Collection<MenuItemTemplate> hiddenMenuItems;

		// Token: 0x0400E101 RID: 57601
		private string temporaryHiddenMenuItemIds;

		// Token: 0x0400E102 RID: 57602
		private Collection<MenuItemTemplate> checkedMenuItems;

		// Token: 0x0400E103 RID: 57603
		private string temporaryCheckedMenuItemIds;

		// Token: 0x0400E104 RID: 57604
		private Dictionary<string, string> tokenNamesAndValues = new Dictionary<string, string>();

		// Token: 0x0400E105 RID: 57605
		private Dictionary<string, string> systemTokenNamesAndValues;

		// Token: 0x0400E106 RID: 57606
		private bool hasBeenInitialized;

		// Token: 0x0400E107 RID: 57607
		private Control namingContainerScope;

		// Token: 0x0400E108 RID: 57608
		private bool securityTrimButton = true;

		// Token: 0x0400E109 RID: 57609
		private string callbackEventArgument;
	}
}
