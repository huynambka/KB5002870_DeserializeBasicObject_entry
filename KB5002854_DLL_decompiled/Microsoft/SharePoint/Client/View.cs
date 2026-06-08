using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.View", ServerTypeId = "{2399f45d-1784-4965-9a5f-a3415790a0d0}")]
public class View : ClientObject
{
	[Remote]
	public string Aggregations
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Aggregations");
			return (string)((ClientObject)this).ObjectData.Properties["Aggregations"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Aggregations"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Aggregations", (object)value));
			}
		}
	}

	[Remote]
	public string AggregationsStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AggregationsStatus");
			return (string)((ClientObject)this).ObjectData.Properties["AggregationsStatus"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AggregationsStatus"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AggregationsStatus", (object)value));
			}
		}
	}

	[Remote]
	public string BaseViewId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BaseViewId");
			return (string)((ClientObject)this).ObjectData.Properties["BaseViewId"];
		}
	}

	[Remote]
	public string ColumnWidth
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ColumnWidth");
			return (string)((ClientObject)this).ObjectData.Properties["ColumnWidth"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ColumnWidth"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ColumnWidth", (object)value));
			}
		}
	}

	[Remote]
	public ContentTypeId ContentTypeId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ContentTypeId");
			return (ContentTypeId)((ClientObject)this).ObjectData.Properties["ContentTypeId"];
		}
		set
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value != null && value.StringValue == null)
			{
				throw ClientUtility.CreateArgumentNullException("value.StringValue");
			}
			((ClientObject)this).ObjectData.Properties["ContentTypeId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ContentTypeId", (object)value));
			}
		}
	}

	[Remote]
	public string CustomFormatter
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CustomFormatter");
			return (string)((ClientObject)this).ObjectData.Properties["CustomFormatter"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CustomFormatter"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CustomFormatter", (object)value));
			}
		}
	}

	[Remote]
	public bool DefaultView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultView");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultView"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultView", (object)value));
			}
		}
	}

	[Remote]
	public bool DefaultViewForContentType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultViewForContentType");
			return (bool)((ClientObject)this).ObjectData.Properties["DefaultViewForContentType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultViewForContentType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultViewForContentType", (object)value));
			}
		}
	}

	[Remote]
	public bool EditorModified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EditorModified");
			return (bool)((ClientObject)this).ObjectData.Properties["EditorModified"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["EditorModified"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "EditorModified", (object)value));
			}
		}
	}

	[Remote]
	public string Formats
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Formats");
			return (string)((ClientObject)this).ObjectData.Properties["Formats"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Formats"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Formats", (object)value));
			}
		}
	}

	[Remote]
	public bool Hidden
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Hidden");
			return (bool)((ClientObject)this).ObjectData.Properties["Hidden"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Hidden"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Hidden", (object)value));
			}
		}
	}

	[Remote]
	public string HtmlSchemaXml
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HtmlSchemaXml");
			return (string)((ClientObject)this).ObjectData.Properties["HtmlSchemaXml"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public string ImageUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ImageUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ImageUrl"];
		}
	}

	[Remote]
	public bool IncludeRootFolder
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IncludeRootFolder");
			return (bool)((ClientObject)this).ObjectData.Properties["IncludeRootFolder"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IncludeRootFolder"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IncludeRootFolder", (object)value));
			}
		}
	}

	[Remote]
	public string ViewJoins
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewJoins");
			return (string)((ClientObject)this).ObjectData.Properties["ViewJoins"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ViewJoins"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ViewJoins", (object)value));
			}
		}
	}

	[Remote]
	public string JSLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("JSLink");
			return (string)((ClientObject)this).ObjectData.Properties["JSLink"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["JSLink"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "JSLink", (object)value));
			}
		}
	}

	[Remote]
	public string ListViewXml
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ListViewXml");
			return (string)((ClientObject)this).ObjectData.Properties["ListViewXml"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ListViewXml"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ListViewXml", (object)value));
			}
		}
	}

	[Remote]
	public string Method
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Method");
			return (string)((ClientObject)this).ObjectData.Properties["Method"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Method"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Method", (object)value));
			}
		}
	}

	[Remote]
	public bool MobileDefaultView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MobileDefaultView");
			return (bool)((ClientObject)this).ObjectData.Properties["MobileDefaultView"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MobileDefaultView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MobileDefaultView", (object)value));
			}
		}
	}

	[Remote]
	public bool MobileView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MobileView");
			return (bool)((ClientObject)this).ObjectData.Properties["MobileView"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MobileView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MobileView", (object)value));
			}
		}
	}

	[Remote]
	public string ModerationType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ModerationType");
			return (string)((ClientObject)this).ObjectData.Properties["ModerationType"];
		}
	}

	[Remote]
	public bool OrderedView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OrderedView");
			return (bool)((ClientObject)this).ObjectData.Properties["OrderedView"];
		}
	}

	[Remote]
	public bool Paged
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Paged");
			return (bool)((ClientObject)this).ObjectData.Properties["Paged"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Paged"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Paged", (object)value));
			}
		}
	}

	[Remote]
	public ListPageRenderType PageRenderType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PageRenderType");
			return (ListPageRenderType)((ClientObject)this).ObjectData.Properties["PageRenderType"];
		}
	}

	[Remote]
	public bool PersonalView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PersonalView");
			return (bool)((ClientObject)this).ObjectData.Properties["PersonalView"];
		}
	}

	[Remote]
	public string ViewProjectedFields
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewProjectedFields");
			return (string)((ClientObject)this).ObjectData.Properties["ViewProjectedFields"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ViewProjectedFields"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ViewProjectedFields", (object)value));
			}
		}
	}

	[Remote]
	public string ViewQuery
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewQuery");
			return (string)((ClientObject)this).ObjectData.Properties["ViewQuery"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ViewQuery"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ViewQuery", (object)value));
			}
		}
	}

	[Remote]
	public bool ReadOnlyView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ReadOnlyView");
			return (bool)((ClientObject)this).ObjectData.Properties["ReadOnlyView"];
		}
	}

	[Remote]
	public bool RequiresClientIntegration
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiresClientIntegration");
			return (bool)((ClientObject)this).ObjectData.Properties["RequiresClientIntegration"];
		}
	}

	[Remote]
	public uint RowLimit
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RowLimit");
			return (uint)((ClientObject)this).ObjectData.Properties["RowLimit"];
		}
		set
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient && value > int.MaxValue)
			{
				throw ClientUtility.CreateArgumentException("value");
			}
			((ClientObject)this).ObjectData.Properties["RowLimit"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RowLimit", (object)value));
			}
		}
	}

	[Remote]
	public ViewScope Scope
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Scope");
			return (ViewScope)((ClientObject)this).ObjectData.Properties["Scope"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Scope"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Scope", (object)value));
			}
		}
	}

	[Remote]
	public ResourcePath ServerRelativePath
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativePath");
			return (ResourcePath)((ClientObject)this).ObjectData.Properties["ServerRelativePath"];
		}
	}

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ServerRelativeUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"];
		}
	}

	[Remote]
	public string StyleId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StyleId");
			return (string)((ClientObject)this).ObjectData.Properties["StyleId"];
		}
	}

	[Remote]
	public bool TabularView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TabularView");
			return (bool)((ClientObject)this).ObjectData.Properties["TabularView"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TabularView"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TabularView", (object)value));
			}
		}
	}

	[Remote]
	public bool Threaded
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Threaded");
			return (bool)((ClientObject)this).ObjectData.Properties["Threaded"];
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Title");
			return (string)((ClientObject)this).ObjectData.Properties["Title"];
		}
		set
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			if (((ClientObject)this).Context.ValidateOnClient)
			{
				if (value == null)
				{
					throw ClientUtility.CreateArgumentNullException("value");
				}
				if (value != null && value.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("value");
				}
			}
			((ClientObject)this).ObjectData.Properties["Title"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Title", (object)value));
			}
		}
	}

	[Remote]
	public string Toolbar
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Toolbar");
			return (string)((ClientObject)this).ObjectData.Properties["Toolbar"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Toolbar"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Toolbar", (object)value));
			}
		}
	}

	[Remote]
	public string ToolbarTemplateName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ToolbarTemplateName");
			return (string)((ClientObject)this).ObjectData.Properties["ToolbarTemplateName"];
		}
	}

	[Remote]
	public string ViewType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewType");
			return (string)((ClientObject)this).ObjectData.Properties["ViewType"];
		}
	}

	[Remote]
	public string ViewData
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ViewData");
			return (string)((ClientObject)this).ObjectData.Properties["ViewData"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ViewData"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ViewData", (object)value));
			}
		}
	}

	[Remote]
	public ViewFieldCollection ViewFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ViewFieldCollection viewFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ViewFields", out var value))
			{
				viewFieldCollection = (ViewFieldCollection)value;
			}
			else
			{
				viewFieldCollection = new ViewFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ViewFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ViewFields"] = viewFieldCollection;
			}
			return viewFieldCollection;
		}
	}

	[Remote]
	public Visualization VisualizationInfo
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("VisualizationInfo");
			return (Visualization)((ClientObject)this).ObjectData.Properties["VisualizationInfo"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["VisualizationInfo"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "VisualizationInfo", (object)value));
			}
		}
	}

	internal void InitFromCreationInformation(ViewCreationInformation creation)
	{
		if (creation != null)
		{
			((ClientObject)this).ObjectData.Properties["Title"] = creation.Title;
			((ClientObject)this).ObjectData.Properties["Paged"] = creation.Paged;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public View(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "Aggregations":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Aggregations"] = reader.ReadString();
			break;
		case "AggregationsStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AggregationsStatus"] = reader.ReadString();
			break;
		case "BaseViewId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BaseViewId"] = reader.ReadString();
			break;
		case "ColumnWidth":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ColumnWidth"] = reader.ReadString();
			break;
		case "ContentTypeId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ContentTypeId"] = reader.Read<ContentTypeId>();
			break;
		case "CustomFormatter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CustomFormatter"] = reader.ReadString();
			break;
		case "DefaultView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultView"] = reader.ReadBoolean();
			break;
		case "DefaultViewForContentType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultViewForContentType"] = reader.ReadBoolean();
			break;
		case "EditorModified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EditorModified"] = reader.ReadBoolean();
			break;
		case "Formats":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Formats"] = reader.ReadString();
			break;
		case "Hidden":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Hidden"] = reader.ReadBoolean();
			break;
		case "HtmlSchemaXml":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HtmlSchemaXml"] = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ImageUrl"] = reader.ReadString();
			break;
		case "IncludeRootFolder":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IncludeRootFolder"] = reader.ReadBoolean();
			break;
		case "ViewJoins":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewJoins"] = reader.ReadString();
			break;
		case "JSLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["JSLink"] = reader.ReadString();
			break;
		case "ListViewXml":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ListViewXml"] = reader.ReadString();
			break;
		case "Method":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Method"] = reader.ReadString();
			break;
		case "MobileDefaultView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MobileDefaultView"] = reader.ReadBoolean();
			break;
		case "MobileView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MobileView"] = reader.ReadBoolean();
			break;
		case "ModerationType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ModerationType"] = reader.ReadString();
			break;
		case "OrderedView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OrderedView"] = reader.ReadBoolean();
			break;
		case "Paged":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Paged"] = reader.ReadBoolean();
			break;
		case "PageRenderType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PageRenderType"] = reader.ReadEnum<ListPageRenderType>();
			break;
		case "PersonalView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PersonalView"] = reader.ReadBoolean();
			break;
		case "ViewProjectedFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewProjectedFields"] = reader.ReadString();
			break;
		case "ViewQuery":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewQuery"] = reader.ReadString();
			break;
		case "ReadOnlyView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ReadOnlyView"] = reader.ReadBoolean();
			break;
		case "RequiresClientIntegration":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiresClientIntegration"] = reader.ReadBoolean();
			break;
		case "RowLimit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RowLimit"] = reader.ReadUInt32();
			break;
		case "Scope":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Scope"] = reader.ReadEnum<ViewScope>();
			break;
		case "ServerRelativePath":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativePath"] = reader.Read<ResourcePath>();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ServerRelativeUrl"] = reader.ReadString();
			break;
		case "StyleId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StyleId"] = reader.ReadString();
			break;
		case "TabularView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TabularView"] = reader.ReadBoolean();
			break;
		case "Threaded":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Threaded"] = reader.ReadBoolean();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Title"] = reader.ReadString();
			break;
		case "Toolbar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Toolbar"] = reader.ReadString();
			break;
		case "ToolbarTemplateName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ToolbarTemplateName"] = reader.ReadString();
			break;
		case "ViewType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewType"] = reader.ReadString();
			break;
		case "ViewData":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ViewData"] = reader.ReadString();
			break;
		case "ViewFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ViewFields", (object)ViewFields, reader);
			((ClientObject)ViewFields).FromJson(reader);
			break;
		case "VisualizationInfo":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VisualizationInfo"] = reader.Read<Visualization>();
			break;
		}
		return flag;
	}

	[Remote]
	public ClientResult<string> RenderAsHtml()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RenderAsHtml", (object[])null);
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Update", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
