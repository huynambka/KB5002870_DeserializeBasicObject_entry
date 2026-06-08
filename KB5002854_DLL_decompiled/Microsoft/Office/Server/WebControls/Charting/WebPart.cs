using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls.Charting;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("9f2b1aae-788e-425d-9dd3-6e9c9c7fb16e")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPart : System.Web.UI.WebControls.WebParts.WebPart, ISerializable
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ParametersConsumerConnectionPoint : ConsumerConnectionPoint
	{
		public ParametersConsumerConnectionPoint(MethodInfo callBackMethod, Type interfaceType, Type controlType, string name, string id, bool allowsMultipleConnections)
			: base(callBackMethod, interfaceType, controlType, name, id, allowsMultipleConnections)
		{
		}

		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override bool GetEnabled(Control control)
		{
			Verify.ArgumentNotNull(control, "control", 0u, ULSCat.msoulscat_mosschart);
			return ((WebPart)control).ConnectionPointEnabled;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TableConsumerConnectionPoint : ConsumerConnectionPoint
	{
		public TableConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string name, string id, bool allowsMultipleConnections)
			: base(callbackMethod, interfaceType, controlType, name, id, allowsMultipleConnections)
		{
		}
	}

	private ChartDataBindingCollection storedDataBindings = new ChartDataBindingCollection();

	private string dataBindingsString;

	private DataParameterCollection parameters = new DataParameterCollection();

	private ErrorSummary errorSummary = new ErrorSummary();

	private bool bindToDataDesignMode = true;

	private bool showDebugInfoRuntime;

	private bool showToolbar = true;

	private int realTimeInterval;

	private bool consumptionDoneOnPreRender = true;

	private ArrayList parametersProviders = new ArrayList();

	private int setParametersExecuted;

	private bool tableProviderReady;

	private string listUrl;

	private string workBookUrl;

	private ChartDataBindingCollection dataBindings
	{
		get
		{
			if (storedDataBindings == null && !string.IsNullOrEmpty(dataBindingsString))
			{
				using (StringReader input = new StringReader(dataBindingsString))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ChartDataBindingCollection));
					XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
					{
						XmlResolver = null
					});
					storedDataBindings = (ChartDataBindingCollection)xmlSerializer.Deserialize(xmlReader);
				}
				UpdateListUrlProperty(storedDataBindings);
				UpdateWorkBookUrlProperty(storedDataBindings);
				dataBindingsString = null;
			}
			return storedDataBindings;
		}
		set
		{
			dataBindingsString = null;
			storedDataBindings = value;
		}
	}

	[Browsable(false)]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[XmlElement]
	public string ListUrl
	{
		get
		{
			return listUrl;
		}
		set
		{
			listUrl = value;
		}
	}

	[Browsable(false)]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[XmlElement]
	public string WorkBookUrl
	{
		get
		{
			return workBookUrl;
		}
		set
		{
			workBookUrl = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public string DataBindingsString
	{
		get
		{
			if (storedDataBindings == null && !string.IsNullOrEmpty(dataBindingsString))
			{
				return dataBindingsString;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ChartDataBindingCollection));
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			UpdateListUrlProperty(storedDataBindings);
			UpdateWorkBookUrlProperty(storedDataBindings);
			xmlSerializer.Serialize(stringWriter, storedDataBindings);
			dataBindingsString = stringWriter.ToString();
			if (!string.IsNullOrEmpty(dataBindingsString))
			{
				storedDataBindings = null;
			}
			return dataBindingsString;
		}
		set
		{
			dataBindingsString = value;
			if (!string.IsNullOrEmpty(value))
			{
				storedDataBindings = null;
			}
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[NotifyParentProperty(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[XmlArray]
	public ChartDataBindingCollection DataBindings
	{
		get
		{
			return dataBindings;
		}
		set
		{
			dataBindings = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[NotifyParentProperty(true)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.User)]
	[XmlArray]
	public DataParameterCollection Parameters
	{
		get
		{
			return parameters;
		}
		set
		{
			parameters = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public ErrorSummary ErrorSummary => errorSummary;

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool ConnectionPointEnabled
	{
		get
		{
			object obj = ViewState["ConnectionPointEnabled"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ConnectionPointEnabled"] = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool ShowDebugInfoRuntime
	{
		get
		{
			return showDebugInfoRuntime;
		}
		set
		{
			showDebugInfoRuntime = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool BindToDataDesignMode
	{
		get
		{
			return bindToDataDesignMode;
		}
		set
		{
			bindToDataDesignMode = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public bool ShowToolbar
	{
		get
		{
			return showToolbar;
		}
		set
		{
			showToolbar = value;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.User)]
	[XmlElement]
	public int RealTimeInterval
	{
		get
		{
			return realTimeInterval;
		}
		set
		{
			realTimeInterval = value;
		}
	}

	[XmlIgnore]
	public string SiteUrl
	{
		get
		{
			if (Context != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				if (contextWeb != null)
				{
					return contextWeb.Url;
				}
			}
			return null;
		}
	}

	protected WebPart()
	{
	}

	protected WebPart(SerializationInfo info, StreamingContext context)
	{
		Verify.ArgumentNotNull(info, "info", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(context, "context", 0u, ULSCat.msoulscat_mosschart);
		ListUrl = info.GetString("listUrl");
		WorkBookUrl = info.GetString("workBookUrl");
		ID = info.GetString("ID");
		DataBindingsString = info.GetString("dataBindingsString");
		parameters = (DataParameterCollection)info.GetValue("parameters", typeof(DataParameterCollection));
		bindToDataDesignMode = info.GetBoolean("bindToDataDesignMode");
		showDebugInfoRuntime = info.GetBoolean("showDebugInfoRuntime");
		showToolbar = info.GetBoolean("showToolbar");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		Verify.ArgumentNotNull(info, "info", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(context, "context", 0u, ULSCat.msoulscat_mosschart);
		info.AddValue("listUrl", ListUrl);
		info.AddValue("workBookUrl", WorkBookUrl);
		info.AddValue("ID", ID);
		info.AddValue("dataBindingsString", DataBindingsString);
		info.AddValue("parameters", parameters);
		info.AddValue("bindToDataDesignMode", bindToDataDesignMode);
		info.AddValue("showDebugInfoRuntime", showDebugInfoRuntime);
		info.AddValue("showToolbar", showToolbar);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			RefreshDataBindings();
			if (AreProvidersReady() || !ShouldBindData())
			{
				OnProvidersReady();
				consumptionDoneOnPreRender = true;
			}
			else
			{
				consumptionDoneOnPreRender = false;
			}
			base.OnPreRender(e);
		}
		catch (Exception exception)
		{
			errorSummary.AddException(exception);
		}
	}

	protected abstract Microsoft.Office.Server.Internal.Charting.Data.DataBinding CreateDataBinding();

	private void RefreshDataBindings()
	{
		Microsoft.Office.Server.Internal.Charting.Data.DataBinding webPartTableDataBinding = dataBindings.GetWebPartTableDataBinding();
		if (webPartTableDataBinding != null && ((DataSourceWebPartTable)webPartTableDataBinding.DataSource).Provider == null)
		{
			dataBindings.Remove(webPartTableDataBinding);
			SetPersonalizationDirty();
		}
	}

	protected bool IsDesignMode()
	{
		if (base.WebPartManager != null)
		{
			return base.WebPartManager.DisplayMode.AllowPageDesign;
		}
		return true;
	}

	protected bool ShouldBindData()
	{
		if (IsDesignMode())
		{
			return BindToDataDesignMode;
		}
		return true;
	}

	protected bool ShouldShowDebugInfo()
	{
		if (!IsDesignMode())
		{
			return ShowDebugInfoRuntime;
		}
		return true;
	}

	public void UpdateListUrlProperty(ChartDataBindingCollection dataBindings)
	{
		if (dataBindings == null)
		{
			return;
		}
		Microsoft.Office.Server.Internal.Charting.Data.DataBinding webListDataBinding = dataBindings.GetWebListDataBinding();
		if (webListDataBinding != null)
		{
			if (string.IsNullOrEmpty(listUrl))
			{
				listUrl = ((DataSourceWebList)webListDataBinding.DataSource).ListUrl;
			}
			else
			{
				((DataSourceWebList)webListDataBinding.DataSource).ListUrl = listUrl;
			}
		}
	}

	public void UpdateWorkBookUrlProperty(ChartDataBindingCollection dataBindingCollection)
	{
		if (dataBindingCollection == null)
		{
			return;
		}
		Microsoft.Office.Server.Internal.Charting.Data.DataBinding excelServiceDataBinding = dataBindingCollection.GetExcelServiceDataBinding();
		if (excelServiceDataBinding != null)
		{
			if (string.IsNullOrEmpty(workBookUrl))
			{
				workBookUrl = ((DataSourceExcelService)excelServiceDataBinding.DataSource).WorkbookUrl;
			}
			else
			{
				((DataSourceExcelService)excelServiceDataBinding.DataSource).WorkbookUrl = workBookUrl;
			}
		}
	}

	protected virtual bool AreProvidersReady()
	{
		if (AreParameterProvidersReady())
		{
			return IsTableProviderReady();
		}
		return false;
	}

	protected abstract void OnProvidersReady();

	private PropertyDescriptorCollection GetParametersSchema()
	{
		DataParameterCollection dataParameterCollection = GetParameters();
		PropertyDescriptor[] array;
		if (dataParameterCollection == null || dataParameterCollection.Count == 0)
		{
			array = new PropertyDescriptor[1]
			{
				new ParameterDescriptor("No Parameters Provided")
			};
		}
		else
		{
			array = new PropertyDescriptor[dataParameterCollection.Count];
			int num = 0;
			foreach (DataParameter item in dataParameterCollection)
			{
				array[checked(num++)] = new ParameterDescriptor(item.Name, item.Type);
			}
		}
		return new PropertyDescriptorCollection(array);
	}

	[ConnectionConsumer("Parameters", "ParameterConsumer", typeof(ParametersConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetParametersProvider(IWebPartParameters provider)
	{
		if (provider != null)
		{
			if (parametersProviders.Count == 0)
			{
				setParametersExecuted = 0;
			}
			parametersProviders.Add(provider);
			provider.SetConsumerSchema(GetParametersSchema());
			provider.GetParametersData(GetParametersFromProvider);
		}
	}

	public void GetParametersFromProvider(IDictionary webPartParameters)
	{
		checked
		{
			setParametersExecuted++;
			SetParameters(webPartParameters);
			if (!consumptionDoneOnPreRender && AreProvidersReady())
			{
				OnProvidersReady();
			}
		}
	}

	private DataParameterCollection GetParameters()
	{
		DataParameterCollection dataParameterCollection = new DataParameterCollection();
		foreach (DataParameter parameter in Parameters)
		{
			dataParameterCollection.Add(parameter);
		}
		foreach (Microsoft.Office.Server.Internal.Charting.Data.DataBinding dataBinding in DataBindings)
		{
			foreach (DataParameter parameter2 in dataBinding.DataSource.Parameters)
			{
				dataParameterCollection.Add(parameter2);
			}
		}
		return dataParameterCollection;
	}

	protected virtual void SetParameters(IDictionary webPartParameters)
	{
		if (webPartParameters == null)
		{
			return;
		}
		DataParameterCollection dataParameterCollection = GetParameters();
		foreach (string key in webPartParameters.Keys)
		{
			DataParameter dataParameter = dataParameterCollection.FindByName(key);
			if (dataParameter != null)
			{
				dataParameter.Value = webPartParameters[key];
			}
		}
	}

	private bool AreParameterProvidersReady()
	{
		return setParametersExecuted == parametersProviders.Count;
	}

	[ConnectionConsumer("Table", "TableConsumer", typeof(TableConsumerConnectionPoint), AllowsMultipleConnections = false)]
	public void SetTableProvider(IWebPartTable provider)
	{
		Verify.ArgumentNotNull(provider, "provider", 0u, ULSCat.msoulscat_mosschart);
		Microsoft.Office.Server.Internal.Charting.Data.DataBinding dataBinding = dataBindings.GetWebPartTableDataBinding();
		if (dataBinding == null && dataBindings.Count == 0)
		{
			dataBinding = CreateDataBinding();
			DataSourceWebPartTable dataSource = new DataSourceWebPartTable();
			dataBinding.DataSource = dataSource;
			dataBindings.Add(dataBinding);
		}
		if (dataBinding != null)
		{
			((DataSourceWebPartTable)dataBinding.DataSource).Provider = provider;
			provider.GetTableData(GetTableDataFromProvider);
		}
	}

	private void GetTableDataFromProvider(ICollection collection)
	{
		Microsoft.Office.Server.Internal.Charting.Data.DataBinding webPartTableDataBinding = dataBindings.GetWebPartTableDataBinding();
		if (webPartTableDataBinding != null)
		{
			((DataSourceWebPartTable)webPartTableDataBinding.DataSource).Collection = collection;
		}
		tableProviderReady = true;
		if (!consumptionDoneOnPreRender && AreProvidersReady())
		{
			OnProvidersReady();
		}
	}

	private bool IsTableProviderReady()
	{
		if (!tableProviderReady)
		{
			return dataBindings.GetWebPartTableDataBinding() == null;
		}
		return true;
	}
}
