using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFileVersion), TargetTypeId = "{96e4bc1b-e67f-4967-9327-36b79e20aebc}")]
internal class SPFileVersionServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[8] { "CheckInComment", "Created", "ID", "IsCurrentVersion", "Length", "Size", "Url", "VersionLabel" };

	private static string[] s_refProperties = new string[1] { "CreatedBy" };

	private static Guid s_targetTypeId = new Guid("{96e4bc1b-e67f-4967-9327-36b79e20aebc}");

	private static string[] s_keyProperties = new string[1] { "ID" };

	protected override Type TargetType => typeof(SPFileVersion);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FileVersion";

	protected override string DeleteMethodName => "DeleteObject";

	protected override string ReadStreamMethodName => "OpenBinaryStream";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static Stream OpenBinaryStream_MethodProxy(SPFileVersion target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.OpenBinaryStream();
	}

	private static void DeleteObject_MethodProxy(SPFileVersion target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "OpenBinaryStream":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStream", proxyContext);
			return OpenBinaryStream_MethodProxy(val, xmlargs, proxyContext);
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
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CheckInComment":
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			return val.CheckInComment;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return val.Created;
		case "CreatedBy":
			CheckBlockedGetProperty("CreatedBy", proxyContext);
			return val.CreatedBy_Client;
		case "ID":
			CheckBlockedGetProperty("ID", proxyContext);
			return val.ID;
		case "IsCurrentVersion":
			CheckBlockedGetProperty("IsCurrentVersion", proxyContext);
			return val.IsCurrentVersion;
		case "Length":
			CheckBlockedGetProperty("Length", proxyContext);
			return val.Length;
		case "Size":
			CheckBlockedGetProperty("Size", proxyContext);
			return val.Size_Client;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "VersionLabel":
			CheckBlockedGetProperty("VersionLabel", proxyContext);
			return val.VersionLabel;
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
		bool flag = false;
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CheckInComment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CheckInComment, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			break;
		case "CreatedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CreatedBy_Client, field.ObjectQuery, proxyContext);
			break;
		case "ID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ID", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			break;
		case "IsCurrentVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCurrentVersion", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsCurrentVersion, proxyContext);
			break;
		case "Length":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Length", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.Length, proxyContext);
			break;
		case "Size":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Size", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Size_Client, proxyContext);
			break;
		case "Url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		case "VersionLabel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VersionLabel", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.VersionLabel, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			writer.WriteName("CheckInComment");
			proxyContext.BeginPerformanceMarker("CheckInComment");
			DataConverter.WriteString(writer, val.CheckInComment, proxyContext);
			proxyContext.EndPerformanceMarker("CheckInComment");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("ID", proxyContext);
			writer.WriteName("ID");
			proxyContext.BeginPerformanceMarker("ID");
			DataConverter.WriteInt32(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("ID");
			CheckBlockedGetProperty("IsCurrentVersion", proxyContext);
			writer.WriteName("IsCurrentVersion");
			proxyContext.BeginPerformanceMarker("IsCurrentVersion");
			DataConverter.WriteBoolean(writer, val.IsCurrentVersion, proxyContext);
			proxyContext.EndPerformanceMarker("IsCurrentVersion");
			CheckBlockedGetProperty("Length", proxyContext);
			writer.WriteName("Length");
			proxyContext.BeginPerformanceMarker("Length");
			DataConverter.WriteInt64(writer, val.Length, proxyContext);
			proxyContext.EndPerformanceMarker("Length");
			CheckBlockedGetProperty("Size", proxyContext);
			writer.WriteName("Size");
			proxyContext.BeginPerformanceMarker("Size");
			DataConverter.WriteInt32(writer, val.Size_Client, proxyContext);
			proxyContext.EndPerformanceMarker("Size");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("VersionLabel", proxyContext);
			writer.WriteName("VersionLabel");
			proxyContext.BeginPerformanceMarker("VersionLabel");
			DataConverter.WriteString(writer, val.VersionLabel, proxyContext);
			proxyContext.EndPerformanceMarker("VersionLabel");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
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

	private static Stream OpenBinaryStream_MethodProxy(SPFileVersion target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.OpenBinaryStream();
	}

	private static void DeleteObject_MethodProxy(SPFileVersion target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFileVersion val = (SPFileVersion)((target is SPFileVersion) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "OpenBinaryStream":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStream", proxyContext);
			return OpenBinaryStream_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "OpenBinaryStream",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful),
			OriginalName = "OpenBinaryStream",
			WildcardPath = false,
			ReturnType = typeof(Stream),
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
			Name = "CheckInComment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckInComment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Created",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CreatedBy_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCurrentVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCurrentVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Length",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Length",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Size",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Size_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VersionLabel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VersionLabel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
