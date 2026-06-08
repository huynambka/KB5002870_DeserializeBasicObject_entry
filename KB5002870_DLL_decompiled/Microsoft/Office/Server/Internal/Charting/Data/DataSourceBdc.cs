using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class DataSourceBdc : DataSourceBase
{
	private const string lobInstanceNameEmpty = "Lob Instance Name can not be empty.";

	private const string entityNameEmpty = "Entity Name can not be empty.";

	private const string entityNamespaceEmpty = "Entity Namespace can not be empty.";

	private string lobInstanceName;

	private string entityName;

	private string entityNamespace;

	[XmlAttribute]
	public string LobInstanceName
	{
		get
		{
			return lobInstanceName;
		}
		set
		{
			lobInstanceName = value;
		}
	}

	[XmlAttribute]
	public string EntityName
	{
		get
		{
			return entityName;
		}
		set
		{
			entityName = value;
		}
	}

	[XmlAttribute]
	public string EntityNamespace
	{
		get
		{
			return entityNamespace;
		}
		set
		{
			entityNamespace = value;
		}
	}

	[XmlIgnore]
	public override IEnumerable Data
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Expected O, but got Unknown
			IEntity entity = getEntity();
			IFilterCollection defaultFinderFilters = entity.GetDefaultFinderFilters();
			foreach (UserInputFilter item in (IEnumerable<IFilter>)defaultFinderFilters)
			{
				UserInputFilter val = item;
				DataParameter dataParameter = base.Parameters.FindByName(((FilterBase)val).Name);
				if (dataParameter != null && dataParameter.ValueOrDefaultValue != null)
				{
					if (val is ComparisonFilter)
					{
						((ComparisonFilter)val).Value = dataParameter.ValueOrDefaultValue;
					}
					else if (val is WildcardFilter)
					{
						((ComparisonFilter)(WildcardFilter)val).Value = dataParameter.ValueOrDefaultValue;
					}
					else if (val is LimitFilter)
					{
						((LimitFilter)val).Value = Convert.ToUInt32(dataParameter.ValueOrDefaultValue, CultureInfo.InvariantCulture);
					}
				}
			}
			IEntityInstanceEnumerator val2 = null;
			try
			{
				val2 = entity.FindFiltered(defaultFinderFilters, GetLobSystemInstance(lobInstanceName));
				IView defaultView = GetDefaultView(entity);
				DataTable dataTable = GetDataTable(defaultView.Fields);
				while (((IEnumerator)val2).MoveNext())
				{
					IEntityInstance current = ((IEnumerator<IEntityInstance>)val2).Current;
					DataRow dataRow = dataTable.NewRow();
					foreach (Field item2 in (IEnumerable<IField>)defaultView.Fields)
					{
						Field val3 = item2;
						if (((IFieldValueDictionary)current)[(IField)(object)val3] != null)
						{
							if (dataTable.Columns[val3.Name].DataType == typeof(string))
							{
								dataRow[val3.Name] = ChartDataBindingHelper.TruncateStringData(base.TruncateFields, val3.Name, ((IFieldValueDictionary)current)[(IField)(object)val3].ToString());
							}
							else
							{
								dataRow[val3.Name] = ((IFieldValueDictionary)current)[(IField)(object)val3];
							}
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable.DefaultView;
			}
			finally
			{
				if (val2 != null)
				{
					((ICloseable)val2).Close();
				}
			}
		}
	}

	[XmlIgnore]
	public override DataTable MetaData
	{
		get
		{
			IEntity entity = getEntity();
			IView defaultView = GetDefaultView(entity);
			return GetDataTable(defaultView.Fields);
		}
	}

	private static DataTable GetDataTable(IFieldCollection fieldCollection)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = ChartDataBindingHelper.GetCultureInfo();
		foreach (IField item in (IEnumerable<IField>)fieldCollection)
		{
			if (item.TypeDescriptor.TypeName.StartsWith("System.Nullable`1", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = item.TypeDescriptor.TypeName.Split(new char[2] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Length == 2)
				{
					dataTable.Columns.Add(item.Name, Type.GetType(array[1]));
				}
			}
			else
			{
				dataTable.Columns.Add(item.Name, Type.GetType(item.TypeDescriptor.TypeName));
			}
		}
		return dataTable;
	}

	private static DatabaseBackedMetadataCatalog getMetaDataCatalog()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SPServiceContext context = SPServiceContext.GetContext(SPContext.Current.Site);
		return ((BdcServiceApplicationProxy)context.GetDefaultProxy(typeof(BdcServiceApplicationProxy))).GetDatabaseBackedMetadataCatalog();
	}

	public static INamedLobSystemDictionary GetLobSystems()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SPServiceContext context = SPServiceContext.GetContext(SPContext.Current.Site);
		return ((BdcServiceApplicationProxy)context.GetDefaultProxy(typeof(BdcServiceApplicationProxy))).GetDatabaseBackedMetadataCatalog().GetLobSystems("*");
	}

	public static ILobSystem GetLobSystem(string lobSystemName)
	{
		return getMetaDataCatalog().GetLobSystem(lobSystemName);
	}

	public static List<string> GetLobSystemInstanceNames()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, ILobSystem> item in (IEnumerable<KeyValuePair<string, ILobSystem>>)getMetaDataCatalog().GetLobSystems("*"))
		{
			INamedLobSystemInstanceDictionary lobSystemInstances = item.Value.GetLobSystemInstances();
			foreach (string key in ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).Keys)
			{
				list.Add(key);
			}
		}
		return list;
	}

	public static ILobSystemInstance GetLobSystemInstance(string instanceName)
	{
		Verify.ArgumentNotEmpty(instanceName, "instanceName", 0u, ULSCat.msoulscat_mosschart);
		ILobSystemInstance val = null;
		foreach (KeyValuePair<string, ILobSystem> item in (IEnumerable<KeyValuePair<string, ILobSystem>>)getMetaDataCatalog().GetLobSystems("*"))
		{
			INamedLobSystemInstanceDictionary lobSystemInstances = item.Value.GetLobSystemInstances();
			if (((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).ContainsKey(instanceName))
			{
				val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances)[instanceName];
				break;
			}
		}
		if (val == null)
		{
			throw new InvalidOperationException(GlobalResources.LobSystemInstanceNotFoundExceptionMessage);
		}
		return val;
	}

	private IEntity getEntity()
	{
		Verify.NotEmpty(lobInstanceName, 0u, ULSCat.msoulscat_mosschart, "Lob Instance Name can not be empty.");
		Verify.NotEmpty(EntityName, 0u, ULSCat.msoulscat_mosschart, "Entity Name can not be empty.");
		Verify.NotEmpty(EntityNamespace, 0u, ULSCat.msoulscat_mosschart, "Entity Namespace can not be empty.");
		return getMetaDataCatalog().GetEntity(EntityNamespace, EntityName);
	}

	public Pair<ILobSystemInstance, IEntity> PickedValue()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Pair<ILobSystemInstance, IEntity> result = default(Pair<ILobSystemInstance, IEntity>);
		if (!string.IsNullOrEmpty(LobInstanceName))
		{
			result._002Ector(GetLobSystemInstance(LobInstanceName), getEntity());
		}
		return result;
	}

	public static IView GetDefaultView(IEntity entity)
	{
		Verify.ArgumentNotNull(entity, "entity", 0u, ULSCat.msoulscat_mosschart);
		IView result = null;
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances((MethodInstanceType)1);
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			if (value.IsDefault)
			{
				result = entity.GetFinderView(((IMetadataStruct)value).Name);
				break;
			}
		}
		return result;
	}
}
