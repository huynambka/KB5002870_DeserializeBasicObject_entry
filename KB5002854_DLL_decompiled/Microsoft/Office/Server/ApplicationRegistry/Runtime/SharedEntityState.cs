using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharedEntityState
{
	private Entity targetEntity;

	private TypeDescriptor rootTypeDescriptor;

	private Parameter rootTypeDescriptorParameter;

	private TypeDescriptorCollection childTypeDescriptors;

	private LobSystem lobSystem;

	private LobSystemInstance lobSystemInstance;

	private TypeDescriptorCollection targetEntityIdentifierTypeDescriptors;

	private DataTable entityInstanceTableFormat;

	private IDictionary<string, MemberInfo> reflectionMembers;

	private IDictionary<string, TypeDescriptorCollection> typeDescriptors;

	private IDictionary<string, object> renderers;

	private bool complexFormattingEnabled;

	public Entity TargetEntity => targetEntity;

	public TypeDescriptor RootTypeDescriptor => rootTypeDescriptor;

	public Parameter RootTypeDescriptorParameter => rootTypeDescriptorParameter;

	internal bool IsSampleObjectSet => reflectionMembers != null;

	internal IDictionary<string, MemberInfo> MemberInfoDictionary
	{
		get
		{
			if (reflectionMembers == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8897));
			}
			return reflectionMembers;
		}
	}

	public IDictionary<string, TypeDescriptorCollection> MemberTypeDescriptorDictionary => typeDescriptors;

	public IDictionary<string, object> MemberRendererDictionary => renderers;

	public TypeDescriptorCollection ChildTypeDescriptors
	{
		get
		{
			if (childTypeDescriptors == null)
			{
				childTypeDescriptors = RootTypeDescriptor.GetChildTypeDescriptors();
			}
			return childTypeDescriptors;
		}
	}

	public LobSystem LobSystem => lobSystem;

	public LobSystemInstance LobSystemInstance => lobSystemInstance;

	public Type SystemSpecificEntityInstanceType => lobSystem.SystemEntityType;

	public DataTable DataTableForm
	{
		get
		{
			if (entityInstanceTableFormat == null)
			{
				entityInstanceTableFormat = CreatePrototypeAdoDataTable(RootTypeDescriptor, complexFormattingEnabled);
			}
			return entityInstanceTableFormat;
		}
	}

	public IEnumerator<TypeDescriptor> TargetEntityIdentifierTypeDescriptors
	{
		get
		{
			if (targetEntityIdentifierTypeDescriptors == null)
			{
				targetEntityIdentifierTypeDescriptors = new TypeDescriptorCollection();
				TypeDescriptorCollection typeDescriptorsWithIdentifiers = rootTypeDescriptor.GetTypeDescriptorsWithIdentifiers();
				foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
				{
					if (item.GetIdentifier().GetEntity().Id == targetEntity.Id)
					{
						targetEntityIdentifierTypeDescriptors.Add(item);
					}
				}
			}
			return targetEntityIdentifierTypeDescriptors.GetEnumerator();
		}
	}

	internal SharedEntityState(Entity targetEntity, TypeDescriptor rootTypeDescriptor, LobSystemInstance lobSystemInstance)
	{
		if (targetEntity == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8892), "targetEntity");
		}
		if (rootTypeDescriptor == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8893), "rootTypeDescriptor");
		}
		this.targetEntity = targetEntity;
		this.rootTypeDescriptor = rootTypeDescriptor;
		rootTypeDescriptorParameter = rootTypeDescriptor.GetParameter();
		childTypeDescriptors = null;
		lobSystem = targetEntity.GetLobSystem();
		this.lobSystemInstance = lobSystemInstance;
		targetEntityIdentifierTypeDescriptors = null;
		entityInstanceTableFormat = null;
		NamedPropertyDictionary properties = this.rootTypeDescriptor.GetProperties();
		if (properties.ContainsKey("ComplexFormatting"))
		{
			SetupComplexFormatting();
			complexFormattingEnabled = true;
		}
	}

	internal void SetSampleAdapterObject(object adapterObject)
	{
		if (!(adapterObject is DataRow) && !rootTypeDescriptorParameter.TypeReflector.GetDotNetType(rootTypeDescriptor).Equals(adapterObject.GetType()))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8894), "adapterObject");
		}
		if (reflectionMembers != null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8895));
		}
		reflectionMembers = new Dictionary<string, MemberInfo>(ChildTypeDescriptors.Count);
		Type type = adapterObject.GetType();
		foreach (TypeDescriptor childTypeDescriptor in ChildTypeDescriptors)
		{
			MemberInfo memberInfo = Util.ProbeType(type, childTypeDescriptor.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (memberInfo != null)
			{
				reflectionMembers[childTypeDescriptor.Name] = memberInfo;
				continue;
			}
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8896), new object[1] { childTypeDescriptor.Name }), "adapterObject");
		}
	}

	protected virtual DataTable CreatePrototypeAdoDataTable(TypeDescriptor rootTypeDescriptor, bool complexFormatting)
	{
		DataTable dataTable = new DataTable(TargetEntity.Name);
		dataTable.Locale = CultureInfo.InvariantCulture;
		TypeDescriptorCollection typeDescriptorCollection = ChildTypeDescriptors;
		foreach (TypeDescriptor item in typeDescriptorCollection)
		{
			Type type = null;
			NamedPropertyDictionary properties = item.GetProperties();
			type = ((!complexFormatting || (!properties.ContainsKey("FormatString") && !properties.ContainsKey("RendererDefinition"))) ? rootTypeDescriptorParameter.TypeReflector.GetDotNetType(item) : typeof(string));
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				type = type.GetGenericArguments()[0];
			}
			DataColumn column = new DataColumn(item.Name, type);
			dataTable.Columns.Add(column);
		}
		return dataTable;
	}

	private void SetupComplexFormatting()
	{
		typeDescriptors = new Dictionary<string, TypeDescriptorCollection>(ChildTypeDescriptors.Count);
		renderers = new Dictionary<string, object>(ChildTypeDescriptors.Count);
		foreach (TypeDescriptor childTypeDescriptor in ChildTypeDescriptors)
		{
			typeDescriptors[childTypeDescriptor.Name] = childTypeDescriptor.GetLeaves();
			NamedPropertyDictionary properties = childTypeDescriptor.GetProperties();
			if (properties.ContainsKey("FormatString"))
			{
				if (!(properties["FormatString"] is string))
				{
					throw new InvalidMetadataPropertyException("FormatString", childTypeDescriptor.Name, typeof(TypeDescriptor));
				}
				renderers[childTypeDescriptor.Name] = properties["FormatString"];
			}
			else
			{
				if (!properties.ContainsKey("RendererDefinition"))
				{
					continue;
				}
				if (!(properties["RendererDefinition"] is string))
				{
					throw new InvalidMetadataPropertyException("RendererDefinition", childTypeDescriptor.Name, typeof(TypeDescriptor));
				}
				try
				{
					string text = (string)properties["RendererDefinition"];
					string[] array = text.Split('!');
					if (array.Length != 2)
					{
						array = new string[2] { "", text };
					}
					Type type = Type.GetType(array[1].Trim(), throwOnError: true);
					MethodInfo method = type.GetMethod(array[0].Trim(), BindingFlags.Static | BindingFlags.Public);
					renderers[childTypeDescriptor.Name] = method;
				}
				catch (Exception inner)
				{
					throw new InvalidMetadataPropertyException(null, inner, "RendererDefinition", childTypeDescriptor.Name, typeof(TypeDescriptor));
				}
			}
		}
	}
}
