using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E2 RID: 14050
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class AbstractInstance : MarshalByRefObject, IInstance, IFieldValueDictionaryInternal, IFieldValueDictionary
	{
		// Token: 0x060207C9 RID: 133065 RVA: 0x00B404C8 File Offset: 0x00B3E6C8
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
			ITypeDescriptor typeDescriptor = returnTypeDescriptor;
			if (returnTypeDescriptor.IsCollection)
			{
				typeDescriptor = returnTypeDescriptor.GetChildTypeDescriptors()[0];
			}
			object obj = typeDescriptor.GetParameter().TypeReflector.Instantiate(typeDescriptor, methodInstance);
			this.sourceMethodInstance = methodInstance;
			this.Initialize(typeDescriptor, obj, null);
		}

		// Token: 0x060207CA RID: 133066 RVA: 0x00B40538 File Offset: 0x00B3E738
		internal AbstractInstance(IMethodInstance methodInstance, object adapterObject, ILobSystemInstance lobSystemInstance)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (adapterObject == null)
			{
				throw new ArgumentNullException("adapterObject", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_CannotCreateFromNullAdapterObject"), new object[0]));
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			IDataClass dataClass = methodInstance.GetMethod().GetDataClass();
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			IParameter parameter = returnTypeDescriptor.GetParameter();
			IDataClass dataClass2 = parameter.GetMethod().GetDataClass();
			if (dataClass2.Id != dataClass.Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs0"), "rootTypeDescriptor");
			}
			if (!(adapterObject is GenericAdapterObject) && !parameter.TypeReflector.GetDotNetType(returnTypeDescriptor).Equals(adapterObject.GetType()))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs1"), "adapterObject");
			}
			if (lobSystemInstance.GetLobSystem().Id != dataClass2.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractInstance_cs2"), "rootTypeDescriptor");
			}
			this.sourceMethodInstance = methodInstance;
			this.Initialize(returnTypeDescriptor, adapterObject, null);
		}

		// Token: 0x060207CB RID: 133067 RVA: 0x00B40660 File Offset: 0x00B3E860
		internal AbstractInstance(IMethodInstance methodInstance, object adapterObject)
		{
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			this.sourceMethodInstance = methodInstance;
			this.Initialize(returnTypeDescriptor, adapterObject, null);
		}

		// Token: 0x060207CC RID: 133068 RVA: 0x00B4068A File Offset: 0x00B3E88A
		internal AbstractInstance(SharedEntityState sharedEntityState, object adapterObject)
		{
			this.adapterObject = adapterObject;
			this.sourceMethodInstance = sharedEntityState.MethodInstance;
			this.Initialize(sharedEntityState.RootTypeDescriptor, adapterObject, sharedEntityState.DotNotationParserCache);
		}

		// Token: 0x060207CD RID: 133069 RVA: 0x00B406B8 File Offset: 0x00B3E8B8
		internal void Initialize(ITypeDescriptor rootTD, object adapterObjectInput, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> dotNotationCache)
		{
			if (adapterObjectInput == null)
			{
				throw new BackendNullReturnException(Resources.ResourceManager.GetString("ApplicationRegistry_Entity_BackendReturnedNull"));
			}
			this.rootTypeDescriptor = rootTD;
			this.adapterObject = adapterObjectInput;
			this.fieldValueDictionary = new FieldValueDictionary(new View(this.sourceMethodInstance), this.adapterObject, dotNotationCache);
			this.dataClass = this.fieldValueDictionary.ViewDefinition.Entity;
		}

		// Token: 0x1700A5D0 RID: 42448
		// (get) Token: 0x060207CE RID: 133070 RVA: 0x00B4071E File Offset: 0x00B3E91E
		public IDataClass DataClass
		{
			get
			{
				this.VerifyDisposition();
				return this.dataClass;
			}
		}

		// Token: 0x1700A5D1 RID: 42449
		// (get) Token: 0x060207CF RID: 133071 RVA: 0x00B4072C File Offset: 0x00B3E92C
		public ITypeDescriptor TypeDescriptor
		{
			get
			{
				this.VerifyDisposition();
				return this.rootTypeDescriptor;
			}
		}

		// Token: 0x1700A5D2 RID: 42450
		// (get) Token: 0x060207D0 RID: 133072 RVA: 0x00B4073A File Offset: 0x00B3E93A
		public object AdapterObject
		{
			get
			{
				this.VerifyDisposition();
				return this.adapterObject;
			}
		}

		// Token: 0x1700A5D3 RID: 42451
		public virtual object this[IField field]
		{
			get
			{
				this.VerifyDisposition();
				if (field == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[] { "field" }));
				}
				return this.fieldValueDictionary[field];
			}
			set
			{
				this.VerifyDisposition();
				if (field == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_FieldIsNull"), new object[] { "field" }));
				}
				this.fieldValueDictionary[field] = value;
			}
		}

		// Token: 0x1700A5D4 RID: 42452
		public virtual object this[string fieldDotNotation]
		{
			get
			{
				this.VerifyDisposition();
				if (fieldDotNotation == null)
				{
					throw new ArgumentNullException("fieldDotNotation");
				}
				return this.fieldValueDictionary[fieldDotNotation];
			}
			set
			{
				this.VerifyDisposition();
				if (fieldDotNotation == null)
				{
					throw new ArgumentNullException("fieldDotNotation");
				}
				this.fieldValueDictionary[fieldDotNotation] = value;
			}
		}

		// Token: 0x1700A5D5 RID: 42453
		// (get) Token: 0x060207D5 RID: 133077 RVA: 0x00B40833 File Offset: 0x00B3EA33
		public virtual IView ViewDefinition
		{
			get
			{
				this.VerifyDisposition();
				return this.fieldValueDictionary.ViewDefinition;
			}
		}

		// Token: 0x060207D6 RID: 133078 RVA: 0x00B40846 File Offset: 0x00B3EA46
		public object CreateInstance(string fieldDotNotation)
		{
			return this.InternalFieldValueDictionary.CreateInstance(fieldDotNotation);
		}

		// Token: 0x060207D7 RID: 133079 RVA: 0x00B40854 File Offset: 0x00B3EA54
		public object CreateCollectionInstance(string fieldDotNotation, int size)
		{
			return this.InternalFieldValueDictionary.CreateCollectionInstance(fieldDotNotation, size);
		}

		// Token: 0x060207D8 RID: 133080 RVA: 0x00B40863 File Offset: 0x00B3EA63
		public int GetCollectionSize(string fieldDotNotation)
		{
			return this.InternalFieldValueDictionary.GetCollectionSize(fieldDotNotation);
		}

		// Token: 0x1700A5D6 RID: 42454
		// (get) Token: 0x060207D9 RID: 133081 RVA: 0x00B40871 File Offset: 0x00B3EA71
		internal FieldValueDictionary InternalFieldValueDictionary
		{
			get
			{
				return this.fieldValueDictionary;
			}
		}

		// Token: 0x060207DA RID: 133082
		public abstract object Execute(IMethodInstance methodToExecute);

		// Token: 0x060207DB RID: 133083
		public abstract object Execute(IMethodInstance methodToExecute, ref object[] overrideArgs);

		// Token: 0x060207DC RID: 133084 RVA: 0x00B40879 File Offset: 0x00B3EA79
		public virtual IStreamableField GetStreamableField(string streamAccessorName)
		{
			this.VerifyDisposition();
			throw new NotSupportedException();
		}

		// Token: 0x060207DD RID: 133085 RVA: 0x00B40888 File Offset: 0x00B3EA88
		public virtual IStreamableFieldDescriptorCollection GetStreamableFields()
		{
			this.VerifyDisposition();
			return EntityCommon.Instance.GetStreamableFields(this.DataClass);
		}

		// Token: 0x060207DE RID: 133086 RVA: 0x00B408AD File Offset: 0x00B3EAAD
		public virtual HashCode CalculateHashCode()
		{
			this.VerifyDisposition();
			return this.fieldValueDictionary.CalculateHashCode();
		}

		// Token: 0x060207DF RID: 133087 RVA: 0x00B408C0 File Offset: 0x00B3EAC0
		public virtual void FromXml(string xml)
		{
			this.VerifyDisposition();
			this.fieldValueDictionary.FromXml(xml);
			this.adapterObject = this.fieldValueDictionary.AdapterObject;
		}

		// Token: 0x060207E0 RID: 133088 RVA: 0x00B408E5 File Offset: 0x00B3EAE5
		public string ToXml()
		{
			this.VerifyDisposition();
			return this.fieldValueDictionary.ToXml();
		}

		// Token: 0x060207E1 RID: 133089 RVA: 0x00B408F8 File Offset: 0x00B3EAF8
		protected virtual void VerifyDisposition()
		{
			if (this.disposed)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AbstractInstance_VerifyDisposition"), new object[0]));
			}
		}

		// Token: 0x060207E2 RID: 133090 RVA: 0x00B40927 File Offset: 0x00B3EB27
		public string GetActionUrl(IAction action)
		{
			this.VerifyDisposition();
			return DataClassRuntime.Instance.GetActionUrl(this, action);
		}

		// Token: 0x060207E3 RID: 133091 RVA: 0x00B4093B File Offset: 0x00B3EB3B
		public void SetBypassingReadOnly(string fieldDotNotation, object value)
		{
			((IFieldValueDictionaryInternal)this.InternalFieldValueDictionary).SetBypassingReadOnly(fieldDotNotation, value);
		}

		// Token: 0x060207E4 RID: 133092 RVA: 0x00B4094A File Offset: 0x00B3EB4A
		public void SetIgnoringReadOnly(IField field, object value)
		{
			((IFieldValueDictionaryInternal)this.InternalFieldValueDictionary).SetIgnoringReadOnly(field, value);
		}

		// Token: 0x060207E5 RID: 133093 RVA: 0x00B40959 File Offset: 0x00B3EB59
		public void InstantiateAndSet(string fieldDotNotation, object value)
		{
			((IFieldValueDictionaryInternal)this.InternalFieldValueDictionary).InstantiateAndSet(fieldDotNotation, value);
		}

		// Token: 0x0401A943 RID: 108867
		private IDataClass dataClass;

		// Token: 0x0401A944 RID: 108868
		private ITypeDescriptor rootTypeDescriptor;

		// Token: 0x0401A945 RID: 108869
		private object adapterObject;

		// Token: 0x0401A946 RID: 108870
		private IMethodInstance sourceMethodInstance;

		// Token: 0x0401A947 RID: 108871
		private FieldValueDictionary fieldValueDictionary;

		// Token: 0x0401A948 RID: 108872
		protected bool disposed;
	}
}
