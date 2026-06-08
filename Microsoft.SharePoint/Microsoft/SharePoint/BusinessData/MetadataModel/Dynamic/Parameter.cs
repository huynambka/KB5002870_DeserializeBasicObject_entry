using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003695 RID: 13973
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Parameter : MetadataObject, IParameterInternal, IParameter, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06020658 RID: 132696 RVA: 0x00B375B8 File Offset: 0x00B357B8
		internal Parameter(string name, IDynamicMetadataProvider provider, DirectionType direction, ITypeReflector typeReflector, Method method)
			: base(name, provider)
		{
			if (typeReflector == null)
			{
				throw new ArgumentNullException("typeReflector");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.direction = direction;
			this.ordinalNumber = Convert.ToByte(method.GetParameters().Count);
			this.typeReflector = typeReflector;
			this.method = method;
		}

		// Token: 0x1700A5AD RID: 42413
		// (get) Token: 0x06020659 RID: 132697 RVA: 0x00B3761D File Offset: 0x00B3581D
		public DirectionType Direction
		{
			get
			{
				return this.direction;
			}
		}

		// Token: 0x1700A5AE RID: 42414
		// (get) Token: 0x0602065A RID: 132698 RVA: 0x00B37625 File Offset: 0x00B35825
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
		}

		// Token: 0x1700A5AF RID: 42415
		// (get) Token: 0x0602065B RID: 132699 RVA: 0x00B3762D File Offset: 0x00B3582D
		public ITypeReflector TypeReflector
		{
			get
			{
				return this.typeReflector;
			}
		}

		// Token: 0x0602065C RID: 132700 RVA: 0x00B37635 File Offset: 0x00B35835
		public IMethod GetMethod()
		{
			return this.method;
		}

		// Token: 0x0602065D RID: 132701 RVA: 0x00B3763D File Offset: 0x00B3583D
		public ITypeDescriptor GetRootTypeDescriptor()
		{
			return this.rootTypeDescriptor;
		}

		// Token: 0x0602065E RID: 132702 RVA: 0x00B37648 File Offset: 0x00B35848
		internal void SetRootTypeDescriptor(TypeDescriptor root)
		{
			this.rootTypeDescriptor = root;
			ILobSystem lobSystem = this.method.GetDataClass().GetLobSystem();
			if (((ITypeDescriptorInternal)root).DoesChildrenContainRules || ((ITypeDescriptorInternal)root).Rules != null || RuleInterpretingTypeReflector.HasRulesForSystem(lobSystem, lobSystem.GetProperties()))
			{
				this.typeReflector = new RuleInterpretingTypeReflector(this.typeReflector, lobSystem, lobSystem.GetProperties());
			}
		}

		// Token: 0x0602065F RID: 132703 RVA: 0x00B376A5 File Offset: 0x00B358A5
		public object CreateDefaultInstance(IMethodInstance forMethodInstance)
		{
			return ParameterRuntime.Instance.CreateDefaultInstance(this, forMethodInstance);
		}

		// Token: 0x06020660 RID: 132704 RVA: 0x00B376B3 File Offset: 0x00B358B3
		object IParameterInternal.CreateDefaultInstanceInternal(IMethodInstance forMethodInstance)
		{
			return ParameterRuntime.Instance.CreateDefaultInstanceInternal(this, forMethodInstance);
		}

		// Token: 0x06020661 RID: 132705 RVA: 0x00B37774 File Offset: 0x00B35974
		internal static Parameter ReadXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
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
			return ParameterParser.ReadXml<Parameter, TypeDescriptor>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, DirectionType directionType)
			{
				ITypeReflector typeReflector = DataClassRuntime.Instance.GetSystemUtility(method.GetDataClass().GetLobSystem()).DefaultTypeReflector;
				if (typeReflector == null)
				{
					typeReflector = DotNetTypeReflector.Instance;
				}
				Parameter parameter2 = new Parameter(name, null, directionType, typeReflector, method);
				parameter2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return parameter2;
			}, delegate(Parameter parameter)
			{
				parameter.ReadResources(xmlReader, parseContext, packageContents);
			}, delegate(Parameter parameter3)
			{
				TypeDescriptor typeDescriptor = TypeDescriptor.ReadXml(xmlReader, parseContext, parameter3, null, packageContents, metadataCatalog);
				parameter3.SetRootTypeDescriptor(typeDescriptor);
				return typeDescriptor;
			});
		}

		// Token: 0x06020662 RID: 132706 RVA: 0x00B37857 File Offset: 0x00B35A57
		protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			base.ReadResources(xmlReader, parseContext, packageContents);
		}

		// Token: 0x06020663 RID: 132707 RVA: 0x00B37910 File Offset: 0x00B35B10
		internal static Parameter MergeXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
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
			return ParameterParser.MergeXml<Parameter, TypeDescriptor>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (IParameter parameter2 in method.GetParameters())
				{
					if (parameter2.Name.Equals(name))
					{
						return (Parameter)parameter2;
					}
				}
				return null;
			}, delegate(Parameter parameter)
			{
				parameter.ReadResources(xmlReader, parseContext, packageContents);
			}, (Parameter parameter3) => TypeDescriptor.MergeXml(xmlReader, parseContext, parameter3, null, packageContents, metadataCatalog));
		}

		// Token: 0x0401A8A8 RID: 108712
		private DirectionType direction;

		// Token: 0x0401A8A9 RID: 108713
		private byte ordinalNumber;

		// Token: 0x0401A8AA RID: 108714
		private ITypeReflector typeReflector;

		// Token: 0x0401A8AB RID: 108715
		private Method method;

		// Token: 0x0401A8AC RID: 108716
		private TypeDescriptor rootTypeDescriptor;
	}
}
