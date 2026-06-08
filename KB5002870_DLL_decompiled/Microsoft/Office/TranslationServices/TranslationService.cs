using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.TranslationServices.Parsing;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("05e8e077-5a26-40da-a6da-7ac1f0a2d68c")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TranslationService : SPIisWebService, IServiceAdministration
{
	private static Type[] sm_parsers = new Type[4]
	{
		typeof(WordParser),
		typeof(HtmlParser),
		typeof(PlainTextParser),
		typeof(XliffParser)
	};

	private static Dictionary<string, Type> sm_extensions = null;

	public override string TypeName => ResourceHelper.GetString(LocStringId.TranslationServiceTypeName);

	public override string Description => ResourceHelper.GetString(LocStringId.TranslationServiceDescription);

	public TranslationService()
	{
	}

	internal TranslationService(string name, SPFarm farm)
		: base(farm)
	{
	}

	public override void Update()
	{
		((SPIisWebService)this).Update();
		SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		if (serviceApplicationType != typeof(TranslationServiceApplication))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplicationType");
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137230u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Creating or returning service application named '{0}'", name);
		TranslationServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<TranslationServiceApplication>(name);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			Microsoft.Office.ConversionServices.Log.TraceTag(137231u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T} already exists", value);
			return (SPServiceApplication)(object)value;
		}
		SPDatabaseParameters dbParams = SPDatabaseParameters.CreateParameters(ResourceHelper.GetString(LocStringId.DefaultDatabaseName), (SPDatabaseParameterOptions)1);
		value = ConversionServiceApplication.Create(name, this, dbParams, provisioningContext.IisWebServiceApplicationPool);
		Microsoft.Office.ConversionServices.Log.TraceTag(137232u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "Creation of {0:T} succeeded", value);
		DetectWebProxyAddress(value);
		return (SPServiceApplication)(object)value;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		TranslationServiceApplication translationServiceApplication = serviceApplication as TranslationServiceApplication;
		if ((SPPersistedObject)(object)translationServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplication");
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137233u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Creating or returning service application proxy named '{0}' for {1:T}", name, translationServiceApplication);
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)this).Farm.ServiceProxies).GetValue<TranslationServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.ServiceNotFound_Farm));
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137234u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Using {0:T}", value);
		TranslationServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<TranslationServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			Microsoft.Office.ConversionServices.Log.TraceTag(137235u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T} already exists", value2);
			return (SPServiceApplicationProxy)(object)value2;
		}
		value2 = ConversionServiceApplicationProxy.Create(name, value, ((SPIisWebServiceApplication)translationServiceApplication).Uri);
		Microsoft.Office.ConversionServices.Log.TraceTag(137236u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Creation of {0:T} succeeded", value2);
		return (SPServiceApplicationProxy)(object)value2;
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (serviceApplicationType != typeof(TranslationServiceApplication))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplicationType");
		}
		return new SPPersistedTypeDescription(ResourceHelper.GetString(LocStringId.DefaultServiceAppName), ResourceHelper.GetString(LocStringId.ServiceAppTypeDescription));
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(TranslationServiceApplication) };
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (serviceApplicationType != typeof(TranslationServiceApplication))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplicationType");
		}
		return new SPAdministrationLink("/_admin/TranslationServiceCreate.aspx");
	}

	internal static IEnumerable<Type> EnumerateParsers()
	{
		return sm_parsers;
	}

	public static IEnumerable<string> EnumerateFileExtensions()
	{
		PopulateExtensions();
		return sm_extensions.Keys;
	}

	internal static Type GetParserForFileExtension(string extension)
	{
		PopulateExtensions();
		if (!sm_extensions.TryGetValue(extension, out var value))
		{
			return null;
		}
		return value;
	}

	internal static bool IsBinaryFileExtension(string extension)
	{
		Type parserForFileExtension = GetParserForFileExtension(extension);
		if (parserForFileExtension != null)
		{
			return parserForFileExtension.Equals(typeof(WordParser));
		}
		return false;
	}

	internal static uint GetExtensionIndex(string extension)
	{
		if (extension[0] == '.')
		{
			extension = extension.Substring(1);
		}
		extension = extension.ToLowerInvariant();
		return extension switch
		{
			"docx" => 1u, 
			"doc" => 2u, 
			"docm" => 3u, 
			"dotx" => 4u, 
			"dotm" => 5u, 
			"dot" => 6u, 
			"rtf" => 7u, 
			"html" => 8u, 
			"htm" => 9u, 
			"aspx" => 10u, 
			"ascx" => 11u, 
			"xhtml" => 12u, 
			"xhtm" => 13u, 
			"txt" => 14u, 
			"xlf" => 15u, 
			_ => 0u, 
		};
	}

	private static void PopulateExtensions()
	{
		if (sm_extensions != null)
		{
			return;
		}
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		Type[] array = sm_parsers;
		foreach (Type type in array)
		{
			IDocumentParser documentParser = (IDocumentParser)Activator.CreateInstance(type);
			foreach (string supportedFileExtension in documentParser.SupportedFileExtensions)
			{
				dictionary[supportedFileExtension] = type;
			}
		}
		Interlocked.CompareExchange(ref sm_extensions, dictionary, null);
	}

	private void DetectWebProxyAddress(TranslationServiceApplication serviceApp)
	{
		Microsoft.Office.ConversionServices.Log.TraceTag(315538u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Detecting web proxy for {0:T}", serviceApp);
		Uri uri = null;
		try
		{
			uri = WebRequest.GetSystemWebProxy().GetProxy(new Uri(serviceApp.MachineTranslationAddress));
		}
		catch (WebException)
		{
		}
		if (uri != null && string.Compare(uri.ToString(), serviceApp.MachineTranslationAddress, StringComparison.OrdinalIgnoreCase) != 0)
		{
			Microsoft.Office.ConversionServices.Log.TraceTag(315539u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "Setting web proxy for {0:T} to {1}", serviceApp, uri.ToString());
			try
			{
				serviceApp.MachineTranslationWebProxyAddress = uri.ToString();
				((SPPersistedObject)serviceApp).Update();
				return;
			}
			catch (ArgumentException)
			{
				return;
			}
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(315540u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Verbose, "No web proxy detected for {0:T}", serviceApp);
	}

	internal void RunLanguageTimerJob()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		LanguageJob languageJob = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)this).JobDefinitions).GetValue<LanguageJob>("LanguageTimerJob");
		if ((SPPersistedObject)(object)languageJob == (SPPersistedObject)null)
		{
			languageJob = new LanguageJob("LanguageTimerJob", this);
			((SPJobDefinition)languageJob).Schedule = (SPSchedule)new SPWeeklySchedule();
			((SPPersistedObject)languageJob).Update();
		}
		((SPJobDefinition)languageJob).RunNow();
	}
}
