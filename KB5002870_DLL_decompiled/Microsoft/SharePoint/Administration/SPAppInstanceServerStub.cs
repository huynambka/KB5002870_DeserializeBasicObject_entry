using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

[ServerStub(typeof(SPAppInstance), TargetTypeId = "{211a55df-058b-4917-ac93-2b5e08b1a9fd}")]
internal class SPAppInstanceServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[15]
	{
		"AppPrincipalId", "AppWebFullUrl", "Id", "ImageFallbackUrl", "ImageUrl", "InError", "StartPage", "PackageFingerprint", "ProductId", "RemoteAppUrl",
		"SettingsPageUrl", "SiteId", "Status", "Title", "WebId"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{211a55df-058b-4917-ac93-2b5e08b1a9fd}");

	protected override Type TargetType => typeof(SPAppInstance);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppInstance";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static IList<SPAppInstanceErrorDetails> GetErrorDetails_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetErrorDetails();
	}

	private static Guid Uninstall_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Uninstall();
	}

	private static void Upgrade_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		target.Upgrade(stream);
	}

	private static bool CancelAllJobs_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.CancelAllJobs();
	}

	private static string GetAppDatabaseConnectionString_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetAppDatabaseConnectionString();
	}

	private static Guid Install_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Install();
	}

	private static Guid Recycle_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static Guid Restore_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Restore();
	}

	private static SPApp GetPreviousAppVersion_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetPreviousAppVersion();
	}

	private static void RetryAllJobs_MethodProxy(SPAppInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RetryAllJobs();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetErrorDetails":
			isVoid = false;
			CheckBlockedMethod("GetErrorDetails", proxyContext);
			return GetErrorDetails_MethodProxy(val, xmlargs, proxyContext);
		case "Uninstall":
			isVoid = false;
			CheckBlockedMethod("Uninstall", proxyContext);
			return Uninstall_MethodProxy(val, xmlargs, proxyContext);
		case "Upgrade":
			isVoid = true;
			CheckBlockedMethod("Upgrade", proxyContext);
			Upgrade_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CancelAllJobs":
			isVoid = false;
			CheckBlockedMethod("CancelAllJobs", proxyContext);
			return CancelAllJobs_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppDatabaseConnectionString":
			isVoid = false;
			CheckBlockedMethod("GetAppDatabaseConnectionString", proxyContext);
			return GetAppDatabaseConnectionString_MethodProxy(val, xmlargs, proxyContext);
		case "Install":
			isVoid = false;
			CheckBlockedMethod("Install", proxyContext);
			return Install_MethodProxy(val, xmlargs, proxyContext);
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "Restore":
			isVoid = false;
			CheckBlockedMethod("Restore", proxyContext);
			return Restore_MethodProxy(val, xmlargs, proxyContext);
		case "GetPreviousAppVersion":
			isVoid = false;
			CheckBlockedMethod("GetPreviousAppVersion", proxyContext);
			return GetPreviousAppVersion_MethodProxy(val, xmlargs, proxyContext);
		case "RetryAllJobs":
			isVoid = true;
			CheckBlockedMethod("RetryAllJobs", proxyContext);
			RetryAllJobs_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AppPrincipalId":
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			return val.AppPrincipalId;
		case "AppWebFullUrl":
			CheckBlockedGetProperty("AppWebFullUrl", proxyContext);
			return val.AppWebFullUrl;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "ImageFallbackUrl":
			CheckBlockedGetProperty("ImageFallbackUrl", proxyContext);
			return val.ImageFallbackUrl;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "InError":
			CheckBlockedGetProperty("InError", proxyContext);
			return val.InError;
		case "StartPage":
			CheckBlockedGetProperty("StartPage", proxyContext);
			return val.LaunchUrl;
		case "PackageFingerprint":
			CheckBlockedGetProperty("PackageFingerprint", proxyContext);
			return val.PackageFingerprint;
		case "ProductId":
			CheckBlockedGetProperty("ProductId", proxyContext);
			return val.ProductId;
		case "RemoteAppUrl":
			CheckBlockedGetProperty("RemoteAppUrl", proxyContext);
			return val.RemoteAppUrl;
		case "SettingsPageUrl":
			CheckBlockedGetProperty("SettingsPageUrl", proxyContext);
			return val.SettingsPageUrl;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "Status":
			CheckBlockedGetProperty("Status", proxyContext);
			return val.Status;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static string RetrieveAppDatabaseConnectionString_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPAppInstance.RetrieveAppDatabaseConnectionString();
	}

	private static SPAppIcon GetAppIcon_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = DataConverter.ToByteArray(argument, proxyContext);
		return SPAppInstance.GetAppIcon(val, guid, array);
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
		case "RetrieveAppDatabaseConnectionString":
			isVoid = false;
			CheckBlockedMethod("RetrieveAppDatabaseConnectionString", proxyContext);
			return RetrieveAppDatabaseConnectionString_MethodProxy(xmlargs, proxyContext);
		case "GetAppIcon":
			isVoid = false;
			CheckBlockedMethod("GetAppIcon", proxyContext);
			return GetAppIcon_MethodProxy(xmlargs, proxyContext);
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
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AppPrincipalId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AppPrincipalId, proxyContext);
			break;
		case "AppWebFullUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppWebFullUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.AppWebFullUrl, proxyContext);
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
		case "ImageFallbackUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageFallbackUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.ImageFallbackUrl, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.ImageUrl, proxyContext);
			break;
		case "InError":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InError", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.InError, proxyContext);
			break;
		case "StartPage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartPage", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.LaunchUrl, proxyContext);
			break;
		case "PackageFingerprint":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PackageFingerprint", proxyContext);
			flag = true;
			DataConverter.WriteByteArray(writer, val.PackageFingerprint, proxyContext);
			break;
		case "ProductId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProductId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ProductId, proxyContext);
			break;
		case "RemoteAppUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemoteAppUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.RemoteAppUrl, proxyContext);
			break;
		case "SettingsPageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SettingsPageUrl", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.SettingsPageUrl, proxyContext);
			break;
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			break;
		case "Status":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Status", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPAppInstanceStatus>(writer, val.Status, proxyContext);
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
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AppPrincipalId", proxyContext);
			writer.WriteName("AppPrincipalId");
			proxyContext.BeginPerformanceMarker("AppPrincipalId");
			DataConverter.WriteString(writer, val.AppPrincipalId, proxyContext);
			proxyContext.EndPerformanceMarker("AppPrincipalId");
			CheckBlockedGetProperty("AppWebFullUrl", proxyContext);
			writer.WriteName("AppWebFullUrl");
			proxyContext.BeginPerformanceMarker("AppWebFullUrl");
			DataConverter.WriteAsJson(writer, val.AppWebFullUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AppWebFullUrl");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImageFallbackUrl", proxyContext);
			writer.WriteName("ImageFallbackUrl");
			proxyContext.BeginPerformanceMarker("ImageFallbackUrl");
			DataConverter.WriteAsJson(writer, val.ImageFallbackUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageFallbackUrl");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteAsJson(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("InError", proxyContext);
			writer.WriteName("InError");
			proxyContext.BeginPerformanceMarker("InError");
			DataConverter.WriteBoolean(writer, val.InError, proxyContext);
			proxyContext.EndPerformanceMarker("InError");
			CheckBlockedGetProperty("StartPage", proxyContext);
			writer.WriteName("StartPage");
			proxyContext.BeginPerformanceMarker("StartPage");
			DataConverter.WriteAsJson(writer, val.LaunchUrl, proxyContext);
			proxyContext.EndPerformanceMarker("StartPage");
			CheckBlockedGetProperty("PackageFingerprint", proxyContext);
			writer.WriteName("PackageFingerprint");
			proxyContext.BeginPerformanceMarker("PackageFingerprint");
			DataConverter.WriteByteArray(writer, val.PackageFingerprint, proxyContext);
			proxyContext.EndPerformanceMarker("PackageFingerprint");
			CheckBlockedGetProperty("ProductId", proxyContext);
			writer.WriteName("ProductId");
			proxyContext.BeginPerformanceMarker("ProductId");
			DataConverter.WriteGuid(writer, val.ProductId, proxyContext);
			proxyContext.EndPerformanceMarker("ProductId");
			CheckBlockedGetProperty("RemoteAppUrl", proxyContext);
			writer.WriteName("RemoteAppUrl");
			proxyContext.BeginPerformanceMarker("RemoteAppUrl");
			DataConverter.WriteAsJson(writer, val.RemoteAppUrl, proxyContext);
			proxyContext.EndPerformanceMarker("RemoteAppUrl");
			CheckBlockedGetProperty("SettingsPageUrl", proxyContext);
			writer.WriteName("SettingsPageUrl");
			proxyContext.BeginPerformanceMarker("SettingsPageUrl");
			DataConverter.WriteAsJson(writer, val.SettingsPageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SettingsPageUrl");
			CheckBlockedGetProperty("SiteId", proxyContext);
			writer.WriteName("SiteId");
			proxyContext.BeginPerformanceMarker("SiteId");
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			proxyContext.EndPerformanceMarker("SiteId");
			CheckBlockedGetProperty("Status", proxyContext);
			writer.WriteName("Status");
			proxyContext.BeginPerformanceMarker("Status");
			DataConverter.WriteEnum<SPAppInstanceStatus>(writer, val.Status, proxyContext);
			proxyContext.EndPerformanceMarker("Status");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("WebId", proxyContext);
			writer.WriteName("WebId");
			proxyContext.BeginPerformanceMarker("WebId");
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			proxyContext.EndPerformanceMarker("WebId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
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

	private static IList<SPAppInstanceErrorDetails> GetErrorDetails_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetErrorDetails();
	}

	private static Guid Uninstall_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Uninstall();
	}

	private static void Upgrade_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		target.Upgrade(stream);
	}

	private static bool CancelAllJobs_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.CancelAllJobs();
	}

	private static string GetAppDatabaseConnectionString_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetAppDatabaseConnectionString();
	}

	private static Guid Install_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Install();
	}

	private static Guid Recycle_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static Guid Restore_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Restore();
	}

	private static SPApp GetPreviousAppVersion_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetPreviousAppVersion();
	}

	private static void RetryAllJobs_MethodProxy(SPAppInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RetryAllJobs();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppInstance val = (SPAppInstance)((target is SPAppInstance) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetErrorDetails":
			isVoid = false;
			CheckBlockedMethod("GetErrorDetails", proxyContext);
			return GetErrorDetails_MethodProxy(val, xmlargs, proxyContext);
		case "Uninstall":
			isVoid = false;
			CheckBlockedMethod("Uninstall", proxyContext);
			return Uninstall_MethodProxy(val, xmlargs, proxyContext);
		case "Upgrade":
			isVoid = true;
			CheckBlockedMethod("Upgrade", proxyContext);
			Upgrade_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CancelAllJobs":
			isVoid = false;
			CheckBlockedMethod("CancelAllJobs", proxyContext);
			return CancelAllJobs_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppDatabaseConnectionString":
			isVoid = false;
			CheckBlockedMethod("GetAppDatabaseConnectionString", proxyContext);
			return GetAppDatabaseConnectionString_MethodProxy(val, xmlargs, proxyContext);
		case "Install":
			isVoid = false;
			CheckBlockedMethod("Install", proxyContext);
			return Install_MethodProxy(val, xmlargs, proxyContext);
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "Restore":
			isVoid = false;
			CheckBlockedMethod("Restore", proxyContext);
			return Restore_MethodProxy(val, xmlargs, proxyContext);
		case "GetPreviousAppVersion":
			isVoid = false;
			CheckBlockedMethod("GetPreviousAppVersion", proxyContext);
			return GetPreviousAppVersion_MethodProxy(val, xmlargs, proxyContext);
		case "RetryAllJobs":
			isVoid = true;
			CheckBlockedMethod("RetryAllJobs", proxyContext);
			RetryAllJobs_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static string RetrieveAppDatabaseConnectionString_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPAppInstance.RetrieveAppDatabaseConnectionString();
	}

	private static SPAppIcon GetAppIcon_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = argument.ConvertTo<byte[]>();
		return SPAppInstance.GetAppIcon(val, guid, array);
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
		case "RetrieveAppDatabaseConnectionString":
			isVoid = false;
			CheckBlockedMethod("RetrieveAppDatabaseConnectionString", proxyContext);
			return RetrieveAppDatabaseConnectionString_MethodProxy(xmlargs, proxyContext);
		case "GetAppIcon":
			isVoid = false;
			CheckBlockedMethod("GetAppIcon", proxyContext);
			return GetAppIcon_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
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
			Name = "CancelAllJobs",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CancelAllJobs",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetAppDatabaseConnectionString",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetAppDatabaseConnectionString",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetAppIcon",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppIcon",
			WildcardPath = false,
			ReturnType = typeof(SPAppIcon),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "hostWeb",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appinstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "packageFingerprint",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(byte[]),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetErrorDetails",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetErrorDetails",
			WildcardPath = false,
			ReturnType = typeof(IList<SPAppInstanceErrorDetails>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetPreviousAppVersion",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPreviousAppVersion",
			WildcardPath = false,
			ReturnType = typeof(SPApp),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Install",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Install",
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
			Name = "Restore",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Restore",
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
			Name = "RetrieveAppDatabaseConnectionString",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "RetrieveAppDatabaseConnectionString",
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
			Name = "RetryAllJobs",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RetryAllJobs",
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
			Name = "Uninstall",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Uninstall",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "Upgrade",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Upgrade",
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
			Name = "appPackageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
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
			Name = "AppPrincipalId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppPrincipalId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppWebFullUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppWebFullUrl",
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
			Name = "ImageFallbackUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageFallbackUrl",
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
			PropertyType = typeof(Uri),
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
			Name = "InError",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "InError",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartPage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LaunchUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PackageFingerprint",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(byte[]),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PackageFingerprint",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProductId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProductId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemoteAppUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RemoteAppUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SettingsPageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SettingsPageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppInstanceStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPAppInstanceStatus)0,
			OriginalName = "Status",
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
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
