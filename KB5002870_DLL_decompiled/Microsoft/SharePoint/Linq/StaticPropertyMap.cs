using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal class StaticPropertyMap : PropertyMap
{
	private bool readOnly;

	private Type enumType;

	private PropertyInfo member;

	private FieldInfo storageMember;

	private string forwardLookupColumnName;

	private Dictionary<string, string> fieldToEnum;

	private Dictionary<string, string> enumToField;

	private SPItemMappingInfo itemMappingInfo;

	private Func<object, object> untypedEntityGetter;

	private Action<object, object> untypedEntitySetter;

	public override Type MemberType => member.PropertyType;

	public override Type StorageMemberType => storageMember.FieldType;

	public override bool ReadOnly => readOnly;

	public override string MemberName => member.Name;

	public override MemberInfo Member => member;

	public override MemberInfo StorageMember => storageMember;

	public override SPDataField Field
	{
		get
		{
			ULS.SendTraceTag(6877205u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "StaticPropertyMap.Field is not implemented");
			throw new NotImplementedException();
		}
	}

	public override string ResourceSetName
	{
		get
		{
			ULS.SendTraceTag(6877206u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "StaticPropertyMap.ResourceSetName is not implemented");
			throw new NotImplementedException();
		}
	}

	internal override Type EnumType => enumType;

	internal override string ForwardLookupColumnName => forwardLookupColumnName;

	internal override Dictionary<string, string> FieldToEnum => fieldToEnum;

	internal override Dictionary<string, string> EnumToField => enumToField;

	internal override SPItemMappingInfo ItemMappingInfo => itemMappingInfo;

	public StaticPropertyMap(PropertyInfo member, FieldInfo storageMember, PropertyMapType propertyMapType, string internalName, Type transferType, SPDataFieldType fieldType, AssociationType associationType, string forwardLookupColumnName, Dictionary<string, string> fieldToEnum, Dictionary<string, string> enumToField, Type enumType, bool readOnly, bool isLookupId, bool isLookupValue, bool isCalculated, string lookupListName, SPItemMappingInfo itemMappingInfo)
		: base(transferType, isLookupId, isLookupValue, isCalculated, internalName, lookupListName, associationType, fieldType, propertyMapType)
	{
		this.member = member;
		this.storageMember = storageMember;
		this.readOnly = readOnly;
		this.enumType = enumType;
		this.fieldToEnum = fieldToEnum;
		this.enumToField = enumToField;
		this.itemMappingInfo = itemMappingInfo;
		this.forwardLookupColumnName = forwardLookupColumnName;
	}

	public override object GetFromEntity(object entity)
	{
		if (untypedEntityGetter == null)
		{
			untypedEntityGetter = GetUntypedEntityGetter();
		}
		return untypedEntityGetter(entity);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private Func<object, object> GetUntypedEntityGetter()
	{
		DynamicMethod dynamicMethod = new DynamicMethod("Get_" + storageMember.Name, typeof(object), new Type[1] { typeof(object) }, storageMember.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Castclass, storageMember.DeclaringType);
		iLGenerator.Emit(OpCodes.Ldfld, storageMember);
		if (storageMember.FieldType.IsValueType)
		{
			iLGenerator.Emit(OpCodes.Box, storageMember.FieldType);
		}
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<object, object>)dynamicMethod.CreateDelegate(typeof(Func<object, object>));
	}

	public override void SetToEntity(object entity, object value)
	{
		if (untypedEntitySetter == null)
		{
			untypedEntitySetter = GetUntypedEntitySetter();
		}
		untypedEntitySetter(entity, value);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private Action<object, object> GetUntypedEntitySetter()
	{
		DynamicMethod dynamicMethod = new DynamicMethod("Set_" + storageMember.Name, null, new Type[2]
		{
			typeof(object),
			typeof(object)
		}, storageMember.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Castclass, storageMember.DeclaringType);
		iLGenerator.Emit(OpCodes.Ldarg_1);
		if (PropertyMapType.Enum == base.PropertyMapType || base.IsLookupId || IsValueType(base.FieldType))
		{
			iLGenerator.Emit(OpCodes.Unbox_Any, storageMember.FieldType);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Castclass, storageMember.FieldType);
		}
		iLGenerator.Emit(OpCodes.Stfld, storageMember);
		iLGenerator.Emit(OpCodes.Ret);
		return (Action<object, object>)dynamicMethod.CreateDelegate(typeof(Action<object, object>));
	}

	private static bool IsValueType(SPDataFieldType fieldType)
	{
		if (SPDataFieldType.AllDayEvent != fieldType && SPDataFieldType.Attachments != fieldType && SPDataFieldType.Boolean != fieldType && SPDataFieldType.DateTime != fieldType && SPDataFieldType.CrossProjectLink != fieldType && SPDataFieldType.Recurrence != fieldType && SPDataFieldType.Guid != fieldType && SPDataFieldType.WorkflowStatus != fieldType && SPDataFieldType.ThreadIndex != fieldType && SPDataFieldType.MaxItems != fieldType && SPDataFieldType.Counter != fieldType && SPDataFieldType.Integer != fieldType && SPDataFieldType.Currency != fieldType && SPDataFieldType.Number != fieldType)
		{
			return SPDataFieldType.Geolocation == fieldType;
		}
		return true;
	}
}
