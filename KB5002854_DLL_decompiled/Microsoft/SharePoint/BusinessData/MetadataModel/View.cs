using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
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

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[ClientCallableType(ServerTypeId = "971264EB-8186-4B1D-9FB0-F3F9D2BDFB66", Name = "EntityView")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class View : MarshalByRefObject, IView
{
	private FieldCollection fields;

	private IList<ITypeDescriptor> rootTypeDescriptors;

	private IDictionary<string, IField> fieldDictionary;

	private IMethodInstance methodInstance;

	private IEntity entity;

	private bool isOfParameters;

	private bool shouldIgnoreReadOnly;

	private IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cacheStructure;

	[ClientCallable]
	public string Name => ((IMetadataStruct)methodInstance).Name;

	public IFieldCollection Fields
	{
		get
		{
			if (fields == null)
			{
				FieldCollection fieldCollection = new FieldCollection(5);
				ITypeDescriptor val = rootTypeDescriptors[0];
				ITypeDescriptorCollection childTypeDescriptors = val.GetChildTypeDescriptors();
				if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 0)
				{
					foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
					{
						IField t = (IField)(object)new Field(item);
						fieldCollection.Add(t);
					}
				}
				else
				{
					IField t2 = (IField)(object)new Field(val);
					fieldCollection.Add(t2);
				}
				fields = fieldCollection;
			}
			return (IFieldCollection)(object)fields;
		}
	}

	[ClientCallableProperty(Name = "Fields")]
	internal FieldCollection fields_Client => Fields as FieldCollection;

	internal IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> CacheStructureToUse
	{
		get
		{
			if (cacheStructure == null)
			{
				cacheStructure = new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>();
			}
			return cacheStructure;
		}
		set
		{
			cacheStructure = value;
		}
	}

	[ClientCallable]
	public string RelatedSpecificFinderName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)methodInstance.MethodInstanceType == 2)
			{
				return ((IMetadataStruct)methodInstance).Name;
			}
			EnsureEntity();
			INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances((MethodInstanceType)2);
			SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
			foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
			{
				IView specificFinderView = entity.GetSpecificFinderView(((IMetadataStruct)value).Name);
				FieldCollection fieldCollection = null;
				try
				{
					fieldCollection = ((FieldCollection)(object)Fields).SubsetComplement((FieldCollection)(object)specificFinderView.Fields, (ITypeDescriptor td) => true);
				}
				catch (InvalidOperationException inner)
				{
					ULS.SendTraceTag(2471648u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The Specific Finder view contains duplicate fields.");
					throw new InvalidProgramException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateFieldInSpecificFinder"), inner);
				}
				if (fieldCollection != null)
				{
					if (sortedDictionary.ContainsKey(fieldCollection.Count * -1))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_AmbiguousSpecificFinders"), new object[3]
						{
							((IMetadataStruct)MethodInstance).Name,
							((IMetadataStruct)Entity).Name,
							((IDataClass)Entity).Namespace
						}));
					}
					sortedDictionary[fieldCollection.Count * -1] = ((IMetadataStruct)value).Name;
				}
			}
			using (SortedDictionary<int, string>.Enumerator enumerator2 = sortedDictionary.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					return enumerator2.Current.Value;
				}
			}
			return null;
		}
	}

	public IEntity Entity
	{
		get
		{
			EnsureEntity();
			return entity;
		}
	}

	internal IMethodInstance MethodInstance => methodInstance;

	internal IEnumerable<ITypeDescriptor> RootTypeDescriptors => rootTypeDescriptors;

	internal bool IsOfParameters => isOfParameters;

	internal IDictionary<string, IField> FieldDictionary
	{
		get
		{
			if (fieldDictionary == null)
			{
				fieldDictionary = new Dictionary<string, IField>(((IReadOnlyCollection<IField>)(object)Fields).Count);
				foreach (IField item in (IEnumerable<IField>)Fields)
				{
					fieldDictionary[item.Name] = item;
				}
			}
			return fieldDictionary;
		}
	}

	internal string RootName
	{
		get
		{
			if (isOfParameters)
			{
				return Name;
			}
			return ((IMetadataStruct)rootTypeDescriptors[0]).Name;
		}
	}

	public View(IMethodInstance methodInstance)
		: this(methodInstance, ignoreReadOnly: false)
	{
	}

	internal View(IMethodInstance methodInstance, bool ignoreReadOnly)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
		switch (methodInstanceType - 1)
		{
		case 5:
		case 9:
		case 13:
		case 14:
		case 16:
		case 21:
		case 24:
		case 25:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Entity_StereotypeHasNoView"), new object[1] { methodInstance.MethodInstanceType }));
		case 0:
		case 1:
		case 3:
		case 4:
		case 6:
		case 10:
		case 11:
		case 12:
		case 19:
		case 22:
		case 23:
			InitializeView(methodInstance.GetReturnTypeDescriptor());
			break;
		case 7:
			InitializeView(methodInstance.GetMethod().GetParameters(), (TypeDescriptorFlags)1);
			break;
		case 8:
			InitializeView(methodInstance.GetMethod().GetParameters(), (TypeDescriptorFlags)2);
			break;
		default:
			throw new InvalidProgramException();
		}
		this.methodInstance = methodInstance;
		shouldIgnoreReadOnly = ignoreReadOnly;
	}

	private void InitializeView(ITypeDescriptor rootTypeDescriptor)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (rootTypeDescriptor == null)
		{
			throw new ArgumentNullException("rootTypeDescriptor");
		}
		isOfParameters = false;
		if (rootTypeDescriptor.IsCollection)
		{
			ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_cs0"), new object[1] { ((IMetadataStruct)rootTypeDescriptor).Id }), (IMetadataObject)(object)rootTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			rootTypeDescriptors = new List<ITypeDescriptor>(1);
			rootTypeDescriptors.Add(((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0]);
		}
		else
		{
			rootTypeDescriptors = new List<ITypeDescriptor>(1);
			rootTypeDescriptors.Add(rootTypeDescriptor);
		}
		fields = null;
	}

	private void InitializeView(IParameterCollection parameters, TypeDescriptorFlags checkFlags)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		isOfParameters = true;
		IDictionary<long, ITypeDescriptor> dictionary = new Dictionary<long, ITypeDescriptor>(((IReadOnlyCollection<IParameter>)(object)parameters).Count);
		IMethod val = null;
		fields = new FieldCollection(((IReadOnlyCollection<IParameter>)(object)parameters).Count);
		Queue<ITypeDescriptor> queue = new Queue<ITypeDescriptor>();
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction == 4 || (int)item.Direction == 2)
			{
				continue;
			}
			if (val == null)
			{
				val = item.GetMethod();
			}
			else if (((IMetadataStruct)val).Id != ((IMetadataStruct)item.GetMethod()).Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_View_BadRoots"), ((IMetadataStruct)item).Name, ((IMetadataStruct)item.GetMethod()).Name, ((IMetadataStruct)val).Name, "parameters"));
			}
			ITypeDescriptor rootTypeDescriptor = item.GetRootTypeDescriptor();
			queue.Enqueue(rootTypeDescriptor);
			while (queue.Count > 0)
			{
				rootTypeDescriptor = queue.Dequeue();
				if ((short)(rootTypeDescriptor.Flags & checkFlags) != 0)
				{
					dictionary[((IMetadataStruct)rootTypeDescriptor).Id] = rootTypeDescriptor;
					fields.Add((IField)(object)new Field(rootTypeDescriptor));
					continue;
				}
				foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)rootTypeDescriptor.GetChildTypeDescriptors())
				{
					queue.Enqueue(item2);
				}
			}
		}
		rootTypeDescriptors = new List<ITypeDescriptor>(dictionary.Values);
	}

	public IFieldValueDictionary GetDefaultValues()
	{
		return (IFieldValueDictionary)(object)new FieldValueDictionary(this, shouldIgnoreReadOnly);
	}

	[ClientCallableMethod(Name = "GetDefaultValues")]
	internal FieldValueDictionary GetDefaultValues_Client()
	{
		return GetDefaultValues() as FieldValueDictionary;
	}

	public string GetXmlSchema()
	{
		return FieldValueHelpers.GenerateSchema((IView)(object)this);
	}

	[ClientCallableMethod(Name = "GetXmlSchema")]
	internal string GetXmlSchema_Client()
	{
		return GetXmlSchema();
	}

	public ITypeDescriptor GetTypeDescriptor(string fieldDotNotation)
	{
		if (fieldDotNotation == null)
		{
			throw new ArgumentNullException("fieldDotNotation");
		}
		return FieldValueHelpers.GetTypeDescriptorByDotNotation((IView)(object)this, fieldDotNotation, cacheStructure);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "TypeDescriptor with the given dot notation doesn't exist.")]
	[ClientCallableMethod(Name = "GetTypeDescriptor")]
	internal TypeDescriptor GetTypeDescriptor_Client(string fieldDotNotation)
	{
		return new TypeDescriptor(GetTypeDescriptor(fieldDotNotation));
	}

	public Type GetType(string fieldDotNotation)
	{
		if (fieldDotNotation == null)
		{
			throw new ArgumentNullException("fieldDotNotation");
		}
		return FieldValueHelpers.GetTypeByDotNotation((IView)(object)this, fieldDotNotation, cacheStructure);
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null")]
	[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation doesn't exist.")]
	[ClientCallableMethod(Name = "GetType")]
	internal string GetType_Client(string fieldDotNotation)
	{
		Type type = GetType(fieldDotNotation);
		return type.ToString();
	}

	public bool Verify(string fieldDotNotation)
	{
		if (fieldDotNotation == null)
		{
			throw new ArgumentNullException("fieldDotNotation");
		}
		return FieldValueHelpers.VerifyDotNotation((IView)(object)this, fieldDotNotation, cacheStructure);
	}

	private void EnsureEntity()
	{
		if (entity == null)
		{
			IMethodInstance obj = MethodInstance;
			IAssociation val = (IAssociation)(object)((obj is IAssociation) ? obj : null);
			if (val == null)
			{
				ref IEntity reference = ref entity;
				IDataClass dataClass = MethodInstance.GetMethod().GetDataClass();
				reference = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
			}
			else
			{
				entity = val.GetDestination();
			}
		}
	}
}
