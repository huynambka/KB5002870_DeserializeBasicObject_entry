using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD1 RID: 11729
	[SupportsAttributeMarkup(false)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/DataView")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DataViewWebPart : BaseXsltDataWebPart, IPostBackEventHandler, IDesignTimeHtmlProvider, IRowProvider, IFilterConsumer, IParametersInConsumer, IListWebPart
	{
		// Token: 0x170093C7 RID: 37831
		// (get) Token: 0x0601C6C4 RID: 116420 RVA: 0x009B2E16 File Offset: 0x009B1016
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		internal STSAdapterData stsAdapterData
		{
			get
			{
				return this._stsAdapterData;
			}
		}

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x0601C6C5 RID: 116421 RVA: 0x009B2E20 File Offset: 0x009B1020
		// (remove) Token: 0x0601C6C6 RID: 116422 RVA: 0x009B2E58 File Offset: 0x009B1058
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x0601C6C7 RID: 116423 RVA: 0x009B2E90 File Offset: 0x009B1090
		// (remove) Token: 0x0601C6C8 RID: 116424 RVA: 0x009B2EC8 File Offset: 0x009B10C8
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event RowReadyEventHandler RowReady;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x0601C6C9 RID: 116425 RVA: 0x009B2F00 File Offset: 0x009B1100
		// (remove) Token: 0x0601C6CA RID: 116426 RVA: 0x009B2F38 File Offset: 0x009B1138
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event FilterConsumerInitEventHandler FilterConsumerInit;

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x0601C6CB RID: 116427 RVA: 0x009B2F70 File Offset: 0x009B1170
		// (remove) Token: 0x0601C6CC RID: 116428 RVA: 0x009B2FA8 File Offset: 0x009B11A8
		[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

		// Token: 0x0601C6CD RID: 116429 RVA: 0x009B2FE0 File Offset: 0x009B11E0
		public DataViewWebPart()
		{
			base.PreRender += this.OnPreRender;
		}

		// Token: 0x0601C6CE RID: 116430 RVA: 0x009B3054 File Offset: 0x009B1254
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this._fullConnections = base.Connections;
			if (this.Page.IsPostBack)
			{
				string text = (string)this.ViewState["PreviousConnectionNameFromClick"];
				if (text != null && text.Length > 0)
				{
					this.RemoveUnneededProviderConnections(text);
				}
			}
		}

		// Token: 0x0601C6CF RID: 116431 RVA: 0x009B30AA File Offset: 0x009B12AA
		private static void ThrowDataViewError(Exception innerException)
		{
			if (innerException is DataViewWebPartException)
			{
				throw innerException;
			}
			if (innerException is DataSourceControlDisabledException)
			{
				throw innerException;
			}
			if (innerException is NeedSsoCredentialsException)
			{
				throw innerException;
			}
			if (innerException is NeedHybridSsoCredentialsException)
			{
				throw innerException;
			}
			throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewGenericError"), innerException);
		}

		// Token: 0x0601C6D0 RID: 116432 RVA: 0x009B30E4 File Offset: 0x009B12E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x170093C8 RID: 37832
		// (get) Token: 0x0601C6D2 RID: 116434 RVA: 0x009B3144 File Offset: 0x009B1344
		// (set) Token: 0x0601C6D1 RID: 116433 RVA: 0x009B3100 File Offset: 0x009B1300
		[HtmlDesigner("", HtmlEditorBuilderType = "file")]
		[Resources("DataViewWebPartXslLinkLiteral", "Miscellaneous", "DataViewWebPartXslLinkDescription")]
		[XmlElement("XSLLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		public string XslLink
		{
			get
			{
				return this._xslLink;
			}
			set
			{
				if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, base.Web);
					if (text != null)
					{
						value = text;
					}
				}
				Utility.SetMemberString(ref this._xslLink, value);
			}
		}

		// Token: 0x0601C6D3 RID: 116435 RVA: 0x009B314C File Offset: 0x009B134C
		public bool ShouldSerializeXslLink()
		{
			return true;
		}

		// Token: 0x170093C9 RID: 37833
		// (get) Token: 0x0601C6D5 RID: 116437 RVA: 0x009B315D File Offset: 0x009B135D
		// (set) Token: 0x0601C6D4 RID: 116436 RVA: 0x009B314F File Offset: 0x009B134F
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public string Xsl
		{
			get
			{
				return this._xsl;
			}
			set
			{
				Utility.SetMemberString(ref this._xsl, value);
			}
		}

		// Token: 0x170093CA RID: 37834
		// (get) Token: 0x0601C6D6 RID: 116438 RVA: 0x009B3165 File Offset: 0x009B1365
		// (set) Token: 0x0601C6D7 RID: 116439 RVA: 0x009B317C File Offset: 0x009B137C
		[Browsable(false)]
		[XmlAnyElement("XSL")]
		[WebPartStorage(Storage.Shared)]
		public XmlElement XslNode
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/DataView", this.Xsl);
			}
			set
			{
				this.Xsl = ((value == null) ? string.Empty : value.InnerText);
			}
		}

		// Token: 0x0601C6D8 RID: 116440 RVA: 0x009B3194 File Offset: 0x009B1394
		public bool ShouldSerializeXslNode()
		{
			return this.Xsl != null && this.Xsl.Length > 0;
		}

		// Token: 0x170093CB RID: 37835
		// (get) Token: 0x0601C6DA RID: 116442 RVA: 0x009B31BC File Offset: 0x009B13BC
		// (set) Token: 0x0601C6D9 RID: 116441 RVA: 0x009B31AE File Offset: 0x009B13AE
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		public string DataQuery
		{
			get
			{
				return this._dataQueryString;
			}
			set
			{
				Utility.SetMemberString(ref this._dataQueryString, value);
			}
		}

		// Token: 0x170093CC RID: 37836
		// (get) Token: 0x0601C6DB RID: 116443 RVA: 0x009B31C4 File Offset: 0x009B13C4
		// (set) Token: 0x0601C6DC RID: 116444 RVA: 0x009B31DC File Offset: 0x009B13DC
		[Browsable(false)]
		[XmlAnyElement("DataQuery")]
		[WebPartStorage(Storage.Shared)]
		public XmlElement DataQueryNode
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("DataQuery", "http://schemas.microsoft.com/WebPart/v2/DataView", this.DataQuery);
			}
			set
			{
				string text = ((value == null) ? string.Empty : value.InnerText);
				if (text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
				{
					text = text.Substring(9, text.Length - 12);
				}
				this.DataQuery = text;
			}
		}

		// Token: 0x0601C6DD RID: 116445 RVA: 0x009B322D File Offset: 0x009B142D
		public bool ShouldSerializeDataQueryNode()
		{
			return this._dataQueryString != null && this._dataQueryString.Length != 0;
		}

		// Token: 0x170093CD RID: 37837
		// (get) Token: 0x0601C6DF RID: 116447 RVA: 0x009B3258 File Offset: 0x009B1458
		// (set) Token: 0x0601C6DE RID: 116446 RVA: 0x009B324A File Offset: 0x009B144A
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		[XmlElement("DataFields")]
		public string DataFields
		{
			get
			{
				return Utility.GetMemberString(this._datafields);
			}
			set
			{
				Utility.SetMemberString(ref this._datafields, value);
			}
		}

		// Token: 0x0601C6E0 RID: 116448 RVA: 0x009B3265 File Offset: 0x009B1465
		public bool ShouldSerializeDataFields()
		{
			return this._datafields != null && this._datafields.Length != 0;
		}

		// Token: 0x170093CE RID: 37838
		// (get) Token: 0x0601C6E2 RID: 116450 RVA: 0x009B3290 File Offset: 0x009B1490
		// (set) Token: 0x0601C6E1 RID: 116449 RVA: 0x009B3282 File Offset: 0x009B1482
		[XmlElement("DisplayName")]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string DisplayName
		{
			get
			{
				return Utility.GetMemberString(this._displayname);
			}
			set
			{
				Utility.SetMemberString(ref this._displayname, value);
			}
		}

		// Token: 0x170093CF RID: 37839
		// (get) Token: 0x0601C6E4 RID: 116452 RVA: 0x009B32AB File Offset: 0x009B14AB
		// (set) Token: 0x0601C6E3 RID: 116451 RVA: 0x009B329D File Offset: 0x009B149D
		[WebPartStorage(Storage.Shared)]
		[XmlElement("ViewFlag")]
		[Browsable(false)]
		public string ViewFlag
		{
			get
			{
				return Utility.ConvertFromSPViewFlags(((IListWebPart)this).ViewFlags);
			}
			set
			{
				((IListWebPart)this).ViewFlags = Utility.ConvertToSPViewFlags(value);
			}
		}

		// Token: 0x170093D0 RID: 37840
		// (get) Token: 0x0601C6E6 RID: 116454 RVA: 0x009B32C6 File Offset: 0x009B14C6
		// (set) Token: 0x0601C6E5 RID: 116453 RVA: 0x009B32B8 File Offset: 0x009B14B8
		[Browsable(false)]
		[XmlElement("Default")]
		[WebPartStorage(Storage.Shared)]
		public string Default
		{
			get
			{
				return Utility.GetMemberString(this._default);
			}
			set
			{
				Utility.SetMemberString(ref this._default, value);
			}
		}

		// Token: 0x170093D1 RID: 37841
		// (get) Token: 0x0601C6E8 RID: 116456 RVA: 0x009B32E1 File Offset: 0x009B14E1
		// (set) Token: 0x0601C6E7 RID: 116455 RVA: 0x009B32D3 File Offset: 0x009B14D3
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		[DefaultValue("")]
		public string ParameterBindings
		{
			get
			{
				return this._paramBindings;
			}
			set
			{
				Utility.SetMemberString(ref this._paramBindings, value);
			}
		}

		// Token: 0x170093D2 RID: 37842
		// (get) Token: 0x0601C6E9 RID: 116457 RVA: 0x009B32E9 File Offset: 0x009B14E9
		// (set) Token: 0x0601C6EA RID: 116458 RVA: 0x009B3300 File Offset: 0x009B1500
		[XmlAnyElement("ParamBindings")]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public XmlElement ParameterBindingsNode
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("ParamBindings", "http://schemas.microsoft.com/WebPart/v2/DataView", this.ParameterBindings);
			}
			set
			{
				string text = ((value == null) ? string.Empty : value.InnerText);
				if (text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
				{
					text = text.Substring(9, text.Length - 12);
				}
				this.ParameterBindings = text;
			}
		}

		// Token: 0x0601C6EB RID: 116459 RVA: 0x009B3351 File Offset: 0x009B1551
		public bool ShouldSerializeParameterBindingsNode()
		{
			return this._paramBindings != null && this._paramBindings.Length != 0;
		}

		// Token: 0x170093D3 RID: 37843
		// (get) Token: 0x0601C6ED RID: 116461 RVA: 0x009B3377 File Offset: 0x009B1577
		// (set) Token: 0x0601C6EC RID: 116460 RVA: 0x009B336E File Offset: 0x009B156E
		[DefaultValue(true)]
		[Resources("DataViewWebPartFireInitialRowLiteral", "Miscellaneous", "DataViewWebPartFireInitialRowDescription")]
		[WebPartStorage(Storage.Shared)]
		[XmlElement("FireInitialRow", IsNullable = false)]
		public bool FireInitialRow
		{
			get
			{
				return this._fireInitialRow;
			}
			set
			{
				this._fireInitialRow = value;
			}
		}

		// Token: 0x170093D4 RID: 37844
		// (get) Token: 0x0601C6EF RID: 116463 RVA: 0x009B33AF File Offset: 0x009B15AF
		// (set) Token: 0x0601C6EE RID: 116462 RVA: 0x009B337F File Offset: 0x009B157F
		[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
		[WebPartStorage(Storage.Personal)]
		[Browsable(false)]
		[XmlElement("NoDefaultStyle", IsNullable = false)]
		public string NoDefaultStyle
		{
			get
			{
				return this._noDefaultStyle;
			}
			set
			{
				Utility.SetMemberString(ref this._noDefaultStyle, value);
				base.UseDefaultStyles = 0 != string.Compare(this._noDefaultStyle, "TRUE", true, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0601C6F0 RID: 116464 RVA: 0x009B33B7 File Offset: 0x009B15B7
		public bool ShouldSerializeNoDefaultStyle()
		{
			return true;
		}

		// Token: 0x170093D5 RID: 37845
		// (get) Token: 0x0601C6F1 RID: 116465 RVA: 0x009B33BA File Offset: 0x009B15BA
		// (set) Token: 0x0601C6F2 RID: 116466 RVA: 0x009B33C4 File Offset: 0x009B15C4
		[DefaultValue("")]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string ListName
		{
			get
			{
				return this._listName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._listName = string.Empty;
					this._listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!SPUtility.TryParseGuid(value, out empty))
				{
					throw new DataViewWebPartException(WebPartPageResource.GetString("ListIdMustBeValidGuidFormat"));
				}
				this._listId = empty;
				this._listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170093D6 RID: 37846
		// (get) Token: 0x0601C6F3 RID: 116467 RVA: 0x009B3433 File Offset: 0x009B1633
		// (set) Token: 0x0601C6F4 RID: 116468 RVA: 0x009B343C File Offset: 0x009B163C
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public Guid ListId
		{
			get
			{
				return this._listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this._listId = Guid.Empty;
					this._listName = string.Empty;
					return;
				}
				this._listId = value;
				this._listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170093D7 RID: 37847
		// (get) Token: 0x0601C6F6 RID: 116470 RVA: 0x009B3499 File Offset: 0x009B1699
		// (set) Token: 0x0601C6F5 RID: 116469 RVA: 0x009B3490 File Offset: 0x009B1690
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(0)]
		public int ViewId
		{
			get
			{
				return this._viewid;
			}
			set
			{
				this._viewid = value;
			}
		}

		// Token: 0x170093D8 RID: 37848
		// (get) Token: 0x0601C6F8 RID: 116472 RVA: 0x009B34AA File Offset: 0x009B16AA
		// (set) Token: 0x0601C6F7 RID: 116471 RVA: 0x009B34A1 File Offset: 0x009B16A1
		[DefaultValue(SPViewFlags.Unknown)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.Shared)]
		public SPViewFlags ViewFlags
		{
			get
			{
				return this._viewflags;
			}
			set
			{
				this._viewflags = value;
			}
		}

		// Token: 0x170093D9 RID: 37849
		// (get) Token: 0x0601C6F9 RID: 116473 RVA: 0x009B34B2 File Offset: 0x009B16B2
		// (set) Token: 0x0601C6FA RID: 116474 RVA: 0x009B34BA File Offset: 0x009B16BA
		[Browsable(false)]
		[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
		[WebPartStorage(Storage.Shared)]
		public PAGETYPE PageType
		{
			get
			{
				return this._pagetype;
			}
			set
			{
				this._pagetype = value;
			}
		}

		// Token: 0x170093DA RID: 37850
		// (get) Token: 0x0601C6FB RID: 116475 RVA: 0x009B34C3 File Offset: 0x009B16C3
		// (set) Token: 0x0601C6FC RID: 116476 RVA: 0x009B34CB File Offset: 0x009B16CB
		internal override SPList SPList
		{
			get
			{
				return this._splist;
			}
			set
			{
				this._splist = value;
				if (value != null)
				{
					this.ListName = this._splist.InternalName;
				}
			}
		}

		// Token: 0x170093DB RID: 37851
		// (get) Token: 0x0601C6FD RID: 116477 RVA: 0x009B34E8 File Offset: 0x009B16E8
		[DefaultValue("")]
		[WebPartStorage(Storage.None)]
		internal string DspqFilterField
		{
			get
			{
				return this._dspqFilterField;
			}
		}

		// Token: 0x170093DC RID: 37852
		// (get) Token: 0x0601C6FE RID: 116478 RVA: 0x009B34F0 File Offset: 0x009B16F0
		[WebPartStorage(Storage.None)]
		[DefaultValue(null)]
		private ArrayList DspqSortFields
		{
			get
			{
				return this._dspqSortFields;
			}
		}

		// Token: 0x170093DD RID: 37853
		// (get) Token: 0x0601C6FF RID: 116479 RVA: 0x009B34F8 File Offset: 0x009B16F8
		// (set) Token: 0x0601C700 RID: 116480 RVA: 0x009B3500 File Offset: 0x009B1700
		[DefaultValue("")]
		[WebPartStorage(Storage.None)]
		internal bool DataRetrievalError
		{
			get
			{
				return this._dataRetrievalError;
			}
			set
			{
				this._dataRetrievalError = value;
			}
		}

		// Token: 0x0601C701 RID: 116481 RVA: 0x009B350C File Offset: 0x009B170C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void AfterDeserialize()
		{
			try
			{
				for (int i = base.UnknownXmlElements.Count - 1; i >= 0; i--)
				{
					XmlElement xmlElement = base.UnknownXmlElements[i];
					if (xmlElement.NamespaceURI == "http://schemas.microsoft.com/WebPart/v2/DataView")
					{
						base.UnknownXmlElements.Remove(xmlElement);
						base.SaveProperties = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x170093DE RID: 37854
		// (get) Token: 0x0601C702 RID: 116482 RVA: 0x009B3578 File Offset: 0x009B1778
		[DefaultValue(false)]
		[WebPartStorage(Storage.None)]
		public override bool IsPrivilegedUser
		{
			get
			{
				return this._isPrivilegedUser;
			}
		}

		// Token: 0x170093DF RID: 37855
		// (get) Token: 0x0601C703 RID: 116483 RVA: 0x009B3580 File Offset: 0x009B1780
		// (set) Token: 0x0601C704 RID: 116484 RVA: 0x009B35D0 File Offset: 0x009B17D0
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		internal ParameterNameValueHashtable ParameterValues
		{
			get
			{
				if ((ParameterNameValueHashtable)this.ViewState["ParamValues"] == null)
				{
					this.ViewState["ParamValues"] = new ParameterNameValueHashtable();
				}
				return (ParameterNameValueHashtable)this.ViewState["ParamValues"];
			}
			set
			{
				this.ViewState["ParamValues"] = value;
			}
		}

		// Token: 0x170093E0 RID: 37856
		// (get) Token: 0x0601C705 RID: 116485 RVA: 0x009B35E3 File Offset: 0x009B17E3
		[WebPartStorage(Storage.None)]
		[DefaultValue(null)]
		internal CacheKeyGenerator CacheKey
		{
			get
			{
				if (this._cacheKeyGenerator == null)
				{
					this._cacheKeyGenerator = new CacheKeyGenerator();
				}
				return this._cacheKeyGenerator;
			}
		}

		// Token: 0x170093E1 RID: 37857
		// (get) Token: 0x0601C706 RID: 116486 RVA: 0x009B35FE File Offset: 0x009B17FE
		// (set) Token: 0x0601C707 RID: 116487 RVA: 0x009B3606 File Offset: 0x009B1806
		[WebPartStorage(Storage.Shared)]
		[Resources("DataViewWebPartCacheDataStorageLiteral", "Miscellaneous", "DataViewWebPartCacheDataStorageDescription")]
		[DefaultValue(CacheDataStorage.eCDSDefault)]
		[XmlElement("CacheDataStorage", IsNullable = false)]
		public CacheDataStorage CacheDataStorageProperty
		{
			get
			{
				return this._cacheDataStorage;
			}
			set
			{
				this._cacheDataStorage = value;
			}
		}

		// Token: 0x0601C708 RID: 116488 RVA: 0x009B360F File Offset: 0x009B180F
		public bool ShouldSerializeCacheDataStorageProperty()
		{
			return true;
		}

		// Token: 0x170093E2 RID: 37858
		// (get) Token: 0x0601C709 RID: 116489 RVA: 0x009B3612 File Offset: 0x009B1812
		// (set) Token: 0x0601C70A RID: 116490 RVA: 0x009B361A File Offset: 0x009B181A
		[DefaultValue(0)]
		[WebPartStorage(Storage.Shared)]
		[Resources("DataViewWebPartPartCacheDataTimeoutLiteral", "Miscellaneous", "DataViewWebPartPartCacheDataTimeoutDescription")]
		[XmlElement("CacheDataTimeout")]
		public int CacheDataTimeout
		{
			get
			{
				return this._cacheDataTimeout;
			}
			set
			{
				this._cacheDataTimeout = value;
			}
		}

		// Token: 0x0601C70B RID: 116491 RVA: 0x009B3623 File Offset: 0x009B1823
		public bool ShouldSerializeCacheDataTimeout()
		{
			return true;
		}

		// Token: 0x170093E3 RID: 37859
		// (get) Token: 0x0601C70C RID: 116492 RVA: 0x009B3626 File Offset: 0x009B1826
		// (set) Token: 0x0601C70D RID: 116493 RVA: 0x009B362E File Offset: 0x009B182E
		[Resources("DataViewWebPartCacheXslStorageLiteral", "Miscellaneous", "DataViewWebPartCacheXslStorageDescription")]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(true)]
		[XmlElement("CacheXslStorage", IsNullable = false)]
		public bool CacheXslStorageProperty
		{
			get
			{
				return this._cacheXslStorage;
			}
			set
			{
				this._cacheXslStorage = value;
			}
		}

		// Token: 0x0601C70E RID: 116494 RVA: 0x009B3637 File Offset: 0x009B1837
		public bool ShouldSerializeCacheXslStorageProperty()
		{
			return true;
		}

		// Token: 0x0601C70F RID: 116495 RVA: 0x009B363A File Offset: 0x009B183A
		private bool ShouldXslCacheBeUsed()
		{
			return !this._bypassXSLCache && this._cacheXslStorage && base._cacheType == CacheType.CacheObject;
		}

		// Token: 0x170093E4 RID: 37860
		// (get) Token: 0x0601C710 RID: 116496 RVA: 0x009B3657 File Offset: 0x009B1857
		[WebPartStorage(Storage.None)]
		[DefaultValue(null)]
		internal DataSourceType DSType
		{
			get
			{
				if (this._dataSourceType == DataSourceType.eDSTUnknown)
				{
					this._dataSourceType = this.GetDataSourceType();
				}
				return this._dataSourceType;
			}
		}

		// Token: 0x0601C711 RID: 116497 RVA: 0x009B3674 File Offset: 0x009B1874
		internal Storage ResolveDataCacheStorage()
		{
			if (this._cacheDataStorageScheme == Storage.None)
			{
				if (base._cacheType != CacheType.CacheObject)
				{
					this._cacheDataStorageScheme = Storage.None;
					return this._cacheDataStorageScheme;
				}
				switch (this.DSType)
				{
				case DataSourceType.eDSTOLEDBAdapter:
					switch (this.CacheDataStorageProperty)
					{
					case CacheDataStorage.eCDSPerUser:
						this._cacheDataStorageScheme = Storage.Personal;
						goto IL_01A9;
					case CacheDataStorage.eCDSShared:
					case CacheDataStorage.eCDSDefault:
						this._cacheDataStorageScheme = (this.CheckForOLEDBDataSourceWindowsAuth() ? Storage.Personal : Storage.Shared);
						goto IL_01A9;
					}
					this._cacheDataStorageScheme = Storage.None;
					break;
				case DataSourceType.eDSTSQLAdapter:
					this._cacheDataStorageScheme = Storage.None;
					break;
				case DataSourceType.eDSTSTSAdapter:
					switch (this.CacheDataStorageProperty)
					{
					case CacheDataStorage.eCDSPerUser:
						this._cacheDataStorageScheme = Storage.Personal;
						goto IL_01A9;
					case CacheDataStorage.eCDSShared:
					case CacheDataStorage.eCDSDefault:
						switch (this.CheckForUserRightsToList())
						{
						case DataViewWebPart.ListAccessType.eLATNoAccess:
						case DataViewWebPart.ListAccessType.eLATOnlyMyOwn:
							this._cacheDataStorageScheme = Storage.None;
							goto IL_01A9;
						case DataViewWebPart.ListAccessType.eLATAllItems:
							this._cacheDataStorageScheme = (this._queryIsPerUser ? Storage.None : Storage.Shared);
							goto IL_01A9;
						default:
							goto IL_01A9;
						}
						break;
					}
					this._cacheDataStorageScheme = Storage.None;
					break;
				case DataSourceType.eDSTXMLURLAdapter:
					switch (this.CacheDataStorageProperty)
					{
					case CacheDataStorage.eCDSPerUser:
						this._cacheDataStorageScheme = Storage.Personal;
						goto IL_01A9;
					case CacheDataStorage.eCDSShared:
					case CacheDataStorage.eCDSDefault:
						this._cacheDataStorageScheme = ((this.CheckIsFileOnDifferentServer() && !this.CheckForXmlUrlWindowsAuth()) ? Storage.Shared : Storage.Personal);
						goto IL_01A9;
					}
					this._cacheDataStorageScheme = Storage.None;
					break;
				case DataSourceType.eDSTSOAPAdapter:
					switch (this.CacheDataStorageProperty)
					{
					case CacheDataStorage.eCDSPerUser:
						this._cacheDataStorageScheme = Storage.Personal;
						goto IL_01A9;
					case CacheDataStorage.eCDSShared:
					case CacheDataStorage.eCDSDefault:
						this._cacheDataStorageScheme = Storage.Shared;
						goto IL_01A9;
					}
					this._cacheDataStorageScheme = Storage.None;
					break;
				default:
					this._cacheDataStorageScheme = Storage.None;
					break;
				}
			}
			IL_01A9:
			return this._cacheDataStorageScheme;
		}

		// Token: 0x0601C712 RID: 116498 RVA: 0x009B3830 File Offset: 0x009B1A30
		private bool CheckForOLEDBDataSourceWindowsAuth()
		{
			XmlDocument dataQueryXml = this.DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
			XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Header/dsp:connection/dsp:connectionString", dataQueryNSMgr);
			if (xmlNode == null || xmlNode.InnerText == null || xmlNode.InnerText.Length == 0)
			{
				return false;
			}
			string innerText = xmlNode.InnerText;
			int num = innerText.IndexOf("Integrated Security");
			if (num <= 0)
			{
				return false;
			}
			num = innerText.IndexOf("=", num);
			if (num <= 0)
			{
				return false;
			}
			num++;
			int num2 = innerText.IndexOf(";", num);
			if (num2 <= 0)
			{
				num2 = innerText.Length - 1;
			}
			string text = innerText.Substring(num, num2 - num);
			return text == "SSPI";
		}

		// Token: 0x0601C713 RID: 116499 RVA: 0x009B38E8 File Offset: 0x009B1AE8
		private bool CheckForXmlUrlWindowsAuth()
		{
			XmlDocument dataQueryXml = this.DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
			return dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Header/dsp:authentication/dsp:windows", dataQueryNSMgr) != null;
		}

		// Token: 0x0601C714 RID: 116500 RVA: 0x009B3918 File Offset: 0x009B1B18
		private DataViewWebPart.ListAccessType CheckForUserRightsToList()
		{
			QueryRequest queryRequest = null;
			string empty = string.Empty;
			IDspAdapter dspAdapter = null;
			try
			{
				XmlNode xmlNode = this.DataQueryXml.SelectSingleNode("//udc:ConnectionInfo/udcs:Location", this.DataQueryNSMgr);
				string innerText = xmlNode.InnerText;
				string text;
				DataViewWebPart.GetAssemblyInfoForAdapter(innerText, out empty, out text);
				if (empty != "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")
				{
					return DataViewWebPart.ListAccessType.eLATNoAccess;
				}
				if (!DataViewWebPart.DspGatherDSPandQuery(this.DataQueryXml, this.DataQueryNSMgr, base.Web, false, out dspAdapter, out queryRequest, out empty))
				{
					return DataViewWebPart.ListAccessType.eLATNoAccess;
				}
			}
			catch (Exception)
			{
				return DataViewWebPart.ListAccessType.eLATNoAccess;
			}
			if (queryRequest == null)
			{
				return DataViewWebPart.ListAccessType.eLATNoAccess;
			}
			if (dspAdapter.DataRoot != null && dspAdapter.DataRoot.Root != null)
			{
				string text2 = dspAdapter.DataRoot.Root;
				if (text2 == null || text2.Trim().Length == 0)
				{
					if (base.Web == null)
					{
						return DataViewWebPart.ListAccessType.eLATNoAccess;
					}
					text2 = base.Web.Url;
				}
				else if (text2.StartsWith("/"))
				{
					if (base.Web == null)
					{
						return DataViewWebPart.ListAccessType.eLATNoAccess;
					}
					Uri contextUri = SPAlternateUrl.ContextUri;
					string absoluteUri = contextUri.AbsoluteUri;
					string pathAndQuery = contextUri.PathAndQuery;
					int length = pathAndQuery.Length;
					if (text2 == "/")
					{
						text2 = text2.Remove(0, 1);
					}
					text2 = absoluteUri.Remove(absoluteUri.Length - length, length) + text2;
				}
				if (queryRequest.DSQuery != null)
				{
					string empty2 = string.Empty;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					this.ProcessQuerySelect(queryRequest.DSQuery.Select, ref empty2, ref empty3, ref empty4);
					text2 = text2.Trim(new char[] { '\n' });
					string text3 = HttpUtility.UrlDecode(text2 + empty3, new UTF8Encoding());
					SPSite spsite = null;
					try
					{
						SPWeb spweb;
						if (base.Web != null)
						{
							if (!(base.Web.Url != text3))
							{
								spweb = base.Web;
								goto IL_0220;
							}
						}
						try
						{
							spsite = new SPSite(text3);
						}
						catch
						{
							return DataViewWebPart.ListAccessType.eLATNoAccess;
						}
						if (spsite == null || spsite.ID != SPContext.GetContext(HttpContext.Current).Site.ID)
						{
							return DataViewWebPart.ListAccessType.eLATNoAccess;
						}
						spweb = spsite.OpenWeb();
						IL_0220:
						SPList splist = spweb.Lists.ItemByInternalName(empty4, false);
						if (splist == null)
						{
							return DataViewWebPart.ListAccessType.eLATNoAccess;
						}
						DataViewWebPart.ListAccessType listAccessType = DataViewWebPart.ListAccessType.eLATNoAccess;
						if (splist.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
						{
							DateTime lastItemModifiedDate = splist.LastItemModifiedDate;
							this.CacheKey.AddNameValue("DVWPListTS", lastItemModifiedDate.ToString());
							if (splist.ReadSecurity == 1)
							{
								listAccessType = DataViewWebPart.ListAccessType.eLATAllItems;
							}
							else
							{
								listAccessType = DataViewWebPart.ListAccessType.eLATOnlyMyOwn;
							}
						}
						return listAccessType;
					}
					finally
					{
						if (spsite != null)
						{
							spsite.Close();
						}
					}
				}
				return DataViewWebPart.ListAccessType.eLATNoAccess;
			}
			return DataViewWebPart.ListAccessType.eLATNoAccess;
		}

		// Token: 0x0601C715 RID: 116501 RVA: 0x009B3BE8 File Offset: 0x009B1DE8
		private bool CheckIsFileOnDifferentServer()
		{
			if (this.DataQueryXml == null)
			{
				return false;
			}
			bool flag;
			try
			{
				QueryRequest queryRequest = null;
				string empty = string.Empty;
				IDspAdapter dspAdapter = null;
				if (!DataViewWebPart.DspGatherDSPandQuery(this.DataQueryXml, this.DataQueryNSMgr, base.Web, true, out dspAdapter, out queryRequest, out empty))
				{
					flag = false;
				}
				else
				{
					string value = this.DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:ptQuery/dataurl:Url/@href", this.DataQueryNSMgr).Value;
					flag = value.IndexOf(base.Web.Site.Url) < 0;
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601C716 RID: 116502 RVA: 0x009B3C80 File Offset: 0x009B1E80
		internal int ResolveDataCacheTimeout()
		{
			if (this.CacheDataTimeout > 0)
			{
				return this.CacheDataTimeout;
			}
			switch (this.DSType)
			{
			case DataSourceType.eDSTOLEDBAdapter:
			case DataSourceType.eDSTSQLAdapter:
				return 15;
			case DataSourceType.eDSTSTSAdapter:
				return 15;
			case DataSourceType.eDSTXMLURLAdapter:
				return 60;
			case DataSourceType.eDSTSOAPAdapter:
				return 60;
			default:
				return 60;
			}
		}

		// Token: 0x170093E5 RID: 37861
		// (get) Token: 0x0601C717 RID: 116503 RVA: 0x009B3CD0 File Offset: 0x009B1ED0
		private string XslText
		{
			get
			{
				if (this._cachedXSL != null)
				{
					return this._cachedXSL;
				}
				if (this.XslLink != null)
				{
					base.TryToGetFileFromDatabase((this.Page == null || Utility.CheckForCustomToolpane(this.Page)) ? new Uri(new Uri(base.Web.Url), this.XslLink) : base.GetFullURLPath(this.XslLink), out this._cachedXSL);
					this._bypassXSLCache = true;
				}
				else
				{
					this._cachedXSL = this.Xsl;
				}
				return this._cachedXSL;
			}
		}

		// Token: 0x170093E6 RID: 37862
		// (get) Token: 0x0601C718 RID: 116504 RVA: 0x009B3D5C File Offset: 0x009B1F5C
		private XmlDocument DataQueryXml
		{
			get
			{
				if (this._dataQueryXml == null)
				{
					this._dataQueryXml = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this._dataQueryString)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						this._dataQueryXml.Load(xmlTextReader);
					}
				}
				return this._dataQueryXml;
			}
		}

		// Token: 0x170093E7 RID: 37863
		// (get) Token: 0x0601C719 RID: 116505 RVA: 0x009B3DC4 File Offset: 0x009B1FC4
		private XmlNamespaceManager DataQueryNSMgr
		{
			get
			{
				if (this._nsManager == null)
				{
					this._nsManager = new XmlNamespaceManager(this.DataQueryXml.NameTable);
					this._nsManager.AddNamespace("dsp", "http://schemas.microsoft.com/sharepoint/dsp");
					this._nsManager.AddNamespace("udc", "http://schemas.microsoft.com/data/udc");
					this._nsManager.AddNamespace("udcs", "http://schemas.microsoft.com/data/udc/soap");
					this._nsManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
					this._nsManager.AddNamespace("dataurl", "http://schemas.microsoft.com/sharepoint/dsp/xmlurl");
				}
				return this._nsManager;
			}
		}

		// Token: 0x0601C71A RID: 116506 RVA: 0x009B3E60 File Offset: 0x009B2060
		internal override void RecordNameValuesFromClick(string nameValuesString)
		{
			string[] array = nameValuesString.Split(new char[] { '#' });
			if (array.Length == 0)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num == -1)
				{
					return;
				}
				string text = array[i].Substring(0, num);
				string text2 = array[i].Substring(num + 1);
				text2 = this.P2PConnDecode(text2);
				text2 = text2.Trim();
				if (text.Length > 0)
				{
					this._nameValuesFromClick[text] = text2;
				}
			}
		}

		// Token: 0x0601C71B RID: 116507 RVA: 0x009B3EEC File Offset: 0x009B20EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArg)
		{
			if (eventArg != null && eventArg.IndexOf("NotUTF8") == -1)
			{
				eventArg = this.UTF8toUnicode(eventArg);
			}
			bool flag = false;
			SPWeb spweb = (SPWeb)this.Context.Items["HttpHandlerSPWeb"];
			if (spweb != null)
			{
				try
				{
					flag = spweb.Request.ValidateFormDigest(SPAlternateUrl.ContextUri.OriginalString, null);
				}
				catch (Exception)
				{
				}
			}
			if (!flag)
			{
				return;
			}
			if (eventArg == null)
			{
				return;
			}
			string[] array = eventArg.Split(new char[] { ';' });
			foreach (string text in array)
			{
				if (string.Compare(text, 0, "__connect", 0, 9, false, CultureInfo.InvariantCulture) == 0)
				{
					string text2 = text.Substring(11, text.Length - 12);
					base.Connections = this._fullConnections;
					string text3 = base.RecordConnectCommand(text2, true);
					if (text3.Length != 0)
					{
						this.RemoveUnneededProviderConnections(text3);
					}
					this._viewClicked = true;
				}
				else if (string.Compare(text, 0, "__dspq-filter", 0, 13, false, CultureInfo.InvariantCulture) == 0)
				{
					string text4 = text.Substring(15, text.Length - 16);
					int num = text4.IndexOf('=');
					if (num != -1)
					{
						this._dspqFilterField = text4.Substring(0, num);
						this._dspqFilterValue = text4.Substring(num + 1);
						if (this._dspqFilterField.Length == 0 || this._dspqFilterValue == "##dvt_all##")
						{
							this._dspqFilterField = null;
							this._dspqFilterValue = null;
						}
						else
						{
							if (this._dspqFilterField[0] == '@')
							{
								this._dspqFilterField = this._dspqFilterField.Substring(1);
							}
							if (this._dspqFilterValue.Length == 0 || this._dspqFilterValue == "##dvt_empty##")
							{
								this._dspqFilterValue = null;
							}
						}
						this.ViewState["PreviousConnectionNameFromClick"] = null;
						this.ViewState["PreviousNameValuesFromClick"] = null;
					}
				}
				else if (string.Compare(text, 0, "__dspq-sort", 0, 11, false, CultureInfo.InvariantCulture) == 0)
				{
					string text5 = text.Substring(13, text.Length - 14);
					string[] array3 = text5.Split(new char[] { ',' });
					if (this._dspqSortFields == null && array3.Length > 0)
					{
						this._dspqSortFields = new ArrayList();
					}
					foreach (string text6 in array3)
					{
						int num2 = text6.IndexOf('=');
						if (num2 != -1)
						{
							string text7 = text6.Substring(0, num2);
							if (text7.Length > 0)
							{
								SortFieldSpec sortFieldSpec = new SortFieldSpec();
								sortFieldSpec.FieldName = text7;
								if (string.Compare(text6.Substring(num2 + 1), 0, "D", 0, 1, true, CultureInfo.InvariantCulture) == 0)
								{
									sortFieldSpec.Ascending = false;
								}
								else
								{
									sortFieldSpec.Ascending = true;
								}
								this._dspqSortFields.Add(sortFieldSpec);
							}
						}
					}
				}
				else
				{
					int num3 = text.IndexOf('=');
					if (num3 != -1)
					{
						string text8 = text.Substring(0, num3);
						if (text8.Length > 0)
						{
							string text9 = text.Substring(num3 + 2, text.Length - num3 - 3);
							if (this._postbackParams == null)
							{
								this._postbackParams = new ParameterNameValueHashtable();
							}
							this._postbackParams.Set(text8, text9);
						}
					}
				}
			}
		}

		// Token: 0x0601C71C RID: 116508 RVA: 0x009B4258 File Offset: 0x009B2458
		private string UTF8toUnicode(string utf8String)
		{
			string text = "";
			if (utf8String.Length == 0)
			{
				return text;
			}
			byte[] array = new byte[utf8String.Length];
			for (int i = 0; i < utf8String.Length; i++)
			{
				array[i] = (byte)utf8String[i];
			}
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return utf8Encoding.GetString(array);
		}

		// Token: 0x0601C71D RID: 116509 RVA: 0x009B42AC File Offset: 0x009B24AC
		private string P2PConnDecode(string encoded)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < encoded.Length; i++)
			{
				if (encoded[i] == '&' && i + 2 < encoded.Length)
				{
					string text;
					switch (text = encoded.Substring(i, 3))
					{
					case "&27":
						stringBuilder.Append('\'');
						i += 2;
						goto IL_013F;
					case "&3B":
						stringBuilder.Append(';');
						i += 2;
						goto IL_013F;
					case "&2A":
						stringBuilder.Append('*');
						i += 2;
						goto IL_013F;
					case "&23":
						stringBuilder.Append('#');
						i += 2;
						goto IL_013F;
					case "&5C":
						stringBuilder.Append('\\');
						i += 2;
						goto IL_013F;
					case "&26":
						stringBuilder.Append('&');
						i += 2;
						goto IL_013F;
					}
					stringBuilder.Append(encoded[i]);
				}
				else
				{
					stringBuilder.Append(encoded[i]);
				}
				IL_013F:;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C71E RID: 116510 RVA: 0x009B4410 File Offset: 0x009B2610
		private void ResolveParameterBindingsToParameterValues()
		{
			if (this.ParameterBindings == null || this.ParameterBindings.Length == 0)
			{
				return;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.ParameterBindings));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			try
			{
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "ParameterBinding" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/office/fpddw")
					{
						string text = null;
						string text2 = null;
						string text3 = string.Empty;
						if (xmlTextReader.MoveToAttribute("Name"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("DefaultValue"))
						{
							text2 = xmlTextReader.Value;
						}
						else if (xmlTextReader.MoveToAttribute("Default"))
						{
							text2 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Location"))
						{
							text3 = xmlTextReader.Value;
						}
						string[] array = text3.Split(new char[] { ';' });
						foreach (string text4 in array)
						{
							if (string.Compare(text4, 0, "QueryString", 0, 11, false, CultureInfo.InvariantCulture) == 0)
							{
								string text5 = text4.Substring(12, text4.Length - 13);
								string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, text5);
								if (value != null)
								{
									this.ParameterValues.Set(text, value);
									break;
								}
							}
							else if (string.Compare(text4, 0, "Form", 0, 4, false, CultureInfo.InvariantCulture) == 0)
							{
								string text6 = text4.Substring(5, text4.Length - 6);
								string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, text6, SPRequestParameterSource.Form);
								if (value2 != null)
								{
									this.ParameterValues.Set(text, value2);
									break;
								}
							}
							else if (string.Compare(text4, 0, "Postback", 0, 8, false, CultureInfo.InvariantCulture) == 0)
							{
								string text7 = null;
								if (this._postbackParams != null)
								{
									text7 = this._postbackParams.GetAt(text);
								}
								if (text7 != null)
								{
									if (text == "dvt_filterval" && text7 == "##dvt_empty##")
									{
										text7 = "";
									}
									else if (text == "dvt_filterval")
									{
										text7 = this.P2PConnDecode(text7);
									}
									if ((text == "dvt_sorttype" || text == "dvt_groupsorttype") && text7 != "number")
									{
										text7 = "text";
									}
									this.ParameterValues.Set(text, text7);
									break;
								}
							}
							else if (string.Compare(text4, 0, "WPVariable", 0, 10, false, CultureInfo.InvariantCulture) == 0)
							{
								string text8 = text4.Substring(11, text4.Length - 12);
								string text9 = base.ReplaceTokens(text8);
								if (text9 != null && text9 != text8)
								{
									this.ParameterValues.Set(text, text9);
									break;
								}
							}
							else
							{
								if (string.Compare(text4, 0, "CAMLVariable", 0, 12) == 0)
								{
									if (text == "Today")
									{
										this.ParameterValues.Set(text, DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
										break;
									}
									if (!(text == "UserID") || base.Web == null)
									{
										goto IL_037D;
									}
									if (!SPUtilityInternal.IsUserAuthenticated)
									{
										break;
									}
									using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
									{
										try
										{
											this.ParameterValues.Set(text, base.Web.CurrentUser.Name);
										}
										catch
										{
										}
										break;
									}
								}
								if (text4 == "SSOTicket")
								{
									SsoHelper ssoHelper = new SsoHelper();
									string text10 = ssoHelper.SsoGetTicket();
									if (text10 != null)
									{
										this.ParameterValues.Set(text, text10);
										break;
									}
								}
							}
							IL_037D:;
						}
						if (text != null && this.ParameterValues.Collection[text] == null && text2 != null)
						{
							this.ParameterValues.Set(text, text2);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0601C71F RID: 116511 RVA: 0x009B4830 File Offset: 0x009B2A30
		private XsltArgumentList ResolveParameterValuesToXsl()
		{
			XsltArgumentList xsltArgumentList = new XsltArgumentList();
			DdwRuntime ddwRuntime = new DdwRuntime();
			ddwRuntime.Wp = this;
			ddwRuntime.RangeExceeded = false;
			ddwRuntime.NameChangedCounter = 0;
			ddwRuntime.RecordFirstGenConnect = this.FireInitialRow;
			if (this.IsMondoCAMLWebPart() && this.ResolveDataCacheStorage() != Storage.None)
			{
				if (this.SPList == null)
				{
					this.SPList = (SPList)base.PartCacheRead(Storage.Shared, "SPList");
				}
				if (base.FormUrl == null)
				{
					base.FormUrl = (NameValueCollection)base.PartCacheRead(Storage.Shared, "FormURL");
				}
				if (this._userEmails == null)
				{
					UserCollection userCollection = (UserCollection)base.PartCacheRead(Storage.Shared, "UserTable");
					if (userCollection != null)
					{
						this._userEmails = userCollection.userEmails;
						this._userLogins = userCollection.userLogins;
						this._userIDs = userCollection.userIDs;
					}
				}
			}
			base.ResolveMondoCAMLParamValues(xsltArgumentList, ddwRuntime);
			xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v2/DataView/runtime", ddwRuntime);
			if (this.ParameterValues.Collection.Count == 0)
			{
				return xsltArgumentList;
			}
			if (this.ParameterValues.Collection["dvt_filterval"] != null && this.ParameterValues.GetAt("dvt_filterval") == "##dvt_all##")
			{
				this.ParameterValues.Collection.Remove("dvt_filterval");
				if (this.ParameterValues.Collection["dvt_filterfield"] != null)
				{
					this.ParameterValues.Collection.Remove("dvt_filterfield");
				}
			}
			if (this.ParameterValues.Collection["dvt_curselkey"] != null && this.ParameterValues.GetAt("dvt_curselkey") == "##init##" && !this.FireInitialRow)
			{
				this.ParameterValues.Set("dvt_curselkey", "");
			}
			foreach (object obj in this.ParameterValues.Collection)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				string text2 = (string)dictionaryEntry.Value;
				xsltArgumentList.AddParam(text, string.Empty, text2);
			}
			return xsltArgumentList;
		}

		// Token: 0x0601C720 RID: 116512 RVA: 0x009B4A68 File Offset: 0x009B2C68
		private void ResolveParameterValuesToQueryCPBs()
		{
			if (this.IsMondoCAMLWebPart() && SPUtilityInternal.IsUserAuthenticated && base.Web.CurrentUser == null)
			{
				return;
			}
			if (this.ParameterValues.Collection["dvt_filterfield"] != null && this.ParameterValues.Collection["dvt_adhocmode"] != null && this.ParameterValues.GetAt("dvt_adhocmode") == "false()")
			{
				this.ParameterValues.Set("dvt_firstrow", "1");
				this.ParameterValues.Collection.Remove("dvt_nextpagedata");
				this.ParameterValues.Collection.Remove("StartPosition");
				this.ParameterValues.Collection.Remove("dvt_adhocmode");
			}
			if (this._postbackParams != null && (this._postbackParams.GetAt("dvt_sortfield") != null || this._postbackParams.GetAt("dvt_groupfield") != null))
			{
				this.ParameterValues.Set("dvt_firstrow", "1");
				this.ParameterValues.Collection.Remove("dvt_nextpagedata");
				this.ParameterValues.Collection.Remove("StartPosition");
			}
			try
			{
				XmlNodeList xmlNodeList = this.DataQueryXml.SelectNodes("/udc:ConnectionInfo/udc:ClientParameterBindings/udc:ClientParameterBinding", this.DataQueryNSMgr);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement != null)
					{
						XmlAttribute xmlAttribute = xmlNode.Attributes["Name"];
						if (xmlAttribute != null && xmlAttribute.Value != null && this.ParameterValues.Collection[xmlAttribute.Value] != null)
						{
							xmlElement.SetAttribute("DefaultValue", this.ParameterValues.GetAt(xmlAttribute.Value));
							this.CacheKey.AddNameValue(xmlAttribute.Value, this.ParameterValues.GetAt(xmlAttribute.Value));
							if (xmlAttribute.Value == "UserID")
							{
								this._queryIsPerUser = true;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DataViewWebPart.ThrowDataViewError(ex);
			}
		}

		// Token: 0x0601C721 RID: 116513 RVA: 0x009B4CB4 File Offset: 0x009B2EB4
		private void SafeLoadAndTransform(XmlTextReader xrdrXSL, XslCompiledTransform xslt, XPathNavigator nav, XsltArgumentList argList)
		{
			try
			{
				XslCompiledTransform xslCompiledTransform = (XslCompiledTransform)base.PartCacheRead(Storage.Shared, "DVWPXSL");
				if (!this.ShouldXslCacheBeUsed() || xslCompiledTransform == null)
				{
					xslt = new XslCompiledTransform();
					xslt.Load(new XmlTextReader(new StringReader(this.XslText))
					{
						DtdProcessing = DtdProcessing.Prohibit
					}, XsltSettings.Default, null);
					if (this.ShouldXslCacheBeUsed())
					{
						TimeSpan timeSpan = new TimeSpan(1, 0, 0, 0);
						base.PartCacheWrite(Storage.Shared, "DVWPXSL", xslt, timeSpan);
					}
				}
				else
				{
					xslt = xslCompiledTransform;
				}
				MemoryStream memoryStream = new MemoryStream();
				StreamReader streamReader = new StreamReader(memoryStream, true);
				SeekOrigin seekOrigin = SeekOrigin.Begin;
				xslt.Transform(nav, argList, XmlWriter.Create(memoryStream), null);
				memoryStream.Seek(0L, seekOrigin);
				this._partContent = streamReader.ReadToEnd();
			}
			catch (SecurityException)
			{
				this._partContent = string.Format(CultureInfo.InvariantCulture, "<table border=\"0\" cellspacing=\"0\" width=\"138\"><tr><td bgcolor=\"#C0C0C0\" bordercolor=\"#000000\" height=\"48\" width=\"138\" style=\"border-style: solid; border-width: 1\" ><font face=\"Tahoma\" size=\"2\">{0}</font></td></tr></table>", new object[] { WebPartPageResource.GetString("ScriptPermissionError") });
			}
		}

		// Token: 0x0601C722 RID: 116514 RVA: 0x009B4DAC File Offset: 0x009B2FAC
		private void ProcessDataView()
		{
			if (this._dataRetrievalError)
			{
				this._partContent = WebPartPageResource.GetString("DataViewGenericError");
				return;
			}
			if (this.XslText != null && this.XslText.Length != 0)
			{
				try
				{
					XPathNavigator xpathNavigator = null;
					if (this.ResolveDataCacheStorage() != Storage.None)
					{
						xpathNavigator = (XPathNavigator)base.PartCacheRead(this.ResolveDataCacheStorage(), this.CacheKey.GetCacheKey());
					}
					if (xpathNavigator == null)
					{
						if (this._stsAdapterData != null && this._stsAdapterData.listItems != null && this._stsAdapterData.schemaCollection != null)
						{
							xpathNavigator = new ListItemNavigator(this._stsAdapterData.listItems, this._stsAdapterData.schemaCollection, this._stsAdapterData.isLookupArray, this._stsAdapterData.rowCount, this._stsAdapterData.resultRoot, this._stsAdapterData.resultRow);
						}
						else
						{
							xpathNavigator = new XPathDocument(new XmlTextReader(new StringReader(this.ProcessTimeFetchData()))
							{
								DtdProcessing = DtdProcessing.Prohibit
							}).CreateNavigator();
						}
						if (this.ResolveDataCacheStorage() != Storage.None)
						{
							TimeSpan timeSpan = TimeSpan.FromSeconds((double)this.ResolveDataCacheTimeout());
							base.PartCacheWrite(this.ResolveDataCacheStorage(), this.CacheKey.GetCacheKey(), xpathNavigator, timeSpan);
							if (this.IsMondoCAMLWebPart())
							{
								if (this.SPList != null)
								{
									base.PartCacheWrite(Storage.Shared, "SPList", this.SPList, timeSpan);
								}
								if (base.FormUrl != null)
								{
									base.PartCacheWrite(Storage.Shared, "FormURL", base.FormUrl, timeSpan);
								}
								if (this._userEmails != null)
								{
									base.PartCacheWrite(Storage.Shared, "UserTable", new UserCollection
									{
										userEmails = this._userEmails,
										userLogins = this._userLogins,
										userIDs = this._userIDs
									}, timeSpan);
								}
							}
						}
					}
					xpathNavigator.MoveToRoot();
					if (xpathNavigator.HasChildren && xpathNavigator.MoveToFirstChild() && xpathNavigator.HasChildren && xpathNavigator.MoveToFirstChild() && xpathNavigator.MoveToNext() && xpathNavigator.LocalName == "pagingInfo" && xpathNavigator.HasChildren && xpathNavigator.MoveToFirstChild() && xpathNavigator.LocalName == "next")
					{
						this.ParameterValues.Set("dvt_nextpagedata", xpathNavigator.Value);
					}
					xpathNavigator.MoveToRoot();
					XsltArgumentList xsltArgumentList = this.ResolveParameterValuesToXsl();
					XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
					StringReader stringReader = new StringReader(this.XslText);
					this.SafeLoadAndTransform(new XmlTextReader(stringReader)
					{
						DtdProcessing = DtdProcessing.Prohibit
					}, xslCompiledTransform, xpathNavigator, xsltArgumentList);
					return;
				}
				catch (Exception)
				{
					this._partContent = WebPartPageResource.GetString("DataViewBadXslXmlText");
					return;
				}
			}
			this._partContent = WebPartPageResource.GetString("DataViewEmptyXslText");
		}

		// Token: 0x0601C723 RID: 116515 RVA: 0x009B5058 File Offset: 0x009B3258
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			try
			{
				writer.Write(SPHttpUtility.NoEncode(this._partContent));
			}
			catch (NeedSsoCredentialsException ex)
			{
				writer.Write(SPHttpUtility.NoEncode(DataViewWebPart.RenderSsoNeedsCredentialsUI(ex.GetCredsUrl)));
			}
			catch (NeedHybridSsoCredentialsException ex2)
			{
				writer.Write(SPHttpUtility.NoEncode(DataViewWebPart.RenderHybridSsoNeedsCredentialsUI(ex2.GetCredsUrl)));
			}
		}

		// Token: 0x0601C724 RID: 116516 RVA: 0x009B50C8 File Offset: 0x009B32C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			return "";
		}

		// Token: 0x0601C725 RID: 116517 RVA: 0x009B50D0 File Offset: 0x009B32D0
		private bool IsLocalDataSource()
		{
			if (this.DataQueryXml == null)
			{
				return false;
			}
			bool flag;
			try
			{
				string value = this.DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/udcs:Location", this.DataQueryNSMgr).Value;
				if (value == "STSDataAdapter")
				{
					flag = true;
				}
				else if (value != "XMLURLDataAdapter" && value != "CGIXMLDataAdapter")
				{
					flag = false;
				}
				else
				{
					string value2 = this.DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:ptQuery/dataurl:Url/@Method", this.DataQueryNSMgr).Value;
					if (value2 != "GET")
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			return flag;
		}

		// Token: 0x0601C726 RID: 116518 RVA: 0x009B5178 File Offset: 0x009B3378
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
			if (((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(this.Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
			{
				return new ToolPart[]
				{
					new DataViewToolPart(),
					webPartToolPart,
					customPropertyToolPart
				};
			}
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { webPartToolPart, customPropertyToolPart };
		}

		// Token: 0x0601C727 RID: 116519 RVA: 0x009B520A File Offset: 0x009B340A
		private string ProcessTimeFetchData()
		{
			if (this._fetchedData == null)
			{
				this._fetchedData = this.DoGetData();
			}
			return this._fetchedData;
		}

		// Token: 0x0601C728 RID: 116520 RVA: 0x009B5228 File Offset: 0x009B3428
		private void OnPreRender(object sender, EventArgs e)
		{
			try
			{
				if (this._dataQueryString == null || (this._xsl == null && this._xslLink == null))
				{
					if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
					{
						this._partContent = FrameworkClassesToolPart.CreateDefaultMessage(this, "DataViewPartDefaultMessage");
					}
				}
				else
				{
					this.DoPreRender();
				}
			}
			catch (DataViewWebPartException)
			{
				this._partContent = WebPartPageResource.GetString("DataViewBadXslXmlText");
			}
		}

		// Token: 0x0601C729 RID: 116521 RVA: 0x009B529C File Offset: 0x009B349C
		private void DoPreRender()
		{
			if (this._startedPreRender)
			{
				return;
			}
			this._startedPreRender = true;
			this.ResolveParameterBindingsToParameterValues();
			this.PreGetData();
			this.ProcessTimeFetchData();
			string xslText = this.XslText;
			if (xslText == null || xslText == string.Empty)
			{
				if (!Utility.CheckForCustomToolpane(this.Page))
				{
					DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewEmptyXslText"), Dvwp.ErrorCodeEmptyXslText));
					return;
				}
			}
			else
			{
				base.RegisterWebPartLoadTask(delegate
				{
					this.ProcessDataView();
				});
			}
		}

		// Token: 0x0601C72A RID: 116522 RVA: 0x009B5324 File Offset: 0x009B3524
		private void MassageDspqQuery()
		{
			if (this._DSPQQueryMassaged)
			{
				return;
			}
			if (this._dspqFilterField == null && this.ParameterValues.Collection["dvt_adhocfiltermode"] != null && this.ParameterValues.GetAt("dvt_adhocfiltermode") == "query" && this.ParameterValues.Collection["dvt_filterfield"] != null)
			{
				this._dspqFilterField = this.ParameterValues.GetAt("dvt_filterfield");
				this._dspqFilterValue = this.ParameterValues.GetAt("dvt_filterval");
				if (this._dspqFilterField.Length == 0 || this._dspqFilterValue == "##dvt_all##")
				{
					this._dspqFilterField = null;
					this._dspqFilterValue = null;
				}
				else
				{
					if (this._dspqFilterField[0] == '@')
					{
						this._dspqFilterField = this._dspqFilterField.Substring(1);
					}
					if (this._dspqFilterValue.Length == 0 || this._dspqFilterValue == "##dvt_empty##")
					{
						this._dspqFilterValue = null;
					}
				}
			}
			if (this._dspqFilterField == null && (this._dspqSortFields == null || this._dspqSortFields.Count == 0))
			{
				return;
			}
			try
			{
				XmlDocument dataQueryXml = this.DataQueryXml;
				XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
				XmlElement documentElement = dataQueryXml.DocumentElement;
				XmlNode xmlNode = documentElement.SelectSingleNode("soap:Body/dsp:queryRequest/dsp:dsQuery/dsp:Query", dataQueryNSMgr);
				if (xmlNode != null)
				{
					if (this._dspqFilterField != null && this._dspqFilterField.Length > 0)
					{
						this.AddNewDspqFilterClause(this._dspqFilterField, this._dspqFilterValue);
					}
					if (this._dspqSortFields != null && this._dspqSortFields.Count > 0)
					{
						XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:OrderBy", dataQueryNSMgr);
						if (xmlNode2 == null)
						{
							xmlNode2 = dataQueryXml.CreateElement("dsp:OrderBy", "http://schemas.microsoft.com/sharepoint/dsp");
							xmlNode.AppendChild(xmlNode2);
						}
						Hashtable hashtable = new Hashtable();
						foreach (object obj in this._dspqSortFields)
						{
							SortFieldSpec sortFieldSpec = (SortFieldSpec)obj;
							if (hashtable[sortFieldSpec.FieldName] == null)
							{
								hashtable[sortFieldSpec.FieldName] = "1";
								XmlElement xmlElement = dataQueryXml.CreateElement("dsp:OrderField", "http://schemas.microsoft.com/sharepoint/dsp");
								xmlElement.SetAttribute("Name", "", sortFieldSpec.FieldName);
								xmlElement.SetAttribute("Direction", "", sortFieldSpec.Ascending ? "ASC" : "DESC");
								xmlNode2.AppendChild(xmlElement);
								this.CacheKey.AddNameValue("dspqSortField" + sortFieldSpec.FieldName, sortFieldSpec.Ascending ? "ASC" : "DESC");
							}
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			this._DSPQQueryMassaged = true;
		}

		// Token: 0x0601C72B RID: 116523 RVA: 0x009B5630 File Offset: 0x009B3830
		private void AddNewDspqFilterClause(string fieldName, string fieldValue)
		{
			XmlDocument dataQueryXml = this.DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
			XmlElement documentElement = dataQueryXml.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("soap:Body/dsp:queryRequest/dsp:dsQuery/dsp:Query", dataQueryNSMgr);
			if (xmlNode != null && fieldName != null && fieldName.Length > 0)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:Where", dataQueryNSMgr);
				if (xmlNode2 == null)
				{
					xmlNode2 = dataQueryXml.CreateElement("dsp:Where", "http://schemas.microsoft.com/sharepoint/dsp");
					xmlNode.AppendChild(xmlNode2);
				}
				string text = ((fieldValue == null || fieldValue.Length == 0) ? "IsNull" : "Eq");
				XmlElement xmlElement = dataQueryXml.CreateElement("dsp:And", "http://schemas.microsoft.com/sharepoint/dsp");
				XmlElement xmlElement2 = dataQueryXml.CreateElement("dsp:" + text, "http://schemas.microsoft.com/sharepoint/dsp");
				XmlElement xmlElement3 = dataQueryXml.CreateElement("dsp:FieldRef", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement3.SetAttribute("Name", "", fieldName);
				xmlElement2.AppendChild(xmlElement3);
				if (fieldValue != null && text != "IsNull")
				{
					XmlElement xmlElement4 = dataQueryXml.CreateElement("dsp:Value", "http://schemas.microsoft.com/sharepoint/dsp");
					xmlElement4.SetAttribute("type", "", "xsd:string");
					xmlElement4.InnerText = fieldValue;
					xmlElement2.AppendChild(xmlElement4);
				}
				XmlNode firstChild = xmlNode2.FirstChild;
				if (firstChild != null)
				{
					xmlElement.AppendChild(xmlElement2);
					xmlElement.AppendChild(firstChild);
					xmlNode2.AppendChild(xmlElement);
				}
				else
				{
					xmlNode2.AppendChild(xmlElement2);
				}
				this.CacheKey.AddNameValueNoOverwrite("dspqFilterField" + fieldName, fieldValue);
			}
		}

		// Token: 0x0601C72C RID: 116524 RVA: 0x009B57B1 File Offset: 0x009B39B1
		private void PreGetData()
		{
			this.ResolveParameterValuesToQueryCPBs();
			this.MassageDspqQuery();
		}

		// Token: 0x0601C72D RID: 116525 RVA: 0x009B57C0 File Offset: 0x009B39C0
		private string DoGetData()
		{
			XPathNavigator xpathNavigator = null;
			if (this.ResolveDataCacheStorage() != Storage.None)
			{
				xpathNavigator = (XPathNavigator)base.PartCacheRead(this.ResolveDataCacheStorage(), this.CacheKey.GetCacheKey());
			}
			string text;
			if (xpathNavigator == null)
			{
				if (!this.FastQuery(out text))
				{
					text = DataViewWebPart.InnerDSPGetData(this.DataQueryXml, this.DataQueryNSMgr, base.Web, this);
				}
			}
			else
			{
				text = "<XML/>";
			}
			return text;
		}

		// Token: 0x0601C72E RID: 116526 RVA: 0x009B5824 File Offset: 0x009B3A24
		private static void ProcessQueryCPBs(XmlNode domQuery, XmlNode domCPBs, SPWeb web)
		{
			XmlNodeList xmlNodeList = domQuery.SelectNodes(".//*[local-name() = 'If']");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNamedNodeMap attributes = xmlNode.Attributes;
				if (xmlNode != null)
				{
					XmlNode namedItem = attributes.GetNamedItem("ClientParameter");
					if (namedItem != null)
					{
						string value = namedItem.Value;
						string text = string.Format(CultureInfo.InvariantCulture, ".//*[local-name() = 'ClientParameterBinding'][@Name = '{0}']", new object[] { value });
						XmlNode xmlNode2 = domCPBs.SelectSingleNode(text);
						bool flag;
						if (xmlNode2 == null)
						{
							flag = false;
						}
						else
						{
							XmlNode xmlNode3 = ((xmlNode2.Attributes != null) ? xmlNode2.Attributes.GetNamedItem("DefaultValue") : null);
							flag = xmlNode3 != null && xmlNode3.Value != null;
						}
						if (flag)
						{
							XmlNode xmlNode4;
							while ((xmlNode4 = xmlNode.FirstChild) != null)
							{
								xmlNode4 = xmlNode.RemoveChild(xmlNode4);
								xmlNode.ParentNode.InsertBefore(xmlNode4, xmlNode);
							}
							xmlNode.ParentNode.RemoveChild(xmlNode);
						}
						else
						{
							xmlNode.ParentNode.RemoveChild(xmlNode);
						}
					}
				}
			}
			XmlNodeList xmlNodeList2 = domQuery.SelectNodes(".//*[local-name() = 'ClientParameterValue']");
			foreach (object obj2 in xmlNodeList2)
			{
				XmlNode xmlNode5 = (XmlNode)obj2;
				XmlNamedNodeMap attributes2 = xmlNode5.Attributes;
				if (attributes2 != null)
				{
					XmlNode namedItem2 = attributes2.GetNamedItem("Name");
					if (namedItem2 != null)
					{
						string value2 = namedItem2.Value;
						string text2 = string.Format(CultureInfo.InvariantCulture, ".//*[local-name() = 'ClientParameterBinding'][@Name = '{0}']", new object[] { value2 });
						XmlNode xmlNode6 = domCPBs.SelectSingleNode(text2);
						if (xmlNode6 != null && xmlNode6.Attributes != null && xmlNode6.Attributes.GetNamedItem("DefaultValue") != null)
						{
							string text3 = xmlNode6.Attributes.GetNamedItem("DefaultValue").Value;
							if ((text3 == "http://localhost" || text3 == "http://localhost/") && value2 == "path")
							{
								text3 = "http://" + Environment.MachineName + "/";
							}
							if (value2 == "UserID" && text3 == "CurrentUserName" && SPUtilityInternal.IsUserAuthenticated && web != null && web.CurrentUser != null)
							{
								text3 = web.CurrentUser.Name;
							}
							else if (value2 == "Today" && text3 == "CurrentDate")
							{
								text3 = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
							}
							xmlNode5.ParentNode.ReplaceChild(domQuery.OwnerDocument.CreateTextNode(text3), xmlNode5);
						}
					}
				}
			}
			XmlNodeList xmlNodeList3 = domQuery.SelectNodes(".//*[local-name() = 'Attribute']");
			foreach (object obj3 in xmlNodeList3)
			{
				XmlNode xmlNode7 = (XmlNode)obj3;
				if (xmlNode7.Attributes != null)
				{
					XmlNode namedItem3 = xmlNode7.Attributes.GetNamedItem("Name");
					if (namedItem3 != null)
					{
						string value3 = namedItem3.Value;
						string innerText = xmlNode7.InnerText;
						XmlAttribute xmlAttribute = domQuery.OwnerDocument.CreateAttribute(value3);
						xmlAttribute.Value = innerText;
						xmlNode7.ParentNode.Attributes.SetNamedItem(xmlAttribute);
						xmlNode7.ParentNode.RemoveChild(xmlNode7);
					}
				}
			}
		}

		// Token: 0x0601C72F RID: 116527 RVA: 0x009B5C08 File Offset: 0x009B3E08
		internal static bool ProcessAuthenticationCPBs(string basicAuthUidType, string basicAuthUidResource, string basicAuthPassType, string basicAuthPassResource, ref string basicAuthUserName, ref string basicAuthPassword)
		{
			basicAuthUserName = string.Empty;
			basicAuthPassword = string.Empty;
			if (string.Compare(basicAuthUidResource, 0, "sso:", 0, 4, false, CultureInfo.InvariantCulture) != 0 || string.Compare(basicAuthUidResource, basicAuthPassResource, false, CultureInfo.InvariantCulture) != 0)
			{
				return false;
			}
			string text = basicAuthUidResource.Substring(4, basicAuthUidResource.Length - 4);
			SsoHelper ssoHelper = new SsoHelper();
			return ssoHelper.GetSsoCredentials(text, out basicAuthUserName, out basicAuthPassword);
		}

		// Token: 0x0601C730 RID: 116528 RVA: 0x009B5C70 File Offset: 0x009B3E70
		internal static string DSPGetData(string dataQueryGoop, SPWeb web, DataViewWebPart wp)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(dataQueryGoop)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("dsp", "http://schemas.microsoft.com/sharepoint/dsp");
			xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/data/udc");
			xmlNamespaceManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
			xmlNamespaceManager.AddNamespace("dataurl", "http://schemas.microsoft.com/sharepoint/dsp/xmlurl");
			return DataViewWebPart.InnerDSPGetData(xmlDocument, xmlNamespaceManager, web, wp);
		}

		// Token: 0x0601C731 RID: 116529 RVA: 0x009B5D10 File Offset: 0x009B3F10
		private static string InnerDSPGetData(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, DataViewWebPart wp)
		{
			QueryRequest queryRequest = null;
			string empty = string.Empty;
			IDspAdapter dspAdapter = null;
			string text = null;
			bool flag = false;
			try
			{
				string text2;
				string text3;
				string text4;
				if (!DataViewWebPart.DspGatherDSPandQuery(dataQueryXml, nsmgr, web, false, out dspAdapter, out queryRequest, out empty, out text2, out text3, out text4, out flag))
				{
					DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
				}
				if (flag)
				{
					WindowsImpersonationContext windowsImpersonationContext = null;
					IntPtr zero = IntPtr.Zero;
					try
					{
						if (!SingleDataSource.LogonUser(text3, text2, text4, 8, 0, ref zero))
						{
							Marshal.GetLastWin32Error();
							DataViewWebPart.ThrowDataViewError(null);
						}
						WindowsIdentity windowsIdentity = new WindowsIdentity(zero);
						windowsImpersonationContext = windowsIdentity.Impersonate();
						text = DataViewWebPart.GetDSPData(dspAdapter, queryRequest);
						goto IL_00B6;
					}
					finally
					{
						if (windowsImpersonationContext != null)
						{
							windowsImpersonationContext.Undo();
						}
						if (zero != IntPtr.Zero)
						{
							SingleDataSource.CloseHandle(zero);
						}
					}
				}
				text = DataViewWebPart.GetDSPData(dspAdapter, queryRequest);
				IL_00B6:;
			}
			catch (Exception ex)
			{
				if (wp != null)
				{
					wp.DataRetrievalError = true;
					text = "";
				}
				else
				{
					DataViewWebPart.ThrowDataViewError(ex);
				}
			}
			return text;
		}

		// Token: 0x0601C732 RID: 116530 RVA: 0x009B5E10 File Offset: 0x009B4010
		private static string GetDSPData(IDspAdapter dsp, QueryRequest QueryRequest)
		{
			if (dsp == null || QueryRequest == null)
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			QueryResponse queryResponse = dsp.Query(QueryRequest);
			if (queryResponse != null)
			{
				if (queryResponse.DSResponse != null)
				{
					return queryResponse.DSResponse.DataXml;
				}
				if (queryResponse.PTResponse != null)
				{
					return queryResponse.PTResponse.DataXml;
				}
			}
			DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
			return null;
		}

		// Token: 0x0601C733 RID: 116531 RVA: 0x009B5E78 File Offset: 0x009B4078
		public static bool DspGatherDSPandQuery(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, bool justProcessQuery, out IDspAdapter dsp, out QueryRequest QueryRequest, out string assemblyName)
		{
			string text;
			string text2;
			string text3;
			bool flag;
			return DataViewWebPart.DspGatherDSPandQuery(dataQueryXml, nsmgr, web, justProcessQuery, out dsp, out QueryRequest, out assemblyName, out text, out text2, out text3, out flag);
		}

		// Token: 0x0601C734 RID: 116532 RVA: 0x009B5E9C File Offset: 0x009B409C
		private static bool DspGatherDSPandQuery(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, bool justProcessQuery, out IDspAdapter dsp, out QueryRequest QueryRequest, out string assemblyName, out string domainName, out string userName, out string password, out bool isWindowsAuth)
		{
			dsp = null;
			QueryRequest = null;
			assemblyName = null;
			string text;
			password = (text = string.Empty);
			userName = (text = text);
			domainName = text;
			isWindowsAuth = false;
			string text2 = string.Empty;
			string empty = string.Empty;
			string[] array = new string[1];
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			XmlNode xmlNode = null;
			XmlNode xmlNode2 = null;
			bool flag = false;
			bool flag2 = false;
			string text6 = null;
			string text7 = null;
			string text8 = null;
			string text9 = null;
			string text10 = null;
			string text11 = null;
			QueryRequest = new QueryRequest();
			Microsoft.SharePoint.Dsp.Connection connection = new Microsoft.SharePoint.Dsp.Connection();
			try
			{
				XmlElement xmlElement = null;
				if (dataQueryXml != null)
				{
					xmlElement = dataQueryXml.SelectSingleNode("//udc:ConnectionInfo", nsmgr) as XmlElement;
				}
				if (xmlElement == null)
				{
					throw new ArgumentNullException("udc:ConnectionInfo");
				}
				if (xmlElement.Attributes != null)
				{
					XmlNode xmlNode3 = xmlElement.Attributes.GetNamedItem("UDCVersion");
					if (xmlNode3 != null)
					{
						string text12 = xmlNode3.Value;
						string[] array2 = text12.Split(new char[] { '.' });
						if (array2 != null && array2.Length == 2)
						{
							int num = int.Parse(array2[0], CultureInfo.InvariantCulture);
							if (num > 1)
							{
								throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
							}
						}
					}
					xmlNode3 = xmlElement.Attributes.GetNamedItem("SOAPVersion");
					if (xmlNode3 != null)
					{
						string text12 = xmlNode3.Value;
						string[] array2 = text12.Split(new char[] { '.' });
						if (array2 != null && array2.Length == 2)
						{
							int num2 = int.Parse(array2[0], CultureInfo.InvariantCulture);
							if (num2 > 1)
							{
								throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
							}
						}
					}
				}
				XmlElement xmlElement2 = xmlElement["Location", "http://schemas.microsoft.com/data/udc/soap"];
				xmlElement2.GetAttribute("href");
				text2 = xmlElement2.InnerText;
				XmlElement xmlElement3 = xmlElement["Body", "http://schemas.xmlsoap.org/soap/envelope/"];
				xmlNode = xmlElement3["queryRequest", "http://schemas.microsoft.com/sharepoint/dsp"];
				XmlElement xmlElement4 = xmlElement["Header", "http://schemas.xmlsoap.org/soap/envelope/"];
				XmlElement xmlElement5 = xmlElement4["versions", "http://schemas.microsoft.com/sharepoint/dsp"];
				foreach (object obj in xmlElement5.ChildNodes)
				{
					XmlNode xmlNode4 = (XmlNode)obj;
					if (xmlNode4.LocalName == "version" && xmlNode4.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp")
					{
						array[0] = xmlNode4.InnerText;
					}
				}
				if (array[0] != null)
				{
					string text13 = array[0];
					string[] array3 = text13.Split(new char[] { '.' });
					if (array3 != null && array3.Length == 2)
					{
						int num3 = int.Parse(array3[0], CultureInfo.InvariantCulture);
						if (num3 > 1)
						{
							throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
						}
					}
				}
				XmlElement xmlElement6 = xmlElement4["connection", "http://schemas.microsoft.com/sharepoint/dsp"];
				if (xmlElement6 != null)
				{
					XmlElement xmlElement7 = xmlElement6["connectionString", "http://schemas.microsoft.com/sharepoint/dsp"];
					if (xmlElement7 != null)
					{
						XmlElement xmlElement8 = null;
						XmlElement xmlElement9 = null;
						XmlNodeList xmlNodeList = xmlElement7.SelectNodes("udc:CredentialValue", nsmgr);
						foreach (object obj2 in xmlNodeList)
						{
							XmlNode xmlNode5 = (XmlNode)obj2;
							XmlElement xmlElement10 = (XmlElement)xmlNode5;
							if (xmlElement10 != null)
							{
								string attribute = xmlElement10.GetAttribute("Class");
								if (attribute == "User ID")
								{
									xmlElement8 = xmlElement10;
									text7 = xmlElement8.GetAttribute("Resource");
									text6 = xmlElement8.GetAttribute("Type");
									if (string.IsNullOrEmpty(xmlElement8.InnerText))
									{
										text10 = xmlElement8.InnerText;
									}
								}
								else if (attribute == "Password")
								{
									xmlElement9 = xmlElement10;
									text9 = xmlElement9.GetAttribute("Resource");
									text8 = xmlElement9.GetAttribute("Type");
									if (string.IsNullOrEmpty(xmlElement9.InnerText))
									{
										text11 = xmlElement9.InnerText;
									}
								}
							}
						}
						if (xmlElement8 != null && xmlElement9 != null)
						{
							try
							{
								isWindowsAuth = DataViewWebPart.ProcessAuthenticationCPBs(text6, text7, text8, text9, ref text10, ref text11);
							}
							catch (Exception ex)
							{
								DataViewWebPart.ThrowDataViewError(ex);
							}
							if (dataQueryXml != null)
							{
								if (isWindowsAuth)
								{
									string[] array4 = text10.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
									if (array4.Length != 2)
									{
										return false;
									}
									domainName = array4[0];
									userName = array4[1];
									password = text11;
									xmlElement7.InsertBefore(dataQueryXml.CreateTextNode("Integrated Security=SSPI;"), xmlElement7.FirstChild);
								}
								else
								{
									xmlElement7.ReplaceChild(dataQueryXml.CreateTextNode(text10), xmlElement8);
									xmlElement7.ReplaceChild(dataQueryXml.CreateTextNode(text11), xmlElement9);
								}
							}
						}
						connection.ConnectionString = xmlElement7.InnerText;
						if (web != null && web.Site != null && web.Site.Protocol == "https:")
						{
							Microsoft.SharePoint.Dsp.Connection connection2 = connection;
							connection2.ConnectionString += " Encrypt=\"yes\";";
						}
					}
				}
				else
				{
					XmlElement xmlElement11 = xmlElement4["dataRoot", "http://schemas.microsoft.com/sharepoint/dsp"];
					if (xmlElement11 != null)
					{
						XmlElement xmlElement12 = xmlElement11["root", "http://schemas.microsoft.com/sharepoint/dsp"];
						text3 = xmlElement12.InnerText;
						text3 = HttpContext.Current.Server.UrlDecode(text3);
					}
					XmlElement xmlElement13 = xmlElement4["authentication", "http://schemas.microsoft.com/sharepoint/dsp"];
					if (xmlElement13 != null)
					{
						XmlElement xmlElement14 = xmlElement13["windows", "http://schemas.microsoft.com/sharepoint/dsp"];
						if (xmlElement14 != null)
						{
							flag = true;
						}
						XmlElement xmlElement15 = xmlElement13["basic", "http://schemas.microsoft.com/sharepoint/dsp"];
						if (xmlElement15 != null)
						{
							XmlElement xmlElement16 = xmlElement15["useExplicit", "http://schemas.microsoft.com/sharepoint/dsp"];
							if (xmlElement16 != null)
							{
								flag2 = true;
								XmlElement xmlElement17 = xmlElement16["userId", "http://schemas.microsoft.com/sharepoint/dsp"];
								if (xmlElement17 != null)
								{
									XmlElement xmlElement18 = xmlElement17["CredentialValue", "http://schemas.microsoft.com/data/udc"];
									if (xmlElement18 != null)
									{
										text7 = xmlElement18.GetAttribute("Resource");
										text6 = xmlElement18.GetAttribute("Type");
									}
									if (string.IsNullOrEmpty(xmlElement17.InnerText))
									{
										text10 = xmlElement17.InnerText;
									}
								}
								XmlElement xmlElement19 = xmlElement16["password", "http://schemas.microsoft.com/sharepoint/dsp"];
								if (xmlElement19 != null)
								{
									XmlElement xmlElement20 = xmlElement19["CredentialValue", "http://schemas.microsoft.com/data/udc"];
									if (xmlElement20 != null)
									{
										text9 = xmlElement20.GetAttribute("Resource");
										text8 = xmlElement20.GetAttribute("Type");
									}
									if (string.IsNullOrEmpty(xmlElement19.InnerText))
									{
										text11 = xmlElement19.InnerText;
									}
								}
							}
						}
					}
				}
				XmlElement xmlElement21 = xmlElement4["request", "http://schemas.microsoft.com/sharepoint/dsp"];
				if (xmlElement21 != null)
				{
					text4 = xmlElement21.GetAttribute("document");
					text5 = xmlElement21.GetAttribute("method");
				}
				XmlElement xmlElement22 = xmlElement4["ClientParameterBindings", "http://schemas.microsoft.com/sharepoint/dsp"];
				xmlNode2 = xmlElement["ClientParameterBindings", "http://schemas.microsoft.com/data/udc"];
			}
			catch (Exception)
			{
				throw;
			}
			if (xmlNode != null && xmlNode2 != null)
			{
				DataViewWebPart.ProcessQueryCPBs(xmlNode, xmlNode2, web);
			}
			if (justProcessQuery)
			{
				return true;
			}
			assemblyName = string.Empty;
			string empty2 = string.Empty;
			if (!DataViewWebPart.GetAssemblyInfoForAdapter(text2, out assemblyName, out empty2))
			{
				DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(string.Format(CultureInfo.InvariantCulture, WebPartPageResource.GetString("DataViewCannotInstantiateAdapter"), new object[] { empty2 }), Dvwp.ErrorCodeCouldNotInstantiateAdapter));
			}
			dsp = (IDspAdapter)Activator.CreateInstance(assemblyName, empty2, false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, CultureInfo.InvariantCulture, null, null).Unwrap();
			if (dsp == null)
			{
				DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(string.Format(CultureInfo.InvariantCulture, WebPartPageResource.GetString("DataViewCannotInstantiateAdapter"), new object[] { empty2 }), Dvwp.ErrorCodeCouldNotInstantiateAdapter));
			}
			dsp.Connection = connection;
			DataViewWebPart.ParseQuery(xmlNode, nsmgr, QueryRequest);
			Authentication authentication = null;
			if (flag || flag2)
			{
				authentication = new Authentication();
				int num4 = 0;
				if (flag)
				{
					num4++;
				}
				if (flag2)
				{
					num4++;
				}
				if (num4 > 0)
				{
					authentication.Authentications = new XmlElement[num4];
				}
				int num5 = 0;
				XmlDocument xmlDocument = new XmlDocument();
				if (flag)
				{
					authentication.Authentications[num5++] = xmlDocument.CreateElement(null, "windows", "http://schemas.microsoft.com/sharepoint/dsp");
				}
				if (flag2)
				{
					if (text6 != null)
					{
						try
						{
							DataViewWebPart.ProcessAuthenticationCPBs(text6, text7, text8, text9, ref text10, ref text11);
						}
						catch (Exception ex2)
						{
							DataViewWebPart.ThrowDataViewError(ex2);
						}
					}
					XmlElement xmlElement23 = xmlDocument.CreateElement(null, "basic", "http://schemas.microsoft.com/sharepoint/dsp");
					XmlElement xmlElement24 = xmlDocument.CreateElement(null, "useExplicit", "http://schemas.microsoft.com/sharepoint/dsp");
					xmlElement23.AppendChild(xmlElement24);
					XmlElement xmlElement25 = xmlDocument.CreateElement(null, "userId", "http://schemas.microsoft.com/sharepoint/dsp");
					xmlElement25.InnerText = text10;
					XmlElement xmlElement26 = xmlDocument.CreateElement(null, "password", "http://schemas.microsoft.com/sharepoint/dsp");
					xmlElement26.InnerText = text11;
					xmlElement24.AppendChild(xmlElement25);
					xmlElement24.AppendChild(xmlElement26);
					authentication.Authentications[num5++] = xmlElement23;
				}
			}
			Versions versions = new Versions(array);
			DataRoot dataRoot = new DataRoot(text3);
			if (string.Compare(text5, "query", false, CultureInfo.InvariantCulture) != 0)
			{
				DataViewWebPart.ThrowDataViewError(new Exception(WebPartPageResource.GetString("MethodMustHaveValueQueryError")));
			}
			RequestHeader requestHeader = new RequestHeader((text4 == "system") ? DocumentType.System : DocumentType.Content, MethodType.Query);
			dsp.Authentication = authentication;
			dsp.Versions = versions;
			dsp.DataRoot = dataRoot;
			dsp.Request = requestHeader;
			dsp.LocalClient = true;
			return true;
		}

		// Token: 0x0601C735 RID: 116533 RVA: 0x009B68B0 File Offset: 0x009B4AB0
		private bool FastQuery(out string result)
		{
			result = null;
			QueryRequest queryRequest = null;
			string empty = string.Empty;
			IDspAdapter dspAdapter = null;
			try
			{
				XmlNode xmlNode = this.DataQueryXml.SelectSingleNode("//udc:ConnectionInfo/udcs:Location", this.DataQueryNSMgr);
				string innerText = xmlNode.InnerText;
				string text;
				DataViewWebPart.GetAssemblyInfoForAdapter(innerText, out empty, out text);
				if (string.Compare(empty, "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", false, CultureInfo.InvariantCulture) != 0)
				{
					return false;
				}
				if (!DataViewWebPart.DspGatherDSPandQuery(this.DataQueryXml, this.DataQueryNSMgr, base.Web, false, out dspAdapter, out queryRequest, out empty))
				{
					DataViewWebPart.ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
				}
				if (queryRequest.DSQuery.ResultRoot == null || queryRequest.DSQuery.ResultRoot.Length == 0 || queryRequest.DSQuery.ResultRow == null || queryRequest.DSQuery.ResultRow.Length == 0)
				{
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
			if (queryRequest == null)
			{
				DataViewWebPart.ThrowDataViewError(new Exception(WebPartPageResource.GetString("RequestIsEmptyError")));
			}
			if (dspAdapter.DataRoot != null && dspAdapter.DataRoot.Root != null)
			{
				string text2 = dspAdapter.DataRoot.Root;
				if (text2 == null || text2.Trim().Length == 0)
				{
					if (base.Web != null)
					{
						text2 = base.Web.Url;
					}
					else
					{
						DataViewWebPart.ThrowDataViewError(new Exception(WebPartPageResource.GetString("NoRootError")));
					}
				}
				else if (text2.StartsWith("/"))
				{
					if (base.Web != null)
					{
						Uri contextUri = SPAlternateUrl.ContextUri;
						string absoluteUri = contextUri.AbsoluteUri;
						string pathAndQuery = contextUri.PathAndQuery;
						int length = pathAndQuery.Length;
						if (text2 == "/")
						{
							text2 = text2.Remove(0, 1);
						}
						text2 = absoluteUri.Remove(absoluteUri.Length - length, length) + text2;
					}
					else
					{
						DataViewWebPart.ThrowDataViewError(null);
					}
				}
				if (queryRequest.DSQuery != null)
				{
					string empty2 = string.Empty;
					string empty3 = string.Empty;
					string empty4 = string.Empty;
					this.ProcessQuerySelect(queryRequest.DSQuery.Select, ref empty2, ref empty3, ref empty4);
					text2 = text2.Trim(new char[] { '\n' });
					string text3 = HttpUtility.UrlDecode(text2 + empty3, new UTF8Encoding());
					SPSite spsite = null;
					try
					{
						SPWeb spweb;
						if (base.Web != null)
						{
							if (!(base.Web.Url != text3))
							{
								spweb = base.Web;
								goto IL_02AB;
							}
						}
						try
						{
							spsite = new SPSite(text3);
						}
						catch
						{
							DataViewWebPart.ThrowDataViewError(null);
						}
						if (spsite == null || spsite.ID != SPContext.GetContext(HttpContext.Current).Site.ID)
						{
							DataViewWebPart.ThrowDataViewError(null);
						}
						spweb = spsite.OpenWeb();
						IL_02AB:
						DspQuery dspQuery = queryRequest.DSQuery.DspQuery;
						if (this._stsAdapterData == null)
						{
							this._stsAdapterData = new STSAdapterData();
						}
						this._stsAdapterData.resultRoot = queryRequest.DSQuery.ResultRoot;
						this._stsAdapterData.resultRow = queryRequest.DSQuery.ResultRow;
						uint num;
						string text4 = this.BuildQueryAndRun(spweb, dspQuery, empty4, out this._stsAdapterData.listItems, out num, out this._stsAdapterData.rowCount);
						XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text4));
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						this._stsAdapterData.schemaCollection = this.GatherFieldNames(xmlTextReader, dspQuery, num, this._stsAdapterData.rowCount, ref this._stsAdapterData.listItems, out this._stsAdapterData.isLookupArray, out this._stsAdapterData.indexArray);
						goto IL_038E;
					}
					finally
					{
						if (spsite != null)
						{
							spsite.Close();
						}
					}
				}
				DataViewWebPart.ThrowDataViewError(null);
				IL_038E:
				result = "<xml/>";
				return true;
			}
			return false;
		}

		// Token: 0x0601C736 RID: 116534 RVA: 0x009B6CA4 File Offset: 0x009B4EA4
		private string[] GatherFieldNames(XmlTextReader xtr, DspQuery dspq, uint idwColCount, uint idwRowCount, ref object[,] listItems, out bool[] isLookupArray, out NameValueCollection indexArray)
		{
			string[] array = new string[idwColCount];
			isLookupArray = new bool[idwColCount];
			indexArray = new NameValueCollection();
			int num = 0;
			xtr.WhitespaceHandling = WhitespaceHandling.None;
			xtr.MoveToContent();
			while (xtr.Read())
			{
				if (xtr.LocalName == "Schema" && xtr.NodeType == XmlNodeType.Element)
				{
					xtr.Read();
					xtr.Read();
					while ((long)num < (long)((ulong)idwColCount))
					{
						array[num] = xtr.GetAttribute("name");
						if (array[num] != null)
						{
							int num2 = array[num].IndexOf("ows_");
							if (num2 != -1)
							{
								array[num] = array[num].Remove(num2, "ows_".Length);
							}
						}
						else
						{
							array[num] = string.Empty;
						}
						if (array[num] == "ID")
						{
							int num3 = 0;
							while ((long)num3 < (long)((ulong)idwRowCount))
							{
								indexArray[(string)listItems[num, num3]] = num3.ToString();
								num3++;
							}
						}
						xtr.Read();
						bool flag = false;
						if (dspq != null && dspq.Fields != null && dspq.Fields.FieldArray != null)
						{
							flag = true;
							foreach (Field field in dspq.Fields.FieldArray)
							{
								if (field.Name == array[num])
								{
									if (field.Alias != null && field.Alias.Length != 0)
									{
										string text = field.Alias;
										text = text.Replace(" ", "_x0020_");
										text = text.Replace("(", "_x0028_");
										text = text.Replace(")", "_x0029_");
										array[num] = text;
									}
									flag = false;
									break;
								}
							}
						}
						if (!flag)
						{
							string attribute = xtr.GetAttribute("dt:type");
							if (!(xtr.GetAttribute("dt:lookup") == "true"))
							{
								goto IL_0399;
							}
							isLookupArray[num] = true;
							if (this.SPList != null && this.SPList.BaseType == SPBaseType.DocumentLibrary && array[num] == "FileRef")
							{
								int num4 = 0;
								while ((long)num4 < (long)((ulong)idwRowCount))
								{
									string text2 = (string)listItems[num, num4];
									string stringBeforeSeparator = BaseDdwRuntime.GetStringBeforeSeparator(text2);
									text2 = ListItemNavigator.RemoveSeparator(text2);
									listItems[num, num4] = stringBeforeSeparator + ";#/" + text2;
									num4++;
								}
							}
							if (listItems[num, 0] != null && listItems[num, 0] != DBNull.Value)
							{
								SPFieldCollection fields = this.SPList.Fields;
								SPField spfield = fields[0];
								int num5 = 0;
								for (int j = 0; j < fields.Count; j++)
								{
									spfield = fields[j];
									if (spfield.Type != SPFieldType.Computed || spfield.FieldReferences != null)
									{
										if (num5 == num)
										{
											break;
										}
										num5++;
									}
								}
								if (spfield.Type == SPFieldType.Calculated && ((SPFieldCalculated)spfield).OutputType == SPFieldType.DateTime)
								{
									this.ConvertListItems(ref listItems, SPFieldType.DateTime, num, idwRowCount, isLookupArray[num]);
								}
								if (this.IsMondoCAMLWebPart() && spfield.Type == SPFieldType.Lookup)
								{
									try
									{
										SPFieldLookup spfieldLookup = (SPFieldLookup)spfield;
										string lookupList = spfieldLookup.LookupList;
										if (base.FormUrl[lookupList] == null && base.IsGuid(lookupList))
										{
											SPList splist = base.Web.Lists[new Guid(lookupList)];
											base.FormUrl[lookupList] = base.Web.Url + "/" + splist.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
										}
										goto IL_039F;
									}
									catch (Exception)
									{
										goto IL_039F;
									}
									goto IL_0399;
								}
							}
							IL_039F:
							if (attribute == "datetime")
							{
								this.ConvertListItems(ref listItems, SPFieldType.DateTime, num, idwRowCount, isLookupArray[num]);
								goto IL_040B;
							}
							if (attribute == "boolean")
							{
								this.ConvertListItems(ref listItems, SPFieldType.Boolean, num, idwRowCount, isLookupArray[num]);
								goto IL_040B;
							}
							if (attribute == "float")
							{
								this.ConvertListItems(ref listItems, SPFieldType.Number, num, idwRowCount, isLookupArray[num]);
								goto IL_040B;
							}
							goto IL_040B;
							IL_0399:
							isLookupArray[num] = false;
							goto IL_039F;
						}
						array[num] = string.Empty;
						IL_040B:
						num++;
						xtr.Read();
						xtr.Read();
					}
					break;
				}
			}
			return array;
		}

		// Token: 0x0601C737 RID: 116535 RVA: 0x009B70F8 File Offset: 0x009B52F8
		private void ConvertListItems(ref object[,] listItems, SPFieldType spft, int index, uint idwRowCount, bool isLookup)
		{
			int num = 0;
			while ((long)num < (long)((ulong)idwRowCount))
			{
				if (listItems[index, num] != null && listItems[index, num] != DBNull.Value)
				{
					string text = (string)listItems[index, num];
					string text2 = string.Empty;
					if (isLookup)
					{
						text2 = BaseDdwRuntime.GetStringBeforeSeparator(text);
						text = ListItemNavigator.RemoveSeparator(text);
					}
					this.ConvertStsValue(ref text, spft);
					listItems[index, num] = (isLookup ? (text2 + ";#" + text) : text);
				}
				num++;
			}
		}

		// Token: 0x0601C738 RID: 116536 RVA: 0x009B717C File Offset: 0x009B537C
		private void ConvertStsValue(ref string szVal, SPFieldType spft)
		{
			string text = szVal;
			try
			{
				if (spft == SPFieldType.DateTime)
				{
					if (szVal.IndexOf(' ') == 10)
					{
						szVal = szVal.Replace(' ', 'T');
					}
					else
					{
						szVal = DateTime.Parse(szVal).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
					}
				}
				else if (spft == SPFieldType.Boolean || spft == SPFieldType.Attachments)
				{
					if (szVal == "0")
					{
						szVal = "0";
					}
					else
					{
						szVal = "1";
					}
				}
				else if (spft == SPFieldType.Number)
				{
					szVal = Convert.ToString(Convert.ToDouble(szVal, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				}
			}
			catch (Exception)
			{
				szVal = text;
			}
		}

		// Token: 0x0601C739 RID: 116537 RVA: 0x009B7230 File Offset: 0x009B5430
		private bool ProcessQuerySelect(string szSelect, ref string szWeb, ref string szSubWeb, ref string szList)
		{
			int i = 0;
			if (szSelect == null)
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			int length = szSelect.Length;
			if (length == 0)
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			if (length > 1920)
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			if (length == 1)
			{
				if (szSelect != "/")
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				return true;
			}
			while (i < length)
			{
				if (szSelect[i++] != '/')
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				if (szSelect.Substring(i, 9) != "web[@id='")
				{
					break;
				}
				i += 9;
				int num = szSelect.IndexOf('\'', i + 1);
				if (num == -1)
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				szWeb = szWeb + "/" + szSelect.Substring(i, num - i);
				i = num + 1;
				if (i >= length || szSelect[i++] != ']')
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
			}
			szSubWeb = szWeb;
			if (i < length && szSelect.Substring(i, 10) == "list[@id='")
			{
				i += 10;
				int num = szSelect.IndexOf('\'', i + 1);
				if (num == -1)
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				szList = szSelect.Substring(i, num - i);
				i = num + 1;
				if (i >= length || szSelect[i++] != ']')
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
			}
			else if (szSelect == "/list[@name='Announcements']" && base.Web != null && base.Web.Site != null)
			{
				SPListCollection lists = base.Web.Site.RootWeb.Lists;
				lists.IncludeRootFolder = true;
				this.SPList = lists["Announcements"];
				szList = this.SPList.ID.ToString("B", NumberFormatInfo.InvariantInfo).ToUpper();
				return true;
			}
			return true;
		}

		// Token: 0x0601C73A RID: 116538 RVA: 0x009B73E8 File Offset: 0x009B55E8
		private string BuildQueryAndRun(SPWeb spweb, DspQuery dspq, string szListName, out object[,] listItems, out uint idwColCount, out uint idwRowCount)
		{
			if (spweb == null)
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			uint num = (uint)dspq.RowLimit;
			string text = null;
			if (dspq.OrderBy != null && dspq.OrderBy.Length != 0)
			{
				try
				{
					MemoryStream memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream);
					XmlTextWriter xmlTextWriter = new XmlTextWriter(streamWriter);
					xmlTextWriter.WriteStartElement("OrderBy");
					for (int i = 0; i < dspq.OrderBy.Length; i++)
					{
						xmlTextWriter.WriteStartElement("FieldRef");
						xmlTextWriter.WriteAttributeString(null, "Name", null, dspq.OrderBy[i].Name);
						if (dspq.OrderBy[i].Direction == OrderDirection.DESC)
						{
							xmlTextWriter.WriteAttributeString(null, "Ascending", null, "FALSE");
						}
						xmlTextWriter.WriteEndElement();
					}
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.Flush();
					memoryStream.Position = 0L;
					StreamReader streamReader = new StreamReader(memoryStream);
					text = streamReader.ReadToEnd();
					xmlTextWriter.Close();
				}
				catch (Exception ex)
				{
					DataViewWebPart.ThrowDataViewError(ex);
				}
			}
			string text2 = null;
			int num2 = 0;
			if (dspq.WhereCondition != null)
			{
				try
				{
					MemoryStream memoryStream2 = new MemoryStream();
					StreamWriter streamWriter2 = new StreamWriter(memoryStream2);
					XmlTextWriter xmlTextWriter2 = new XmlTextWriter(streamWriter2);
					xmlTextWriter2.WriteStartElement("Where");
					this.BuildWhereClause(xmlTextWriter2, dspq.WhereCondition, szListName, ref num2);
					xmlTextWriter2.WriteEndElement();
					xmlTextWriter2.Flush();
					memoryStream2.Position = 0L;
					StreamReader streamReader2 = new StreamReader(memoryStream2);
					text2 = streamReader2.ReadToEnd();
					Console.WriteLine(text2);
					xmlTextWriter2.Close();
				}
				catch (Exception ex2)
				{
					DataViewWebPart.ThrowDataViewError(ex2);
				}
			}
			string text3 = text2 + text;
			SPQuery spquery = new SPQuery();
			spquery.IncludeMandatoryColumns = true;
			spquery.Query = text3;
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			spquery.RowLimit = num;
			spquery.AutoHyperlink = true;
			if (this.SPList == null)
			{
				this.SPList = spweb.Lists.ItemByInternalName(szListName, false);
				if (this.SPList == null)
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
			}
			if (this.IsMondoCAMLWebPart())
			{
				base.FormUrl["newform"] = this.SPList.Forms[PAGETYPE.PAGE_NEWFORM].Url;
				base.FormUrl["editform"] = this.SPList.Forms[PAGETYPE.PAGE_EDITFORM].Url;
				base.FormUrl["displayform"] = this.SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
				base.InitializeUserTable();
				this._isPrivilegedUser = spweb.UserIsWebAdmin;
			}
			spweb.Request.ClearAllVars(spweb.Url);
			SPListItemCollection items = this.SPList.GetItems(spquery);
			listItems = items.ItemsData;
			idwColCount = (uint)items.NumberOfFields;
			idwRowCount = (uint)items.Count;
			return items.XmlDataSchema;
		}

		// Token: 0x0601C73B RID: 116539 RVA: 0x009B76C4 File Offset: 0x009B58C4
		private void BuildWhereClause(XmlTextWriter xtw, XmlNode xnRoot, string szListName, ref int iDepth)
		{
			if (xnRoot == null)
			{
				return;
			}
			if (xnRoot.LocalName == null)
			{
				return;
			}
			xtw.WriteStartElement(xnRoot.LocalName);
			if (xnRoot.LocalName != "And" && xnRoot.LocalName != "Or")
			{
				iDepth++;
				if (iDepth > 25)
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
			}
			if (xnRoot.HasChildNodes)
			{
				XmlNode xmlNode = this.GetNextNonWhitespaceNode(xnRoot.FirstChild);
				if (xmlNode.LocalName != "FieldRef" && xnRoot.LocalName != "And" && xnRoot.LocalName != "Or")
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				if (xmlNode.LocalName == "FieldRef")
				{
					XmlAttributeCollection attributes = xmlNode.Attributes;
					XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("Name");
					if (xmlAttribute == null)
					{
						DataViewWebPart.ThrowDataViewError(null);
					}
					xtw.WriteStartElement("FieldRef");
					xtw.WriteAttributeString(null, "Name", null, xmlAttribute.Value);
					xtw.WriteEndElement();
					xmlNode = this.GetNextNonWhitespaceNode(xmlNode.NextSibling);
					if (xmlNode != null && xmlNode.LocalName == "Value")
					{
						XmlAttributeCollection attributes2 = xmlNode.Attributes;
						XmlAttribute xmlAttribute2 = (XmlAttribute)attributes2.GetNamedItem("Type");
						if (xnRoot.LastChild.LocalName == "IsNull" || xnRoot.LastChild.LocalName == "IsNotNull")
						{
							DataViewWebPart.ThrowDataViewError(null);
						}
						xtw.WriteStartElement("Value");
						string text = null;
						if (xmlAttribute2 == null)
						{
							xtw.WriteAttributeString(null, "Type", null, "Text");
						}
						else
						{
							text = xmlAttribute2.Value;
							if (text != null)
							{
								int num = text.IndexOf(":");
								if (num >= 0)
								{
									text = text.Remove(0, num + 1);
								}
								xtw.WriteAttributeString(null, "Type", null, text);
							}
						}
						if (text != null && text.ToLower() == "boolean")
						{
							if (xmlNode.InnerText == "true" || xmlNode.InnerText == "1")
							{
								xtw.WriteString("1");
							}
							else
							{
								xtw.WriteString("0");
							}
						}
						else
						{
							xtw.WriteString(xmlNode.InnerText);
						}
						xtw.WriteEndElement();
					}
					else if (xmlNode != null && xnRoot.LastChild.LocalName != "IsNull" && xnRoot.LastChild.LocalName != "IsNotNull")
					{
					}
				}
				else
				{
					while (xmlNode != null)
					{
						this.BuildWhereClause(xtw, xmlNode, szListName, ref iDepth);
						xmlNode = this.GetNextNonWhitespaceNode(xmlNode.NextSibling);
					}
				}
			}
			else
			{
				DataViewWebPart.ThrowDataViewError(null);
			}
			xtw.WriteEndElement();
		}

		// Token: 0x0601C73C RID: 116540 RVA: 0x009B796D File Offset: 0x009B5B6D
		private XmlNode GetNextNonWhitespaceNode(XmlNode xn)
		{
			while (xn != null && xn.NodeType != XmlNodeType.Element)
			{
				if (xn.LocalName != "#whitespace")
				{
					DataViewWebPart.ThrowDataViewError(null);
				}
				xn = xn.NextSibling;
			}
			return xn;
		}

		// Token: 0x0601C73D RID: 116541 RVA: 0x009B79A0 File Offset: 0x009B5BA0
		private static bool ParseQuery(XmlNode in_XmlQuery, XmlNamespaceManager in_nsmanager, QueryRequest out_query)
		{
			if (in_XmlQuery == null || out_query == null)
			{
				return false;
			}
			XmlElement xmlElement = in_XmlQuery as XmlElement;
			if (xmlElement == null)
			{
				return false;
			}
			XmlElement xmlElement2;
			if ((xmlElement2 = xmlElement["dsQuery", "http://schemas.microsoft.com/sharepoint/dsp"]) != null)
			{
				out_query.DSQuery = new DSQuery();
				out_query.DSQuery.DspQuery = new DspQuery();
				out_query.DSQuery.Select = ((xmlElement2.Attributes["select"] != null) ? xmlElement2.Attributes["select"].Value : "");
				out_query.DSQuery.StartPosition = ((xmlElement2.Attributes["startPosition"] != null) ? xmlElement2.Attributes["startPosition"].Value : null);
				out_query.DSQuery.ResultRoot = ((xmlElement2.Attributes["resultRoot"] != null) ? xmlElement2.Attributes["resultRoot"].Value : null);
				out_query.DSQuery.ResultRow = ((xmlElement2.Attributes["resultRow"] != null) ? xmlElement2.Attributes["resultRow"].Value : null);
				string text = ((xmlElement2.Attributes["resultContent"] != null) ? xmlElement2.Attributes["resultContent"].Value : "");
				if (text == "schemaOnly")
				{
					out_query.DSQuery.ResultContent = ResultContentType.SchemaOnly;
				}
				else if (text == "dataOnly")
				{
					out_query.DSQuery.ResultContent = ResultContentType.DataOnly;
				}
				else
				{
					out_query.DSQuery.ResultContent = ResultContentType.Both;
				}
				string text2 = ((xmlElement2.Attributes["columnMapping"] != null) ? xmlElement2.Attributes["columnMapping"].Value : "");
				out_query.DSQuery.ColumnMapping = ((text2 == "element") ? ColumnMappingType.Element : ColumnMappingType.Attribute);
				string text3 = ((xmlElement2.Attributes["resultRoot"] != null) ? xmlElement2.Attributes["resultRoot"].Value : "");
				string text4 = ((xmlElement2.Attributes["resultRow"] != null) ? xmlElement2.Attributes["resultRow"].Value : "");
				if (text3.Length > 0)
				{
					out_query.DSQuery.ResultRoot = text3;
				}
				if (text4.Length > 0)
				{
					out_query.DSQuery.ResultRow = text4;
				}
				XmlNode xmlNode = xmlElement2.SelectSingleNode("dsp:Query", in_nsmanager);
				if (xmlNode == null)
				{
					throw new Exception(WebPartPageResource.GetString("NoQueryTagFoundBelowDSQueryTagError"));
				}
				string text5 = ((xmlNode.Attributes["RowLimit"] != null) ? xmlNode.Attributes["RowLimit"].Value : "");
				try
				{
					if (text5.Length > 0)
					{
						out_query.DSQuery.DspQuery.RowLimit = (long)((ulong)uint.Parse(text5, CultureInfo.InvariantCulture));
					}
					else
					{
						out_query.DSQuery.DspQuery.RowLimit = 30000L;
					}
				}
				catch (SystemException)
				{
				}
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:Fields/dsp:AllFields", in_nsmanager);
				if (xmlNode2 != null)
				{
					AllFields allFields = new AllFields();
					string text6 = ((xmlNode2.Attributes["IncludeHiddenFields"] != null) ? xmlNode2.Attributes["IncludeHiddenFields"].Value : "");
					if (text6 == "true")
					{
						allFields.IncludeHiddenFields = true;
					}
					out_query.DSQuery.DspQuery.Fields = new Fields(allFields);
				}
				else
				{
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("dsp:Fields/dsp:Field", in_nsmanager);
					if (xmlNodeList == null)
					{
						DataViewWebPart.ThrowDataViewError(new Exception(WebPartPageResource.GetString("NoFieldNodesFoundInQueryError")));
					}
					int count = xmlNodeList.Count;
					Field[] array = new Field[count];
					out_query.DSQuery.DspQuery.Fields = new Fields(array);
					for (int i = 0; i < xmlNodeList.Count; i++)
					{
						string text7 = ((xmlNodeList[i].Attributes["Name"] != null) ? xmlNodeList[i].Attributes["Name"].Value : "");
						string text8 = ((xmlNodeList[i].Attributes["Alias"] != null) ? xmlNodeList[i].Attributes["Alias"].Value : "");
						if (text7.Length != 0)
						{
							out_query.DSQuery.DspQuery.Fields.FieldArray[i] = new Field();
							out_query.DSQuery.DspQuery.Fields.FieldArray[i].Name = text7;
							out_query.DSQuery.DspQuery.Fields.FieldArray[i].Alias = text8;
						}
					}
				}
				XmlNode xmlNode3 = xmlNode.SelectSingleNode("dsp:Where", in_nsmanager);
				if (xmlNode3 != null)
				{
					out_query.DSQuery.DspQuery.WhereCondition = xmlNode3.FirstChild;
				}
				XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("dsp:OrderBy/dsp:OrderField", in_nsmanager);
				if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
				{
					int count2 = xmlNodeList2.Count;
					out_query.DSQuery.DspQuery.OrderBy = new OrderField[count2];
					for (int j = 0; j < count2; j++)
					{
						string text9 = ((xmlNodeList2[j].Attributes["Name"] != null) ? xmlNodeList2[j].Attributes["Name"].Value : "");
						string text10 = ((xmlNodeList2[j].Attributes["Direction"] != null) ? xmlNodeList2[j].Attributes["Direction"].Value : "");
						if (text9.Length == 0)
						{
							out_query.DSQuery.DspQuery.OrderBy[j] = null;
						}
						else
						{
							bool flag = false;
							for (int k = 0; k < j; k++)
							{
								if (out_query.DSQuery.DspQuery.OrderBy[k] != null && out_query.DSQuery.DspQuery.OrderBy[k].Name == text9)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								out_query.DSQuery.DspQuery.OrderBy[j] = new OrderField();
								out_query.DSQuery.DspQuery.OrderBy[j].Name = text9;
								out_query.DSQuery.DspQuery.OrderBy[j].Direction = ((text10.ToLower() == "DESC".ToLower()) ? OrderDirection.DESC : OrderDirection.ASC);
							}
						}
					}
					int num = 0;
					for (int l = 0; l < count2; l++)
					{
						if (out_query.DSQuery.DspQuery.OrderBy[l] == null)
						{
							num++;
						}
					}
					if (count2 == num)
					{
						out_query.DSQuery.DspQuery.OrderBy = null;
					}
					else if (num > 0)
					{
						OrderField[] array2 = new OrderField[count2 - num];
						int num2 = 0;
						for (int m = 0; m < count2; m++)
						{
							if (out_query.DSQuery.DspQuery.OrderBy[m] != null)
							{
								array2[num2] = out_query.DSQuery.DspQuery.OrderBy[m];
								num2++;
							}
						}
						out_query.DSQuery.DspQuery.OrderBy = array2;
					}
				}
				XmlNode xmlNode4 = xmlNode.SelectSingleNode("dsp:ServerParameterInfo", in_nsmanager);
				if (xmlNode4 != null)
				{
					out_query.DSQuery.DspQuery.Fields = null;
					out_query.DSQuery.DspQuery.ServerParameterInfo = new ServerParameterInfo();
				}
				XmlNodeList xmlNodeList3 = xmlNode.SelectNodes("dsp:ServerParameters/dsp:ServerParameter", in_nsmanager);
				if (xmlNodeList3 != null && xmlNodeList3.Count > 0)
				{
					int count3 = xmlNodeList3.Count;
					out_query.DSQuery.DspQuery.ServerParameters = new ServerParameter[count3];
					for (int n = 0; n < xmlNodeList3.Count; n++)
					{
						string text11 = ((xmlNodeList3[n].Attributes["Name"] != null) ? xmlNodeList3[n].Attributes["Name"].Value : "");
						string value = xmlNodeList3[n].Value;
						if (text11.Length != 0)
						{
							out_query.DSQuery.DspQuery.ServerParameters[n] = new ServerParameter();
							out_query.DSQuery.DspQuery.ServerParameters[n].Name = text11;
							out_query.DSQuery.DspQuery.ServerParameters[n].Value = ((value == null) ? "" : value);
						}
					}
				}
			}
			else
			{
				XmlElement xmlElement3;
				if ((xmlElement3 = xmlElement["ptQuery", "http://schemas.microsoft.com/sharepoint/dsp"]) == null)
				{
					throw new Exception(WebPartPageResource.GetString("NoPTQueryOrDSQueryTagFoundBelowQueryRequestTagError"));
				}
				out_query.PTQuery = new PTQuery();
				if (!xmlElement3.HasChildNodes)
				{
					throw new Exception(WebPartPageResource.GetString("PTQueryTagHasNoChildrenError"));
				}
				out_query.PTQuery = new PTQuery();
				out_query.PTQuery.Any = new XmlNode[xmlElement3.ChildNodes.Count];
				for (int num3 = 0; num3 < xmlElement3.ChildNodes.Count; num3++)
				{
					out_query.PTQuery.Any[num3] = xmlElement3.ChildNodes[num3];
				}
			}
			return true;
		}

		// Token: 0x0601C73E RID: 116542 RVA: 0x009B831C File Offset: 0x009B651C
		private static bool GetAssemblyInfoForAdapter(string in_adapter, out string out_assemblyName, out string out_className)
		{
			out_assemblyName = "";
			out_className = "";
			if (in_adapter != null)
			{
				if (in_adapter == "XMLURLDataAdapter" || in_adapter == "CGIXMLDataAdapter")
				{
					out_assemblyName = "Microsoft.SharePoint.Dsp.XmlUrl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
					out_className = "Microsoft.SharePoint.Dsp.XmlUrl.XMLUrlDataAdapter";
					return true;
				}
				if (in_adapter == "OLEDBDataAdapter")
				{
					out_assemblyName = "Microsoft.SharePoint.Dsp.OleDb, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
					out_className = "Microsoft.SharePoint.Dsp.OleDb.OleDbAdapter";
					return true;
				}
				if (in_adapter == "STSDataAdapter")
				{
					out_assemblyName = "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
					out_className = "Microsoft.SharePoint.Dsp.Sts.StsAdapter";
					return true;
				}
				if (in_adapter == "SoapDataAdapter")
				{
					out_assemblyName = "Microsoft.SharePoint.Dsp.SoapPT, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
					out_className = "Microsoft.SharePoint.Dsp.SoapPT.SoapPTAdapter";
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C73F RID: 116543 RVA: 0x009B83C4 File Offset: 0x009B65C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void EnsureInterfaces()
		{
			try
			{
				if (this._dataQueryString != null && this._dataQueryString != string.Empty && ((this._xsl != null && this._xsl != string.Empty) || (this._xslLink != null && this._xslLink != string.Empty)))
				{
					base.RegisterInterface("DVWPRowProviderInterface", "IRowProvider", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartRowDataProviderGroupLabel"), WebPartPageResource.GetString("DataViewWebPartRowDataProviderGroupDescription"), true);
					if (this.IsMyQueryTypeDspq() || this.CheckIfViewDVTBased())
					{
						base.RegisterInterface("DVWPFilterConsumerInterface", "IFilterConsumer", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartFilterConsumerGroupLabel"), WebPartPageResource.GetString("DataViewWebPartFilterConsumerGroupDescription"), true);
					}
					if (this.ParameterBindings != null && this.ParameterBindings != string.Empty)
					{
						base.RegisterInterface("DVWPParamsInConsumerInterface", "IParametersInConsumer", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartParamsInConsumerGroupLabel"), WebPartPageResource.GetString("DataViewWebPartParamsInConsumerGroupDescription"), true);
					}
				}
			}
			catch (SecurityException)
			{
				DataViewWebPart.ThrowDataViewError(new Exception(WebPartPageResource.GetString("DataViewWebPartConnectionsDeniedBecauseOfCAS")));
			}
		}

		// Token: 0x0601C740 RID: 116544 RVA: 0x009B8514 File Offset: 0x009B6714
		private bool CheckIfViewDVTBased()
		{
			bool flag;
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.XslText)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']/xsl:call-template", xmlNamespaceManager);
				if (xmlNode == null || xmlNode.Attributes["name"] == null)
				{
					flag = false;
				}
				else
				{
					string value = xmlNode.Attributes["name"].Value;
					if (value.Length == 0)
					{
						flag = false;
					}
					else
					{
						flag = value.StartsWith("dvt");
					}
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601C741 RID: 116545 RVA: 0x009B85FC File Offset: 0x009B67FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C742 RID: 116546 RVA: 0x009B85FF File Offset: 0x009B67FF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool GetRequiresData()
		{
			return (this._rowProviderConnectedCount > 0 && !this._viewClicked && this._partContent == null) || (this._filterConsumerConnectedCount > 0 && !this._receivedFilterValue) || (this._paramsInConsumerConnectedCount > 0 && !this._receivedParamsInValue);
		}

		// Token: 0x0601C743 RID: 116547 RVA: 0x009B863F File Offset: 0x009B683F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetData()
		{
			if ((this._filterConsumerConnectedCount > 0 && !this._receivedFilterValue) || (this._paramsInConsumerConnectedCount > 0 && !this._receivedParamsInValue))
			{
				return;
			}
			this.DoPreRender();
		}

		// Token: 0x0601C744 RID: 116548 RVA: 0x009B866C File Offset: 0x009B686C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			if (runAt != this.CanRunAt())
			{
				throw new Exception();
			}
			if (interfaceName != null)
			{
				if (!(interfaceName == "DVWPRowProviderInterface"))
				{
					if (!(interfaceName == "DVWPFilterConsumerInterface"))
					{
						if (!(interfaceName == "DVWPParamsInConsumerInterface"))
						{
							goto IL_0083;
						}
						this._paramsInConsumerConnectedCount++;
						this._receivedParamsInValue = false;
					}
					else
					{
						this._filterConsumerConnectedCount++;
						this._receivedFilterValue = false;
					}
				}
				else
				{
					this._rowProviderConnectedCount++;
					this._rowProviderRowReadySent = false;
				}
				if (this.FireInitialRow && connectedPart == null && interfaceName == "DVWPRowProviderInterface")
				{
					this.FireInitialRow = false;
				}
				return;
			}
			IL_0083:
			throw new Exception();
		}

		// Token: 0x0601C745 RID: 116549 RVA: 0x009B8724 File Offset: 0x009B6924
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationInit()
		{
			if (this._rowProviderConnectedCount > 0)
			{
				if (this.RowProviderInit == null)
				{
					throw new Exception();
				}
				if (this.GetFieldNamesAndXPathsFromDataFields())
				{
					string[] array = new string[this._fieldNameXPaths.Count];
					string[] array2 = new string[this._fieldNameXPaths.Count];
					int num = 0;
					IDictionaryEnumerator enumerator = this._fieldNameXPaths.GetEnumerator();
					while (enumerator.MoveNext())
					{
						array[num] = (string)enumerator.Value;
						array2[num] = (string)enumerator.Key;
						num++;
					}
					RowProviderInitEventArgs e = new RowProviderInitEventArgs();
					e.FieldList = array;
					e.FieldDisplayList = array2;
					this.RowProviderInit(this, e);
				}
			}
			if (this._filterConsumerConnectedCount > 0)
			{
				if (this.FilterConsumerInit == null)
				{
					throw new Exception();
				}
				if (this.GetFieldNamesAndXPathsFromDataFields())
				{
					string[] array3 = new string[this._fieldNameXPaths.Count];
					string[] array4 = new string[this._fieldNameXPaths.Count];
					int num2 = 0;
					IDictionaryEnumerator enumerator2 = this._fieldNameXPaths.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						array3[num2] = (string)enumerator2.Value;
						array4[num2] = (string)enumerator2.Key;
						num2++;
					}
					FilterConsumerInitEventArgs e2 = new FilterConsumerInitEventArgs();
					e2.FieldList = array3;
					e2.FieldDisplayList = array4;
					this.FilterConsumerInit(this, e2);
				}
			}
			if (this._paramsInConsumerConnectedCount > 0)
			{
				if (this.ParametersInConsumerInit == null)
				{
					throw new Exception();
				}
				ArrayList paramBindingsForP2PDesignTime = this.GetParamBindingsForP2PDesignTime();
				if (paramBindingsForP2PDesignTime.Count > 0)
				{
					ParametersInConsumerInitEventArgs e3 = new ParametersInConsumerInitEventArgs();
					e3.ParameterInProperties = new ParameterInProperty[paramBindingsForP2PDesignTime.Count];
					for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
					{
						string text = (string)paramBindingsForP2PDesignTime[i];
						e3.ParameterInProperties[i] = new ParameterInProperty();
						e3.ParameterInProperties[i].ParameterName = text;
						e3.ParameterInProperties[i].ParameterDisplayName = text;
						e3.ParameterInProperties[i].Required = false;
					}
					this.ParametersInConsumerInit(this, e3);
					return;
				}
			}
		}

		// Token: 0x0601C746 RID: 116550 RVA: 0x009B8954 File Offset: 0x009B6B54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationMain()
		{
			if ((this._filterConsumerConnectedCount > 0 && !this._receivedFilterValue && !this._viewClicked) || (this._paramsInConsumerConnectedCount > 0 && !this._receivedParamsInValue && !this._viewClicked) || (this._partContent == null && this._rowProviderConnectedCount > 0 && !this._viewClicked))
			{
				return;
			}
			if (this.RowReady != null && !this._rowProviderRowReadySent)
			{
				if (!this._viewClicked && this.ViewState["PreviousNameValuesFromClick"] != null)
				{
					string text = (string)this.ViewState["PreviousNameValuesFromClick"];
					if (text.Length > 0)
					{
						this._nameValuesFromClick.Clear();
						this.RecordNameValuesFromClick(text);
					}
				}
				if (this._nameValuesFromClick.Count == 0)
				{
					RowReadyEventArgs e = new RowReadyEventArgs();
					e.Rows = null;
					e.SelectionStatus = "None";
					this.RowReady(this, e);
					this._rowProviderRowReadySent = true;
					return;
				}
				if (this.GetFieldNamesAndXPathsFromDataFields())
				{
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					IDictionaryEnumerator enumerator = this._fieldNameXPaths.GetEnumerator();
					while (enumerator.MoveNext())
					{
						dataTable.Columns.Add(new DataColumn((string)enumerator.Value, typeof(string)));
					}
					DataRow dataRow = dataTable.NewRow();
					DataRow[] array = new DataRow[] { dataRow };
					enumerator.Reset();
					int num = 0;
					while (enumerator.MoveNext())
					{
						array[0][num] = this._nameValuesFromClick[enumerator.Value];
						num++;
					}
					RowReadyEventArgs e2 = new RowReadyEventArgs();
					e2.Rows = array;
					e2.SelectionStatus = "Standard";
					this.RowReady(this, e2);
					this._rowProviderRowReadySent = true;
				}
			}
		}

		// Token: 0x0601C747 RID: 116551 RVA: 0x009B8B1C File Offset: 0x009B6D1C
		private bool GetFieldNamesAndXPathsFromDataFields()
		{
			if (this._fieldNameXPaths.Count > 0)
			{
				return true;
			}
			string[] array = this.DataFields.Trim().Split(new char[] { ';' });
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { ',' });
					if (array2.Length == 2 && array2[0].Length != 0 && array2[1].Length != 0)
					{
						array2[1] = array2[1].Replace("%3B", ";");
						array2[1] = array2[1].Replace("%2C", ",");
						this._fieldNameXPaths[array2[1]] = array2[0];
					}
				}
			}
			return this._fieldNameXPaths.Count > 0;
		}

		// Token: 0x0601C748 RID: 116552 RVA: 0x009B8BE8 File Offset: 0x009B6DE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override InitEventArgs GetInitEventArgs(string interfaceName)
		{
			if (interfaceName != null)
			{
				if (interfaceName == "DVWPRowProviderInterface")
				{
					RowProviderInitEventArgs e = new RowProviderInitEventArgs();
					if (this.GetFieldNamesAndXPathsFromDataFields())
					{
						string[] array = new string[this._fieldNameXPaths.Count];
						string[] array2 = new string[this._fieldNameXPaths.Count];
						int num = 0;
						IDictionaryEnumerator enumerator = this._fieldNameXPaths.GetEnumerator();
						while (enumerator.MoveNext())
						{
							array[num] = (string)enumerator.Value;
							array2[num] = (string)enumerator.Key;
							num++;
						}
						e.FieldList = array;
						e.FieldDisplayList = array2;
					}
					return e;
				}
				if (interfaceName == "DVWPFilterConsumerInterface")
				{
					FilterConsumerInitEventArgs e2 = new FilterConsumerInitEventArgs();
					if (this.GetFieldNamesAndXPathsFromDataFields())
					{
						string[] array3 = new string[this._fieldNameXPaths.Count];
						string[] array4 = new string[this._fieldNameXPaths.Count];
						int num2 = 0;
						IDictionaryEnumerator enumerator2 = this._fieldNameXPaths.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							array3[num2] = (string)enumerator2.Value;
							array4[num2] = (string)enumerator2.Key;
							num2++;
						}
						e2.FieldList = array3;
						e2.FieldDisplayList = array4;
					}
					return e2;
				}
				if (interfaceName == "DVWPParamsInConsumerInterface")
				{
					ArrayList paramBindingsForP2PDesignTime = this.GetParamBindingsForP2PDesignTime();
					ParametersInConsumerInitEventArgs e3 = new ParametersInConsumerInitEventArgs();
					if (paramBindingsForP2PDesignTime.Count > 0)
					{
						e3.ParameterInProperties = new ParameterInProperty[paramBindingsForP2PDesignTime.Count];
						for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
						{
							string text = (string)paramBindingsForP2PDesignTime[i];
							e3.ParameterInProperties[i] = new ParameterInProperty();
							e3.ParameterInProperties[i].ParameterName = text;
							e3.ParameterInProperties[i].ParameterDisplayName = text;
							e3.ParameterInProperties[i].Required = false;
						}
					}
					return e3;
				}
			}
			return null;
		}

		// Token: 0x0601C749 RID: 116553 RVA: 0x009B8DD4 File Offset: 0x009B6FD4
		private ArrayList GetParamBindingsForP2PDesignTime()
		{
			if (this.ParameterBindings == null || this.ParameterBindings.Length == 0)
			{
				return null;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.ParameterBindings));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			ArrayList arrayList = new ArrayList();
			try
			{
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "ParameterBinding" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/office/fpddw")
					{
						string text = null;
						string text2 = null;
						if (xmlTextReader.MoveToAttribute("Name"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Location"))
						{
							text2 = xmlTextReader.Value;
						}
						if (text != null && text.Length > 0 && !text.StartsWith("dvt_") && (text2 == null || text2.IndexOf("CAMLVariable") == -1))
						{
							arrayList.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return arrayList;
		}

		// Token: 0x0601C74A RID: 116554 RVA: 0x009B8EC0 File Offset: 0x009B70C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
		{
			if (setFilterEventArgs == null || setFilterEventArgs.FilterExpression == null)
			{
				throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
			}
			string[] array = setFilterEventArgs.FilterExpression.Split(new char[] { '&' });
			if (array.Length != 2)
			{
				throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
			}
			string[] array2 = array[0].Split(new char[] { '=' });
			string[] array3 = array[1].Split(new char[] { '=' });
			if (array2.Length != 2 || array3.Length != 2)
			{
				throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
			}
			if (array3[1].Length == 0)
			{
				this._fieldNameForFiltering = HttpContext.Current.Server.UrlDecode(array2[1]);
				this._fieldValueForFiltering = string.Empty;
			}
			else
			{
				this._fieldNameForFiltering = HttpContext.Current.Server.UrlDecode(array2[1]);
				this._fieldValueForFiltering = HttpContext.Current.Server.UrlDecode(array3[1]);
			}
			this._receivedFilterValue = true;
			this.ViewState["PreviousNameValuesFromClick"] = null;
			this.ViewState["PreviousConnectionNameFromClick"] = null;
			this.ApplyNewFilterFromConnection();
		}

		// Token: 0x0601C74B RID: 116555 RVA: 0x009B8FFC File Offset: 0x009B71FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void ClearFilter(object sender, EventArgs e)
		{
			this._fieldNameForFiltering = string.Empty;
			this._fieldValueForFiltering = string.Empty;
			this._receivedFilterValue = true;
			this.ViewState["PreviousConnectionNameFromClick"] = null;
			this.ViewState["PreviousNameValuesFromClick"] = null;
			this.ApplyNewFilterFromConnection();
		}

		// Token: 0x0601C74C RID: 116556 RVA: 0x009B904E File Offset: 0x009B724E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void NoFilter(object sender, EventArgs e)
		{
			this._receivedFilterValue = true;
			this.ApplyNewFilterFromConnection();
		}

		// Token: 0x0601C74D RID: 116557 RVA: 0x009B9060 File Offset: 0x009B7260
		private void ApplyNewFilterFromConnection()
		{
			if (this.IsMyQueryTypeDspq())
			{
				if (this._fieldNameForFiltering != null && this._fieldNameForFiltering.Length > 0)
				{
					string text = this._fieldNameForFiltering;
					if (text[0] == '@')
					{
						text = text.Substring(1);
					}
					this.AddNewDspqFilterClause(text, this._fieldValueForFiltering);
				}
			}
			else if (this._fieldNameForFiltering != null && this._fieldNameForFiltering.Length > 0)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.XslText)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']/xsl:call-template", xmlNamespaceManager);
				if (xmlNode == null || xmlNode.Attributes["name"] == null)
				{
					throw new Exception();
				}
				string value = xmlNode.Attributes["name"].Value;
				if (value.Length == 0)
				{
					throw new Exception();
				}
				string text2 = "xsl:template[@name='{0}']/xsl:variable[@name='Rows']";
				text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[] { value });
				XmlNode xmlNode2 = documentElement.SelectSingleNode(text2, xmlNamespaceManager);
				if (xmlNode2 == null || xmlNode2.Attributes["select"] == null)
				{
					throw new Exception();
				}
				string text3 = xmlNode2.Attributes["select"].Value;
				if (text3.Length == 0)
				{
					throw new Exception();
				}
				string text4 = "[normalize-space({0}) = '{1}']";
				string fieldNameForFiltering = this._fieldNameForFiltering;
				if (fieldNameForFiltering.Length == 0)
				{
					throw new Exception();
				}
				string text5 = this._fieldValueForFiltering;
				if (text5.IndexOf('\'') != -1)
				{
					text4 = "[normalize-space({0}) = {1}]";
					text5 = text5.Replace("'", "&#8242;");
					text5 = string.Format(CultureInfo.InvariantCulture, "translate('{0}', '{1}', ${2})", new object[] { text5, "&#8242;", "dvt_apos" });
				}
				text4 = string.Format(CultureInfo.InvariantCulture, text4, new object[] { fieldNameForFiltering, text5 });
				text3 += text4;
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("select");
				xmlAttribute.Value = text3;
				xmlNode2.Attributes.SetNamedItem(xmlAttribute);
				this._cachedXSL = xmlDocument.OuterXml;
				this._bypassXSLCache = true;
			}
			this.ParameterValues.Set("dvt_firstrow", "1");
			this.ParameterValues.Collection.Remove("dvt_nextpagedata");
			this.ParameterValues.Collection.Remove("StartPosition");
			this.ParameterValues.Collection.Remove("dvt_filterfield");
			this.ParameterValues.Collection.Remove("dvt_filterval");
		}

		// Token: 0x0601C74E RID: 116558 RVA: 0x009B9358 File Offset: 0x009B7558
		private bool IsMyQueryTypeDspq()
		{
			bool flag;
			try
			{
				XmlDocument dataQueryXml = this.DataQueryXml;
				XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
				XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:dsQuery", dataQueryNSMgr);
				if (xmlNode != null)
				{
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601C74F RID: 116559 RVA: 0x009B93A4 File Offset: 0x009B75A4
		private DataSourceType GetDataSourceType()
		{
			XmlDocument dataQueryXml = this.DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = this.DataQueryNSMgr;
			XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/udcs:Location", dataQueryNSMgr);
			if (xmlNode == null || xmlNode.InnerText == null || xmlNode.InnerText.Length == 0)
			{
				return DataSourceType.eDSTUnknown;
			}
			string innerText;
			if ((innerText = xmlNode.InnerText) != null)
			{
				if (innerText == "STSDataAdapter")
				{
					return DataSourceType.eDSTSTSAdapter;
				}
				if (innerText == "XMLURLDataAdapter" || innerText == "CGIXMLDataAdapter")
				{
					return DataSourceType.eDSTXMLURLAdapter;
				}
				if (innerText == "OLEDBDataAdapter")
				{
					return DataSourceType.eDSTOLEDBAdapter;
				}
				if (innerText == "SoapDataAdapter")
				{
					return DataSourceType.eDSTSOAPAdapter;
				}
			}
			return DataSourceType.eDSTUnknown;
		}

		// Token: 0x0601C750 RID: 116560 RVA: 0x009B943C File Offset: 0x009B763C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void NoParametersIn(object sender, EventArgs e)
		{
			this._receivedParamsInValue = true;
		}

		// Token: 0x0601C751 RID: 116561 RVA: 0x009B9448 File Offset: 0x009B7648
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs)
		{
			ArrayList paramBindingsForP2PDesignTime = this.GetParamBindingsForP2PDesignTime();
			if (parametersInReadyEventArgs != null && parametersInReadyEventArgs.ParameterValues != null && parametersInReadyEventArgs.ParameterValues.Length == paramBindingsForP2PDesignTime.Count)
			{
				for (int i = 0; i < parametersInReadyEventArgs.ParameterValues.Length; i++)
				{
					if (parametersInReadyEventArgs.ParameterValues[i] != null && parametersInReadyEventArgs.ParameterValues[i].Length > 0)
					{
						this.ParameterValues.Set((string)paramBindingsForP2PDesignTime[i], parametersInReadyEventArgs.ParameterValues[i]);
					}
				}
				this._receivedParamsInValue = true;
				return;
			}
			throw new Exception(WebPartPageResource.GetString("UnexpectedArgsInParametersInReadyError"));
		}

		// Token: 0x0601C752 RID: 116562 RVA: 0x009B94DC File Offset: 0x009B76DC
		internal static string RenderSsoNeedsCredentialsUI(string getCredsUrl)
		{
			return string.Format(CultureInfo.InvariantCulture, "<table><tr><td><a onclick=\"GoToLink(this);return false;\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(getCredsUrl) + "\">{0}</a></td></tr></table>", new object[] { WebPartPageResource.GetString("ClickToAuthenticate") });
		}

		// Token: 0x0601C753 RID: 116563 RVA: 0x009B9520 File Offset: 0x009B7720
		internal static string RenderHybridSsoNeedsCredentialsUI(string getCredsUrl)
		{
			return string.Format(CultureInfo.InvariantCulture, "<table><tr><td><a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(getCredsUrl) + "\">{0}</a></td></tr></table>", new object[] { WebPartPageResource.GetString("HybridClickToAuthenticate") });
		}

		// Token: 0x0601C754 RID: 116564 RVA: 0x009B9564 File Offset: 0x009B7764
		private void RemoveUnneededProviderConnections(string connectionIds)
		{
			string[] array = connectionIds.Split(new char[] { '#' });
			if (array.Length == 0)
			{
				return;
			}
			string[] array2 = base.Connections.Split(new char[] { ';' });
			string text = "";
			for (int i = 0; i < array2.Length; i++)
			{
				try
				{
					string[] array3 = array2[i].Split(new char[] { ',' });
					Guid guid = new Guid(array3[0]);
					bool flag = false;
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j].Length > 0 && guid.Equals(new Guid(array[j])))
						{
							flag = true;
							break;
						}
					}
					if (flag || !(guid != base.ConnectionID))
					{
						if (text.Length > 0)
						{
							text += ";";
						}
						text += array2[i];
					}
				}
				catch (Exception)
				{
				}
			}
			base.Connections = text;
		}

		// Token: 0x04017A6F RID: 96879
		private const string _rowProviderInterfaceName = "DVWPRowProviderInterface";

		// Token: 0x04017A70 RID: 96880
		private const string _filterConsumerInterfaceName = "DVWPFilterConsumerInterface";

		// Token: 0x04017A71 RID: 96881
		private const string _paramsInConsumerInterfaceName = "DVWPParamsInConsumerInterface";

		// Token: 0x04017A72 RID: 96882
		private const string _paramValuesLookupString = "ParamValues";

		// Token: 0x04017A73 RID: 96883
		private Guid _listId = Guid.Empty;

		// Token: 0x04017A74 RID: 96884
		private int _viewid;

		// Token: 0x04017A75 RID: 96885
		private PAGETYPE _pagetype = PAGETYPE.PAGE_NORMALVIEW;

		// Token: 0x04017A76 RID: 96886
		private string _xslLink;

		// Token: 0x04017A77 RID: 96887
		private string _xsl;

		// Token: 0x04017A78 RID: 96888
		private string _dataQueryString;

		// Token: 0x04017A79 RID: 96889
		private string _paramBindings;

		// Token: 0x04017A7A RID: 96890
		private string _noDefaultStyle;

		// Token: 0x04017A7B RID: 96891
		private bool _fireInitialRow = true;

		// Token: 0x04017A7C RID: 96892
		private SPList _splist;

		// Token: 0x04017A7D RID: 96893
		private bool _isPrivilegedUser;

		// Token: 0x04017A7E RID: 96894
		private string _partContent;

		// Token: 0x04017A7F RID: 96895
		private string _datafields;

		// Token: 0x04017A80 RID: 96896
		private ParameterNameValueHashtable _postbackParams;

		// Token: 0x04017A81 RID: 96897
		private string _dspqFilterField;

		// Token: 0x04017A82 RID: 96898
		private string _dspqFilterValue;

		// Token: 0x04017A83 RID: 96899
		private ArrayList _dspqSortFields;

		// Token: 0x04017A84 RID: 96900
		private STSAdapterData _stsAdapterData;

		// Token: 0x04017A85 RID: 96901
		private bool _dataRetrievalError;

		// Token: 0x04017A86 RID: 96902
		private bool _viewClicked;

		// Token: 0x04017A87 RID: 96903
		private bool _startedPreRender;

		// Token: 0x04017A88 RID: 96904
		private bool _DSPQQueryMassaged;

		// Token: 0x04017A89 RID: 96905
		private int _rowProviderConnectedCount;

		// Token: 0x04017A8A RID: 96906
		private bool _rowProviderRowReadySent;

		// Token: 0x04017A8B RID: 96907
		private string _fullConnections = string.Empty;

		// Token: 0x04017A8C RID: 96908
		private int _filterConsumerConnectedCount;

		// Token: 0x04017A8D RID: 96909
		private bool _receivedFilterValue;

		// Token: 0x04017A8E RID: 96910
		private int _paramsInConsumerConnectedCount;

		// Token: 0x04017A8F RID: 96911
		private bool _receivedParamsInValue;

		// Token: 0x04017A90 RID: 96912
		private Hashtable _nameValuesFromClick = new Hashtable();

		// Token: 0x04017A91 RID: 96913
		private Hashtable _fieldNameXPaths = new Hashtable();

		// Token: 0x04017A92 RID: 96914
		private string _fieldNameForFiltering;

		// Token: 0x04017A93 RID: 96915
		private string _fieldValueForFiltering;

		// Token: 0x04017A94 RID: 96916
		private bool _bypassXSLCache;

		// Token: 0x04017A95 RID: 96917
		private CacheKeyGenerator _cacheKeyGenerator;

		// Token: 0x04017A96 RID: 96918
		private CacheDataStorage _cacheDataStorage = CacheDataStorage.eCDSDefault;

		// Token: 0x04017A97 RID: 96919
		private int _cacheDataTimeout;

		// Token: 0x04017A98 RID: 96920
		private Storage _cacheDataStorageScheme;

		// Token: 0x04017A99 RID: 96921
		private bool _cacheXslStorage = true;

		// Token: 0x04017A9A RID: 96922
		private DataSourceType _dataSourceType = DataSourceType.eDSTUnknown;

		// Token: 0x04017A9B RID: 96923
		private bool _queryIsPerUser;

		// Token: 0x04017AA0 RID: 96928
		private string _cachedXSL;

		// Token: 0x04017AA1 RID: 96929
		private XmlDocument _dataQueryXml;

		// Token: 0x04017AA2 RID: 96930
		private XmlNamespaceManager _nsManager;

		// Token: 0x04017AA3 RID: 96931
		private string _fetchedData;

		// Token: 0x02002DD2 RID: 11730
		private enum ListAccessType
		{
			// Token: 0x04017AA5 RID: 96933
			eLATNoAccess,
			// Token: 0x04017AA6 RID: 96934
			eLATOnlyMyOwn,
			// Token: 0x04017AA7 RID: 96935
			eLATAllItems
		}
	}
}
