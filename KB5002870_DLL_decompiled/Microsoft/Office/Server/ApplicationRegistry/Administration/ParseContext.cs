using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ParseContext
{
	private bool isDirty;

	private uint methodCount;

	private LobSystem importedLobSystem;

	private IList<string> errors = new List<string>();

	private IDictionary<string, IList<KeyValuePair<TypeDescriptor, object>>> defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<TypeDescriptor, object>>>();

	private IDictionary<string, IList<KeyValuePair<TypeDescriptor, object>>> defaultValuesByAssociationName = new Dictionary<string, IList<KeyValuePair<TypeDescriptor, object>>>();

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

	internal LobSystem ImportedLobSystem
	{
		get
		{
			return importedLobSystem;
		}
		set
		{
			importedLobSystem = value;
		}
	}

	public ParseContext()
	{
		methodCount = 0u;
	}

	public void AddError(string error)
	{
		errors.Add(error);
	}

	internal void ReadMethod(string methodName)
	{
		checked
		{
			methodCount++;
			defaultValuesByMethodInstanceName = new Dictionary<string, IList<KeyValuePair<TypeDescriptor, object>>>();
		}
	}

	internal void AddDefaultValue(string methodInstanceName, TypeDescriptor td, object defaultValue)
	{
		if (!defaultValuesByMethodInstanceName.ContainsKey(methodInstanceName))
		{
			defaultValuesByMethodInstanceName[methodInstanceName] = new List<KeyValuePair<TypeDescriptor, object>>();
		}
		IList<KeyValuePair<TypeDescriptor, object>> list = defaultValuesByMethodInstanceName[methodInstanceName];
		foreach (KeyValuePair<TypeDescriptor, object> item in list)
		{
			if (item.Key.Id == td.Id)
			{
				throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)9013), new object[2] { td.Name, methodInstanceName }));
			}
		}
		list.Add(new KeyValuePair<TypeDescriptor, object>(td, defaultValue));
	}

	internal void WriteMethodInstanceDefaultValues(MethodInstance methodInstance)
	{
		if (!defaultValuesByMethodInstanceName.ContainsKey(methodInstance.Name))
		{
			return;
		}
		IList<KeyValuePair<TypeDescriptor, object>> list = defaultValuesByMethodInstanceName[methodInstance.Name];
		foreach (KeyValuePair<TypeDescriptor, object> item in list)
		{
			item.Key.SetDefaultValue(methodInstance.Id, item.Value);
		}
		defaultValuesByMethodInstanceName.Remove(methodInstance.Name);
	}

	internal void WriteAssociationDefaultValues(Association association)
	{
		if (!defaultValuesByAssociationName.ContainsKey(association.Name))
		{
			return;
		}
		IList<KeyValuePair<TypeDescriptor, object>> list = defaultValuesByAssociationName[association.Name];
		foreach (KeyValuePair<TypeDescriptor, object> item in list)
		{
			item.Key.SetDefaultValue(association.Id, item.Value);
		}
		defaultValuesByAssociationName.Remove(association.Name);
	}

	internal void ShiftRemainingDefaultValuesToGlobalScope()
	{
		foreach (KeyValuePair<string, IList<KeyValuePair<TypeDescriptor, object>>> item in defaultValuesByMethodInstanceName)
		{
			defaultValuesByAssociationName[item.Key] = item.Value;
		}
		defaultValuesByMethodInstanceName.Clear();
	}

	internal void EnsureAllDefaultValuesWritten()
	{
		if (defaultValuesByAssociationName.Count <= 0)
		{
			return;
		}
		string text = "The following TypeDescriptors have default values that refer to non-existent Associations:\n";
		foreach (string key in defaultValuesByAssociationName.Keys)
		{
			foreach (KeyValuePair<TypeDescriptor, object> item in defaultValuesByAssociationName[key])
			{
				string text2 = text;
				text = text2 + "TypeDescriptor with Name '" + item.Key.Name + "' refers to Association '" + key + "'\n";
			}
		}
		throw new PackageFormatException(text);
	}
}
