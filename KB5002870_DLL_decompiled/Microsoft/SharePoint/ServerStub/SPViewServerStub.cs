using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPView), TargetTypeId = "{2399f45d-1784-4965-9a5f-a3415790a0d0}")]
internal class SPViewServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[43]
	{
		"Aggregations", "AggregationsStatus", "BaseViewId", "ColumnWidth", "ContentTypeId", "CustomFormatter", "DefaultView", "DefaultViewForContentType", "EditorModified", "Formats",
		"Hidden", "HtmlSchemaXml", "Id", "ImageUrl", "IncludeRootFolder", "ViewJoins", "JSLink", "ListViewXml", "Method", "MobileDefaultView",
		"MobileView", "ModerationType", "OrderedView", "Paged", "PageRenderType", "PersonalView", "ViewProjectedFields", "ViewQuery", "ReadOnlyView", "RequiresClientIntegration",
		"RowLimit", "Scope", "ServerRelativePath", "ServerRelativeUrl", "StyleId", "TabularView", "Threaded", "Title", "Toolbar", "ToolbarTemplateName",
		"ViewType", "ViewData", "VisualizationInfo"
	};

	private static string[] s_refProperties = new string[1] { "ViewFields" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "PageRenderType" };

	private static Guid s_targetTypeId = new Guid("{2399f45d-1784-4965-9a5f-a3415790a0d0}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPView);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.View";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetViewXml_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string viewXml_Client = DataConverter.ToString(argument, proxyContext);
		target.SetViewXml_Client(viewXml_Client);
	}

	private static string RenderAsHtml_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.RenderAsHtml();
	}

	private static void Update_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPSpotlightResult AddToSpotlight_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		return target.AddToSpotlight(num, text, num2);
	}

	private static SPSpotlightResult RemoveFromSpotlight_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.RemoveFromSpotlight(num, text);
	}

	private static void DeleteObject_MethodProxy(SPView target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetViewXml":
			isVoid = true;
			CheckBlockedMethod("SetViewXml", proxyContext);
			SetViewXml_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RenderAsHtml":
			isVoid = false;
			CheckBlockedMethod("RenderAsHtml", proxyContext);
			return RenderAsHtml_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddToSpotlight":
			isVoid = false;
			CheckBlockedMethod("AddToSpotlight", proxyContext);
			return AddToSpotlight_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveFromSpotlight":
			isVoid = false;
			CheckBlockedMethod("RemoveFromSpotlight", proxyContext);
			return RemoveFromSpotlight_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Aggregations":
			CheckBlockedGetProperty("Aggregations", proxyContext);
			return val.Aggregations;
		case "AggregationsStatus":
			CheckBlockedGetProperty("AggregationsStatus", proxyContext);
			return val.AggregationsStatus;
		case "BaseViewId":
			CheckBlockedGetProperty("BaseViewId", proxyContext);
			return val.BaseViewID;
		case "ColumnWidth":
			CheckBlockedGetProperty("ColumnWidth", proxyContext);
			return val.ColumnWidth;
		case "ContentTypeId":
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			return val.ContentTypeId;
		case "CustomFormatter":
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			return val.CustomFormatter;
		case "DefaultView":
			CheckBlockedGetProperty("DefaultView", proxyContext);
			return val.DefaultView;
		case "DefaultViewForContentType":
			CheckBlockedGetProperty("DefaultViewForContentType", proxyContext);
			return val.DefaultViewForContentType;
		case "EditorModified":
			CheckBlockedGetProperty("EditorModified", proxyContext);
			return val.EditorModified;
		case "Formats":
			CheckBlockedGetProperty("Formats", proxyContext);
			return val.Formats;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "HtmlSchemaXml":
			CheckBlockedGetProperty("HtmlSchemaXml", proxyContext);
			return val.HtmlSchemaXml;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "IncludeRootFolder":
			CheckBlockedGetProperty("IncludeRootFolder", proxyContext);
			return val.IncludeRootFolder;
		case "ViewJoins":
			CheckBlockedGetProperty("ViewJoins", proxyContext);
			return val.Joins;
		case "JSLink":
			CheckBlockedGetProperty("JSLink", proxyContext);
			return val.JSLink;
		case "ListViewXml":
			CheckBlockedGetProperty("ListViewXml", proxyContext);
			return val.ListViewXml;
		case "Method":
			CheckBlockedGetProperty("Method", proxyContext);
			return val.Method;
		case "MobileDefaultView":
			CheckBlockedGetProperty("MobileDefaultView", proxyContext);
			return val.MobileDefaultView;
		case "MobileView":
			CheckBlockedGetProperty("MobileView", proxyContext);
			return val.MobileView;
		case "ModerationType":
			CheckBlockedGetProperty("ModerationType", proxyContext);
			return val.ModerationType;
		case "OrderedView":
			CheckBlockedGetProperty("OrderedView", proxyContext);
			return val.OrderedView;
		case "Paged":
			CheckBlockedGetProperty("Paged", proxyContext);
			return val.Paged;
		case "PageRenderType":
			CheckBlockedGetProperty("PageRenderType", proxyContext);
			return val.PageRenderType;
		case "PersonalView":
			CheckBlockedGetProperty("PersonalView", proxyContext);
			return val.PersonalView;
		case "ViewProjectedFields":
			CheckBlockedGetProperty("ViewProjectedFields", proxyContext);
			return val.ProjectedFields;
		case "ViewQuery":
			CheckBlockedGetProperty("ViewQuery", proxyContext);
			return val.Query;
		case "ReadOnlyView":
			CheckBlockedGetProperty("ReadOnlyView", proxyContext);
			return val.ReadOnlyView;
		case "RequiresClientIntegration":
			CheckBlockedGetProperty("RequiresClientIntegration", proxyContext);
			return val.RequiresClientIntegration;
		case "RowLimit":
			CheckBlockedGetProperty("RowLimit", proxyContext);
			return val.RowLimit;
		case "Scope":
			CheckBlockedGetProperty("Scope", proxyContext);
			return val.Scope;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "StyleId":
			CheckBlockedGetProperty("StyleId", proxyContext);
			return val.StyleID;
		case "TabularView":
			CheckBlockedGetProperty("TabularView", proxyContext);
			return val.TabularView;
		case "Threaded":
			CheckBlockedGetProperty("Threaded", proxyContext);
			return val.Threaded;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "Toolbar":
			CheckBlockedGetProperty("Toolbar", proxyContext);
			return val.Toolbar;
		case "ToolbarTemplateName":
			CheckBlockedGetProperty("ToolbarTemplateName", proxyContext);
			return val.ToolbarTemplateName;
		case "ViewType":
			CheckBlockedGetProperty("ViewType", proxyContext);
			return val.Type;
		case "ViewData":
			CheckBlockedGetProperty("ViewData", proxyContext);
			return val.ViewData;
		case "ViewFields":
			CheckBlockedGetProperty("ViewFields", proxyContext);
			return val.ViewFields;
		case "VisualizationInfo":
			CheckBlockedGetProperty("VisualizationInfo", proxyContext);
			return val.VisualizationInfo;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Aggregations":
			CheckBlockedSetProperty("Aggregations", proxyContext);
			val.Aggregations = DataConverter.ToString(node, proxyContext);
			break;
		case "AggregationsStatus":
			CheckBlockedSetProperty("AggregationsStatus", proxyContext);
			val.AggregationsStatus = DataConverter.ToString(node, proxyContext);
			break;
		case "ColumnWidth":
			CheckBlockedSetProperty("ColumnWidth", proxyContext);
			val.ColumnWidth = DataConverter.ToString(node, proxyContext);
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = DataConverter.GetObject<SPContentTypeId>(node, proxyContext);
			break;
		case "CustomFormatter":
			CheckBlockedSetProperty("CustomFormatter", proxyContext);
			val.CustomFormatter = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultView":
			CheckBlockedSetProperty("DefaultView", proxyContext);
			val.DefaultView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DefaultViewForContentType":
			CheckBlockedSetProperty("DefaultViewForContentType", proxyContext);
			val.DefaultViewForContentType = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EditorModified":
			CheckBlockedSetProperty("EditorModified", proxyContext);
			val.EditorModified = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Formats":
			CheckBlockedSetProperty("Formats", proxyContext);
			val.Formats = DataConverter.ToString(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IncludeRootFolder":
			CheckBlockedSetProperty("IncludeRootFolder", proxyContext);
			val.IncludeRootFolder = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ViewJoins":
			CheckBlockedSetProperty("ViewJoins", proxyContext);
			val.Joins = DataConverter.ToString(node, proxyContext);
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = DataConverter.ToString(node, proxyContext);
			break;
		case "ListViewXml":
			CheckBlockedSetProperty("ListViewXml", proxyContext);
			val.ListViewXml = DataConverter.ToString(node, proxyContext);
			break;
		case "Method":
			CheckBlockedSetProperty("Method", proxyContext);
			val.Method = DataConverter.ToString(node, proxyContext);
			break;
		case "MobileDefaultView":
			CheckBlockedSetProperty("MobileDefaultView", proxyContext);
			val.MobileDefaultView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "MobileView":
			CheckBlockedSetProperty("MobileView", proxyContext);
			val.MobileView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Paged":
			CheckBlockedSetProperty("Paged", proxyContext);
			val.Paged = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ViewProjectedFields":
			CheckBlockedSetProperty("ViewProjectedFields", proxyContext);
			val.ProjectedFields = DataConverter.ToString(node, proxyContext);
			break;
		case "ViewQuery":
			CheckBlockedSetProperty("ViewQuery", proxyContext);
			val.Query = DataConverter.ToString(node, proxyContext);
			break;
		case "RowLimit":
			CheckBlockedSetProperty("RowLimit", proxyContext);
			val.RowLimit = DataConverter.ToUInt32(node, proxyContext);
			break;
		case "Scope":
			CheckBlockedSetProperty("Scope", proxyContext);
			val.Scope = DataConverter.ToEnum<SPViewScope>(node, proxyContext);
			break;
		case "TabularView":
			CheckBlockedSetProperty("TabularView", proxyContext);
			val.TabularView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "Toolbar":
			CheckBlockedSetProperty("Toolbar", proxyContext);
			val.Toolbar = DataConverter.ToString(node, proxyContext);
			break;
		case "ViewData":
			CheckBlockedSetProperty("ViewData", proxyContext);
			val.ViewData = DataConverter.ToString(node, proxyContext);
			break;
		case "VisualizationInfo":
			CheckBlockedSetProperty("VisualizationInfo", proxyContext);
			val.VisualizationInfo = DataConverter.GetObject<SPVisualization>(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Aggregations":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Aggregations", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Aggregations, proxyContext);
			break;
		case "AggregationsStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AggregationsStatus", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AggregationsStatus, proxyContext);
			break;
		case "BaseViewId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseViewId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.BaseViewID, proxyContext);
			break;
		case "ColumnWidth":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ColumnWidth", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ColumnWidth, proxyContext);
			break;
		case "ContentTypeId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.ContentTypeId, proxyContext);
			break;
		case "CustomFormatter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomFormatter, proxyContext);
			break;
		case "DefaultView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DefaultView, proxyContext);
			break;
		case "DefaultViewForContentType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultViewForContentType", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DefaultViewForContentType, proxyContext);
			break;
		case "EditorModified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EditorModified", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EditorModified, proxyContext);
			break;
		case "Formats":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Formats", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Formats, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			break;
		case "HtmlSchemaXml":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HtmlSchemaXml", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HtmlSchemaXml, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			break;
		case "IncludeRootFolder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IncludeRootFolder", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IncludeRootFolder, proxyContext);
			break;
		case "ViewJoins":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewJoins", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Joins, proxyContext);
			break;
		case "JSLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("JSLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.JSLink, proxyContext);
			break;
		case "ListViewXml":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListViewXml", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListViewXml, proxyContext);
			break;
		case "Method":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Method", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Method, proxyContext);
			break;
		case "MobileDefaultView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MobileDefaultView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.MobileDefaultView, proxyContext);
			break;
		case "MobileView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MobileView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.MobileView, proxyContext);
			break;
		case "ModerationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ModerationType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ModerationType, proxyContext);
			break;
		case "OrderedView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OrderedView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.OrderedView, proxyContext);
			break;
		case "Paged":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Paged", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Paged, proxyContext);
			break;
		case "PageRenderType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PageRenderType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<ListPageRenderType>(writer, val.PageRenderType, proxyContext);
			break;
		case "PersonalView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PersonalView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PersonalView, proxyContext);
			break;
		case "ViewProjectedFields":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewProjectedFields", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ProjectedFields, proxyContext);
			break;
		case "ViewQuery":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewQuery", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Query, proxyContext);
			break;
		case "ReadOnlyView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadOnlyView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ReadOnlyView, proxyContext);
			break;
		case "RequiresClientIntegration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequiresClientIntegration", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.RequiresClientIntegration, proxyContext);
			break;
		case "RowLimit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RowLimit", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.RowLimit, proxyContext);
			break;
		case "Scope":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Scope", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPViewScope>(writer, val.Scope, proxyContext);
			break;
		case "ServerRelativePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			break;
		case "ServerRelativeUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			break;
		case "StyleId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StyleId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.StyleID, proxyContext);
			break;
		case "TabularView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TabularView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.TabularView, proxyContext);
			break;
		case "Threaded":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Threaded", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Threaded, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "Toolbar":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Toolbar", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Toolbar, proxyContext);
			break;
		case "ToolbarTemplateName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ToolbarTemplateName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ToolbarTemplateName, proxyContext);
			break;
		case "ViewType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Type, proxyContext);
			break;
		case "ViewData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ViewData, proxyContext);
			break;
		case "ViewFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ViewFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ViewFields, field.ObjectQuery, proxyContext);
			break;
		case "VisualizationInfo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VisualizationInfo", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPVisualization>(writer, val.VisualizationInfo, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Aggregations", proxyContext);
			writer.WriteName("Aggregations");
			proxyContext.BeginPerformanceMarker("Aggregations");
			DataConverter.WriteString(writer, val.Aggregations, proxyContext);
			proxyContext.EndPerformanceMarker("Aggregations");
			CheckBlockedGetProperty("AggregationsStatus", proxyContext);
			writer.WriteName("AggregationsStatus");
			proxyContext.BeginPerformanceMarker("AggregationsStatus");
			DataConverter.WriteString(writer, val.AggregationsStatus, proxyContext);
			proxyContext.EndPerformanceMarker("AggregationsStatus");
			CheckBlockedGetProperty("BaseViewId", proxyContext);
			writer.WriteName("BaseViewId");
			proxyContext.BeginPerformanceMarker("BaseViewId");
			DataConverter.WriteString(writer, val.BaseViewID, proxyContext);
			proxyContext.EndPerformanceMarker("BaseViewId");
			CheckBlockedGetProperty("ColumnWidth", proxyContext);
			writer.WriteName("ColumnWidth");
			proxyContext.BeginPerformanceMarker("ColumnWidth");
			DataConverter.WriteString(writer, val.ColumnWidth, proxyContext);
			proxyContext.EndPerformanceMarker("ColumnWidth");
			CheckBlockedGetProperty("ContentTypeId", proxyContext);
			writer.WriteName("ContentTypeId");
			proxyContext.BeginPerformanceMarker("ContentTypeId");
			DataConverter.WriteAsJson<SPContentTypeId>(writer, val.ContentTypeId, proxyContext);
			proxyContext.EndPerformanceMarker("ContentTypeId");
			CheckBlockedGetProperty("CustomFormatter", proxyContext);
			writer.WriteName("CustomFormatter");
			proxyContext.BeginPerformanceMarker("CustomFormatter");
			DataConverter.WriteString(writer, val.CustomFormatter, proxyContext);
			proxyContext.EndPerformanceMarker("CustomFormatter");
			CheckBlockedGetProperty("DefaultView", proxyContext);
			writer.WriteName("DefaultView");
			proxyContext.BeginPerformanceMarker("DefaultView");
			DataConverter.WriteBoolean(writer, val.DefaultView, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultView");
			CheckBlockedGetProperty("DefaultViewForContentType", proxyContext);
			writer.WriteName("DefaultViewForContentType");
			proxyContext.BeginPerformanceMarker("DefaultViewForContentType");
			DataConverter.WriteBoolean(writer, val.DefaultViewForContentType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultViewForContentType");
			CheckBlockedGetProperty("EditorModified", proxyContext);
			writer.WriteName("EditorModified");
			proxyContext.BeginPerformanceMarker("EditorModified");
			DataConverter.WriteBoolean(writer, val.EditorModified, proxyContext);
			proxyContext.EndPerformanceMarker("EditorModified");
			CheckBlockedGetProperty("Formats", proxyContext);
			writer.WriteName("Formats");
			proxyContext.BeginPerformanceMarker("Formats");
			DataConverter.WriteString(writer, val.Formats, proxyContext);
			proxyContext.EndPerformanceMarker("Formats");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("HtmlSchemaXml", proxyContext);
			writer.WriteName("HtmlSchemaXml");
			proxyContext.BeginPerformanceMarker("HtmlSchemaXml");
			DataConverter.WriteString(writer, val.HtmlSchemaXml, proxyContext);
			proxyContext.EndPerformanceMarker("HtmlSchemaXml");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("IncludeRootFolder", proxyContext);
			writer.WriteName("IncludeRootFolder");
			proxyContext.BeginPerformanceMarker("IncludeRootFolder");
			DataConverter.WriteBoolean(writer, val.IncludeRootFolder, proxyContext);
			proxyContext.EndPerformanceMarker("IncludeRootFolder");
			CheckBlockedGetProperty("ViewJoins", proxyContext);
			writer.WriteName("ViewJoins");
			proxyContext.BeginPerformanceMarker("ViewJoins");
			DataConverter.WriteString(writer, val.Joins, proxyContext);
			proxyContext.EndPerformanceMarker("ViewJoins");
			CheckBlockedGetProperty("JSLink", proxyContext);
			writer.WriteName("JSLink");
			proxyContext.BeginPerformanceMarker("JSLink");
			DataConverter.WriteString(writer, val.JSLink, proxyContext);
			proxyContext.EndPerformanceMarker("JSLink");
			CheckBlockedGetProperty("ListViewXml", proxyContext);
			writer.WriteName("ListViewXml");
			proxyContext.BeginPerformanceMarker("ListViewXml");
			DataConverter.WriteString(writer, val.ListViewXml, proxyContext);
			proxyContext.EndPerformanceMarker("ListViewXml");
			CheckBlockedGetProperty("Method", proxyContext);
			writer.WriteName("Method");
			proxyContext.BeginPerformanceMarker("Method");
			DataConverter.WriteString(writer, val.Method, proxyContext);
			proxyContext.EndPerformanceMarker("Method");
			CheckBlockedGetProperty("MobileDefaultView", proxyContext);
			writer.WriteName("MobileDefaultView");
			proxyContext.BeginPerformanceMarker("MobileDefaultView");
			DataConverter.WriteBoolean(writer, val.MobileDefaultView, proxyContext);
			proxyContext.EndPerformanceMarker("MobileDefaultView");
			CheckBlockedGetProperty("MobileView", proxyContext);
			writer.WriteName("MobileView");
			proxyContext.BeginPerformanceMarker("MobileView");
			DataConverter.WriteBoolean(writer, val.MobileView, proxyContext);
			proxyContext.EndPerformanceMarker("MobileView");
			CheckBlockedGetProperty("ModerationType", proxyContext);
			writer.WriteName("ModerationType");
			proxyContext.BeginPerformanceMarker("ModerationType");
			DataConverter.WriteString(writer, val.ModerationType, proxyContext);
			proxyContext.EndPerformanceMarker("ModerationType");
			CheckBlockedGetProperty("OrderedView", proxyContext);
			writer.WriteName("OrderedView");
			proxyContext.BeginPerformanceMarker("OrderedView");
			DataConverter.WriteBoolean(writer, val.OrderedView, proxyContext);
			proxyContext.EndPerformanceMarker("OrderedView");
			CheckBlockedGetProperty("Paged", proxyContext);
			writer.WriteName("Paged");
			proxyContext.BeginPerformanceMarker("Paged");
			DataConverter.WriteBoolean(writer, val.Paged, proxyContext);
			proxyContext.EndPerformanceMarker("Paged");
			CheckBlockedGetProperty("PersonalView", proxyContext);
			writer.WriteName("PersonalView");
			proxyContext.BeginPerformanceMarker("PersonalView");
			DataConverter.WriteBoolean(writer, val.PersonalView, proxyContext);
			proxyContext.EndPerformanceMarker("PersonalView");
			CheckBlockedGetProperty("ViewProjectedFields", proxyContext);
			writer.WriteName("ViewProjectedFields");
			proxyContext.BeginPerformanceMarker("ViewProjectedFields");
			DataConverter.WriteString(writer, val.ProjectedFields, proxyContext);
			proxyContext.EndPerformanceMarker("ViewProjectedFields");
			CheckBlockedGetProperty("ViewQuery", proxyContext);
			writer.WriteName("ViewQuery");
			proxyContext.BeginPerformanceMarker("ViewQuery");
			DataConverter.WriteString(writer, val.Query, proxyContext);
			proxyContext.EndPerformanceMarker("ViewQuery");
			CheckBlockedGetProperty("ReadOnlyView", proxyContext);
			writer.WriteName("ReadOnlyView");
			proxyContext.BeginPerformanceMarker("ReadOnlyView");
			DataConverter.WriteBoolean(writer, val.ReadOnlyView, proxyContext);
			proxyContext.EndPerformanceMarker("ReadOnlyView");
			CheckBlockedGetProperty("RequiresClientIntegration", proxyContext);
			writer.WriteName("RequiresClientIntegration");
			proxyContext.BeginPerformanceMarker("RequiresClientIntegration");
			DataConverter.WriteBoolean(writer, val.RequiresClientIntegration, proxyContext);
			proxyContext.EndPerformanceMarker("RequiresClientIntegration");
			CheckBlockedGetProperty("RowLimit", proxyContext);
			writer.WriteName("RowLimit");
			proxyContext.BeginPerformanceMarker("RowLimit");
			DataConverter.WriteUInt32(writer, val.RowLimit, proxyContext);
			proxyContext.EndPerformanceMarker("RowLimit");
			CheckBlockedGetProperty("Scope", proxyContext);
			writer.WriteName("Scope");
			proxyContext.BeginPerformanceMarker("Scope");
			DataConverter.WriteEnum<SPViewScope>(writer, val.Scope, proxyContext);
			proxyContext.EndPerformanceMarker("Scope");
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			writer.WriteName("ServerRelativePath");
			proxyContext.BeginPerformanceMarker("ServerRelativePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativePath");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("StyleId", proxyContext);
			writer.WriteName("StyleId");
			proxyContext.BeginPerformanceMarker("StyleId");
			DataConverter.WriteString(writer, val.StyleID, proxyContext);
			proxyContext.EndPerformanceMarker("StyleId");
			CheckBlockedGetProperty("TabularView", proxyContext);
			writer.WriteName("TabularView");
			proxyContext.BeginPerformanceMarker("TabularView");
			DataConverter.WriteBoolean(writer, val.TabularView, proxyContext);
			proxyContext.EndPerformanceMarker("TabularView");
			CheckBlockedGetProperty("Threaded", proxyContext);
			writer.WriteName("Threaded");
			proxyContext.BeginPerformanceMarker("Threaded");
			DataConverter.WriteBoolean(writer, val.Threaded, proxyContext);
			proxyContext.EndPerformanceMarker("Threaded");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("Toolbar", proxyContext);
			writer.WriteName("Toolbar");
			proxyContext.BeginPerformanceMarker("Toolbar");
			DataConverter.WriteString(writer, val.Toolbar, proxyContext);
			proxyContext.EndPerformanceMarker("Toolbar");
			CheckBlockedGetProperty("ToolbarTemplateName", proxyContext);
			writer.WriteName("ToolbarTemplateName");
			proxyContext.BeginPerformanceMarker("ToolbarTemplateName");
			DataConverter.WriteString(writer, val.ToolbarTemplateName, proxyContext);
			proxyContext.EndPerformanceMarker("ToolbarTemplateName");
			CheckBlockedGetProperty("ViewType", proxyContext);
			writer.WriteName("ViewType");
			proxyContext.BeginPerformanceMarker("ViewType");
			DataConverter.WriteString(writer, val.Type, proxyContext);
			proxyContext.EndPerformanceMarker("ViewType");
			CheckBlockedGetProperty("ViewData", proxyContext);
			writer.WriteName("ViewData");
			proxyContext.BeginPerformanceMarker("ViewData");
			DataConverter.WriteString(writer, val.ViewData, proxyContext);
			proxyContext.EndPerformanceMarker("ViewData");
			CheckBlockedGetProperty("VisualizationInfo", proxyContext);
			writer.WriteName("VisualizationInfo");
			proxyContext.BeginPerformanceMarker("VisualizationInfo");
			DataConverter.WriteAsJson<SPVisualization>(writer, val.VisualizationInfo, proxyContext);
			proxyContext.EndPerformanceMarker("VisualizationInfo");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static void SetViewXml_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string viewXml_Client = argument.ConvertTo<string>();
		target.SetViewXml_Client(viewXml_Client);
	}

	private static string RenderAsHtml_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.RenderAsHtml();
	}

	private static void Update_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPSpotlightResult AddToSpotlight_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = argument.ConvertTo<int>();
		return target.AddToSpotlight(num, text, num2);
	}

	private static SPSpotlightResult RemoveFromSpotlight_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return target.RemoveFromSpotlight(num, text);
	}

	private static void DeleteObject_MethodProxy(SPView target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetViewXml":
			isVoid = true;
			CheckBlockedMethod("SetViewXml", proxyContext);
			SetViewXml_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RenderAsHtml":
			isVoid = false;
			CheckBlockedMethod("RenderAsHtml", proxyContext);
			return RenderAsHtml_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddToSpotlight":
			isVoid = false;
			CheckBlockedMethod("AddToSpotlight", proxyContext);
			return AddToSpotlight_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveFromSpotlight":
			isVoid = false;
			CheckBlockedMethod("RemoveFromSpotlight", proxyContext);
			return RemoveFromSpotlight_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPView val = (SPView)((target is SPView) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Aggregations":
			CheckBlockedSetProperty("Aggregations", proxyContext);
			val.Aggregations = node.ConvertTo<string>();
			break;
		case "AggregationsStatus":
			CheckBlockedSetProperty("AggregationsStatus", proxyContext);
			val.AggregationsStatus = node.ConvertTo<string>();
			break;
		case "ColumnWidth":
			CheckBlockedSetProperty("ColumnWidth", proxyContext);
			val.ColumnWidth = node.ConvertTo<string>();
			break;
		case "ContentTypeId":
			CheckBlockedSetProperty("ContentTypeId", proxyContext);
			val.ContentTypeId = node.ConvertTo<SPContentTypeId>();
			break;
		case "CustomFormatter":
			CheckBlockedSetProperty("CustomFormatter", proxyContext);
			val.CustomFormatter = node.ConvertTo<string>();
			break;
		case "DefaultView":
			CheckBlockedSetProperty("DefaultView", proxyContext);
			val.DefaultView = node.ConvertTo<bool>();
			break;
		case "DefaultViewForContentType":
			CheckBlockedSetProperty("DefaultViewForContentType", proxyContext);
			val.DefaultViewForContentType = node.ConvertTo<bool>();
			break;
		case "EditorModified":
			CheckBlockedSetProperty("EditorModified", proxyContext);
			val.EditorModified = node.ConvertTo<bool>();
			break;
		case "Formats":
			CheckBlockedSetProperty("Formats", proxyContext);
			val.Formats = node.ConvertTo<string>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = node.ConvertTo<bool>();
			break;
		case "IncludeRootFolder":
			CheckBlockedSetProperty("IncludeRootFolder", proxyContext);
			val.IncludeRootFolder = node.ConvertTo<bool>();
			break;
		case "ViewJoins":
			CheckBlockedSetProperty("ViewJoins", proxyContext);
			val.Joins = node.ConvertTo<string>();
			break;
		case "JSLink":
			CheckBlockedSetProperty("JSLink", proxyContext);
			val.JSLink = node.ConvertTo<string>();
			break;
		case "ListViewXml":
			CheckBlockedSetProperty("ListViewXml", proxyContext);
			val.ListViewXml = node.ConvertTo<string>();
			break;
		case "Method":
			CheckBlockedSetProperty("Method", proxyContext);
			val.Method = node.ConvertTo<string>();
			break;
		case "MobileDefaultView":
			CheckBlockedSetProperty("MobileDefaultView", proxyContext);
			val.MobileDefaultView = node.ConvertTo<bool>();
			break;
		case "MobileView":
			CheckBlockedSetProperty("MobileView", proxyContext);
			val.MobileView = node.ConvertTo<bool>();
			break;
		case "Paged":
			CheckBlockedSetProperty("Paged", proxyContext);
			val.Paged = node.ConvertTo<bool>();
			break;
		case "ViewProjectedFields":
			CheckBlockedSetProperty("ViewProjectedFields", proxyContext);
			val.ProjectedFields = node.ConvertTo<string>();
			break;
		case "ViewQuery":
			CheckBlockedSetProperty("ViewQuery", proxyContext);
			val.Query = node.ConvertTo<string>();
			break;
		case "RowLimit":
			CheckBlockedSetProperty("RowLimit", proxyContext);
			val.RowLimit = node.ConvertTo<uint>();
			break;
		case "Scope":
			CheckBlockedSetProperty("Scope", proxyContext);
			val.Scope = node.ConvertTo<SPViewScope>();
			break;
		case "TabularView":
			CheckBlockedSetProperty("TabularView", proxyContext);
			val.TabularView = node.ConvertTo<bool>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "Toolbar":
			CheckBlockedSetProperty("Toolbar", proxyContext);
			val.Toolbar = node.ConvertTo<string>();
			break;
		case "ViewData":
			CheckBlockedSetProperty("ViewData", proxyContext);
			val.ViewData = node.ConvertTo<string>();
			break;
		case "VisualizationInfo":
			CheckBlockedSetProperty("VisualizationInfo", proxyContext);
			val.VisualizationInfo = node.ConvertTo<SPVisualization>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "AddToSpotlight",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddToSpotlight",
			WildcardPath = false,
			ReturnType = typeof(SPSpotlightResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "afterItemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "RemoveFromSpotlight",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RemoveFromSpotlight",
			WildcardPath = false,
			ReturnType = typeof(SPSpotlightResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "RenderAsHtml",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderAsHtml",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "SetViewXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SetViewXml_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "viewXml",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "Aggregations",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Aggregations",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AggregationsStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AggregationsStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseViewId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BaseViewID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ColumnWidth",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ColumnWidth",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeId",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentTypeId),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)default(SPContentTypeId),
			OriginalName = "ContentTypeId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomFormatter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomFormatter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DefaultView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultViewForContentType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DefaultViewForContentType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EditorModified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EditorModified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Formats",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Formats",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HtmlSchemaXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HtmlSchemaXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IncludeRootFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IncludeRootFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewJoins",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Joins",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "JSLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "JSLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListViewXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListViewXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Method",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Method",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MobileDefaultView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MobileDefaultView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MobileView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MobileView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ModerationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ModerationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OrderedView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "OrderedView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Paged",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Paged",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PageRenderType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(ListPageRenderType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(ListPageRenderType)0,
			OriginalName = "PageRenderType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PersonalView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PersonalView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewProjectedFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectedFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewQuery",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Query",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadOnlyView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnlyView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequiresClientIntegration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RequiresClientIntegration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RowLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "RowLimit",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Scope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPViewScope),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPViewScope)0,
			OriginalName = "Scope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativeUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StyleId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StyleID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TabularView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TabularView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Threaded",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Threaded",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Toolbar",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Toolbar",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ToolbarTemplateName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ToolbarTemplateName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Type",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ViewFields",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPViewFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VisualizationInfo",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVisualization),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VisualizationInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
