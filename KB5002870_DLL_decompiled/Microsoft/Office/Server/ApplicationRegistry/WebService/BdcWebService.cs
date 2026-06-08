using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Services;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Description = "Business Data Catalog Metadata Web Service", Namespace = "http://schemas.microsoft.com/OfficeServer/BusinessDataCatalog/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class BdcWebService : System.Web.Services.WebService
{
	[WebMethod]
	public LobSystemInstanceStruct[] GetLobSystemInstances()
	{
		NamedLobSystemInstanceDictionary lobSystemInstances = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.ApplicationRegistry.GetLobSystemInstances();
		LobSystemInstanceStruct[] array = new LobSystemInstanceStruct[lobSystemInstances.Count];
		int num = 0;
		foreach (LobSystemInstance value in lobSystemInstances.Values)
		{
			array[num] = new LobSystemInstanceStruct();
			array[num].id = value.Id;
			array[num].name = value.Name;
			array[num].lobSystemId = value.GetLobSystem().Id;
			IDictionary localizedNames = value.GetLocalizedNames();
			int[] lcidArray = null;
			string[] localizedNameArray = null;
			GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
			array[num].lcids = lcidArray;
			array[num].localizedNames = localizedNameArray;
			NamedPropertyDictionary properties = value.GetProperties();
			string[] propertyNameArray = null;
			string[] propertyTypeArray = null;
			string[] propertyValueArray = null;
			GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
			array[num].propertyNames = propertyNameArray;
			array[num].propertyTypes = propertyTypeArray;
			array[num].propertyValues = propertyValueArray;
			num = checked(num + 1);
		}
		return array;
	}

	[WebMethod]
	public EntityStruct[] GetEntitiesForLobSystemInstance(uint lobSystemInstanceId)
	{
		LobSystemInstance byId = LobSystemInstance.GetById(lobSystemInstanceId);
		NamedEntityDictionary entities = byId.GetLobSystem().GetEntities();
		EntityStruct[] array = new EntityStruct[entities.Count];
		int num = 0;
		foreach (Entity value in entities.Values)
		{
			array[num] = new EntityStruct();
			array[num].id = value.Id;
			array[num].name = value.Name;
			array[num].lobSystemId = value.GetLobSystem().Id;
			IDictionary localizedNames = value.GetLocalizedNames();
			int[] lcidArray = null;
			string[] localizedNameArray = null;
			GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
			array[num].lcids = lcidArray;
			array[num].localizedNames = localizedNameArray;
			NamedPropertyDictionary properties = value.GetProperties();
			string[] propertyNameArray = null;
			string[] propertyTypeArray = null;
			string[] propertyValueArray = null;
			GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
			array[num].propertyNames = propertyNameArray;
			array[num].propertyTypes = propertyTypeArray;
			array[num].propertyValues = propertyValueArray;
			num = checked(num + 1);
		}
		return array;
	}

	[WebMethod]
	public MethodInstanceStruct[] GetMethodInstancesForEntity(uint entityId)
	{
		Entity byId = Entity.GetById(entityId);
		NamedMethodInstanceDictionary methodInstances = byId.GetMethodInstances();
		MethodInstanceStruct[] array = new MethodInstanceStruct[methodInstances.Count];
		int num = 0;
		foreach (MethodInstance value in methodInstances.Values)
		{
			array[num] = new MethodInstanceStruct();
			array[num].id = value.Id;
			array[num].name = value.Name;
			array[num].methodId = value.GetMethod().Id;
			array[num].methodInstanceType = value.MethodInstanceType;
			array[num].returnTypeDescriptorId = value.GetReturnTypeDescriptor().Id;
			IDictionary localizedNames = value.GetLocalizedNames();
			int[] lcidArray = null;
			string[] localizedNameArray = null;
			GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
			array[num].lcids = lcidArray;
			array[num].localizedNames = localizedNameArray;
			NamedPropertyDictionary properties = value.GetProperties();
			string[] propertyNameArray = null;
			string[] propertyTypeArray = null;
			string[] propertyValueArray = null;
			GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
			array[num].propertyNames = propertyNameArray;
			array[num].propertyTypes = propertyTypeArray;
			array[num].propertyValues = propertyValueArray;
			num = checked(num + 1);
		}
		return array;
	}

	[WebMethod]
	public MethodStruct[] GetMethodsForEntity(uint entityId)
	{
		Entity byId = Entity.GetById(entityId);
		NamedMethodDictionary methods = byId.GetMethods();
		MethodStruct[] array = new MethodStruct[methods.Count];
		int num = 0;
		foreach (Method value in methods.Values)
		{
			array[num] = new MethodStruct();
			array[num].id = value.Id;
			array[num].name = value.Name;
			array[num].entityId = value.GetDataClass().Id;
			array[num].isStatic = value.IsStatic;
			IDictionary localizedNames = value.GetLocalizedNames();
			int[] lcidArray = null;
			string[] localizedNameArray = null;
			GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
			array[num].lcids = lcidArray;
			array[num].localizedNames = localizedNameArray;
			NamedPropertyDictionary properties = value.GetProperties();
			string[] propertyNameArray = null;
			string[] propertyTypeArray = null;
			string[] propertyValueArray = null;
			GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
			array[num].propertyNames = propertyNameArray;
			array[num].propertyTypes = propertyTypeArray;
			array[num].propertyValues = propertyValueArray;
			num = checked(num + 1);
		}
		return array;
	}

	[WebMethod]
	public MethodStruct GetMethodForMethodInstance(uint methodInstanceId)
	{
		MethodInstance byId = MethodInstance.GetById(methodInstanceId);
		Method method = byId.GetMethod();
		MethodStruct methodStruct = new MethodStruct();
		methodStruct = new MethodStruct();
		methodStruct.id = method.Id;
		methodStruct.name = method.Name;
		methodStruct.entityId = method.GetDataClass().Id;
		methodStruct.isStatic = method.IsStatic;
		IDictionary localizedNames = method.GetLocalizedNames();
		int[] lcidArray = null;
		string[] localizedNameArray = null;
		GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
		methodStruct.lcids = lcidArray;
		methodStruct.localizedNames = localizedNameArray;
		NamedPropertyDictionary properties = method.GetProperties();
		string[] propertyNameArray = null;
		string[] propertyTypeArray = null;
		string[] propertyValueArray = null;
		GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
		methodStruct.propertyNames = propertyNameArray;
		methodStruct.propertyTypes = propertyTypeArray;
		methodStruct.propertyValues = propertyValueArray;
		return methodStruct;
	}

	[WebMethod]
	public FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId)
	{
		Method byId = Method.GetById(methodId);
		FilterDescriptorCollection filterDescriptors = byId.GetFilterDescriptors();
		FilterDescriptorStruct[] array = new FilterDescriptorStruct[filterDescriptors.Count];
		int num = 0;
		foreach (FilterDescriptor item in filterDescriptors)
		{
			array[num] = new FilterDescriptorStruct();
			array[num].id = item.Id;
			array[num].name = item.Name;
			array[num].methodId = item.GetMethod().Id;
			array[num].typeName = item.FilterType.FullName;
			IDictionary localizedNames = item.GetLocalizedNames();
			int[] lcidArray = null;
			string[] localizedNameArray = null;
			GetLocalizedNameInfo(localizedNames, ref lcidArray, ref localizedNameArray);
			array[num].lcids = lcidArray;
			array[num].localizedNames = localizedNameArray;
			NamedPropertyDictionary properties = item.GetProperties();
			string[] propertyNameArray = null;
			string[] propertyTypeArray = null;
			string[] propertyValueArray = null;
			GetPropertyInfo(properties, ref propertyNameArray, ref propertyTypeArray, ref propertyValueArray);
			array[num].propertyNames = propertyNameArray;
			array[num].propertyTypes = propertyTypeArray;
			array[num].propertyValues = propertyValueArray;
			num = checked(num + 1);
		}
		return array;
	}

	private void GetLocalizedNameInfo(IDictionary localizedNames, ref int[] lcidArray, ref string[] localizedNameArray)
	{
		lcidArray = new int[localizedNames.Keys.Count];
		localizedNameArray = new string[localizedNames.Values.Count];
		int num = 0;
		foreach (int key in localizedNames.Keys)
		{
			lcidArray[num] = key;
			localizedNameArray[num] = (string)localizedNames[key];
			num = checked(num + 1);
		}
	}

	private void GetPropertyInfo(NamedPropertyDictionary properties, ref string[] propertyNameArray, ref string[] propertyTypeArray, ref string[] propertyValueArray)
	{
		propertyNameArray = new string[properties.Count];
		propertyTypeArray = new string[properties.Count];
		propertyValueArray = new string[properties.Count];
		int num = 0;
		foreach (string key in properties.Keys)
		{
			propertyNameArray[num] = key;
			propertyValueArray[num] = Convert.ToString(properties[key], CultureInfo.InvariantCulture);
			propertyTypeArray[num] = properties[key].GetType().FullName;
			num = checked(num + 1);
		}
	}
}
