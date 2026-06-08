using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003694 RID: 13972
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Method : MetadataObject, IMethodInternal, IMethod, IMetadataObject, IMetadataStruct, IParseContextMethod, IParseContextMetadataObject
	{
		// Token: 0x06020644 RID: 132676 RVA: 0x00B36AC5 File Offset: 0x00B34CC5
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

		// Token: 0x1700A5AB RID: 42411
		// (get) Token: 0x06020645 RID: 132677 RVA: 0x00B36AFF File Offset: 0x00B34CFF
		public bool IsStatic
		{
			get
			{
				return this.isStatic;
			}
		}

		// Token: 0x1700A5AC RID: 42412
		// (get) Token: 0x06020646 RID: 132678 RVA: 0x00B36B07 File Offset: 0x00B34D07
		public string LobName
		{
			get
			{
				return this.lobName;
			}
		}

		// Token: 0x06020647 RID: 132679 RVA: 0x00B36B0F File Offset: 0x00B34D0F
		public IDataClass GetDataClass()
		{
			return this.dataClass;
		}

		// Token: 0x06020648 RID: 132680 RVA: 0x00B36B17 File Offset: 0x00B34D17
		public INamedMethodInstanceDictionary GetMethodInstances()
		{
			if (this.methodInstances == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.methodInstances = base.DynamicMetadataProvider.GetMethodInstances(this);
				}
				else
				{
					this.methodInstances = new NamedMethodInstanceDictionary();
				}
			}
			return this.methodInstances;
		}

		// Token: 0x06020649 RID: 132681 RVA: 0x00B36B4E File Offset: 0x00B34D4E
		public IParameterCollection GetParameters()
		{
			if (this.parameters == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.parameters = base.DynamicMetadataProvider.GetParameters(this);
				}
				else
				{
					this.parameters = new ParameterCollection(5);
				}
			}
			return this.parameters;
		}

		// Token: 0x0602064A RID: 132682 RVA: 0x00B36B86 File Offset: 0x00B34D86
		public IFilterDescriptorCollection GetFilterDescriptors()
		{
			if (this.filterDescriptors == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.filterDescriptors = base.DynamicMetadataProvider.GetFilterDescriptors(this);
				}
				else
				{
					this.filterDescriptors = new FilterDescriptorCollection(2);
				}
			}
			return this.filterDescriptors;
		}

		// Token: 0x0602064B RID: 132683 RVA: 0x00B36BBE File Offset: 0x00B34DBE
		public IFilterDescriptorCollection GetSystemFilterDescriptors()
		{
			if (this.systemFilterDescriptors == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.systemFilterDescriptors = base.DynamicMetadataProvider.GetSystemFilterDescriptors(this);
				}
				else
				{
					this.systemFilterDescriptors = new FilterDescriptorCollection(2);
				}
			}
			return this.systemFilterDescriptors;
		}

		// Token: 0x0602064C RID: 132684 RVA: 0x00B36BF6 File Offset: 0x00B34DF6
		IFilterDescriptorCollection IMethodInternal.GetAllFilterDescriptors()
		{
			if (this.allFilterDescriptors == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.allFilterDescriptors = base.DynamicMetadataProvider.GetAllFilterDescriptors(this);
				}
				else
				{
					this.allFilterDescriptors = new FilterDescriptorCollection(2);
				}
			}
			return this.allFilterDescriptors;
		}

		// Token: 0x0602064D RID: 132685 RVA: 0x00B36C2E File Offset: 0x00B34E2E
		public IFilterCollection GetFilters(IMethodInstance methodInstance)
		{
			return MethodRuntime.Instance.GetFilters(this, methodInstance);
		}

		// Token: 0x0602064E RID: 132686 RVA: 0x00B36C3C File Offset: 0x00B34E3C
		public object[] CreateDefaultParameterInstances(IMethodInstance forMethodInstance)
		{
			return MethodRuntime.Instance.CreateDefaultParameterInstances(this, forMethodInstance);
		}

		// Token: 0x0602064F RID: 132687 RVA: 0x00B36C4A File Offset: 0x00B34E4A
		object[] IMethodInternal.CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters)
		{
			return MethodRuntime.Instance.CreateDefaultParameterInstancesInternal(this, forMethodInstance, nonReturnParameters);
		}

		// Token: 0x06020650 RID: 132688 RVA: 0x00B36C59 File Offset: 0x00B34E59
		IParameterCollection IMethodInternal.GetNonReturnParameters()
		{
			return MethodRuntime.Instance.GetNonReturnParameters(this);
		}

		// Token: 0x06020651 RID: 132689 RVA: 0x00B36DE4 File Offset: 0x00B34FE4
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
			return MethodParser.ReadXml<Method, FilterDescriptor, Parameter, MethodInstance, Association>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string lobName, bool isStatic)
			{
				Method method2 = new Method(name, null, lobName, isStatic, entity);
				method2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return method2;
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
				MethodInstance methodInstance2 = MethodInstance.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
				method.AddMethodInstance(methodInstance2);
				return methodInstance2;
			}, delegate(Method method)
			{
				Association association = Association.ReadXml(xmlReader, parseContext, method, packageContents, metadataCatalog);
				method.AddMethodInstance(association);
				return association;
			}, delegate(MethodInstance methodInstance, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap)
			{
				foreach (KeyValuePair<IParseContextTypeDescriptor, object> keyValuePair in defaultValueMap)
				{
					TypeDescriptor typeDescriptor = keyValuePair.Key as TypeDescriptor;
					typeDescriptor.SetDefaultValue(methodInstance, keyValuePair.Value);
				}
			});
		}

		// Token: 0x06020652 RID: 132690 RVA: 0x00B36FD4 File Offset: 0x00B351D4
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
			return MethodParser.MergeXml<Method, FilterDescriptor, Parameter, MethodInstance, Association>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				IMethod method2 = null;
				entity.GetMethods().TryGetValue(name, out method2);
				return (Method)method2;
			}, delegate(Method method)
			{
				method.ReadResources(xmlReader, parseContext, packageContents);
			}, (Method method) => FilterDescriptor.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => Parameter.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => MethodInstance.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog), (Method method) => Association.MergeXml(xmlReader, parseContext, method, packageContents, metadataCatalog));
		}

		// Token: 0x06020653 RID: 132691 RVA: 0x00B370DB File Offset: 0x00B352DB
		protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			base.ReadResources(xmlReader, parseContext, packageContents);
			base.ReadXmlSecurity(xmlReader, parseContext, true);
		}

		// Token: 0x06020654 RID: 132692 RVA: 0x00B370F0 File Offset: 0x00B352F0
		private void AddMethodInstance(MethodInstance methodInstance)
		{
			NamedMethodInstanceDictionary namedMethodInstanceDictionary = this.GetMethodInstances() as NamedMethodInstanceDictionary;
			if (namedMethodInstanceDictionary == null)
			{
				if (this.methodInstances != null)
				{
					namedMethodInstanceDictionary = new NamedMethodInstanceDictionary(this.methodInstances.Count);
					using (IEnumerator<KeyValuePair<string, IMethodInstance>> enumerator = this.methodInstances.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, IMethodInstance> keyValuePair = enumerator.Current;
							namedMethodInstanceDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_006B;
					}
				}
				namedMethodInstanceDictionary = new NamedMethodInstanceDictionary();
				IL_006B:
				this.methodInstances = namedMethodInstanceDictionary;
			}
			if (!namedMethodInstanceDictionary.ContainsKey(methodInstance.Name))
			{
				namedMethodInstanceDictionary.Set(methodInstance.Name, methodInstance);
				return;
			}
			throw new DuplicateMetadataObjectException(methodInstance, "Name", ExceptionHelper.Instance);
		}

		// Token: 0x06020655 RID: 132693 RVA: 0x00B371AC File Offset: 0x00B353AC
		private void AddFilterDescriptor(FilterDescriptor filterDescriptor)
		{
			FilterDescriptorCollection filterDescriptorCollection = this.GetFilterDescriptors() as FilterDescriptorCollection;
			if (filterDescriptorCollection == null)
			{
				if (this.filterDescriptors != null)
				{
					filterDescriptorCollection = new FilterDescriptorCollection(this.filterDescriptors.Count);
					using (IEnumerator<IFilterDescriptor> enumerator = this.filterDescriptors.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IFilterDescriptor filterDescriptor2 = enumerator.Current;
							FilterDescriptor filterDescriptor3 = (FilterDescriptor)filterDescriptor2;
							filterDescriptorCollection.Add(filterDescriptor3);
						}
						goto IL_0069;
					}
				}
				filterDescriptorCollection = new FilterDescriptorCollection(5);
				IL_0069:
				this.filterDescriptors = filterDescriptorCollection;
			}
			foreach (IFilterDescriptor filterDescriptor4 in filterDescriptorCollection)
			{
				FilterDescriptor filterDescriptor5 = (FilterDescriptor)filterDescriptor4;
				if (filterDescriptor5.Name.Equals(filterDescriptor.Name))
				{
					throw new DuplicateMetadataObjectException(filterDescriptor, "Name", ExceptionHelper.Instance);
				}
			}
			FilterDescriptorCollection filterDescriptorCollection2 = this.GetSystemFilterDescriptors() as FilterDescriptorCollection;
			if (filterDescriptorCollection2 == null)
			{
				if (this.systemFilterDescriptors != null)
				{
					filterDescriptorCollection2 = new FilterDescriptorCollection(this.systemFilterDescriptors.Count);
					using (IEnumerator<IFilterDescriptor> enumerator3 = this.systemFilterDescriptors.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							IFilterDescriptor filterDescriptor6 = enumerator3.Current;
							FilterDescriptor filterDescriptor7 = (FilterDescriptor)filterDescriptor6;
							filterDescriptorCollection2.Add(filterDescriptor7);
						}
						goto IL_012D;
					}
				}
				filterDescriptorCollection2 = new FilterDescriptorCollection(5);
				IL_012D:
				this.systemFilterDescriptors = filterDescriptorCollection2;
			}
			foreach (IFilterDescriptor filterDescriptor8 in filterDescriptorCollection2)
			{
				FilterDescriptor filterDescriptor9 = (FilterDescriptor)filterDescriptor8;
				if (filterDescriptor9.Name.Equals(filterDescriptor.Name))
				{
					throw new DuplicateMetadataObjectException(filterDescriptor, "Name", ExceptionHelper.Instance);
				}
			}
			FilterDescriptorCollection filterDescriptorCollection3 = ((IMethodInternal)this).GetAllFilterDescriptors() as FilterDescriptorCollection;
			if (filterDescriptorCollection3 == null)
			{
				if (this.filterDescriptors != null)
				{
					filterDescriptorCollection3 = new FilterDescriptorCollection(this.allFilterDescriptors.Count);
					using (IEnumerator<IFilterDescriptor> enumerator5 = this.filterDescriptors.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							IFilterDescriptor filterDescriptor10 = enumerator5.Current;
							FilterDescriptor filterDescriptor11 = (FilterDescriptor)filterDescriptor10;
							filterDescriptorCollection3.Add(filterDescriptor11);
						}
						goto IL_01F8;
					}
				}
				filterDescriptorCollection3 = new FilterDescriptorCollection(5);
				IL_01F8:
				this.allFilterDescriptors = filterDescriptorCollection3;
			}
			foreach (IFilterDescriptor filterDescriptor12 in filterDescriptorCollection3)
			{
				FilterDescriptor filterDescriptor13 = (FilterDescriptor)filterDescriptor12;
				if (filterDescriptor13.Name.Equals(filterDescriptor.Name))
				{
					throw new DuplicateMetadataObjectException(filterDescriptor, "Name", ExceptionHelper.Instance);
				}
			}
			if (filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)) || filterDescriptor.Type == FilterType.InputOutput || filterDescriptor.Type == FilterType.Output || filterDescriptor.Type == FilterType.Batching || filterDescriptor.Type == FilterType.BatchingTermination)
			{
				filterDescriptorCollection.Add(filterDescriptor);
			}
			else if (filterDescriptor.FilterType.IsSubclassOf(typeof(SystemFilter)))
			{
				filterDescriptorCollection2.Add(filterDescriptor);
			}
			filterDescriptorCollection3.Add(filterDescriptor);
		}

		// Token: 0x06020656 RID: 132694 RVA: 0x00B374C8 File Offset: 0x00B356C8
		private void AddParameter(Parameter parameter)
		{
			ParameterCollection parameterCollection = this.GetParameters() as ParameterCollection;
			if (parameterCollection == null)
			{
				if (this.parameters != null)
				{
					parameterCollection = new ParameterCollection(this.parameters.Count);
					using (IEnumerator<IParameter> enumerator = this.parameters.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IParameter parameter2 = enumerator.Current;
							Parameter parameter3 = (Parameter)parameter2;
							parameterCollection.Add(parameter3);
						}
						goto IL_0064;
					}
				}
				parameterCollection = new ParameterCollection(5);
				IL_0064:
				this.parameters = parameterCollection;
			}
			foreach (IParameter parameter4 in parameterCollection)
			{
				Parameter parameter5 = (Parameter)parameter4;
				if (parameter5.Name.Equals(parameter.Name))
				{
					throw new DuplicateMetadataObjectException(parameter, "Name", ExceptionHelper.Instance);
				}
			}
			parameterCollection.Add(parameter);
		}

		// Token: 0x0401A89F RID: 108703
		private string lobName;

		// Token: 0x0401A8A0 RID: 108704
		private bool isStatic;

		// Token: 0x0401A8A1 RID: 108705
		private DataClass dataClass;

		// Token: 0x0401A8A2 RID: 108706
		private NamedMethodInstanceDictionary methodInstances;

		// Token: 0x0401A8A3 RID: 108707
		private ParameterCollection parameters;

		// Token: 0x0401A8A4 RID: 108708
		private FilterDescriptorCollection filterDescriptors;

		// Token: 0x0401A8A5 RID: 108709
		private FilterDescriptorCollection systemFilterDescriptors;

		// Token: 0x0401A8A6 RID: 108710
		private FilterDescriptorCollection allFilterDescriptors;
	}
}
