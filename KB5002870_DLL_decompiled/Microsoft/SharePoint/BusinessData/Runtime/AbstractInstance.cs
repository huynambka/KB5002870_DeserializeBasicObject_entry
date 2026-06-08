using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class AbstractInstance : MarshalByRefObject, IInstance, IFieldValueDictionaryInternal, IFieldValueDictionary
{
	private IDataClass dataClass;

	private ITypeDescriptor rootTypeDescriptor;

	private object adapterObject;

	private IMethodInstance sourceMethodInstance;

	private FieldValueDictionary fieldValueDictionary;

	protected bool disposed;

	public IDataClass DataClass
	{
		get
		{
			VerifyDisposition();
			return dataClass;
		}
	}

	public ITypeDescriptor TypeDescriptor
	{
		get
		{
			VerifyDisposition();
			return rootTypeDescriptor;
		}
	}

	public object AdapterObject
	{
		get
		{
			VerifyDisposition();
			return adapterObject;
		}
	}

	public virtual object this[IField field]
	{
		get
		{
			VerifyDisposition();
			if (field == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[1] { "field" }));
			}
			return fieldValueDictionary[field];
		}
		set
		{
			VerifyDisposition();
			if (field == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[1] { "field" }));
			}
			fieldValueDictionary[field] = value;
		}
	}

	public virtual object this[string fieldDotNotation]
	{
		get
		{
			VerifyDisposition();
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			return fieldValueDictionary[fieldDotNotation];
		}
		set
		{
			VerifyDisposition();
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			fieldValueDictionary[fieldDotNotation] = value;
		}
	}

	public virtual IView ViewDefinition
	{
		get
		{
			VerifyDisposition();
			return fieldValueDictionary.ViewDefinition;
		}
	}

	internal FieldValueDictionary InternalFieldValueDictionary => fieldValueDictionary;

	internal AbstractInstance(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		ITypeDescriptor val = returnTypeDescriptor;
		if (returnTypeDescriptor.IsCollection)
		{
			val = ((IReadOnlyCollection<ITypeDescriptor>)(object)returnTypeDescriptor.GetChildTypeDescriptors())[0];
		}
		object adapterObjectInput = val.GetParameter().TypeReflector.Instantiate(val, methodInstance);
		sourceMethodInstance = methodInstance;
		Initialize(val, adapterObjectInput, null);
	}

	internal AbstractInstance(IMethodInstance methodInstance, object adapterObject, ILobSystemInstance lobSystemInstance)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (adapterObject == null)
		{
			throw new ArgumentNullException("adapterObject", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_CannotCreateFromNullAdapterObject")));
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		IDataClass val = methodInstance.GetMethod().GetDataClass();
		ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		IParameter parameter = returnTypeDescriptor.GetParameter();
		IDataClass val2 = parameter.GetMethod().GetDataClass();
		if (((IMetadataStruct)val2).Id != ((IMetadataStruct)val).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs0"), "rootTypeDescriptor");
		}
		if (!(adapterObject is GenericAdapterObject) && !parameter.TypeReflector.GetDotNetType(returnTypeDescriptor).Equals(adapterObject.GetType()))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs1"), "adapterObject");
		}
		if (((IMetadataStruct)lobSystemInstance.GetLobSystem()).Id != ((IMetadataStruct)val2.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs2"), "rootTypeDescriptor");
		}
		sourceMethodInstance = methodInstance;
		Initialize(returnTypeDescriptor, adapterObject, null);
	}

	internal AbstractInstance(IMethodInstance methodInstance, object adapterObject)
	{
		ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		sourceMethodInstance = methodInstance;
		Initialize(returnTypeDescriptor, adapterObject, null);
	}

	internal AbstractInstance(SharedEntityState sharedEntityState, object adapterObject)
	{
		this.adapterObject = adapterObject;
		sourceMethodInstance = sharedEntityState.MethodInstance;
		Initialize(sharedEntityState.RootTypeDescriptor, adapterObject, sharedEntityState.DotNotationParserCache);
	}

	internal void Initialize(ITypeDescriptor rootTD, object adapterObjectInput, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> dotNotationCache)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (adapterObjectInput == null)
		{
			throw new BackendNullReturnException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"));
		}
		rootTypeDescriptor = rootTD;
		adapterObject = adapterObjectInput;
		fieldValueDictionary = new FieldValueDictionary(new View(sourceMethodInstance), adapterObject, dotNotationCache);
		dataClass = (IDataClass)(object)fieldValueDictionary.ViewDefinition.Entity;
	}

	public object CreateInstance(string fieldDotNotation)
	{
		return InternalFieldValueDictionary.CreateInstance(fieldDotNotation);
	}

	public object CreateCollectionInstance(string fieldDotNotation, int size)
	{
		return InternalFieldValueDictionary.CreateCollectionInstance(fieldDotNotation, size);
	}

	public int GetCollectionSize(string fieldDotNotation)
	{
		return InternalFieldValueDictionary.GetCollectionSize(fieldDotNotation);
	}

	public abstract object Execute(IMethodInstance methodToExecute);

	public abstract object Execute(IMethodInstance methodToExecute, ref object[] overrideArgs);

	public virtual IStreamableField GetStreamableField(string streamAccessorName)
	{
		VerifyDisposition();
		throw new NotSupportedException();
	}

	public virtual IStreamableFieldDescriptorCollection GetStreamableFields()
	{
		VerifyDisposition();
		return EntityCommon.Instance.GetStreamableFields(DataClass);
	}

	public virtual HashCode CalculateHashCode()
	{
		VerifyDisposition();
		return fieldValueDictionary.CalculateHashCode();
	}

	public virtual void FromXml(string xml)
	{
		VerifyDisposition();
		fieldValueDictionary.FromXml(xml);
		adapterObject = fieldValueDictionary.AdapterObject;
	}

	public string ToXml()
	{
		VerifyDisposition();
		return fieldValueDictionary.ToXml();
	}

	protected virtual void VerifyDisposition()
	{
		if (disposed)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_VerifyDisposition")));
		}
	}

	public string GetActionUrl(IAction action)
	{
		VerifyDisposition();
		return DataClassRuntime.Instance.GetActionUrl((IInstance)(object)this, action);
	}

	public void SetBypassingReadOnly(string fieldDotNotation, object value)
	{
		((IFieldValueDictionaryInternal)InternalFieldValueDictionary).SetBypassingReadOnly(fieldDotNotation, value);
	}

	public void SetIgnoringReadOnly(IField field, object value)
	{
		((IFieldValueDictionaryInternal)InternalFieldValueDictionary).SetIgnoringReadOnly(field, value);
	}

	public void InstantiateAndSet(string fieldDotNotation, object value)
	{
		((IFieldValueDictionaryInternal)InternalFieldValueDictionary).InstantiateAndSet(fieldDotNotation, value);
	}
}
