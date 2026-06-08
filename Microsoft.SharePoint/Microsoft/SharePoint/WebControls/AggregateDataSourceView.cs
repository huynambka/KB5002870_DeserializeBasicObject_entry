using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0E RID: 11534
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AggregateDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x0601BE55 RID: 114261 RVA: 0x0097A0DF File Offset: 0x009782DF
		public AggregateDataSourceView(AggregateDataSource owner, HttpContext context)
		{
			this._owner = owner;
			this._context = context;
		}

		// Token: 0x17009174 RID: 37236
		// (get) Token: 0x0601BE56 RID: 114262 RVA: 0x0097A100 File Offset: 0x00978300
		private IDataSourceConsumer DataConsumer
		{
			get
			{
				if (this._dataConsumer == null)
				{
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.Aggregate));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.MoveToContent();
					this._dataConsumer = this.CreateMergedDataSourceFromNode(xmlTextReader);
					if (this.RowsName != null)
					{
						this._dataConsumer.ResultRoot = this.RowsName;
					}
				}
				return this._dataConsumer;
			}
		}

		// Token: 0x17009175 RID: 37237
		// (get) Token: 0x0601BE57 RID: 114263 RVA: 0x0097A160 File Offset: 0x00978360
		// (set) Token: 0x0601BE58 RID: 114264 RVA: 0x0097A177 File Offset: 0x00978377
		public bool ShowSampleData
		{
			get
			{
				return this.DataConsumer != null && this.DataConsumer.ShowSampleData;
			}
			set
			{
				if (this.DataConsumer != null)
				{
					this.DataConsumer.ShowSampleData = value;
				}
			}
		}

		// Token: 0x17009176 RID: 37238
		// (get) Token: 0x0601BE59 RID: 114265 RVA: 0x0097A18D File Offset: 0x0097838D
		private bool IsAsynchronous
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009177 RID: 37239
		// (get) Token: 0x0601BE5A RID: 114266 RVA: 0x0097A190 File Offset: 0x00978390
		// (set) Token: 0x0601BE5B RID: 114267 RVA: 0x0097A198 File Offset: 0x00978398
		public string IsSynchronous
		{
			get
			{
				return this._isSynchronous;
			}
			set
			{
				this._isSynchronous = value;
			}
		}

		// Token: 0x17009178 RID: 37240
		// (get) Token: 0x0601BE5C RID: 114268 RVA: 0x0097A1A1 File Offset: 0x009783A1
		public bool HasSeparateRoot
		{
			get
			{
				return this.SeparateRoot != null && this.SeparateRoot.ToLower(CultureInfo.InvariantCulture) == "true";
			}
		}

		// Token: 0x17009179 RID: 37241
		// (get) Token: 0x0601BE5D RID: 114269 RVA: 0x0097A1C7 File Offset: 0x009783C7
		// (set) Token: 0x0601BE5E RID: 114270 RVA: 0x0097A1CF File Offset: 0x009783CF
		public string SeparateRoot
		{
			get
			{
				return this._hasSeparateRoot;
			}
			set
			{
				this._hasSeparateRoot = value;
			}
		}

		// Token: 0x1700917A RID: 37242
		// (get) Token: 0x0601BE5F RID: 114271 RVA: 0x0097A1D8 File Offset: 0x009783D8
		// (set) Token: 0x0601BE60 RID: 114272 RVA: 0x0097A1E0 File Offset: 0x009783E0
		public string RowsName
		{
			get
			{
				return this._rowsName;
			}
			set
			{
				this._rowsName = value;
			}
		}

		// Token: 0x1700917B RID: 37243
		// (get) Token: 0x0601BE61 RID: 114273 RVA: 0x0097A1E9 File Offset: 0x009783E9
		// (set) Token: 0x0601BE62 RID: 114274 RVA: 0x0097A1F1 File Offset: 0x009783F1
		public string RootName
		{
			get
			{
				return this._rootName;
			}
			set
			{
				this._rootName = value;
			}
		}

		// Token: 0x1700917C RID: 37244
		// (get) Token: 0x0601BE63 RID: 114275 RVA: 0x0097A1FC File Offset: 0x009783FC
		// (set) Token: 0x0601BE64 RID: 114276 RVA: 0x0097A440 File Offset: 0x00978640
		public string DataSourcesString
		{
			get
			{
				if (this._dataSourcesString.Length == 0 && this.Sources.Count > 0)
				{
					IDesignerHost designerHost = null;
					if (this._owner.Page != null && this._owner.Page.Site != null)
					{
						designerHost = this._owner.Page.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
					}
					StringBuilder stringBuilder = new StringBuilder();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					foreach (object obj in this.Sources)
					{
						Control control = (Control)obj;
						string text;
						if (designerHost != null)
						{
							text = ControlPersister.PersistControl(control, designerHost);
						}
						else
						{
							text = WebControlMarkupService.GeneratePersistenceHtml(control, (this._owner.Page == null) ? string.Empty : SPAlternateUrl.GetOriginalUriFromRequest(this._owner.Page.Request).ToString(), string.Empty);
						}
						Type type = control.GetType();
						Type typeFromHandle = typeof(WebControl);
						if (type.Namespace != typeFromHandle.Namespace || type.Assembly != typeFromHandle.Assembly)
						{
							int num = text.IndexOf('<') + 1;
							int num2 = text.IndexOf(':', num);
							string text2 = text.Substring(num, num2 - num);
							string text3 = (text2 + type.Namespace + type.Assembly.FullName).ToLower(CultureInfo.InvariantCulture);
							if (!dictionary.ContainsKey(text3))
							{
								dictionary.Add(text3, null);
								stringBuilder.Append("<%@ Register TagPrefix=\"");
								stringBuilder.Append(text2);
								stringBuilder.Append("\" Namespace=\"");
								stringBuilder.Append(type.Namespace);
								stringBuilder.Append("\" Assembly=\"");
								stringBuilder.Append(type.Assembly.FullName);
								stringBuilder.Append("\" %>");
							}
						}
						stringBuilder.Append(text);
					}
					this._dataSourcesString = stringBuilder.ToString();
				}
				return this._dataSourcesString;
			}
			set
			{
				this._dataSourcesString = value;
			}
		}

		// Token: 0x1700917D RID: 37245
		// (get) Token: 0x0601BE65 RID: 114277 RVA: 0x0097A44C File Offset: 0x0097864C
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public DataSourceCollection Sources
		{
			get
			{
				if (this._sourceCollection == null)
				{
					this._sourceCollection = new DataSourceCollection();
				}
				if (this._sourceCollection.Count == 0 && this._dataSourcesString.Length > 0 && this._owner.Page != null)
				{
					if (this._owner.Page.AppRelativeVirtualPath == null)
					{
						this._owner.Page.AppRelativeVirtualPath = "~/current.aspx";
					}
					HttpContext httpContext = HttpContext.Current;
					SPWeb spweb;
					if (httpContext != null)
					{
						spweb = SPControl.GetContextWeb(httpContext);
					}
					else
					{
						SPSite spsite = new SPSite("");
						spweb = spsite.OpenWeb();
					}
					if (spweb != null)
					{
						try
						{
							EditingPageParser.VerifyControlOnSafeList(this._dataSourcesString.Trim(), null, spweb, true, false);
						}
						catch (SafeControls.UnsafeControlException ex)
						{
							ULS.SendTraceTag(539068485U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "DataSourceCollection catch exception on VerifyControlOnSafeList Exception: {0}", new object[] { ex });
						}
					}
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = this._owner.Page.ParseControl(this._dataSourcesString.Trim(), false);
					}
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						if (control2 is IDataSource)
						{
							this._sourceCollection.Add((IDataSource)control2);
						}
					}
				}
				return this._sourceCollection;
			}
		}

		// Token: 0x1700917E RID: 37246
		// (get) Token: 0x0601BE66 RID: 114278 RVA: 0x0097A5E4 File Offset: 0x009787E4
		// (set) Token: 0x0601BE67 RID: 114279 RVA: 0x0097A5EC File Offset: 0x009787EC
		public string Aggregate
		{
			get
			{
				return this._aggStr;
			}
			set
			{
				this._aggStr = value;
			}
		}

		// Token: 0x1700917F RID: 37247
		// (get) Token: 0x0601BE68 RID: 114280 RVA: 0x0097A5F5 File Offset: 0x009787F5
		internal XPathNavigator AggregateNavigator
		{
			get
			{
				if (this._navigator == null)
				{
					this._navigator = this.DataConsumer.GetXPathNavigator();
				}
				else
				{
					this._navigator.MoveToRoot();
				}
				return this._navigator;
			}
		}

		// Token: 0x0601BE69 RID: 114281 RVA: 0x0097A623 File Offset: 0x00978823
		internal XmlDocument GetAggregateXmlDocument(ResultContentType eQueryType)
		{
			if (!AggregateDataSourceView.GetAdminSettings().DataSourceControlEnabled)
			{
				throw new DataSourceControlDisabledException(WebPartPageResource.GetString("DataSourceControlDisabled"));
			}
			return this.DataConsumer.GetXMLDom(eQueryType);
		}

		// Token: 0x0601BE6A RID: 114282 RVA: 0x0097A650 File Offset: 0x00978850
		private IDataSourceConsumer CreateMergedDataSourceFromNode(XmlTextReader reader)
		{
			string localName;
			if ((localName = reader.LocalName) != null)
			{
				IDataSourceConsumer dataSourceConsumer;
				if (!(localName == "rowmerge"))
				{
					if (!(localName == "columnmerge"))
					{
						if (!(localName == "concat"))
						{
							goto IL_00EE;
						}
						if (this.IsAsynchronous)
						{
							dataSourceConsumer = new ASyncMergedDataSource(MergeType.Concat);
						}
						else
						{
							dataSourceConsumer = new SyncMergedDataSource(MergeType.Concat);
						}
					}
					else
					{
						while (reader.Read() && !reader.IsStartElement())
						{
						}
						int num = 0;
						if (reader.MoveToAttribute("id"))
						{
							num = Convert.ToInt32(reader.Value);
						}
						if (reader.MoveToAttribute("tabular") && reader.Value == "true")
						{
							dataSourceConsumer = new SingleDataSource(this.Sources[num]);
						}
						else
						{
							dataSourceConsumer = new ColumnMergedDataSource(this.Sources[num]);
						}
					}
				}
				else if (this.IsAsynchronous)
				{
					dataSourceConsumer = new ASyncMergedDataSource(MergeType.RowMerge);
				}
				else
				{
					dataSourceConsumer = new SyncMergedDataSource(MergeType.RowMerge);
				}
				if (reader.MoveToAttribute("name"))
				{
					dataSourceConsumer.SourceName = reader.Value;
				}
				if (dataSourceConsumer is MergedDataSource)
				{
					while (reader.Read())
					{
						if (reader.IsStartElement())
						{
							string name;
							if ((name = reader.Name) != null)
							{
								if (!(name == "datasource"))
								{
									if (name == "rowmerge" || name == "concat" || name == "columnmerge")
									{
										(dataSourceConsumer as MergedDataSource).AddDataSource(this.CreateMergedDataSourceFromNode(reader));
										continue;
									}
								}
								else
								{
									int num2 = 0;
									if (reader.MoveToAttribute("id"))
									{
										num2 = Convert.ToInt32(reader.Value);
									}
									SingleDataSource singleDataSource = new SingleDataSource(this.Sources[num2], this._context);
									if (reader.MoveToAttribute("name"))
									{
										singleDataSource.SourceName = reader.Value;
									}
									(dataSourceConsumer as MergedDataSource).AddDataSource(singleDataSource);
									Control control = this.Sources[num2] as Control;
									if (control != null && control.Parent == null)
									{
										this._owner.Controls.Add(control);
										continue;
									}
									continue;
								}
							}
							throw new Exception();
						}
					}
				}
				dataSourceConsumer.HasSeparateRoot = this.HasSeparateRoot;
				return dataSourceConsumer;
			}
			IL_00EE:
			throw new Exception();
		}

		// Token: 0x0601BE6B RID: 114283 RVA: 0x0097A897 File Offset: 0x00978A97
		public IEnumerable GetData(DataSourceSelectArguments arguments)
		{
			return this.Select();
		}

		// Token: 0x0601BE6C RID: 114284 RVA: 0x0097A8A0 File Offset: 0x00978AA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override IHierarchicalEnumerable Select()
		{
			return new AggregateHierarchicalEnumerable(new ArrayList(1) { this.AggregateNavigator });
		}

		// Token: 0x17009180 RID: 37248
		// (get) Token: 0x0601BE6D RID: 114285 RVA: 0x0097A8C8 File Offset: 0x00978AC8
		internal static IFormatProvider FormatProvider
		{
			get
			{
				if (AggregateDataSourceView.s_ifp == null)
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					AggregateDataSourceView.s_ifp = stringWriter.FormatProvider;
				}
				return AggregateDataSourceView.s_ifp;
			}
		}

		// Token: 0x0601BE6E RID: 114286 RVA: 0x0097A8F8 File Offset: 0x00978AF8
		internal static SPDataRetrievalServicesSettings GetAdminSettings()
		{
			SPDataRetrievalServicesSettings spdataRetrievalServicesSettings = null;
			try
			{
				HttpContext httpContext = HttpContext.Current;
				SPWeb spweb;
				if (httpContext != null)
				{
					spweb = SPControl.GetContextWeb(httpContext);
				}
				else
				{
					SPSite spsite = new SPSite("");
					spweb = spsite.OpenWeb();
				}
				spdataRetrievalServicesSettings = spweb.DataRetrievalServicesSettings;
			}
			catch
			{
				throw new SPException(string.Format(AggregateDataSourceView.FormatProvider, "Configuration Error", new object[0]));
			}
			return spdataRetrievalServicesSettings;
		}

		// Token: 0x0401756D RID: 95597
		private const string _falseStr = "false";

		// Token: 0x0401756E RID: 95598
		private static IFormatProvider s_ifp;

		// Token: 0x0401756F RID: 95599
		private HttpContext _context;

		// Token: 0x04017570 RID: 95600
		private AggregateDataSource _owner;

		// Token: 0x04017571 RID: 95601
		private IDataSourceConsumer _dataConsumer;

		// Token: 0x04017572 RID: 95602
		private XPathNavigator _navigator;

		// Token: 0x04017573 RID: 95603
		private string _aggStr;

		// Token: 0x04017574 RID: 95604
		private string _isSynchronous;

		// Token: 0x04017575 RID: 95605
		private string _hasSeparateRoot;

		// Token: 0x04017576 RID: 95606
		private string _rootName;

		// Token: 0x04017577 RID: 95607
		private string _rowsName;

		// Token: 0x04017578 RID: 95608
		private DataSourceCollection _sourceCollection;

		// Token: 0x04017579 RID: 95609
		private string _dataSourcesString = string.Empty;
	}
}
