using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003645 RID: 13893
	[ClientCallableType(ServerTypeId = "971264EB-8186-4B1D-9FB0-F3F9D2BDFB66", Name = "EntityView")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class View : MarshalByRefObject, IView
	{
		// Token: 0x06020421 RID: 132129 RVA: 0x00B2DC05 File Offset: 0x00B2BE05
		public View(IMethodInstance methodInstance)
			: this(methodInstance, false)
		{
		}

		// Token: 0x06020422 RID: 132130 RVA: 0x00B2DC10 File Offset: 0x00B2BE10
		internal View(IMethodInstance methodInstance, bool ignoreReadOnly)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			switch (methodInstance.MethodInstanceType)
			{
			case MethodInstanceType.Finder:
			case MethodInstanceType.SpecificFinder:
			case MethodInstanceType.GenericInvoker:
			case MethodInstanceType.IdEnumerator:
			case MethodInstanceType.AccessChecker:
			case MethodInstanceType.ChangedIdEnumerator:
			case MethodInstanceType.DeletedIdEnumerator:
			case MethodInstanceType.AssociationNavigator:
			case MethodInstanceType.BulkSpecificFinder:
			case MethodInstanceType.BulkAssociationNavigator:
			case MethodInstanceType.BulkIdEnumerator:
				this.InitializeView(methodInstance.GetReturnTypeDescriptor());
				goto IL_00FE;
			case MethodInstanceType.Scalar:
			case MethodInstanceType.Deleter:
			case MethodInstanceType.Associator:
			case MethodInstanceType.Disassociator:
			case MethodInstanceType.BinarySecurityDescriptorAccessor:
			case MethodInstanceType.BulkAssociatedIdEnumerator:
			case MethodInstanceType.EventSubscriber:
			case MethodInstanceType.EventUnsubscriber:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Entity_StereotypeHasNoView"), new object[] { methodInstance.MethodInstanceType }));
			case MethodInstanceType.Creator:
				this.InitializeView(methodInstance.GetMethod().GetParameters(), TypeDescriptorFlags.CreatorField);
				goto IL_00FE;
			case MethodInstanceType.Updater:
				this.InitializeView(methodInstance.GetMethod().GetParameters(), TypeDescriptorFlags.UpdaterField);
				goto IL_00FE;
			}
			throw new InvalidProgramException();
			IL_00FE:
			this.methodInstance = methodInstance;
			this.shouldIgnoreReadOnly = ignoreReadOnly;
		}

		// Token: 0x06020423 RID: 132131 RVA: 0x00B2DD2C File Offset: 0x00B2BF2C
		private void InitializeView(ITypeDescriptor rootTypeDescriptor)
		{
			if (rootTypeDescriptor == null)
			{
				throw new ArgumentNullException("rootTypeDescriptor");
			}
			this.isOfParameters = false;
			if (rootTypeDescriptor.IsCollection)
			{
				ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
				if (childTypeDescriptors.Count != 1)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_cs0"), new object[] { rootTypeDescriptor.Id }), rootTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
				}
				this.rootTypeDescriptors = new List<ITypeDescriptor>(1);
				this.rootTypeDescriptors.Add(childTypeDescriptors[0]);
			}
			else
			{
				this.rootTypeDescriptors = new List<ITypeDescriptor>(1);
				this.rootTypeDescriptors.Add(rootTypeDescriptor);
			}
			this.fields = null;
		}

		// Token: 0x06020424 RID: 132132 RVA: 0x00B2DDE8 File Offset: 0x00B2BFE8
		private void InitializeView(IParameterCollection parameters, TypeDescriptorFlags checkFlags)
		{
			this.isOfParameters = true;
			IDictionary<long, ITypeDescriptor> dictionary = new Dictionary<long, ITypeDescriptor>(parameters.Count);
			IMethod method = null;
			this.fields = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection(parameters.Count);
			Queue<ITypeDescriptor> queue = new Queue<ITypeDescriptor>();
			foreach (IParameter parameter in parameters)
			{
				if (parameter.Direction != DirectionType.Return && parameter.Direction != DirectionType.Out)
				{
					if (method == null)
					{
						method = parameter.GetMethod();
					}
					else if (method.Id != parameter.GetMethod().Id)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_BadRoots"), new object[]
						{
							parameter.Name,
							parameter.GetMethod().Name,
							method.Name,
							"parameters"
						}));
					}
					ITypeDescriptor typeDescriptor = parameter.GetRootTypeDescriptor();
					queue.Enqueue(typeDescriptor);
					while (queue.Count > 0)
					{
						typeDescriptor = queue.Dequeue();
						if ((short)(typeDescriptor.Flags & checkFlags) != 0)
						{
							dictionary[typeDescriptor.Id] = typeDescriptor;
							this.fields.Add(new Field(typeDescriptor));
						}
						else
						{
							foreach (ITypeDescriptor typeDescriptor2 in typeDescriptor.GetChildTypeDescriptors())
							{
								queue.Enqueue(typeDescriptor2);
							}
						}
					}
				}
			}
			this.rootTypeDescriptors = new List<ITypeDescriptor>(dictionary.Values);
		}

		// Token: 0x1700A519 RID: 42265
		// (get) Token: 0x06020425 RID: 132133 RVA: 0x00B2DFAC File Offset: 0x00B2C1AC
		[ClientCallable]
		public string Name
		{
			get
			{
				return this.methodInstance.Name;
			}
		}

		// Token: 0x1700A51A RID: 42266
		// (get) Token: 0x06020426 RID: 132134 RVA: 0x00B2DFBC File Offset: 0x00B2C1BC
		public IFieldCollection Fields
		{
			get
			{
				if (this.fields == null)
				{
					Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection fieldCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection(5);
					ITypeDescriptor typeDescriptor = this.rootTypeDescriptors[0];
					ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
					if (childTypeDescriptors.Count != 0)
					{
						using (IEnumerator<ITypeDescriptor> enumerator = childTypeDescriptors.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								ITypeDescriptor typeDescriptor2 = enumerator.Current;
								IField field = new Field(typeDescriptor2);
								fieldCollection.Add(field);
							}
							goto IL_0074;
						}
					}
					IField field2 = new Field(typeDescriptor);
					fieldCollection.Add(field2);
					IL_0074:
					this.fields = fieldCollection;
				}
				return this.fields;
			}
		}

		// Token: 0x1700A51B RID: 42267
		// (get) Token: 0x06020427 RID: 132135 RVA: 0x00B2E05C File Offset: 0x00B2C25C
		[ClientCallableProperty(Name = "Fields")]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection fields_Client
		{
			get
			{
				return this.Fields as Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection;
			}
		}

		// Token: 0x06020428 RID: 132136 RVA: 0x00B2E069 File Offset: 0x00B2C269
		public IFieldValueDictionary GetDefaultValues()
		{
			return new FieldValueDictionary(this, this.shouldIgnoreReadOnly);
		}

		// Token: 0x06020429 RID: 132137 RVA: 0x00B2E077 File Offset: 0x00B2C277
		[ClientCallableMethod(Name = "GetDefaultValues")]
		internal FieldValueDictionary GetDefaultValues_Client()
		{
			return this.GetDefaultValues() as FieldValueDictionary;
		}

		// Token: 0x0602042A RID: 132138 RVA: 0x00B2E084 File Offset: 0x00B2C284
		public string GetXmlSchema()
		{
			return FieldValueHelpers.GenerateSchema(this);
		}

		// Token: 0x0602042B RID: 132139 RVA: 0x00B2E08C File Offset: 0x00B2C28C
		[ClientCallableMethod(Name = "GetXmlSchema")]
		internal string GetXmlSchema_Client()
		{
			return this.GetXmlSchema();
		}

		// Token: 0x0602042C RID: 132140 RVA: 0x00B2E094 File Offset: 0x00B2C294
		public ITypeDescriptor GetTypeDescriptor(string fieldDotNotation)
		{
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			return FieldValueHelpers.GetTypeDescriptorByDotNotation(this, fieldDotNotation, this.cacheStructure);
		}

		// Token: 0x0602042D RID: 132141 RVA: 0x00B2E0B1 File Offset: 0x00B2C2B1
		[ClientCallableMethod(Name = "GetTypeDescriptor")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null")]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "TypeDescriptor with the given dot notation doesn't exist.")]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.TypeDescriptor GetTypeDescriptor_Client(string fieldDotNotation)
		{
			return new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.TypeDescriptor(this.GetTypeDescriptor(fieldDotNotation));
		}

		// Token: 0x0602042E RID: 132142 RVA: 0x00B2E0BF File Offset: 0x00B2C2BF
		public Type GetType(string fieldDotNotation)
		{
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			return FieldValueHelpers.GetTypeByDotNotation(this, fieldDotNotation, this.cacheStructure);
		}

		// Token: 0x0602042F RID: 132143 RVA: 0x00B2E0DC File Offset: 0x00B2C2DC
		[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation doesn't exist.")]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null")]
		[ClientCallableMethod(Name = "GetType")]
		internal string GetType_Client(string fieldDotNotation)
		{
			Type type = this.GetType(fieldDotNotation);
			return type.ToString();
		}

		// Token: 0x06020430 RID: 132144 RVA: 0x00B2E0F7 File Offset: 0x00B2C2F7
		public bool Verify(string fieldDotNotation)
		{
			if (fieldDotNotation == null)
			{
				throw new ArgumentNullException("fieldDotNotation");
			}
			return FieldValueHelpers.VerifyDotNotation(this, fieldDotNotation, this.cacheStructure);
		}

		// Token: 0x1700A51C RID: 42268
		// (get) Token: 0x06020431 RID: 132145 RVA: 0x00B2E114 File Offset: 0x00B2C314
		// (set) Token: 0x06020432 RID: 132146 RVA: 0x00B2E12F File Offset: 0x00B2C32F
		internal IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> CacheStructureToUse
		{
			get
			{
				if (this.cacheStructure == null)
				{
					this.cacheStructure = new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>();
				}
				return this.cacheStructure;
			}
			set
			{
				this.cacheStructure = value;
			}
		}

		// Token: 0x1700A51D RID: 42269
		// (get) Token: 0x06020433 RID: 132147 RVA: 0x00B2E13C File Offset: 0x00B2C33C
		[ClientCallable]
		public string RelatedSpecificFinderName
		{
			get
			{
				if (this.methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
				{
					return this.methodInstance.Name;
				}
				this.EnsureEntity();
				INamedMethodInstanceDictionary methodInstances = this.entity.GetMethodInstances(MethodInstanceType.SpecificFinder);
				SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
				foreach (IMethodInstance methodInstance in methodInstances.Values)
				{
					IView specificFinderView = this.entity.GetSpecificFinderView(methodInstance.Name);
					Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection fieldCollection = null;
					try
					{
						fieldCollection = ((Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection)this.Fields).SubsetComplement((Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection)specificFinderView.Fields, (ITypeDescriptor td) => true);
					}
					catch (InvalidOperationException ex)
					{
						ULS.SendTraceTag(2471648U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The Specific Finder view contains duplicate fields.");
						throw new InvalidProgramException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateFieldInSpecificFinder"), ex);
					}
					if (fieldCollection != null)
					{
						if (sortedDictionary.ContainsKey(fieldCollection.Count * -1))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_AmbiguousSpecificFinders"), new object[]
							{
								this.MethodInstance.Name,
								this.Entity.Name,
								this.Entity.Namespace
							}));
						}
						sortedDictionary[fieldCollection.Count * -1] = methodInstance.Name;
					}
				}
				using (SortedDictionary<int, string>.Enumerator enumerator2 = sortedDictionary.GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						KeyValuePair<int, string> keyValuePair = enumerator2.Current;
						return keyValuePair.Value;
					}
				}
				return null;
			}
		}

		// Token: 0x1700A51E RID: 42270
		// (get) Token: 0x06020434 RID: 132148 RVA: 0x00B2E33C File Offset: 0x00B2C53C
		public IEntity Entity
		{
			get
			{
				this.EnsureEntity();
				return this.entity;
			}
		}

		// Token: 0x06020435 RID: 132149 RVA: 0x00B2E34C File Offset: 0x00B2C54C
		private void EnsureEntity()
		{
			if (this.entity == null)
			{
				IAssociation association = this.MethodInstance as IAssociation;
				if (association == null)
				{
					this.entity = this.MethodInstance.GetMethod().GetDataClass() as IEntity;
					return;
				}
				this.entity = association.GetDestination();
			}
		}

		// Token: 0x1700A51F RID: 42271
		// (get) Token: 0x06020436 RID: 132150 RVA: 0x00B2E398 File Offset: 0x00B2C598
		internal IMethodInstance MethodInstance
		{
			get
			{
				return this.methodInstance;
			}
		}

		// Token: 0x1700A520 RID: 42272
		// (get) Token: 0x06020437 RID: 132151 RVA: 0x00B2E3A0 File Offset: 0x00B2C5A0
		internal IEnumerable<ITypeDescriptor> RootTypeDescriptors
		{
			get
			{
				return this.rootTypeDescriptors;
			}
		}

		// Token: 0x1700A521 RID: 42273
		// (get) Token: 0x06020438 RID: 132152 RVA: 0x00B2E3A8 File Offset: 0x00B2C5A8
		internal bool IsOfParameters
		{
			get
			{
				return this.isOfParameters;
			}
		}

		// Token: 0x1700A522 RID: 42274
		// (get) Token: 0x06020439 RID: 132153 RVA: 0x00B2E3B0 File Offset: 0x00B2C5B0
		internal IDictionary<string, IField> FieldDictionary
		{
			get
			{
				if (this.fieldDictionary == null)
				{
					this.fieldDictionary = new Dictionary<string, IField>(this.Fields.Count);
					foreach (IField field in this.Fields)
					{
						this.fieldDictionary[field.Name] = field;
					}
				}
				return this.fieldDictionary;
			}
		}

		// Token: 0x1700A523 RID: 42275
		// (get) Token: 0x0602043A RID: 132154 RVA: 0x00B2E42C File Offset: 0x00B2C62C
		internal string RootName
		{
			get
			{
				if (this.isOfParameters)
				{
					return this.Name;
				}
				return this.rootTypeDescriptors[0].Name;
			}
		}

		// Token: 0x0401A580 RID: 107904
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.FieldCollection fields;

		// Token: 0x0401A581 RID: 107905
		private IList<ITypeDescriptor> rootTypeDescriptors;

		// Token: 0x0401A582 RID: 107906
		private IDictionary<string, IField> fieldDictionary;

		// Token: 0x0401A583 RID: 107907
		private IMethodInstance methodInstance;

		// Token: 0x0401A584 RID: 107908
		private IEntity entity;

		// Token: 0x0401A585 RID: 107909
		private bool isOfParameters;

		// Token: 0x0401A586 RID: 107910
		private bool shouldIgnoreReadOnly;

		// Token: 0x0401A587 RID: 107911
		private IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cacheStructure;
	}
}
