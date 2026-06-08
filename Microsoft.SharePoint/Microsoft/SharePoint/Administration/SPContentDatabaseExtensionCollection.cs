using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000627 RID: 1575
	[Serializable]
	public sealed class SPContentDatabaseExtensionCollection : SPAutoSerializingObject, IEnumerable<SPContentDatabaseExtension>, IEnumerable
	{
		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06003E86 RID: 16006 RVA: 0x001FD28C File Offset: 0x001FB48C
		private List<SPContentDatabaseExtension> Extensions
		{
			get
			{
				if (this.m_extensions == null)
				{
					ULS.SendTraceTag(3731482U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "m_extensions is not yet initialized");
					this.m_extensions = new List<SPContentDatabaseExtension>();
				}
				else
				{
					ULS.SendTraceTag(3731483U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Verbose, "m_extensions is already initialized");
				}
				return this.m_extensions;
			}
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x001FD300 File Offset: 0x001FB500
		public void Add(SPContentDatabaseExtension extension)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			ULS.SendTraceTag(3731484U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Adding extension {0}", new object[] { extension.GetType().FullName });
			if (this.Extensions.Where<SPContentDatabaseExtension>((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType()).Count<SPContentDatabaseExtension>() > 0)
			{
				ULS.SendTraceTag(3731485U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "The extension already exists.");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionAlreadyRegistered", new object[] { extension.GetType().FullName }));
			}
			this.Extensions.Add(extension);
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x001FD40C File Offset: 0x001FB60C
		public void Remove(SPContentDatabaseExtension extension)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			ULS.SendTraceTag(3731486U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Removing extension {0}", new object[] { extension.GetType().FullName });
			if (this.Extensions.Where<SPContentDatabaseExtension>((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType()).Count<SPContentDatabaseExtension>() > 0)
			{
				this.Extensions.RemoveAll((SPContentDatabaseExtension storedExtension) => storedExtension.GetType() == extension.GetType());
				return;
			}
			ULS.SendTraceTag(3731487U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "The extension to be removed does not exist.");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionNotRegistered", new object[] { extension.GetType().FullName }));
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x001FD4EE File Offset: 0x001FB6EE
		IEnumerator<SPContentDatabaseExtension> IEnumerable<SPContentDatabaseExtension>.GetEnumerator()
		{
			return this.Extensions.GetEnumerator();
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x001FD500 File Offset: 0x001FB700
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Extensions.GetEnumerator();
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x001FD514 File Offset: 0x001FB714
		internal static void ThrowIfAnyNull<T>(IEnumerable<T> enumerable) where T : class
		{
			if (enumerable.Contains(default(T)))
			{
				ULS.SendTraceTag(3731488U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "An extension type could not be loaded.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnSupportedContentDatabase", new object[0]));
			}
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x001FD578 File Offset: 0x001FB778
		internal static void ThrowIfAnyNotExtensionTypes(IEnumerable<Type> enumerable)
		{
			if (enumerable.Where<Type>((Type type) => !type.IsSubclassOf(typeof(SPContentDatabaseExtension))).Count<Type>() > 0)
			{
				ULS.SendTraceTag(3731489U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "A registered type was not an extension type.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnSupportedContentDatabase", new object[0]));
			}
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x001FD5EC File Offset: 0x001FB7EC
		internal void ExecuteForAllExtensions(Action<SPContentDatabaseExtension> action, bool noThrow = false)
		{
			List<Exception> list = new List<Exception>();
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)this))
			{
				try
				{
					if (spcontentDatabaseExtension != null)
					{
						ULS.SendTraceTag(4317440U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Calling extension method for {0} on object {1}.", new object[]
						{
							spcontentDatabaseExtension.GetType().Name,
							action.Target.ToString()
						});
						action(spcontentDatabaseExtension);
					}
				}
				catch (AggregateException ex)
				{
					list.AddRange(ex.Flatten().InnerExceptions);
				}
				catch (Exception ex2)
				{
					list.Add(ex2);
				}
			}
			if (list.Count > 0)
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				string text = "Calling extension methods on object {0} failed with exception(s): {1}{2}";
				object[] array = new object[3];
				array[0] = action.Target.ToString();
				array[1] = Environment.NewLine;
				array[2] = string.Join(Environment.NewLine, list.Select<Exception, string>((Exception e) => e.Message));
				string text2 = string.Format(invariantCulture, text, array);
				ULS.SendTraceTag(4317441U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, text2);
				if (!noThrow)
				{
					throw new SPException(text2);
				}
			}
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x001FD748 File Offset: 0x001FB948
		internal void ProvisionAllLatestSchemas(SPContentDatabase database)
		{
			this.ProvisionSchemas(database, false);
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x001FD752 File Offset: 0x001FB952
		internal void ProvisionAllPrebakedCompatibleSchemas(SPContentDatabase database)
		{
			this.ProvisionSchemas(database, true);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x001FD75C File Offset: 0x001FB95C
		internal List<SPContentDatabaseTestResult> ValidateDatabaseExtensions(SPContentDatabase database, SPLog log)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			bool flag = log == null;
			ULS.SendTraceTag(3731491U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "log is null: {0}", new object[] { flag.ToString(CultureInfo.InvariantCulture) });
			List<SPContentDatabaseTestResult> list2;
			using (new SPMonitoredScope("SPContentDatabaseExtensionCollection.ValidateDatabaseExtensions"))
			{
				List<SPContentDatabaseTestResult> list = new List<SPContentDatabaseTestResult>();
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension in this.Extensions)
				{
					IEnumerable<SPContentDatabaseTestResult> enumerable;
					using (new SPMonitoredScope("SPContentDatabaseExtensionCollection.ValidateDatabaseExtensions - " + spcontentDatabaseExtension.GetType().FullName))
					{
						enumerable = spcontentDatabaseExtension.ValidatePreMount(database, log);
					}
					if (enumerable == null)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExtensionReturnedInvalidValue", new object[] { spcontentDatabaseExtension.GetType().FullName }));
					}
					enumerable = enumerable.ToArray<SPContentDatabaseTestResult>();
					ULS.SendTraceTag(3731520U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Found {0} results", new object[] { enumerable.Count<SPContentDatabaseTestResult>().ToString(CultureInfo.InvariantCulture) });
					foreach (SPContentDatabaseTestResult spcontentDatabaseTestResult in enumerable)
					{
						if (spcontentDatabaseTestResult.Error)
						{
							ULS.SendTraceTag(3731521U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Extension {0} reported a failure in test {1}: {2}", new object[]
							{
								spcontentDatabaseExtension.GetType().FullName,
								spcontentDatabaseTestResult.Category,
								spcontentDatabaseTestResult.Message
							});
						}
						else
						{
							ULS.SendTraceTag(3731522U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Extension {0} ran test {1} successfully.", new object[]
							{
								spcontentDatabaseExtension.GetType().FullName,
								spcontentDatabaseTestResult.Category
							});
						}
					}
					list.AddRange(enumerable);
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x001FD9F4 File Offset: 0x001FBBF4
		internal bool TryGetByType(Type type, out SPContentDatabaseExtension outExtension)
		{
			outExtension = this.FirstOrDefault<SPContentDatabaseExtension>((SPContentDatabaseExtension extension) => extension.GetType() == type);
			return outExtension != null;
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x001FDA2C File Offset: 0x001FBC2C
		private static void SetSequenceVersion(SPContentDatabase database, SPContentDatabaseExtension extension, Version version)
		{
			Type mainSequenceType = extension.MainSequenceType;
			SPContentDatabaseExtensionUpgradeSequence spcontentDatabaseExtensionUpgradeSequence = (SPContentDatabaseExtensionUpgradeSequence)Activator.CreateInstance(mainSequenceType);
			spcontentDatabaseExtensionUpgradeSequence.Initialize(database);
			spcontentDatabaseExtensionUpgradeSequence.SetUpgradeVersion(spcontentDatabaseExtensionUpgradeSequence.Id, version);
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x001FDA60 File Offset: 0x001FBC60
		private static Version GetVersionOfProvisionedSchema(bool backwardCompatible, SPContentDatabaseExtension extension)
		{
			Version version;
			if (backwardCompatible)
			{
				version = extension.RestoredDatabaseVersion;
			}
			else
			{
				version = extension.GetLatestVersionKnownToFarm();
			}
			return version;
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x001FDA81 File Offset: 0x001FBC81
		private static void ProvisionSchema(SPContentDatabase database, bool backwardCompatible, SPContentDatabaseExtension extension)
		{
			if (backwardCompatible)
			{
				extension.ProvisionRestoredDatabaseCompatibleSchema(database);
				return;
			}
			extension.ProvisionLatestSchema(database);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001FDA98 File Offset: 0x001FBC98
		private void ProvisionSchemas(SPContentDatabase database, bool backwardCompatible)
		{
			SPContentDatabaseExtensionCollection.ThrowIfAnyNull<SPContentDatabaseExtension>(this);
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)this))
			{
				SPContentDatabaseExtensionCollection.ProvisionSchema(database, backwardCompatible, spcontentDatabaseExtension);
				Version versionOfProvisionedSchema = SPContentDatabaseExtensionCollection.GetVersionOfProvisionedSchema(backwardCompatible, spcontentDatabaseExtension);
				spcontentDatabaseExtension.Version = versionOfProvisionedSchema;
				SPContentDatabaseExtensionCollection.SetSequenceVersion(database, spcontentDatabaseExtension, versionOfProvisionedSchema);
			}
		}

		// Token: 0x04002700 RID: 9984
		[Persisted]
		private List<SPContentDatabaseExtension> m_extensions;
	}
}
