using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(NavigationTermSet), TargetTypeId = "{5ed5ae4c-8e92-4e56-af6e-d349611614d8}")]
internal class NavigationTermSetServerStub : NavigationTermSetItemServerStub
{
	private static string[] s_valueProperties = new string[5] { "IsNavigationTermSet", "Lcid", "LoadedFromPersistedData", "TermGroupId", "TermStoreId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{5ed5ae4c-8e92-4e56-af6e-d349611614d8}");

	protected override Type TargetType => typeof(NavigationTermSet);

	protected override Type TargetBaseType => typeof(NavigationTermSetItem);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.NavigationTermSet";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static NavigationTermSet GetAsEditable_MethodProxy(NavigationTermSet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = DataConverter.GetObject<TaxonomySession>(argument, proxyContext);
		return target.GetAsEditable(taxonomySession);
	}

	private static NavigationTermSet GetWithNewView_MethodProxy(NavigationTermSet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetView val = DataConverter.GetObject<NavigationTermSetView>(argument, proxyContext);
		return target.GetWithNewView(val);
	}

	private static TermSet GetTaxonomyTermSet_MethodProxy(NavigationTermSet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTermSet();
	}

	private static NavigationTermCollectionCsom GetAllTerms_MethodProxy(NavigationTermSet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetAllTerms();
	}

	private static NavigationTerm FindTermForUrl_MethodProxy(NavigationTermSet target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.FindTermForUrl(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetAsEditable":
			isVoid = false;
			CheckBlockedMethod("GetAsEditable", proxyContext);
			return GetAsEditable_MethodProxy(val, xmlargs, proxyContext);
		case "GetWithNewView":
			isVoid = false;
			CheckBlockedMethod("GetWithNewView", proxyContext);
			return GetWithNewView_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTermSet":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTermSet", proxyContext);
			return GetTaxonomyTermSet_MethodProxy(val, xmlargs, proxyContext);
		case "GetAllTerms":
			isVoid = false;
			CheckBlockedMethod("GetAllTerms", proxyContext);
			return GetAllTerms_MethodProxy(val, xmlargs, proxyContext);
		case "FindTermForUrl":
			isVoid = false;
			CheckBlockedMethod("FindTermForUrl", proxyContext);
			return FindTermForUrl_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "IsNavigationTermSet":
			CheckBlockedGetProperty("IsNavigationTermSet", proxyContext);
			return val.IsNavigationTermSet;
		case "Lcid":
			CheckBlockedGetProperty("Lcid", proxyContext);
			return val.Lcid;
		case "LinkType":
			CheckBlockedGetProperty("LinkType", proxyContext);
			return ((NavigationTermSetItem)val).LinkType;
		case "LoadedFromPersistedData":
			CheckBlockedGetProperty("LoadedFromPersistedData", proxyContext);
			return val.LoadedFromPersistedData;
		case "TermGroupId":
			CheckBlockedGetProperty("TermGroupId", proxyContext);
			return val.TermGroupId;
		case "TermStoreId":
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			return val.TermStoreId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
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
		case "IsNavigationTermSet":
			CheckBlockedSetProperty("IsNavigationTermSet", proxyContext);
			val.IsNavigationTermSet = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LinkType":
			CheckBlockedSetProperty("LinkType", proxyContext);
			((NavigationTermSetItem)val).LinkType = DataConverter.ToEnum<NavigationLinkType>(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static NavigationTermSet GetAsResolvedByWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TermSet termSet = DataConverter.GetObject<TermSet>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return NavigationTermSet.GetAsResolvedByWeb(termSet, val, text);
	}

	private static NavigationTermSet GetAsResolvedByView_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TermSet termSet = DataConverter.GetObject<TermSet>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationTermSetView val = DataConverter.GetObject<NavigationTermSetView>(argument, proxyContext);
		return NavigationTermSet.GetAsResolvedByView(termSet, val);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetAsResolvedByWeb":
			isVoid = false;
			CheckBlockedMethod("GetAsResolvedByWeb", proxyContext);
			return GetAsResolvedByWeb_MethodProxy(xmlargs, proxyContext);
		case "GetAsResolvedByView":
			isVoid = false;
			CheckBlockedMethod("GetAsResolvedByView", proxyContext);
			return GetAsResolvedByView_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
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
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "IsNavigationTermSet":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsNavigationTermSet", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsNavigationTermSet, proxyContext);
			break;
		case "Lcid":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Lcid", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Lcid, proxyContext);
			break;
		case "LoadedFromPersistedData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LoadedFromPersistedData", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.LoadedFromPersistedData, proxyContext);
			break;
		case "TermGroupId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TermGroupId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TermGroupId, proxyContext);
			break;
		case "TermStoreId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TermStoreId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("IsNavigationTermSet", proxyContext);
			writer.WriteName("IsNavigationTermSet");
			proxyContext.BeginPerformanceMarker("IsNavigationTermSet");
			DataConverter.WriteBoolean(writer, val.IsNavigationTermSet, proxyContext);
			proxyContext.EndPerformanceMarker("IsNavigationTermSet");
			CheckBlockedGetProperty("Lcid", proxyContext);
			writer.WriteName("Lcid");
			proxyContext.BeginPerformanceMarker("Lcid");
			DataConverter.WriteInt32(writer, val.Lcid, proxyContext);
			proxyContext.EndPerformanceMarker("Lcid");
			CheckBlockedGetProperty("LoadedFromPersistedData", proxyContext);
			writer.WriteName("LoadedFromPersistedData");
			proxyContext.BeginPerformanceMarker("LoadedFromPersistedData");
			DataConverter.WriteBoolean(writer, val.LoadedFromPersistedData, proxyContext);
			proxyContext.EndPerformanceMarker("LoadedFromPersistedData");
			CheckBlockedGetProperty("TermGroupId", proxyContext);
			writer.WriteName("TermGroupId");
			proxyContext.BeginPerformanceMarker("TermGroupId");
			DataConverter.WriteGuid(writer, val.TermGroupId, proxyContext);
			proxyContext.EndPerformanceMarker("TermGroupId");
			CheckBlockedGetProperty("TermStoreId", proxyContext);
			writer.WriteName("TermStoreId");
			proxyContext.BeginPerformanceMarker("TermStoreId");
			DataConverter.WriteGuid(writer, val.TermStoreId, proxyContext);
			proxyContext.EndPerformanceMarker("TermStoreId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "c9a9c738-3bb7-475b-83f4-7edbc963099e:" + val.CanonicalId;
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

	private static NavigationTermSet GetAsEditable_MethodProxy(NavigationTermSet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = argument.ConvertTo<TaxonomySession>();
		return target.GetAsEditable(taxonomySession);
	}

	private static NavigationTermSet GetWithNewView_MethodProxy(NavigationTermSet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetView val = argument.ConvertTo<NavigationTermSetView>();
		return target.GetWithNewView(val);
	}

	private static TermSet GetTaxonomyTermSet_MethodProxy(NavigationTermSet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTermSet();
	}

	private static NavigationTermCollectionCsom GetAllTerms_MethodProxy(NavigationTermSet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetAllTerms();
	}

	private static NavigationTerm FindTermForUrl_MethodProxy(NavigationTermSet target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.FindTermForUrl(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetAsEditable":
			isVoid = false;
			CheckBlockedMethod("GetAsEditable", proxyContext);
			return GetAsEditable_MethodProxy(val, xmlargs, proxyContext);
		case "GetWithNewView":
			isVoid = false;
			CheckBlockedMethod("GetWithNewView", proxyContext);
			return GetWithNewView_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTermSet":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTermSet", proxyContext);
			return GetTaxonomyTermSet_MethodProxy(val, xmlargs, proxyContext);
		case "GetAllTerms":
			isVoid = false;
			CheckBlockedMethod("GetAllTerms", proxyContext);
			return GetAllTerms_MethodProxy(val, xmlargs, proxyContext);
		case "FindTermForUrl":
			isVoid = false;
			CheckBlockedMethod("FindTermForUrl", proxyContext);
			return FindTermForUrl_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static NavigationTermSet GetAsResolvedByWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TermSet termSet = argument.ConvertTo<TermSet>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return NavigationTermSet.GetAsResolvedByWeb(termSet, val, text);
	}

	private static NavigationTermSet GetAsResolvedByView_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TermSet termSet = argument.ConvertTo<TermSet>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationTermSetView val = argument.ConvertTo<NavigationTermSetView>();
		return NavigationTermSet.GetAsResolvedByView(termSet, val);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetAsResolvedByWeb":
			isVoid = false;
			CheckBlockedMethod("GetAsResolvedByWeb", proxyContext);
			return GetAsResolvedByWeb_MethodProxy(xmlargs, proxyContext);
		case "GetAsResolvedByView":
			isVoid = false;
			CheckBlockedMethod("GetAsResolvedByView", proxyContext);
			return GetAsResolvedByView_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTermSet val = (NavigationTermSet)((target is NavigationTermSet) ? target : null);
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
		case "IsNavigationTermSet":
			CheckBlockedSetProperty("IsNavigationTermSet", proxyContext);
			val.IsNavigationTermSet = node.ConvertTo<bool>();
			break;
		case "LinkType":
			CheckBlockedSetProperty("LinkType", proxyContext);
			((NavigationTermSetItem)val).LinkType = node.ConvertTo<NavigationLinkType>();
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
			Name = "FindTermForUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "FindTermForUrl",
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
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetAllTerms",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAllTerms",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermCollectionCsom),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetAsEditable",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAsEditable",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSet),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "taxonomySession",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TaxonomySession),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAsResolvedByView",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAsResolvedByView",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSet),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termSet",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TermSet),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "view",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationTermSetView),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAsResolvedByWeb",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAsResolvedByWeb",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSet),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termSet",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(TermSet),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "siteMapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetTaxonomyTermSet",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTaxonomyTermSet",
			WildcardPath = false,
			ReturnType = typeof(TermSet),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetWithNewView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetWithNewView",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSet),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "newView",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationTermSetView),
			ParameterODataType = ODataType.Invalid,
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
			Name = "IsNavigationTermSet",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsNavigationTermSet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Lcid",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Lcid",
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
			Name = "LoadedFromPersistedData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "LoadedFromPersistedData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TermGroupId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TermGroupId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TermStoreId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TermStoreId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
