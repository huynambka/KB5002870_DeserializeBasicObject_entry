using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class MetadataObject : MarshalByRefObject, IMetadataObject, IMetadataStruct, IParseContextMetadataObject
{
	private static long idGenerator = 2147483657L;

	private static object syncRoot = new object();

	private uint id;

	private string name;

	private NamedPropertyDictionary properties;

	private LocalizedNameDictionary localizedNames;

	private IDynamicMetadataProvider provider;

	private static readonly NamedPropertyDictionary EmptyProperties = new NamedPropertyDictionary(0);

	internal IDynamicMetadataProvider DynamicMetadataProvider => provider;

	public long Id => id;

	public uint InternalId => id;

	public string Name => name;

	public bool IsCached => true;

	uint IParseContextMetadataObject.InternalId => InternalId;

	string IParseContextMetadataObject.Name => Name;

	protected uint GenerateId
	{
		get
		{
			if (idGenerator >= 4294966295u)
			{
				lock (syncRoot)
				{
					if (idGenerator >= uint.MaxValue || idGenerator < 4294966295u)
					{
						throw new InvalidProgramException();
					}
					idGenerator = 2147483657L;
				}
			}
			else
			{
				Interlocked.Increment(ref idGenerator);
			}
			return (uint)idGenerator;
		}
	}

	internal MetadataObject(string name, IDynamicMetadataProvider provider)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Length == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "name");
		}
		this.name = string.Intern(name);
		id = GenerateId;
		this.provider = provider;
	}

	public INamedPropertyDictionary GetProperties()
	{
		if (properties == null)
		{
			if (DynamicMetadataProvider != null)
			{
				properties = DynamicMetadataProvider.GetProperties(this);
			}
			else
			{
				properties = EmptyProperties;
			}
		}
		return (INamedPropertyDictionary)(object)properties;
	}

	internal void SetProperties(NamedPropertyDictionary propertiesInput)
	{
		properties = propertiesInput;
	}

	public bool ContainsLocalizedDisplayName()
	{
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
		}
		ILocalizedNameDictionary val = GetLocalizedNames();
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		return ((IReadOnlyDictionary<int, string>)(object)val).ContainsKey(lCID);
	}

	public string GetLocalizedDisplayName()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
		}
		ILocalizedNameDictionary val = GetLocalizedNames();
		string text = null;
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		if (((IReadOnlyDictionary<int, string>)(object)val).ContainsKey(lCID))
		{
			return ((IReadOnlyDictionary<int, string>)(object)val)[Thread.CurrentThread.CurrentUICulture.LCID];
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MetadataObject_cs0"), new object[3] { Name, Id, lCID }), (IMetadataObject)(object)this, "LocalizedNames", ExceptionHelper.Instance);
	}

	public ILocalizedNameDictionary GetLocalizedNames()
	{
		if (localizedNames == null)
		{
			if (DynamicMetadataProvider != null)
			{
				localizedNames = DynamicMetadataProvider.GetLocalizedNames(this);
			}
			else
			{
				localizedNames = new LocalizedNameDictionary();
			}
		}
		return (ILocalizedNameDictionary)(object)localizedNames;
	}

	public string GetDefaultDisplayName()
	{
		ILocalizedNameDictionary val = GetLocalizedNames();
		if (((IReadOnlyDictionary<int, string>)(object)val).ContainsKey(0))
		{
			return ((IReadOnlyDictionary<int, string>)(object)val)[0];
		}
		return Name;
	}

	internal void SetDefaultDisplayName(string value)
	{
		LocalizedNameDictionary localizedNameDictionary = new LocalizedNameDictionary();
		foreach (KeyValuePair<int, string> item in (IEnumerable<KeyValuePair<int, string>>)GetLocalizedNames())
		{
			localizedNameDictionary.Set(item.Key, item.Value);
		}
		localizedNameDictionary.Set(0, value);
		localizedNames = localizedNameDictionary;
	}

	internal virtual void ReadXmlProperties(XmlReader xmlReader, ParseContext parseContext, bool commit)
	{
		IDictionary dictionary = null;
		if (properties == null)
		{
			dictionary = new HybridDictionary();
		}
		else
		{
			dictionary = new HybridDictionary(properties.Count);
			foreach (KeyValuePair<string, object> property in properties)
			{
				dictionary[property.Key] = property.Value;
			}
		}
		MetadataObjectParser.ReadXmlProperties(xmlReader, parseContext, commit, dictionary, Name, GetType());
		NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary(dictionary.Count);
		if (dictionary.Count > 0)
		{
			foreach (DictionaryEntry item in dictionary)
			{
				namedPropertyDictionary.Set((string)item.Key, item.Value);
			}
		}
		properties = namedPropertyDictionary;
	}

	internal virtual void ReadXmlLocalizedNames(XmlReader xmlReader, ParseContext context, bool commit)
	{
		IDictionary dictionary = null;
		if (localizedNames == null)
		{
			dictionary = new HybridDictionary();
		}
		else
		{
			dictionary = new HybridDictionary(localizedNames.Count);
			foreach (KeyValuePair<int, string> localizedName in localizedNames)
			{
				dictionary[localizedName.Key] = localizedName.Value;
			}
		}
		MetadataObjectParser.ReadXmlLocalizedNames(xmlReader, context, commit, dictionary);
		localizedNames = new LocalizedNameDictionary();
		if (dictionary.Count <= 0)
		{
			return;
		}
		foreach (DictionaryEntry item in dictionary)
		{
			localizedNames.Set((int)item.Key, (string)item.Value);
		}
	}

	internal virtual void ReadXmlSecurity(XmlReader xmlReader, ParseContext parseContext, bool commit)
	{
		AccessControlListParser.ReadXml(xmlReader, parseContext, skip: true);
	}

	protected virtual void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		ReadXmlLocalizedNames(xmlReader, parseContext, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
		ReadXmlProperties(xmlReader, parseContext, (packageContents & PackageContents.Properties) == PackageContents.Properties);
	}
}
