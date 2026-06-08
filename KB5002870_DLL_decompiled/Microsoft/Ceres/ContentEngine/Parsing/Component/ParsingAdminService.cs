using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.ContentEngine.Util.Deployment;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.CoreServices.Utils.Assemblies.AssemblyCreator;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.DocParsing.Runtime.Core;
using Microsoft.Ceres.DocParsing.Runtime.FormatDetector;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

internal class ParsingAdminService : IParsingAdminService
{
	private const string ComponentName = "ParsingAdminService - ";

	private const string ParserClientView = "Microsoft.ClientResourceView.Parser";

	private const string ParserClientViewDll = "Microsoft.ClientResourceView.Parser.dll";

	private static Predicate<IPackage> parserViewPredicate = (IPackage b) => b.HasPropertyWithValue("type", "clientview") && b.Name.Name.Equals("Microsoft.ClientResourceView.Parser") && b.HasPropertyWithValue("ClientViewName", "parser");

	private readonly object locker = new object();

	private readonly ParsingAdminComponent adminComponent;

	private readonly IPackageManager packageManager;

	private IFormatRegistry registry;

	private Version viewVersion;

	private Version registryPackageVersion;

	private bool isSaving;

	public ParsingAdminService(IPackageManager packageManager, ParsingAdminComponent adminComponent)
	{
		this.packageManager = packageManager;
		this.adminComponent = adminComponent;
		isSaving = false;
		LoadRegistryPackageFromClientView();
		packageManager.RegisterDeploymentCallback((Action<DeploymentNotificationAction>)Reconfigure, parserViewPredicate);
	}

	private void Reconfigure(DeploymentNotificationAction notification)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		if (isSaving)
		{
			return;
		}
		ULS.SendTraceTag(2216130u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Reconfiguring the document parsing admin service. New client view deployed '{0}'.", new object[1] { notification.Package.Name.Version });
		if ((int)notification.DeploymentType != 0)
		{
			ULS.SendTraceTag(2216131u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "ParsingAdminService - Unsupported notification for the document parsing client view: {0}.", new object[1] { notification.DeploymentType });
			return;
		}
		IPackage registryPackageInView = GetRegistryPackageInView(notification.Package);
		lock (locker)
		{
			viewVersion = notification.Package.Name.Version;
			registryPackageVersion = registryPackageInView.Name.Version;
			ULS.SendTraceTag(2216132u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Reloading format registry. View '{0}'. Format registry package '{1}'.", new object[2] { viewVersion, registryPackageVersion });
			registry = (IFormatRegistry)new FormatRegistry(registryPackageInView);
		}
	}

	private void LoadRegistryPackageFromClientView()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		IPackage parserClientView = GetParserClientView();
		viewVersion = parserClientView.Name.Version;
		IPackage registryPackageInView = GetRegistryPackageInView(parserClientView);
		registryPackageVersion = registryPackageInView.Name.Version;
		ULS.SendTraceTag(2216133u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Loading format registry. View '{0}'. Format registry package '{1}'.", new object[2] { viewVersion, registryPackageVersion });
		registry = (IFormatRegistry)new FormatRegistry(registryPackageInView);
	}

	private IPackage GetParserClientView()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<IPackage> source = packageManager.SelectPackages(parserViewPredicate, (SelectOptions)1);
		if (!source.Any())
		{
			throw new ConfigException(string.Format(CultureInfo.InvariantCulture, Resources.SF_FailedToLoadClientView, new object[1] { "Microsoft.ClientResourceView.Parser" }));
		}
		return source.First();
	}

