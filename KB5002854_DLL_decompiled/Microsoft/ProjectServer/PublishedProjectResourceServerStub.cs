using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PublishedProjectResource), TargetTypeId = "{4fb6a0cf-2675-4a37-a25c-265703bb77a5}")]
internal class PublishedProjectResourceServerStub : ProjectResourceServerStub
{
	private static string[] s_valueProperties = new string[17]
	{
		"CanLevel", "Code", "CostAccrual", "CostCenter", "CostPerUse", "DefaultBookingType", "Email", "Group", "Initials", "MaterialLabel",
		"MaximumCapacity", "Name", "OvertimeRate", "OvertimeRateUnits", "Phonetics", "StandardRate", "StandardRateUnits"
	};

	private static string[] s_refProperties = new string[2] { "Assignments", "DefaultAssignmentOwner" };

	private static Guid s_targetTypeId = new Guid("{4fb6a0cf-2675-4a37-a25c-265703bb77a5}");

	protected override Type TargetType => typeof(PublishedProjectResource);

	protected override Type TargetBaseType => typeof(ProjectResource);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PublishedProjectResource";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static object GetFieldValue_MethodProxy(PublishedProjectResource target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedProjectResource target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetFieldValue")
		{
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return publishedProjectResource.Assignments;
		case "CanLevel":
			CheckBlockedGetProperty("CanLevel", proxyContext);
			return publishedProjectResource.CanLevel;
		case "Code":
			CheckBlockedGetProperty("Code", proxyContext);
			return publishedProjectResource.Code;
		case "CostAccrual":
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			return publishedProjectResource.CostAccrual;
		case "CostCenter":
			CheckBlockedGetProperty("CostCenter", proxyContext);
			return publishedProjectResource.CostCenter;
		case "CostPerUse":
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			return publishedProjectResource.CostPerUse;
		case "DefaultAssignmentOwner":
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			return publishedProjectResource.DefaultAssignmentOwner;
		case "DefaultBookingType":
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			return publishedProjectResource.DefaultBookingType;
		case "Email":
			CheckBlockedGetProperty("Email", proxyContext);
			return publishedProjectResource.Email;
		case "Group":
			CheckBlockedGetProperty("Group", proxyContext);
			return publishedProjectResource.Group;
		case "Initials":
			CheckBlockedGetProperty("Initials", proxyContext);
			return publishedProjectResource.Initials;
		case "MaterialLabel":
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			return publishedProjectResource.MaterialLabel;
		case "MaximumCapacity":
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			return publishedProjectResource.MaximumCapacity;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return publishedProjectResource.Name;
		case "OvertimeRate":
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			return publishedProjectResource.OvertimeRate;
		case "OvertimeRateUnits":
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			return publishedProjectResource.OvertimeRateUnits;
		case "Phonetics":
			CheckBlockedGetProperty("Phonetics", proxyContext);
			return publishedProjectResource.Phonetics;
		case "StandardRate":
			CheckBlockedGetProperty("StandardRate", proxyContext);
			return publishedProjectResource.StandardRate;
		case "StandardRateUnits":
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			return publishedProjectResource.StandardRateUnits;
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
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Assignments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignments", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProjectResource.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "CanLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanLevel", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedProjectResource.CanLevel, proxyContext);
			break;
		case "Code":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Code", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Code, proxyContext);
			break;
		case "CostAccrual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProjectResource.CostAccrual, proxyContext);
			break;
		case "CostCenter":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostCenter", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.CostCenter, proxyContext);
			break;
		case "CostPerUse":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProjectResource.CostPerUse, proxyContext);
			break;
		case "DefaultAssignmentOwner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultAssignmentOwner", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedProjectResource.DefaultAssignmentOwner, field.ObjectQuery, proxyContext);
			break;
		case "DefaultBookingType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProjectResource.DefaultBookingType, proxyContext);
			break;
		case "Email":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Email", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Email, proxyContext);
			break;
		case "Group":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Group", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Group, proxyContext);
			break;
		case "Initials":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Initials", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Initials, proxyContext);
			break;
		case "MaterialLabel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.MaterialLabel, proxyContext);
			break;
		case "MaximumCapacity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProjectResource.MaximumCapacity, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Name, proxyContext);
			break;
		case "OvertimeRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProjectResource.OvertimeRate, proxyContext);
			break;
		case "OvertimeRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProjectResource.OvertimeRateUnits, proxyContext);
			break;
		case "Phonetics":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phonetics", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedProjectResource.Phonetics, proxyContext);
			break;
		case "StandardRate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StandardRate", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedProjectResource.StandardRate, proxyContext);
			break;
		case "StandardRateUnits":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedProjectResource.StandardRateUnits, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PublishedProjectResource publishedProjectResource)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CanLevel", proxyContext);
			writer.WriteName("CanLevel");
			proxyContext.BeginPerformanceMarker("CanLevel");
			DataConverter.WriteBoolean(writer, publishedProjectResource.CanLevel, proxyContext);
			proxyContext.EndPerformanceMarker("CanLevel");
			CheckBlockedGetProperty("Code", proxyContext);
			writer.WriteName("Code");
			proxyContext.BeginPerformanceMarker("Code");
			DataConverter.WriteString(writer, publishedProjectResource.Code, proxyContext);
			proxyContext.EndPerformanceMarker("Code");
			CheckBlockedGetProperty("CostAccrual", proxyContext);
			writer.WriteName("CostAccrual");
			proxyContext.BeginPerformanceMarker("CostAccrual");
			DataConverter.WriteEnum(writer, publishedProjectResource.CostAccrual, proxyContext);
			proxyContext.EndPerformanceMarker("CostAccrual");
			CheckBlockedGetProperty("CostCenter", proxyContext);
			writer.WriteName("CostCenter");
			proxyContext.BeginPerformanceMarker("CostCenter");
			DataConverter.WriteString(writer, publishedProjectResource.CostCenter, proxyContext);
			proxyContext.EndPerformanceMarker("CostCenter");
			CheckBlockedGetProperty("CostPerUse", proxyContext);
			writer.WriteName("CostPerUse");
			proxyContext.BeginPerformanceMarker("CostPerUse");
			DataConverter.WriteDouble(writer, publishedProjectResource.CostPerUse, proxyContext);
			proxyContext.EndPerformanceMarker("CostPerUse");
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			writer.WriteName("DefaultBookingType");
			proxyContext.BeginPerformanceMarker("DefaultBookingType");
			DataConverter.WriteEnum(writer, publishedProjectResource.DefaultBookingType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultBookingType");
			CheckBlockedGetProperty("Email", proxyContext);
			writer.WriteName("Email");
			proxyContext.BeginPerformanceMarker("Email");
			DataConverter.WriteString(writer, publishedProjectResource.Email, proxyContext);
			proxyContext.EndPerformanceMarker("Email");
			CheckBlockedGetProperty("Group", proxyContext);
			writer.WriteName("Group");
			proxyContext.BeginPerformanceMarker("Group");
			DataConverter.WriteString(writer, publishedProjectResource.Group, proxyContext);
			proxyContext.EndPerformanceMarker("Group");
			CheckBlockedGetProperty("Initials", proxyContext);
			writer.WriteName("Initials");
			proxyContext.BeginPerformanceMarker("Initials");
			DataConverter.WriteString(writer, publishedProjectResource.Initials, proxyContext);
			proxyContext.EndPerformanceMarker("Initials");
			CheckBlockedGetProperty("MaterialLabel", proxyContext);
			writer.WriteName("MaterialLabel");
			proxyContext.BeginPerformanceMarker("MaterialLabel");
			DataConverter.WriteString(writer, publishedProjectResource.MaterialLabel, proxyContext);
			proxyContext.EndPerformanceMarker("MaterialLabel");
			CheckBlockedGetProperty("MaximumCapacity", proxyContext);
			writer.WriteName("MaximumCapacity");
			proxyContext.BeginPerformanceMarker("MaximumCapacity");
			DataConverter.WriteDouble(writer, publishedProjectResource.MaximumCapacity, proxyContext);
			proxyContext.EndPerformanceMarker("MaximumCapacity");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, publishedProjectResource.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("OvertimeRate", proxyContext);
			writer.WriteName("OvertimeRate");
			proxyContext.BeginPerformanceMarker("OvertimeRate");
			DataConverter.WriteDouble(writer, publishedProjectResource.OvertimeRate, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeRate");
			CheckBlockedGetProperty("OvertimeRateUnits", proxyContext);
			writer.WriteName("OvertimeRateUnits");
			proxyContext.BeginPerformanceMarker("OvertimeRateUnits");
			DataConverter.WriteEnum(writer, publishedProjectResource.OvertimeRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeRateUnits");
			CheckBlockedGetProperty("Phonetics", proxyContext);
			writer.WriteName("Phonetics");
			proxyContext.BeginPerformanceMarker("Phonetics");
			DataConverter.WriteString(writer, publishedProjectResource.Phonetics, proxyContext);
			proxyContext.EndPerformanceMarker("Phonetics");
			CheckBlockedGetProperty("StandardRate", proxyContext);
			writer.WriteName("StandardRate");
			proxyContext.BeginPerformanceMarker("StandardRate");
			DataConverter.WriteDouble(writer, publishedProjectResource.StandardRate, proxyContext);
			proxyContext.EndPerformanceMarker("StandardRate");
			CheckBlockedGetProperty("StandardRateUnits", proxyContext);
			writer.WriteName("StandardRateUnits");
			proxyContext.BeginPerformanceMarker("StandardRateUnits");
			DataConverter.WriteEnum(writer, publishedProjectResource.StandardRateUnits, proxyContext);
			proxyContext.EndPerformanceMarker("StandardRateUnits");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			return null;
		}
		return "4080d929-862e-4d4a-9f9e-a9f7ea4db16f:" + publishedProjectResource.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			return null;
		}
		return publishedProjectResource.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			return null;
		}
		return publishedProjectResource.ObjectVersion;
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

	protected override string[] GetExpandoFieldNames(object target)
	{
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			return null;
		}
		return publishedProjectResource.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is PublishedProjectResource publishedProjectResource))
		{
			return null;
		}
		return publishedProjectResource.GetCustomFieldValue(fieldName);
	}

	private static object GetFieldValue_MethodProxy(PublishedProjectResource target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PublishedProjectResource target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetFieldValue")
		{
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetCustomFieldValue",
			WildcardPath = false,
			ReturnType = typeof(object),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
			Name = "Assignments",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedAssignmentCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Assignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanLevel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanLevel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Code",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Code",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostAccrual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(AccrueAt),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = AccrueAt.NotSpecified,
			OriginalName = "CostAccrual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostCenter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CostCenter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CostPerUse",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "CostPerUse",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultAssignmentOwner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultAssignmentOwner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultBookingType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(BookingType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = BookingType.NotSpecified,
			OriginalName = "DefaultBookingType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Email",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Email",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Group",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Group",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Initials",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Initials",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaterialLabel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MaterialLabel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaximumCapacity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "MaximumCapacity",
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
			Name = "OvertimeRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "OvertimeRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.OvertimeRateFormat),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.OvertimeRateFormat)0,
			OriginalName = "OvertimeRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Phonetics",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Phonetics",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StandardRate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "StandardRate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StandardRateUnits",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Resource.StandardRateFormat),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (Resource.StandardRateFormat)0,
			OriginalName = "StandardRateUnits",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
