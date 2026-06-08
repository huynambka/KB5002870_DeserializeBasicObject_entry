using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Method : MetadataObject, IMethodInternal, IMethod, IMetadataObject, IMetadataStruct, IParseContextMethod, IParseContextMetadataObject
{
	private string lobName;

	private bool isStatic;

	private DataClass dataClass;

	private NamedMethodInstanceDictionary methodInstances;

	private ParameterCollection parameters;

	private FilterDescriptorCollection filterDescriptors;

	private FilterDescriptorCollection systemFilterDescriptors;

	private FilterDescriptorCollection allFilterDescriptors;

	public bool IsStatic => isStatic;

	public string LobName => lobName;

	internal Method(string name, IDynamicMetadataProvider provider, string lobName, bool isStatic, DataClass dataClass)
		: base(name, provider)
	{
		if (dataClass == null)
		{
			throw new ArgumentNullException("dataClass");
		}
		this.isStatic = isStatic;
		this.dataClass = dataClass;
		this.lobName = lobName;
		if (lobName == null)
		{
			this.lobName = name;
		}
	}

	public IDataClass GetDataClass()
	{
		return (IDataClass)(object)dataClass;
	}

	public INamedMethodInstanceDictionary GetMethodInstances()
	{
		if (methodInstances == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				methodInstances = base.DynamicMetadataProvider.GetMethodInstances(this);
			}
			else
			{
				methodInstances = new NamedMethodInstanceDictionary();
			}
		}
		return (INamedMethodInstanceDictionary)(object)methodInstances;
	}

	public IParameterCollection GetParameters()
	{
		if (parameters == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				parameters = base.DynamicMetadataProvider.GetParameters(this);
			}
			else
			{
				parameters = new ParameterCollection(5);
			}
		}
		return (IParameterCollection)(object)parameters;
	}

	public IFilterDescriptorCollection GetFilterDescriptors()
	{
		if (filterDescriptors == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				filterDescriptors = base.DynamicMetadataProvider.GetFilterDescriptors(this);
			}
			else
			{
				filterDescriptors = new FilterDescriptorCollection(2);
			}
		}
		return (IFilterDescriptorCollection)(object)filterDescriptors;
	}

	public IFilterDescriptorCollection GetSystemFilterDescriptors()
	{
		if (systemFilterDescriptors == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				systemFilterDescriptors = base.DynamicMetadataProvider.GetSystemFilterDescriptors(this);
			}
			else
			{
				systemFilterDescriptors = new FilterDescriptorCollection(2);
			}
		}
		return (IFilterDescriptorCollection)(object)systemFilterDescriptors;
	}

	IFilterDescriptorCollection IMethodInternal.GetAllFilterDescriptors()
	{
		if (allFilterDescriptors == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				allFilterDescriptors = base.DynamicMetadataProvider.GetAllFilterDescriptors(this);
			}
			else
			{
				allFilterDescriptors = new FilterDescriptorCollection(2);
			}
		}
		return (IFilterDescriptorCollection)(object)allFilterDescriptors;
	}

	public IFilterCollection GetFilters(IMethodInstance methodInstance)
	{
		return MethodRuntime.Instance.GetFilters((IMethod)(object)this, methodInstance);
	}

	public object[] CreateDefaultParameterInstances(IMethodInstance forMethodInstance)
	{
		return MethodRuntime.Instance.CreateDefaultParameterInstances((IMethod)(object)this, forMethodInstance);
	}

	object[] IMethodInternal.CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters)
	{
		return MethodRuntime.Instance.CreateDefaultParameterInstancesInternal((IMethod)(object)this, forMethodInstance, nonReturnParameters);
	}

	IParameterCollection IMethodInternal.GetNonReturnParameters()
	{
		return MethodRuntime.Instance.GetNonReturnParameters((IMethod)(object)this);
	}

	internal static Method ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return MethodParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string lobName, bool isStatic)
		{
			Method method = new Method(name, null, lobName, isStatic, entity);
			method.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return method;
		}, delegate(Method method)
		{
			method.ReadResources(xmlReader, parseContext, packageContents);
		}, delegate(Method method)
		{
			FilterDescriptor filterDescriptor = FilterDescriptor.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
			method.AddFilterDescriptor(filterDescriptor);
			return filterDescriptor;
		}, delegate(Method method)
		{
			Parameter parameter = Parameter.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
			method.AddParameter(parameter);
			return parameter;
		}, delegate(Method method)
		{
			MethodInstance methodInstance = MethodInstance.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
			method.AddMethodInstance(methodInstance);
			return methodInstance;
		}, delegate(Method method)
		{
			Association association = Association.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
			method.AddMethodInstance(association);
			return association;
		}, delegate(MethodInstance methodInstance, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap)
		{
			foreach (KeyValuePair<IParseContextTypeDescriptor, object> item in defaultValueMap)
			{
				TypeDescriptor typeDescriptor = item.Key as TypeDescriptor;
				typeDescriptor.SetDefaultValue((IMethodInstance)(object)methodInstance, item.Value);
			}
		});
	}

	internal static Method MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return MethodParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			IMethod val = null;
			((IReadOnlyDictionary<string, IMethod>)(object)entity.GetMethods()).TryGetValue(name, ref val);
			return (Method)(object)val;
		}, delegate(Method method)
		{
			method.ReadResources(xmlReader, parseContext, packageContents);
		}, (Method method) => FilterDescriptor.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => Parameter.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => MethodInstance.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => Association.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog));
	}

	protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		base.ReadResources(xmlReader, parseContext, packageContents);
		base.ReadXmlSecurity(xmlReader, parseContext, commit: true);
	}

	private void AddMethodInstance(MethodInstance methodInstance)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		NamedMethodInstanceDictionary namedMethodInstanceDictionary = GetMethodInstances() as NamedMethodInstanceDictionary;
		if (namedMethodInstanceDictionary == null)
		{
			if (methodInstances != null)
			{
				namedMethodInstanceDictionary = new NamedMethodInstanceDictionary(methodInstances.Count);
				foreach (KeyValuePair<string, IMethodInstance> methodInstance2 in methodInstances)
				{
					namedMethodInstanceDictionary.Set(methodInstance2.Key, methodInstance2.Value);
				}
			}
			else
			{
				namedMethodInstanceDictionary = new NamedMethodInstanceDictionary();
			}
			methodInstances = namedMethodInstanceDictionary;
		}
		if (!namedMethodInstanceDictionary.ContainsKey(methodInstance.Name))
		{
			namedMethodInstanceDictionary.Set(methodInstance.Name, (IMethodInstance)(object)methodInstance);
			return;
		}
		throw new DuplicateMetadataObjectException((IMetadataObject)(object)methodInstance, "Name", ExceptionHelper.Instance);
	}

	private void AddFilterDescriptor(FilterDescriptor filterDescriptor)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Invalid comparison between Unknown and I4
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Invalid comparison between Unknown and I4
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Invalid comparison between Unknown and I4
		FilterDescriptorCollection filterDescriptorCollection = GetFilterDescriptors() as FilterDescriptorCollection;
		if (filterDescriptorCollection == null)
		{
			if (filterDescriptors != null)
			{
				filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptors.Count);
				foreach (FilterDescriptor filterDescriptor5 in filterDescriptors)
				{
					filterDescriptorCollection.Add((IFilterDescriptor)(object)filterDescriptor5);
				}
			}
			else
			{
				filterDescriptorCollection = new FilterDescriptorCollection(5);
			}
			filterDescriptors = filterDescriptorCollection;
		}
		foreach (FilterDescriptor item in filterDescriptorCollection)
		{
			if (item.Name.Equals(filterDescriptor.Name))
			{
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)filterDescriptor, "Name", ExceptionHelper.Instance);
			}
		}
		FilterDescriptorCollection filterDescriptorCollection2 = GetSystemFilterDescriptors() as FilterDescriptorCollection;
		if (filterDescriptorCollection2 == null)
		{
			if (systemFilterDescriptors != null)
			{
				filterDescriptorCollection2 = new FilterDescriptorCollection(systemFilterDescriptors.Count);
				foreach (FilterDescriptor systemFilterDescriptor in systemFilterDescriptors)
				{
					filterDescriptorCollection2.Add((IFilterDescriptor)(object)systemFilterDescriptor);
				}
			}
			else
			{
				filterDescriptorCollection2 = new FilterDescriptorCollection(5);
			}
			systemFilterDescriptors = filterDescriptorCollection2;
		}
		foreach (FilterDescriptor item2 in filterDescriptorCollection2)
		{
			if (item2.Name.Equals(filterDescriptor.Name))
			{
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)filterDescriptor, "Name", ExceptionHelper.Instance);
			}
		}
		FilterDescriptorCollection filterDescriptorCollection3 = ((IMethodInternal)this).GetAllFilterDescriptors() as FilterDescriptorCollection;
		if (filterDescriptorCollection3 == null)
		{
			if (filterDescriptors != null)
			{
				filterDescriptorCollection3 = new FilterDescriptorCollection(allFilterDescriptors.Count);
				foreach (FilterDescriptor filterDescriptor6 in filterDescriptors)
				{
					filterDescriptorCollection3.Add((IFilterDescriptor)(object)filterDescriptor6);
				}
			}
			else
			{
				filterDescriptorCollection3 = new FilterDescriptorCollection(5);
			}
			allFilterDescriptors = filterDescriptorCollection3;
		}
		foreach (FilterDescriptor item3 in filterDescriptorCollection3)
		{
			if (item3.Name.Equals(filterDescriptor.Name))
			{
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)filterDescriptor, "Name", ExceptionHelper.Instance);
			}
		}
		if (filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)) || (int)filterDescriptor.Type == 16 || (int)filterDescriptor.Type == 15 || (int)filterDescriptor.Type == 17 || (int)filterDescriptor.Type == 18)
		{
			filterDescriptorCollection.Add((IFilterDescriptor)(object)filterDescriptor);
		}
		else if (filterDescriptor.FilterType.IsSubclassOf(typeof(SystemFilter)))
		{
			filterDescriptorCollection2.Add((IFilterDescriptor)(object)filterDescriptor);
		}
		filterDescriptorCollection3.Add((IFilterDescriptor)(object)filterDescriptor);
	}

	private void AddParameter(Parameter parameter)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		ParameterCollection parameterCollection = GetParameters() as ParameterCollection;
		if (parameterCollection == null)
		{
			if (parameters != null)
			{
				parameterCollection = new ParameterCollection(parameters.Count);
				foreach (Parameter parameter3 in parameters)
				{
					parameterCollection.Add((IParameter)(object)parameter3);
				}
			}
			else
			{
				parameterCollection = new ParameterCollection(5);
			}
			parameters = parameterCollection;
		}
		foreach (Parameter item in parameterCollection)
		{
			if (item.Name.Equals(parameter.Name))
			{
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)parameter, "Name", ExceptionHelper.Instance);
			}
		}
		parameterCollection.Add((IParameter)(object)parameter);
	}
}
