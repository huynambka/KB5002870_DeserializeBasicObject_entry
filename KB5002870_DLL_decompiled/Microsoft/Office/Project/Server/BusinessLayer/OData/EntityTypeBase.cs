using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class EntityTypeBase : ResourceType
{
	protected readonly IDataServiceMetadataProvider provider;

	protected readonly IODataContext context;

	private string typeName;

	public virtual SQMDP? SqmDpCount => null;

	public virtual SQMDP? SqmDpSelect => null;

	public virtual SQMDP? SqmDpFilter => null;

	protected EntityTypeBase(IDataServiceMetadataProvider provider, IODataContext context, ResourceTypeKind resourceTypeKind, string namespaceName, string name, bool isAbstract)
		: base(typeof(OdataResultItem), resourceTypeKind, (ResourceType)null, provider.ContainerName, name, isAbstract)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		this.provider = provider;
		this.context = context;
		typeName = ((object)this).GetType().Name;
		((ResourceType)this).CanReflectOnInstanceType = false;
	}

	protected override IEnumerable<ResourceProperty> LoadPropertiesDeclaredOnThisType()
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Reporting OData Service - LoadPropertiesDeclaredOnThisType " + typeName);
		try
		{
			foreach (ResourceProperty item in LoadStaticPrimitivePropertiesDeclaredOnThisTypeWithLogging())
			{
				yield return item;
			}
			SPMonitoredScope val2 = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Reporting OData Service - LoadCustomFieldsOnThisType " + typeName);
			try
			{
				foreach (ResourceProperty item2 in LoadPropertiesFromCustomFieldsWithLogging())
				{
					yield return item2;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			foreach (ResourceProperty item3 in LoadNavigationalPropertiesDeclaredOnThisTypeWithLogging())
			{
				yield return item3;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected virtual ICustomFieldData GetCustomFieldDataIfHasCustomField()
	{
		return null;
	}

	protected abstract IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisType();

	protected abstract IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisType();

	protected ResourceProperty CreatePrimitiveProperty(string name, Type propertyClrType, bool isKey)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (null == propertyClrType)
		{
			throw new ArgumentNullException("propertyClrType");
		}
		ResourcePropertyKind val = (ResourcePropertyKind)1;
		if (isKey)
		{
			val = (ResourcePropertyKind)(val | 2);
		}
		ResourceType primitiveResourceType = ResourceType.GetPrimitiveResourceType(propertyClrType);
		if ((int)primitiveResourceType.ResourceTypeKind != 2)
		{
			throw new ArgumentException("propertyClrType does not specify a primitive type");
		}
		ResourceProperty val2 = new ResourceProperty(name, val, primitiveResourceType);
		val2.CanReflectOnInstanceTypeProperty = false;
		return val2;
	}

	protected ResourceProperty CreateReferenceProperty(string propertyName, string targetEntityTypeName, string correspondingTargetPropertyName)
	{
		return CreateReferenceAttributeInternal(propertyName, targetEntityTypeName, isForeignKey: false, correspondingTargetPropertyName);
	}

	protected ResourceProperty CreateForeignKeyProperty(string propertyName, string targetEntityTypeName, string correspondingTargetPropertyName)
	{
		return CreateReferenceAttributeInternal(propertyName, targetEntityTypeName, isForeignKey: true, correspondingTargetPropertyName);
	}

	private ResourceProperty CreateReferenceAttributeInternal(string propertyName, string targetEntityTypeName, bool isForeignKey, string correspondingTargetPropertyName)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (string.IsNullOrWhiteSpace(targetEntityTypeName))
		{
			throw new ArgumentNullException("targetEntityTypeName");
		}
		ResourceType val = default(ResourceType);
		if (!provider.TryResolveResourceType(targetEntityTypeName, ref val))
		{
			throw new ArgumentException("Unexpected targetEntityTypeName value");
		}
		ResourceProperty val2 = new ResourceProperty(propertyName, (ResourcePropertyKind)(isForeignKey ? 8 : 16), val);
		if (!string.IsNullOrWhiteSpace(correspondingTargetPropertyName))
		{
			CachedPropertyInformation.SetCorrespondingTargetNavigationalPropertyName(val2, correspondingTargetPropertyName);
		}
		val2.CanReflectOnInstanceTypeProperty = false;
		return val2;
	}

	private IEnumerable<ResourceProperty> LoadStaticPrimitivePropertiesDeclaredOnThisTypeWithLogging()
	{
		context.Error.SendTraceTag(1835612212u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Loading static properties for {0}", typeName);
		IEnumerable<ResourceProperty> staticList;
		try
		{
			staticList = LoadStaticPrimitivePropertiesDeclaredOnThisType();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1079303u, ULSCat.msoulscat_PS_OData, ex, "Failed to load static properties for {0}", typeName);
			throw;
		}
		if (staticList != null)
		{
			foreach (ResourceProperty item in staticList)
			{
				yield return item;
			}
			context.Error.SendTraceTag(1835612213u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully loaded static properties for {0}", typeName);
		}
		else
		{
			context.Error.SendTraceTag(1835612214u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "No static properties found for {0}", typeName);
		}
	}

	private IEnumerable<ResourceProperty> LoadNavigationalPropertiesDeclaredOnThisTypeWithLogging()
	{
		context.Error.SendTraceTag(1835612215u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Loading static navigational properties for {0}", typeName);
		IEnumerable<ResourceProperty> navigationList;
		try
		{
			navigationList = LoadNavigationalPropertiesDeclaredOnThisType();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1079304u, ULSCat.msoulscat_PS_OData, ex, "Failed to load static navigational properties for {0}", typeName);
			throw;
		}
		if (navigationList != null)
		{
			foreach (ResourceProperty item in navigationList)
			{
				yield return item;
			}
			context.Error.SendTraceTag(1835612216u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully loaded static navigational properties for {0}", typeName);
		}
		else
		{
			context.Error.SendTraceTag(1835612217u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "No navigational properties found for {0}", typeName);
		}
	}

	private IEnumerable<ResourceProperty> LoadPropertiesFromCustomFields()
	{
		ICustomFieldData customFieldData = GetCustomFieldDataIfHasCustomField();
		if (customFieldData == null)
		{
			yield break;
		}
		foreach (KeyValuePair<string, CfInfo> entry in customFieldData.CustomFields)
		{
			EntityTypeBase entityTypeBase = this;
			KeyValuePair<string, CfInfo> keyValuePair = entry;
			string key = keyValuePair.Key;
			KeyValuePair<string, CfInfo> keyValuePair2 = entry;
			yield return entityTypeBase.CreatePrimitiveProperty(key, keyValuePair2.Value.DataType, isKey: false);
		}
	}

	private IEnumerable<ResourceProperty> LoadPropertiesFromCustomFieldsWithLogging()
	{
		context.Error.SendTraceTag(1832481377u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Loading custom field properties for {0}", typeName);
		IEnumerable<ResourceProperty> customFieldList;
		try
		{
			customFieldList = LoadPropertiesFromCustomFields();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1079305u, ULSCat.msoulscat_PS_OData, ex, "Failed to load custom field properties for {0}", typeName);
			throw;
		}
		if (customFieldList != null)
		{
			foreach (ResourceProperty item in customFieldList)
			{
				yield return item;
			}
			context.Error.SendTraceTag(1835612257u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully loaded custom field properties for {0}", typeName);
		}
		else
		{
			context.Error.SendTraceTag(1835612258u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "No custom fields found for {0}", typeName);
		}
	}
}
