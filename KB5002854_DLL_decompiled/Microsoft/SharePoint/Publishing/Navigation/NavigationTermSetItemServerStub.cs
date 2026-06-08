using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(NavigationTermSetItem), TargetTypeId = "{f99351d7-e3f3-4185-a0ca-d0426ff83fde}")]
internal class NavigationTermSetItemServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[4] { "Id", "IsReadOnly", "LinkType", "TaxonomyName" };

	private static string[] s_refProperties = new string[5] { "CatalogTargetUrlForChildTerms", "TargetUrlForChildTerms", "Terms", "Title", "View" };

	private static Guid s_targetTypeId = new Guid("{f99351d7-e3f3-4185-a0ca-d0426ff83fde}");

	protected override Type TargetType => typeof(NavigationTermSetItem);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.NavigationTermSetItem";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static string GetResolvedDisplayUrl_MethodProxy(NavigationTermSetItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetResolvedDisplayUrl(text);
	}

	private static TermStore GetTaxonomyTermStore_MethodProxy(NavigationTermSetItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTermStore();
	}

	private static NavigationTerm CreateTerm_MethodProxy(NavigationTermSetItem target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationLinkType val = DataConverter.ToEnum<NavigationLinkType>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.CreateTerm(text, val, guid);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetResolvedDisplayUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedDisplayUrl", proxyContext);
			return GetResolvedDisplayUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTermStore":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTermStore", proxyContext);
			return GetTaxonomyTermStore_MethodProxy(val, xmlargs, proxyContext);
		case "CreateTerm":
			isVoid = false;
			CheckBlockedMethod("CreateTerm", proxyContext);
			return CreateTerm_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CatalogTargetUrlForChildTerms":
			CheckBlockedGetProperty("CatalogTargetUrlForChildTerms", proxyContext);
			return val.CatalogTargetUrlForChildTerms;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "IsReadOnly":
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			return val.IsReadOnly;
		case "LinkType":
			CheckBlockedGetProperty("LinkType", proxyContext);
			return val.LinkType;
		case "TargetUrlForChildTerms":
			CheckBlockedGetProperty("TargetUrlForChildTerms", proxyContext);
			return val.TargetUrlForChildTerms;
		case "TaxonomyName":
			CheckBlockedGetProperty("TaxonomyName", proxyContext);
			return val.TaxonomyName;
		case "Terms":
			CheckBlockedGetProperty("Terms", proxyContext);
			return val.TermsCsom;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "View":
			CheckBlockedGetProperty("View", proxyContext);
			return val.View;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "LinkType")
		{
			CheckBlockedSetProperty("LinkType", proxyContext);
			val.LinkType = DataConverter.ToEnum<NavigationLinkType>(node, proxyContext);
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CatalogTargetUrlForChildTerms":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CatalogTargetUrlForChildTerms", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CatalogTargetUrlForChildTerms, field.ObjectQuery, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			break;
		case "IsReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsReadOnly, proxyContext);
			break;
		case "LinkType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<NavigationLinkType>(writer, val.LinkType, proxyContext);
			break;
		case "TargetUrlForChildTerms":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TargetUrlForChildTerms", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TargetUrlForChildTerms, field.ObjectQuery, proxyContext);
			break;
		case "TaxonomyName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaxonomyName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TaxonomyName, proxyContext);
			break;
		case "Terms":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Terms", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TermsCsom, field.ObjectQuery, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Title, field.ObjectQuery, proxyContext);
			break;
		case "View":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("View", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.View, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			writer.WriteName("IsReadOnly");
			proxyContext.BeginPerformanceMarker("IsReadOnly");
			DataConverter.WriteBoolean(writer, val.IsReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsReadOnly");
			CheckBlockedGetProperty("LinkType", proxyContext);
			writer.WriteName("LinkType");
			proxyContext.BeginPerformanceMarker("LinkType");
			DataConverter.WriteEnum<NavigationLinkType>(writer, val.LinkType, proxyContext);
			proxyContext.EndPerformanceMarker("LinkType");
			CheckBlockedGetProperty("TaxonomyName", proxyContext);
			writer.WriteName("TaxonomyName");
			proxyContext.BeginPerformanceMarker("TaxonomyName");
			DataConverter.WriteString(writer, val.TaxonomyName, proxyContext);
			proxyContext.EndPerformanceMarker("TaxonomyName");
		}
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

	private static string GetResolvedDisplayUrl_MethodProxy(NavigationTermSetItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetResolvedDisplayUrl(text);
	}

	private static TermStore GetTaxonomyTermStore_MethodProxy(NavigationTermSetItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTermStore();
	}

	private static NavigationTerm CreateTerm_MethodProxy(NavigationTermSetItem target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationLinkType val = argument.ConvertTo<NavigationLinkType>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid guid = argument.ConvertTo<Guid>();
		return target.CreateTerm(text, val, guid);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetResolvedDisplayUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedDisplayUrl", proxyContext);
			return GetResolvedDisplayUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTermStore":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTermStore", proxyContext);
			return GetTaxonomyTermStore_MethodProxy(val, xmlargs, proxyContext);
		case "CreateTerm":
			isVoid = false;
			CheckBlockedMethod("CreateTerm", proxyContext);
			return CreateTerm_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSetItem val = (NavigationTermSetItem)((target is NavigationTermSetItem) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "LinkType")
		{
			CheckBlockedSetProperty("LinkType", proxyContext);
			val.LinkType = node.ConvertTo<NavigationLinkType>();
		}
		else
		{
			base.SetProperty(target, propName, node, proxyContext);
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
			Name = "CreateTerm",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "CreateTerm",
			WildcardPath = false,
			ReturnType = typeof(NavigationTerm),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "linkType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationLinkType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetResolvedDisplayUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetResolvedDisplayUrl",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "browserQueryString",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetTaxonomyTermStore",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTaxonomyTermStore",
			WildcardPath = false,
			ReturnType = typeof(TermStore),
			ReturnODataType = ODataType.Entity,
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
			Name = "CatalogTargetUrlForChildTerms",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CatalogTargetUrlForChildTerms",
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
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(NavigationLinkType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(NavigationLinkType)0,
			OriginalName = "LinkType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TargetUrlForChildTerms",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TargetUrlForChildTerms",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaxonomyName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaxonomyName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Terms",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(NavigationTermCollectionCsom),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TermsCsom",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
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
			Name = "View",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(NavigationTermSetView),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "View",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
