using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFolder), TargetTypeId = "{dbe8175a-505d-4eff-bec4-6c809709808b}")]
internal class SPFolderServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[13]
	{
		"ContentTypeOrder", "Exists", "IsWOPIEnabled", "ItemCount", "Name", "ProgID", "ServerRelativePath", "ServerRelativeUrl", "TimeCreated", "TimeLastModified",
		"UniqueContentTypeOrder", "UniqueId", "WelcomePage"
	};

	private static string[] s_refProperties = new string[7] { "Activities", "Files", "ListItemAllFields", "ParentFolder", "Properties", "StorageMetrics", "Folders" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[3] { "ContentTypeOrder", "ServerRelativePath", "UniqueContentTypeOrder" };

	private static Guid s_targetTypeId = new Guid("{dbe8175a-505d-4eff-bec4-6c809709808b}");

	private static string[] s_keyProperties = new string[1] { "ServerRelativeUrl" };

	protected override Type TargetType => typeof(SPFolder);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Folder";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPChangeCollection GetListItemChanges_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetListItemChanges(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetChanges(val);
	}

	private static void Update_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void MoveTo_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.MoveTo_Client(text);
	}

	private static void MoveToUsingPath_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		target.MoveTo(val);
	}

	private static void AddSubFolder_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.AddSubFolder(text);
	}

	private static void AddSubFolderUsingPath_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		target.AddSubFolder(val);
	}

	private static void DeleteObject_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPFolder target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetListItemChanges":
			isVoid = false;
			CheckBlockedMethod("GetListItemChanges", proxyContext);
			return GetListItemChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveTo":
			isVoid = true;
			CheckBlockedMethod("MoveTo", proxyContext);
			MoveTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveToUsingPath":
			isVoid = true;
			CheckBlockedMethod("MoveToUsingPath", proxyContext);
			MoveToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddSubFolder":
			isVoid = true;
			CheckBlockedMethod("AddSubFolder", proxyContext);
			AddSubFolder_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddSubFolderUsingPath":
			isVoid = true;
			CheckBlockedMethod("AddSubFolderUsingPath", proxyContext);
			AddSubFolderUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Activities":
			CheckBlockedGetProperty("Activities", proxyContext);
			return val.Activities;
		case "ContentTypeOrder":
			CheckBlockedGetProperty("ContentTypeOrder", proxyContext);
			return val.ContentTypeOrder_Client;
		case "Exists":
			CheckBlockedGetProperty("Exists", proxyContext);
			return val.Exists;
		case "Files":
			CheckBlockedGetProperty("Files", proxyContext);
			return val.Files;
		case "IsWOPIEnabled":
			CheckBlockedGetProperty("IsWOPIEnabled", proxyContext);
			return val.IsWOPIEnabled;
		case "ListItemAllFields":
			CheckBlockedGetProperty("ListItemAllFields", proxyContext);
			return val.Item;
		case "ItemCount":
			CheckBlockedGetProperty("ItemCount", proxyContext);
			return val.ItemCount;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "ParentFolder":
			CheckBlockedGetProperty("ParentFolder", proxyContext);
			return val.ParentFolder;
		case "ProgID":
			CheckBlockedGetProperty("ProgID", proxyContext);
			return val.ProgID;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return val.Properties_Client;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "StorageMetrics":
			CheckBlockedGetProperty("StorageMetrics", proxyContext);
			return val.StorageMetrics;
		case "Folders":
			CheckBlockedGetProperty("Folders", proxyContext);
			return val.SubFolders;
		case "TimeCreated":
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			return val.TimeCreated;
		case "TimeLastModified":
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			return val.TimeLastModified;
		case "UniqueContentTypeOrder":
			CheckBlockedGetProperty("UniqueContentTypeOrder", proxyContext);
			return val.UniqueContentTypeOrder_Client;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId;
		case "WelcomePage":
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			return val.WelcomePage;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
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
		case "UniqueContentTypeOrder":
			CheckBlockedSetProperty("UniqueContentTypeOrder", proxyContext);
			val.UniqueContentTypeOrder_Client = DataConverter.ToList<SPContentTypeId>(node, proxyContext);
			break;
		case "WelcomePage":
			CheckBlockedSetProperty("WelcomePage", proxyContext);
			val.WelcomePage = DataConverter.ToString(node, proxyContext);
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
		bool flag = false;
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Activities":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Activities", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Activities, field.ObjectQuery, proxyContext);
			break;
		case "ContentTypeOrder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypeOrder", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.ContentTypeOrder_Client, proxyContext);
			break;
		case "Exists":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Exists", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Exists, proxyContext);
			break;
		case "Files":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Files", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Files, field.ObjectQuery, proxyContext);
			break;
		case "IsWOPIEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsWOPIEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsWOPIEnabled, proxyContext);
			break;
		case "ListItemAllFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListItemAllFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Item, field.ObjectQuery, proxyContext);
			break;
		case "ItemCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemCount, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "ParentFolder":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentFolder", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ParentFolder, field.ObjectQuery, proxyContext);
			break;
		case "ProgID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProgID", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ProgID, proxyContext);
			break;
		case "Properties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Properties_Client, field.ObjectQuery, proxyContext);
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
		case "StorageMetrics":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StorageMetrics", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.StorageMetrics, field.ObjectQuery, proxyContext);
			break;
		case "Folders":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Folders", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SubFolders, field.ObjectQuery, proxyContext);
			break;
		case "TimeCreated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.TimeCreated, proxyContext);
			break;
		case "TimeLastModified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.TimeLastModified, proxyContext);
			break;
		case "UniqueContentTypeOrder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniqueContentTypeOrder", proxyContext);
			flag = true;
			DataConverter.WriteList(writer, val.UniqueContentTypeOrder_Client, proxyContext);
			break;
		case "UniqueId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniqueId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			break;
		case "WelcomePage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WelcomePage, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Exists", proxyContext);
			writer.WriteName("Exists");
			proxyContext.BeginPerformanceMarker("Exists");
			DataConverter.WriteBoolean(writer, val.Exists, proxyContext);
			proxyContext.EndPerformanceMarker("Exists");
			CheckBlockedGetProperty("IsWOPIEnabled", proxyContext);
			writer.WriteName("IsWOPIEnabled");
			proxyContext.BeginPerformanceMarker("IsWOPIEnabled");
			DataConverter.WriteBoolean(writer, val.IsWOPIEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("IsWOPIEnabled");
			CheckBlockedGetProperty("ItemCount", proxyContext);
			writer.WriteName("ItemCount");
			proxyContext.BeginPerformanceMarker("ItemCount");
			DataConverter.WriteInt32(writer, val.ItemCount, proxyContext);
			proxyContext.EndPerformanceMarker("ItemCount");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("ProgID", proxyContext);
			writer.WriteName("ProgID");
			proxyContext.BeginPerformanceMarker("ProgID");
			DataConverter.WriteString(writer, val.ProgID, proxyContext);
			proxyContext.EndPerformanceMarker("ProgID");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			writer.WriteName("TimeCreated");
			proxyContext.BeginPerformanceMarker("TimeCreated");
			DataConverter.WriteDateTime(writer, val.TimeCreated, proxyContext);
			proxyContext.EndPerformanceMarker("TimeCreated");
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			writer.WriteName("TimeLastModified");
			proxyContext.BeginPerformanceMarker("TimeLastModified");
			DataConverter.WriteDateTime(writer, val.TimeLastModified, proxyContext);
			proxyContext.EndPerformanceMarker("TimeLastModified");
			CheckBlockedGetProperty("UniqueId", proxyContext);
			writer.WriteName("UniqueId");
			proxyContext.BeginPerformanceMarker("UniqueId");
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			proxyContext.EndPerformanceMarker("UniqueId");
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			writer.WriteName("WelcomePage");
			proxyContext.BeginPerformanceMarker("WelcomePage");
			DataConverter.WriteString(writer, val.WelcomePage, proxyContext);
			proxyContext.EndPerformanceMarker("WelcomePage");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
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

	protected override void OnQuerying(object target, ClientQuery query, ClientQuery childItemQuery)
	{
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val != null)
		{
			val.OnQuerying(query, childItemQuery);
		}
	}

	protected override void OnRESTfulQuerying(object target, RESTfulQuery query)
	{
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val != null)
		{
			val.OnRESTfulQuerying(query);
		}
	}

	private static SPChangeCollection GetListItemChanges_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetListItemChanges(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetChanges(val);
	}

	private static void Update_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void MoveTo_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.MoveTo_Client(text);
	}

	private static void MoveToUsingPath_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		target.MoveTo(val);
	}

	private static void AddSubFolder_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.AddSubFolder(text);
	}

	private static void AddSubFolderUsingPath_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		target.AddSubFolder(val);
	}

	private static void DeleteObject_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPFolder target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetListItemChanges":
			isVoid = false;
			CheckBlockedMethod("GetListItemChanges", proxyContext);
			return GetListItemChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveTo":
			isVoid = true;
			CheckBlockedMethod("MoveTo", proxyContext);
			MoveTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveToUsingPath":
			isVoid = true;
			CheckBlockedMethod("MoveToUsingPath", proxyContext);
			MoveToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddSubFolder":
			isVoid = true;
			CheckBlockedMethod("AddSubFolder", proxyContext);
			AddSubFolder_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddSubFolderUsingPath":
			isVoid = true;
			CheckBlockedMethod("AddSubFolderUsingPath", proxyContext);
			AddSubFolderUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFolder val = (SPFolder)((target is SPFolder) ? target : null);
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
		case "UniqueContentTypeOrder":
			CheckBlockedSetProperty("UniqueContentTypeOrder", proxyContext);
			val.UniqueContentTypeOrder_Client = node.ConvertTo<IList<SPContentTypeId>>();
			break;
		case "WelcomePage":
			CheckBlockedSetProperty("WelcomePage", proxyContext);
			val.WelcomePage = node.ConvertTo<string>();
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
			Name = "AddSubFolder",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSubFolder",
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
			Name = "leafName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddSubFolderUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSubFolder",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "leafPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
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
			Name = "GetChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetChanges",
			WildcardPath = false,
			ReturnType = typeof(SPChangeCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPChangeQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItemChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListItemChanges",
			WildcardPath = false,
			ReturnType = typeof(SPChangeCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPChangeQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveTo_Client",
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
			Name = "newUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveToUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveTo",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "newPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Recycle",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Recycle",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "Activities",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPActivityEntitySet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Activities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypeOrder",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(IList<SPContentTypeId>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypeOrder_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Exists",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Exists",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Files",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Files",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWOPIEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWOPIEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListItemAllFields",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItem),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Item",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFolder),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProgID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProgID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties_Client",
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
			ExcludeFromDefaultRetrieval = true,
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
			Name = "StorageMetrics",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPStorageMetrics),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StorageMetrics",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Folders",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFolderCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubFolders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeCreated",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "TimeCreated",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeLastModified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "TimeLastModified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniqueContentTypeOrder",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(IList<SPContentTypeId>),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UniqueContentTypeOrder_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WelcomePage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WelcomePage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
