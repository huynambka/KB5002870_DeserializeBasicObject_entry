using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyMapCollection
{
	internal Hashtable AvailableGroupAttributes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Hashtable AvailableUserAttributes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Connection Connection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int ExportMappingsCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PropertyMap this[ProfileTypeProperty property]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PropertyMap this[string propertyName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PropertyMapCollection(Connection connection)
	{
	}

	public void Add(string connectionAttributeName, ProfileTypeProperty property, bool import, bool export)
	{
	}

	public void Add(string connectionAttributeName, ProfileType type, string propertyName, bool import, bool export, string associationName)
	{
	}

	public void Add(string connectionAttributeName, ProfileTypeProperty property, bool import, bool export, string associationName)
	{
	}

	public IEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerator GetExportMappingsEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerable<PropertyMap> GetExportMappingsForAttribute(string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddNewMapping(ProfileType type, string mossPropertyName, string maAttributeName)
	{
	}

	public void RemoveAllExportMappingsForAttribute(string mossPropertyName)
	{
	}

	public void AddNewExportMapping(ProfileType type, string mossPropertyName, string maAttributeName)
	{
	}

	internal void _ClearVal()
	{
	}

	internal List<PropertyMap> GetExportPropertyMaps(ProfileTypeProperty property)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<PropertyMap> GetExportPropertyMaps(string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