	private IPackage GetRegistryPackageInView(IPackage viewPackage)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		foreach (IPackage referencedPackage in viewPackage.ReferencedPackages)
		{
			if (referencedPackage.Name.Name.Equals("Microsoft.DocParsing"))
			{
				return packageManager.Packages[referencedPackage.Name.FullName];
			}
		}
		throw new ConfigException(string.Format(CultureInfo.InvariantCulture, Resources.SF_PackageNotFountInClientView, new object[2] { "Microsoft.ClientResourceView.Parser", "Microsoft.DocParsing" }));
	}

	public void AddFilterBasedFormat(string id, string name, string mime, string extension)
	{
		lock (locker)
		{
			adminComponent.CheckPrimary();
			IFormatDescriptor val = default(IFormatDescriptor);
			bool flag = registry.TryGetFormat(id, ref val);
			if (flag && val.FormatHandlerBind != null && !val.FormatHandlerBind.IsUserDefined)
			{
				throw new InvalidOperationException(Resources.SF_CannotUpdateBuiltInFomatHandler);
			}
			if (flag)
			{
				registry.UpdateFormat(id, name, mime, extension, (DocumentClass)5);
			}
			else
			{
				registry.RegisterFormat(id, name, mime, extension, (DocumentClass)5);
			}
			registry.BindFormatHandler(id, "Microsoft.Ceres.DocParsing.FormatHandlers.Filter.FilterFormatHandler", (string)null);
			Save();
		}
		ULS.SendTraceTag(2216134u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Registered file format '{0}'.", new object[1] { id });
	}

	public void RemoveFormat(string formatId)
	{
		lock (locker)
		{
			adminComponent.CheckPrimary();
			IFormatDescriptor val = default(IFormatDescriptor);
			if (!registry.TryGetFormat(formatId, ref val))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_UnknownFormat, new object[1] { formatId }));
			}
			if (!val.IsUserDefined && val.FormatHandlerBind == null)
			{
				throw new InvalidOperationException(Resources.SF_CannotRemoveBuiltInFormat);
			}
			if (val.FormatHandlerBind != null && !val.FormatHandlerBind.IsUserDefined)
			{
				throw new InvalidOperationException(Resources.SF_CannotRemoveFormatBindToBuiltInFormatHandler);
			}
			if (val.IsUserDefined)
			{
				registry.UnregisterFormat(formatId);
			}
			else
			{
				registry.UnbindFormatHandler(formatId);
			}
			Save();
		}
		ULS.SendTraceTag(2216135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Unregistered file format '{0}'.", new object[1] { formatId });
	}

	public void EnableParsing(string formatId, bool enable)
	{
		lock (locker)
		{
			adminComponent.CheckPrimary();
			IFormatDescriptor val = default(IFormatDescriptor);
			if (!registry.TryGetFormat(formatId, ref val))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_UnknownFormat, new object[1] { formatId }));
			}
			if (val.FormatHandlerBind == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_EnableParsingNotSupported, new object[1] { formatId }));
			}
			registry.EnableParsing(formatId, enable);
			Save();
		}
	}

	public void SwitchParsing(string formatId, bool enable, bool parseWithIfilter)
	{
		lock (locker)
		{
			adminComponent.CheckPrimary();
			IFormatDescriptor val = default(IFormatDescriptor);
			if (!registry.TryGetFormat(formatId, ref val))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_UnknownFormat, new object[1] { formatId }));
			}
			if (val.FormatHandlerBind == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_EnableParsingNotSupported, new object[1] { formatId }));
			}
			if (parseWithIfilter)
			{
				registry.SwitchFormatToIFilter(formatId);
			}
			else
			{
				registry.ResetFormatToIFilterMapping(formatId);
			}
			registry.EnableParsing(formatId, enable);
			Save();
		}
	}

	public IFormatDescriptor GetFormat(string formatId)
	{
		IFormatDescriptor result = default(IFormatDescriptor);
		if (!registry.TryGetFormat(formatId, ref result))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_UnknownFormat, new object[1] { formatId }));
		}
		return result;
	}

	private void Save()
	{
		lock (locker)
		{
			isSaving = true;
			string text = null;
			try
			{
				text = SignerKey.GetKeyFile();
				IPackage val = CreateConfigurationPackage(text);
				IPackage val2 = UpdateClientView(val, text);
				viewVersion = val2.Name.Version;
				registryPackageVersion = val.Name.Version;
			}
			catch (Exception exc)
			{
				ULS.SendTraceTag(2216136u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingAdminService - Failed to save parsing configuration. Will reload configuration. {0}", new object[1] { LogUtils.FormatException(exc) });
				LoadRegistryPackageFromClientView();
				throw;
			}
			finally
			{
				isSaving = false;
				if (!string.IsNullOrEmpty(text))
				{
					SignerKey.Remove(text);
				}
			}
		}
	}

	private IPackage CreateConfigurationPackage(string keyFile)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		AssemblyCreatorParameters val = new AssemblyCreatorParameters();
		val.AssemblyName = new AssemblyName
		{
			Name = "Microsoft.DocParsing"
		};
		AssemblyCreatorParameters val2 = val;
		val2.AssemblyName.Version = new Version(registryPackageVersion.Major, registryPackageVersion.Minor, registryPackageVersion.Build, registryPackageVersion.Revision + 1);
		val2.AssemblyProperties["type"] = "DocParser";
		val2.AssemblyProperties["description"] = "Document parser configuration.";
		string text = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "Microsoft.DocParsing");
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, "FormatRegistry.xml");
		using (FileStream fileStream = new FileStream(text2, FileMode.Create))
		{
			registry.Persist((Stream)fileStream);
			fileStream.Flush(flushToDisk: true);
			fileStream.Close();
		}
		val2.OutputFile = text + ".dll";
		val2.KeyFileName = keyFile;
		AssemblyFactory.CreateAssembly(val2, new string[1] { text2 });
		val2.AssemblyName.Name += ".dll";
		packageManager.Deploy(val2.AssemblyName, val2.OutputFile);
		string newAssemblyName = "Microsoft.DocParsing, Version=" + val2.AssemblyName.Version;
		IPackage result = WaitForAssemblyToBeDeployed(newAssemblyName);
		ULS.SendTraceTag(2216137u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Format registry package deployed: '{0}'.", new object[1] { val2.AssemblyName.FullName });
		return result;
	}

	private IPackage WaitForAssemblyToBeDeployed(string newAssemblyName)
	{
		IPackage value = null;
		bool flag = false;
		for (int i = 0; i < 50; i++)
		{
			if (flag)
			{
				break;
			}
			flag = packageManager.Packages.TryGetValue(newAssemblyName, out value) && value != null;
			if (!flag)
			{
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(1.0));
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.SF_FailedToDeployConfig, new object[1] { newAssemblyName }));
		}
		return value;
	}

	private IPackage UpdateClientView(IPackage newPackage, string keyFile)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AssemblyCreatorParameters val = new AssemblyCreatorParameters();
		Assembly assembly = Assembly.ReflectionOnlyLoadFrom(new Uri(newPackage.Name.CodeBase).LocalPath);
		val.ReferencedAssemblies.Add(assembly);
		ULS.SendTraceTag(2216138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Deploying parser client view with registry package: {0}.", new object[1] { assembly.FullName });
		val.AssemblyProperties["ClientViewName"] = "parser";
		val.AssemblyProperties["type"] = "clientview";
		val.KeyFileName = keyFile;
		val.AssemblyName = new AssemblyName
		{
			Name = "Microsoft.ClientResourceView.Parser"
		};
		val.AssemblyName.Version = new Version(viewVersion.Major, viewVersion.Minor, viewVersion.Build, viewVersion.Revision + 1);
		string text = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
		Directory.CreateDirectory(text);
		val.OutputFile = Path.Combine(text, "Microsoft.ClientResourceView.Parser.dll");
		AssemblyFactory.CreateAssembly(val, new string[0]);
		val.AssemblyName.Name = "Microsoft.ClientResourceView.Parser.dll";
		packageManager.Deploy(val.AssemblyName, val.OutputFile);
		IPackage result = WaitForAssemblyToBeDeployed("Microsoft.ClientResourceView.Parser, Version=" + val.AssemblyName.Version);
		ULS.SendTraceTag(2216139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingAdminService - Parser client view deployed: '{0}'.", new object[1] { val.AssemblyName.FullName });
		return result;
	}

	public IList<IFormatDescriptor> ListSupportedFormats()
	{
		lock (locker)
		{
			return registry.Formats.Where((IFormatDescriptor format) => format.FormatHandlerBind != null).ToList();
		}
	}

	public IList<IFormatDescriptor> ListFormats()
	{
		lock (locker)
		{
			return registry.Formats.ToList();
		}
	}
}
