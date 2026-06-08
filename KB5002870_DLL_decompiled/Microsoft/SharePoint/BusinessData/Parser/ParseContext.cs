using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ParseContext : MarshalByRefObject
{
	private IList<EntityStruct> inactiveEntitiesCreated = new List<EntityStruct>(5);

	private bool isDirty;

	private uint methodCount;

	private object importedModel;

	private IList<string> errors = new List<string>(5);

	private IDictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>> defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>>();

	private Guid jobId;

	private int jobSize;

	private IDictionary<string, string> claimsMap = new Dictionary<string, string>();

	internal IList<LobSystemStruct> CreatedLobSystems = new List<LobSystemStruct>();

	public string[] Errors
	{
		get
		{
			string[] array = new string[errors.Count];
			errors.CopyTo(array, 0);
			return array;
		}
	}

	internal bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			isDirty = value;
		}
	}

	internal Guid JobId
	{
		get
		{
			return jobId;
		}
		set
		{
			jobId = value;
		}
	}

	internal int JobSize
	{
		get
		{
			return jobSize;
		}
		set
		{
			jobSize = value;
		}
	}

	internal IDictionary<string, string> ClaimsMap => claimsMap;

	internal object ImportedModel
	{
		get
		{
			return importedModel;
		}
		set
		{
			importedModel = value;
		}
	}

	public void AddError(string error)
	{
		errors.Add(error);
	}

	internal void AddEntityStruct(EntityStruct entityStruct)
	{
		inactiveEntitiesCreated.Add(entityStruct);
	}

	internal IList<EntityStruct> GetParsedEntityStructs()
	{
		return inactiveEntitiesCreated;
	}

	internal void ReadMethod(string methodName)
	{
		methodCount++;
		defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<IParseContextTypeDescriptor, object>>>();
	}

	internal void AddDefaultValue(string methodInstanceName, IParseContextTypeDescriptor td, object defaultValue)
	{
		if (!defaultValuesByMethodInstanceName.ContainsKey(methodInstanceName))
		{
			defaultValuesByMethodInstanceName[methodInstanceName] = new List<KeyValuePair<IParseContextTypeDescriptor, object>>();
		}
		IList<KeyValuePair<IParseContextTypeDescriptor, object>> list = defaultValuesByMethodInstanceName[methodInstanceName];
		foreach (KeyValuePair<IParseContextTypeDescriptor, object> item in list)
		{
			if (item.Key.InternalId == td.InternalId)
			{
				throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ParseContext_cs0"), new object[2] { td.Name, methodInstanceName }));
			}
		}
		list.Add(new KeyValuePair<IParseContextTypeDescriptor, object>(td, defaultValue));
	}

	internal IList<KeyValuePair<IParseContextTypeDescriptor, object>> GetDefaultValueList(IParseContextMethodInstance methodInstance)
	{
		if (defaultValuesByMethodInstanceName.ContainsKey(methodInstance.Name))
		{
			return defaultValuesByMethodInstanceName[methodInstance.Name];
		}
		return new List<KeyValuePair<IParseContextTypeDescriptor, object>>(0);
	}

	internal void CompletedWritingDefaultValuesForMethodInstance(IParseContextMethodInstance methodInstance)
	{
		defaultValuesByMethodInstanceName.Remove(methodInstance.Name);
	}

	internal void EnsureAllDefaultValuesWritten()
	{
		if (defaultValuesByMethodInstanceName.Count <= 0)
		{
			return;
		}
		string text = Resources.ResourceManager.GetString("ApplicationRegistry_ParseContext_DefaultValuesNotWritten");
		foreach (string key in defaultValuesByMethodInstanceName.Keys)
		{
			foreach (KeyValuePair<IParseContextTypeDescriptor, object> item in defaultValuesByMethodInstanceName[key])
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Concatenator"), new object[2]
				{
					text,
					string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ParseContext_DefaultValuesNotWritten2"), new object[2]
					{
						item.Key.Name,
						key
					})
				});
			}
		}
		throw new PackageFormatException(text);
	}
}
