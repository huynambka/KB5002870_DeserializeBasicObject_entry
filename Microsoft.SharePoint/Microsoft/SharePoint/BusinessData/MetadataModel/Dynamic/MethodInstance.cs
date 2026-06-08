using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003686 RID: 13958
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class MethodInstance : AccessControlledMetadataObject, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IParseContextMethodInstance, IParseContextMetadataObject
	{
		// Token: 0x0602055F RID: 132447 RVA: 0x00B310E1 File Offset: 0x00B2F2E1
		internal MethodInstance(string name, IDynamicMetadataProvider provider, MethodInstanceType stereotype, Method method, TypeDescriptor returnTypeDescriptor, bool isDefault)
			: base(name, provider)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.method = method;
			this.returnTypeDescriptor = returnTypeDescriptor;
			this.stereotype = stereotype;
			this.isDefault = isDefault;
		}

		// Token: 0x1700A587 RID: 42375
		// (get) Token: 0x06020560 RID: 132448 RVA: 0x00B31119 File Offset: 0x00B2F319
		public MethodInstanceType MethodInstanceType
		{
			get
			{
				return this.stereotype;
			}
		}

		// Token: 0x1700A588 RID: 42376
		// (get) Token: 0x06020561 RID: 132449 RVA: 0x00B31121 File Offset: 0x00B2F321
		public bool HasReturnTypeDescriptor
		{
			get
			{
				return this.returnTypeDescriptor != null;
			}
		}

		// Token: 0x06020562 RID: 132450 RVA: 0x00B3112F File Offset: 0x00B2F32F
		public IMethod GetMethod()
		{
			return this.method;
		}

		// Token: 0x1700A589 RID: 42377
		// (get) Token: 0x06020563 RID: 132451 RVA: 0x00B31137 File Offset: 0x00B2F337
		public bool IsDefault
		{
			get
			{
				return this.isDefault;
			}
		}

		// Token: 0x06020564 RID: 132452 RVA: 0x00B3113F File Offset: 0x00B2F33F
		public ITypeDescriptor GetReturnTypeDescriptor()
		{
			if (this.returnTypeDescriptor == null && base.DynamicMetadataProvider != null)
			{
				this.returnTypeDescriptor = base.DynamicMetadataProvider.GetReturnTypeDescriptor(this);
			}
			return this.returnTypeDescriptor;
		}

		// Token: 0x06020565 RID: 132453 RVA: 0x00B31169 File Offset: 0x00B2F369
		internal void SetReturnTypeDescriptor(TypeDescriptor returnTD)
		{
			this.returnTypeDescriptor = returnTD;
		}

		// Token: 0x06020566 RID: 132454 RVA: 0x00B31172 File Offset: 0x00B2F372
		public IFilterCollection GetFilters()
		{
			return this.GetMethod().GetFilters(this);
		}

		// Token: 0x06020567 RID: 132455 RVA: 0x00B313BC File Offset: 0x00B2F5BC
		internal static MethodInstance ReadXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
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
			return MethodInstanceParser.ReadXml<MethodInstance, Parameter, TypeDescriptor>(xmlReader, parseContext, packageContents, delegate(string returnParameterName)
			{
				foreach (IParameter parameter in method.GetParameters())
				{
					if (parameter.Name.Equals(returnParameterName))
					{
						return (Parameter)parameter;
					}
				}
				return null;
			}, delegate(string returnTypeDescriptorName, Parameter returnParameter)
			{
				if (string.IsNullOrEmpty(returnTypeDescriptorName))
				{
					return (TypeDescriptor)returnParameter.GetRootTypeDescriptor();
				}
				if (returnTypeDescriptorName[0] != '\0')
				{
					ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(returnParameter.GetRootTypeDescriptor(), returnTypeDescriptorName, null);
					return typeDescriptorByDotNotation as TypeDescriptor;
				}
				returnTypeDescriptorName = returnTypeDescriptorName.Substring(1);
				ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)returnParameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor td) => td.Name.Equals(returnTypeDescriptorName));
				if (typeDescriptorsRecursive.Count != 1)
				{
					throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[] { "?", returnTypeDescriptorName }), ExceptionHelper.Instance);
				}
				return (TypeDescriptor)typeDescriptorsRecursive[0];
			}, delegate(string name, string displayName, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType miType, bool isDefault)
			{
				MethodInstance methodInstance2 = new MethodInstance(name, null, miType, method, returnTypeDescriptor, isDefault);
				methodInstance2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return methodInstance2;
			}, delegate(MethodInstance methodInstance)
			{
				methodInstance.ReadResources(xmlReader, parseContext, packageContents);
			}, delegate
			{
				IFilterDescriptorCollection filterDescriptors = method.GetFilterDescriptors();
				foreach (IFilterDescriptor filterDescriptor in filterDescriptors)
				{
					FilterDescriptor filterDescriptor2 = (FilterDescriptor)filterDescriptor;
					if (filterDescriptor2.Type == FilterType.Limit)
					{
						return true;
					}
				}
				return false;
			});
		}

		// Token: 0x06020568 RID: 132456 RVA: 0x00B31508 File Offset: 0x00B2F708
		internal static MethodInstance MergeXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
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
			return MethodInstanceParser.MergeXml<MethodInstance>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				IMethodInstance methodInstance2 = null;
				method.GetMethodInstances().TryGetValue(name, out methodInstance2);
				return (MethodInstance)methodInstance2;
			}, delegate(MethodInstance methodInstance)
			{
				methodInstance.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x0401A867 RID: 108647
		private Method method;

		// Token: 0x0401A868 RID: 108648
		private MethodInstanceType stereotype;

		// Token: 0x0401A869 RID: 108649
		private TypeDescriptor returnTypeDescriptor;

		// Token: 0x0401A86A RID: 108650
		private bool isDefault;
	}
}
