using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Ceres.ContentEngine.Util.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ManagedPropertyCollection : IEnumerable<ManagedProperty>, IEnumerable
{
	internal IDictionary<string, ManagedProperty> managedPropertiesDictionary;

	internal IDictionary<int, ManagedProperty> managedPropertiesIdDictionary;

	private Schema schema;

	internal bool isPopulated;

	internal Dictionary<string, IList<int>> aliasDictionary;

	internal List<ManagedPropertyAlias> aliases;

	public ManagedProperty this[string name]
	{
		get
		{
			if (TryGetValue(name, out var managedProperty))
			{
				return managedProperty;
			}
			throw new KeyNotFoundException(name);
		}
	}

	public int Count => managedPropertiesDictionary.Count;

	internal ISchemaDatabase Database => schema.Database;

	internal ManagedProperty this[int pid]
	{
		get
		{
			if (managedPropertiesIdDictionary.ContainsKey(pid))
			{
				return managedPropertiesIdDictionary[pid];
			}
			throw new KeyNotFoundException(pid.ToString());
		}
	}

	internal List<ManagedPropertyAlias> Aliases
	{
		get
		{
			EnsurePopulated();
			return aliases;
		}
	}

	internal IInternalSearchServiceApplication SearchApplication
	{
		get
		{
			if (schema == null)
			{
				return null;
			}
			return schema.SearchApplication;
		}
	}

	public static IDictionary<TKey, ManagedProperty> CreateManagedPropertiesMap<TKey>(int levelCount, int propertyCount)
	{
		return CreateManagedPropertiesMap<TKey>(levelCount, propertyCount, null);
	}

	public static IDictionary<TKey, ManagedProperty> CreateManagedPropertiesMap<TKey>(int levelCount, IEqualityComparer<TKey> comparer)
	{
		return CreateManagedPropertiesMap(levelCount, 0, comparer);
	}

	public static IDictionary<TKey, ManagedProperty> CreateManagedPropertiesMap<TKey>(int levelCount, int propertyCount, IEqualityComparer<TKey> comparer)
	{
		propertyCount = Math.Max(0, propertyCount);
		if (levelCount <= 1)
		{
			return new Dictionary<TKey, ManagedProperty>(propertyCount, comparer);
		}
		int num = propertyCount / levelCount;
		return (IDictionary<TKey, ManagedProperty>)new TwoLevelDictionary<TKey, ManagedProperty>(levelCount, num, comparer);
	}

	internal bool TryGetValue(string name, out ManagedProperty managedProperty)
	{
		if (managedPropertiesDictionary.TryGetValue(name, out managedProperty))
		{
			return true;
		}
		if (aliasDictionary.TryGetValue(name, out var value))
		{
			foreach (int item in value)
			{
				if (managedPropertiesIdDictionary.TryGetValue(item, out managedProperty))
				{
					return true;
				}
			}
			if (schema.SchemaSpecificManagedPropertiesOnly)
			{
				ManagedProperty managedProperty2 = new ManagedProperty(schema, 0, "FakePropertyForAlias", ManagedDataType.Text);
				managedProperty2.pid = value[0];
				ManagedProperty managedProperty3 = managedProperty2;
				managedProperty3.MarkAsBacked();
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(5001811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Returning empty managed property with ID:[{0}] for schemaId {1}!", managedProperty3.PID, schema.GetSchemaIdForRead());
				}
				managedProperty = managedProperty3;
				return true;
			}
		}
		return false;
	}

	public bool Contains(string name)
	{
		if (!managedPropertiesDictionary.ContainsKey(name))
		{
			return aliasDictionary.ContainsKey(name);
		}
		return true;
	}

	public bool Contains(int pid)
	{
		return managedPropertiesIdDictionary.ContainsKey(pid);
	}

	public ManagedProperty Create(string name, ManagedDataType managedType)
	{
		return CreateWithPid(name, managedType, -1);
	}

	internal ManagedProperty CreateInternal(string name, ManagedDataType managedType)
	{
		return CreateWithPidInternal(name, managedType, -1, allowDuplicateName: false);
	}

	internal ManagedProperty CreateWithPid(string name, ManagedDataType managedType, int pid)
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
		return CreateWithPidInternal(name, managedType, pid, allowDuplicateName: false);
	}

	internal ManagedProperty CreateAllowDuplicateName(string name, ManagedDataType managedType)
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
		return CreateWithPidInternal(name, managedType, -1, allowDuplicateName: true);
	}

	internal ManagedProperty CreateWithPidInternal(string name, ManagedDataType managedType, int pid, bool allowDuplicateName)
	{
		if (!DataVerification.IsValidString(name, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong | StringRestrictions.MustAvoidRestrictedCharacters, Schema.MaxCharactersInName, out var message))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				name,
				message
			});
			ULS.SendTraceTag(1966679u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Tried to create property with PID {0} and an illegal name", pid);
			throw new InvalidNameException(message);
		}
		if (DataVerification.IsOutOfRange((int)managedType, 1, 7, out message))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_InvalidValue), name, "Type", managedType, message);
			ULS.SendTraceTag(1966680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Invalid type for managed property with PID {0}: {1}", pid, managedType);
			throw new InvalidPropertyTypeException(message);
		}
		if (managedPropertiesDictionary.ContainsKey(name) && !allowDuplicateName)
		{
			string message2 = string.Format(StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), StringResourceManager.GetString(LocStringId.A_ManagedProperty_Name), name);
			ULS.SendTraceTag(1668194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Duplicate name.");
			throw new InvalidNameException(message2);
		}
		if (aliasDictionary.ContainsKey(name) && !allowDuplicateName)
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.An_Alias_Name),
				name
			});
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				name,
				message
			});
			ULS.SendTraceTag(2168338u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Duplicate name.");
			throw new InvalidNameException(message);
		}
		ManagedProperty managedProperty = new ManagedProperty(schema, schema.GetSchemaIdForWrite(), name, managedType);
		managedProperty.pid = pid;
		Database.AddManagedProperty(managedProperty);
		managedProperty.MarkAsBacked();
		managedPropertiesDictionary[managedProperty.name] = managedProperty;
		managedPropertiesIdDictionary.Add(managedProperty.pid, managedProperty);
		if (!schema.IsCentralAdmin)
		{
			int num = managedPropertiesDictionary.Values.Count((ManagedProperty x) => schema.IsSchema(x.schemaId));
			if (num > 1000)
			{
				ULS.SendTraceTag(2484234u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The schema with id {0} defines {1} managed properties. This exceeds the supported limit of {2}.", schema.GetSchemaIdForRead(), num, 1000);
			}
		}
		return managedProperty;
	}

	public ManagedProperty CreateCrawlMonProperty()
	{
		schema.SecurityCheck(SearchObjectRight.Manage);
		if (managedPropertiesIdDictionary.ContainsKey(2147418081))
		{
			return managedPropertiesIdDictionary[2147418081];
		}
		ManagedProperty managedProperty = CreateWithPid("CrawlMonProperty", ManagedDataType.Text, 2147418081);
		managedProperty.FullTextQueriable = false;
		managedProperty.Retrievable = true;
		managedProperty.HasMultipleValues = false;
		managedProperty.IsInDocProps = false;
		managedProperty.MaxCharactersInPropertyStoreIndex = 0;
		managedProperty.MaxCharactersInPropertyStoreNonIndex = 0;
		managedProperty.IncludeInAlertSignature = false;
		managedProperty.SafeForAnonymous = false;
		managedProperty.PutInPropertyBlob = true;
		managedProperty.QueryPropertyBlob = true;
		managedProperty.Update();
		return managedProperty;
	}

	public IEnumerator<ManagedProperty> GetEnumerator()
	{
		return new ManagedPropertiesEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal ManagedPropertyCollection(Schema schemaToUse)
	{
		managedPropertiesDictionary = CreateManagedPropertiesMap<string>(1, 0);
		managedPropertiesIdDictionary = CreateManagedPropertiesMap<int>(1, 0);
		aliasDictionary = new Dictionary<string, IList<int>>();
		schema = schemaToUse;
		Populate();
	}

	internal IEnumerator<KeyValuePair<string, ManagedProperty>> GetEnumeratorInternal()
	{
		EnsurePopulated();
		return managedPropertiesDictionary.GetEnumerator();
	}

	internal void Remove(ManagedProperty managedProperty)
	{
		managedPropertiesDictionary.Remove(managedProperty.name);
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		if (schema == null)
		{
			return;
		}
		managedPropertiesDictionary = Database.GetManagedProperties(schema);
		managedPropertiesIdDictionary = CreateManagedPropertiesMap<int>(schema.ManagedPropertiesFirstLevelCount, managedPropertiesDictionary.Count);
		foreach (ManagedProperty value2 in managedPropertiesDictionary.Values)
		{
			managedPropertiesIdDictionary.Add(value2.PID, value2);
		}
		aliases = Database.GetAllAliases(schema.GetSchemaIdForRead());
		foreach (ManagedPropertyAlias alias in aliases)
		{
			if (!aliasDictionary.TryGetValue(alias.Name, out var value))
			{
				value = new List<int>();
				aliasDictionary[alias.Name] = value;
			}
			value.Add(alias.ManagedPropertyPID);
		}
		isPopulated = true;
	}
}
