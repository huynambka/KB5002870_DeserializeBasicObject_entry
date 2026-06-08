using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02000D3E RID: 3390
	[SupportsAttributeMarkup(false)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2")]
	[ParseChildren(false)]
	[XmlType("Microsoft.SharePoint.WebPartPages.WebPart", Namespace = "http://schemas.microsoft.com/WebPart/v2")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class WebPart : WebPart, INamingContainer, IAttributeAccessor, IConnectionData
	{
		// Token: 0x17002B5A RID: 11098
		// (get) Token: 0x060090A0 RID: 37024 RVA: 0x003EA867 File Offset: 0x003E8A67
		// (set) Token: 0x060090A1 RID: 37025 RVA: 0x003EA86F File Offset: 0x003E8A6F
		internal SPWebPartPageComponent PageComponent
		{
			get
			{
				return this.m_pageComponent;
			}
			set
			{
				this.m_pageComponent = value;
			}
		}

		// Token: 0x17002B5B RID: 11099
		// (get) Token: 0x060090A2 RID: 37026 RVA: 0x003EA878 File Offset: 0x003E8A78
		// (set) Token: 0x060090A3 RID: 37027 RVA: 0x003EA880 File Offset: 0x003E8A80
		internal CacheType _cacheType
		{
			get
			{
				return this.__cacheType;
			}
			set
			{
				this.__cacheType = value;
			}
		}

		// Token: 0x060090A4 RID: 37028 RVA: 0x003EA88C File Offset: 0x003E8A8C
		protected override void LoadViewState(object savedState)
		{
			PartChromeType chromeType = this.ChromeType;
			string description = this.Description;
			string title = this.Title;
			ContentDirection direction = this.Direction;
			Unit width = base.Width;
			Unit height = base.Height;
			base.LoadViewState(savedState);
			this.ChromeType = chromeType;
			this.Description = description;
			this.Title = title;
			this.Direction = direction;
			base.Width = width;
			base.Height = height;
		}

		// Token: 0x17002B5C RID: 11100
		// (get) Token: 0x060090A6 RID: 37030 RVA: 0x003EA901 File Offset: 0x003E8B01
		// (set) Token: 0x060090A5 RID: 37029 RVA: 0x003EA8F8 File Offset: 0x003E8AF8
		[XmlElement("Title", IsNullable = false)]
		[Description("Title")]
		[WebPartStorage(Storage = Storage.Personal)]
		[Category("Appearance")]
		public override string Title
		{
			get
			{
				return base.Title;
			}
			set
			{
				base.Title = value;
			}
		}

		// Token: 0x17002B5D RID: 11101
		// (get) Token: 0x060090A8 RID: 37032 RVA: 0x003EA917 File Offset: 0x003E8B17
		// (set) Token: 0x060090A7 RID: 37031 RVA: 0x003EA909 File Offset: 0x003E8B09
		[XmlElement("FrameType", IsNullable = false)]
		[Obsolete("Use ChromeType instead.")]
		[WebPartStorage(Storage = Storage.Personal)]
		[Category("General")]
		[Description("FrameType")]
		public FrameType FrameType
		{
			get
			{
				return WebPart.ConvertToWSSFrameType(this.ChromeType);
			}
			set
			{
				this.ChromeType = WebPart.ConvertToAspPartChromeType(value);
			}
		}

		// Token: 0x17002B5E RID: 11102
		// (get) Token: 0x060090AA RID: 37034 RVA: 0x003EA92D File Offset: 0x003E8B2D
		// (set) Token: 0x060090A9 RID: 37033 RVA: 0x003EA924 File Offset: 0x003E8B24
		[WebPartStorage(Storage = Storage.None)]
		[Browsable(false)]
		public bool SuppressWebPartChrome
		{
			get
			{
				return this._suppressWebPartChrome;
			}
			set
			{
				this._suppressWebPartChrome = value;
			}
		}

		// Token: 0x17002B5F RID: 11103
		// (get) Token: 0x060090AC RID: 37036 RVA: 0x003EA93E File Offset: 0x003E8B3E
		// (set) Token: 0x060090AB RID: 37035 RVA: 0x003EA935 File Offset: 0x003E8B35
		[Description("Description")]
		[Category("Advanced")]
		[XmlElement("Description", IsNullable = false)]
		[WebPartStorage(Storage = Storage.Shared)]
		public override string Description
		{
			get
			{
				return base.Description;
			}
			set
			{
				base.Description = value;
			}
		}

		// Token: 0x17002B60 RID: 11104
		// (get) Token: 0x060090AE RID: 37038 RVA: 0x003EA9A8 File Offset: 0x003E8BA8
		// (set) Token: 0x060090AD RID: 37037 RVA: 0x003EA948 File Offset: 0x003E8B48
		[XmlElement("IsIncluded")]
		[Category("Layout")]
		[Description("IsIncluded")]
		[Obsolete("Use IsClosed instead.")]
		[WebPartStorage(Storage = Storage.Personal)]
		public bool IsIncluded
		{
			get
			{
				if (this.WebPartManager == null)
				{
					return this._isIncluded;
				}
				if (this._useIsIncluded)
				{
					this.IsIncluded = this._isIncluded;
				}
				return !base.IsClosed;
			}
			set
			{
				SPWebPartManager webPartManager = this.WebPartManager;
				if (webPartManager == null)
				{
					this._useIsIncluded = true;
					if (this._isIncluded == value)
					{
						return;
					}
					this.ValidateIsIncludedStateChange(value);
					this._isIncluded = value;
					return;
				}
				else
				{
					this._useIsIncluded = false;
					if (base.IsClosed == !value)
					{
						this._isIncluded = value;
						return;
					}
					webPartManager.SetIsClosed(this, !value, true);
					return;
				}
			}
		}

		// Token: 0x17002B61 RID: 11105
		// (set) Token: 0x060090AF RID: 37039 RVA: 0x003EA9E3 File Offset: 0x003E8BE3
		internal bool IsIncluded_NoValidation
		{
			set
			{
				this._isIncluded = value;
			}
		}

		// Token: 0x17002B62 RID: 11106
		// (get) Token: 0x060090B0 RID: 37040 RVA: 0x003EA9EC File Offset: 0x003E8BEC
		// (set) Token: 0x060090B1 RID: 37041 RVA: 0x003EA9F4 File Offset: 0x003E8BF4
		internal Guid NewWebPartTypeId
		{
			get
			{
				return this._newWebPartType;
			}
			set
			{
				this._newWebPartType = value;
			}
		}

		// Token: 0x060090B2 RID: 37042 RVA: 0x003EAA00 File Offset: 0x003E8C00
		internal void ValidateIsIncludedStateChange(bool newState)
		{
			bool flag = this.IgnoreLayoutLocked;
			if (!flag)
			{
				if ((this.WebPartManager != null && this.WebPartManager.CustomizationMode) || (this.Page != null && this.WebPartManager != null && this.WebPartManager.CustomToolPaneShowing))
				{
					if (this.WebPartManager.CanCustomizePages)
					{
						flag = true;
					}
				}
				else if (this.WebPartManager != null && this.WebPartManager.CanPersonalizeWebParts && SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				this.ThrowIfLayoutLocked();
			}
			if (!newState && !this.AllowClose && this.WebPartManager != null && !this.WebPartManager.CustomToolPaneShowing && !flag)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantRemove"));
			}
			if (this._isIncluded != newState && this.ParentCollection != null)
			{
				this._isIncluded = newState;
				this.ParentCollection.UpdateNotIncludedCollection(this);
				return;
			}
			this._isIncluded = newState;
		}

		// Token: 0x17002B63 RID: 11107
		// (get) Token: 0x060090B4 RID: 37044 RVA: 0x003EAB28 File Offset: 0x003E8D28
		// (set) Token: 0x060090B3 RID: 37043 RVA: 0x003EAAE4 File Offset: 0x003E8CE4
		[Category("Layout")]
		[WebPartStorage(Storage = Storage.Personal)]
		[Description("ZoneID")]
		[XmlElement("ZoneID", IsNullable = false)]
		public string ZoneID
		{
			get
			{
				SPWebPartManager webPartManager = this.WebPartManager;
				string text;
				if (webPartManager == null)
				{
					text = this._zoneID;
				}
				else
				{
					text = webPartManager.GetZoneID(this);
				}
				return Utility.GetMemberString(text);
			}
			set
			{
				if (this._zoneID == value)
				{
					return;
				}
				SPWebPartManager webPartManager = this.WebPartManager;
				if (webPartManager == null)
				{
					this.ValidateZoneIDStateChange(value);
					Utility.SetMemberString(ref this._zoneID, value);
					return;
				}
				webPartManager.SetZoneID(this, value, true);
			}
		}

		// Token: 0x17002B64 RID: 11108
		// (get) Token: 0x060090B6 RID: 37046 RVA: 0x003EAB64 File Offset: 0x003E8D64
		// (set) Token: 0x060090B5 RID: 37045 RVA: 0x003EAB56 File Offset: 0x003E8D56
		internal string ZoneID_NoValidation
		{
			get
			{
				return this._zoneID;
			}
			set
			{
				Utility.SetMemberString(ref this._zoneID, value);
			}
		}

		// Token: 0x060090B7 RID: 37047 RVA: 0x003EAB6C File Offset: 0x003E8D6C
		internal void ValidateZoneIDStateChange(string newState)
		{
			this.ThrowIfLayoutLocked();
			if (this._onInitFired && !this.AllowZoneChange && !this.IgnoreLayoutLocked)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("ZoneLocked"));
			}
			if (newState != null && newState.Length > 64)
			{
				newState = newState.Substring(0, 64);
			}
		}

		// Token: 0x17002B65 RID: 11109
		// (get) Token: 0x060090B9 RID: 37049 RVA: 0x003EABF2 File Offset: 0x003E8DF2
		// (set) Token: 0x060090B8 RID: 37048 RVA: 0x003EABC0 File Offset: 0x003E8DC0
		[WebPartStorage(Storage = Storage.Personal)]
		[Description("PartOrder")]
		[Obsolete("Use ZoneIndex instead.")]
		[Category("Layout")]
		[XmlElement("PartOrder")]
		public int PartOrder
		{
			get
			{
				if (this.WebPartManager != null)
				{
					return base.ZoneIndex;
				}
				return this._partOrder;
			}
			set
			{
				this._partOrder = ((value < 0) ? 0 : value);
				SPWebPartManager webPartManager = this.WebPartManager;
				if (webPartManager != null)
				{
					webPartManager.SetZoneIndex(this, this._partOrder);
				}
			}
		}

		// Token: 0x17002B66 RID: 11110
		// (get) Token: 0x060090BB RID: 37051 RVA: 0x003EAC12 File Offset: 0x003E8E12
		// (set) Token: 0x060090BA RID: 37050 RVA: 0x003EAC09 File Offset: 0x003E8E09
		internal int PartOrder_NoValidation
		{
			get
			{
				return this._partOrder;
			}
			set
			{
				this._partOrder = value;
			}
		}

		// Token: 0x17002B67 RID: 11111
		// (get) Token: 0x060090BD RID: 37053 RVA: 0x003EAC28 File Offset: 0x003E8E28
		// (set) Token: 0x060090BC RID: 37052 RVA: 0x003EAC1A File Offset: 0x003E8E1A
		[WebPartStorage(Storage = Storage.Personal)]
		[Category("Appearance")]
		[Description("FrameState")]
		[Obsolete("Use ChromeState instead.")]
		[XmlElement("FrameState")]
		public FrameState FrameState
		{
			get
			{
				return WebPart.ConvertToWSSFrameState(this.ChromeState);
			}
			set
			{
				this.ChromeState = WebPart.ConvertToAspPartChromeState(value);
			}
		}

		// Token: 0x17002B68 RID: 11112
		// (get) Token: 0x060090BF RID: 37055 RVA: 0x003EAC44 File Offset: 0x003E8E44
		// (set) Token: 0x060090BE RID: 37054 RVA: 0x003EAC35 File Offset: 0x003E8E35
		[Personalizable]
		[Category("Size")]
		[XmlElement("Height", IsNullable = false)]
		[WebPartStorage(Storage = Storage.Personal)]
		[Description("Height")]
		public new string Height
		{
			get
			{
				return base.Height.ToString();
			}
			set
			{
				base.Height = WebPart.ConvertStringToUnit(value);
			}
		}

		// Token: 0x17002B69 RID: 11113
		// (get) Token: 0x060090C1 RID: 37057 RVA: 0x003EAC74 File Offset: 0x003E8E74
		// (set) Token: 0x060090C0 RID: 37056 RVA: 0x003EAC65 File Offset: 0x003E8E65
		[Description("Width")]
		[Personalizable]
		[Category("Size")]
		[WebPartStorage(Storage = Storage.Personal)]
		[XmlElement("Width", IsNullable = false)]
		public new string Width
		{
			get
			{
				return base.Width.ToString();
			}
			set
			{
				base.Width = WebPart.ConvertStringToUnit(value);
			}
		}

		// Token: 0x17002B6A RID: 11114
		// (get) Token: 0x060090C3 RID: 37059 RVA: 0x003EAC9E File Offset: 0x003E8E9E
		// (set) Token: 0x060090C2 RID: 37058 RVA: 0x003EAC95 File Offset: 0x003E8E95
		[Category("Advanced")]
		[Obsolete("Use AllowClose instead.")]
		[Description("AllowRemove")]
		[XmlElement("AllowRemove")]
		[WebPartStorage(Storage.Shared)]
		public bool AllowRemove
		{
			get
			{
				return base.AllowClose;
			}
			set
			{
				base.AllowClose = value;
			}
		}

		// Token: 0x060090C4 RID: 37060 RVA: 0x003EACA6 File Offset: 0x003E8EA6
		protected internal virtual bool RequiresWebPartClientScript()
		{
			return true;
		}

		// Token: 0x060090C5 RID: 37061 RVA: 0x003EACA9 File Offset: 0x003E8EA9
		public virtual string[] GetThemedImages()
		{
			return null;
		}

		// Token: 0x060090C6 RID: 37062 RVA: 0x003EACAC File Offset: 0x003E8EAC
		public virtual string[] GetThemedLocalizedImages()
		{
			return null;
		}

		// Token: 0x17002B6B RID: 11115
		// (get) Token: 0x060090C8 RID: 37064 RVA: 0x003EACB8 File Offset: 0x003E8EB8
		// (set) Token: 0x060090C7 RID: 37063 RVA: 0x003EACAF File Offset: 0x003E8EAF
		[Category("Advanced")]
		[WebPartStorage(Storage.Shared)]
		[Description("AllowZoneChange")]
		[XmlElement("AllowZoneChange")]
		public override bool AllowZoneChange
		{
			get
			{
				return base.AllowZoneChange;
			}
			set
			{
				base.AllowZoneChange = value;
			}
		}

		// Token: 0x17002B6C RID: 11116
		// (get) Token: 0x060090CA RID: 37066 RVA: 0x003EACC9 File Offset: 0x003E8EC9
		// (set) Token: 0x060090C9 RID: 37065 RVA: 0x003EACC0 File Offset: 0x003E8EC0
		[Category("Advanced")]
		[Description("AllowMinimize")]
		[XmlElement("AllowMinimize")]
		[WebPartStorage(Storage.Shared)]
		public override bool AllowMinimize
		{
			get
			{
				return base.AllowMinimize;
			}
			set
			{
				base.AllowMinimize = value;
			}
		}

		// Token: 0x17002B6D RID: 11117
		// (get) Token: 0x060090CC RID: 37068 RVA: 0x003EACDA File Offset: 0x003E8EDA
		// (set) Token: 0x060090CB RID: 37067 RVA: 0x003EACD1 File Offset: 0x003E8ED1
		[Description("AllowConnect")]
		[WebPartStorage(Storage.Shared)]
		[Category("Advanced")]
		[XmlElement("AllowConnect")]
		public override bool AllowConnect
		{
			get
			{
				return base.AllowConnect;
			}
			set
			{
				base.AllowConnect = value;
			}
		}

		// Token: 0x17002B6E RID: 11118
		// (get) Token: 0x060090CE RID: 37070 RVA: 0x003EACEB File Offset: 0x003E8EEB
		// (set) Token: 0x060090CD RID: 37069 RVA: 0x003EACE2 File Offset: 0x003E8EE2
		[XmlElement("AllowEdit")]
		[Description("AllowEdit")]
		[WebPartStorage(Storage.Shared)]
		[Category("Advanced")]
		public override bool AllowEdit
		{
			get
			{
				return base.AllowEdit;
			}
			set
			{
				base.AllowEdit = value;
			}
		}

		// Token: 0x17002B6F RID: 11119
		// (get) Token: 0x060090D0 RID: 37072 RVA: 0x003EACFC File Offset: 0x003E8EFC
		// (set) Token: 0x060090CF RID: 37071 RVA: 0x003EACF3 File Offset: 0x003E8EF3
		[Description("AllowHide")]
		[Category("Advanced")]
		[WebPartStorage(Storage.Shared)]
		[XmlElement("AllowHide")]
		public override bool AllowHide
		{
			get
			{
				return base.AllowHide;
			}
			set
			{
				base.AllowHide = value;
			}
		}

		// Token: 0x17002B70 RID: 11120
		// (get) Token: 0x060090D2 RID: 37074 RVA: 0x003EAD0D File Offset: 0x003E8F0D
		// (set) Token: 0x060090D1 RID: 37073 RVA: 0x003EAD04 File Offset: 0x003E8F04
		[Category("Appearance")]
		[WebPartStorage(Storage = Storage.Personal)]
		[Description("IsVisible")]
		[Obsolete("Use Hidden instead.")]
		[XmlElement("IsVisible")]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				this._isVisible = value;
			}
		}

		// Token: 0x17002B71 RID: 11121
		// (get) Token: 0x060090D4 RID: 37076 RVA: 0x003EAD21 File Offset: 0x003E8F21
		// (set) Token: 0x060090D3 RID: 37075 RVA: 0x003EAD15 File Offset: 0x003E8F15
		[WebPartStorage(Storage.None)]
		public override bool Hidden
		{
			get
			{
				return !base.IsStandalone && !this.IsVisible;
			}
			set
			{
				this.IsVisible = !value;
			}
		}

		// Token: 0x17002B72 RID: 11122
		// (get) Token: 0x060090D6 RID: 37078 RVA: 0x003EAD77 File Offset: 0x003E8F77
		// (set) Token: 0x060090D5 RID: 37077 RVA: 0x003EAD38 File Offset: 0x003E8F38
		[WebPartStorage(Storage.None)]
		public override string CatalogIconImageUrl
		{
			get
			{
				return base.CatalogIconImageUrl;
			}
			set
			{
				if (this.ShouldValidate && !string.IsNullOrEmpty(value) && this.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, this.Web);
					if (text != null)
					{
						value = text;
					}
				}
				base.CatalogIconImageUrl = value;
			}
		}

		// Token: 0x17002B73 RID: 11123
		// (get) Token: 0x060090D8 RID: 37080 RVA: 0x003EADBF File Offset: 0x003E8FBF
		// (set) Token: 0x060090D7 RID: 37079 RVA: 0x003EAD80 File Offset: 0x003E8F80
		[WebPartStorage(Storage.None)]
		public override string TitleIconImageUrl
		{
			get
			{
				return base.TitleIconImageUrl;
			}
			set
			{
				if (this.ShouldValidate && !string.IsNullOrEmpty(value) && this.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, this.Web);
					if (text != null)
					{
						value = text;
					}
				}
				base.TitleIconImageUrl = value;
			}
		}

		// Token: 0x17002B74 RID: 11124
		// (get) Token: 0x060090DA RID: 37082 RVA: 0x003EAE07 File Offset: 0x003E9007
		// (set) Token: 0x060090D9 RID: 37081 RVA: 0x003EADC8 File Offset: 0x003E8FC8
		[WebPartStorage(Storage.None)]
		public override string TitleUrl
		{
			get
			{
				return base.TitleUrl;
			}
			set
			{
				if (this.ShouldValidate && !string.IsNullOrEmpty(value) && this.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, this.Web);
					if (text != null)
					{
						value = text;
					}
				}
				base.TitleUrl = value;
			}
		}

		// Token: 0x17002B75 RID: 11125
		// (get) Token: 0x060090DC RID: 37084 RVA: 0x003EAE18 File Offset: 0x003E9018
		// (set) Token: 0x060090DB RID: 37083 RVA: 0x003EAE0F File Offset: 0x003E900F
		[Description("DetailLink")]
		[XmlElement("DetailLink", IsNullable = false)]
		[HtmlDesigner("", HtmlEditorBuilderType = "file")]
		[WebPartStorage(Storage.Shared)]
		[Obsolete("Use TitleUrl instead.")]
		[Category("Advanced")]
		public string DetailLink
		{
			get
			{
				return this.TitleUrl;
			}
			set
			{
				this.TitleUrl = value;
			}
		}

		// Token: 0x17002B76 RID: 11126
		// (get) Token: 0x060090DE RID: 37086 RVA: 0x003EAE5F File Offset: 0x003E905F
		// (set) Token: 0x060090DD RID: 37085 RVA: 0x003EAE20 File Offset: 0x003E9020
		[WebPartStorage(Storage.None)]
		public override string HelpUrl
		{
			get
			{
				return base.HelpUrl;
			}
			set
			{
				if (this.ShouldValidate && !string.IsNullOrEmpty(value) && this.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, this.Web);
					if (text != null)
					{
						value = text;
					}
				}
				base.HelpUrl = value;
			}
		}

		// Token: 0x17002B77 RID: 11127
		// (get) Token: 0x060090E0 RID: 37088 RVA: 0x003EAE70 File Offset: 0x003E9070
		// (set) Token: 0x060090DF RID: 37087 RVA: 0x003EAE67 File Offset: 0x003E9067
		[XmlElement("HelpLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[Category("Setup")]
		[Description("HelpLink")]
		[Obsolete("Use HelpUrl instead.")]
		[HtmlDesigner("", HtmlEditorBuilderType = "file")]
		public string HelpLink
		{
			get
			{
				return this.HelpUrl;
			}
			set
			{
				this.HelpUrl = value;
			}
		}

		// Token: 0x17002B78 RID: 11128
		// (get) Token: 0x060090E1 RID: 37089 RVA: 0x003EAE78 File Offset: 0x003E9078
		// (set) Token: 0x060090E2 RID: 37090 RVA: 0x003EAE80 File Offset: 0x003E9080
		[XmlElement("HelpMode")]
		[Category("Setup")]
		[WebPartStorage(Storage.Shared)]
		[Description("HelpMode")]
		public override WebPartHelpMode HelpMode
		{
			get
			{
				return base.HelpMode;
			}
			set
			{
				base.HelpMode = value;
			}
		}

		// Token: 0x17002B79 RID: 11129
		// (get) Token: 0x060090E3 RID: 37091 RVA: 0x003EAE89 File Offset: 0x003E9089
		// (set) Token: 0x060090E4 RID: 37092 RVA: 0x003EAE96 File Offset: 0x003E9096
		[Category("Appearance")]
		[Description("Dir")]
		[XmlElement("Dir")]
		[Obsolete("Use Direction instead.")]
		[WebPartStorage(Storage.Personal)]
		public Direction Dir
		{
			get
			{
				return WebPart.ConvertToWSSDirection(this.Direction);
			}
			set
			{
				base.Direction = WebPart.ConvertToAspDirection(value);
			}
		}

		// Token: 0x17002B7A RID: 11130
		// (get) Token: 0x060090E6 RID: 37094 RVA: 0x003EAEAD File Offset: 0x003E90AD
		// (set) Token: 0x060090E5 RID: 37093 RVA: 0x003EAEA4 File Offset: 0x003E90A4
		[Category("Setup")]
		[WebPartStorage(Storage.Shared)]
		[Description("PartImageSmall")]
		[XmlElement("PartImageSmall")]
		[HtmlDesigner("", HtmlEditorBuilderType = "picture")]
		[Obsolete("Use TitleIconImageUrl instead.")]
		public string PartImageSmall
		{
			get
			{
				return this.TitleIconImageUrl;
			}
			set
			{
				this.TitleIconImageUrl = value;
			}
		}

		// Token: 0x17002B7B RID: 11131
		// (get) Token: 0x060090E8 RID: 37096 RVA: 0x003EAEBE File Offset: 0x003E90BE
		// (set) Token: 0x060090E7 RID: 37095 RVA: 0x003EAEB5 File Offset: 0x003E90B5
		[Personalizable(PersonalizationScope.Shared)]
		[Obsolete("Use ImportErrorMessage instead.")]
		[XmlElement("MissingAssembly")]
		[Description("MissingAssembly")]
		[WebPartStorage(Storage.Shared)]
		[Category("Setup")]
		public string MissingAssembly
		{
			get
			{
				return this.ImportErrorMessage;
			}
			set
			{
				this.ImportErrorMessage = value;
			}
		}

		// Token: 0x17002B7C RID: 11132
		// (get) Token: 0x060090EA RID: 37098 RVA: 0x003EAECF File Offset: 0x003E90CF
		// (set) Token: 0x060090E9 RID: 37097 RVA: 0x003EAEC6 File Offset: 0x003E90C6
		[WebPartStorage(Storage.None)]
		public override string ImportErrorMessage
		{
			get
			{
				if (this._importErrorMessage == null)
				{
					this._importErrorMessage = WebPartPageResource.GetString("DefaultImportErrorMessage");
				}
				return this._importErrorMessage;
			}
			set
			{
				this._importErrorMessage = value;
			}
		}

		// Token: 0x17002B7D RID: 11133
		// (get) Token: 0x060090EC RID: 37100 RVA: 0x003EAEF8 File Offset: 0x003E90F8
		// (set) Token: 0x060090EB RID: 37099 RVA: 0x003EAEEF File Offset: 0x003E90EF
		[Category("Setup")]
		[WebPartStorage(Storage.Shared)]
		[HtmlDesigner("", HtmlEditorBuilderType = "picture")]
		[XmlElement("PartImageLarge")]
		[Description("PartImageLarge")]
		[Obsolete("Use CatalogIconImageUrl instead.")]
		public string PartImageLarge
		{
			get
			{
				return this.CatalogIconImageUrl;
			}
			set
			{
				this.CatalogIconImageUrl = value;
			}
		}

		// Token: 0x17002B7E RID: 11134
		// (get) Token: 0x060090EE RID: 37102 RVA: 0x003EAF09 File Offset: 0x003E9109
		// (set) Token: 0x060090ED RID: 37101 RVA: 0x003EAF00 File Offset: 0x003E9100
		[Obsolete("Use AuthorizationFilter instead.")]
		[XmlElement("IsIncludedFilter")]
		[WebPartStorage(Storage.Shared)]
		[HtmlDesigner("MSO_DynamicBuilder")]
		[Category("Advanced")]
		public string IsIncludedFilter
		{
			get
			{
				return this.AuthorizationFilter;
			}
			set
			{
				this.AuthorizationFilter = value;
			}
		}

		// Token: 0x17002B7F RID: 11135
		// (set) Token: 0x060090EF RID: 37103 RVA: 0x003EAF11 File Offset: 0x003E9111
		internal string AuthorizationFilterBase
		{
			set
			{
				base.AuthorizationFilter = value;
			}
		}

		// Token: 0x17002B80 RID: 11136
		// (get) Token: 0x060090F1 RID: 37105 RVA: 0x003EAF23 File Offset: 0x003E9123
		// (set) Token: 0x060090F0 RID: 37104 RVA: 0x003EAF1A File Offset: 0x003E911A
		[WebPartStorage(Storage.None)]
		public override string AuthorizationFilter
		{
			get
			{
				return base.AuthorizationFilter;
			}
			set
			{
				SPWebPartManager.SetIsIncludedFilter(this, value);
			}
		}

		// Token: 0x17002B81 RID: 11137
		// (get) Token: 0x060090F3 RID: 37107 RVA: 0x003EAF3F File Offset: 0x003E913F
		// (set) Token: 0x060090F2 RID: 37106 RVA: 0x003EAF2B File Offset: 0x003E912B
		[Description("ExportControlledProperties")]
		[XmlElement("ExportControlledProperties", IsNullable = false)]
		[Category("Advanced")]
		[WebPartStorage(Storage.Shared)]
		[Obsolete("Use ExportMode instead.")]
		public bool ExportControlledProperties
		{
			get
			{
				return this.ExportMode == WebPartExportMode.All;
			}
			set
			{
				if (value)
				{
					this.ExportMode = WebPartExportMode.All;
					return;
				}
				this.ExportMode = WebPartExportMode.NonSensitiveData;
			}
		}

		// Token: 0x17002B82 RID: 11138
		// (get) Token: 0x060090F4 RID: 37108 RVA: 0x003EAF4D File Offset: 0x003E914D
		// (set) Token: 0x060090F5 RID: 37109 RVA: 0x003EAF55 File Offset: 0x003E9155
		[WebPartStorage(Storage = Storage.Shared)]
		[XmlElement("ConnectionID")]
		[Browsable(false)]
		public Guid ConnectionID
		{
			get
			{
				return this._connectionID;
			}
			set
			{
				this._connectionID = value;
			}
		}

		// Token: 0x17002B83 RID: 11139
		// (get) Token: 0x060090F7 RID: 37111 RVA: 0x003EAF82 File Offset: 0x003E9182
		// (set) Token: 0x060090F6 RID: 37110 RVA: 0x003EAF5E File Offset: 0x003E915E
		internal bool ConnectionFailed
		{
			get
			{
				return this._connectionFailed;
			}
			set
			{
				ULS.ShipAssertTag(943286898U, ULSCat.msoulscat_WSS_WebParts, value, "why are we trying to set connection failed to false?", new object[0]);
				this._connectionFailed = true;
			}
		}

		// Token: 0x17002B84 RID: 11140
		// (get) Token: 0x060090F8 RID: 37112 RVA: 0x003EAF8A File Offset: 0x003E918A
		protected CacheType CacheType
		{
			get
			{
				if (!this._cacheTypeInitialized)
				{
					throw new InvalidOperationException();
				}
				return this._cacheType;
			}
		}

		// Token: 0x17002B85 RID: 11141
		// (get) Token: 0x060090F9 RID: 37113 RVA: 0x003EAFA0 File Offset: 0x003E91A0
		internal BrowserType BrowserType
		{
			get
			{
				return SmartControl.GetBrowserType(this.WebPartManager);
			}
		}

		// Token: 0x17002B86 RID: 11142
		// (get) Token: 0x060090FA RID: 37114 RVA: 0x003EAFAD File Offset: 0x003E91AD
		internal bool DownLevelRender
		{
			get
			{
				return SmartControl.GetDownLevelRender(this.WebPartManager);
			}
		}

		// Token: 0x17002B87 RID: 11143
		// (get) Token: 0x060090FB RID: 37115 RVA: 0x003EAFBA File Offset: 0x003E91BA
		internal WebPartZone WebPartZone
		{
			get
			{
				if (this._inDesign || (SPContext.Current != null && SPContext.Current.IsDesignTime))
				{
					return this.Parent as WebPartZone;
				}
				if (base.WebPartManager != null)
				{
					return (WebPartZone)base.Zone;
				}
				return null;
			}
		}

		// Token: 0x17002B88 RID: 11144
		// (get) Token: 0x060090FC RID: 37116 RVA: 0x003EAFF8 File Offset: 0x003E91F8
		// (set) Token: 0x060090FD RID: 37117 RVA: 0x003EB000 File Offset: 0x003E9200
		internal int Version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x17002B89 RID: 11145
		// (get) Token: 0x060090FE RID: 37118 RVA: 0x003EB00C File Offset: 0x003E920C
		// (set) Token: 0x060090FF RID: 37119 RVA: 0x003EB06B File Offset: 0x003E926B
		protected internal Microsoft.SharePoint.WebPartPages.Menu WebPartMenu
		{
			get
			{
				this.EnsureChildControls();
				if (this._webPartMenu == null && this._useDefaultMenu)
				{
					SPWebPartManager webPartManager = this.WebPartManager;
					this._webPartMenu = ((webPartManager != null) ? webPartManager.GetDefaultWebPartMenu(this) : new Microsoft.SharePoint.WebPartPages.Menu());
					this._webPartMenu.MenuID = this.WebPartMenuID;
				}
				this._useDefaultMenu = false;
				return this._webPartMenu;
			}
			set
			{
				this._useDefaultMenu = false;
				this._webPartMenu = value;
			}
		}

		// Token: 0x17002B8A RID: 11146
		// (get) Token: 0x06009100 RID: 37120 RVA: 0x003EB07C File Offset: 0x003E927C
		internal Microsoft.SharePoint.WebPartPages.Menu WebPartMenuReadOnly
		{
			get
			{
				SPWebPartManager webPartManager = this.WebPartManager;
				Microsoft.SharePoint.WebPartPages.Menu menu;
				if (this._useDefaultMenu && webPartManager != null)
				{
					menu = webPartManager.DefaultWebPartMenu;
				}
				else
				{
					menu = this.WebPartMenu;
				}
				return menu;
			}
		}

		// Token: 0x17002B8B RID: 11147
		// (get) Token: 0x06009101 RID: 37121 RVA: 0x003EB0AC File Offset: 0x003E92AC
		// (set) Token: 0x06009102 RID: 37122 RVA: 0x003EB126 File Offset: 0x003E9326
		internal new SPWebPartManager WebPartManager
		{
			get
			{
				SPWebPartManager spwebPartManager = (SPWebPartManager)base.WebPartManager;
				if (spwebPartManager == null && this.LimitedWebPartManager != null)
				{
					spwebPartManager = this.LimitedWebPartManager.WebPartManager;
				}
				if (spwebPartManager == null && this.Page != null)
				{
					spwebPartManager = (SPWebPartManager)global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
				}
				if (spwebPartManager == null && this.ParentCollection != null)
				{
					spwebPartManager = this.ParentCollection.WebPartManager;
				}
				if (spwebPartManager == null)
				{
					spwebPartManager = this._webPartManager;
				}
				this._webPartManager = spwebPartManager;
				return this._webPartManager;
			}
			set
			{
				this._webPartManager = value;
			}
		}

		// Token: 0x17002B8C RID: 11148
		// (get) Token: 0x06009103 RID: 37123 RVA: 0x003EB12F File Offset: 0x003E932F
		// (set) Token: 0x06009104 RID: 37124 RVA: 0x003EB138 File Offset: 0x003E9338
		internal SPLimitedWebPartManager LimitedWebPartManager
		{
			get
			{
				return this._limitedWebPartManager;
			}
			set
			{
				if (value != null)
				{
					this.PromoteStateIntoAspWebPart(value.WebPartManager, null);
				}
				this._limitedWebPartManager = value;
			}
		}

		// Token: 0x06009105 RID: 37125 RVA: 0x003EB160 File Offset: 0x003E9360
		internal void PromoteStateIntoAspWebPart(SPWebPartManager manager, string[] links)
		{
			if (base.WebPartManager == null && manager != null && !this.m_statePromoted)
			{
				if (links != null && !this._connectionsLinksFixedUp && this._serializedAttachedPropertiesShared != null)
				{
					SPSerializationBinderBase spserializationBinderBase = new SPSerializationBinder(manager);
					ArrayList arrayList = (ArrayList)Utility.DeserializeStringToObject(spserializationBinderBase, this._serializedAttachedPropertiesShared);
					int count = arrayList.Count;
					int i = 0;
					while (i < count)
					{
						string text = (string)arrayList[i++];
						object obj = arrayList[i++];
						if (string.Compare(text, "SPConnectionsShared") == 0)
						{
							WebPart.GetNextLinkHelper getNextLinkHelper = new WebPart.GetNextLinkHelper(links);
							BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLinkMethod = new BinaryWebPartSerializerHelper.GetNextLinkMethod(getNextLinkHelper.GetNextLink);
							obj = BinaryWebPartSerializerHelper.UpdateLinks(obj, getNextLinkMethod);
						}
					}
					this._serializedAttachedPropertiesShared = Utility.SerializeObjectToString(spserializationBinderBase, arrayList);
					this._connectionsLinksFixedUp = true;
					this._attachedProperties = null;
				}
				manager.SetZoneID(this, Utility.GetMemberString(this._zoneID), false);
				manager.SetZoneIndex(this, (this._partOrder < 0) ? 0 : this._partOrder);
				manager.SetIsClosed(this, !this._isIncluded, false);
				this._webPartManager = manager;
				this.m_statePromoted = true;
			}
		}

		// Token: 0x17002B8D RID: 11149
		// (get) Token: 0x06009106 RID: 37126 RVA: 0x003EB282 File Offset: 0x003E9482
		// (set) Token: 0x06009107 RID: 37127 RVA: 0x003EB28A File Offset: 0x003E948A
		internal SPWebPartCollection ParentCollection
		{
			get
			{
				return this._parentCollection;
			}
			set
			{
				this._parentCollection = value;
			}
		}

		// Token: 0x17002B8E RID: 11150
		// (get) Token: 0x06009108 RID: 37128 RVA: 0x003EB293 File Offset: 0x003E9493
		// (set) Token: 0x06009109 RID: 37129 RVA: 0x003EB29B File Offset: 0x003E949B
		[XmlElement("ID")]
		[Browsable(false)]
		[WebPartStorage(Storage = Storage.Shared)]
		public override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		// Token: 0x17002B8F RID: 11151
		// (get) Token: 0x0600910A RID: 37130 RVA: 0x003EB2A4 File Offset: 0x003E94A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		public Guid StorageKey
		{
			get
			{
				return this._storageKey;
			}
		}

		// Token: 0x17002B90 RID: 11152
		// (set) Token: 0x0600910B RID: 37131 RVA: 0x003EB2AC File Offset: 0x003E94AC
		internal Guid StorageKeyInternal
		{
			set
			{
				this._storageKey = value;
				this._storageKeyAsString = this._storageKey.ToString();
				this._storageKeyAsId = "g_" + this._storageKeyAsString.Replace('-', '_');
				if (string.IsNullOrEmpty(base.ID))
				{
					base.ID = this._storageKeyAsId;
				}
			}
		}

		// Token: 0x17002B91 RID: 11153
		// (get) Token: 0x0600910C RID: 37132 RVA: 0x003EB310 File Offset: 0x003E9510
		internal string StorageKeyAsString
		{
			get
			{
				if (this._storageKeyAsString.Length <= 0)
				{
					return Guid.Empty.ToString();
				}
				return this._storageKeyAsString;
			}
		}

		// Token: 0x17002B92 RID: 11154
		// (get) Token: 0x0600910D RID: 37133 RVA: 0x003EB345 File Offset: 0x003E9545
		protected virtual bool OverflowAuto
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002B93 RID: 11155
		// (get) Token: 0x0600910E RID: 37134 RVA: 0x003EB348 File Offset: 0x003E9548
		internal bool OverFlowAutoInternal
		{
			get
			{
				return this.OverflowAuto;
			}
		}

		// Token: 0x17002B94 RID: 11156
		// (get) Token: 0x0600910F RID: 37135 RVA: 0x003EB350 File Offset: 0x003E9550
		// (set) Token: 0x06009110 RID: 37136 RVA: 0x003EB3B7 File Offset: 0x003E95B7
		internal SPWeb Web
		{
			get
			{
				if (this._web == null)
				{
					SPWebPartManager webPartManager = this.WebPartManager;
					if (webPartManager != null)
					{
						this._web = webPartManager.Web;
					}
					else if (this.ParentCollection != null)
					{
						this._web = this.ParentCollection.Web;
					}
					else if (this.Context != null)
					{
						this._web = SPControl.GetContextWeb(this.Context);
					}
				}
				return this._web;
			}
			set
			{
				this._web = value;
			}
		}

		// Token: 0x17002B95 RID: 11157
		// (get) Token: 0x06009111 RID: 37137 RVA: 0x003EB3C0 File Offset: 0x003E95C0
		// (set) Token: 0x06009112 RID: 37138 RVA: 0x003EB3C8 File Offset: 0x003E95C8
		[Browsable(false)]
		[XmlElement("Connections", IsNullable = false)]
		[WebPartStorage(Storage = Storage.Shared)]
		public string Connections
		{
			get
			{
				return this._connections;
			}
			set
			{
				this._connections = value;
			}
		}

		// Token: 0x17002B96 RID: 11158
		// (get) Token: 0x06009113 RID: 37139 RVA: 0x003EB3D1 File Offset: 0x003E95D1
		// (set) Token: 0x06009114 RID: 37140 RVA: 0x003EB3D9 File Offset: 0x003E95D9
		internal bool IsExporting
		{
			get
			{
				return this._isExporting;
			}
			set
			{
				this._isExporting = value;
			}
		}

		// Token: 0x17002B97 RID: 11159
		// (get) Token: 0x06009115 RID: 37141 RVA: 0x003EB3E2 File Offset: 0x003E95E2
		internal WebPartConnector Connector
		{
			get
			{
				if (this._connector == null)
				{
					this._connector = new WebPartConnector(this);
				}
				return this._connector;
			}
		}

		// Token: 0x17002B98 RID: 11160
		// (get) Token: 0x06009116 RID: 37142 RVA: 0x003EB3FE File Offset: 0x003E95FE
		internal ArrayList InterfaceProperties
		{
			get
			{
				return this.Connector.InterfaceProperties;
			}
		}

		// Token: 0x17002B99 RID: 11161
		// (get) Token: 0x06009117 RID: 37143 RVA: 0x003EB40B File Offset: 0x003E960B
		[DefaultValue(null)]
		[XmlAnyElement]
		[WebPartStorage(Storage.Shared)]
		[TypeConverter(typeof(WebPartXmlElementCollectionConverter))]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public UnknownXmlElementCollection UnknownXmlElements
		{
			get
			{
				if (this._unknownXmlElements == null)
				{
					this._unknownXmlElements = new UnknownXmlElementCollection();
				}
				return this._unknownXmlElements;
			}
		}

		// Token: 0x17002B9A RID: 11162
		// (get) Token: 0x06009118 RID: 37144 RVA: 0x003EB426 File Offset: 0x003E9626
		// (set) Token: 0x06009119 RID: 37145 RVA: 0x003EB42E File Offset: 0x003E962E
		[XmlElement("AttachedPropertiesShared")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(null)]
		[Browsable(false)]
		public string SerializedAttachedPropertiesShared
		{
			get
			{
				return this._serializedAttachedPropertiesShared;
			}
			set
			{
				this._serializedAttachedPropertiesShared = value;
			}
		}

		// Token: 0x17002B9B RID: 11163
		// (get) Token: 0x0600911A RID: 37146 RVA: 0x003EB437 File Offset: 0x003E9637
		// (set) Token: 0x0600911B RID: 37147 RVA: 0x003EB43F File Offset: 0x003E963F
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.Personal)]
		[XmlElement("AttachedPropertiesUser")]
		public string SerializedAttachedPropertiesUser
		{
			get
			{
				return this._serializedAttachedPropertiesUser;
			}
			set
			{
				this._serializedAttachedPropertiesUser = value;
			}
		}

		// Token: 0x17002B9C RID: 11164
		// (get) Token: 0x0600911C RID: 37148 RVA: 0x003EB448 File Offset: 0x003E9648
		// (set) Token: 0x0600911D RID: 37149 RVA: 0x003EB450 File Offset: 0x003E9650
		[WebPartStorage(Storage.None)]
		public virtual string CssStyleSheet
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this._styleSheet;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this._styleSheet = value;
			}
		}

		// Token: 0x0600911E RID: 37150 RVA: 0x003EB45C File Offset: 0x003E965C
		internal IDictionary GetAttachedProperties()
		{
			if (this._attachedProperties == null)
			{
				int num = 0;
				int num2 = 0;
				ArrayList arrayList = null;
				ArrayList arrayList2 = null;
				if (this._serializedAttachedPropertiesShared != null || this._serializedAttachedPropertiesUser != null)
				{
					if (this.WebPartManager != null)
					{
						SPSerializationBinderBase spserializationBinderBase = new SPSerializationBinder(this.WebPartManager);
						if (this._serializedAttachedPropertiesShared != null)
						{
							arrayList = (ArrayList)Utility.DeserializeStringToObject(spserializationBinderBase, this._serializedAttachedPropertiesShared);
							num = arrayList.Count;
						}
						if (this._serializedAttachedPropertiesUser != null)
						{
							arrayList2 = (ArrayList)Utility.DeserializeStringToObject(spserializationBinderBase, this._serializedAttachedPropertiesUser);
							num2 = arrayList2.Count;
						}
					}
					else
					{
						ULS.SendTraceTag(3981539U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "WebPartManager is NULL when initializing GetAttachedProperties");
					}
				}
				if (num + num2 >= 1)
				{
					this._attachedProperties = new HybridDictionary((num + num2) / 2);
					int i = 0;
					while (i < num)
					{
						string text = (string)arrayList[i++];
						object obj = arrayList[i++];
						SPAttachedProperty spattachedProperty = new SPAttachedProperty(obj, true, PersonalizationScope.Shared);
						this._attachedProperties[text] = spattachedProperty;
					}
					i = 0;
					while (i < num2)
					{
						string text2 = (string)arrayList2[i++];
						object obj2 = arrayList2[i++];
						SPAttachedProperty spattachedProperty2 = new SPAttachedProperty(obj2, true, PersonalizationScope.User);
						this._attachedProperties[text2] = spattachedProperty2;
					}
				}
			}
			return this._attachedProperties;
		}

		// Token: 0x0600911F RID: 37151 RVA: 0x003EB5AE File Offset: 0x003E97AE
		internal IDictionary CreateAttachedPropertyDictionary()
		{
			this._attachedProperties = new HybridDictionary();
			return this._attachedProperties;
		}

		// Token: 0x06009120 RID: 37152 RVA: 0x003EB5C1 File Offset: 0x003E97C1
		internal void DeleteAttachedPropertyDictionary()
		{
			this._attachedProperties = null;
		}

		// Token: 0x06009121 RID: 37153 RVA: 0x003EB5CC File Offset: 0x003E97CC
		internal void DemoteAttachedProperties(SPSerializationBinderBase binder, PersonalizationScope scope, ref ArrayList links)
		{
			if (this._attachedProperties == null)
			{
				return;
			}
			bool flag = this.Web != null && this.Web.IsMultilingual;
			ArrayList arrayList = null;
			ArrayList arrayList2 = null;
			foreach (object obj in this._attachedProperties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				SPAttachedProperty spattachedProperty = (SPAttachedProperty)dictionaryEntry.Value;
				if (spattachedProperty != null)
				{
					if (spattachedProperty.IsPersonalizable)
					{
						if (spattachedProperty.Scope == PersonalizationScope.User)
						{
							if (arrayList2 == null)
							{
								arrayList2 = new ArrayList(20);
							}
							arrayList2.Add((string)dictionaryEntry.Key);
							arrayList2.Add(spattachedProperty.Value);
						}
						else
						{
							if (arrayList == null)
							{
								arrayList = new ArrayList(20);
							}
							string text = (string)dictionaryEntry.Key;
							if (PersonalizationScope.Shared == scope && string.Compare(text, "SPConnectionsShared", true, CultureInfo.InvariantCulture) == 0)
							{
								spattachedProperty.Value = BinaryWebPartSerializerHelper.ExtractLinks(text, spattachedProperty.Value, true, false, this.WebPartManager, ref links);
							}
							arrayList.Add(text);
							arrayList.Add(spattachedProperty.Value);
						}
					}
					else
					{
						string text2 = (string)dictionaryEntry.Key;
						if (scope == PersonalizationScope.Shared && text2.EndsWith("Resource", StringComparison.OrdinalIgnoreCase))
						{
							Type type = base.GetType();
							text2 = text2.Remove(text2.Length - 8);
							MemberInfo[] member = type.GetMember(text2);
							if (member.Length != 0)
							{
								PropertyInfo propertyInfo = (PropertyInfo)member[0];
								object value = propertyInfo.GetValue(this, null);
								SPUserResource spuserResource = (flag ? this.Web.UserResources["_WP{" + this.StorageKey.ToString() + "}" + text2] : null);
								string text3 = ((spuserResource != null) ? spuserResource.Value : SPUtility.GetLocalizedString((spattachedProperty.Value is XmlNode) ? ((XmlNode)spattachedProperty.Value).InnerText : (spattachedProperty.Value as string), null, (uint)CultureInfo.CurrentUICulture.LCID));
								XmlNode xmlNode = value as XmlNode;
								string text4;
								if (xmlNode != null)
								{
									text4 = xmlNode.InnerText;
								}
								else
								{
									text4 = value as string;
								}
								bool flag2 = true;
								if (string.Compare(text3, text4, false, CultureInfo.CurrentUICulture) != 0)
								{
									if (flag)
									{
										if (spuserResource == null)
										{
											spuserResource = new SPUserResource("_WP{" + this.StorageKey.ToString() + "}" + text2, text4, SPResourceType.MultiLine, this.Web, null, CultureInfo.CurrentUICulture, false);
											this.Web.UserResources.Add(spuserResource);
										}
										else
										{
											spuserResource.Value = text4;
											spuserResource.UpdateInternal();
										}
										if ((ulong)this.Web.Language == (ulong)((long)CultureInfo.CurrentUICulture.LCID))
										{
											flag2 = false;
											spattachedProperty.Value = value;
										}
									}
									else
									{
										flag2 = false;
									}
								}
								if (flag2)
								{
									propertyInfo.SetValue(this, spattachedProperty.Value, null);
								}
							}
						}
					}
				}
			}
			this._serializedAttachedPropertiesUser = Utility.SerializeObjectToString(binder, arrayList2);
			this._serializedAttachedPropertiesShared = Utility.SerializeObjectToString(binder, arrayList);
		}

		// Token: 0x06009122 RID: 37154 RVA: 0x003EB914 File Offset: 0x003E9B14
		internal void LocalizePersonalizedProperties()
		{
			Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(base.GetType());
			foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> keyValuePair in personalizableProperties)
			{
				SPPersonalizablePropertyEntry value = keyValuePair.Value;
				object obj = value.GetValue(this);
				XmlNode xmlNode = obj as XmlNode;
				string text;
				if (xmlNode != null)
				{
					text = xmlNode.InnerText;
				}
				else
				{
					text = obj as string;
				}
				bool flag = value.GetMultilingualAttribute() != null && this.Web.IsMultilingual;
				if (flag || (!string.IsNullOrEmpty(text) && text.Contains("$Resources")))
				{
					if (flag)
					{
						SPUserResource spuserResource = null;
						if (this.Web != null)
						{
							spuserResource = this.Web.UserResources["_WP{" + this.StorageKey.ToString() + "}" + value.Name];
						}
						text = ((spuserResource != null) ? spuserResource.Value : SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID));
					}
					else
					{
						text = SPUtility.GetLocalizedString(text, null, this.Web.Language);
					}
					if (xmlNode != null)
					{
						xmlNode.InnerText = text;
						obj = xmlNode;
					}
					else
					{
						obj = text;
					}
					value.SetValue(this, obj);
				}
			}
		}

		// Token: 0x17002B9D RID: 11165
		// (get) Token: 0x06009124 RID: 37156 RVA: 0x003EBA91 File Offset: 0x003E9C91
		// (set) Token: 0x06009123 RID: 37155 RVA: 0x003EBA88 File Offset: 0x003E9C88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.None)]
		public bool UseDefaultStyles
		{
			get
			{
				return this._useDefaultStyles;
			}
			set
			{
				this._useDefaultStyles = value;
			}
		}

		// Token: 0x17002B9E RID: 11166
		// (get) Token: 0x06009125 RID: 37157 RVA: 0x003EBA99 File Offset: 0x003E9C99
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Qualifier
		{
			get
			{
				return SPWebPartManager.GetQualifier(this);
			}
		}

		// Token: 0x17002B9F RID: 11167
		// (get) Token: 0x06009126 RID: 37158 RVA: 0x003EBAA1 File Offset: 0x003E9CA1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ClientName
		{
			get
			{
				return SPWebPartManager.GetClientName(this);
			}
		}

		// Token: 0x17002BA0 RID: 11168
		// (get) Token: 0x06009127 RID: 37159 RVA: 0x003EBAA9 File Offset: 0x003E9CA9
		internal string DomObjectID
		{
			get
			{
				return SPWebPartManager.GetDomObjectID(this);
			}
		}

		// Token: 0x17002BA1 RID: 11169
		// (get) Token: 0x06009128 RID: 37160 RVA: 0x003EBAB1 File Offset: 0x003E9CB1
		internal string WebPartZoneCellID
		{
			get
			{
				return "MSOZoneCell_" + this.DomObjectID;
			}
		}

		// Token: 0x17002BA2 RID: 11170
		// (get) Token: 0x06009129 RID: 37161 RVA: 0x003EBAC3 File Offset: 0x003E9CC3
		internal string WebPartTitleID
		{
			get
			{
				return "WebPartTitle" + this.Qualifier;
			}
		}

		// Token: 0x17002BA3 RID: 11171
		// (get) Token: 0x0600912A RID: 37162 RVA: 0x003EBAD5 File Offset: 0x003E9CD5
		internal string WebPartMenuID
		{
			get
			{
				return this.DomObjectID + "_Menu";
			}
		}

		// Token: 0x17002BA4 RID: 11172
		// (get) Token: 0x0600912B RID: 37163 RVA: 0x003EBAE7 File Offset: 0x003E9CE7
		// (set) Token: 0x0600912C RID: 37164 RVA: 0x003EBB13 File Offset: 0x003E9D13
		internal RenderMode RenderMode
		{
			get
			{
				if (this.m_ExplicitlySetRenderMode != RenderMode.NotSet)
				{
					return this.m_ExplicitlySetRenderMode;
				}
				if (this._inDesign)
				{
					return RenderMode.Design;
				}
				if (this.Parent is WebPartPreview)
				{
					return RenderMode.Preview;
				}
				return RenderMode.Browse;
			}
			set
			{
				this.m_ExplicitlySetRenderMode = value;
			}
		}

		// Token: 0x17002BA5 RID: 11173
		// (get) Token: 0x0600912D RID: 37165 RVA: 0x003EBB1C File Offset: 0x003E9D1C
		protected string ClassResourcePath
		{
			get
			{
				return SPWebPartManager.GetClassResourcePath(this.Web, base.GetType());
			}
		}

		// Token: 0x17002BA6 RID: 11174
		// (get) Token: 0x0600912E RID: 37166 RVA: 0x003EBB2F File Offset: 0x003E9D2F
		protected string ServerRelativeClassResourcePath
		{
			get
			{
				return SPWebPartManager.GetServerRelativeClassResourcePath(this.Web, base.GetType());
			}
		}

		// Token: 0x17002BA7 RID: 11175
		// (get) Token: 0x0600912F RID: 37167 RVA: 0x003EBB42 File Offset: 0x003E9D42
		// (set) Token: 0x06009130 RID: 37168 RVA: 0x003EBB4A File Offset: 0x003E9D4A
		[WebPartStorage(Storage.None)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Obsolete("Use Subtitle instead.")]
		public string Caption
		{
			get
			{
				return this._caption;
			}
			set
			{
				WebPart.TruncateStringProperty(ref value, WebPart.__webPartPropertySizeLimit);
				this._caption = value;
			}
		}

		// Token: 0x17002BA8 RID: 11176
		// (get) Token: 0x06009131 RID: 37169 RVA: 0x003EBB5F File Offset: 0x003E9D5F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Subtitle
		{
			get
			{
				return this._caption;
			}
		}

		// Token: 0x17002BA9 RID: 11177
		// (get) Token: 0x06009132 RID: 37170 RVA: 0x003EBB67 File Offset: 0x003E9D67
		[Obsolete("Use SPWebPartManager.GetPermissions instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Permissions Permissions
		{
			[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
			get
			{
				if (this.WebPartManager != null)
				{
					return this.WebPartManager.GetPermissions(this);
				}
				return Permissions.None;
			}
		}

		// Token: 0x17002BAA RID: 11178
		// (get) Token: 0x06009133 RID: 37171 RVA: 0x003EBB80 File Offset: 0x003E9D80
		[Obsolete("Use WebPartManager.DisplayMode instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool BrowserDesignMode
		{
			get
			{
				SPWebPartManager webPartManager = this.WebPartManager;
				return webPartManager != null && webPartManager.InDesignMode;
			}
		}

		// Token: 0x17002BAB RID: 11179
		// (get) Token: 0x06009134 RID: 37172 RVA: 0x003EBB9F File Offset: 0x003E9D9F
		[Obsolete("Use WebPartZone.ContainerWidth instead.")]
		protected string ContainerWidth
		{
			get
			{
				if (this.WebPartZone == null)
				{
					return string.Empty;
				}
				return this.WebPartZone.ContainerWidth;
			}
		}

		// Token: 0x17002BAC RID: 11180
		// (get) Token: 0x06009135 RID: 37173 RVA: 0x003EBBBA File Offset: 0x003E9DBA
		protected internal bool ShouldValidate
		{
			get
			{
				return SPWebPartManager.ShouldValidateWebPartProperties;
			}
		}

		// Token: 0x17002BAD RID: 11181
		// (get) Token: 0x06009136 RID: 37174 RVA: 0x003EBBC1 File Offset: 0x003E9DC1
		protected bool SerializeAll
		{
			get
			{
				return this._serializeAll;
			}
		}

		// Token: 0x17002BAE RID: 11182
		// (get) Token: 0x06009137 RID: 37175 RVA: 0x003EBBCC File Offset: 0x003E9DCC
		internal WebPart WebPartDefault
		{
			get
			{
				if (this._webPartDefault == null)
				{
					bool flag = false;
					bool flag2 = false;
					if (this.WebPartManager != null)
					{
						flag = this.WebPartManager.DisableSafeControlsCheck;
						if (this.WebPartManager.Web != null)
						{
							flag2 = this.WebPartManager.Web.IsAppWeb;
						}
					}
					TypeCacheEntry typeCacheEntry = this.Web.TypeCache[base.GetType(), flag2, flag];
					if (typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name] == null)
					{
						lock (typeCacheEntry)
						{
							typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name] = (WebPart)Activator.CreateInstance(base.GetType(), BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
						}
					}
					this._webPartDefault = (WebPart)typeCacheEntry.WebPartDefaults[CultureInfo.CurrentUICulture.Name];
				}
				return this._webPartDefault;
			}
		}

		// Token: 0x17002BAF RID: 11183
		// (get) Token: 0x06009138 RID: 37176 RVA: 0x003EBCC8 File Offset: 0x003E9EC8
		[Obsolete("Use Page.RegisterAsyncTask instead.")]
		protected bool WorkItemTimeout
		{
			get
			{
				return this._stale;
			}
		}

		// Token: 0x17002BB0 RID: 11184
		// (get) Token: 0x06009139 RID: 37177 RVA: 0x003EBCD0 File Offset: 0x003E9ED0
		internal bool CanUseLayout
		{
			get
			{
				return !(this is ErrorWebPart) && (this.WebPartZone != null && this.WebPartZone.AllowLayoutChange && this.WebPartZone.CanUseLayout && this.WebPartManager != null) && this.WebPartManager.GetPermissions(this) != Permissions.None;
			}
		}

		// Token: 0x17002BB1 RID: 11185
		// (get) Token: 0x0600913A RID: 37178 RVA: 0x003EBD25 File Offset: 0x003E9F25
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string EffectiveTitle
		{
			get
			{
				return WebPart.GetEffectiveTitle(this);
			}
		}

		// Token: 0x17002BB2 RID: 11186
		// (get) Token: 0x0600913B RID: 37179 RVA: 0x003EBD2D File Offset: 0x003E9F2D
		// (set) Token: 0x0600913C RID: 37180 RVA: 0x003EBD35 File Offset: 0x003E9F35
		internal string UniqueTitleForToolTip
		{
			get
			{
				return this._uniqueTitleForToolTip;
			}
			set
			{
				this._uniqueTitleForToolTip = value;
			}
		}

		// Token: 0x17002BB3 RID: 11187
		// (get) Token: 0x0600913D RID: 37181 RVA: 0x003EBD3E File Offset: 0x003E9F3E
		// (set) Token: 0x0600913E RID: 37182 RVA: 0x003EBD48 File Offset: 0x003E9F48
		protected internal bool SaveProperties
		{
			get
			{
				return this._saveProperties;
			}
			set
			{
				try
				{
					this.SetSavePropertiesInternal(value);
				}
				catch (Exception ex)
				{
					if (value && Utility.IsHttpGetRequest())
					{
						string text = string.Empty;
						if (this.WebPartManager != null && null != this.WebPartManager.FullUrl)
						{
							text = this.WebPartManager.FullUrl.ToString();
						}
						string @string = WebPartPageResource.GetString("FailedToSavePropertiesOnGetEventMsg", new object[]
						{
							text,
							base.GetType().AssemblyQualifiedName,
							ex.Message
						});
						ULSEvent.eventULS7050.Send(@string);
					}
					throw;
				}
			}
		}

		// Token: 0x0600913F RID: 37183 RVA: 0x003EBDF0 File Offset: 0x003E9FF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		private void SetSavePropertiesInternal(bool dirty)
		{
			if (dirty && !this.InAfterDeserialize)
			{
				this.ThrowIfSaveWouldFail();
			}
			if (dirty && Utility.IsHttpGetRequest())
			{
				this.SetSavePropertiesOnGet(dirty);
				return;
			}
			this._saveProperties = dirty;
		}

		// Token: 0x17002BB4 RID: 11188
		// (get) Token: 0x06009140 RID: 37184 RVA: 0x003EBE1C File Offset: 0x003EA01C
		// (set) Token: 0x06009141 RID: 37185 RVA: 0x003EBE24 File Offset: 0x003EA024
		internal bool SaveSomeProperties
		{
			get
			{
				return this._saveSomeProperties;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (value && Utility.IsHttpGetRequest())
				{
					this.SetSaveSomePropertiesOnGet(value);
					return;
				}
				this._saveSomeProperties = value;
			}
		}

		// Token: 0x17002BB5 RID: 11189
		// (get) Token: 0x06009142 RID: 37186 RVA: 0x003EBE3F File Offset: 0x003EA03F
		// (set) Token: 0x06009143 RID: 37187 RVA: 0x003EBE47 File Offset: 0x003EA047
		internal bool IgnoreLayoutLocked
		{
			get
			{
				return this._ignoreLayoutLocked;
			}
			set
			{
				this._ignoreLayoutLocked = value;
			}
		}

		// Token: 0x17002BB6 RID: 11190
		// (get) Token: 0x06009144 RID: 37188 RVA: 0x003EBE50 File Offset: 0x003EA050
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Storage EffectiveStorage
		{
			[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
			get
			{
				if (this.WebPartManager == null || !this.WebPartManager.IsWebPartOnPage(this))
				{
					return Storage.None;
				}
				if (PersonalizationScope.Shared != this.WebPartManager.Scope)
				{
					return Storage.Personal;
				}
				return Storage.Shared;
			}
		}

		// Token: 0x17002BB7 RID: 11191
		// (get) Token: 0x06009146 RID: 37190 RVA: 0x003EBE84 File Offset: 0x003EA084
		// (set) Token: 0x06009145 RID: 37189 RVA: 0x003EBE7B File Offset: 0x003EA07B
		internal EffectedProperties IsDirty
		{
			get
			{
				return this._isDirty;
			}
			set
			{
				this._isDirty = value;
			}
		}

		// Token: 0x17002BB8 RID: 11192
		// (get) Token: 0x06009148 RID: 37192 RVA: 0x003EBE95 File Offset: 0x003EA095
		// (set) Token: 0x06009147 RID: 37191 RVA: 0x003EBE8C File Offset: 0x003EA08C
		internal bool InAfterDeserialize
		{
			get
			{
				return this._inAfterDeserialize;
			}
			set
			{
				this._inAfterDeserialize = value;
			}
		}

		// Token: 0x17002BB9 RID: 11193
		// (get) Token: 0x06009149 RID: 37193 RVA: 0x003EBEA0 File Offset: 0x003EA0A0
		internal IDictionary ConnectionAgents
		{
			get
			{
				if (this._connectionAgents == null)
				{
					this._connectionAgents = new HybridDictionary();
					foreach (object obj in this.Connector.InterfaceProperties)
					{
						InterfaceProperties interfaceProperties = (InterfaceProperties)obj;
						string interfaceName = interfaceProperties.InterfaceName;
						if (interfaceName != null && interfaceName.Length > 0 && this._connectionAgents[interfaceName] == null && (interfaceProperties.RunAtOptions == ConnectionRunAt.Server || interfaceProperties.RunAtOptions == ConnectionRunAt.ServerAndClient))
						{
							ConnectionAgent connectionAgent = this.CreateConnectionAgentByInterfaceName(interfaceName);
							if (connectionAgent != null)
							{
								this._connectionAgents.Add(interfaceName, connectionAgent);
							}
						}
					}
				}
				return this._connectionAgents;
			}
		}

		// Token: 0x17002BBA RID: 11194
		// (get) Token: 0x0600914A RID: 37194 RVA: 0x003EBF64 File Offset: 0x003EA164
		internal ConsumerConnectionPointCollection ConsumerConnectionPointsOnConnectionAgent
		{
			get
			{
				if (this._consumerConnectionPointsOnConnectionAgent == null)
				{
					ArrayList arrayList = new ArrayList();
					foreach (object obj in this.Connector.InterfaceProperties)
					{
						InterfaceProperties interfaceProperties = (InterfaceProperties)obj;
						string interfaceName = interfaceProperties.InterfaceName;
						if (!interfaceProperties.IsProvider)
						{
							ConnectionPoint connectionPoint = this.CreateAgentConnectionPoint(interfaceName);
							if (connectionPoint != null)
							{
								arrayList.Add(connectionPoint);
							}
						}
					}
					this._consumerConnectionPointsOnConnectionAgent = new ConsumerConnectionPointCollection(arrayList);
				}
				return this._consumerConnectionPointsOnConnectionAgent;
			}
		}

		// Token: 0x17002BBB RID: 11195
		// (get) Token: 0x0600914B RID: 37195 RVA: 0x003EC004 File Offset: 0x003EA204
		internal ProviderConnectionPointCollection ProviderConnectionPointsOnConnectionAgent
		{
			get
			{
				if (this._providerConnectionPointsOnConnectionAgent == null)
				{
					ArrayList arrayList = new ArrayList();
					foreach (object obj in this.Connector.InterfaceProperties)
					{
						InterfaceProperties interfaceProperties = (InterfaceProperties)obj;
						string interfaceName = interfaceProperties.InterfaceName;
						if (interfaceProperties.IsProvider)
						{
							ConnectionPoint connectionPoint = this.CreateAgentConnectionPoint(interfaceName);
							if (connectionPoint != null)
							{
								arrayList.Add(connectionPoint);
							}
						}
					}
					this._providerConnectionPointsOnConnectionAgent = new ProviderConnectionPointCollection(arrayList);
				}
				return this._providerConnectionPointsOnConnectionAgent;
			}
		}

		// Token: 0x0600914C RID: 37196 RVA: 0x003EC0A4 File Offset: 0x003EA2A4
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetSavePropertiesOnGet(bool value)
		{
			this._saveProperties = value;
		}

		// Token: 0x0600914D RID: 37197 RVA: 0x003EC0AD File Offset: 0x003EA2AD
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetSaveSomePropertiesOnGet(bool value)
		{
			this._saveSomeProperties = value;
		}

		// Token: 0x0600914E RID: 37198 RVA: 0x003EC0B8 File Offset: 0x003EA2B8
		protected WebPart()
		{
			base.Load += this.OnWebPartMenuCreate;
			base.ExportMode = WebPartExportMode.All;
			base.HelpMode = WebPartHelpMode.Modeless;
		}

		// Token: 0x0600914F RID: 37199 RVA: 0x003EC170 File Offset: 0x003EA370
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x06009150 RID: 37200 RVA: 0x003EC178 File Offset: 0x003EA378
		internal void CleanupDuplicateProperties(TypeCacheEntry tce)
		{
			int count = this.UnknownXmlElements.Count;
			while (0 < count--)
			{
				XmlElement xmlElement = this.UnknownXmlElements[count];
				TypeCacheEntry.PropertyMapping propertyMapping = tce.DwpNamespaces[xmlElement.LocalName.ToLower(CultureInfo.InvariantCulture)] as TypeCacheEntry.PropertyMapping;
				if (propertyMapping != null && string.Compare(xmlElement.NamespaceURI, propertyMapping.Namespace, true, CultureInfo.InvariantCulture) == 0)
				{
					this.UnknownXmlElements.RemoveAt(count);
				}
			}
		}

		// Token: 0x06009151 RID: 37201 RVA: 0x003EC1F4 File Offset: 0x003EA3F4
		internal static WebPart ParseXml(XmlReader reader, Type type, string[] links, SPWeb spWeb)
		{
			if (!type.IsSubclassOf(typeof(WebPart)))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NotAWebPart", new object[]
				{
					type.FullName,
					typeof(WebPart).FullName
				}));
			}
			WebPart webPart2;
			try
			{
				TypeCacheEntry typeCacheEntry = spWeb.TypeCache[type, spWeb != null && spWeb.IsAppWeb, false];
				XmlSerializer xmlSerializer = typeCacheEntry.XmlSerializer;
				WebPart webPart = (WebPart)xmlSerializer.Deserialize(reader);
				if (webPart != null)
				{
					SPWebPartManager webPartManager = spWeb.WebPartManager;
					WebPart.DoPostDeserializationTasks(webPart, webPartManager, links, typeCacheEntry);
				}
				webPart2 = webPart;
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			catch (SPException ex)
			{
				throw new WebPartPageUserException(ex.Message, ex);
			}
			catch (Exception ex2)
			{
				Exception ex3 = ex2;
				while (ex3.InnerException != null)
				{
					ex3 = ex3.InnerException;
					if (ex3 is WebPartPageUserException || ex3 is SecurityException || ex3 is PolicyException)
					{
						throw;
					}
				}
				throw new WebPartPageUserException(WebPartPageResource.GetString("CannotDeserialize"), ex2);
			}
			return webPart2;
		}

		// Token: 0x06009152 RID: 37202 RVA: 0x003EC318 File Offset: 0x003EA518
		internal static void DoPostDeserializationTasks(WebPart webPart, SPWebPartManager manager, string[] links, TypeCacheEntry tce)
		{
			if (manager != null)
			{
				manager.RegisterWebPart(webPart, true);
				webPart.PromoteStateIntoAspWebPart(manager, links);
			}
			ITrackingPersonalizable trackingPersonalizable = webPart as ITrackingPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginLoad();
			}
			if (tce != null)
			{
				webPart.CleanupDuplicateProperties(tce);
			}
			try
			{
				webPart.InAfterDeserialize = true;
				webPart.AfterDeserialize();
				webPart.InAfterDeserialize = false;
				if (webPart.SaveProperties)
				{
					webPart.IsDirty = EffectedProperties.All;
					webPart.SaveProperties = false;
				}
			}
			catch
			{
				webPart.InAfterDeserialize = false;
			}
		}

		// Token: 0x06009153 RID: 37203 RVA: 0x003EC398 File Offset: 0x003EA598
		internal static WebPart Parse(string s, Type type, string[] links, SPWeb spWeb)
		{
			return WebPart.ParseXml(new XmlTextReader(new StringReader(s))
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, type, null, spWeb);
		}

		// Token: 0x06009154 RID: 37204 RVA: 0x003EC3C8 File Offset: 0x003EA5C8
		internal static WebPart ParseCompressed(SPWebPartManager manager, XmlNamespaceManager xmlnsManager, byte[] personal, byte[] global, string[] links, Type type, SPWeb spWeb)
		{
			WebPart webPart;
			if (personal != null || global != null)
			{
				XmlReader xmlReader = new CompressedXmlReader(xmlnsManager, personal, global);
				webPart = WebPart.ParseXml(xmlReader, type, links, spWeb);
			}
			else if (type == typeof(ListViewWebPart))
			{
				webPart = new ListViewWebPart();
			}
			else if (type == typeof(ListFormWebPart))
			{
				webPart = new ListFormWebPart();
			}
			else
			{
				webPart = (WebPart)Activator.CreateInstance(type, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
			}
			webPart.PromoteStateIntoAspWebPart(manager, links);
			return webPart;
		}

		// Token: 0x06009155 RID: 37205 RVA: 0x003EC44A File Offset: 0x003EA64A
		private void SerializeXml(XmlWriter writer, XmlSerializer xmls, bool shouldSerializeAll)
		{
			this._serializeAll = shouldSerializeAll;
			xmls.Serialize(writer, this);
		}

		// Token: 0x06009156 RID: 37206 RVA: 0x003EC45C File Offset: 0x003EA65C
		private byte[] WriteXmlAsBytes(XmlSerializer xmls)
		{
			byte[] array = null;
			MemoryStream memoryStream = new MemoryStream();
			CompressedXmlWriter compressedXmlWriter = new CompressedXmlWriter(memoryStream);
			this.SerializeXml(compressedXmlWriter, xmls, false);
			if (!compressedXmlWriter.IsEmpty)
			{
				array = memoryStream.ToArray();
			}
			if (array != null && Utility.ConfigSettings.PropertySizeLimit >= 0 && array.Length > Utility.ConfigSettings.PropertySizeLimit)
			{
				throw new PropertySizeLimitException(WebPartPageResource.GetString("PropertySizeLimit"));
			}
			return array;
		}

		// Token: 0x06009157 RID: 37207 RVA: 0x003EC4B8 File Offset: 0x003EA6B8
		internal byte[] WriteXmlGlobal(bool disableSafeControlsCheck)
		{
			XmlSerializer xmlSerializerGlobal = this.Web.TypeCache[base.GetType(), this.Web.IsAppWeb, disableSafeControlsCheck].XmlSerializerGlobal;
			return this.WriteXmlAsBytes(xmlSerializerGlobal);
		}

		// Token: 0x06009158 RID: 37208 RVA: 0x003EC4F4 File Offset: 0x003EA6F4
		internal byte[] WriteXmlPersonal(bool disableSafeControlsCheck)
		{
			XmlSerializer xmlSerializerPersonal = this.Web.TypeCache[base.GetType(), this.Web.IsAppWeb, disableSafeControlsCheck].XmlSerializerPersonal;
			return this.WriteXmlAsBytes(xmlSerializerPersonal);
		}

		// Token: 0x06009159 RID: 37209 RVA: 0x003EC530 File Offset: 0x003EA730
		internal string WriteXml()
		{
			return this.WriteXml(false);
		}

		// Token: 0x0600915A RID: 37210 RVA: 0x003EC53C File Offset: 0x003EA73C
		internal string WriteXml(bool shouldExcludeSpecialProperties)
		{
			string text = null;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				this.SerializeWebPartXml(shouldExcludeSpecialProperties, stringWriter);
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x0600915B RID: 37211 RVA: 0x003EC584 File Offset: 0x003EA784
		internal string WriteXmlAsUtf8(bool shouldExcludeSpecialProperties)
		{
			char[] array = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					this.SerializeWebPartXml(shouldExcludeSpecialProperties, streamWriter);
					UTF8Encoding utf8Encoding = new UTF8Encoding(true);
					array = utf8Encoding.GetChars((streamWriter.BaseStream as MemoryStream).ToArray());
				}
			}
			return new string(array);
		}

		// Token: 0x0600915C RID: 37212 RVA: 0x003EC600 File Offset: 0x003EA800
		private void SerializeWebPartXml(bool shouldExcludeSpecialProperties, TextWriter writer)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(writer);
			xmlTextWriter.Formatting = Formatting.Indented;
			bool flag = this.Web != null && this.Web.WebPartManager != null && this.Web.WebPartManager.PersonalizationMode;
			XmlSerializer xmlSerializer = ((shouldExcludeSpecialProperties && flag && !this.ExportControlledProperties) ? this.Web.TypeCache[base.GetType(), this.Web.IsAppWeb, false].XmlNoSpecialSerializer : this.Web.TypeCache[base.GetType(), this.Web.IsAppWeb, false].XmlSerializer);
			this.SerializeXml(xmlTextWriter, xmlSerializer, true);
		}

		// Token: 0x0600915D RID: 37213 RVA: 0x003EC6AC File Offset: 0x003EA8AC
		internal static string GetClassResourceSubDir(AssemblyName assemblyName, bool globalAssembly, bool localPath)
		{
			string text = assemblyName.Name;
			if (globalAssembly)
			{
				string text2 = assemblyName.Version.ToString();
				string name = assemblyName.CultureInfo.Name;
				string text3 = null;
				string text4 = "{0:x2}";
				byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
				for (int i = 0; i < publicKeyToken.Length; i++)
				{
					text3 += string.Format(text4, publicKeyToken[i]);
				}
				if (text2 == null || text3 == null)
				{
					return null;
				}
				string text5 = text;
				text = string.Concat(new string[]
				{
					text5,
					localPath ? "\\" : "/",
					text2,
					"_",
					name,
					"_",
					text3
				});
			}
			return text;
		}

		// Token: 0x0600915E RID: 37214 RVA: 0x003EC770 File Offset: 0x003EA970
		public virtual void AfterDeserialize()
		{
		}

		// Token: 0x0600915F RID: 37215 RVA: 0x003EC772 File Offset: 0x003EA972
		public virtual bool ShouldSerializeTitle()
		{
			return this.SerializeAll || this.WebPartDefault.Title != this.Title;
		}

		// Token: 0x06009160 RID: 37216 RVA: 0x003EC794 File Offset: 0x003EA994
		public virtual bool ShouldSerializeFrameType()
		{
			return this.SerializeAll || this.WebPartDefault.FrameType != this.FrameType;
		}

		// Token: 0x06009161 RID: 37217 RVA: 0x003EC7B6 File Offset: 0x003EA9B6
		public virtual bool ShouldSerializeDescription()
		{
			return this.SerializeAll || this.WebPartDefault.Description != this.Description;
		}

		// Token: 0x06009162 RID: 37218 RVA: 0x003EC7D8 File Offset: 0x003EA9D8
		public virtual bool ShouldSerializeIsIncluded()
		{
			return this.SerializeAll;
		}

		// Token: 0x06009163 RID: 37219 RVA: 0x003EC7E0 File Offset: 0x003EA9E0
		public virtual bool ShouldSerializeZoneID()
		{
			return this.SerializeAll;
		}

		// Token: 0x06009164 RID: 37220 RVA: 0x003EC7E8 File Offset: 0x003EA9E8
		public virtual bool ShouldSerializePartOrder()
		{
			return this.SerializeAll;
		}

		// Token: 0x06009165 RID: 37221 RVA: 0x003EC7F0 File Offset: 0x003EA9F0
		public virtual bool ShouldSerializeFrameState()
		{
			return this.SerializeAll;
		}

		// Token: 0x06009166 RID: 37222 RVA: 0x003EC7F8 File Offset: 0x003EA9F8
		public virtual bool ShouldSerializeHeight()
		{
			return this.SerializeAll || this.WebPartDefault.Height != this.Height;
		}

		// Token: 0x06009167 RID: 37223 RVA: 0x003EC81A File Offset: 0x003EAA1A
		public virtual bool ShouldSerializeWidth()
		{
			return this.SerializeAll || this.WebPartDefault.Width != this.Width;
		}

		// Token: 0x06009168 RID: 37224 RVA: 0x003EC83C File Offset: 0x003EAA3C
		public virtual bool ShouldSerializeAllowRemove()
		{
			return this.SerializeAll || this.WebPartDefault.AllowClose != this.AllowClose;
		}

		// Token: 0x06009169 RID: 37225 RVA: 0x003EC85E File Offset: 0x003EAA5E
		public virtual bool ShouldSerializeAllowZoneChange()
		{
			return this.SerializeAll || this.WebPartDefault.AllowZoneChange != this.AllowZoneChange;
		}

		// Token: 0x0600916A RID: 37226 RVA: 0x003EC880 File Offset: 0x003EAA80
		public virtual bool ShouldSerializeAllowMinimize()
		{
			return this.SerializeAll || this.WebPartDefault.AllowMinimize != this.AllowMinimize;
		}

		// Token: 0x0600916B RID: 37227 RVA: 0x003EC8A2 File Offset: 0x003EAAA2
		public virtual bool ShouldSerializeAllowConnect()
		{
			return this.SerializeAll || this.WebPartDefault.AllowConnect != this.AllowConnect;
		}

		// Token: 0x0600916C RID: 37228 RVA: 0x003EC8C4 File Offset: 0x003EAAC4
		public virtual bool ShouldSerializeAllowEdit()
		{
			return this.SerializeAll || this.WebPartDefault.AllowEdit != this.AllowEdit;
		}

		// Token: 0x0600916D RID: 37229 RVA: 0x003EC8E6 File Offset: 0x003EAAE6
		public virtual bool ShouldSerializeAllowHide()
		{
			return this.SerializeAll || this.WebPartDefault.AllowHide != this.AllowHide;
		}

		// Token: 0x0600916E RID: 37230 RVA: 0x003EC908 File Offset: 0x003EAB08
		public virtual bool ShouldSerializeIsVisible()
		{
			return this.SerializeAll || this.WebPartDefault.IsVisible != this.IsVisible;
		}

		// Token: 0x0600916F RID: 37231 RVA: 0x003EC92A File Offset: 0x003EAB2A
		public virtual bool ShouldSerializeDetailLink()
		{
			return this.SerializeAll || this.WebPartDefault.DetailLink != this.DetailLink;
		}

		// Token: 0x06009170 RID: 37232 RVA: 0x003EC94C File Offset: 0x003EAB4C
		public virtual bool ShouldSerializeHelpLink()
		{
			return this.SerializeAll || this.WebPartDefault.HelpLink != this.HelpLink;
		}

		// Token: 0x06009171 RID: 37233 RVA: 0x003EC96E File Offset: 0x003EAB6E
		public virtual bool ShouldSerializeHelpMode()
		{
			return this.SerializeAll || this.WebPartDefault.HelpMode != this.HelpMode;
		}

		// Token: 0x06009172 RID: 37234 RVA: 0x003EC990 File Offset: 0x003EAB90
		public virtual bool ShouldSerializeDir()
		{
			return this.SerializeAll || this.WebPartDefault.Dir != this.Dir;
		}

		// Token: 0x06009173 RID: 37235 RVA: 0x003EC9B2 File Offset: 0x003EABB2
		public virtual bool ShouldSerializePartImageSmall()
		{
			return this.SerializeAll || this.WebPartDefault.PartImageSmall != this.PartImageSmall;
		}

		// Token: 0x06009174 RID: 37236 RVA: 0x003EC9D4 File Offset: 0x003EABD4
		public virtual bool ShouldSerializeMissingAssembly()
		{
			return this.SerializeAll || this.WebPartDefault.MissingAssembly != this.MissingAssembly;
		}

		// Token: 0x06009175 RID: 37237 RVA: 0x003EC9F6 File Offset: 0x003EABF6
		public virtual bool ShouldSerializePartImageLarge()
		{
			return this.SerializeAll || this.WebPartDefault.PartImageLarge != this.PartImageLarge;
		}

		// Token: 0x06009176 RID: 37238 RVA: 0x003ECA18 File Offset: 0x003EAC18
		public virtual bool ShouldSerializeIsIncludedFilter()
		{
			return this.SerializeAll || this.WebPartDefault.IsIncludedFilter != this.IsIncludedFilter;
		}

		// Token: 0x06009177 RID: 37239 RVA: 0x003ECA3A File Offset: 0x003EAC3A
		public virtual bool ShouldSerializeExportControlledProperties()
		{
			return (this.SerializeAll || this.WebPartDefault.ExportControlledProperties != this.ExportControlledProperties) && !this.IsExporting;
		}

		// Token: 0x06009178 RID: 37240 RVA: 0x003ECA62 File Offset: 0x003EAC62
		public virtual bool ShouldSerializeConnectionID()
		{
			return (this.SerializeAll || this.ConnectionID != Guid.Empty) && !this.IsExporting;
		}

		// Token: 0x06009179 RID: 37241 RVA: 0x003ECA89 File Offset: 0x003EAC89
		public bool ShouldSerializeConnections()
		{
			return this._connections != null && this._connections.Length > 0 && !this.IsExporting;
		}

		// Token: 0x0600917A RID: 37242 RVA: 0x003ECAAC File Offset: 0x003EACAC
		public virtual bool ShouldSerializeID()
		{
			return (this.SerializeAll || (this._webPartManager != null && this._webPartManager.HasSPWebPartConnection(this)) || (!string.IsNullOrEmpty(this.ID) && this.ID != this._storageKeyAsId)) && !this.IsExporting;
		}

		// Token: 0x0600917B RID: 37243 RVA: 0x003ECB04 File Offset: 0x003EAD04
		internal Uri GetFullURLPath(string url)
		{
			if (url == null || url.Length == 0)
			{
				return null;
			}
			try
			{
				Uri uri = SPAlternateUrl.ContextUri;
				if (uri == null)
				{
					uri = SPAlternateUrl.GetContextUri(this.Context);
				}
				return new Uri(SPUtility.AlternateServerUrlFromHttpRequestUrl(uri), url);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x0600917C RID: 37244 RVA: 0x003ECB60 File Offset: 0x003EAD60
		internal bool TryToGetFileFromDatabase(Uri fullUrl, out string output)
		{
			output = null;
			bool flag = false;
			if (null != fullUrl)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						output = this.Web.GetFileAsString(fullUrl.AbsoluteUri);
						flag = true;
					}
					catch (UnauthorizedAccessException)
					{
						output = SPResource.GetString("RequestAccessMessage1", new object[0]);
						flag = true;
					}
					catch
					{
						output = null;
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600917D RID: 37245 RVA: 0x003ECBEC File Offset: 0x003EADEC
		internal bool TryToGetFileAndTimeLevelFromDatabase(Uri fullUrl, out string output, out DateTime modifiedTime, out byte level)
		{
			output = null;
			modifiedTime = default(DateTime);
			level = 0;
			if (null != fullUrl)
			{
				try
				{
					this.Web.GetFileAndModifiedDateLevelAsString(fullUrl.AbsoluteUri, out output, out modifiedTime, out level);
					return true;
				}
				catch
				{
					output = null;
				}
				return false;
			}
			return false;
		}

		// Token: 0x17002BBC RID: 11196
		// (get) Token: 0x0600917E RID: 37246 RVA: 0x003ECC44 File Offset: 0x003EAE44
		internal PartChromeType EffectiveChromeType
		{
			get
			{
				this._effectiveChromeType = this.ChromeType;
				WebPartZone webPartZone = this.WebPartZone;
				if (webPartZone != null)
				{
					this._effectiveChromeType = webPartZone.GetEffectiveChromeType(this);
				}
				if (this._effectiveChromeType == PartChromeType.Default)
				{
					this._effectiveChromeType = PartChromeType.TitleAndBorder;
				}
				return this._effectiveChromeType;
			}
		}

		// Token: 0x17002BBD RID: 11197
		// (get) Token: 0x0600917F RID: 37247 RVA: 0x003ECC89 File Offset: 0x003EAE89
		[Obsolete("Use WebPartZone.GetEffectiveChromeType() instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public FrameType EffectiveFrameType
		{
			get
			{
				return WebPart.ConvertToWSSFrameType(this.EffectiveChromeType);
			}
		}

		// Token: 0x06009180 RID: 37248 RVA: 0x003ECC96 File Offset: 0x003EAE96
		internal void SetEffectiveChromeType(PartChromeType ct)
		{
			this._effectiveChromeType = ct;
		}

		// Token: 0x06009181 RID: 37249 RVA: 0x003ECC9F File Offset: 0x003EAE9F
		private void ThrowIfLayoutLocked()
		{
			if (!this._ignoreLayoutLocked && !SPWebPartManager.GetAllowLayoutChange(this))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("LayoutLocked"));
			}
		}

		// Token: 0x06009182 RID: 37250 RVA: 0x003ECCC4 File Offset: 0x003EAEC4
		protected override void OnInit(EventArgs e)
		{
			if (this._onInitFired)
			{
				return;
			}
			this._onInitFired = true;
			SPWebPartManager webPartManager = this.WebPartManager;
			if (string.IsNullOrEmpty(this._wpq))
			{
				if (webPartManager != null)
				{
					webPartManager.Register(this);
					this._wpq = WebPart.ComputeWebPartQualifier(webPartManager);
				}
				else
				{
					this._wpq = this.ClientID;
				}
			}
			this.InitializeCacheType(webPartManager);
			if (SPContext.Current != null && SPContext.Current.ShowRibbon(this.Page))
			{
				this.SetWebPartPageComponent();
			}
			base.OnInit(e);
		}

		// Token: 0x06009183 RID: 37251 RVA: 0x003ECD46 File Offset: 0x003EAF46
		internal static string ComputeWebPartQualifier(SPWebPartManager manager)
		{
			return WebPart.WebPartQualifier + Utility.IntToString(manager.NextWebPartId);
		}

		// Token: 0x06009184 RID: 37252 RVA: 0x003ECD5D File Offset: 0x003EAF5D
		protected void SetWebPartPageComponent()
		{
			this.PageComponent = this.CreateWebPartPageComponent();
		}

		// Token: 0x06009185 RID: 37253 RVA: 0x003ECD6B File Offset: 0x003EAF6B
		internal virtual SPWebPartPageComponent CreateWebPartPageComponent()
		{
			return new SPWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
		}

		// Token: 0x06009186 RID: 37254 RVA: 0x003ECD79 File Offset: 0x003EAF79
		protected override void OnDataBinding(EventArgs e)
		{
			if (this._onDataBindingFired)
			{
				return;
			}
			this._onDataBindingFired = true;
			base.OnDataBinding(e);
		}

		// Token: 0x06009187 RID: 37255 RVA: 0x003ECD94 File Offset: 0x003EAF94
		protected override void OnPreRender(EventArgs e)
		{
			if (this._onPreRenderFired)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.CssStyleSheet))
			{
				CssRegistration.Register(this, this.CssStyleSheet);
			}
			if (this.Web.UIVersion == 4)
			{
				ImageLink.AddImageToPage(Utility.MakeLayoutsRootServerRelative("images/wpmenuarrow.png"));
			}
			else
			{
				ImageLink.AddImageToPage(Utility.MakeLayoutsRootServerRelative("images/spcommon.png"));
			}
			this._onPreRenderFired = true;
			base.OnPreRender(e);
		}

		// Token: 0x06009188 RID: 37256 RVA: 0x003ECE00 File Offset: 0x003EB000
		protected override void OnUnload(EventArgs e)
		{
			if (this._onUnloadFired)
			{
				return;
			}
			this._onUnloadFired = true;
			base.OnUnload(e);
			SPWebPartManager webPartManager = this.WebPartManager;
			if ((this.SaveProperties || this.SaveSomeProperties) && webPartManager != null && webPartManager.IsWebPartOnPage(this))
			{
				SPLayoutProperties splayoutProperties = new SPLayoutProperties(webPartManager, this);
				if (this.SaveProperties)
				{
					this.SavePropertiesInternal(splayoutProperties);
				}
				else if (this.SaveSomeProperties)
				{
					this.SaveSomeChanges(splayoutProperties);
				}
			}
			if (webPartManager != null && this._partCache != null && this._cacheType == CacheType.Database && this.StorageKey != Guid.Empty)
			{
				DatabasePartCache databasePartCache = (DatabasePartCache)this._partCache;
				if (databasePartCache.needToSaveAll)
				{
					webPartManager.CacheWriteInternal(this.StorageKey, databasePartCache.GetCacheBlob(true), Storage.Shared);
				}
				if (databasePartCache.needToSaveUser)
				{
					webPartManager.CacheWriteInternal(this.StorageKey, databasePartCache.GetCacheBlob(false), Storage.Personal);
				}
			}
		}

		// Token: 0x06009189 RID: 37257 RVA: 0x003ECED9 File Offset: 0x003EB0D9
		private void OnWebPartMenuCreate(object sender, EventArgs s)
		{
			if (this.RenderMode != RenderMode.Preview && this.WebPartManager != null)
			{
				this.CreateWebPartMenu();
			}
		}

		// Token: 0x0600918A RID: 37258 RVA: 0x003ECEF2 File Offset: 0x003EB0F2
		private void OnWebPartPreRenderComplete(object sender, EventArgs args)
		{
			this.WaitForWebPartLoad();
		}

		// Token: 0x0600918B RID: 37259 RVA: 0x003ECEFC File Offset: 0x003EB0FC
		private void InheritProperties(WebPart webPartFrom, HashSet propertyNames)
		{
			Type type = base.GetType();
			if (type != webPartFrom.GetType())
			{
				throw new ArgumentException(WebPartPageResource.GetString("WebPartFormNotSameTypeAsThisError"));
			}
			foreach (PropertyInfo propertyInfo in type.GetProperties())
			{
				if (propertyNames.Contains(propertyInfo.Name))
				{
					if (propertyInfo.CanWrite)
					{
						propertyInfo.SetValue(this, propertyInfo.GetValue(webPartFrom, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture), BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
					}
					else if (string.Compare(propertyInfo.Name, "UnknownXmlElements", true, CultureInfo.InvariantCulture) == 0)
					{
						UnknownXmlElementCollection unknownXmlElementCollection = (UnknownXmlElementCollection)propertyInfo.GetValue(webPartFrom, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
						this._unknownXmlElements = unknownXmlElementCollection;
					}
				}
			}
		}

		// Token: 0x0600918C RID: 37260 RVA: 0x003ECFB8 File Offset: 0x003EB1B8
		protected override void AddParsedSubObject(object obj)
		{
			LiteralControl literalControl = obj as LiteralControl;
			if (literalControl != null && !this._hasParsedLiteralControlDWP)
			{
				string text = literalControl.Text;
				if (text.Trim().Length > 0)
				{
					SPWeb spweb;
					try
					{
						spweb = Utility.CurrentWeb();
					}
					catch (InvalidOperationException)
					{
						throw;
					}
					catch (Exception)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartChild"));
					}
					try
					{
						Type type = base.GetType();
						WebPart.EmbeddedXmlReader embeddedXmlReader = new WebPart.EmbeddedXmlReader(new StringReader(text), type, spweb);
						WebPart webPart = WebPart.ParseXml(embeddedXmlReader, type, null, spweb);
						if (webPart.UnknownXmlElements.Count > 0)
						{
							foreach (object obj2 in webPart.UnknownXmlElements)
							{
								XmlElement xmlElement = (XmlElement)obj2;
								if (xmlElement.NamespaceURI == "http://schemas.microsoft.com/WebPart/v2" && (string.Compare(xmlElement.Name, "Assembly", true, CultureInfo.InvariantCulture) == 0 || string.Compare(xmlElement.Name, "TypeName", true, CultureInfo.InvariantCulture) == 0))
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
								}
							}
						}
						this.InheritProperties(webPart, embeddedXmlReader.PropertyNames);
						this._hasParsedLiteralControlDWP = true;
						return;
					}
					catch (WebPartPageUserException)
					{
						if (SPContext.Current != null && !SPContext.Current.IsDesignTime)
						{
							throw;
						}
					}
					catch (Exception)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartChild"));
					}
				}
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x0600918D RID: 37261 RVA: 0x003ED160 File Offset: 0x003EB360
		public virtual void CreateWebPartMenu()
		{
		}

		// Token: 0x0600918E RID: 37262 RVA: 0x003ED164 File Offset: 0x003EB364
		public string GetDesignTimeHeader()
		{
			string text;
			string text2;
			WebPart.EnsureDesignTimeRender(this, this.WebPartZone, this.WebPartManager, this.Web, out text, out text2);
			return text;
		}

		// Token: 0x0600918F RID: 37263 RVA: 0x003ED190 File Offset: 0x003EB390
		public string GetDesignTimeFooter()
		{
			string text;
			string text2;
			WebPart.EnsureDesignTimeRender(this, this.WebPartZone, this.WebPartManager, this.Web, out text, out text2);
			return text2;
		}

		// Token: 0x06009190 RID: 37264 RVA: 0x003ED1BC File Offset: 0x003EB3BC
		internal static string GetFullDesignTimeHtml(WebPart webPart)
		{
			IDesignTimeHtmlProvider designTimeHtmlProvider = webPart as IDesignTimeHtmlProvider;
			string text = null;
			webPart._inDesign = true;
			webPart._noHeaderFooter = true;
			object obj = HttpContext.Current.Items["designRender"];
			HttpContext.Current.Items["designRender"] = true;
			if (designTimeHtmlProvider != null)
			{
				text = designTimeHtmlProvider.GetDesignTimeHtml();
			}
			string text2 = null;
			string text3 = null;
			WebPart.EnsureDesignTimeRender(webPart, webPart.WebPartZone, webPart.WebPartManager, webPart.Web, out text2, out text3);
			text = string.Concat(new string[]
			{
				text2,
				"<div id=\"WebPartContent\"",
				(text == null) ? " PreviewAvailable=\"false\">" : ">",
				text,
				"</div>",
				text3
			});
			webPart._inDesign = false;
			webPart._noHeaderFooter = false;
			HttpContext.Current.Items["designRender"] = obj;
			return text;
		}

		// Token: 0x06009191 RID: 37265 RVA: 0x003ED2A4 File Offset: 0x003EB4A4
		internal static void EnsureDesignTimeRender(WebPart webPart, WebPartZone zone, WebPartManager webPartManager, SPWeb web, out string designTimeHeaderHtml, out string designTimeFooterHtml)
		{
			SPChrome.SPChromeHelper spchromeHelper = new SPChrome.SPChromeHelper(zone, webPartManager, web, true);
			spchromeHelper.SetupForRender(webPart);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			spchromeHelper.RenderHeader(htmlTextWriter);
			designTimeHeaderHtml = stringWriter.ToString();
			stringWriter.GetStringBuilder().Length = 0;
			spchromeHelper.RenderFooter(htmlTextWriter);
			designTimeFooterHtml = stringWriter.ToString();
		}

		// Token: 0x06009192 RID: 37266 RVA: 0x003ED300 File Offset: 0x003EB500
		protected virtual void RenderWebPart(HtmlTextWriter output)
		{
			base.Render(output);
		}

		// Token: 0x06009193 RID: 37267 RVA: 0x003ED30C File Offset: 0x003EB50C
		internal static void DeleteMenuOptionClick(WebPart part, object sender, EventArgs eventArgs)
		{
			SPWebPartManager spwebPartManager = global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(part.Page) as SPWebPartManager;
			ToolPane toolPane = ((spwebPartManager != null) ? spwebPartManager.toolPane : null);
			if (toolPane != null && toolPane.SelectedAspWebPart == part)
			{
				toolPane.CloseToolPane();
			}
			if (part is WebPart)
			{
				if (spwebPartManager != null)
				{
					spwebPartManager.SPWebParts.Delete(((WebPart)part).StorageKey);
				}
				((WebPart)part)._isIncluded = false;
				return;
			}
			spwebPartManager.DeleteWebPartInternal(part);
		}

		// Token: 0x06009194 RID: 37268 RVA: 0x003ED380 File Offset: 0x003EB580
		internal static void MenuOptionClick(Microsoft.SharePoint.WebPartPages.Menu menu, WebPart part, string menuOptionID)
		{
			MenuItem menuItem = menu.MenuItems.ItemFromID(menuOptionID);
			if (menuItem != null)
			{
				menuItem.Click(part, null);
			}
		}

		// Token: 0x06009195 RID: 37269 RVA: 0x003ED3A8 File Offset: 0x003EB5A8
		protected override void Render(HtmlTextWriter writer)
		{
			SPChrome.SPChromeHelper spchromeHelper = null;
			if (this.WebPartZone == null && !this.SuppressWebPartChrome)
			{
				spchromeHelper = new SPChrome.SPChromeHelper(null, global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page), this.Web, this._inDesign);
				spchromeHelper.SetupForRender(this);
				spchromeHelper.RenderHeader(writer);
			}
			this.RenderWebPartInternal(writer);
			if (this.WebPartZone == null && !this.SuppressWebPartChrome)
			{
				spchromeHelper.RenderFooter(writer);
			}
		}

		// Token: 0x06009196 RID: 37270 RVA: 0x003ED411 File Offset: 0x003EB611
		private void RenderWebPartInternal(HtmlTextWriter writer)
		{
			if (this.ConnectionFailed && this._webPartManager.GetInterfaceGroups(this) != null)
			{
				this.RenderConnectionFailedMessage(writer);
				return;
			}
			if (this._stale)
			{
				this.RenderWorkItemTimeout(writer);
				return;
			}
			this.RenderWebPart(writer);
		}

		// Token: 0x06009197 RID: 37271 RVA: 0x003ED448 File Offset: 0x003EB648
		protected internal string ReplaceTokens(string input)
		{
			string text = string.Empty;
			if (this.WebPartManager != null)
			{
				text = SPWebPartManager.ReplaceTokens(this.WebPartManager.GetHttpContext(), this.WebPartManager.Web, this, input);
			}
			else if (input != null)
			{
				text = input;
			}
			return text;
		}

		// Token: 0x06009198 RID: 37272 RVA: 0x003ED48C File Offset: 0x003EB68C
		internal string RenderWebPartForDesign()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			bool inDesign = this._inDesign;
			this._inDesign = true;
			SPChrome.SPChromeHelper spchromeHelper = null;
			if (!this._noHeaderFooter && this.WebPartZone == null)
			{
				spchromeHelper = new SPChrome.SPChromeHelper(null, null, this.Web, this._inDesign);
				spchromeHelper.SetupForRender(this);
				spchromeHelper.RenderHeader(htmlTextWriter);
			}
			this.RenderWebPart(htmlTextWriter);
			if (!this._noHeaderFooter && this.WebPartZone == null)
			{
				spchromeHelper.RenderFooter(htmlTextWriter);
			}
			this._inDesign = inDesign;
			return stringWriter.ToString();
		}

		// Token: 0x06009199 RID: 37273 RVA: 0x003ED518 File Offset: 0x003EB718
		internal string GetFullDesignTimeHtml()
		{
			return WebPart.GetFullDesignTimeHtml(this);
		}

		// Token: 0x0600919A RID: 37274 RVA: 0x003ED520 File Offset: 0x003EB720
		public virtual string LoadResource(string id)
		{
			return string.Empty;
		}

		// Token: 0x0600919B RID: 37275 RVA: 0x003ED527 File Offset: 0x003EB727
		public virtual ToolPart[] GetToolParts()
		{
			return WebPart.GetBaseToolParts();
		}

		// Token: 0x0600919C RID: 37276 RVA: 0x003ED530 File Offset: 0x003EB730
		internal static ToolPart[] GetBaseToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
			ToolPart[] array = new ToolPart[2];
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			array[0] = webPartToolPart;
			array[1] = customPropertyToolPart;
			return array;
		}

		// Token: 0x0600919D RID: 37277 RVA: 0x003ED560 File Offset: 0x003EB760
		internal void SavePropertiesInternal(SPLayoutProperties layoutProperties)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			if (layoutProperties.WebPartManager.CustomToolPaneShowing)
			{
				return;
			}
			if (this is ErrorWebPart)
			{
				return;
			}
			if (this.Page != null && layoutProperties.WebPartManager.GetPermissions(this) == Permissions.None)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantPersonalizeWebPart", new object[] { this.EffectiveTitle }));
			}
			if (this.Connections != null && this.Connections.Length > 0 && layoutProperties.WebPartManager.SPWebParts.Count > 0)
			{
				this.ConnectionFixUp();
			}
			this.SavePropertiesToStore(layoutProperties);
		}

		// Token: 0x0600919E RID: 37278 RVA: 0x003ED5FB File Offset: 0x003EB7FB
		private static void TruncateStringProperty(ref string property, int length)
		{
			if (property != null && property.Length > length)
			{
				property = property.Substring(0, length);
			}
		}

		// Token: 0x0600919F RID: 37279 RVA: 0x003ED616 File Offset: 0x003EB816
		internal void RegisterSaveWebPartCallback(WebPart.SaveWebPartCallback callBack)
		{
			this._saveWebPartCallback = callBack;
		}

		// Token: 0x060091A0 RID: 37280 RVA: 0x003ED620 File Offset: 0x003EB820
		private void SavePropertiesToStore(SPLayoutProperties layoutProperties)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			if (this._saveWebPartCallback == null)
			{
				this._saveWebPartCallback = layoutProperties.WebPartManager.SaveWebPartCallback;
			}
			this._saveWebPartCallback(layoutProperties, false, false);
			this.SaveProperties = false;
			this.SaveSomeProperties = false;
			this.PartCacheOnPropertiesPersisted();
		}

		// Token: 0x060091A1 RID: 37281 RVA: 0x003ED674 File Offset: 0x003EB874
		internal void SaveIsIncludedToStore(SPLayoutProperties layoutProperties)
		{
			bool isIncluded = this.IsIncluded;
			string zoneID = this.ZoneID;
			try
			{
				layoutProperties.WebPartManager.SaveSomeChanges(layoutProperties);
			}
			catch (Exception)
			{
				this._isIncluded = isIncluded;
				this._zoneID = zoneID;
				throw;
			}
			this.SaveSomeProperties = false;
		}

		// Token: 0x060091A2 RID: 37282 RVA: 0x003ED6C8 File Offset: 0x003EB8C8
		internal void SaveSomeChanges(SPLayoutProperties layoutProperties)
		{
			layoutProperties.WebPartManager.SaveSomeChanges(layoutProperties);
			this.SaveSomeProperties = false;
		}

		// Token: 0x060091A3 RID: 37283 RVA: 0x003ED6E0 File Offset: 0x003EB8E0
		private string GetStringPropertyValue(string propertyName)
		{
			Type type = base.GetType();
			MemberInfo[] member = type.GetMember(propertyName);
			if (member.Length == 0)
			{
				return null;
			}
			PropertyInfo propertyInfo = (PropertyInfo)member[0];
			object value = propertyInfo.GetValue(this, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
			string text;
			if (propertyInfo.PropertyType == typeof(XmlNode) || propertyInfo.PropertyType.IsSubclassOf(typeof(XmlNode)))
			{
				text = ((XmlNode)value).InnerText;
			}
			else
			{
				text = value.ToString();
			}
			if (text != null && text.Length == 0)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x060091A4 RID: 37284 RVA: 0x003ED774 File Offset: 0x003EB974
		private bool ShouldSerializeProperty(string propertyName)
		{
			Type type = base.GetType();
			MemberInfo[] member = type.GetMember("ShouldSerialize" + propertyName);
			if (member.Length == 0)
			{
				return false;
			}
			MethodInfo methodInfo = (MethodInfo)member[0];
			return (bool)methodInfo.Invoke(this, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
		}

		// Token: 0x060091A5 RID: 37285 RVA: 0x003ED7C0 File Offset: 0x003EB9C0
		private void PartCacheEnsure()
		{
			if (this._partCache != null)
			{
				return;
			}
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (this._partCache == null)
				{
					if (this._cacheType == CacheType.Database)
					{
						this._partCache = new DatabasePartCache(this);
					}
					else
					{
						this._partCache = new MemoryPartCache(this);
					}
				}
			}
		}

		// Token: 0x060091A6 RID: 37286 RVA: 0x003ED828 File Offset: 0x003EBA28
		private Storage CalculateStorage(Storage storage)
		{
			if (storage == Storage.None)
			{
				if (this.EffectiveStorage == Storage.None)
				{
					storage = Storage.Shared;
				}
				else
				{
					storage = ((WebPartType.Shared == SPWebPartManager.GetSPWebPartType(this)) ? Storage.Shared : Storage.Personal);
				}
			}
			return storage;
		}

		// Token: 0x060091A7 RID: 37287 RVA: 0x003ED84A File Offset: 0x003EBA4A
		protected void PartCacheWrite(Storage storage, string key, object value, TimeSpan timeout)
		{
			if (this._cacheType == CacheType.None)
			{
				return;
			}
			storage = this.CalculateStorage(storage);
			this.PartCacheEnsure();
			this._partCache.Add(key, value, timeout, storage == Storage.Shared);
		}

		// Token: 0x060091A8 RID: 37288 RVA: 0x003ED877 File Offset: 0x003EBA77
		protected object PartCacheRead(Storage storage, string key)
		{
			if (this._cacheType == CacheType.None)
			{
				return null;
			}
			storage = this.CalculateStorage(storage);
			this.PartCacheEnsure();
			return this._partCache.Get(key, storage == Storage.Shared);
		}

		// Token: 0x060091A9 RID: 37289 RVA: 0x003ED8A2 File Offset: 0x003EBAA2
		protected void PartCacheInvalidate(Storage storage, string key)
		{
			if (this._cacheType == CacheType.None)
			{
				return;
			}
			storage = this.CalculateStorage(storage);
			this.PartCacheEnsure();
			this._partCache.Invalidate(key, storage == Storage.Shared);
		}

		// Token: 0x17002BBE RID: 11198
		// (get) Token: 0x060091AA RID: 37290 RVA: 0x003ED8CC File Offset: 0x003EBACC
		internal bool IsDesignTime
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x060091AB RID: 37291 RVA: 0x003ED8D4 File Offset: 0x003EBAD4
		protected internal void PartCacheInvalidate(Storage storage)
		{
			if (this._cacheType == CacheType.None)
			{
				return;
			}
			storage = this.CalculateStorage(storage);
			this.PartCacheEnsure();
			this._partCache.InvalidateAll(storage == Storage.Shared);
		}

		// Token: 0x060091AC RID: 37292 RVA: 0x003ED8FD File Offset: 0x003EBAFD
		public void PartCacheInvalidate()
		{
			if (this._cacheType == CacheType.None)
			{
				return;
			}
			this.PartCacheEnsure();
			this._partCache.InvalidateAll(true);
			this._partCache.InvalidateAll(false);
		}

		// Token: 0x060091AD RID: 37293 RVA: 0x003ED928 File Offset: 0x003EBB28
		internal void InitializeCacheType(SPWebPartManager manager)
		{
			if (!this._cacheTypeInitialized)
			{
				this._cacheTypeInitialized = true;
				if (manager != null)
				{
					this._cacheFileHash = manager.RequestedFileHash;
					this._fileLevel = manager.FileLevel;
					this._docId = manager.DocId;
				}
				this._cacheType = PartCache.GetCacheType(this);
			}
		}

		// Token: 0x060091AE RID: 37294 RVA: 0x003ED978 File Offset: 0x003EBB78
		internal virtual void PartCacheUpdate(SPWebPartManager manager, byte[] webPartAllUsers, byte[] webPartPerUser)
		{
			this.InitializeCacheType(manager);
			if (this._cacheType == CacheType.Database && (webPartAllUsers != null || webPartPerUser != null))
			{
				this.PartCacheEnsure();
				DatabasePartCache databasePartCache = (DatabasePartCache)this._partCache;
				if (webPartAllUsers != null)
				{
					databasePartCache.SetCacheBlob(webPartAllUsers, true);
				}
				if (webPartPerUser != null)
				{
					databasePartCache.SetCacheBlob(webPartPerUser, false);
				}
			}
		}

		// Token: 0x060091AF RID: 37295 RVA: 0x003ED9C4 File Offset: 0x003EBBC4
		private void PartCacheOnPropertiesPersisted()
		{
			if (this._cacheType == CacheType.None)
			{
				return;
			}
			SPWebPartManager webPartManager = this.WebPartManager;
			if (webPartManager != null)
			{
				this.PartCacheEnsure();
				this._partCache.ClearCachedData(false);
				if (WebPartType.Personalized != SPWebPartManager.GetSPWebPartType(this))
				{
					this._partCache.ClearCachedData(true);
				}
			}
		}

		// Token: 0x060091B0 RID: 37296 RVA: 0x003EDA0C File Offset: 0x003EBC0C
		internal void PartCacheOnResetPersonalization()
		{
			if (this._cacheType != CacheType.CacheObject)
			{
				return;
			}
			this.PartCacheEnsure();
			switch (SPWebPartManager.GetSPWebPartType(this))
			{
			case WebPartType.Shared:
				break;
			case WebPartType.Personalized:
				this._partCache.ClearCachedData(false);
				return;
			case WebPartType.OnlyForMe:
				this._partCache.ClearCachedData(true);
				this._partCache.ClearCachedData(false);
				break;
			default:
				return;
			}
		}

		// Token: 0x060091B1 RID: 37297 RVA: 0x003EDA6A File Offset: 0x003EBC6A
		bool IConnectionData.GetRequiresData()
		{
			return this.GetRequiresData();
		}

		// Token: 0x060091B2 RID: 37298 RVA: 0x003EDA72 File Offset: 0x003EBC72
		[Obsolete("Use IConnectionData.GetRequiresData() instead.")]
		public virtual bool GetRequiresData()
		{
			return this is ISharePointDataConsumer && !this._dataHasBeenSet;
		}

		// Token: 0x060091B3 RID: 37299 RVA: 0x003EDA87 File Offset: 0x003EBC87
		void IConnectionData.GetData()
		{
			this.GetData();
		}

		// Token: 0x060091B4 RID: 37300 RVA: 0x003EDA8F File Offset: 0x003EBC8F
		[Obsolete("Use IConnectionData.GetData() instead.")]
		public virtual void GetData()
		{
		}

		// Token: 0x060091B5 RID: 37301 RVA: 0x003EDA94 File Offset: 0x003EBC94
		[Obsolete("Use Page.RegisterAsyncTask instead.")]
		protected bool RegisterWorkItemCallback(WaitCallback beginCallBack, object state)
		{
			if (this._stale)
			{
				return false;
			}
			WebPart.TimeoutThreadPacket timeoutThreadPacket = new WebPart.TimeoutThreadPacket();
			timeoutThreadPacket.state = state;
			timeoutThreadPacket.beginCallBack = beginCallBack;
			timeoutThreadPacket.currentCulture = Thread.CurrentThread.CurrentCulture;
			timeoutThreadPacket.currentUICulture = Thread.CurrentThread.CurrentUICulture;
			PageAsyncTask pageAsyncTask = new PageAsyncTask(new BeginEventHandler(this.OnTaskBeginWithWaitCallback), new EndEventHandler(this.OnTaskEnd), new EndEventHandler(this.OnTaskTimeout), timeoutThreadPacket, true);
			if (this.Page != null)
			{
				this.Page.RegisterAsyncTask(pageAsyncTask);
			}
			return true;
		}

		// Token: 0x060091B6 RID: 37302 RVA: 0x003EDB20 File Offset: 0x003EBD20
		private IAsyncResult OnTaskBeginWithWaitCallback(object sender, EventArgs e, AsyncCallback cb, object ttp)
		{
			WaitCallback waitCallback = new WaitCallback(this.CallbackWrapper);
			return waitCallback.BeginInvoke((WebPart.TimeoutThreadPacket)ttp, cb, null);
		}

		// Token: 0x060091B7 RID: 37303 RVA: 0x003EDB4C File Offset: 0x003EBD4C
		private void CallbackWrapper(object state)
		{
			WebPart.TimeoutThreadPacket timeoutThreadPacket = state as WebPart.TimeoutThreadPacket;
			using (new ThreadCultureScope(timeoutThreadPacket.currentCulture, timeoutThreadPacket.currentUICulture))
			{
				WaitCallback beginCallBack = timeoutThreadPacket.beginCallBack;
				object state2 = timeoutThreadPacket.state;
				beginCallBack(state2);
			}
		}

		// Token: 0x060091B8 RID: 37304 RVA: 0x003EDBA4 File Offset: 0x003EBDA4
		private void OnTaskEnd(IAsyncResult ar)
		{
		}

		// Token: 0x060091B9 RID: 37305 RVA: 0x003EDBA6 File Offset: 0x003EBDA6
		private void OnTaskTimeout(IAsyncResult ar)
		{
			this._stale = true;
		}

		// Token: 0x060091BA RID: 37306 RVA: 0x003EDBB0 File Offset: 0x003EBDB0
		[Obsolete("Use Page.RegisterAsyncTask instead.")]
		protected bool RegisterWorkItem(IAsyncResult ar)
		{
			if (this._stale)
			{
				return false;
			}
			WebPart.V2AsyncResult v2AsyncResult = new WebPart.V2AsyncResult(ar);
			this._v2AsyncResultList.Add(v2AsyncResult);
			PageAsyncTask pageAsyncTask = new PageAsyncTask(new BeginEventHandler(this.OnTaskBeginWithAsyncResult), new EndEventHandler(this.OnTaskEnd), new EndEventHandler(this.OnTaskTimeout), v2AsyncResult, true);
			if (this.Page != null)
			{
				this.Page.RegisterAsyncTask(pageAsyncTask);
			}
			return true;
		}

		// Token: 0x060091BB RID: 37307 RVA: 0x003EDC1C File Offset: 0x003EBE1C
		private IAsyncResult OnTaskBeginWithAsyncResult(object sender, EventArgs e, AsyncCallback cb, object v2ar)
		{
			return (IAsyncResult)v2ar;
		}

		// Token: 0x060091BC RID: 37308 RVA: 0x003EDC28 File Offset: 0x003EBE28
		[Obsolete("Use Page.RegisterAsyncTask instead.")]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected void NotifyWorkItemComplete(IAsyncResult iar)
		{
			foreach (object obj in this._v2AsyncResultList)
			{
				WebPart.V2AsyncResult v2AsyncResult = (WebPart.V2AsyncResult)obj;
				if (v2AsyncResult.InnerAsyncResult == iar)
				{
					v2AsyncResult.SetCompleted();
					this._v2AsyncResultList.Remove(v2AsyncResult);
				}
			}
		}

		// Token: 0x060091BD RID: 37309 RVA: 0x003EDC98 File Offset: 0x003EBE98
		[Obsolete("Use Page.RegisterAsyncTask instead.")]
		protected virtual void RenderWorkItemTimeout(HtmlTextWriter writer)
		{
			string @string = WebPartPageResource.GetString("WebPartTimeout");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(@string));
			writer.RenderEndTag();
			ULSEvent.eventULS6634.Send(this.WebPartManager.FullUrl.ToString(), @string);
		}

		// Token: 0x060091BE RID: 37310 RVA: 0x003EDCF4 File Offset: 0x003EBEF4
		private HttpWebRequest GetHttpWebRequest(Uri fullUrl, SPContext context)
		{
			return (HttpWebRequest)SPWebRequest.SafeCreate(fullUrl, context, base.GetType(), this.StorageKey.ToString());
		}

		// Token: 0x060091BF RID: 37311 RVA: 0x003EDD2C File Offset: 0x003EBF2C
		private void GetHttpWebResponse(Uri fullUrl, SPContext context, out HttpWebResponse response)
		{
			Verify.ArgumentNotNullTag(2367698U, ULSCat.msoulscat_WSS_General, fullUrl, "fullUrl");
			Verify.ArgumentNotNullTag(2367699U, ULSCat.msoulscat_WSS_General, context, "context");
			try
			{
				HttpWebRequest httpWebRequest = this.GetHttpWebRequest(fullUrl, context);
				response = (HttpWebResponse)httpWebRequest.GetResponse();
			}
			catch (WebException ex)
			{
				response = (HttpWebResponse)ex.Response;
			}
			catch (Exception)
			{
				response = null;
			}
		}

		// Token: 0x060091C0 RID: 37312 RVA: 0x003EDDB0 File Offset: 0x003EBFB0
		private Encoding DetectBOM(byte[] rgbSrc, out int preambleSize)
		{
			preambleSize = 0;
			Encoding encoding = null;
			if (rgbSrc.Length >= 2)
			{
				if (rgbSrc[0] == 255 && rgbSrc[1] == 254)
				{
					preambleSize = 2;
					encoding = Encoding.Unicode;
				}
				else if (rgbSrc[0] == 254 && rgbSrc[1] == 255)
				{
					preambleSize = 2;
					encoding = Encoding.BigEndianUnicode;
				}
				else if (rgbSrc.Length >= 3 && rgbSrc[0] == 239 && rgbSrc[1] == 187 && rgbSrc[2] == 191)
				{
					preambleSize = 3;
					encoding = Encoding.UTF8;
				}
			}
			return encoding;
		}

		// Token: 0x060091C1 RID: 37313 RVA: 0x003EDE34 File Offset: 0x003EC034
		internal void WaitForWebPartLoad()
		{
			if (this.m_webPartLoadTask != null)
			{
				this.m_webPartLoadTask.GetAwaiter().GetResult();
			}
		}

		// Token: 0x060091C2 RID: 37314 RVA: 0x003EDE5C File Offset: 0x003EC05C
		internal void RegisterWebPartLoadTask(Action action)
		{
			this.Page.PreRenderComplete += this.OnWebPartPreRenderComplete;
			ULS.SendTraceTag(20268323U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Using TPL for PageAsyncTask");
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(this.Page.AsyncTimeout);
			this.m_webPartLoadTask = this.GetAsyncTask(action, cancellationTokenSource.Token);
		}

		// Token: 0x060091C3 RID: 37315 RVA: 0x003EE010 File Offset: 0x003EC210
		private async Task GetAsyncTask(Action action, CancellationToken cancellationToken)
		{
			cancellationToken.Register(delegate
			{
				this.OnTaskTimeout(null);
			}, false);
			await Task.Run(delegate
			{
				action();
			}, cancellationToken).ConfigureAwait(false);
		}

		// Token: 0x060091C4 RID: 37316 RVA: 0x003EE068 File Offset: 0x003EC268
		internal HttpStatusCode GetHttpWebResponse(string url, SPContext context, out string output)
		{
			Verify.ArgumentNotNullTag(2367700U, ULSCat.msoulscat_WSS_General, url, "url");
			Verify.ArgumentNotNullTag(2367701U, ULSCat.msoulscat_WSS_General, context, "context");
			Uri fullURLPath = this.GetFullURLPath(this.ReplaceTokens(url));
			HttpWebResponse httpWebResponse;
			this.GetHttpWebResponse(fullURLPath, context, out httpWebResponse);
			output = null;
			if (httpWebResponse == null)
			{
				return HttpStatusCode.BadRequest;
			}
			try
			{
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					Stream responseStream = httpWebResponse.GetResponseStream();
					Encoding encoding = null;
					byte[] array = new byte[512];
					int num = 0;
					int num2 = responseStream.Read(array, 0, 512);
					encoding = this.DetectBOM(array, out num);
					if (encoding == null)
					{
						try
						{
							HttpContentTypeHeader httpContentTypeHeader = new HttpContentTypeHeader(httpWebResponse.ContentType);
							encoding = httpContentTypeHeader.ContentEncoding;
							if (encoding == null)
							{
								if ("text/xml" == httpContentTypeHeader.MimeType)
								{
									try
									{
										MemoryStream memoryStream = new MemoryStream(array);
										XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
										xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
										xmlTextReader.Read();
										encoding = xmlTextReader.Encoding;
										goto IL_0102;
									}
									catch
									{
										encoding = null;
										goto IL_0102;
									}
								}
								"text/html" == httpContentTypeHeader.MimeType;
							}
							IL_0102:;
						}
						catch
						{
							encoding = null;
						}
					}
					if (encoding == null)
					{
						encoding = Encoding.UTF8;
					}
					StringBuilder stringBuilder = new StringBuilder();
					string text = encoding.GetString(array, num, num2 - num);
					stringBuilder.Append(text);
					StreamReader streamReader = new StreamReader(responseStream, encoding);
					text = streamReader.ReadToEnd();
					stringBuilder.Append(text);
					output = stringBuilder.ToString();
				}
			}
			finally
			{
				httpWebResponse.Close();
			}
			return httpWebResponse.StatusCode;
		}

		// Token: 0x060091C5 RID: 37317 RVA: 0x003EE22C File Offset: 0x003EC42C
		private void RenderConnectionFailedMessage(HtmlTextWriter output)
		{
			SPWebPartManager webPartManager = this.WebPartManager;
			string text = ((webPartManager == null) ? string.Empty : webPartManager.ConnectionError);
			output.Write(string.Concat(new string[]
			{
				"<div class=\"UserGeneric\" ErrorWebPart=\"2\"><span class=\"ms-bold\"> ",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartError")),
				"</span> &#160;",
				SPHttpUtility.HtmlEncode(text),
				"</div>"
			}));
		}

		// Token: 0x060091C6 RID: 37318 RVA: 0x003EE297 File Offset: 0x003EC497
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual void EnsureInterfaces()
		{
		}

		// Token: 0x060091C7 RID: 37319 RVA: 0x003EE299 File Offset: 0x003EC499
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual InitEventArgs GetInitEventArgs(string InterfaceName)
		{
			return null;
		}

		// Token: 0x060091C8 RID: 37320 RVA: 0x003EE29C File Offset: 0x003EC49C
		private void ConnectionFixUp()
		{
			ArrayList arrayList = new ArrayList();
			string[] array = this._connections.Split(new char[] { ';' });
			if (array != null && array.Length > 0)
			{
				foreach (string text in array)
				{
					bool flag = false;
					try
					{
						Connection connection = new Connection(text, this.WebPartManager, this);
						if (connection.Consumer != null && connection.Provider != null)
						{
							if ((((WebPartConnector)connection.Consumer).WebPart.ConnectionID != this.ConnectionID && ((WebPartConnector)connection.Provider).WebPart.ConnectionID != this.ConnectionID && ((WebPartConnector)connection.Consumer).WebPart.ID != this.ID && ((WebPartConnector)connection.Consumer).WebPart.ID != this.ID) || (((WebPartConnector)connection.Consumer).WebPart.ConnectionID == this.ConnectionID && ((WebPartConnector)connection.Provider).WebPart.ConnectionID == this.ConnectionID && ((WebPartConnector)connection.Consumer).WebPart.ID == this.ID && ((WebPartConnector)connection.Consumer).WebPart.ID == this.ID))
							{
								flag = true;
							}
						}
						else if (!connection.IsConsumerCrossPageDesign && !connection.IsProviderCrossPageDesign)
						{
							bool flag2 = false;
							SPWebPartManager webPartManager = this.WebPartManager;
							if (connection.Provider == null && webPartManager != null)
							{
								if (ConnectionRuntime.FindWebPartByConnectionID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ProviderID) != null || ConnectionRuntime.FindWebPartByID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ProviderID) != null)
								{
									flag2 = true;
								}
							}
							else if (webPartManager != null && (ConnectionRuntime.FindWebPartByConnectionID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ConsumerID) != null || ConnectionRuntime.FindWebPartByID(webPartManager.SPWebParts.NotIncludedWebParts, connection.ConsumerID) != null))
							{
								flag2 = true;
							}
							if (!flag2)
							{
								flag = true;
							}
						}
						else if ((connection.IsConsumerCrossPageDesign && ((WebPartConnector)connection.Provider).WebPart.ConnectionID != this.ConnectionID) || (connection.IsProviderCrossPageDesign && ((WebPartConnector)connection.Consumer).WebPart.ConnectionID != this.ConnectionID))
						{
							flag = true;
						}
					}
					catch (ConnectionFailedException)
					{
						flag = true;
					}
					catch (IgnoreCrossPageConnectionException)
					{
					}
					if (!flag)
					{
						arrayList.Add(text);
					}
				}
				string text2 = string.Empty;
				for (int j = 0; j < arrayList.Count; j++)
				{
					text2 += arrayList[j];
					if (j < arrayList.Count - 1)
					{
						text2 += ";";
					}
				}
				this.Connections = text2;
			}
		}

		// Token: 0x060091C9 RID: 37321 RVA: 0x003EE5F4 File Offset: 0x003EC7F4
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		protected void RegisterInterface(string interfaceName, string interfaceType, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string menuLabel, string description)
		{
			this.RegisterInterface(interfaceName, interfaceType, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, menuLabel, description, false);
		}

		// Token: 0x060091CA RID: 37322 RVA: 0x003EE618 File Offset: 0x003EC818
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		protected void RegisterInterface(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string menuLabel, string description, bool allowCrossPageConnection)
		{
			if (interfaceName != null && interfaceName.Length > 0)
			{
				interfaceName = interfaceName.Trim();
			}
			if (menuLabel != null && menuLabel.Length > 0)
			{
				menuLabel = menuLabel.Trim();
			}
			if (interfaceClientReference != null && interfaceClientReference.Length > 0)
			{
				interfaceClientReference = interfaceClientReference.Replace("\"", "'").Trim();
			}
			else
			{
				interfaceClientReference = null;
			}
			InterfaceProperties interfaceProperties = new InterfaceProperties(interfaceName, interfaceTypeName, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, menuLabel, description, allowCrossPageConnection);
			this.Connector.InterfaceProperties.Add(interfaceProperties);
		}

		// Token: 0x060091CB RID: 37323 RVA: 0x003EE6A4 File Offset: 0x003EC8A4
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual ConnectionRunAt CanRunAt()
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationMethodNotImplementedError", new object[]
			{
				"CanRunAt",
				WebPart.GetEffectiveTitleUnencoded(this)
			}));
		}

		// Token: 0x060091CC RID: 37324 RVA: 0x003EE6DC File Offset: 0x003EC8DC
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationMethodNotImplementedError", new object[]
			{
				"PartCommunicationConnect",
				WebPart.GetEffectiveTitleUnencoded(this)
			}));
		}

		// Token: 0x060091CD RID: 37325 RVA: 0x003EE711 File Offset: 0x003EC911
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual void PartCommunicationInit()
		{
		}

		// Token: 0x060091CE RID: 37326 RVA: 0x003EE713 File Offset: 0x003EC913
		[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
		public virtual void PartCommunicationMain()
		{
		}

		// Token: 0x060091CF RID: 37327 RVA: 0x003EE715 File Offset: 0x003EC915
		internal string GetBuilder(string propertyName)
		{
			if (propertyName == "IsIncludedFilter")
			{
				return WebPart.__isIncludedFilterBuilderUrl;
			}
			return this.GetCustomBuilder(propertyName);
		}

		// Token: 0x060091D0 RID: 37328 RVA: 0x003EE731 File Offset: 0x003EC931
		protected virtual string GetCustomBuilder(string propertyName)
		{
			return null;
		}

		// Token: 0x060091D1 RID: 37329 RVA: 0x003EE734 File Offset: 0x003EC934
		private void ThrowIfSaveWouldFail()
		{
			if (this.WebPartManager == null && this.LimitedWebPartManager == null)
			{
				throw new InvalidOperationException();
			}
			if (this.WebPartManager.GetPermissions(this) == Permissions.None)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantPersonalizeWebPart", new object[] { this.EffectiveTitle }));
			}
		}

		// Token: 0x060091D2 RID: 37330 RVA: 0x003EE787 File Offset: 0x003EC987
		string IAttributeAccessor.GetAttribute(string key)
		{
			return null;
		}

		// Token: 0x060091D3 RID: 37331 RVA: 0x003EE78C File Offset: 0x003EC98C
		void IAttributeAccessor.SetAttribute(string key, string value)
		{
			if (string.Compare(key, "__WebPartId", true, CultureInfo.InvariantCulture) == 0 && value != null)
			{
				Guid guid = new Guid(value);
				if (string.IsNullOrEmpty(base.ID))
				{
					base.ID = Utility.StorageKeyToID(guid);
					return;
				}
			}
			else
			{
				if (string.Compare(key, "Height", true, CultureInfo.InvariantCulture) == 0 && value != null)
				{
					this.Height = value;
					return;
				}
				if (string.Compare(key, "Width", true, CultureInfo.InvariantCulture) == 0 && value != null)
				{
					this.Width = value;
				}
			}
		}

		// Token: 0x060091D4 RID: 37332 RVA: 0x003EE80C File Offset: 0x003ECA0C
		internal ConnectionAgent GetConnectionAgentByInterfaceName(string interfaceName)
		{
			if (this._connectionAgents == null)
			{
				this._connectionAgents = new HybridDictionary();
			}
			if (interfaceName != null && interfaceName.Length > 0 && this._connectionAgents[interfaceName] == null)
			{
				ConnectionAgent connectionAgent = this.CreateConnectionAgentByInterfaceName(interfaceName);
				if (connectionAgent != null)
				{
					this._connectionAgents.Add(interfaceName, connectionAgent);
				}
			}
			return (ConnectionAgent)this._connectionAgents[interfaceName];
		}

		// Token: 0x060091D5 RID: 37333 RVA: 0x003EE870 File Offset: 0x003ECA70
		private ConnectionAgent CreateConnectionAgentByInterfaceName(string interfaceName)
		{
			InterfaceProperties interfacePropertiesByName = this.Connector.GetInterfacePropertiesByName(interfaceName);
			ConnectionAgent connectionAgent = null;
			if (interfacePropertiesByName != null)
			{
				string interfaceTypeName;
				switch (interfaceTypeName = interfacePropertiesByName.InterfaceTypeName)
				{
				case "IRowConsumer":
					connectionAgent = new RowConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IRowProvider":
					connectionAgent = new RowProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "ICellConsumer":
					connectionAgent = new CellConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "ICellProvider":
					connectionAgent = new CellProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IFilterConsumer":
					connectionAgent = new FilterConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IFilterProvider":
					connectionAgent = new FilterProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IListConsumer":
					connectionAgent = new ListConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IListProvider":
					connectionAgent = new ListProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IParametersInConsumer":
					connectionAgent = new ParametersInConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IParametersInProvider":
					connectionAgent = new ParametersInProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IParametersOutConsumer":
					connectionAgent = new ParametersOutConsumerConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				case "IParametersOutProvider":
					connectionAgent = new ParametersOutProviderConnectionAgent(this, interfacePropertiesByName);
					goto IL_0195;
				}
				connectionAgent = null;
			}
			IL_0195:
			if (connectionAgent != null)
			{
				connectionAgent.SPWebPart = this;
			}
			return connectionAgent;
		}

		// Token: 0x060091D6 RID: 37334 RVA: 0x003EEA20 File Offset: 0x003ECC20
		private ConnectionPoint CreateAgentConnectionPoint(string interfaceName)
		{
			InterfaceProperties interfacePropertiesByName = this.Connector.GetInterfacePropertiesByName(interfaceName);
			ConnectionAgent connectionAgentByInterfaceName = this.GetConnectionAgentByInterfaceName(interfaceName);
			Type type = connectionAgentByInterfaceName.GetType();
			if (!connectionAgentByInterfaceName.IsAspProvider)
			{
				MethodInfo method = type.GetMethod("SetConnectionInterface");
				object[] customAttributes = method.GetCustomAttributes(typeof(ConnectionConsumerAttribute), true);
				if (customAttributes.Length == 1)
				{
					ParameterInfo[] parameters = method.GetParameters();
					Type type2 = null;
					if (parameters.Length == 1)
					{
						type2 = parameters[0].ParameterType;
					}
					if (method.ReturnType == typeof(void) && type2 != null)
					{
						ConnectionConsumerAttribute connectionConsumerAttribute = customAttributes[0] as ConnectionConsumerAttribute;
						string menuLabel = interfacePropertiesByName.MenuLabel;
						Type connectionPointType = connectionConsumerAttribute.ConnectionPointType;
						bool flag = interfacePropertiesByName.MaxConnections == -1;
						ConsumerConnectionPoint consumerConnectionPoint;
						if (connectionPointType == null)
						{
							consumerConnectionPoint = new ConsumerConnectionPoint(method, type2, connectionAgentByInterfaceName.GetType(), menuLabel, interfaceName, flag);
						}
						else
						{
							object[] array = new object[]
							{
								method,
								type2,
								connectionAgentByInterfaceName.GetType(),
								menuLabel,
								interfaceName,
								flag
							};
							consumerConnectionPoint = (ConsumerConnectionPoint)Activator.CreateInstance(connectionPointType, array);
						}
						return consumerConnectionPoint;
					}
				}
			}
			else
			{
				MethodInfo method2 = type.GetMethod("GetConnectionInterface");
				object[] customAttributes2 = method2.GetCustomAttributes(typeof(ConnectionProviderAttribute), true);
				if (customAttributes2.Length == 1)
				{
					Type returnType = method2.ReturnType;
					if (returnType != typeof(void) && method2.GetParameters().Length == 0)
					{
						ConnectionProviderAttribute connectionProviderAttribute = customAttributes2[0] as ConnectionProviderAttribute;
						string menuLabel2 = interfacePropertiesByName.MenuLabel;
						Type connectionPointType2 = connectionProviderAttribute.ConnectionPointType;
						bool flag2 = interfacePropertiesByName.MaxConnections == -1;
						ProviderConnectionPoint providerConnectionPoint;
						if (connectionPointType2 == null)
						{
							providerConnectionPoint = new ProviderConnectionPoint(method2, returnType, connectionAgentByInterfaceName.GetType(), menuLabel2, interfaceName, flag2);
						}
						else
						{
							object[] array2 = new object[]
							{
								method2,
								returnType,
								connectionAgentByInterfaceName.GetType(),
								menuLabel2,
								interfaceName,
								flag2
							};
							providerConnectionPoint = (ProviderConnectionPoint)Activator.CreateInstance(connectionPointType2, array2);
						}
						return providerConnectionPoint;
					}
				}
			}
			return null;
		}

		// Token: 0x060091D7 RID: 37335 RVA: 0x003EEC4A File Offset: 0x003ECE4A
		internal void SetPreviousFilterExpression(string interfaceName, string filterExpression)
		{
			this.ViewState["__PreviousFilterExpression_" + interfaceName] = filterExpression;
		}

		// Token: 0x060091D8 RID: 37336 RVA: 0x003EEC64 File Offset: 0x003ECE64
		internal string GetPreviousFilterExpression(string interfaceName)
		{
			string text = (string)this.ViewState["__PreviousFilterExpression_" + interfaceName];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x060091D9 RID: 37337 RVA: 0x003EEC97 File Offset: 0x003ECE97
		internal void SetPreviousParameterValues(string interfaceName, string parameterValuesString)
		{
			this.ViewState["__PreviousParameterValues_" + interfaceName] = parameterValuesString;
		}

		// Token: 0x060091DA RID: 37338 RVA: 0x003EECB0 File Offset: 0x003ECEB0
		internal string GetPreviousParameterValues(string interfaceName)
		{
			string text = (string)this.ViewState["__PreviousParameterValues_" + interfaceName];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x060091DB RID: 37339 RVA: 0x003EECE4 File Offset: 0x003ECEE4
		internal static Direction ConvertToWSSDirection(ContentDirection direction)
		{
			Direction direction2 = Microsoft.SharePoint.WebPartPages.Direction.Default;
			switch (direction)
			{
			case ContentDirection.NotSet:
				direction2 = Microsoft.SharePoint.WebPartPages.Direction.Default;
				break;
			case ContentDirection.LeftToRight:
				direction2 = Microsoft.SharePoint.WebPartPages.Direction.LeftToRight;
				break;
			case ContentDirection.RightToLeft:
				direction2 = Microsoft.SharePoint.WebPartPages.Direction.RightToLeft;
				break;
			}
			return direction2;
		}

		// Token: 0x060091DC RID: 37340 RVA: 0x003EED14 File Offset: 0x003ECF14
		internal static ContentDirection ConvertToAspDirection(Direction wssDirection)
		{
			ContentDirection contentDirection = ContentDirection.NotSet;
			switch (wssDirection)
			{
			case Microsoft.SharePoint.WebPartPages.Direction.Default:
				contentDirection = ContentDirection.NotSet;
				break;
			case Microsoft.SharePoint.WebPartPages.Direction.LeftToRight:
				contentDirection = ContentDirection.LeftToRight;
				break;
			case Microsoft.SharePoint.WebPartPages.Direction.RightToLeft:
				contentDirection = ContentDirection.RightToLeft;
				break;
			}
			return contentDirection;
		}

		// Token: 0x060091DD RID: 37341 RVA: 0x003EED44 File Offset: 0x003ECF44
		internal static FrameType ConvertToWSSFrameType(PartChromeType partChromeType)
		{
			FrameType frameType = FrameType.Default;
			switch (partChromeType)
			{
			case PartChromeType.Default:
				frameType = FrameType.Default;
				break;
			case PartChromeType.TitleAndBorder:
				frameType = FrameType.Standard;
				break;
			case PartChromeType.None:
				frameType = FrameType.None;
				break;
			case PartChromeType.TitleOnly:
				frameType = FrameType.TitleBarOnly;
				break;
			case PartChromeType.BorderOnly:
				frameType = FrameType.BorderOnly;
				break;
			}
			return frameType;
		}

		// Token: 0x060091DE RID: 37342 RVA: 0x003EED84 File Offset: 0x003ECF84
		internal static PartChromeType ConvertToAspPartChromeType(FrameType frameType)
		{
			PartChromeType partChromeType = PartChromeType.Default;
			switch (frameType)
			{
			case FrameType.None:
				partChromeType = PartChromeType.None;
				break;
			case FrameType.Standard:
				partChromeType = PartChromeType.TitleAndBorder;
				break;
			case FrameType.TitleBarOnly:
				partChromeType = PartChromeType.TitleOnly;
				break;
			case FrameType.Default:
				partChromeType = PartChromeType.Default;
				break;
			case FrameType.BorderOnly:
				partChromeType = PartChromeType.BorderOnly;
				break;
			}
			return partChromeType;
		}

		// Token: 0x060091DF RID: 37343 RVA: 0x003EEDC4 File Offset: 0x003ECFC4
		internal static FrameState ConvertToWSSFrameState(PartChromeState partChromeState)
		{
			FrameState frameState = FrameState.Normal;
			switch (partChromeState)
			{
			case PartChromeState.Normal:
				frameState = FrameState.Normal;
				break;
			case PartChromeState.Minimized:
				frameState = FrameState.Minimized;
				break;
			}
			return frameState;
		}

		// Token: 0x060091E0 RID: 37344 RVA: 0x003EEDEC File Offset: 0x003ECFEC
		internal static PartChromeState ConvertToAspPartChromeState(FrameState frameState)
		{
			PartChromeState partChromeState = PartChromeState.Normal;
			switch (frameState)
			{
			case FrameState.Normal:
				partChromeState = PartChromeState.Normal;
				break;
			case FrameState.Minimized:
				partChromeState = PartChromeState.Minimized;
				break;
			}
			return partChromeState;
		}

		// Token: 0x060091E1 RID: 37345 RVA: 0x003EEE14 File Offset: 0x003ED014
		internal static Orientation ConvertToWSSOrientation(Orientation layoutOrientation)
		{
			Orientation orientation = Orientation.Vertical;
			switch (layoutOrientation)
			{
			case Orientation.Horizontal:
				orientation = Orientation.Horizontal;
				break;
			case Orientation.Vertical:
				orientation = Orientation.Vertical;
				break;
			}
			return orientation;
		}

		// Token: 0x060091E2 RID: 37346 RVA: 0x003EEE3C File Offset: 0x003ED03C
		internal static Orientation ConvertToAspPartOrientation(Orientation orientation)
		{
			Orientation orientation2 = Orientation.Vertical;
			switch (orientation)
			{
			case Orientation.Vertical:
				orientation2 = Orientation.Vertical;
				break;
			case Orientation.Horizontal:
				orientation2 = Orientation.Horizontal;
				break;
			}
			return orientation2;
		}

		// Token: 0x060091E3 RID: 37347 RVA: 0x003EEE64 File Offset: 0x003ED064
		internal static Unit ConvertStringToUnit(string value)
		{
			UnitConverter unitConverter = new UnitConverter();
			return (Unit)unitConverter.ConvertFromString(null, CultureInfo.InvariantCulture, value);
		}

		// Token: 0x060091E4 RID: 37348 RVA: 0x003EEE8B File Offset: 0x003ED08B
		internal static string GetEffectiveTitle(WebPart part)
		{
			return WebPart.GetEffectiveTitle(part, false, false, null);
		}

		// Token: 0x060091E5 RID: 37349 RVA: 0x003EEE96 File Offset: 0x003ED096
		internal static string GetEffectiveTitle(WebPart part, bool designTimeHtml)
		{
			return WebPart.GetEffectiveTitle(part, false, designTimeHtml, null);
		}

		// Token: 0x060091E6 RID: 37350 RVA: 0x003EEEA4 File Offset: 0x003ED0A4
		internal static string GetEffectiveTitle(WebPart part, bool bForToolTip, bool designTimeHtml, SPWebPartManager manager)
		{
			string text = WebPart.GetEffectiveTitleUnencoded(part, bForToolTip, designTimeHtml, manager);
			if (text == null)
			{
				text = string.Empty;
			}
			return SPHttpUtility.HtmlEncode(text);
		}

		// Token: 0x060091E7 RID: 37351 RVA: 0x003EEECA File Offset: 0x003ED0CA
		internal static string GetEffectiveTitleUnencoded(WebPart part)
		{
			return WebPart.GetEffectiveTitleUnencoded(part, false, false, null);
		}

		// Token: 0x060091E8 RID: 37352 RVA: 0x003EEED5 File Offset: 0x003ED0D5
		internal static string GetEffectiveTitleUnencoded(WebPart aspPart, bool bForToolTip, SPWebPartManager manager)
		{
			return WebPart.GetEffectiveTitleUnencoded(aspPart, bForToolTip, false, manager);
		}

		// Token: 0x060091E9 RID: 37353 RVA: 0x003EEEE0 File Offset: 0x003ED0E0
		internal static string GetEffectiveTitleUnencoded(WebPart aspPart, bool bForToolTip, bool designTimeHtml, SPWebPartManager manager)
		{
			if (aspPart != null)
			{
				string text;
				if (designTimeHtml)
				{
					text = SPWebPartManager.CreateDisplayTitle(aspPart.Title, aspPart, 0, bForToolTip);
				}
				else if (!aspPart.IsStandalone)
				{
					if (!bForToolTip)
					{
						text = aspPart.DisplayTitle;
					}
					else if (manager != null)
					{
						text = manager.GetDisplayTitleForToolTip(aspPart);
					}
					else
					{
						text = aspPart.Title;
					}
				}
				else
				{
					text = aspPart.Title;
				}
				return text;
			}
			ULS.ShipAssertTag(943287142U, ULSCat.msoulscat_WSS_WebParts, false, "Trying to Get Title for a null part", new object[0]);
			return null;
		}

		// Token: 0x0400511A RID: 20762
		internal const string StorageKeyQualifier = "MSOWebPart_";

		// Token: 0x0400511B RID: 20763
		private const string WebPartKey = "WebPart";

		// Token: 0x0400511C RID: 20764
		internal const int MaximumZoneIDLength = 64;

		// Token: 0x0400511D RID: 20765
		public const int UnlimitedConnections = -1;

		// Token: 0x0400511E RID: 20766
		public const int LimitOneConnection = 1;

		// Token: 0x0400511F RID: 20767
		internal Task m_webPartLoadTask;

		// Token: 0x04005120 RID: 20768
		internal static Guid g_wptidListViewWebPart = new Guid("{7368C644-A968-5565-FDEB-0A1AFF5668B4}");

		// Token: 0x04005121 RID: 20769
		internal static Guid g_wptidDataViewWebPart = new Guid("{531620EE-9A5D-3C78-C2E6-8DF7EC4F5766}");

		// Token: 0x04005122 RID: 20770
		private SPWebPartPageComponent m_pageComponent;

		// Token: 0x04005123 RID: 20771
		private static string WebPartQualifier = "WPQ";

		// Token: 0x04005124 RID: 20772
		internal static string __isIncludedFilterBuilderUrl;

		// Token: 0x04005125 RID: 20773
		internal static string __isIncludedFilterFriendlyName;

		// Token: 0x04005126 RID: 20774
		internal static string __isIncludedFilterTooltip;

		// Token: 0x04005127 RID: 20775
		private static int __webPartPropertySizeLimit = 1024;

		// Token: 0x04005128 RID: 20776
		internal string _wpq;

		// Token: 0x04005129 RID: 20777
		private UnknownXmlElementCollection _unknownXmlElements;

		// Token: 0x0400512A RID: 20778
		private string _serializedAttachedPropertiesShared;

		// Token: 0x0400512B RID: 20779
		private string _serializedAttachedPropertiesUser;

		// Token: 0x0400512C RID: 20780
		private IDictionary _attachedProperties;

		// Token: 0x0400512D RID: 20781
		private PartCache _partCache;

		// Token: 0x0400512E RID: 20782
		internal bool _stale;

		// Token: 0x0400512F RID: 20783
		private CacheType __cacheType;

		// Token: 0x04005130 RID: 20784
		internal string _cacheFileHash;

		// Token: 0x04005131 RID: 20785
		internal SPFileLevel _fileLevel = SPFileLevel.Published;

		// Token: 0x04005132 RID: 20786
		internal Guid _docId;

		// Token: 0x04005133 RID: 20787
		private int _version;

		// Token: 0x04005134 RID: 20788
		internal Guid _newWebPartType = Guid.Empty;

		// Token: 0x04005135 RID: 20789
		private bool _cacheTypeInitialized;

		// Token: 0x04005136 RID: 20790
		private Guid _storageKey;

		// Token: 0x04005137 RID: 20791
		private string _storageKeyAsString = string.Empty;

		// Token: 0x04005138 RID: 20792
		private string _storageKeyAsId;

		// Token: 0x04005139 RID: 20793
		private Guid _connectionID = Guid.Empty;

		// Token: 0x0400513A RID: 20794
		internal bool _inDesign;

		// Token: 0x0400513B RID: 20795
		internal bool _noHeaderFooter;

		// Token: 0x0400513C RID: 20796
		private string _caption = string.Empty;

		// Token: 0x0400513D RID: 20797
		internal bool _serializeAll;

		// Token: 0x0400513E RID: 20798
		private WebPart _webPartDefault;

		// Token: 0x0400513F RID: 20799
		private PartChromeType _effectiveChromeType = PartChromeType.TitleAndBorder;

		// Token: 0x04005140 RID: 20800
		private bool _isIncluded = true;

		// Token: 0x04005141 RID: 20801
		private bool _suppressWebPartChrome;

		// Token: 0x04005142 RID: 20802
		private bool _useIsIncluded = true;

		// Token: 0x04005143 RID: 20803
		private string _zoneID;

		// Token: 0x04005144 RID: 20804
		private bool _onInitFired;

		// Token: 0x04005145 RID: 20805
		private bool _onDataBindingFired;

		// Token: 0x04005146 RID: 20806
		private bool _onPreRenderFired;

		// Token: 0x04005147 RID: 20807
		private bool _onUnloadFired;

		// Token: 0x04005148 RID: 20808
		private Microsoft.SharePoint.WebPartPages.Menu _webPartMenu;

		// Token: 0x04005149 RID: 20809
		internal SPWeb _web;

		// Token: 0x0400514A RID: 20810
		private bool _saveProperties;

		// Token: 0x0400514B RID: 20811
		private bool _saveSomeProperties;

		// Token: 0x0400514C RID: 20812
		private bool _ignoreLayoutLocked;

		// Token: 0x0400514D RID: 20813
		private EffectedProperties _isDirty;

		// Token: 0x0400514E RID: 20814
		private bool _isVisible = true;

		// Token: 0x0400514F RID: 20815
		private string _uniqueTitleForToolTip;

		// Token: 0x04005150 RID: 20816
		private WebPart.SaveWebPartCallback _saveWebPartCallback;

		// Token: 0x04005151 RID: 20817
		private bool _inAfterDeserialize;

		// Token: 0x04005152 RID: 20818
		private SPLimitedWebPartManager _limitedWebPartManager;

		// Token: 0x04005153 RID: 20819
		private SPWebPartManager _webPartManager;

		// Token: 0x04005154 RID: 20820
		private bool _connectionsLinksFixedUp;

		// Token: 0x04005155 RID: 20821
		private bool _isExporting;

		// Token: 0x04005156 RID: 20822
		internal bool _dataHasBeenSet;

		// Token: 0x04005157 RID: 20823
		private string _connections = string.Empty;

		// Token: 0x04005158 RID: 20824
		private string _spConnections = string.Empty;

		// Token: 0x04005159 RID: 20825
		private bool _useDefaultStyles = true;

		// Token: 0x0400515A RID: 20826
		private bool _useDefaultMenu = true;

		// Token: 0x0400515B RID: 20827
		private bool _connectionFailed;

		// Token: 0x0400515C RID: 20828
		private WebPartConnector _connector;

		// Token: 0x0400515D RID: 20829
		private bool _hasParsedLiteralControlDWP;

		// Token: 0x0400515E RID: 20830
		private IDictionary _connectionAgents;

		// Token: 0x0400515F RID: 20831
		private ProviderConnectionPointCollection _providerConnectionPointsOnConnectionAgent;

		// Token: 0x04005160 RID: 20832
		private ConsumerConnectionPointCollection _consumerConnectionPointsOnConnectionAgent;

		// Token: 0x04005161 RID: 20833
		private string _styleSheet;

		// Token: 0x04005162 RID: 20834
		private int _partOrder;

		// Token: 0x04005163 RID: 20835
		private string _importErrorMessage;

		// Token: 0x04005164 RID: 20836
		private bool m_statePromoted;

		// Token: 0x04005165 RID: 20837
		private SPWebPartCollection _parentCollection;

		// Token: 0x04005166 RID: 20838
		private RenderMode m_ExplicitlySetRenderMode = RenderMode.NotSet;

		// Token: 0x04005167 RID: 20839
		private ArrayList _v2AsyncResultList = new ArrayList();

		// Token: 0x02000D3F RID: 3391
		private class EmbeddedXmlReader : XmlTextReader
		{
			// Token: 0x060091EC RID: 37356 RVA: 0x003EEF87 File Offset: 0x003ED187
			public EmbeddedXmlReader(TextReader reader, Type type, SPWeb spWeb)
				: base(reader)
			{
				base.DtdProcessing = DtdProcessing.Prohibit;
				this.PropertyNames = new HashSet();
				this._tce = spWeb.TypeCache[type, spWeb.IsAppWeb, false];
			}

			// Token: 0x060091ED RID: 37357 RVA: 0x003EEFBC File Offset: 0x003ED1BC
			public override bool Read()
			{
				bool flag = base.Read();
				if (flag && base.NodeType == XmlNodeType.Element && base.Depth == 1)
				{
					string text = (base.NamespaceURI + ":" + base.LocalName).ToLower(this._tce.AssemblyCulture);
					string text2 = (string)this._tce.PersistedNames[text];
					if (text2 != null)
					{
						this.PropertyNames.Add(text2);
					}
				}
				return flag;
			}

			// Token: 0x04005168 RID: 20840
			public HashSet PropertyNames;

			// Token: 0x04005169 RID: 20841
			private TypeCacheEntry _tce;
		}

		// Token: 0x02000D40 RID: 3392
		private class TimeoutThreadPacket
		{
			// Token: 0x0400516A RID: 20842
			public object state;

			// Token: 0x0400516B RID: 20843
			public WaitCallback beginCallBack;

			// Token: 0x0400516C RID: 20844
			public CultureInfo currentCulture;

			// Token: 0x0400516D RID: 20845
			public CultureInfo currentUICulture;
		}

		// Token: 0x02000D41 RID: 3393
		internal class GetNextLinkHelper
		{
			// Token: 0x060091EF RID: 37359 RVA: 0x003EF03C File Offset: 0x003ED23C
			internal GetNextLinkHelper(string[] links)
			{
				this.m_links = links;
			}

			// Token: 0x060091F0 RID: 37360 RVA: 0x003EF04C File Offset: 0x003ED24C
			internal string GetNextLink()
			{
				if (this.m_links != null)
				{
					return this.m_links[this.m_linkIndex++];
				}
				return null;
			}

			// Token: 0x0400516E RID: 20846
			private string[] m_links;

			// Token: 0x0400516F RID: 20847
			private int m_linkIndex;
		}

		// Token: 0x02000D42 RID: 3394
		internal class Typeof
		{
			// Token: 0x04005170 RID: 20848
			internal static Type ContentEditorWebPart = typeof(ContentEditorWebPart);

			// Token: 0x04005171 RID: 20849
			internal static Type PageViewerWebPart = typeof(PageViewerWebPart);

			// Token: 0x04005172 RID: 20850
			internal static Type ImageWebPart = typeof(ImageWebPart);

			// Token: 0x04005173 RID: 20851
			internal static Type XmlWebPart = typeof(XmlWebPart);

			// Token: 0x04005174 RID: 20852
			internal static Type DataViewWebPart = typeof(DataViewWebPart);

			// Token: 0x04005175 RID: 20853
			internal static Type ListFormWebPart = typeof(ListFormWebPart);

			// Token: 0x04005176 RID: 20854
			internal static Type TitleBarWebPart = typeof(TitleBarWebPart);
		}

		// Token: 0x02000D43 RID: 3395
		// (Invoke) Token: 0x060091F4 RID: 37364
		internal delegate void SaveWebPartCallback(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck);

		// Token: 0x02000D44 RID: 3396
		internal class V2AsyncResult : IAsyncResult
		{
			// Token: 0x060091F7 RID: 37367 RVA: 0x003EF0FA File Offset: 0x003ED2FA
			public V2AsyncResult(IAsyncResult asyncResult)
			{
				this._innerAsyncResult = asyncResult;
			}

			// Token: 0x17002BBF RID: 11199
			// (get) Token: 0x060091F8 RID: 37368 RVA: 0x003EF109 File Offset: 0x003ED309
			bool IAsyncResult.IsCompleted
			{
				get
				{
					return this._completed;
				}
			}

			// Token: 0x17002BC0 RID: 11200
			// (get) Token: 0x060091F9 RID: 37369 RVA: 0x003EF111 File Offset: 0x003ED311
			WaitHandle IAsyncResult.AsyncWaitHandle
			{
				get
				{
					return this._innerAsyncResult.AsyncWaitHandle;
				}
			}

			// Token: 0x17002BC1 RID: 11201
			// (get) Token: 0x060091FA RID: 37370 RVA: 0x003EF11E File Offset: 0x003ED31E
			object IAsyncResult.AsyncState
			{
				get
				{
					return this._innerAsyncResult.AsyncState;
				}
			}

			// Token: 0x17002BC2 RID: 11202
			// (get) Token: 0x060091FB RID: 37371 RVA: 0x003EF12B File Offset: 0x003ED32B
			bool IAsyncResult.CompletedSynchronously
			{
				get
				{
					return this._innerAsyncResult.CompletedSynchronously;
				}
			}

			// Token: 0x17002BC3 RID: 11203
			// (get) Token: 0x060091FC RID: 37372 RVA: 0x003EF138 File Offset: 0x003ED338
			public IAsyncResult InnerAsyncResult
			{
				get
				{
					return this._innerAsyncResult;
				}
			}

			// Token: 0x060091FD RID: 37373 RVA: 0x003EF140 File Offset: 0x003ED340
			public void SetCompleted()
			{
				this._completed = true;
			}

			// Token: 0x04005177 RID: 20855
			private bool _completed;

			// Token: 0x04005178 RID: 20856
			private IAsyncResult _innerAsyncResult;
		}
	}
}
