using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public sealed class SPContentDatabaseExtensionCollection : SPAutoSerializingObject, IEnumerable<SPContentDatabaseExtension>, IEnumerable
{
	[Persisted]
	private List<SPContentDatabaseExtension> m_extensions;

	private List<SPContentDatabaseExtension> Extensions
	{
		get
		{
			if (m_extensions == null)
			{
				ULS.SendTraceTag(3731482u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "m_extensions is not yet initialized");
				m_extensions = new List<SPContentDatabaseExtension>();
			}
			else
			{
				ULS.SendTraceTag(3731483u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Verbose, "m_extensions is already initialized");
			}
			return m_extensions;
		}
	}

	public void Add(SPContentDatabaseExtension extension)
	{
		if (extension == null)
		{
			throw new ArgumentNullException("extension");
		}
		ULS.SendTraceTag(3731484u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Adding extension {0}", extension.GetType().FullName);
		if (Extensions.Where((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType()).Count() > 0)
		{
			ULS.SendTraceTag(3731485u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "The extension already exists.");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionAlreadyRegistered", extension.GetType().FullName));
		}
		Extensions.Add(extension);
	}

	public void Remove(SPContentDatabaseExtension extension)
	{
		if (extension == null)
		{
			throw new ArgumentNullException("extension");
		}
		ULS.SendTraceTag(3731486u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Removing extension {0}", extension.GetType().FullName);
		if (Extensions.Where((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType()).Count() > 0)
		{
			Extensions.RemoveAll((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType());
			return;
		}
		ULS.SendTraceTag(3731487u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "The extension to be removed does not exist.");
		throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionNotRegistered", extension.GetType().FullName));
	}

	IEnumerator<SPContentDatabaseExtension> IEnumerable<SPContentDatabaseExtension>.GetEnumerator()
	{
		return Extensions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Extensions.GetEnumerator();
	}

	internal static void ThrowIfAnyNull<T>(IEnumerable<T> enumerable) where T : class
	{
		if (enumerable.Contains(null))
		{
			ULS.SendTraceTag(3731488u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "An extension type could not be loaded.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnSupportedContentDatabase"));
		}
	}

	internal static void ThrowIfAnyNotExtensionTypes(IEnumerable<Type> enumerable)
	{
		if (enumerable.Where((Type type) => !type.IsSubclassOf(typeof(SPContentDatabaseExtension))).Count() > 0)
		{
			ULS.SendTraceTag(3731489u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "A registered type was not an extension type.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnSupportedContentDatabase"));
		}
	}

	internal void ExecuteForAllExtensions(Action<SPContentDatabaseExtension> action, bool noThrow = false)
	{
		List<Exception> list = new List<Exception>();
		foreach (SPContentDatabaseExtension item2 in (IEnumerable<SPContentDatabaseExtension>)this)
		{
			try
			{
				if (item2 != null)
				{
					ULS.SendTraceTag(4317440u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Calling extension method for {0} on object {1}.", item2.GetType().Name, action.Target.ToString());
					action(item2);
				}
			}
			catch (AggregateException ex)
			{
				list.AddRange(ex.Flatten().InnerExceptions);
			}
			catch (Exception item)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Calling extension methods on object {0} failed with exception(s): {1}{2}", new object[3]
			{
				action.Target.ToString(),
				Environment.NewLine,
				string.Join(Environment.NewLine, list.Select((Exception e) => e.Message))
			});
			ULS.SendTraceTag(4317441u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, text);
			if (!noThrow)
			{
				throw new SPException(text);
			}
		}
	}

	internal void ProvisionAllLatestSchemas(SPContentDatabase database)
	{
		ProvisionSchemas(database, backwardCompatible: false);
	}

	internal void ProvisionAllPrebakedCompatibleSchemas(SPContentDatabase database)
	{
		ProvisionSchemas(database, backwardCompatible: true);
	}

	internal List<SPContentDatabaseTestResult> ValidateDatabaseExtensions(SPContentDatabase database, SPLog log)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		bool flag = log == null;
		ULS.SendTraceTag(3731491u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "log is null: {0}", flag.ToString(CultureInfo.InvariantCulture));
		using (new SPMonitoredScope("SPContentDatabaseExtensionCollection.ValidateDatabaseExtensions"))
		{
			List<SPContentDatabaseTestResult> list = new List<SPContentDatabaseTestResult>();
			foreach (SPContentDatabaseExtension extension in Extensions)
			{
				IEnumerable<SPContentDatabaseTestResult> enumerable;
				using (new SPMonitoredScope("SPContentDatabaseExtensionCollection.ValidateDatabaseExtensions - " + extension.GetType().FullName))
				{
					enumerable = extension.ValidatePreMount(database, log);
				}
				if (enumerable == null)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionReturnedInvalidValue", extension.GetType().FullName));
				}
				enumerable = enumerable.ToArray();
				ULS.SendTraceTag(3731520u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Found {0} results", enumerable.Count().ToString(CultureInfo.InvariantCulture));
				foreach (SPContentDatabaseTestResult item in enumerable)
				{
					if (item.Error)
					{
						ULS.SendTraceTag(3731521u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Extension {0} reported a failure in test {1}: {2}", extension.GetType().FullName, item.Category, item.Message);
					}
					else
					{
						ULS.SendTraceTag(3731522u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Extension {0} ran test {1} successfully.", extension.GetType().FullName, item.Category);
					}
				}
				list.AddRange(enumerable);
			}
			return list;
		}
	}

	internal bool TryGetByType(Type type, out SPContentDatabaseExtension outExtension)
	{
		outExtension = this.FirstOrDefault((SPContentDatabaseExtension extension) => extension.GetType() == type);
		return outExtension != null;
	}

	private static void SetSequenceVersion(SPContentDatabase database, SPContentDatabaseExtension extension, Version version)
	{
		Type mainSequenceType = extension.MainSequenceType;
		SPContentDatabaseExtensionUpgradeSequence sPContentDatabaseExtensionUpgradeSequence = (SPContentDatabaseExtensionUpgradeSequence)Activator.CreateInstance(mainSequenceType);
		sPContentDatabaseExtensionUpgradeSequence.Initialize(database);
		sPContentDatabaseExtensionUpgradeSequence.SetUpgradeVersion(sPContentDatabaseExtensionUpgradeSequence.Id, version);
	}

	private static Version GetVersionOfProvisionedSchema(bool backwardCompatible, SPContentDatabaseExtension extension)
	{
		if (backwardCompatible)
		{
			return extension.RestoredDatabaseVersion;
		}
		return extension.GetLatestVersionKnownToFarm();
	}

	private static void ProvisionSchema(SPContentDatabase database, bool backwardCompatible, SPContentDatabaseExtension extension)
	{
		if (backwardCompatible)
		{
			extension.ProvisionRestoredDatabaseCompatibleSchema(database);
		}
		else
		{
			extension.ProvisionLatestSchema(database);
		}
	}

	private void ProvisionSchemas(SPContentDatabase database, bool backwardCompatible)
	{
		ThrowIfAnyNull(this);
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)this)
		{
			ProvisionSchema(database, backwardCompatible, item);
			Version version = (item.Version = GetVersionOfProvisionedSchema(backwardCompatible, item));
			SetSequenceVersion(database, item, version);
		}
	}
}
