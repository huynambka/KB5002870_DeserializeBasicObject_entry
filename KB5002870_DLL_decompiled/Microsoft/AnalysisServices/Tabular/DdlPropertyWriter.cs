using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class DdlPropertyWriter : IPropertyWriter
{
	private XElement parentElement;

	private IObjectRowsetSchema schema;

	private Dictionary<string, string> writtenProperties;

	public DdlPropertyWriter()
	{
		writtenProperties = new Dictionary<string, string>();
	}

	public void SetParentElement(XElement parentElement)
	{
		this.parentElement = parentElement;
	}

	public void SetSchema(IObjectRowsetSchema schema)
	{
		this.schema = schema;
	}

	public void BeginWrite()
	{
		writtenProperties.Clear();
	}

	public void EndWrite()
	{
		foreach (string orderedProperty in schema.OrderedPropertyList)
		{
			if (writtenProperties.TryGetValue(orderedProperty, out var value))
			{
				parentElement.Add(new XElement(XmlaConstants.XNS.rst + orderedProperty, value));
				writtenProperties.Remove(orderedProperty);
			}
		}
		writtenProperties.Clear();
	}

	void IPropertyWriter.WriteProperty(string propName, Type propType, object propValue)
	{
		if (propType == typeof(MetadataObject) || propType.IsSubclassOf(typeof(MetadataObject)))
		{
			MetadataObject.WriteObjectId(this, propName, (MetadataObject)propValue);
			return;
		}
		string text = null;
		if (propType == typeof(ObjectId))
		{
			text = PropertyHelper.ConvertIDToXml((ObjectId)propValue);
		}
		else if (propType == typeof(bool))
		{
			text = PropertyHelper.ConvertBooleanToXml((bool)propValue);
		}
		else if (propType == typeof(string))
		{
			text = PropertyHelper.ConvertStringToXml((string)propValue);
		}
		else if (propType == typeof(int))
		{
			text = PropertyHelper.ConvertInt32ToXml((int)propValue);
		}
		else if (propType == typeof(long))
		{
			text = PropertyHelper.ConvertInt64ToXml((long)propValue);
		}
		else if (propType == typeof(DateTime))
		{
			text = PropertyHelper.ConvertDateTimeToXml((DateTime)propValue);
		}
		else if (propType == typeof(ObjectState))
		{
			text = PropertyHelper.ConvertObjectStateToXml((ObjectState)propValue);
		}
		else if (propType == typeof(ImpersonationMode))
		{
			text = PropertyHelper.ConvertImpersonationModeToXml((ImpersonationMode)propValue);
		}
		else if (propType == typeof(Alignment))
		{
			text = PropertyHelper.ConvertAlignmentToXml((Alignment)propValue);
		}
		else if (propType == typeof(AggregateFunction))
		{
			text = PropertyHelper.ConvertAggregateFunctionToXml((AggregateFunction)propValue);
		}
		else if (propType == typeof(DatasourceIsolation))
		{
			text = PropertyHelper.ConvertDatasourceIsolationToXml((DatasourceIsolation)propValue);
		}
		else if (propType == typeof(ColumnType))
		{
			text = PropertyHelper.ConvertColumnTypeToXml((ColumnType)propValue);
		}
		else if (propType == typeof(PartitionSourceType))
		{
			text = PropertyHelper.ConvertPartitionSourceTypeToXml((PartitionSourceType)propValue);
		}
		else if (propType == typeof(DataType))
		{
			text = PropertyHelper.ConvertDataTypeToXml((DataType)propValue);
		}
		else if (propType == typeof(RefreshType))
		{
			text = PropertyHelper.ConvertRefreshTypeToXml((RefreshType)propValue);
		}
		else if (propType == typeof(RelationshipEndCardinality))
		{
			text = PropertyHelper.ConvertRelationshipEndCardinalityToXml((RelationshipEndCardinality)propValue);
		}
		else if (propType == typeof(CrossFilteringBehavior))
		{
			text = PropertyHelper.ConvertCrossFilteringBehaviorToXml((CrossFilteringBehavior)propValue);
		}
		else if (propType == typeof(SecurityFilteringBehavior))
		{
			text = PropertyHelper.ConvertSecurityFilteringBehaviorToXml((SecurityFilteringBehavior)propValue);
		}
		else if (propType == typeof(TranslatedProperty))
		{
			text = PropertyHelper.ConvertTranslatedPropertyToXml((TranslatedProperty)propValue);
		}
		else if (propType == typeof(DataSourceType))
		{
			text = PropertyHelper.ConvertDataSourceTypeToXml((DataSourceType)propValue);
		}
		else if (propType == typeof(RelationshipType))
		{
			text = PropertyHelper.ConvertRelationshipTypeToXml((RelationshipType)propValue);
		}
		else if (propType == typeof(DateTimeRelationshipBehavior))
		{
			text = PropertyHelper.ConvertDateTimeRelationshipBehaviorToXml((DateTimeRelationshipBehavior)propValue);
		}
		else if (propType == typeof(ModeType))
		{
			text = PropertyHelper.ConvertModeTypeToXml((ModeType)propValue);
		}
		else if (propType == typeof(DataViewType))
		{
			text = PropertyHelper.ConvertDataViewTypeToXml((DataViewType)propValue);
		}
		else if (propType == typeof(ModelPermission))
		{
			text = PropertyHelper.ConvertModelPermissionToXml((ModelPermission)propValue);
		}
		else
		{
			if (propType != typeof(RoleMemberType))
			{
				throw Utils.CreateOopsException("Unable to convert object of type '{0}' to string", propType.Name);
			}
			text = PropertyHelper.ConvertRoleMemberTypeToXml((RoleMemberType)propValue);
		}
		writtenProperties[propName] = text;
	}

	void IPropertyWriter.WriteProperty<T>(string propName, T propValue)
	{
		((IPropertyWriter)this).WriteProperty(propName, typeof(T), (object)propValue);
	}
}
