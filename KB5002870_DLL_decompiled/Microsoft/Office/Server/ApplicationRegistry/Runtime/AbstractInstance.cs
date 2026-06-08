using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class AbstractInstance : IInstance
{
	private DataClass dataClass;

	private TypeDescriptor rootTypeDescriptor;

	private object adapterObject;

	private Type adapterObjectType;

	private IDictionary<string, MemberInfo> memberInfoDictionary;

	public DataClass DataClass => dataClass;

	public TypeDescriptor TypeDescriptor => rootTypeDescriptor;

	public object AdapterObject => adapterObject;

	public virtual object this[Field field]
	{
		get
		{
			if (field == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8565), new object[1] { "field" }));
			}
			if (field.Name == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8566), new object[1] { "field" }));
			}
			return this[field.Name];
		}
	}

	public virtual object this[string fieldName]
	{
		get
		{
			if (fieldName == null)
			{
				throw new ArgumentNullException("fieldName");
			}
			DbAdapterObject dbAdapterObject = adapterObject as DbAdapterObject;
			DataRow dataRow = adapterObject as DataRow;
			if (dbAdapterObject != null)
			{
				try
				{
					object obj = dbAdapterObject[fieldName];
					if (obj == DBNull.Value)
					{
						return null;
					}
					return dbAdapterObject[fieldName];
				}
				catch (ArgumentException innerException)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8872), new object[1] { fieldName }), "fieldName", innerException);
				}
			}
			if (dataRow != null)
			{
				try
				{
					object obj2 = dataRow[fieldName];
					if (obj2 == DBNull.Value)
					{
						return null;
					}
					return dataRow[fieldName];
				}
				catch (ArgumentException innerException2)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8872), new object[1] { fieldName }), "fieldName", innerException2);
				}
			}
			if (adapterObject != null)
			{
				MemberInfo memberInfo = null;
				memberInfo = ((memberInfoDictionary == null || !memberInfoDictionary.ContainsKey(fieldName)) ? Util.ProbeType(adapterObjectType, fieldName, BindingFlags.Instance | BindingFlags.Public) : memberInfoDictionary[fieldName]);
				if (memberInfo != null)
				{
					FieldInfo fieldInfo = memberInfo as FieldInfo;
					if (fieldInfo != null)
					{
						return fieldInfo.GetValue(adapterObject);
					}
					PropertyInfo propertyInfo = memberInfo as PropertyInfo;
					if (propertyInfo != null)
					{
						return propertyInfo.GetValue(adapterObject, null);
					}
					throw new InvalidProgramException();
				}
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8874), new object[1] { fieldName }), "fieldName");
			}
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8875));
		}
	}

	public virtual Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View ViewDefinition => new Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View(TypeDescriptor);

	public AbstractInstance(MethodInstance methodInstance, LobSystemInstance lobSystemInstance)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		TypeDescriptor typeDescriptor = returnTypeDescriptor;
		if (returnTypeDescriptor.IsCollection)
		{
			typeDescriptor = returnTypeDescriptor.GetChildTypeDescriptors()[0];
		}
		object obj = typeDescriptor.GetParameter().TypeReflector.Instantiate(typeDescriptor, methodInstance);
		if (!(methodInstance is Association association))
		{
			Initialize(methodInstance.GetMethod().GetDataClass(), typeDescriptor, obj);
		}
		else
		{
			Initialize(association.GetDestination(), typeDescriptor, obj);
		}
	}

	public AbstractInstance(DataClass dataClass, TypeDescriptor rootTypeDescriptor, object adapterObject, LobSystemInstance lobSystemInstance)
	{
		if (dataClass == null)
		{
			throw new ArgumentNullException("dataClass");
		}
		if (rootTypeDescriptor == null)
		{
			throw new ArgumentNullException("rootTypeDescriptor");
		}
		if (adapterObject == null)
		{
			throw new ArgumentNullException("adapterObject", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8564)));
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		Parameter parameter = rootTypeDescriptor.GetParameter();
		DataClass dataClass2 = parameter.GetMethod().GetDataClass();
		if (dataClass2.Id != dataClass.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8869), "rootTypeDescriptor");
		}
		if (!(adapterObject is DbAdapterObject) && !parameter.TypeReflector.GetDotNetType(rootTypeDescriptor).Equals(adapterObject.GetType()))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8870), "adapterObject");
		}
		if (lobSystemInstance.GetLobSystem().Id != dataClass2.GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8871), "rootTypeDescriptor");
		}
		Initialize(dataClass, rootTypeDescriptor, adapterObject);
	}

	internal AbstractInstance(DataClass dataClass, TypeDescriptor rootTypeDescriptor, object adapterObject)
	{
		Initialize(dataClass, rootTypeDescriptor, adapterObject);
	}

	internal AbstractInstance(SharedEntityState sharedEntityState, object adapterObject)
	{
		this.adapterObject = adapterObject;
		if (!sharedEntityState.IsSampleObjectSet && CanUseAdapterObjectSampling())
		{
			sharedEntityState.SetSampleAdapterObject(adapterObject);
		}
		if (CanUseAdapterObjectSampling() && sharedEntityState.MemberInfoDictionary != null)
		{
			memberInfoDictionary = sharedEntityState.MemberInfoDictionary;
		}
		Initialize(sharedEntityState.TargetEntity, sharedEntityState.RootTypeDescriptor, adapterObject);
	}

	internal void Initialize(DataClass dataClass, TypeDescriptor rootTypeDescriptor, object adapterObject)
	{
		this.dataClass = dataClass;
		this.rootTypeDescriptor = rootTypeDescriptor;
		this.adapterObject = adapterObject;
		adapterObjectType = adapterObject.GetType();
	}

	public abstract object Execute(MethodInstance methodToExecute, LobSystemInstance lobSystemInstance);

	public abstract object Execute(MethodInstance methodToExecute, LobSystemInstance lobSystemInstance, ref object[] overrideArgs);

	protected virtual bool CanUseAdapterObjectSampling()
	{
		return false;
	}
}
