using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRecycleBinItem), TargetTypeId = "{5ebf462e-9e9a-440c-992b-abbb3916563d}")]
internal class SPRecycleBinItemServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[15]
	{
		"AuthorEmail", "AuthorName", "DeletedByEmail", "DeletedByName", "DeletedDate", "DeletedDateLocalFormatted", "DirName", "DirNamePath", "Id", "ItemState",
		"ItemType", "LeafName", "LeafNamePath", "Size", "Title"
	};

	private static string[] s_refProperties = new string[2] { "Author", "DeletedBy" };

	private static Guid s_targetTypeId = new Guid("{5ebf462e-9e9a-440c-992b-abbb3916563d}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPRecycleBinItem);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RecycleBinItem";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void MoveToSecondStage_MethodProxy(SPRecycleBinItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.MoveToSecondStage_Client();
	}

	private static void DeleteObject_MethodProxy(SPRecycleBinItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Restore_MethodProxy(SPRecycleBinItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Restore();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MoveToSecondStage":
			isVoid = true;
			CheckBlockedMethod("MoveToSecondStage", proxyContext);
			MoveToSecondStage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Restore":
			isVoid = true;
			CheckBlockedMethod("Restore", proxyContext);
			Restore_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Author":
			CheckBlockedGetProperty("Author", proxyContext);
			return val.Author;
		case "AuthorEmail":
			CheckBlockedGetProperty("AuthorEmail", proxyContext);
			return val.AuthorEmail;
		case "AuthorName":
			CheckBlockedGetProperty("AuthorName", proxyContext);
			return val.AuthorName;
		case "DeletedBy":
			CheckBlockedGetProperty("DeletedBy", proxyContext);
			return val.DeletedBy;
		case "DeletedByEmail":
			CheckBlockedGetProperty("DeletedByEmail", proxyContext);
			return val.DeletedByEmail;
		case "DeletedByName":
			CheckBlockedGetProperty("DeletedByName", proxyContext);
			return val.DeletedByName;
		case "DeletedDate":
			CheckBlockedGetProperty("DeletedDate", proxyContext);
			return val.DeletedDate;
		case "DeletedDateLocalFormatted":
			CheckBlockedGetProperty("DeletedDateLocalFormatted", proxyContext);
			return val.DeletedDateLocalFormatted;
		case "DirName":
			CheckBlockedGetProperty("DirName", proxyContext);
			return val.DirName;
		case "DirNamePath":
			CheckBlockedGetProperty("DirNamePath", proxyContext);
			return val.DirNamePath;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "ItemState":
			CheckBlockedGetProperty("ItemState", proxyContext);
			return val.ItemState;
		case "ItemType":
			CheckBlockedGetProperty("ItemType", proxyContext);
			return val.ItemType;
		case "LeafName":
			CheckBlockedGetProperty("LeafName", proxyContext);
			return val.LeafName;
		case "LeafNamePath":
			CheckBlockedGetProperty("LeafNamePath", proxyContext);
			return val.LeafNamePath;
		case "Size":
			CheckBlockedGetProperty("Size", proxyContext);
			return val.Size;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		default:
			return base.GetProperty(target, propName, proxyContext);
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Author":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Author", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Author, field.ObjectQuery, proxyContext);
			break;
		case "AuthorEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AuthorEmail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AuthorEmail, proxyContext);
			break;
		case "AuthorName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AuthorName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AuthorName, proxyContext);
			break;
		case "DeletedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeletedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DeletedBy, field.ObjectQuery, proxyContext);
			break;
		case "DeletedByEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeletedByEmail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DeletedByEmail, proxyContext);
			break;
		case "DeletedByName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeletedByName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DeletedByName, proxyContext);
			break;
		case "DeletedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeletedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.DeletedDate, proxyContext);
			break;
		case "DeletedDateLocalFormatted":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DeletedDateLocalFormatted", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DeletedDateLocalFormatted, proxyContext);
			break;
		case "DirName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DirName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DirName, proxyContext);
			break;
		case "DirNamePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DirNamePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.DirNamePath, proxyContext);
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
		case "ItemState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemState", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRecycleBinItemState>(writer, val.ItemState, proxyContext);
			break;
		case "ItemType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPRecycleBinItemType>(writer, val.ItemType, proxyContext);
			break;
		case "LeafName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LeafName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LeafName, proxyContext);
			break;
		case "LeafNamePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LeafNamePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.LeafNamePath, proxyContext);
			break;
		case "Size":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Size", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.Size, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AuthorEmail", proxyContext);
			writer.WriteName("AuthorEmail");
			proxyContext.BeginPerformanceMarker("AuthorEmail");
			DataConverter.WriteString(writer, val.AuthorEmail, proxyContext);
			proxyContext.EndPerformanceMarker("AuthorEmail");
			CheckBlockedGetProperty("AuthorName", proxyContext);
			writer.WriteName("AuthorName");
			proxyContext.BeginPerformanceMarker("AuthorName");
			DataConverter.WriteString(writer, val.AuthorName, proxyContext);
			proxyContext.EndPerformanceMarker("AuthorName");
			CheckBlockedGetProperty("DeletedByEmail", proxyContext);
			writer.WriteName("DeletedByEmail");
			proxyContext.BeginPerformanceMarker("DeletedByEmail");
			DataConverter.WriteString(writer, val.DeletedByEmail, proxyContext);
			proxyContext.EndPerformanceMarker("DeletedByEmail");
			CheckBlockedGetProperty("DeletedByName", proxyContext);
			writer.WriteName("DeletedByName");
			proxyContext.BeginPerformanceMarker("DeletedByName");
			DataConverter.WriteString(writer, val.DeletedByName, proxyContext);
			proxyContext.EndPerformanceMarker("DeletedByName");
			CheckBlockedGetProperty("DeletedDate", proxyContext);
			writer.WriteName("DeletedDate");
			proxyContext.BeginPerformanceMarker("DeletedDate");
			DataConverter.WriteDateTime(writer, val.DeletedDate, proxyContext);
			proxyContext.EndPerformanceMarker("DeletedDate");
			CheckBlockedGetProperty("DeletedDateLocalFormatted", proxyContext);
			writer.WriteName("DeletedDateLocalFormatted");
			proxyContext.BeginPerformanceMarker("DeletedDateLocalFormatted");
			DataConverter.WriteString(writer, val.DeletedDateLocalFormatted, proxyContext);
			proxyContext.EndPerformanceMarker("DeletedDateLocalFormatted");
			CheckBlockedGetProperty("DirName", proxyContext);
			writer.WriteName("DirName");
			proxyContext.BeginPerformanceMarker("DirName");
			DataConverter.WriteString(writer, val.DirName, proxyContext);
			proxyContext.EndPerformanceMarker("DirName");
			CheckBlockedGetProperty("DirNamePath", proxyContext);
			writer.WriteName("DirNamePath");
			proxyContext.BeginPerformanceMarker("DirNamePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.DirNamePath, proxyContext);
			proxyContext.EndPerformanceMarker("DirNamePath");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ItemState", proxyContext);
			writer.WriteName("ItemState");
			proxyContext.BeginPerformanceMarker("ItemState");
			DataConverter.WriteEnum<SPRecycleBinItemState>(writer, val.ItemState, proxyContext);
			proxyContext.EndPerformanceMarker("ItemState");
			CheckBlockedGetProperty("ItemType", proxyContext);
			writer.WriteName("ItemType");
			proxyContext.BeginPerformanceMarker("ItemType");
			DataConverter.WriteEnum<SPRecycleBinItemType>(writer, val.ItemType, proxyContext);
			proxyContext.EndPerformanceMarker("ItemType");
			CheckBlockedGetProperty("LeafName", proxyContext);
			writer.WriteName("LeafName");
			proxyContext.BeginPerformanceMarker("LeafName");
			DataConverter.WriteString(writer, val.LeafName, proxyContext);
			proxyContext.EndPerformanceMarker("LeafName");
			CheckBlockedGetProperty("LeafNamePath", proxyContext);
			writer.WriteName("LeafNamePath");
			proxyContext.BeginPerformanceMarker("LeafNamePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.LeafNamePath, proxyContext);
			proxyContext.EndPerformanceMarker("LeafNamePath");
			CheckBlockedGetProperty("Size", proxyContext);
			writer.WriteName("Size");
			proxyContext.BeginPerformanceMarker("Size");
			DataConverter.WriteInt64(writer, val.Size, proxyContext);
			proxyContext.EndPerformanceMarker("Size");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.ObjectUrlPath;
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

	private static void MoveToSecondStage_MethodProxy(SPRecycleBinItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.MoveToSecondStage_Client();
	}

	private static void DeleteObject_MethodProxy(SPRecycleBinItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Restore_MethodProxy(SPRecycleBinItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Restore();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRecycleBinItem val = (SPRecycleBinItem)((target is SPRecycleBinItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MoveToSecondStage":
			isVoid = true;
			CheckBlockedMethod("MoveToSecondStage", proxyContext);
			MoveToSecondStage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Restore":
			isVoid = true;
			CheckBlockedMethod("Restore", proxyContext);
			Restore_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		yield return new MethodInformation
		{
			Name = "MoveToSecondStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveToSecondStage_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Restore",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Restore",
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
			Name = "Author",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Author",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AuthorEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AuthorEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AuthorName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AuthorName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeletedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DeletedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeletedByEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DeletedByEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeletedByName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DeletedByName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeletedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DeletedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DeletedDateLocalFormatted",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DeletedDateLocalFormatted",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DirName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DirName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DirNamePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DirNamePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "ItemState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRecycleBinItemState),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRecycleBinItemState)0,
			OriginalName = "ItemState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRecycleBinItemType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPRecycleBinItemType)0,
			OriginalName = "ItemType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LeafName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LeafName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LeafNamePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LeafNamePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Size",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Size",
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
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
