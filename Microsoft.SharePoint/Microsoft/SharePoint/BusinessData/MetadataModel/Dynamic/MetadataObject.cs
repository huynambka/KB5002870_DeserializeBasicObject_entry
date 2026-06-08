using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003681 RID: 13953
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class MetadataObject : MarshalByRefObject, IMetadataObject, IMetadataStruct, IParseContextMetadataObject
	{
		// Token: 0x06020531 RID: 132401 RVA: 0x00B302F4 File Offset: 0x00B2E4F4
		internal MetadataObject(string name, IDynamicMetadataProvider provider)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "name");
			}
			this.name = string.Intern(name);
			this.id = this.GenerateId;
			this.provider = provider;
		}

		// Token: 0x1700A57A RID: 42362
		// (get) Token: 0x06020532 RID: 132402 RVA: 0x00B303B1 File Offset: 0x00B2E5B1
		internal IDynamicMetadataProvider DynamicMetadataProvider
		{
			get
			{
				return this.provider;
			}
		}

		// Token: 0x1700A57B RID: 42363
		// (get) Token: 0x06020533 RID: 132403 RVA: 0x00B303B9 File Offset: 0x00B2E5B9
		public long Id
		{
			get
			{
				return (long)((ulong)this.id);
			}
		}

		// Token: 0x1700A57C RID: 42364
		// (get) Token: 0x06020534 RID: 132404 RVA: 0x00B303C2 File Offset: 0x00B2E5C2
		public uint InternalId
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700A57D RID: 42365
		// (get) Token: 0x06020535 RID: 132405 RVA: 0x00B303CA File Offset: 0x00B2E5CA
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A57E RID: 42366
		// (get) Token: 0x06020536 RID: 132406 RVA: 0x00B303D2 File Offset: 0x00B2E5D2
		public bool IsCached
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06020537 RID: 132407 RVA: 0x00B303D5 File Offset: 0x00B2E5D5
		public INamedPropertyDictionary GetProperties()
		{
			if (this.properties == null)
			{
				if (this.DynamicMetadataProvider != null)
				{
					this.properties = this.DynamicMetadataProvider.GetProperties(this);
				}
				else
				{
					this.properties = MetadataObject.EmptyProperties;
				}
			}
			return this.properties;
		}

		// Token: 0x06020538 RID: 132408 RVA: 0x00B3040C File Offset: 0x00B2E60C
		internal void SetProperties(NamedPropertyDictionary propertiesInput)
		{
			this.properties = propertiesInput;
		}

		// Token: 0x06020539 RID: 132409 RVA: 0x00B30418 File Offset: 0x00B2E618
		public bool ContainsLocalizedDisplayName()
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
			}
			ILocalizedNameDictionary localizedNameDictionary = this.GetLocalizedNames();
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			return localizedNameDictionary.ContainsKey(lcid);
		}

		// Token: 0x0602053A RID: 132410 RVA: 0x00B30474 File Offset: 0x00B2E674
		public string GetLocalizedDisplayName()
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture"), new object[0]));
			}
			ILocalizedNameDictionary localizedNameDictionary = this.GetLocalizedNames();
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			if (localizedNameDictionary.ContainsKey(lcid))
			{
				return localizedNameDictionary[Thread.CurrentThread.CurrentUICulture.LCID];
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MetadataObject_cs0"), new object[] { this.Name, this.Id, lcid }), this, "LocalizedNames", ExceptionHelper.Instance);
		}

		// Token: 0x0602053B RID: 132411 RVA: 0x00B3053F File Offset: 0x00B2E73F
		public ILocalizedNameDictionary GetLocalizedNames()
		{
			if (this.localizedNames == null)
			{
				if (this.DynamicMetadataProvider != null)
				{
					this.localizedNames = this.DynamicMetadataProvider.GetLocalizedNames(this);
				}
				else
				{
					this.localizedNames = new LocalizedNameDictionary();
				}
			}
			return this.localizedNames;
		}

		// Token: 0x0602053C RID: 132412 RVA: 0x00B30578 File Offset: 0x00B2E778
		public string GetDefaultDisplayName()
		{
			ILocalizedNameDictionary localizedNameDictionary = this.GetLocalizedNames();
			if (localizedNameDictionary.ContainsKey(0))
			{
				return localizedNameDictionary[0];
			}
			return this.Name;
		}

		// Token: 0x0602053D RID: 132413 RVA: 0x00B305A4 File Offset: 0x00B2E7A4
		internal void SetDefaultDisplayName(string value)
		{
			LocalizedNameDictionary localizedNameDictionary = new LocalizedNameDictionary();
			foreach (KeyValuePair<int, string> keyValuePair in this.GetLocalizedNames())
			{
				localizedNameDictionary.Set(keyValuePair.Key, keyValuePair.Value);
			}
			localizedNameDictionary.Set(0, value);
			this.localizedNames = localizedNameDictionary;
		}

		// Token: 0x1700A57F RID: 42367
		// (get) Token: 0x0602053E RID: 132414 RVA: 0x00B30614 File Offset: 0x00B2E814
		uint IParseContextMetadataObject.InternalId
		{
			get
			{
				return this.InternalId;
			}
		}

		// Token: 0x1700A580 RID: 42368
		// (get) Token: 0x0602053F RID: 132415 RVA: 0x00B3061C File Offset: 0x00B2E81C
		string IParseContextMetadataObject.Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x06020540 RID: 132416 RVA: 0x00B30624 File Offset: 0x00B2E824
		internal virtual void ReadXmlProperties(XmlReader xmlReader, ParseContext parseContext, bool commit)
		{
			IDictionary dictionary = null;
			if (this.properties == null)
			{
				dictionary = new HybridDictionary();
			}
			else
			{
				dictionary = new HybridDictionary(this.properties.Count);
				foreach (KeyValuePair<string, object> keyValuePair in this.properties)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, commit, dictionary, this.Name, base.GetType());
			NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary(dictionary.Count);
			if (dictionary.Count > 0)
			{
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					namedPropertyDictionary.Set((string)dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
			this.properties = namedPropertyDictionary;
		}

		// Token: 0x06020541 RID: 132417 RVA: 0x00B30734 File Offset: 0x00B2E934
		internal virtual void ReadXmlLocalizedNames(XmlReader xmlReader, ParseContext context, bool commit)
		{
			IDictionary dictionary = null;
			if (this.localizedNames == null)
			{
				dictionary = new HybridDictionary();
			}
			else
			{
				dictionary = new HybridDictionary(this.localizedNames.Count);
				foreach (KeyValuePair<int, string> keyValuePair in this.localizedNames)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, context, commit, dictionary);
			this.localizedNames = new LocalizedNameDictionary();
			if (dictionary.Count > 0)
			{
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this.localizedNames.Set((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
		}

		// Token: 0x06020542 RID: 132418 RVA: 0x00B3083C File Offset: 0x00B2EA3C
		internal virtual void ReadXmlSecurity(XmlReader xmlReader, ParseContext parseContext, bool commit)
		{
			AccessControlListParser.ReadXml(xmlReader, parseContext, true);
		}

		// Token: 0x06020543 RID: 132419 RVA: 0x00B30847 File Offset: 0x00B2EA47
		protected virtual void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			this.ReadXmlLocalizedNames(xmlReader, parseContext, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			this.ReadXmlProperties(xmlReader, parseContext, (packageContents & PackageContents.Properties) == PackageContents.Properties);
		}

		// Token: 0x1700A581 RID: 42369
		// (get) Token: 0x06020544 RID: 132420 RVA: 0x00B30868 File Offset: 0x00B2EA68
		protected uint GenerateId
		{
			get
			{
				if (MetadataObject.idGenerator < (long)((ulong)(-1001)))
				{
					Interlocked.Increment(ref MetadataObject.idGenerator);
				}
				else
				{
					lock (MetadataObject.syncRoot)
					{
						if (MetadataObject.idGenerator >= (long)((ulong)(-1)) || MetadataObject.idGenerator < (long)((ulong)(-1001)))
						{
							throw new InvalidProgramException();
						}
						MetadataObject.idGenerator = (long)((ulong)(-2147483639));
					}
				}
				return (uint)MetadataObject.idGenerator;
			}
		}

		// Token: 0x0401A855 RID: 108629
		private static long idGenerator = (long)((ulong)(-2147483639));

		// Token: 0x0401A856 RID: 108630
		private static object syncRoot = new object();

		// Token: 0x0401A857 RID: 108631
		private uint id;

		// Token: 0x0401A858 RID: 108632
		private string name;

		// Token: 0x0401A859 RID: 108633
		private NamedPropertyDictionary properties;

		// Token: 0x0401A85A RID: 108634
		private LocalizedNameDictionary localizedNames;

		// Token: 0x0401A85B RID: 108635
		private IDynamicMetadataProvider provider;

		// Token: 0x0401A85C RID: 108636
		private static readonly NamedPropertyDictionary EmptyProperties = new NamedPropertyDictionary(0);
	}
}
