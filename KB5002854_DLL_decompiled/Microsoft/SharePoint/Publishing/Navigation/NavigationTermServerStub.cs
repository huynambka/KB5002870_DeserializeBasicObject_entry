using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(NavigationTerm), TargetTypeId = "{74b7367a-e303-43e8-891e-dac764c96e53}")]
internal class NavigationTermServerStub : NavigationTermSetItemServerStub
{
	private static string[] s_valueProperties = new string[9] { "AssociatedFolderUrl", "CategoryImageUrl", "ExcludeFromCurrentNavigation", "ExcludeFromGlobalNavigation", "HoverText", "IsDeprecated", "IsPinned", "IsPinnedRoot", "SimpleLinkUrl" };

	private static string[] s_refProperties = new string[6] { "CatalogTargetUrl", "ExcludedProviders", "FriendlyUrlSegment", "Parent", "TargetUrl", "TermSet" };

	private static Guid s_targetTypeId = new Guid("{74b7367a-e303-43e8-891e-dac764c96e53}");

	protected override Type TargetType => typeof(NavigationTerm);

	protected override Type TargetBaseType => typeof(NavigationTermSetItem);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.NavigationTerm";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static NavigationTerm GetAsEditable_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = DataConverter.GetObject<TaxonomySession>(argument, proxyContext);
		return target.GetAsEditable(taxonomySession);
	}

	private static NavigationTerm GetWithNewView_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetView val = DataConverter.GetObject<NavigationTermSetView>(argument, proxyContext);
		return target.GetWithNewView(val);
	}

	private static string GetResolvedTargetUrl_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string[] array = DataConverter.ToStringArray(argument, proxyContext);
		return target.GetResolvedTargetUrl(text, array);
	}

	private static string GetResolvedTargetUrlWithoutQuery_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetResolvedTargetUrlWithoutQuery();
	}

	private static string GetResolvedAssociatedFolderUrl_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetResolvedAssociatedFolderUrl();
	}

	private static string GetWebRelativeFriendlyUrl_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetWebRelativeFriendlyUrl();
	}

	private static NavigationTermCollectionCsom GetAllParentTerms_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetAllParentTerms();
	}

	private static Term GetTaxonomyTerm_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTerm();
	}

	private static void Move_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetItem val = DataConverter.GetObject<NavigationTermSetItem>(argument, proxyContext);
		target.Move(val);
	}

	private static void DeleteObject_MethodProxy(NavigationTerm target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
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
		case "GetResolvedTargetUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedTargetUrl", proxyContext);
			return GetResolvedTargetUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetResolvedTargetUrlWithoutQuery":
			isVoid = false;
			CheckBlockedMethod("GetResolvedTargetUrlWithoutQuery", proxyContext);
			return GetResolvedTargetUrlWithoutQuery_MethodProxy(val, xmlargs, proxyContext);
		case "GetResolvedAssociatedFolderUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedAssociatedFolderUrl", proxyContext);
			return GetResolvedAssociatedFolderUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebRelativeFriendlyUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebRelativeFriendlyUrl", proxyContext);
			return GetWebRelativeFriendlyUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetAllParentTerms":
			isVoid = false;
			CheckBlockedMethod("GetAllParentTerms", proxyContext);
			return GetAllParentTerms_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTerm":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTerm", proxyContext);
			return GetTaxonomyTerm_MethodProxy(val, xmlargs, proxyContext);
		case "Move":
			isVoid = true;
			CheckBlockedMethod("Move", proxyContext);
			Move_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AssociatedFolderUrl":
			CheckBlockedGetProperty("AssociatedFolderUrl", proxyContext);
			return val.AssociatedFolderUrl;
		case "CatalogTargetUrl":
			CheckBlockedGetProperty("CatalogTargetUrl", proxyContext);
			return val.CatalogTargetUrl;
		case "CategoryImageUrl":
			CheckBlockedGetProperty("CategoryImageUrl", proxyContext);
			return val.CategoryImageUrl;
		case "ExcludedProviders":
			CheckBlockedGetProperty("ExcludedProviders", proxyContext);
			return val.ExcludedProvidersCsom;
		case "ExcludeFromCurrentNavigation":
			CheckBlockedGetProperty("ExcludeFromCurrentNavigation", proxyContext);
			return val.ExcludeFromCurrentNavigation;
		case "ExcludeFromGlobalNavigation":
			CheckBlockedGetProperty("ExcludeFromGlobalNavigation", proxyContext);
			return val.ExcludeFromGlobalNavigation;
		case "FriendlyUrlSegment":
			CheckBlockedGetProperty("FriendlyUrlSegment", proxyContext);
			return val.FriendlyUrlSegment;
		case "HoverText":
			CheckBlockedGetProperty("HoverText", proxyContext);
			return val.HoverText;
		case "IsDeprecated":
			CheckBlockedGetProperty("IsDeprecated", proxyContext);
			return val.IsDeprecated;
		case "IsPinned":
			CheckBlockedGetProperty("IsPinned", proxyContext);
			return val.IsPinned;
		case "IsPinnedRoot":
			CheckBlockedGetProperty("IsPinnedRoot", proxyContext);
			return val.IsPinnedRoot;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return val.Parent;
		case "SimpleLinkUrl":
			CheckBlockedGetProperty("SimpleLinkUrl", proxyContext);
			return val.SimpleLinkUrl;
		case "TargetUrl":
			CheckBlockedGetProperty("TargetUrl", proxyContext);
			return val.TargetUrl;
		case "TermSet":
			CheckBlockedGetProperty("TermSet", proxyContext);
			return val.TermSet;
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
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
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
		case "AssociatedFolderUrl":
			CheckBlockedSetProperty("AssociatedFolderUrl", proxyContext);
			val.AssociatedFolderUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "CategoryImageUrl":
			CheckBlockedSetProperty("CategoryImageUrl", proxyContext);
			val.CategoryImageUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "ExcludeFromCurrentNavigation":
			CheckBlockedSetProperty("ExcludeFromCurrentNavigation", proxyContext);
			val.ExcludeFromCurrentNavigation = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExcludeFromGlobalNavigation":
			CheckBlockedSetProperty("ExcludeFromGlobalNavigation", proxyContext);
			val.ExcludeFromGlobalNavigation = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "HoverText":
			CheckBlockedSetProperty("HoverText", proxyContext);
			val.HoverText = DataConverter.ToString(node, proxyContext);
			break;
		case "SimpleLinkUrl":
			CheckBlockedSetProperty("SimpleLinkUrl", proxyContext);
			val.SimpleLinkUrl = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static NavigationTerm GetAsResolvedByWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Term term = DataConverter.GetObject<Term>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return NavigationTerm.GetAsResolvedByWeb(term, val, text);
	}

	private static NavigationTerm GetAsResolvedByView_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Term term = DataConverter.GetObject<Term>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationTermSetView val = DataConverter.GetObject<NavigationTermSetView>(argument, proxyContext);
		return NavigationTerm.GetAsResolvedByView(term, val);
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
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AssociatedFolderUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociatedFolderUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AssociatedFolderUrl, proxyContext);
			break;
		case "CatalogTargetUrl":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CatalogTargetUrl", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CatalogTargetUrl, field.ObjectQuery, proxyContext);
			break;
		case "CategoryImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CategoryImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CategoryImageUrl, proxyContext);
			break;
		case "ExcludedProviders":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludedProviders", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ExcludedProvidersCsom, field.ObjectQuery, proxyContext);
			break;
		case "ExcludeFromCurrentNavigation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeFromCurrentNavigation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeFromCurrentNavigation, proxyContext);
			break;
		case "ExcludeFromGlobalNavigation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeFromGlobalNavigation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeFromGlobalNavigation, proxyContext);
			break;
		case "FriendlyUrlSegment":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FriendlyUrlSegment", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.FriendlyUrlSegment, field.ObjectQuery, proxyContext);
			break;
		case "HoverText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HoverText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.HoverText, proxyContext);
			break;
		case "IsDeprecated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDeprecated", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsDeprecated, proxyContext);
			break;
		case "IsPinned":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPinned", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsPinned, proxyContext);
			break;
		case "IsPinnedRoot":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPinnedRoot", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsPinnedRoot, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Parent, field.ObjectQuery, proxyContext);
			break;
		case "SimpleLinkUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SimpleLinkUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SimpleLinkUrl, proxyContext);
			break;
		case "TargetUrl":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TargetUrl", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TargetUrl, field.ObjectQuery, proxyContext);
			break;
		case "TermSet":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TermSet", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TermSet, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AssociatedFolderUrl", proxyContext);
			writer.WriteName("AssociatedFolderUrl");
			proxyContext.BeginPerformanceMarker("AssociatedFolderUrl");
			DataConverter.WriteString(writer, val.AssociatedFolderUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AssociatedFolderUrl");
			CheckBlockedGetProperty("CategoryImageUrl", proxyContext);
			writer.WriteName("CategoryImageUrl");
			proxyContext.BeginPerformanceMarker("CategoryImageUrl");
			DataConverter.WriteString(writer, val.CategoryImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("CategoryImageUrl");
			CheckBlockedGetProperty("ExcludeFromCurrentNavigation", proxyContext);
			writer.WriteName("ExcludeFromCurrentNavigation");
			proxyContext.BeginPerformanceMarker("ExcludeFromCurrentNavigation");
			DataConverter.WriteBoolean(writer, val.ExcludeFromCurrentNavigation, proxyContext);
			proxyContext.EndPerformanceMarker("ExcludeFromCurrentNavigation");
			CheckBlockedGetProperty("ExcludeFromGlobalNavigation", proxyContext);
			writer.WriteName("ExcludeFromGlobalNavigation");
			proxyContext.BeginPerformanceMarker("ExcludeFromGlobalNavigation");
			DataConverter.WriteBoolean(writer, val.ExcludeFromGlobalNavigation, proxyContext);
			proxyContext.EndPerformanceMarker("ExcludeFromGlobalNavigation");
			CheckBlockedGetProperty("HoverText", proxyContext);
			writer.WriteName("HoverText");
			proxyContext.BeginPerformanceMarker("HoverText");
			DataConverter.WriteString(writer, val.HoverText, proxyContext);
			proxyContext.EndPerformanceMarker("HoverText");
			CheckBlockedGetProperty("IsDeprecated", proxyContext);
			writer.WriteName("IsDeprecated");
			proxyContext.BeginPerformanceMarker("IsDeprecated");
			DataConverter.WriteBoolean(writer, val.IsDeprecated, proxyContext);
			proxyContext.EndPerformanceMarker("IsDeprecated");
			CheckBlockedGetProperty("IsPinned", proxyContext);
			writer.WriteName("IsPinned");
			proxyContext.BeginPerformanceMarker("IsPinned");
			DataConverter.WriteBoolean(writer, val.IsPinned, proxyContext);
			proxyContext.EndPerformanceMarker("IsPinned");
			CheckBlockedGetProperty("IsPinnedRoot", proxyContext);
			writer.WriteName("IsPinnedRoot");
			proxyContext.BeginPerformanceMarker("IsPinnedRoot");
			DataConverter.WriteBoolean(writer, val.IsPinnedRoot, proxyContext);
			proxyContext.EndPerformanceMarker("IsPinnedRoot");
			CheckBlockedGetProperty("SimpleLinkUrl", proxyContext);
			writer.WriteName("SimpleLinkUrl");
			proxyContext.BeginPerformanceMarker("SimpleLinkUrl");
			DataConverter.WriteString(writer, val.SimpleLinkUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SimpleLinkUrl");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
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

	private static NavigationTerm GetAsEditable_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		TaxonomySession taxonomySession = argument.ConvertTo<TaxonomySession>();
		return target.GetAsEditable(taxonomySession);
	}

	private static NavigationTerm GetWithNewView_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetView val = argument.ConvertTo<NavigationTermSetView>();
		return target.GetWithNewView(val);
	}

	private static string GetResolvedTargetUrl_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string[] array = argument.ConvertTo<string[]>();
		return target.GetResolvedTargetUrl(text, array);
	}

	private static string GetResolvedTargetUrlWithoutQuery_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetResolvedTargetUrlWithoutQuery();
	}

	private static string GetResolvedAssociatedFolderUrl_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetResolvedAssociatedFolderUrl();
	}

	private static string GetWebRelativeFriendlyUrl_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetWebRelativeFriendlyUrl();
	}

	private static NavigationTermCollectionCsom GetAllParentTerms_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetAllParentTerms();
	}

	private static Term GetTaxonomyTerm_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetTaxonomyTerm();
	}

	private static void Move_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTermSetItem val = argument.ConvertTo<NavigationTermSetItem>();
		target.Move(val);
	}

	private static void DeleteObject_MethodProxy(NavigationTerm target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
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
		case "GetResolvedTargetUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedTargetUrl", proxyContext);
			return GetResolvedTargetUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetResolvedTargetUrlWithoutQuery":
			isVoid = false;
			CheckBlockedMethod("GetResolvedTargetUrlWithoutQuery", proxyContext);
			return GetResolvedTargetUrlWithoutQuery_MethodProxy(val, xmlargs, proxyContext);
		case "GetResolvedAssociatedFolderUrl":
			isVoid = false;
			CheckBlockedMethod("GetResolvedAssociatedFolderUrl", proxyContext);
			return GetResolvedAssociatedFolderUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebRelativeFriendlyUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebRelativeFriendlyUrl", proxyContext);
			return GetWebRelativeFriendlyUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetAllParentTerms":
			isVoid = false;
			CheckBlockedMethod("GetAllParentTerms", proxyContext);
			return GetAllParentTerms_MethodProxy(val, xmlargs, proxyContext);
		case "GetTaxonomyTerm":
			isVoid = false;
			CheckBlockedMethod("GetTaxonomyTerm", proxyContext);
			return GetTaxonomyTerm_MethodProxy(val, xmlargs, proxyContext);
		case "Move":
			isVoid = true;
			CheckBlockedMethod("Move", proxyContext);
			Move_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static NavigationTerm GetAsResolvedByWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Term term = argument.ConvertTo<Term>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return NavigationTerm.GetAsResolvedByWeb(term, val, text);
	}

	private static NavigationTerm GetAsResolvedByView_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Term term = argument.ConvertTo<Term>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		NavigationTermSetView val = argument.ConvertTo<NavigationTermSetView>();
		return NavigationTerm.GetAsResolvedByView(term, val);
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
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationTerm val = (NavigationTerm)((target is NavigationTerm) ? target : null);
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
		case "AssociatedFolderUrl":
			CheckBlockedSetProperty("AssociatedFolderUrl", proxyContext);
			val.AssociatedFolderUrl = node.ConvertTo<string>();
			break;
		case "CategoryImageUrl":
			CheckBlockedSetProperty("CategoryImageUrl", proxyContext);
			val.CategoryImageUrl = node.ConvertTo<string>();
			break;
		case "ExcludeFromCurrentNavigation":
			CheckBlockedSetProperty("ExcludeFromCurrentNavigation", proxyContext);
			val.ExcludeFromCurrentNavigation = node.ConvertTo<bool>();
			break;
		case "ExcludeFromGlobalNavigation":
			CheckBlockedSetProperty("ExcludeFromGlobalNavigation", proxyContext);
			val.ExcludeFromGlobalNavigation = node.ConvertTo<bool>();
			break;
		case "HoverText":
			CheckBlockedSetProperty("HoverText", proxyContext);
			val.HoverText = node.ConvertTo<string>();
			break;
		case "SimpleLinkUrl":
			CheckBlockedSetProperty("SimpleLinkUrl", proxyContext);
			val.SimpleLinkUrl = node.ConvertTo<string>();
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
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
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
			Name = "GetAllParentTerms",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAllParentTerms",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermCollectionCsom),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetAsEditable",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAsEditable",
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
			ReturnType = typeof(NavigationTerm),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "term",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Term),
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
			ReturnType = typeof(NavigationTerm),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "term",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Term),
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
			Name = "GetResolvedAssociatedFolderUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetResolvedAssociatedFolderUrl",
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
			Name = "GetResolvedTargetUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetResolvedTargetUrl",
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "remainingUrlSegments",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetResolvedTargetUrlWithoutQuery",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetResolvedTargetUrlWithoutQuery",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetTaxonomyTerm",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTaxonomyTerm",
			WildcardPath = false,
			ReturnType = typeof(Term),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetWebRelativeFriendlyUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetWebRelativeFriendlyUrl",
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
			Name = "GetWithNewView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetWithNewView",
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
			Name = "newView",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationTermSetView),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Move",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Move",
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
			Name = "newParent",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationTermSetItem),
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
			Name = "AssociatedFolderUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociatedFolderUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CatalogTargetUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CatalogTargetUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CategoryImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CategoryImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludedProviders",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(NavigationTermProviderNameCollectionCsom),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ExcludedProvidersCsom",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludeFromCurrentNavigation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeFromCurrentNavigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludeFromGlobalNavigation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeFromGlobalNavigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FriendlyUrlSegment",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FriendlyUrlSegment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HoverText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HoverText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDeprecated",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDeprecated",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPinned",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPinned",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPinnedRoot",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPinnedRoot",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Parent",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(NavigationTerm),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Parent",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SimpleLinkUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SimpleLinkUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TargetUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomizableString),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TargetUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TermSet",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(NavigationTermSet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TermSet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
