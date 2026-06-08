using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal class DataServicePropertyMap : PropertyMap
{
	private bool readOnly;

	private string memberName;

	private Type memberType;

	private MemberInfo member;

	private SPDataField field;

	private string resourceSetName;

	private Func<object, object> untypedGetter;

	private Action<object, object> untypedSetter;

	public override Type MemberType => memberType;

	public override Type StorageMemberType => memberType;

	public override bool ReadOnly => readOnly;

	public override string MemberName => memberName;

	public override MemberInfo Member => member;

	public override MemberInfo StorageMember => member;

	public override SPDataField Field => field;

	public override string ResourceSetName => resourceSetName;

	internal override Type EnumType
	{
		get
		{
			ULS.SendTraceTag(6875154u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataServicePropertyMap.EnumType is not implemented");
			throw new NotImplementedException();
		}
	}

	internal override string ForwardLookupColumnName
	{
		get
		{
			ULS.SendTraceTag(6875155u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataServicePropertyMap.ForwardLookupColumnName is not implemented");
			throw new NotImplementedException();
		}
	}

	internal override Dictionary<string, string> FieldToEnum
	{
		get
		{
			ULS.SendTraceTag(6875156u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataServicePropertyMap.FieldToEnum is not implemented");
			throw new NotImplementedException();
		}
	}

	internal override Dictionary<string, string> EnumToField
	{
		get
		{
			ULS.SendTraceTag(6875157u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataServicePropertyMap.EnumToField is not implemented");
			throw new NotImplementedException();
		}
	}

	internal override SPItemMappingInfo ItemMappingInfo
	{
		get
		{
			ULS.SendTraceTag(6875158u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataServicePropertyMap.ItemMappingInfo is not implemented");
			throw new NotImplementedException();
		}
	}

	internal DataServicePropertyMap(MemberInfo member, Type memberType, string memberName, Type transferType, string internalName, SPDataFieldType fieldType, PropertyMapType propertyMapType, AssociationType associationType, bool readOnly, bool isLookupId, bool isLookupValue, bool isCalculated, string lookupListName, SPDataField field, string resourceSetName)
		: base(transferType, isLookupId, isLookupValue, isCalculated, internalName, lookupListName, associationType, fieldType, propertyMapType)
	{
		this.readOnly = readOnly;
		this.member = member;
		this.memberName = memberName;
		this.memberType = memberType;
		this.field = field;
		this.resourceSetName = resourceSetName;
	}

	public override object GetFromEntity(object entity)
	{
		if (untypedGetter == null)
		{
			untypedGetter = (object o) => ((DataServiceEntity)o).Properties.TryGetValue(memberName, out var value) ? value : null;
		}
		return untypedGetter(entity);
	}

	public override void SetToEntity(object entity, object value)
	{
		if (untypedSetter == null)
		{
			untypedSetter = delegate(object o, object s)
			{
				((DataServiceEntity)o).Properties[memberName] = s;
			};
		}
		untypedSetter(entity, value);
	}
}
