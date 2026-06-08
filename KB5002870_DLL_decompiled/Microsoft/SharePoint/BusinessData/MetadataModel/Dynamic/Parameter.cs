using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Parameter : MetadataObject, IParameterInternal, IParameter, IMetadataObject, IMetadataStruct
{
	private DirectionType direction;

	private byte ordinalNumber;

	private ITypeReflector typeReflector;

	private Method method;

	private TypeDescriptor rootTypeDescriptor;

	public DirectionType Direction => direction;

	public byte OrdinalNumber => ordinalNumber;

	public ITypeReflector TypeReflector => typeReflector;

	internal Parameter(string name, IDynamicMetadataProvider provider, DirectionType direction, ITypeReflector typeReflector, Method method)
		: base(name, provider)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (typeReflector == null)
		{
			throw new ArgumentNullException("typeReflector");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		this.direction = direction;
		ordinalNumber = Convert.ToByte(((IReadOnlyCollection<IParameter>)(object)method.GetParameters()).Count);
		this.typeReflector = typeReflector;
		this.method = method;
		_ = 4;
	}

	public IMethod GetMethod()
	{
		return (IMethod)(object)method;
	}

	public ITypeDescriptor GetRootTypeDescriptor()
	{
		return (ITypeDescriptor)(object)rootTypeDescriptor;
	}

	internal void SetRootTypeDescriptor(TypeDescriptor root)
	{
		rootTypeDescriptor = root;
		ILobSystem lobSystem = method.GetDataClass().GetLobSystem();
		if (((ITypeDescriptorInternal)root).DoesChildrenContainRules || ((ITypeDescriptorInternal)root).Rules != null || RuleInterpretingTypeReflector.HasRulesForSystem((ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties()))
		{
			typeReflector = (ITypeReflector)(object)new RuleInterpretingTypeReflector(typeReflector, (ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties());
		}
	}

	public object CreateDefaultInstance(IMethodInstance forMethodInstance)
	{
		return ParameterRuntime.Instance.CreateDefaultInstance((IParameter)(object)this, forMethodInstance);
	}

	object IParameterInternal.CreateDefaultInstanceInternal(IMethodInstance forMethodInstance)
	{
		return ParameterRuntime.Instance.CreateDefaultInstanceInternal((IParameter)(object)this, forMethodInstance);
	}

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
		return ParameterParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, DirectionType directionType)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			ITypeReflector val = DataClassRuntime.Instance.GetSystemUtility(method.GetDataClass().GetLobSystem()).DefaultTypeReflector;
			if (val == null)
			{
				val = DotNetTypeReflector.Instance;
			}
			Parameter parameter = new Parameter(name, null, directionType, val, method);
			parameter.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return parameter;
		}, delegate(Parameter parameter)
		{
			parameter.ReadResources(xmlReader, parseContext, packageContents);
		}, delegate(Parameter parameter3)
		{
			TypeDescriptor result = TypeDescriptor.ReadXml(xmlReader, parseContext, parameter3, null, packageContents, metadataCatalog);
			parameter3.SetRootTypeDescriptor(result);
			return result;
		});
	}

	protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		base.ReadResources(xmlReader, parseContext, packageContents);
	}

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
		return ParameterParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			foreach (IParameter item in (IEnumerable<IParameter>)method.GetParameters())
			{
				if (((IMetadataStruct)item).Name.Equals(name))
				{
					return (Parameter)(object)item;
				}
			}
			return (Parameter)null;
		}, delegate(Parameter parameter)
		{
			parameter.ReadResources(xmlReader, parseContext, packageContents);
		}, (Parameter parameter3) => TypeDescriptor.MergeXml(xmlReader, parseContext, parameter3, null, packageContents, metadataCatalog));
	}
}
