using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SitePage), TargetTypeId = "{f03ba8fb-d55e-4745-8eb1-d6ade479311b}")]
internal class SitePageServerStub : SitePageMetadataServerStub
{
	private static string[] s_valueProperties = new string[4] { "AlternativeUrlMap", "CanvasContent1", "CanvasJson1", "LayoutWebpartsContent" };

	private static string[] s_refProperties = new string[0];

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[1] { "CanvasJson1" };

	private static Guid s_targetTypeId = new Guid("{f03ba8fb-d55e-4745-8eb1-d6ade479311b}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SitePage);

	protected override Type TargetBaseType => typeof(SitePageMetadata);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SitePage";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "Delete";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static void Delete_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static bool CheckOut_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.CheckOut();
	}

	private static SitePage DiscardPage_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DiscardPage();
	}

	private static SitePage CheckoutPage_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.CheckoutPage();
	}

	private static bool Publish_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Publish();
	}

	private static bool PromoteToNews_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.PromoteToNews();
	}

	private static bool DemoteFromNews_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DemoteFromNews();
	}

	private static bool SaveDraft_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SitePageFieldsData val = DataConverter.GetObject<SitePageFieldsData>(argument, proxyContext);
		return target.SaveDraft(val);
	}

	private static void Update_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void SavePage_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		target.SavePage(stream);
	}

	private static bool SavePageAsDraft_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.SavePageAsDraft(stream);
	}

	private static SitePage Copy_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Copy();
	}

	private static void SharePagePreviewByEmail_MethodProxy(SitePage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SharePagePreviewByEmailFieldsData val = DataConverter.GetObject<SharePagePreviewByEmailFieldsData>(argument, proxyContext);
		target.SharePagePreviewByEmail(val);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePage val = (SitePage)((target is SitePage) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CheckOut":
			isVoid = false;
			CheckBlockedMethod("CheckOut", proxyContext);
			return CheckOut_MethodProxy(val, xmlargs, proxyContext);
		case "DiscardPage":
			isVoid = false;
			CheckBlockedMethod("DiscardPage", proxyContext);
			return DiscardPage_MethodProxy(val, xmlargs, proxyContext);
		case "CheckoutPage":
			isVoid = false;
			CheckBlockedMethod("CheckoutPage", proxyContext);
			return CheckoutPage_MethodProxy(val, xmlargs, proxyContext);
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(val, xmlargs, proxyContext);
		case "PromoteToNews":
			isVoid = false;
			CheckBlockedMethod("PromoteToNews", proxyContext);
			return PromoteToNews_MethodProxy(val, xmlargs, proxyContext);
		case "DemoteFromNews":
			isVoid = false;
			CheckBlockedMethod("DemoteFromNews", proxyContext);
			return DemoteFromNews_MethodProxy(val, xmlargs, proxyContext);
		case "SaveDraft":
			isVoid = false;
			CheckBlockedMethod("SaveDraft", proxyContext);
			return SaveDraft_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SavePage":
			isVoid = true;
			CheckBlockedMethod("SavePage", proxyContext);
			SavePage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SavePageAsDraft":
			isVoid = false;
			CheckBlockedMethod("SavePageAsDraft", proxyContext);
			return SavePageAsDraft_MethodProxy(val, xmlargs, proxyContext);
		case "Copy":
			isVoid = false;
			CheckBlockedMethod("Copy", proxyContext);
			return Copy_MethodProxy(val, xmlargs, proxyContext);
		case "SharePagePreviewByEmail":
			isVoid = true;
			CheckBlockedMethod("SharePagePreviewByEmail", proxyContext);
			SharePagePreviewByEmail_MethodProxy(val, xmlargs, proxyContext);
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
		SitePage val = (SitePage)((target is SitePage) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AlternativeUrlMap":
			CheckBlockedGetProperty("AlternativeUrlMap", proxyContext);
			return val.AlternativeUrlMap;
		case "CanvasContent1":
			CheckBlockedGetProperty("CanvasContent1", proxyContext);
			return val.CanvasContent1;
		case "CanvasJson1":
			CheckBlockedGetProperty("CanvasJson1", proxyContext);
			return val.CanvasJson1;
		case "LayoutWebpartsContent":
			CheckBlockedGetProperty("LayoutWebpartsContent", proxyContext);
			return val.LayoutWebpartsContent;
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
		SitePage val = (SitePage)((target is SitePage) ? target : null);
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
		case "CanvasContent1":
			CheckBlockedSetProperty("CanvasContent1", proxyContext);
			val.CanvasContent1 = DataConverter.ToString(node, proxyContext);
			break;
		case "CanvasJson1":
			CheckBlockedSetProperty("CanvasJson1", proxyContext);
			val.CanvasJson1 = DataConverter.ToString(node, proxyContext);
			break;
		case "LayoutWebpartsContent":
			CheckBlockedSetProperty("LayoutWebpartsContent", proxyContext);
			val.LayoutWebpartsContent = DataConverter.ToString(node, proxyContext);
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
		SitePage val = (SitePage)((target is SitePage) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AlternativeUrlMap":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlternativeUrlMap", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AlternativeUrlMap, proxyContext);
			break;
		case "CanvasContent1":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanvasContent1", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CanvasContent1, proxyContext);
			break;
		case "CanvasJson1":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanvasJson1", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CanvasJson1, proxyContext);
			break;
		case "LayoutWebpartsContent":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LayoutWebpartsContent", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LayoutWebpartsContent, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SitePage val = (SitePage)((target is SitePage) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AlternativeUrlMap", proxyContext);
			writer.WriteName("AlternativeUrlMap");
			proxyContext.BeginPerformanceMarker("AlternativeUrlMap");
			DataConverter.WriteString(writer, val.AlternativeUrlMap, proxyContext);
			proxyContext.EndPerformanceMarker("AlternativeUrlMap");
			CheckBlockedGetProperty("CanvasContent1", proxyContext);
			writer.WriteName("CanvasContent1");
			proxyContext.BeginPerformanceMarker("CanvasContent1");
			DataConverter.WriteString(writer, val.CanvasContent1, proxyContext);
			proxyContext.EndPerformanceMarker("CanvasContent1");
			CheckBlockedGetProperty("LayoutWebpartsContent", proxyContext);
			writer.WriteName("LayoutWebpartsContent");
			proxyContext.BeginPerformanceMarker("LayoutWebpartsContent");
			DataConverter.WriteString(writer, val.LayoutWebpartsContent, proxyContext);
			proxyContext.EndPerformanceMarker("LayoutWebpartsContent");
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

	private static void Delete_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static bool CheckOut_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.CheckOut();
	}

	private static SitePage DiscardPage_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DiscardPage();
	}

	private static SitePage CheckoutPage_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.CheckoutPage();
	}

	private static bool Publish_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Publish();
	}

	private static bool PromoteToNews_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.PromoteToNews();
	}

	private static bool DemoteFromNews_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DemoteFromNews();
	}

	private static bool SaveDraft_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SitePageFieldsData val = argument.ConvertTo<SitePageFieldsData>();
		return target.SaveDraft(val);
	}

	private static void Update_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void SavePage_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		target.SavePage(stream);
	}

	private static bool SavePageAsDraft_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.SavePageAsDraft(stream);
	}

	private static SitePage Copy_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Copy();
	}

	private static void SharePagePreviewByEmail_MethodProxy(SitePage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SharePagePreviewByEmailFieldsData val = argument.ConvertTo<SharePagePreviewByEmailFieldsData>();
		target.SharePagePreviewByEmail(val);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePage val = (SitePage)((target is SitePage) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Delete":
			isVoid = true;
			CheckBlockedMethod("Delete", proxyContext);
			Delete_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CheckOut":
			isVoid = false;
			CheckBlockedMethod("CheckOut", proxyContext);
			return CheckOut_MethodProxy(val, xmlargs, proxyContext);
		case "DiscardPage":
			isVoid = false;
			CheckBlockedMethod("DiscardPage", proxyContext);
			return DiscardPage_MethodProxy(val, xmlargs, proxyContext);
		case "CheckoutPage":
			isVoid = false;
			CheckBlockedMethod("CheckoutPage", proxyContext);
			return CheckoutPage_MethodProxy(val, xmlargs, proxyContext);
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(val, xmlargs, proxyContext);
		case "PromoteToNews":
			isVoid = false;
			CheckBlockedMethod("PromoteToNews", proxyContext);
			return PromoteToNews_MethodProxy(val, xmlargs, proxyContext);
		case "DemoteFromNews":
			isVoid = false;
			CheckBlockedMethod("DemoteFromNews", proxyContext);
			return DemoteFromNews_MethodProxy(val, xmlargs, proxyContext);
		case "SaveDraft":
			isVoid = false;
			CheckBlockedMethod("SaveDraft", proxyContext);
			return SaveDraft_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SavePage":
			isVoid = true;
			CheckBlockedMethod("SavePage", proxyContext);
			SavePage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SavePageAsDraft":
			isVoid = false;
			CheckBlockedMethod("SavePageAsDraft", proxyContext);
			return SavePageAsDraft_MethodProxy(val, xmlargs, proxyContext);
		case "Copy":
			isVoid = false;
			CheckBlockedMethod("Copy", proxyContext);
			return Copy_MethodProxy(val, xmlargs, proxyContext);
		case "SharePagePreviewByEmail":
			isVoid = true;
			CheckBlockedMethod("SharePagePreviewByEmail", proxyContext);
			SharePagePreviewByEmail_MethodProxy(val, xmlargs, proxyContext);
			return null;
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
		SitePage val = (SitePage)((target is SitePage) ? target : null);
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
		case "CanvasContent1":
			CheckBlockedSetProperty("CanvasContent1", proxyContext);
			val.CanvasContent1 = node.ConvertTo<string>();
			break;
		case "CanvasJson1":
			CheckBlockedSetProperty("CanvasJson1", proxyContext);
			val.CanvasJson1 = node.ConvertTo<string>();
			break;
		case "LayoutWebpartsContent":
			CheckBlockedSetProperty("LayoutWebpartsContent", proxyContext);
			val.LayoutWebpartsContent = node.ConvertTo<string>();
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
			Name = "CheckOut",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CheckOut",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "CheckoutPage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CheckoutPage",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Copy",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Copy",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Delete",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "DemoteFromNews",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DemoteFromNews",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "DiscardPage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DiscardPage",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "PromoteToNews",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "PromoteToNews",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "Publish",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Publish",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "SaveDraft",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SaveDraft",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sitePage",
			RESTfulParameterSource = RESTfulParameterSource.Body,
			ParameterType = typeof(SitePageFieldsData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SavePage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SavePage",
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
			Name = "pageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SavePageAsDraft",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SavePageAsDraft",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SharePagePreviewByEmail",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SharePagePreviewByEmail",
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
			Name = "sharePagePreviewByEmailData",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SharePagePreviewByEmailFieldsData),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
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
			Name = "AlternativeUrlMap",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AlternativeUrlMap",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanvasContent1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanvasContent1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanvasJson1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CanvasJson1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LayoutWebpartsContent",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LayoutWebpartsContent",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
