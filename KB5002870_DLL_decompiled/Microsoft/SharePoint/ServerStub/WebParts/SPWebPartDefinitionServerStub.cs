using System;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ServerStub.WebParts;

[ServerStub(typeof(SPWebPartDefinition), TargetTypeId = "{44bf1024-6127-432a-8e3d-fb317fb4541e}")]
internal class SPWebPartDefinitionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "Id", "ZoneId" };

	private static string[] s_refProperties = new string[1] { "WebPart" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "ZoneId" };

	private static Guid s_targetTypeId = new Guid("{44bf1024-6127-432a-8e3d-fb317fb4541e}");

	protected override Type TargetType => typeof(SPWebPartDefinition);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.WebParts.WebPartDefinition";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SaveWebPartChanges_MethodProxy(SPWebPartDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.SaveWebPartChanges();
	}

	private static void CloseWebPart_MethodProxy(SPWebPartDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.CloseWebPart();
	}

	private static void OpenWebPart_MethodProxy(SPWebPartDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.OpenWebPart();
	}

	private static void DeleteWebPart_MethodProxy(SPWebPartDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteWebPart();
	}

	private static void MoveWebPartTo_MethodProxy(SPWebPartDefinition target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.MoveWebPartTo(text, num);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SaveWebPartChanges":
			isVoid = true;
			CheckBlockedMethod("SaveWebPartChanges", proxyContext);
			SaveWebPartChanges_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CloseWebPart":
			isVoid = true;
			CheckBlockedMethod("CloseWebPart", proxyContext);
			CloseWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OpenWebPart":
			isVoid = true;
			CheckBlockedMethod("OpenWebPart", proxyContext);
			OpenWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteWebPart":
			isVoid = true;
			CheckBlockedMethod("DeleteWebPart", proxyContext);
			DeleteWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveWebPartTo":
			isVoid = true;
			CheckBlockedMethod("MoveWebPartTo", proxyContext);
			MoveWebPartTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "WebPart":
			CheckBlockedGetProperty("WebPart", proxyContext);
			return val.WebPart;
		case "ZoneId":
			CheckBlockedGetProperty("ZoneId", proxyContext);
			return val.ZoneId;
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
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "WebPart":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebPart", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.WebPart, field.ObjectQuery, proxyContext);
			break;
		case "ZoneId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ZoneId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ZoneId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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

	private static void SaveWebPartChanges_MethodProxy(SPWebPartDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.SaveWebPartChanges();
	}

	private static void CloseWebPart_MethodProxy(SPWebPartDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.CloseWebPart();
	}

	private static void OpenWebPart_MethodProxy(SPWebPartDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.OpenWebPart();
	}

	private static void DeleteWebPart_MethodProxy(SPWebPartDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteWebPart();
	}

	private static void MoveWebPartTo_MethodProxy(SPWebPartDefinition target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		target.MoveWebPartTo(text, num);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWebPartDefinition val = (SPWebPartDefinition)((target is SPWebPartDefinition) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SaveWebPartChanges":
			isVoid = true;
			CheckBlockedMethod("SaveWebPartChanges", proxyContext);
			SaveWebPartChanges_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CloseWebPart":
			isVoid = true;
			CheckBlockedMethod("CloseWebPart", proxyContext);
			CloseWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OpenWebPart":
			isVoid = true;
			CheckBlockedMethod("OpenWebPart", proxyContext);
			OpenWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteWebPart":
			isVoid = true;
			CheckBlockedMethod("DeleteWebPart", proxyContext);
			DeleteWebPart_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveWebPartTo":
			isVoid = true;
			CheckBlockedMethod("MoveWebPartTo", proxyContext);
			MoveWebPartTo_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "CloseWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CloseWebPart",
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
			Name = "DeleteWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteWebPart",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "MoveWebPartTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveWebPartTo",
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
			Name = "zoneID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "zoneIndex",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "OpenWebPart",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OpenWebPart",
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
			Name = "SaveWebPartChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SaveWebPartChanges",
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
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebPart",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(WebPart),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebPart",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ZoneId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ZoneId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
