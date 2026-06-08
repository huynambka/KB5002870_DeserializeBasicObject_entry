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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AggregateDataSourceView : HierarchicalDataSourceView
{
	private const string _falseStr = "false";

	private static IFormatProvider s_ifp;

	private HttpContext _context;

	private AggregateDataSource _owner;

	private IDataSourceConsumer _dataConsumer;

	private XPathNavigator _navigator;

	private string _aggStr;

	private string _isSynchronous;

	private string _hasSeparateRoot;

	private string _rootName;

	private string _rowsName;

	private DataSourceCollection _sourceCollection;

	private string _dataSourcesString = string.Empty;

	private IDataSourceConsumer DataConsumer
	{
		get
		{
			if (_dataConsumer == null)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Aggregate));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				_dataConsumer = CreateMergedDataSourceFromNode(xmlTextReader);
				if (RowsName != null)
				{
					_dataConsumer.ResultRoot = RowsName;
				}
			}
			return _dataConsumer;
		}
	}

	public bool ShowSampleData
	{
		get
		{
			if (DataConsumer != null)
			{
				return DataConsumer.ShowSampleData;
			}
			return false;
		}
		set
		{
			if (DataConsumer != null)
			{
				DataConsumer.ShowSampleData = value;
			}
		}
	}

	private bool IsAsynchronous => false;

	public string IsSynchronous
	{
		get
		{
			return _isSynchronous;
		}
		set
		{
			_isSynchronous = value;
		}
	}

	public bool HasSeparateRoot
	{
		get
		{
			if (SeparateRoot != null)
			{
				return SeparateRoot.ToLower(CultureInfo.InvariantCulture) == "true";
			}
			return false;
		}
	}

	public string SeparateRoot
	{
		get
		{
			return _hasSeparateRoot;
		}
		set
		{
			_hasSeparateRoot = value;
		}
	}

	public string RowsName
	{
		get
		{
			return _rowsName;
		}
		set
		{
			_rowsName = value;
		}
	}

	public string RootName
	{
		get
		{
			return _rootName;
		}
		set
		{
			_rootName = value;
		}
	}

	public string DataSourcesString
	{
		get
		{
			if (_dataSourcesString.Length == 0 && Sources.Count > 0)
			{
				IDesignerHost designerHost = null;
				if (_owner.Page != null && _owner.Page.Site != null)
				{
					designerHost = _owner.Page.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
				}
				StringBuilder stringBuilder = new StringBuilder();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				foreach (Control source in Sources)
				{
					string text = null;
					text = ((designerHost == null) ? WebControlMarkupService.GeneratePersistenceHtml(source, (_owner.Page == null) ? string.Empty : SPAlternateUrl.GetOriginalUriFromRequest(_owner.Page.Request).ToString(), string.Empty) : ControlPersister.PersistControl(source, designerHost));
					Type type = source.GetType();
					Type typeFromHandle = typeof(WebControl);
					if (type.Namespace != typeFromHandle.Namespace || type.Assembly != typeFromHandle.Assembly)
					{
						int num = text.IndexOf('<') + 1;
						int num2 = text.IndexOf(':', num);
						string text2 = text.Substring(num, num2 - num);
						string key = (text2 + type.Namespace + type.Assembly.FullName).ToLower(CultureInfo.InvariantCulture);
						if (!dictionary.ContainsKey(key))
						{
							dictionary.Add(key, null);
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
				_dataSourcesString = stringBuilder.ToString();
				SPWeb sPWeb = null;
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					sPWeb = SPControl.GetContextWeb(current);
				}
				if (sPWeb != null)
				{
					EditingPageParser.VerifyControlOnSafeList(_dataSourcesString.Trim(), null, sPWeb, blockServerSideIncludes: true);
				}
			}
			return _dataSourcesString;
		}
		set
		{
			_dataSourcesString = value;
		}
	}

	[Browsable(false)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[WebPartStorage(Storage.None)]
	public DataSourceCollection Sources
	{
		get
		{
			if (_sourceCollection == null)
			{
				_sourceCollection = new DataSourceCollection();
			}
			if (_sourceCollection.Count == 0 && _dataSourcesString.Length > 0 && _owner.Page != null)
			{
				if (_owner.Page.AppRelativeVirtualPath == null)
				{
					_owner.Page.AppRelativeVirtualPath = "~/current.aspx";
				}
				HttpContext current = HttpContext.Current;
				SPWeb sPWeb;
				if (current != null)
				{
					sPWeb = SPControl.GetContextWeb(current);
				}
				else
				{
					SPSite sPSite = new SPSite("");
					sPWeb = sPSite.OpenWeb();
				}
				if (sPWeb != null)
				{
					try
					{
						EditingPageParser.VerifyControlOnSafeList(_dataSourcesString.Trim(), null, sPWeb, blockServerSideIncludes: true);
					}
					catch (SafeControls.UnsafeControlException ex)
					{
						ULS.SendTraceTag(539068485u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "DataSourceCollection catch exception on VerifyControlOnSafeList Exception: {0}", ex);
					}
				}
				Control control;
				using (new AllowUnsafeControlsOverride())
				{
					control = _owner.Page.ParseControl(_dataSourcesString.Trim(), ignoreParserFilter: false);
				}
				foreach (Control control2 in control.Controls)
				{
					if (control2 is IDataSource)
					{
						_sourceCollection.Add((IDataSource)control2);
					}
				}
			}
			return _sourceCollection;
		}
	}

	public string Aggregate
	{
		get
		{
			return _aggStr;
		}
		set
		{
			_aggStr = value;
		}
	}

	internal XPathNavigator AggregateNavigator
	{
		get
		{
			if (_navigator == null)
			{
				_navigator = DataConsumer.GetXPathNavigator();
			}
			else
			{
				_navigator.MoveToRoot();
			}
			return _navigator;
		}
	}

	internal static IFormatProvider FormatProvider
	{
		get
		{
			if (s_ifp == null)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				s_ifp = stringWriter.FormatProvider;
			}
			return s_ifp;
		}
	}

	public AggregateDataSourceView(AggregateDataSource owner, HttpContext context)
	{
		_owner = owner;
		_context = context;
	}

	internal XmlDocument GetAggregateXmlDocument(ResultContentType eQueryType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!GetAdminSettings().DataSourceControlEnabled)
		{
			throw new DataSourceControlDisabledException(WebPartPageResource.GetString("DataSourceControlDisabled"));
		}
		return DataConsumer.GetXMLDom(eQueryType);
	}

	private IDataSourceConsumer CreateMergedDataSourceFromNode(XmlTextReader reader)
	{
		IDataSourceConsumer dataSourceConsumer = null;
		switch (reader.LocalName)
		{
		case "rowmerge":
			dataSourceConsumer = ((!IsAsynchronous) ? ((MergedDataSource)new SyncMergedDataSource(MergeType.RowMerge)) : ((MergedDataSource)new ASyncMergedDataSource(MergeType.RowMerge)));
			break;
		case "columnmerge":
		{
			while (reader.Read() && !reader.IsStartElement())
			{
			}
			int index = 0;
			if (reader.MoveToAttribute("id"))
			{
				index = Convert.ToInt32(reader.Value);
			}
			dataSourceConsumer = ((!reader.MoveToAttribute("tabular") || !(reader.Value == "true")) ? new ColumnMergedDataSource(Sources[index]) : new SingleDataSource(Sources[index]));
			break;
		}
		case "concat":
			dataSourceConsumer = ((!IsAsynchronous) ? ((MergedDataSource)new SyncMergedDataSource(MergeType.Concat)) : ((MergedDataSource)new ASyncMergedDataSource(MergeType.Concat)));
			break;
		default:
			throw new Exception();
		}
		if (reader.MoveToAttribute("name"))
		{
			dataSourceConsumer.SourceName = reader.Value;
		}
		if (dataSourceConsumer is MergedDataSource)
		{
			while (reader.Read())
			{
				if (!reader.IsStartElement())
				{
					continue;
				}
				switch (reader.Name)
				{
				case "datasource":
				{
					int index2 = 0;
					if (reader.MoveToAttribute("id"))
					{
						index2 = Convert.ToInt32(reader.Value);
					}
					SingleDataSource singleDataSource = new SingleDataSource(Sources[index2], _context);
					if (reader.MoveToAttribute("name"))
					{
						singleDataSource.SourceName = reader.Value;
					}
					(dataSourceConsumer as MergedDataSource).AddDataSource(singleDataSource);
					if (Sources[index2] is Control { Parent: null } control)
					{
						_owner.Controls.Add(control);
					}
					break;
				}
				case "rowmerge":
				case "concat":
				case "columnmerge":
					(dataSourceConsumer as MergedDataSource).AddDataSource(CreateMergedDataSourceFromNode(reader));
					break;
				default:
					throw new Exception();
				}
			}
		}
		dataSourceConsumer.HasSeparateRoot = HasSeparateRoot;
		return dataSourceConsumer;
	}

	public IEnumerable GetData(DataSourceSelectArguments arguments)
	{
		return Select();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		ArrayList arrayList = new ArrayList(1);
		arrayList.Add(AggregateNavigator);
		return new AggregateHierarchicalEnumerable(arrayList);
	}

	internal static SPDataRetrievalServicesSettings GetAdminSettings()
	{
		SPDataRetrievalServicesSettings sPDataRetrievalServicesSettings = null;
		try
		{
			HttpContext current = HttpContext.Current;
			SPWeb sPWeb;
			if (current != null)
			{
				sPWeb = SPControl.GetContextWeb(current);
			}
			else
			{
				SPSite sPSite = new SPSite("");
				sPWeb = sPSite.OpenWeb();
			}
			return sPWeb.DataRetrievalServicesSettings;
		}
		catch
		{
			throw new SPException(string.Format(FormatProvider, "Configuration Error"));
		}
	}
}
