using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D2A RID: 11562
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListView")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class BaseXsltListWebPart : DataFormWebPart, IWebPartPageComponentProvider, ITrackingPersonalizable
	{
		// Token: 0x0601C14B RID: 115019 RVA: 0x0098FCFC File Offset: 0x0098DEFC
		protected BaseXsltListWebPart()
		{
			base.UseDefaultStyles = false;
			this.ChromeType = PartChromeType.Default;
			this.ExportMode = WebPartExportMode.None;
		}

		// Token: 0x1700925D RID: 37469
		// (get) Token: 0x0601C14C RID: 115020 RVA: 0x0098FD4C File Offset: 0x0098DF4C
		// (set) Token: 0x0601C14D RID: 115021 RVA: 0x0098FD54 File Offset: 0x0098DF54
		internal SPRenderListDataParameters RenderListDataParameters { get; set; }

		// Token: 0x1700925E RID: 37470
		// (get) Token: 0x0601C14E RID: 115022 RVA: 0x0098FD5D File Offset: 0x0098DF5D
		// (set) Token: 0x0601C14F RID: 115023 RVA: 0x0098FD65 File Offset: 0x0098DF65
		internal SPRenderListDataOverrideParameters RenderListDataOverrideParameters { get; set; }

		// Token: 0x1700925F RID: 37471
		// (get) Token: 0x0601C150 RID: 115024 RVA: 0x0098FD6E File Offset: 0x0098DF6E
		// (set) Token: 0x0601C151 RID: 115025 RVA: 0x0098FD76 File Offset: 0x0098DF76
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[ManagedLink(Fixup = true)]
		[RequiresDesignerPermission]
		[Personalizable(PersonalizationScope.Shared)]
		public string JSLink
		{
			get
			{
				return this._jsLink;
			}
			set
			{
				Utility.SetMemberString(ref this._jsLink, value);
			}
		}

		// Token: 0x0601C152 RID: 115026 RVA: 0x0098FD84 File Offset: 0x0098DF84
		internal BaseXsltInfo BaseXsltInfo(string xslFileName)
		{
			if (string.IsNullOrEmpty(xslFileName) || this.IsGhosted)
			{
				return null;
			}
			int num = ((this.SPList != null) ? this.SPList.ParentWeb.Site.CompatibilityLevel : Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel);
			string text = this.VersionedXslFileName(xslFileName, num);
			if (!DataFormWebPart._baseXsltInfo.ContainsKey(text))
			{
				lock (DataFormWebPart.g_Lock)
				{
					if (!DataFormWebPart._baseXsltInfo.ContainsKey(text))
					{
						string text2 = string.Concat(new object[]
						{
							Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath(num),
							Path.DirectorySeparatorChar,
							"xsl",
							Path.DirectorySeparatorChar,
							xslFileName
						});
						string text3 = null;
						using (StreamReader streamReader = new StreamReader(text2))
						{
							text3 = streamReader.ReadToEnd();
						}
						CloneableHashTable cloneableHashTable = new CloneableHashTable();
						XmlResolver xmlResolver = new WSSXmlUrlResolver(this, cloneableHashTable, true, true);
						STransform stransform = STransform.CreateBaseTransform(new XmlTextReader(new StringReader(text3))
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, XsltSettings.Default, xmlResolver, DataFormWebPart.BaseGuid);
						BaseXsltInfo baseXsltInfo = new BaseXsltInfo();
						baseXsltInfo.baseXslt = stransform;
						baseXsltInfo.hashKey = cloneableHashTable.GetHashKey();
						STransformResolver stransformResolver = new STransformResolver();
						stransformResolver.AddTransform(stransform);
						baseXsltInfo.delterFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All, stransformResolver));
						DataFormWebPart._baseXsltInfo.Add(text, baseXsltInfo);
					}
				}
			}
			return DataFormWebPart._baseXsltInfo[text];
		}

		// Token: 0x0601C153 RID: 115027 RVA: 0x0098FF48 File Offset: 0x0098E148
		private string ComputeBaseXslHashKey(string hashKey)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(hashKey);
			stringBuilder.Append(' ');
			stringBuilder.Append(this.SingleDataSource._baseViewId);
			stringBuilder.Append(' ');
			stringBuilder.Append(this.SingleDataSource._templateType);
			stringBuilder.Append(' ');
			stringBuilder.Append(this.SingleDataSource._viewStyleId);
			stringBuilder.Append(' ');
			stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x17009260 RID: 37472
		// (get) Token: 0x0601C154 RID: 115028 RVA: 0x0098FFD4 File Offset: 0x0098E1D4
		// (set) Token: 0x0601C155 RID: 115029 RVA: 0x00990011 File Offset: 0x0098E211
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue("")]
		[WebBrowsable(false)]
		public string BaseXsltHashKey
		{
			get
			{
				if (this._baseXsltHashKey == null)
				{
					BaseXsltInfo baseXsltInfo = this.BaseXsltInfo(this.XslFileName);
					if (baseXsltInfo != null)
					{
						this._baseXsltHashKey = this.ComputeBaseXslHashKey(baseXsltInfo.hashKey);
					}
				}
				return this._baseXsltHashKey;
			}
			set
			{
				this._baseXsltHashKey = value;
			}
		}

		// Token: 0x0601C156 RID: 115030 RVA: 0x0099001C File Offset: 0x0098E21C
		private byte[] GenerateCustomizedXsl(BaseXsltInfo baseXsltInfo)
		{
			if (baseXsltInfo != null)
			{
				lock (DataFormWebPart.g_Lock)
				{
					return AppDomainHelper.DoSerialize(baseXsltInfo.baseXslt, this.XslText, string.IsNullOrEmpty(this.SingleDataSource._baseViewId) ? string.Empty : this.SingleDataSource._baseViewId, string.IsNullOrEmpty(this.SingleDataSource._templateType) ? string.Empty : this.SingleDataSource._templateType, string.IsNullOrEmpty(this.SingleDataSource._viewStyleId) ? string.Empty : this.SingleDataSource._viewStyleId, new GenerateCustomXsl(BaseXsltListWebPart.CustomizedXslWorker));
				}
			}
			return null;
		}

		// Token: 0x0601C157 RID: 115031 RVA: 0x009900E8 File Offset: 0x0098E2E8
		private static byte[] CustomizedXslWorker(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID)
		{
			if (baseXslt != null)
			{
				CloneableHashTable cloneableHashTable = new CloneableHashTable();
				using (WSSXmlUrlResolver wssxmlUrlResolver = new WSSXmlUrlResolver(null, cloneableHashTable))
				{
					wssxmlUrlResolver._forXlv = true;
					STransform stransform;
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Xsl)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						stransform = STransform.CreateDeltaTransform(baseViewID, templateType, viewStyleID, xmlTextReader, XsltSettings.Default, wssxmlUrlResolver, baseXslt);
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					MemoryStream memoryStream = new MemoryStream();
					byte[] array = null;
					using (new BinaryReader(memoryStream))
					{
						binaryFormatter.Serialize(memoryStream, stransform);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						array = new byte[memoryStream.Length];
						memoryStream.Read(array, 0, array.Length);
					}
					return array;
				}
			}
			return null;
		}

		// Token: 0x17009261 RID: 37473
		// (get) Token: 0x0601C158 RID: 115032 RVA: 0x009901D8 File Offset: 0x0098E3D8
		internal override byte[] CustomizedXsl
		{
			get
			{
				if (!this._hasCustomizedXsl && !this.IsGhosted)
				{
					bool flag = false;
					if (this._customizedXsl == null)
					{
						if (SPUtilityInternal.IsUserAuthenticated)
						{
							BaseXsltInfo baseXsltInfo = this.BaseXsltInfo(this.XslFileName);
							this._customizedXsl = this.GenerateCustomizedXsl(baseXsltInfo);
							flag = true;
						}
					}
					else
					{
						BaseXsltInfo baseXsltInfo2 = this.BaseXsltInfo(this.XslFileName);
						if (baseXsltInfo2 != null && this.ComputeBaseXslHashKey(baseXsltInfo2.hashKey) != this.BaseXsltHashKey)
						{
							if (SPUtilityInternal.IsUserAuthenticated)
							{
								this._customizedXsl = this.GenerateCustomizedXsl(baseXsltInfo2);
								flag = true;
								this.BaseXsltHashKey = this.ComputeBaseXslHashKey(baseXsltInfo2.hashKey);
							}
							else
							{
								this._customizedXsl = null;
							}
						}
					}
					if (flag && this._customizedXsl != null && this._customizedXsl.Length > 0 && base.WebPartManager != null && base.Zone != null)
					{
						if (!string.IsNullOrEmpty(this.SingleDataSource._baseViewId))
						{
							base.ViewId = Convert.ToInt32(this.SingleDataSource._baseViewId, CultureInfo.InvariantCulture);
						}
						base.WebPartManager.SaveChanges(base.StorageKey);
						base.WebPartManager.CacheWriteInternal(base.StorageKey, this._customizedXsl, Storage.Shared);
					}
					this._hasCustomizedXsl = true;
				}
				return this._customizedXsl;
			}
		}

		// Token: 0x0601C159 RID: 115033 RVA: 0x0099030D File Offset: 0x0098E50D
		internal override void PartCacheUpdate(SPWebPartManager manager, byte[] webPartAllUsers, byte[] webPartPerUser)
		{
			if (webPartAllUsers != null)
			{
				this._hasCustomizedXsl = false;
				this._customizedXsl = webPartAllUsers;
			}
		}

		// Token: 0x17009262 RID: 37474
		// (get) Token: 0x0601C15A RID: 115034 RVA: 0x00990320 File Offset: 0x0098E520
		public override bool IsGhosted
		{
			get
			{
				return string.IsNullOrEmpty(this.Xsl) && string.IsNullOrEmpty(base.XslLink);
			}
		}

		// Token: 0x0601C15B RID: 115035 RVA: 0x0099033C File Offset: 0x0098E53C
		internal override bool IsMondoCAMLWebPart()
		{
			return true;
		}

		// Token: 0x17009263 RID: 37475
		// (get) Token: 0x0601C15C RID: 115036 RVA: 0x0099033F File Offset: 0x0098E53F
		// (set) Token: 0x0601C15D RID: 115037 RVA: 0x00990347 File Offset: 0x0098E547
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		[Personalizable(PersonalizationScope.Shared)]
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.webId = value;
			}
		}

		// Token: 0x17009264 RID: 37476
		// (get) Token: 0x0601C15E RID: 115038 RVA: 0x00990350 File Offset: 0x0098E550
		// (set) Token: 0x0601C15F RID: 115039 RVA: 0x00990358 File Offset: 0x0098E558
		[Personalizable(PersonalizationScope.Shared, true)]
		public bool IsClientRender { get; set; }

		// Token: 0x17009265 RID: 37477
		// (get) Token: 0x0601C160 RID: 115040 RVA: 0x00990364 File Offset: 0x0098E564
		// (set) Token: 0x0601C161 RID: 115041 RVA: 0x009903C6 File Offset: 0x0098E5C6
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string GhostedXslLink
		{
			get
			{
				if (!string.IsNullOrEmpty(this._ghostedXslLink))
				{
					return this._ghostedXslLink;
				}
				if (!this.IsClientRender)
				{
					this.EnsureView();
				}
				if (this.view != null)
				{
					this._ghostedXslLink = this.view.XslLink;
				}
				if (string.IsNullOrEmpty(this._ghostedXslLink))
				{
					return this.defaultXSLName;
				}
				return this._ghostedXslLink;
			}
			set
			{
				Utility.SetMemberString(ref this._ghostedXslLink, value);
			}
		}

		// Token: 0x17009266 RID: 37478
		// (get) Token: 0x0601C162 RID: 115042 RVA: 0x009903D4 File Offset: 0x0098E5D4
		// (set) Token: 0x0601C163 RID: 115043 RVA: 0x009903FD File Offset: 0x0098E5FD
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		public string GhostedXsl
		{
			get
			{
				if (this._ghostedXsl == null && this.view != null)
				{
					this._ghostedXsl = this.view.Xsl;
				}
				return this._ghostedXsl;
			}
			set
			{
				Utility.SetMemberString(ref this._ghostedXsl, value);
			}
		}

		// Token: 0x0601C164 RID: 115044 RVA: 0x0099040B File Offset: 0x0098E60B
		private bool NeedVirtualDocUrlField()
		{
			return this.SPList != null && this.SPList.BaseType == SPBaseType.DocumentLibrary;
		}

		// Token: 0x17009267 RID: 37479
		// (get) Token: 0x0601C165 RID: 115045 RVA: 0x00990428 File Offset: 0x0098E628
		internal override Hashtable XPathToFieldInfoMapFromDataFields
		{
			get
			{
				if (this._fieldNameXPaths.Count > 0)
				{
					return this._fieldNameXPaths;
				}
				if (this.SPList == null)
				{
					return base.XPathToFieldInfoMapFromDataFields;
				}
				if (this.NeedVirtualDocUrlField())
				{
					string text;
					string text2;
					ListViewRowProviderInterface.GetDocumentUrlFieldInfo(this.SPList, out text, out text2);
					this._fieldNameXPaths[text] = new DataFormFieldInfo(text2);
				}
				foreach (object obj in this.SPList.Fields)
				{
					SPField spfield = (SPField)obj;
					if (!SPDataSourceView.IsFieldExcluded(spfield, false) && (spfield.Fields.List.HasExternalDataSource || !spfield.Hidden))
					{
						this._fieldNameXPaths[spfield.InternalName] = new DataFormFieldInfo(spfield.Title + spfield.AuthoringInfo, spfield.Type == SPFieldType.Lookup);
					}
				}
				return this._fieldNameXPaths;
			}
		}

		// Token: 0x17009268 RID: 37480
		// (get) Token: 0x0601C166 RID: 115046 RVA: 0x00990528 File Offset: 0x0098E728
		internal virtual string ParameterValueSelectId
		{
			get
			{
				return "SelectedID";
			}
		}

		// Token: 0x17009269 RID: 37481
		// (get) Token: 0x0601C167 RID: 115047 RVA: 0x00990530 File Offset: 0x0098E730
		internal override DataTable ConnectionProviderDataTable
		{
			get
			{
				if (this._rowData != null)
				{
					return this._rowData;
				}
				if (base.DesignMode || this.Page == null || this.Page.Request == null || this.SPList == null)
				{
					return base.ConnectionProviderDataTable;
				}
				this.ResolveQueryStringsToParameterValues();
				string text = base.ParameterValues.GetAt(this.ParameterValueSelectId);
				SPListItem splistItem = null;
				if (string.IsNullOrEmpty(text) || text == "-1")
				{
					if (this._dataNavigator == null)
					{
						this.EnsureChildControls();
					}
					SPListNavigator splistNavigator = this._dataNavigator as SPListNavigator;
					if (splistNavigator == null && this.AutoFire && this.SPList.HasExternalDataSource)
					{
						splistNavigator = this.SingleDataSource.GetXPathNavigator() as SPListNavigator;
					}
					if (this.AutoFire && splistNavigator != null && splistNavigator.ListItems != null && splistNavigator.ListItems.Count > 0)
					{
						try
						{
							splistItem = splistNavigator.ListItems[0];
							text = Convert.ToString(this.SPList.HasExternalDataSource ? splistItem["BdcIdentity"] : splistItem["ID"], CultureInfo.InvariantCulture);
							base.ParameterValues.Set("SelectedID", text);
							goto IL_0136;
						}
						catch (ArgumentException)
						{
							return base.ConnectionProviderDataTable;
						}
					}
					return base.ConnectionProviderDataTable;
				}
				try
				{
					IL_0136:
					int num = 0;
					if (int.TryParse(text, out num))
					{
						splistItem = this.SPList.GetItemById(num, false);
					}
					if (this.SPList.HasExternalDataSource)
					{
						this.SPList.Items.SetOnlyListItemsStateAsDirty();
						splistItem = this.SPList.DataSource.GetListItemByBdcIdentity(this.SPList.Items, text);
					}
					if (splistItem == null)
					{
						return base.ConnectionProviderDataTable;
					}
				}
				catch (ArgumentException)
				{
					return base.ConnectionProviderDataTable;
				}
				this._rowData = new DataTable();
				this._rowData.Locale = CultureInfo.InvariantCulture;
				IDictionaryEnumerator enumerator = this.XPathToFieldInfoMapFromDataFields.GetEnumerator();
				while (enumerator.MoveNext())
				{
					this._rowData.Columns.Add(new DataColumn((string)enumerator.Key, typeof(string)));
				}
				DataRow dataRow = this._rowData.NewRow();
				enumerator.Reset();
				bool flag = this.NeedVirtualDocUrlField();
				while (enumerator.MoveNext())
				{
					if (flag)
					{
						flag = false;
						string text2 = text;
						int num2;
						if (!int.TryParse(text2, out num2))
						{
							throw new InvalidOperationException();
						}
						string text3 = this.SPList.ParentWeb.ServerRelativeUrl;
						if (!text3.EndsWith("/"))
						{
							text3 += "/";
						}
						string text4;
						string text5;
						ListViewRowProviderInterface.GetDocumentUrlFieldInfo(this.SPList, out text4, out text5);
						dataRow[text4] = text3 + this.SPList.GetItemById(num2).Url;
					}
					else
					{
						string text6 = (string)enumerator.Key;
						try
						{
							SPField field = splistItem.Fields.GetField(text6, false);
							if (field != null)
							{
								if ((field is SPFieldLookup && !(field as SPFieldLookup).AllowMultipleValues) || field is SPFieldCalculated)
								{
									field.IsXLVWPConnection = true;
									dataRow[(string)enumerator.Key] = field.GetFieldValueAsText(splistItem[text6]);
									field.IsXLVWPConnection = false;
								}
								else
								{
									dataRow[(string)enumerator.Key] = splistItem.GetValue(field, -1, this.SPList.HasExternalDataSource || field is SPFieldBoolean, false);
								}
							}
						}
						catch (ArgumentException)
						{
							ULS.SendTraceTag(1880518U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Failed to get Field value from FieldName {0}", new object[] { text6 });
						}
					}
				}
				this._rowData.Rows.Add(dataRow);
				return this._rowData;
			}
		}

		// Token: 0x1700926A RID: 37482
		// (get) Token: 0x0601C168 RID: 115048 RVA: 0x00990910 File Offset: 0x0098EB10
		internal int AppropriateBaseViewId
		{
			get
			{
				this.EnsureView();
				if (this.view != null && this.view.IsListView && this.SPList != null)
				{
					return Convert.ToInt32(this.view.BaseViewID, CultureInfo.InvariantCulture);
				}
				if (this.ListViewXmlDom != null)
				{
					XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("/View");
					if (xmlNode != null && xmlNode.Attributes["BaseViewID"] != null)
					{
						return Convert.ToInt32(xmlNode.Attributes["BaseViewID"].Value, CultureInfo.InvariantCulture);
					}
				}
				if (this.SPList != null)
				{
					SPListTemplateType baseTemplate = this.SPList.BaseTemplate;
					if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
					{
						SPView defaultView = this.SPList.DefaultView;
						if (defaultView != null)
						{
							return Convert.ToInt32(defaultView.BaseViewID, CultureInfo.InvariantCulture);
						}
					}
				}
				return 0;
			}
		}

		// Token: 0x1700926B RID: 37483
		// (get) Token: 0x0601C169 RID: 115049 RVA: 0x009909E4 File Offset: 0x0098EBE4
		internal string AppropriateBaseViewGuid
		{
			get
			{
				this.EnsureView();
				if (this.view != null && this.view.IsListView && this.SPList != null)
				{
					return this.view.InternalName;
				}
				if (this.SPList != null)
				{
					SPListTemplateType baseTemplate = this.SPList.BaseTemplate;
					if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
					{
						SPView defaultView = this.SPList.DefaultView;
						if (defaultView != null)
						{
							return defaultView.InternalName;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x1700926C RID: 37484
		// (get) Token: 0x0601C16A RID: 115050 RVA: 0x00990A55 File Offset: 0x0098EC55
		// (set) Token: 0x0601C16B RID: 115051 RVA: 0x00990A5D File Offset: 0x0098EC5D
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
		[WebBrowsable(false)]
		public override string NoDefaultStyle
		{
			get
			{
				return this._noDefaultStyle;
			}
			set
			{
				Utility.SetMemberString(ref this._noDefaultStyle, value);
				base.UseDefaultStyles = 0 == string.Compare(this._noDefaultStyle, "false", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x0601C16C RID: 115052 RVA: 0x00990A88 File Offset: 0x0098EC88
		public bool ShouldSerializeWebId()
		{
			return base.SerializeAll || (this.WebId != Guid.Empty && (base.Web == null || !(base.Web.ID == this.WebId)));
		}

		// Token: 0x1700926D RID: 37485
		// (get) Token: 0x0601C16D RID: 115053 RVA: 0x00990AD6 File Offset: 0x0098ECD6
		internal string ToolbarType
		{
			get
			{
				this.EnsureView();
				if (this.view != null)
				{
					return this.view.ToolbarType;
				}
				return null;
			}
		}

		// Token: 0x1700926E RID: 37486
		// (get) Token: 0x0601C16E RID: 115054 RVA: 0x00990AF4 File Offset: 0x0098ECF4
		internal override ViewToolBar ToolbarControl
		{
			get
			{
				try
				{
					if (this.m_toolbar == null && !this.UseSchemaXmlToolbar)
					{
						this.EnsureView();
						if (this.SPList != null && this.view != null)
						{
							this.m_toolbar = ListViewWebPart.CreateViewToolBar(base.Web, this.SPList, this.view, base.PageComponent, this.viewType, base.Qualifier);
							if (!string.IsNullOrEmpty(this.view.ToolbarTemplateName))
							{
								this.m_toolbar.TemplateName = this.view.ToolbarTemplateName;
							}
						}
					}
				}
				catch (ArgumentException)
				{
				}
				return this.m_toolbar;
			}
		}

		// Token: 0x0601C16F RID: 115055 RVA: 0x00990B9C File Offset: 0x0098ED9C
		internal void InvalidateViewInfo()
		{
			this.useSchemaXmlToolbarInitialized = false;
			this.useSchemaXmlToolbar = false;
			this.m_toolbar = null;
		}

		// Token: 0x1700926F RID: 37487
		// (get) Token: 0x0601C170 RID: 115056 RVA: 0x00990BB4 File Offset: 0x0098EDB4
		internal override bool UseSchemaXmlToolbar
		{
			get
			{
				if (this.useSchemaXmlToolbarInitialized)
				{
					return this.useSchemaXmlToolbar;
				}
				this.EnsureView();
				if (this._splist != null && this.view != null && (this.view.UseSchemaXmlToolbar || (this.view.ToolbarType != "Standard" && this.view.ToolbarType != "ShowToolbar")))
				{
					this.useSchemaXmlToolbar = true;
				}
				this.useSchemaXmlToolbarInitialized = true;
				return this.useSchemaXmlToolbar;
			}
		}

		// Token: 0x17009270 RID: 37488
		// (get) Token: 0x0601C172 RID: 115058 RVA: 0x00990C3E File Offset: 0x0098EE3E
		// (set) Token: 0x0601C171 RID: 115057 RVA: 0x00990C35 File Offset: 0x0098EE35
		internal bool AutoMode
		{
			get
			{
				return this.autoMode;
			}
			set
			{
				this.autoMode = value;
			}
		}

		// Token: 0x17009271 RID: 37489
		// (get) Token: 0x0601C173 RID: 115059 RVA: 0x00990C46 File Offset: 0x0098EE46
		public override bool CanHaveServerControls
		{
			get
			{
				return base.CanHaveServerControls || this.UseSchemaXmlToolbar || this.ToolbarControl == null || (this.AutoMode && this.Page != null && this.Page.IsPostBack);
			}
		}

		// Token: 0x17009272 RID: 37490
		// (get) Token: 0x0601C174 RID: 115060 RVA: 0x00990C80 File Offset: 0x0098EE80
		// (set) Token: 0x0601C175 RID: 115061 RVA: 0x00990CCE File Offset: 0x0098EECE
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string CssStyleSheet
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (string.IsNullOrEmpty(this._cssStyleSheet))
				{
					if (this._splist != null && this.view != null)
					{
						this._cssStyleSheet = this.view.CssStyleSheet;
					}
					else
					{
						this._cssStyleSheet = string.Empty;
					}
				}
				return this._cssStyleSheet;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this._cssStyleSheet = value;
			}
		}

		// Token: 0x0601C176 RID: 115062 RVA: 0x00990CD8 File Offset: 0x0098EED8
		internal override XslCompiledTransform LoadXslCompiledTransform(WSSXmlUrlResolver someXmlResolver)
		{
			if (this.CustomizedXsl != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				STransform stransform = null;
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(this.CustomizedXsl);
					binaryWriter.Flush();
					memoryStream.Position = 0L;
					stransform = (STransform)this.BaseXsltInfo(this.XslFileName).delterFormatter.Deserialize(memoryStream);
				}
				return stransform.GetCompiledTransform();
			}
			XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
			if (xsltListViewWebPart != null && this.IsGhosted)
			{
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(DataFormWebPart.XSL_DEBUGGING_ENABLED);
				if (DataFormWebPart.XSL_DEBUGGING_ENABLED)
				{
					base.DebugLoadXslCompiledTransform(xslCompiledTransform, someXmlResolver);
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(new XmlTextReader(new StringReader(this.XslText))
					{
						DtdProcessing = DtdProcessing.Prohibit
					});
					XPathNavigator xpathNavigator = someXmlResolver.ConvertGhostedXsl(xmlDocument, xsltListViewWebPart, false);
					if (xpathNavigator != null)
					{
						xslCompiledTransform.Load(xpathNavigator, XsltSettings.Default, someXmlResolver);
					}
					else
					{
						xslCompiledTransform.Load(new XmlTextReader(new StringReader(this.XslText))
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, XsltSettings.Default, someXmlResolver);
					}
				}
				return xslCompiledTransform;
			}
			return base.LoadXslCompiledTransform(someXmlResolver);
		}

		// Token: 0x17009273 RID: 37491
		// (get) Token: 0x0601C177 RID: 115063 RVA: 0x00990E0C File Offset: 0x0098F00C
		internal string XslFileName
		{
			get
			{
				if (string.IsNullOrEmpty(this._xslFileName))
				{
					if (this.view != null)
					{
						this._xslFileName = this.view.XslLink;
						if (string.IsNullOrEmpty(this._xslFileName))
						{
							this._xslFileName = this.defaultXSLName;
						}
					}
					else
					{
						this._xslFileName = this.GhostedXslLink;
					}
				}
				return this._xslFileName;
			}
		}

		// Token: 0x17009274 RID: 37492
		// (get) Token: 0x0601C178 RID: 115064 RVA: 0x00990E6C File Offset: 0x0098F06C
		internal override string XslText
		{
			get
			{
				if (string.IsNullOrEmpty(base.XslText))
				{
					string text;
					if (this.view != null)
					{
						text = this.view.XslLink;
						if (string.IsNullOrEmpty(text))
						{
							text = this.defaultXSLName;
						}
						else if (this.view.CanHaveServerControl)
						{
							this.CanHaveServerControls = true;
						}
						if (!string.IsNullOrEmpty(text))
						{
							this._cachedXSL = this.view.Xsl;
							if (!string.IsNullOrEmpty(this._cachedXSL))
							{
								this._cachedXSL.Trim();
								if (this._cachedXSL.StartsWith("<![CDATA[") && this._cachedXSL.EndsWith("]]>"))
								{
									this._cachedXSL = this._cachedXSL.Substring(9, this._cachedXSL.Length - 12);
								}
								return this._cachedXSL;
							}
						}
					}
					else
					{
						text = this.GhostedXslLink;
					}
					ULS.SendTraceTag(1768516961U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Getting XSLText from {0}", new object[] { text });
					string text2 = string.Concat(new object[]
					{
						Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath(Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel),
						Path.DirectorySeparatorChar,
						"xsl",
						Path.DirectorySeparatorChar
					});
					string text3 = text2 + text;
					if (string.IsNullOrEmpty(this._cachedXSL))
					{
						using (StreamReader streamReader = new StreamReader(text3))
						{
							this._cachedXSL = streamReader.ReadToEnd();
						}
					}
				}
				return this._cachedXSL;
			}
		}

		// Token: 0x17009275 RID: 37493
		// (get) Token: 0x0601C17A RID: 115066 RVA: 0x00991015 File Offset: 0x0098F215
		// (set) Token: 0x0601C179 RID: 115065 RVA: 0x00991000 File Offset: 0x0098F200
		[WebPartStorage(Storage.None)]
		public string ViewGuid
		{
			get
			{
				return Utility.GetMemberString(this.viewguid);
			}
			set
			{
				Utility.SetMemberString(ref this.viewguid, value);
				this.view = null;
			}
		}

		// Token: 0x17009276 RID: 37494
		// (get) Token: 0x0601C17B RID: 115067 RVA: 0x00991024 File Offset: 0x0098F224
		internal override Guid ViewID
		{
			get
			{
				Guid guid;
				if (Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(this.ViewGuid, out guid))
				{
					return guid;
				}
				return base.ViewID;
			}
		}

		// Token: 0x17009277 RID: 37495
		// (get) Token: 0x0601C17C RID: 115068 RVA: 0x00991048 File Offset: 0x0098F248
		protected internal override bool ShouldCacheTransform
		{
			get
			{
				return !this._bypassXSLCache;
			}
		}

		// Token: 0x0601C17D RID: 115069 RVA: 0x00991053 File Offset: 0x0098F253
		internal virtual void OutputECB(HtmlTextWriter output)
		{
		}

		// Token: 0x0601C17E RID: 115070 RVA: 0x00991058 File Offset: 0x0098F258
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (this.SPList != null)
			{
				base.RenderChildren(output);
				this.OutputECB(output);
			}
			else
			{
				output.Write(SPResource.GetString("RequestAccessMessage1", new object[0]));
			}
			if (this.curWeb != null)
			{
				this.curWeb.Close();
			}
		}

		// Token: 0x0601C17F RID: 115071 RVA: 0x009910A8 File Offset: 0x0098F2A8
		protected void FillInFieldsDictionary(Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary, SPField field, int flag)
		{
			if (field == null)
			{
				return;
			}
			if (!field.HasFieldReferences || field.InternalName == "EventDate" || field.InternalName == "EndDate")
			{
				if (!fieldsDictionary.ContainsKey(field.InternalName))
				{
					fieldsDictionary.Add(field.InternalName, flag);
					if (field.InternalName == "CheckoutUser" && !fieldsDictionary.ContainsKey("CheckedOutUserId"))
					{
						fieldsDictionary.Add("CheckedOutUserId", flag);
						return;
					}
				}
				else if (flag != 0 && fieldsDictionary[field.InternalName] == 0)
				{
					fieldsDictionary[field.InternalName] = flag;
					return;
				}
			}
			else
			{
				XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
				if ((field.Type != SPFieldType.Computed || (xsltListViewWebPart != null && xsltListViewWebPart.InGridMode) || field.InternalName == "PrincipalCount") && !fieldsDictionary.ContainsKey(field.InternalName))
				{
					fieldsDictionary.Add(field.InternalName, flag);
				}
				if (field.HasFieldReferences)
				{
					if (computerdFieldsDictionary.ContainsKey(field.InternalName))
					{
						return;
					}
					computerdFieldsDictionary.Add(field.InternalName, true);
				}
				string[] internalFieldReferences = field.InternalFieldReferences;
				foreach (string text in internalFieldReferences)
				{
					try
					{
						flag = 0;
						string text2 = text;
						if (this.ecbmode && text2 == "_EditMenuTableStart2")
						{
							text2 = "_EditMenuTableStart";
						}
						SPField spfield = field.Fields.GetFieldByInternalName(text2, false);
						if (spfield == null && text2.EndsWith("#original", StringComparison.Ordinal))
						{
							string text3 = text2.Substring(0, text2.Length - "#original".Length);
							spfield = field.Fields.GetFieldByInternalName(text3, false);
							if (spfield == null)
							{
								goto IL_01D8;
							}
							flag = 2;
						}
						this.FillInFieldsDictionary(fieldsDictionary, computerdFieldsDictionary, spfield, flag);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1953786988U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to get Field from FieldName {0}", new object[] { text });
					}
					IL_01D8:;
				}
			}
		}

		// Token: 0x0601C180 RID: 115072 RVA: 0x009912B0 File Offset: 0x0098F4B0
		protected Parameter AddDataSourceParameters(ParameterCollection selectParameters, string name, string defaultValue)
		{
			Parameter parameter = new Parameter();
			parameter.Name = name;
			parameter.DefaultValue = defaultValue;
			selectParameters.Add(parameter);
			return parameter;
		}

		// Token: 0x0601C181 RID: 115073 RVA: 0x009912DC File Offset: 0x0098F4DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
			webPartToolPart.Hide(WebPartToolPart.Properties.ExportControlledProperties);
			SPWebPartManager spwebPartManager = null;
			if (base.WebPartManager != null)
			{
				spwebPartManager = base.WebPartManager;
			}
			ToolPart[] array;
			if (spwebPartManager != null && spwebPartManager.toolPane != null && (spwebPartManager.toolPane.InCustomToolPane || (spwebPartManager != null && spwebPartManager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(this) != WebPartType.OnlyForMe) || this.SPList.BaseTemplate == SPListTemplateType.TextBox))
			{
				if (spwebPartManager.toolPane.InCustomToolPane)
				{
					array = new ToolPart[] { webPartToolPart, customPropertyToolPart };
				}
				else
				{
					array = new ToolPart[]
					{
						new MessageToolPart(WebPartPageResource.GetString("ListViewToolPartTitle"), WebPartPageResource.GetString("NoPersonalListViewToolPart")),
						webPartToolPart
					};
				}
				webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			}
			else if (!(this is XsltListViewWebPart))
			{
				array = new ToolPart[] { webPartToolPart, customPropertyToolPart };
			}
			else
			{
				array = new ToolPart[]
				{
					new XsltListViewToolPart(),
					webPartToolPart,
					customPropertyToolPart
				};
			}
			return array;
		}

		// Token: 0x0601C182 RID: 115074 RVA: 0x009913D4 File Offset: 0x0098F5D4
		private void CleanupOperations()
		{
			Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
			foreach (string text in base.FilterOperations.Keys)
			{
				FilterOperation filterOperation = base.FilterOperations[text];
				if (!filterOperation.IsFromQueryString)
				{
					dictionary.Add(text, filterOperation);
				}
			}
			base.FilterOperations.Clear();
			foreach (string text2 in dictionary.Keys)
			{
				FilterOperation filterOperation2 = dictionary[text2];
				base.FilterOperations.Add(text2, filterOperation2);
			}
			foreach (string text3 in base.SavedFilterOperations.Keys)
			{
				if (!base.FilterOperations.ContainsKey(text3))
				{
					FilterOperation filterOperation3 = base.SavedFilterOperations[text3];
					base.FilterOperations.Add(text3, filterOperation3);
				}
			}
			base.ParameterValues.Collection.Remove("RootFolder");
			base.ParameterValues.Collection.Remove("FolderCTID");
			if (base.ParameterValues.Collection.ContainsKey("dvt_sortquerystring"))
			{
				base.ParameterValues.Collection.Remove("dvt_sortquerystring");
				base.ParameterValues.Collection.Remove("dvt_sortdir");
				base.ParameterValues.Collection.Remove("dvt_sortfield");
			}
			base.ParameterValues.Collection.Remove("PageView");
			base.ParameterValues.Collection.Remove("ShowWebPart");
			base.ParameterValues.Collection.Remove("ShowInGrid");
			base.ParameterValues.Collection.Remove("MembershipGroupId");
		}

		// Token: 0x17009278 RID: 37496
		// (get) Token: 0x0601C183 RID: 115075 RVA: 0x009915EC File Offset: 0x0098F7EC
		private bool AutoFire
		{
			get
			{
				if (this.autoFire != null)
				{
					return this.autoFire.Value;
				}
				this.autoFire = new bool?(this._fireInitialRow);
				SPWebPartManager webPartManager = base.WebPartManager;
				if (webPartManager != null && this.autoFire == true)
				{
					for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
					{
						SPWebPartConnection spwebPartConnection = webPartManager.SPWebPartConnections[i];
						if (spwebPartConnection.Provider == this && spwebPartConnection.IsCrossPage)
						{
							this.autoFire = new bool?(false);
							break;
						}
					}
				}
				return this.autoFire.Value;
			}
		}

		// Token: 0x17009279 RID: 37497
		// (get) Token: 0x0601C184 RID: 115076 RVA: 0x00991696 File Offset: 0x0098F896
		// (set) Token: 0x0601C185 RID: 115077 RVA: 0x0099169E File Offset: 0x0098F89E
		internal string GroupName { get; set; }

		// Token: 0x1700927A RID: 37498
		// (get) Token: 0x0601C186 RID: 115078 RVA: 0x009916A7 File Offset: 0x0098F8A7
		// (set) Token: 0x0601C187 RID: 115079 RVA: 0x009916AF File Offset: 0x0098F8AF
		internal bool HasGroupBy { get; set; }

		// Token: 0x0601C188 RID: 115080 RVA: 0x009916B8 File Offset: 0x0098F8B8
		internal void SetEffectiveList(SPContext context)
		{
			if (this.m_effectiveListChecked)
			{
				return;
			}
			this.m_effectiveListChecked = true;
			SPContext spcontext = ((SPContext.Current != null) ? SPContext.Current.GetRemoteContext() : null);
			if (spcontext != null && SPContext.Current.HasRemoteContext)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("BaseXSLTListWebPartRenderMountedFolder", TaggingUtilities.ReserveTag(6046360U), TaggingUtilities.ReserveTag(6046361U), TaggingUtilities.ReserveTag(6046362U), SPLogType.Engagement, null))
				{
					try
					{
						if (this is XsltListViewWebPart)
						{
							if (spcontext.List != null)
							{
								this.SPList = spcontext.List;
								string text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
								this.m_realWeb = base.Web;
								base.Web = spcontext.Web;
								this.view = this.SPList.DefaultView;
								this.m_hasEffectiveList = true;
								this.realViewID = this.view.ID;
								if (string.IsNullOrEmpty(text))
								{
									text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
									if (string.IsNullOrEmpty(text))
									{
										SPListItem listItem = spcontext.ListItem;
										if (listItem != null && listItem.Folder != null)
										{
											this.m_rootFolderOverride = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
										}
									}
								}
								if (this.SPList.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
								{
									XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("ViewFields");
									if (xmlNode != null)
									{
										XmlNode xmlNode2 = xmlNode.SelectSingleNode("FieldRef[@Name='SharedWith']");
										if (xmlNode2 != null)
										{
											XmlNode listViewXmlDom = this.ListViewXmlDom;
											xmlNode.RemoveChild(xmlNode2);
											StringBuilder stringBuilder = new StringBuilder();
											using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
											{
												this.ListViewXmlDom.WriteTo(xmlWriter);
												xmlWriter.Flush();
												this.XmlDefinition = stringBuilder.ToString();
												this._viewXml = listViewXmlDom;
											}
										}
									}
								}
								spreliabilityMonitor.Success(null);
							}
							else
							{
								string text2 = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: missing remote folder querystring parameter. QueryString:({0}). InplRootFolder:({1})", new object[]
								{
									(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
									SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form)
								});
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046363U), text2, null);
							}
						}
						else
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: WebPart not an XsltListViewWebPart. QueryString:({0}). InplRootFolder:({1})", new object[]
							{
								(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
								SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form)
							});
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046364U), text3, null);
						}
					}
					catch (Exception ex)
					{
						string text4 = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: Exception thrown. QueryString:({0}). InplRootFolder:({1}), e:({2})", new object[]
						{
							(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
							SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form),
							ex
						});
						spreliabilityMonitor.UnexpectedFailure(text4, null);
					}
					return;
				}
			}
			if (this.SPList is SPDocumentLibrary)
			{
				SPUserEngagement.WriteLog("RenderDocumentLibraryAttempt", null);
				Microsoft.SharePoint.Utilities.SPUtility.ForwardToMountedFolderLocationIfNecessary();
			}
		}

		// Token: 0x0601C189 RID: 115081 RVA: 0x00991AB8 File Offset: 0x0098FCB8
		internal override void ResolveQueryStringsToParameterValues()
		{
			if (this._queryStringResolved)
			{
				return;
			}
			this._queryStringResolved = true;
			if (!base.DesignMode && this.Context != null && this.Context.Request != null)
			{
				NameValueCollection queryString = this.Context.Request.QueryString;
				if ((queryString == null || !queryString.HasKeys()) && this.RenderListDataOverrideParameters == null)
				{
					this.CleanupOperations();
					if (this.AutoFire)
					{
						base.ParameterValues.Set("SelectedID", "-1");
					}
					return;
				}
				this.SetEffectiveList(SPContext.Current);
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				Dictionary<int, FilterOperation> dictionary2 = new Dictionary<int, FilterOperation>();
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				string[] array = queryString.GetValues("View");
				if (array != null)
				{
					string text5 = array[0];
					if (!this.IsForCurrentView(text5) && !this.m_hasEffectiveList)
					{
						return;
					}
					array = queryString.GetValues("selectedid");
					if (array != null)
					{
						base.ParameterValues.Set("SelectedID", array[0]);
					}
				}
				if (this.AutoFire && base.ParameterValues.GetAt("SelectedID") == null)
				{
					base.ParameterValues.Set("SelectedID", "-1");
				}
				foreach (string text6 in queryString.AllKeys)
				{
					if (!string.IsNullOrEmpty(text6))
					{
						if (text6.StartsWith(BaseXsltListWebPart.FILTERFIELDS))
						{
							int num = int.Parse(text6.Substring(BaseXsltListWebPart.FILTERFIELDSLENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num))
							{
								dictionary2[num] = new FilterOperation
								{
									IsFromQueryString = true,
									OperationType = "In",
									IsMultipleFilter = true
								};
							}
							string text7 = queryString.GetValues(text6)[0];
							if (text7 != base.NoFilterField)
							{
								dictionary[num] = text7;
							}
						}
						else if (text6.StartsWith(BaseXsltListWebPart.FILTERFIELD))
						{
							int num2 = int.Parse(text6.Substring(BaseXsltListWebPart.FILTERFIELDLENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num2))
							{
								dictionary2[num2] = new FilterOperation
								{
									IsFromQueryString = true
								};
							}
							string text8 = queryString.GetValues(text6)[0];
							if (text8 != base.NoFilterField)
							{
								dictionary[num2] = text8;
							}
						}
						else if (text6.StartsWith(BaseXsltListWebPart.FILTERVALUES))
						{
							int num3 = int.Parse(text6.Substring(BaseXsltListWebPart.FILTERVALUESLENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num3))
							{
								dictionary2[num3] = new FilterOperation
								{
									IsFromQueryString = true,
									OperationType = "In",
									IsMultipleFilter = true
								};
							}
							dictionary2[num3].FilterValue = queryString.GetValues(text6)[0];
						}
						else if (text6.StartsWith(BaseXsltListWebPart.FILTERVALUE))
						{
							int num4 = int.Parse(text6.Substring(BaseXsltListWebPart.FILTERVALUELENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num4))
							{
								dictionary2[num4] = new FilterOperation
								{
									IsFromQueryString = true
								};
							}
							dictionary2[num4].FilterValue = queryString.GetValues(text6)[0];
						}
						else if (text6.StartsWith(BaseXsltListWebPart.FILTERLOOKUPID))
						{
							int num5 = int.Parse(text6.Substring(BaseXsltListWebPart.FILTERLOOKUPIDLENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num5))
							{
								dictionary2[num5] = new FilterOperation
								{
									IsFromQueryString = true
								};
							}
							dictionary2[num5].IsFieldLookupId = queryString.GetValues(text6)[0] == "1";
						}
						else if (text6.StartsWith(BaseXsltListWebPart.FILTEROP))
						{
							int num6 = int.Parse(text6.Substring(BaseXsltListWebPart.FILTEROPLENGTH), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num6))
							{
								dictionary2[num6] = new FilterOperation
								{
									IsFromQueryString = true
								};
							}
							dictionary2[num6].OperationType = queryString.GetValues(text6)[0];
						}
						else if (text6.StartsWith("FilterData"))
						{
							int num7 = int.Parse(text6.Substring(10), CultureInfo.InvariantCulture);
							if (!dictionary2.ContainsKey(num7))
							{
								dictionary2[num7] = new FilterOperation
								{
									IsFromQueryString = true
								};
							}
							dictionary2[num7].FilterData = queryString.GetValues(text6)[0];
						}
						else if (text6.StartsWith("p_"))
						{
							array = queryString.GetValues(text6);
							dictionary3[text6] = array[0];
						}
						else if (text6.StartsWith("PageFirstRow"))
						{
							array = queryString.GetValues(text6);
							dictionary3[text6] = array[0];
						}
					}
				}
				if (this._queryStringParamers != null && base.Web != null && this._dataSource is SPDataSource)
				{
					Dictionary<string, string> selectParametersDictionary = (this._dataSource as SPDataSource).GetView().SelectParametersDictionary;
					string originalString = SPAlternateUrl.ContextUri.OriginalString;
					foreach (Parameter parameter in this._queryStringParamers)
					{
						base.Web.Request.SetVar(originalString, parameter.Name, selectParametersDictionary[parameter.Name]);
					}
				}
				array = queryString.GetValues("ViewCount");
				if (array != null)
				{
					this._viewCount = Convert.ToInt32(array[0], CultureInfo.InvariantCulture);
				}
				string text9 = string.Empty;
				array = queryString.GetValues("PageUrl");
				if (array != null)
				{
					text9 = array[0];
				}
				else
				{
					array = queryString.GetValues("ListViewPageUrl");
					if (array != null)
					{
						text9 = SPEncode.UrlDecodeAsUrl(array[0]);
					}
				}
				if (!string.IsNullOrEmpty(text9) && !SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, text9))
				{
					text9 = string.Empty;
				}
				if (!string.IsNullOrEmpty(text9))
				{
					this._pagePath = Utility.CanonicalizeFullOrRelativeUrl(text9, false);
				}
				if (base.Web != null)
				{
					string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
					if (queryString.GetValues("PagedPrev") != null)
					{
						base.Web.Request.SetVar(originalString2, "PagedPrev", "TRUE");
						if (this.SPList != null && this.SPList.HasExternalDataSource)
						{
							dictionary3["PagedPrev"] = "TRUE";
						}
					}
					if (queryString.GetValues("Paged") != null)
					{
						string[] values = queryString.GetValues("Paged");
						if (values.Length > 0 && (values[0] == "Prev" || values[0] == "Next"))
						{
							base.Web.Request.SetVar(originalString2, "Paged", values[0]);
						}
						else
						{
							base.Web.Request.SetVar(originalString2, "Paged", "TRUE");
						}
					}
					string text10 = "FilterName";
					if (queryString.GetValues(text10) != null)
					{
						array = queryString.GetValues(text10);
						base.Web.Request.SetVar(originalString2, text10, array[0]);
					}
					text10 = "FilterMultiValue";
					if (queryString.GetValues(text10) != null)
					{
						array = queryString.GetValues(text10);
						base.Web.Request.SetVar(originalString2, text10, array[0]);
					}
				}
				array = queryString.GetValues("Paged");
				if (array != null)
				{
					text3 = array[0];
				}
				array = queryString.GetValues("PageFirstRow");
				if (array != null)
				{
					text4 = array[0];
				}
				this.CleanupOperations();
				foreach (int num8 in dictionary.Keys)
				{
					string text11 = dictionary[num8];
					if (!base.ParameterValues.Collection.Contains(text11 + DataFormWebPart.EXCLUDESUFFIX))
					{
						base.FilterOperations[text11] = dictionary2[num8];
					}
				}
				array = queryString.GetValues("SortField");
				if (array != null)
				{
					text = array[0];
				}
				array = queryString.GetValues("SortDir");
				if (array != null)
				{
					text2 = array[0];
				}
				if (!string.IsNullOrEmpty(text))
				{
					base.ParameterValues.Set("dvt_sortfield", text);
					string text12;
					if (string.IsNullOrEmpty(text2) || string.Compare(text2, "Asc", StringComparison.OrdinalIgnoreCase) == 0)
					{
						text2 = "ascending";
						text12 = BaseXsltListWebPart.ASC;
					}
					else
					{
						text2 = "descending";
						text12 = BaseXsltListWebPart.DESC;
					}
					base.ParameterValues.Set("dvt_sortdir", text2);
					base.ParameterValues.Set("dvt_sortquerystring", "");
					string originalString3 = SPAlternateUrl.ContextUri.OriginalString;
					base.Web.Request.SetVar(originalString3, "SortDir", text12);
					base.Web.Request.SetVar(originalString3, "SortField", text);
				}
				if (!string.IsNullOrEmpty(text4))
				{
					this._firstRow = text4;
				}
				if (!string.IsNullOrEmpty(text3) && dictionary3.Count > 0 && this.pageParam != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Paged");
					stringBuilder.Append("=");
					stringBuilder.Append(text3);
					foreach (string text13 in dictionary3.Keys)
					{
						stringBuilder.Append("&");
						stringBuilder.Append(HttpUtility.UrlEncode(text13));
						stringBuilder.Append("=");
						stringBuilder.Append(HttpUtility.UrlEncode(dictionary3[text13]));
					}
					this.pageParam.DefaultValue = stringBuilder.ToString();
					if (this.SPList != null && this.SPList.HasExternalDataSource && string.IsNullOrWhiteSpace(base.ParameterValues.GetAt(DataFormWebPart.DVT_STARTPOSITION)))
					{
						base.ParameterValues.Set(DataFormWebPart.DVT_STARTPOSITION, this.pageParam.DefaultValue);
						if (string.IsNullOrWhiteSpace(base.ParameterValues.GetAt(DataFormWebPart.DVT_STARTPOSITION)))
						{
							array = queryString.GetValues("PageFirstRow");
							if (array != null)
							{
								base.ParameterValues.Set(DataFormWebPart.DVT_FIRSTROW, array[0]);
							}
						}
					}
				}
				string text14 = null;
				if (this.m_hasEffectiveList)
				{
					text14 = this.m_rootFolderOverride;
				}
				if (string.IsNullOrEmpty(text14))
				{
					text14 = queryString["RootFolder"];
				}
				if (string.IsNullOrEmpty(text14))
				{
					text14 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
				}
				if (string.IsNullOrEmpty(text14) && this.RenderListDataOverrideParameters != null && this.RenderListDataOverrideParameters.RootFolder != null)
				{
					text14 = this.RenderListDataOverrideParameters.RootFolder;
				}
				if (!string.IsNullOrEmpty(text14))
				{
					base.RootFolder = text14;
					DeltaPage deltaPage = null;
					if (HttpContext.Current != null && HttpContext.Current.Handler != null && HttpContext.Current.Handler is DeltaPage)
					{
						deltaPage = HttpContext.Current.Handler as DeltaPage;
					}
					if (SPContext.Current != null && deltaPage != null && deltaPage.IsClientRender)
					{
						SPContext.Current.QueryStringRootFolderUrl = text14;
						if (base.Web != null)
						{
							base.Web.SetCtoFolderUrl(text14);
						}
					}
					base.ParameterValues.Set("RootFolder", base.RootFolder);
					if (!this._rootFolderSetByMeetingInfo)
					{
						SPDataSource spdataSource = this._dataSource as SPDataSource;
						if (spdataSource != null && spdataSource.SelectParameters["RootFolder"] != null)
						{
							spdataSource.SelectParameters["RootFolder"].DefaultValue = base.RootFolder;
						}
					}
				}
				if (!string.IsNullOrEmpty(queryString["FolderCTID"]))
				{
					base.ParameterValues.Set("FolderCTID", queryString["FolderCTID"]);
				}
				if (!string.IsNullOrEmpty(queryString["PageView"]))
				{
					base.ParameterValues.Set("PageView", queryString["PageView"]);
				}
				if (!string.IsNullOrEmpty(queryString["ShowWebPart"]))
				{
					base.ParameterValues.Set("ShowWebPart", queryString["ShowWebPart"]);
				}
				if (!string.IsNullOrEmpty(queryString["ShowInGrid"]))
				{
					base.ParameterValues.Set("ShowInGrid", queryString["ShowInGrid"]);
				}
				if (!string.IsNullOrEmpty(queryString["MembershipGroupId"]))
				{
					base.ParameterValues.Set("MembershipGroupId", queryString["MembershipGroupId"]);
				}
			}
		}

		// Token: 0x0601C18A RID: 115082 RVA: 0x00992750 File Offset: 0x00990950
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (this.CanHaveServerControls)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n                    function DoPagingCallback");
				stringBuilder.Append(this.UniqueID);
				stringBuilder.Append("(pagingInputs) {");
				stringBuilder.Append(this.Page.ClientScript.GetCallbackEventReference(this, "pagingInputs", "UpdatePaging", "0", "CallBackError", true));
				stringBuilder.Append(" } ");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(XsltListViewWebPart), "XsltListWebPartClientCallBackScript", stringBuilder.ToString());
			}
			if (this.Page != null && !this.Page.IsCallback)
			{
				this.InitGroupByStatePreservation();
			}
			if (base.Web.UIVersion == 4)
			{
				ImageLink.AddImageToPage("/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/imnhdr.gif");
			}
			else
			{
				ImageLink.AddImageToPage("/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/spcommon.png");
			}
			base.OnLoad(e);
		}

		// Token: 0x0601C18B RID: 115083 RVA: 0x00992850 File Offset: 0x00990A50
		protected bool IsForCurrentView(string strViewGuid)
		{
			if (!SPKillSwitch.IsActivated(BaseXsltListWebPart.queryStringRootFolderUrlKillSwitch, "10/24/2017", "set context queryStringRootFolder KillSwitch") && this.RenderListDataParameters != null)
			{
				return true;
			}
			Guid guid = ((this.view != null) ? this.view.ID : this.ViewID);
			Guid guid2;
			return !(guid != Guid.Empty) || !Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(strViewGuid, out guid2) || !(guid != guid2);
		}

		// Token: 0x0601C18C RID: 115084 RVA: 0x009928BC File Offset: 0x00990ABC
		private void InitGroupByStatePreservation()
		{
			this.AddScriptToBodyOnLoad("ExpDataViewGroupOnPageLoad");
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up)
			{
				string text = "expGroupSeparateQueues";
				if (this.Page.ClientScript.IsClientScriptBlockRegistered(typeof(ListViewWebPart), text))
				{
					return;
				}
				string text2 = "\r\ng_ExpGroupSeparateQueuesGlobal = true;\r\n";
				this.Page.ClientScript.RegisterClientScriptBlock(typeof(ListViewWebPart), text, text2, true);
			}
		}

		// Token: 0x0601C18D RID: 115085 RVA: 0x00992924 File Offset: 0x00990B24
		private void AddScriptToBodyOnLoad(string functionName)
		{
			string text = "onLoadCall" + functionName;
			if (base.DesignMode || this.Page == null || SPPageContentManager.IsStartupScriptRegistered(this.Page, typeof(XsltListViewWebPart), text))
			{
				return;
			}
			string text2 = string.Concat(new object[] { "\r\nif (typeof(_spBodyOnLoadFunctionNames) != \"undefined\") {\r\nif (_spBodyOnLoadFunctionNames != null) {\r\n_spBodyOnLoadFunctionNames.push(", '"', functionName, '"', ");\r\n}\r\n}" });
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(XsltListViewWebPart), text, text2);
		}

		// Token: 0x0601C18E RID: 115086 RVA: 0x009929B4 File Offset: 0x00990BB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetCallbackResult()
		{
			if (string.Compare(this.eventArgument, 0, "__paging", 0, 8, StringComparison.Ordinal) == 0)
			{
				string text = this.eventArgument.Substring(9);
				int num = text.IndexOf(';');
				if (num > 0)
				{
					string text2 = text.Substring(0, num);
					string text3 = text.Substring(num + 1);
					base.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW] = text2;
					base.ParameterValues.Collection[DataFormWebPart.DVT_STARTPOSITION] = text3;
					base.PrepareAndPerformTransform();
					return this._partContent;
				}
			}
			return base.GetCallbackResult();
		}

		// Token: 0x1700927B RID: 37499
		// (get) Token: 0x0601C18F RID: 115087 RVA: 0x00992A44 File Offset: 0x00990C44
		// (set) Token: 0x0601C190 RID: 115088 RVA: 0x00992A4C File Offset: 0x00990C4C
		internal bool HasCustomFormatter { get; set; }

		// Token: 0x0601C191 RID: 115089 RVA: 0x00992A58 File Offset: 0x00990C58
		protected override void AddDataSourceControls()
		{
			Control control = this.GetDataSource() as Control;
			if (control != null)
			{
				this.Controls.Add(control);
				SPDataSource spdataSource = control as SPDataSource;
				if (spdataSource != null)
				{
					SPDataSourceView view = spdataSource.GetView();
					if (view != null)
					{
						view.dfwp = this;
					}
				}
			}
		}

		// Token: 0x0601C192 RID: 115090 RVA: 0x00992A9C File Offset: 0x00990C9C
		internal void EnsureView()
		{
			if (this.view != null || string.IsNullOrEmpty(this.ViewGuid))
			{
				return;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					this.EnsureList();
					if (this._splist != null)
					{
						this.view = this._splist.GetView(this.ViewGuid);
						bool flag = (base.StorageKey == Guid.Empty && this.view != null) || (this.view != null && this.Page != null && this.Page.IsPostBack && base.StorageKey != this.view.ID);
						if (flag)
						{
							base.StorageKeyInternal = this.view.ID;
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}

		// Token: 0x1700927C RID: 37500
		// (get) Token: 0x0601C193 RID: 115091 RVA: 0x00992B80 File Offset: 0x00990D80
		protected override SPView ContextView
		{
			get
			{
				this.EnsureView();
				return this.view;
			}
		}

		// Token: 0x0601C194 RID: 115092 RVA: 0x00992B8E File Offset: 0x00990D8E
		protected internal override void EnsureList()
		{
			base.EnsureList();
		}

		// Token: 0x0601C195 RID: 115093 RVA: 0x00992B96 File Offset: 0x00990D96
		protected override XPathNavigator GetXPathNavigator(string viewPath)
		{
			if (this._asyncDelayed || this.GetDataSource() == null)
			{
				return base.EmptyXPathNavigator;
			}
			return this.SingleDataSource.GetXPathNavigator();
		}

		// Token: 0x1700927D RID: 37501
		// (get) Token: 0x0601C196 RID: 115094 RVA: 0x00992BBC File Offset: 0x00990DBC
		internal SingleDataSource SingleDataSource
		{
			get
			{
				if (this._singleDataSource == null)
				{
					this._singleDataSource = new SingleDataSource(this.GetDataSource());
					if (this.ListViewXmlDom != null)
					{
						XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("ViewStyle");
						if (xmlNode != null && xmlNode.Attributes["ID"] != null)
						{
							this._singleDataSource._viewStyleId = xmlNode.Attributes["ID"].Value;
						}
						xmlNode = this.ListViewXmlDom.SelectSingleNode("/View");
						if (xmlNode != null && xmlNode.Attributes["BaseViewID"] != null)
						{
							this._singleDataSource._baseViewId = xmlNode.Attributes["BaseViewID"].Value;
						}
						if (this.SPList != null)
						{
							xmlNode = this.ListViewXmlDom.SelectSingleNode("RowLimit");
							if (xmlNode != null && xmlNode.FirstChild != null)
							{
								this._singleDataSource._rowLimit = xmlNode.FirstChild.Value;
							}
							List<Pair> list = new List<Pair>();
							XmlNode xmlNode2 = this.ListViewXmlDom.SelectSingleNode("Aggregations[not(@Value='Off')]");
							if (xmlNode2 != null)
							{
								XmlNodeList xmlNodeList = xmlNode2.SelectNodes("FieldRef");
								foreach (object obj in xmlNodeList)
								{
									XmlNode xmlNode3 = (XmlNode)obj;
									XmlAttribute xmlAttribute = xmlNode3.Attributes["Name"];
									XmlAttribute xmlAttribute2 = xmlNode3.Attributes["Type"];
									if (xmlAttribute != null && xmlAttribute2 != null && !string.IsNullOrEmpty(xmlAttribute.Value))
									{
										list.Add(new Pair(xmlAttribute.Value, xmlAttribute2.Value));
									}
								}
								this._singleDataSource._aggregateString = xmlNode2.OuterXml;
							}
							if (list.Count > 0)
							{
								this._singleDataSource._aggregateList = list;
							}
							XmlNodeList xmlNodeList2 = this.ListViewXmlDom.SelectNodes("Query/GroupBy/FieldRef");
							if (xmlNodeList2.Count > 0)
							{
								XmlNode xmlNode4 = xmlNodeList2[0];
								if (xmlNode4 != null && xmlNode4.Attributes["Name"] != null)
								{
									this._singleDataSource._groupName = xmlNode4.Attributes["Name"].Value;
								}
								if (xmlNodeList2.Count > 1)
								{
									xmlNode4 = xmlNodeList2[1];
									if (xmlNode4 != null && xmlNode4.Attributes["Name"] != null)
									{
										this._singleDataSource._groupName2 = xmlNode4.Attributes["Name"].Value;
									}
								}
							}
							else if (!string.IsNullOrEmpty(this.GroupName))
							{
								this._singleDataSource._groupName = this.GroupName;
							}
							this._singleDataSource._xslLvwp = this;
							this._singleDataSource._templateType = Convert.ToInt32(this.SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
						}
					}
				}
				return this._singleDataSource;
			}
		}

		// Token: 0x0601C197 RID: 115095 RVA: 0x00992EB8 File Offset: 0x009910B8
		internal override void EnsureChildControlForPostBack()
		{
		}

		// Token: 0x0601C198 RID: 115096 RVA: 0x00992EBC File Offset: 0x009910BC
		private string VersionedGlobalXslKey(int compatLevel)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}${1}", new object[] { "Global$Xsl", compatLevel });
		}

		// Token: 0x0601C199 RID: 115097 RVA: 0x00992EF4 File Offset: 0x009910F4
		private string GhostedViewHashKey()
		{
			int num = ((this.SPList != null) ? this.SPList.ParentWeb.Site.CompatibilityLevel : Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel);
			if (this.view != null && !string.IsNullOrEmpty(this.view.XslLink) && this.view.CanHaveServerControl)
			{
				this.CanHaveServerControls = true;
				return this.VersionedGlobalXslKey(num) + this.view.XslLink;
			}
			if (this.view != null && !string.IsNullOrEmpty(this.view.Xsl) && this.SPList != null)
			{
				return this.VersionedGlobalXslKey(num) + this.SPList.TemplateFeatureId.ToString() + this.view.BaseViewID;
			}
			if (this.view != null && !string.IsNullOrEmpty(this.view.XslLink))
			{
				return this.VersionedGlobalXslKey(num) + this.view.XslLink;
			}
			return this.VersionedGlobalXslKey(num) + this.defaultXSLName;
		}

		// Token: 0x0601C19A RID: 115098 RVA: 0x00993008 File Offset: 0x00991208
		private string VersionedXslFileName(string xslFileName, int compatLevel)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[] { xslFileName, compatLevel });
		}

		// Token: 0x0601C19B RID: 115099 RVA: 0x00993039 File Offset: 0x00991239
		private bool IsMainGhostedHashKey(string hashKey)
		{
			return hashKey.Equals(this.VersionedGlobalXslKey(Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel) + "main.xslDfwpXslFilesHashCache", StringComparison.Ordinal);
		}

		// Token: 0x0601C19C RID: 115100 RVA: 0x00993058 File Offset: 0x00991258
		protected override object DfwpCacheRead(Storage storage, string key, bool forceSharedAppCache)
		{
			if (!this.IsGhosted || storage != Storage.Shared || this.view == null)
			{
				return base.DfwpCacheRead(storage, key, forceSharedAppCache);
			}
			string text = this.GhostedViewHashKey() + key;
			if (this.IsMainGhostedHashKey(text))
			{
				return BaseXsltListWebPart.c_globalXsltCompiledObject;
			}
			return HttpContext.Current.Cache.Get(text);
		}

		// Token: 0x0601C19D RID: 115101 RVA: 0x009930B0 File Offset: 0x009912B0
		protected override void DfwpCacheWrite(Storage storage, string key, bool forceSharedAppCache, object value, int timeoutSecs)
		{
			if (!this.IsGhosted || storage != Storage.Shared || this.view == null)
			{
				base.DfwpCacheWrite(storage, key, forceSharedAppCache, value, timeoutSecs);
				return;
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)timeoutSecs);
			DateTime cacheExpirationDateTime = base.GetCacheExpirationDateTime(timeSpan);
			string text = this.GhostedViewHashKey() + key;
			if (this.IsMainGhostedHashKey(text))
			{
				BaseXsltListWebPart.c_globalXsltCompiledObject = value;
				return;
			}
			HttpContext.Current.Cache.Insert(text, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
		}

		// Token: 0x0601C19E RID: 115102 RVA: 0x00993127 File Offset: 0x00991327
		internal override string GetXSLLinkKey(string xslLink)
		{
			if (this.SingleDataSource == null || (this.IsGhosted && this.view != null))
			{
				return base.GetXSLLinkKey(xslLink);
			}
			return this.ComputeBaseXslHashKey(base.GetXSLLinkKey(xslLink));
		}

		// Token: 0x1700927E RID: 37502
		// (get) Token: 0x0601C19F RID: 115103 RVA: 0x00993156 File Offset: 0x00991356
		public virtual WebPartContextualInfo WebPartContextualInfo
		{
			get
			{
				return ListViewWebPart.GetListViewWebPartContextualInfo(this, this.SPList, this.view, this.ToolbarControl == null);
			}
		}

		// Token: 0x1700927F RID: 37503
		// (get) Token: 0x0601C1A0 RID: 115104 RVA: 0x00993173 File Offset: 0x00991373
		public bool TracksChanges
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x0601C1A1 RID: 115105 RVA: 0x00993176 File Offset: 0x00991376
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void BeginLoad()
		{
		}

		// Token: 0x0601C1A2 RID: 115106 RVA: 0x00993178 File Offset: 0x00991378
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void BeginSave()
		{
			if (this.SPList != null)
			{
				if (this.Title == this.SPList.Title)
				{
					this.Title = string.Empty;
				}
				if (this.Description == this.SPList.Description)
				{
					this.Description = string.Empty;
				}
				if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.TitleUrl, this.SPList.DefaultViewUrl))
				{
					this.TitleUrl = string.Empty;
				}
			}
		}

		// Token: 0x0601C1A3 RID: 115107 RVA: 0x009931F6 File Offset: 0x009913F6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void EndLoad()
		{
		}

		// Token: 0x0601C1A4 RID: 115108 RVA: 0x009931F8 File Offset: 0x009913F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void EndSave()
		{
			if (this.SPList != null)
			{
				if (string.IsNullOrEmpty(this.Title))
				{
					this.Title = this.SPList.Title;
				}
				if (string.IsNullOrEmpty(this.Description))
				{
					this.Description = this.SPList.Description;
				}
				if (string.IsNullOrEmpty(this.TitleUrl))
				{
					this.TitleUrl = this.SPList.DefaultViewUrl;
				}
			}
		}

		// Token: 0x040176E9 RID: 95977
		private const string SELECTEDID = "SelectedID";

		// Token: 0x040176EA RID: 95978
		internal const string FILTERDATA = "FilterData";

		// Token: 0x040176EB RID: 95979
		internal const int FILTERDATALENGTH = 10;

		// Token: 0x040176EC RID: 95980
		private const string GlobalXslKey = "Global$Xsl";

		// Token: 0x040176ED RID: 95981
		internal bool ecbmode;

		// Token: 0x040176EE RID: 95982
		internal bool expandForClient;

		// Token: 0x040176EF RID: 95983
		private string _baseXsltHashKey;

		// Token: 0x040176F0 RID: 95984
		private bool _hasCustomizedXsl;

		// Token: 0x040176F1 RID: 95985
		protected string _jsLink;

		// Token: 0x040176F2 RID: 95986
		private string _ghostedXslLink;

		// Token: 0x040176F3 RID: 95987
		private string _ghostedXsl;

		// Token: 0x040176F4 RID: 95988
		private ViewToolBar m_toolbar;

		// Token: 0x040176F5 RID: 95989
		private bool useSchemaXmlToolbar;

		// Token: 0x040176F6 RID: 95990
		private bool useSchemaXmlToolbarInitialized;

		// Token: 0x040176F7 RID: 95991
		private bool autoMode;

		// Token: 0x040176F8 RID: 95992
		private string _cssStyleSheet;

		// Token: 0x040176F9 RID: 95993
		private string _xslFileName;

		// Token: 0x040176FA RID: 95994
		protected string defaultXSLName = string.Empty;

		// Token: 0x040176FB RID: 95995
		private string viewguid;

		// Token: 0x040176FC RID: 95996
		internal ViewType viewType = ViewType.Html;

		// Token: 0x040176FD RID: 95997
		protected int _viewCount = int.MinValue;

		// Token: 0x040176FE RID: 95998
		internal string _firstRow;

		// Token: 0x040176FF RID: 95999
		internal int _pageFirstRow;

		// Token: 0x04017700 RID: 96000
		internal bool _rootFolderSetByMeetingInfo;

		// Token: 0x04017701 RID: 96001
		internal static readonly string FILTERFIELD = "FilterField";

		// Token: 0x04017702 RID: 96002
		internal static readonly int FILTERFIELDLENGTH = BaseXsltListWebPart.FILTERFIELD.Length;

		// Token: 0x04017703 RID: 96003
		internal static readonly string FILTERFIELDS = "FilterFields";

		// Token: 0x04017704 RID: 96004
		internal static readonly int FILTERFIELDSLENGTH = BaseXsltListWebPart.FILTERFIELDS.Length;

		// Token: 0x04017705 RID: 96005
		internal static readonly string FILTERVALUE = "FilterValue";

		// Token: 0x04017706 RID: 96006
		internal static readonly int FILTERVALUELENGTH = BaseXsltListWebPart.FILTERVALUE.Length;

		// Token: 0x04017707 RID: 96007
		internal static readonly string FILTERVALUES = "FilterValues";

		// Token: 0x04017708 RID: 96008
		internal static readonly int FILTERVALUESLENGTH = BaseXsltListWebPart.FILTERVALUES.Length;

		// Token: 0x04017709 RID: 96009
		internal static readonly string FILTERLOOKUPID = "FilterLookupId";

		// Token: 0x0401770A RID: 96010
		internal static readonly int FILTERLOOKUPIDLENGTH = BaseXsltListWebPart.FILTERLOOKUPID.Length;

		// Token: 0x0401770B RID: 96011
		internal static readonly string FILTEROP = "FilterOp";

		// Token: 0x0401770C RID: 96012
		internal static readonly int FILTEROPLENGTH = BaseXsltListWebPart.FILTEROP.Length;

		// Token: 0x0401770D RID: 96013
		internal static readonly string XslOneString = "1";

		// Token: 0x0401770E RID: 96014
		internal static readonly string XslZeroString = "0";

		// Token: 0x0401770F RID: 96015
		internal static readonly string SORTFIELD = "SortField";

		// Token: 0x04017710 RID: 96016
		internal static readonly string SORTDIR = "SortDir";

		// Token: 0x04017711 RID: 96017
		internal static readonly string ASCENDING = "ascending";

		// Token: 0x04017712 RID: 96018
		internal static readonly string ASC = "Asc";

		// Token: 0x04017713 RID: 96019
		internal static readonly string DESCENDING = "descending";

		// Token: 0x04017714 RID: 96020
		internal static readonly string DESC = "Desc";

		// Token: 0x04017715 RID: 96021
		internal List<QueryStringParameter> _queryStringParamers;

		// Token: 0x04017716 RID: 96022
		private bool? autoFire;

		// Token: 0x04017717 RID: 96023
		internal SPWeb m_realWeb;

		// Token: 0x04017718 RID: 96024
		internal Guid realViewID = Guid.Empty;

		// Token: 0x04017719 RID: 96025
		internal bool m_hasEffectiveList;

		// Token: 0x0401771A RID: 96026
		private bool m_effectiveListChecked;

		// Token: 0x0401771B RID: 96027
		private string m_rootFolderOverride;

		// Token: 0x0401771C RID: 96028
		private bool _queryStringResolved;

		// Token: 0x0401771D RID: 96029
		private static readonly Guid queryStringRootFolderUrlKillSwitch = new Guid("7E72DC15-3B00-4A1C-9B12-9F98929D9B9D");

		// Token: 0x0401771E RID: 96030
		internal bool hasCreateDateField;

		// Token: 0x0401771F RID: 96031
		internal SingleDataSource _singleDataSource;

		// Token: 0x04017720 RID: 96032
		private static object c_globalXsltCompiledObject = null;

		// Token: 0x02002D2B RID: 11563
		internal enum FieldFlag
		{
			// Token: 0x04017728 RID: 96040
			NORMAL,
			// Token: 0x04017729 RID: 96041
			TEXTFIELD,
			// Token: 0x0401772A RID: 96042
			DATETIMEORIGINAL,
			// Token: 0x0401772B RID: 96043
			LOOKUP
		}
	}
}
