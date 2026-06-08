using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DotNetTypeReflector : ITypeReflector
{
	private static IDictionary<string, ValueType> primitiveDefaults;

	private static IDictionary<string, Type> typeHash;

	private static string logStringDebugPadding;

	static DotNetTypeReflector()
	{
		primitiveDefaults = new Dictionary<string, ValueType>();
		typeHash = new Dictionary<string, Type>();
		logStringDebugPadding = "";
		lock (typeHash)
		{
			typeHash["System.Boolean"] = typeof(bool);
			typeHash["System.Byte"] = typeof(byte);
			typeHash["System.DateTime"] = typeof(DateTime);
			typeHash["System.Decimal"] = typeof(decimal);
			typeHash["System.Double"] = typeof(double);
			typeHash["System.Int16"] = typeof(short);
			typeHash["System.Int32"] = typeof(int);
			typeHash["System.Int64"] = typeof(long);
			typeHash["System.SByte"] = typeof(sbyte);
			typeHash["System.Single"] = typeof(float);
			typeHash["System.UInt16"] = typeof(ushort);
			typeHash["System.UInt32"] = typeof(uint);
			typeHash["System.UInt64"] = typeof(ulong);
			typeHash["System.String"] = typeof(string);
			typeHash["System.Guid"] = typeof(Guid);
			primitiveDefaults["System.Int16"] = short.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Int32"] = int.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Int64"] = long.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.UInt16"] = ushort.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.UInt32"] = uint.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.UInt64"] = ulong.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.SByte"] = sbyte.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Byte"] = byte.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Boolean"] = bool.Parse("false");
			primitiveDefaults["System.Char"] = char.Parse("0");
			primitiveDefaults["System.DateTime"] = new DateTime(1900, 1, 1);
			primitiveDefaults["System.Decimal"] = decimal.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Double"] = double.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Single"] = float.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.TimeSpan"] = TimeSpan.Parse("0");
			primitiveDefaults["System.Guid"] = Guid.NewGuid();
			for (int i = 0; (long)i < 10L; i = checked(i + 1))
			{
				logStringDebugPadding += "   ";
			}
		}
	}

	public virtual object Instantiate(TypeDescriptor typeDescriptor, MethodInstance methodInstance)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250615u, ULSCat.msoulscat_SPS_BusinessData, "Instantiating  Type '" + typeDescriptor.TypeName + "'.");
		}
		object result = Instantiate(typeDescriptor, methodInstance, 0u);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250616u, ULSCat.msoulscat_SPS_BusinessData, "Completely instantiated Type '" + typeDescriptor.TypeName + "'.");
		}
		return result;
	}

	public virtual object Get(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, object instance)
	{
		if (instance == null)
		{
			return null;
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootTypeDescriptor");
		}
		TypeDescriptor typeDescriptor2 = null;
		if (!typeDescriptor.IsRoot())
		{
			typeDescriptor2 = typeDescriptor.GetParentTypeDescriptor();
		}
		if (typeDescriptor.Id == instanceRootTypeDescriptor.Id)
		{
			return instance;
		}
		if (!typeDescriptor.IsRoot() && typeDescriptor2.Id == instanceRootTypeDescriptor.Id)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor);
		}
		if (!typeDescriptor.IsRoot())
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			object instance2 = ExtractSubInstance(typeDescriptor2, instanceRootTypeDescriptor, instance);
			return GetValueFromInstanceUsingChildTypeDescriptor(instance2, typeDescriptor);
		}
		throw new ArgumentException(StringResourceManager.GetString((LocStringId)8998), "typeDescriptor");
	}

	public virtual void Set(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, ref object instance, object value)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootTypeDescriptor");
		}
		TypeDescriptor typeDescriptor2 = null;
		if (!typeDescriptor.IsRoot())
		{
			typeDescriptor2 = typeDescriptor.GetParentTypeDescriptor();
		}
		if (typeDescriptor.Id == instanceRootTypeDescriptor.Id)
		{
			instance = value;
			return;
		}
		if (!typeDescriptor.IsRoot() && typeDescriptor2.Id == instanceRootTypeDescriptor.Id)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
			return;
		}
		if (!typeDescriptor.IsRoot())
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			object instance2 = ExtractSubInstance(typeDescriptor2, instanceRootTypeDescriptor, instance);
			SetValueOnInstanceUsingChildTypeDescriptor(instance2, value, typeDescriptor);
			return;
		}
		throw new ArgumentException(StringResourceManager.GetString((LocStringId)8999), "typeDescriptor");
	}

	public virtual Type ResolveDotNetType(string abstractTypeName)
	{
		if (string.IsNullOrEmpty(abstractTypeName))
		{
			throw new ArgumentNullException("abstractTypeName");
		}
		Type value = null;
		if (abstractTypeName.Length <= 15)
		{
			typeHash.TryGetValue(abstractTypeName, out value);
		}
		if (value == null)
		{
			value = Type.GetType(abstractTypeName, throwOnError: true);
		}
		return value;
	}

	public virtual Type GetDotNetType(TypeDescriptor typeDescriptor)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		try
		{
			return ResolveDotNetType(typeDescriptor.TypeName);
		}
		catch (TypeLoadException inner)
		{
			throw new InvalidMetadataObjectException(null, inner, typeDescriptor, "TypeName");
		}
		catch (FileNotFoundException inner2)
		{
			throw new InvalidMetadataObjectException(null, inner2, typeDescriptor, "TypeName");
		}
		catch (FileLoadException inner3)
		{
			throw new InvalidMetadataObjectException(null, inner3, typeDescriptor, "TypeName");
		}
		catch (ArgumentException inner4)
		{
			throw new InvalidMetadataObjectException(null, inner4, typeDescriptor, "TypeName");
		}
	}

	public virtual object Instantiate(TypeDescriptor typeDescriptor, int size, MethodInstance methodInstance)
	{
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size", StringResourceManager.GetString((LocStringId)8646));
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (!typeDescriptor.IsCollection)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8647), new object[2] { typeDescriptor.Name, typeDescriptor.Id }), "typeDescriptor");
		}
		object defaultValue = typeDescriptor.GetDefaultValue(methodInstance);
		if (defaultValue != null)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(959983717u, ULSCat.msoulscat_SPS_BusinessData, string.Concat("Found default value '", defaultValue, "'; returning that instead of instantiating. "));
			}
			return defaultValue;
		}
		Type dotNetType = GetDotNetType(typeDescriptor);
		object obj = null;
		checked
		{
			try
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(959983718u, ULSCat.msoulscat_SPS_BusinessData, "Constructing Collection Type '" + typeDescriptor.TypeName + "' of size '" + size + "'. ");
				}
				obj = Activator.CreateInstance(dotNetType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[1] { size }, null);
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(959983719u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Type: " + dotNetType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(959983720u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(959983721u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
				}
				throw ex.InnerException;
			}
			if (!dotNetType.IsSubclassOf(typeof(Array)) && typeof(IList).IsAssignableFrom(dotNetType))
			{
				MethodInfo method = dotNetType.GetMethod("Add");
				try
				{
					for (int i = 0; i < size; i++)
					{
						object obj2 = obj;
						object[] parameters = new object[1];
						method.Invoke(obj2, parameters);
					}
				}
				catch (TargetInvocationException ex3)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(959983722u, ULSCat.msoulscat_SPS_BusinessData, "Error while trying to invoke the .Add method on something that should be a collection: ");
						Exception ex4 = ex3;
						int num2 = 1;
						while (ex4 != null)
						{
							PortalLog.LogStringTag(959983723u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num2 + ": ");
							PortalLog.LogStringTag(959983724u, ULSCat.msoulscat_SPS_BusinessData, ex4.ToString());
							ex4 = ex4.InnerException;
							num2++;
						}
					}
					throw ex3.InnerException;
				}
			}
			else if (!dotNetType.IsSubclassOf(typeof(Array)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8637), new object[3] { typeDescriptor.Name, typeDescriptor.Id, typeDescriptor.TypeName }), typeDescriptor, "IsCollection");
			}
			return obj;
		}
	}

	public virtual object Get(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootCollectionTypeDescriptor, object instance, int index)
	{
		if (instance == null)
		{
			return null;
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootCollectionTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootCollectionTypeDescriptor");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", StringResourceManager.GetString((LocStringId)8646));
		}
		if (!instanceRootCollectionTypeDescriptor.IsCollection)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8647), new object[2] { typeDescriptor.Name, typeDescriptor.Id }), "instanceRootCollectionTypeDescriptor");
		}
		TypeDescriptor parentTypeDescriptor = typeDescriptor.GetParentTypeDescriptor();
		if (parentTypeDescriptor != null && parentTypeDescriptor.Id == instanceRootCollectionTypeDescriptor.Id)
		{
			typeDescriptor = parentTypeDescriptor;
		}
		if (Get(typeDescriptor, instanceRootCollectionTypeDescriptor, instance) is IList list)
		{
			return list[index];
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8641), new object[1] { instance.GetType().FullName }), "instance");
	}

	public virtual void Set(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootCollectionTypeDescriptor, ref object instance, object value, int index)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootCollectionTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootCollectionTypeDescriptor");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", StringResourceManager.GetString((LocStringId)8646));
		}
		if (!instanceRootCollectionTypeDescriptor.IsCollection)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8647), new object[2] { typeDescriptor.Name, typeDescriptor.Id }), "instanceRootCollectionTypeDescriptor");
		}
		if (instance is IList list)
		{
			list[index] = value;
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8641), new object[1] { (instance != null) ? instance.GetType().FullName : "null" }), "instance");
	}

	protected object Instantiate(TypeDescriptor typeDescriptor, MethodInstance methodInstance, uint level)
	{
		if (level > 10)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8759), typeDescriptor.Name, typeDescriptor.Id, typeDescriptor.GetParameter().Name, typeDescriptor.GetParameter().Id), typeDescriptor, "ParentTypeDescriptorId");
		}
		checked
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250617u, ULSCat.msoulscat_SPS_BusinessData, logStringDebugPadding.Substring(0, (int)level * 3) + "Recursively instantiating Type '" + typeDescriptor.TypeName + "' at a nest level of '" + level + "'.");
			}
			object obj = typeDescriptor.GetDefaultValue(methodInstance);
			if (obj != null)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926250618u, ULSCat.msoulscat_SPS_BusinessData, string.Concat(logStringDebugPadding.Substring(0, (int)level * 3), "Found default value '", obj, "'; returning that instead of instantiating at a nest level of '", level, "'. "));
				}
				return obj;
			}
			if (typeDescriptor.IsLeaf())
			{
				Type dotNetType = GetDotNetType(typeDescriptor);
				if (primitiveDefaults.ContainsKey(dotNetType.FullName))
				{
					obj = primitiveDefaults[dotNetType.FullName];
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926250800u, ULSCat.msoulscat_SPS_BusinessData, string.Concat(logStringDebugPadding.Substring(0, (int)level * 3), "Found primitive default value '", obj, "'; returning that instead of instantiating at a nest level of '", level, "'. "));
				}
				return obj;
			}
			Type dotNetType2 = GetDotNetType(typeDescriptor);
			object obj2 = null;
			try
			{
				obj2 = InstantiateType(dotNetType2, typeDescriptor);
			}
			catch (MethodAccessException inner)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8634), new object[3] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), inner, typeDescriptor, "TypeName");
			}
			catch (MissingMethodException inner2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8635), new object[3] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), inner2, typeDescriptor, "TypeName");
			}
			catch (MemberAccessException inner3)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8636), new object[3] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), inner3, typeDescriptor, "TypeName");
			}
			catch (NotSupportedException inner4)
			{
				throw new InvalidMetadataObjectException(null, inner4, typeDescriptor, "TypeName");
			}
			catch (ArgumentException inner5)
			{
				throw new InvalidMetadataObjectException(null, inner5, typeDescriptor, "TypeName");
			}
			TypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
			int num = 0;
			foreach (TypeDescriptor item in childTypeDescriptors)
			{
				object obj3 = Instantiate(item, methodInstance, level + 1);
				if (typeDescriptor.IsCollection)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250801u, ULSCat.msoulscat_SPS_BusinessData, logStringDebugPadding.Substring(0, (int)level * 3) + "Setting index zero of collection field '" + item.Name + "', on Type  '" + typeDescriptor.TypeName + "'. The type of the field is '" + item.TypeName + "'. ");
					}
					if (dotNetType2.IsSubclassOf(typeof(Array)))
					{
						((Array)obj2).SetValue(obj3, num);
					}
					else
					{
						if (!typeof(IList).IsAssignableFrom(dotNetType2))
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8637), new object[3] { typeDescriptor.Name, typeDescriptor.Id, typeDescriptor.TypeName }), typeDescriptor, "IsCollection");
						}
						MethodInfo method = dotNetType2.GetMethod("Add");
						try
						{
							method.Invoke(obj2, new object[1] { obj3 });
						}
						catch (TargetInvocationException ex)
						{
							if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
							{
								PortalLog.LogStringTag(925986612u, ULSCat.msoulscat_SPS_BusinessData, "Error while trying to invoke the .Add method on something that should be a collection: ");
								Exception ex2 = ex;
								int num2 = 1;
								while (ex2 != null)
								{
									PortalLog.LogStringTag(925986613u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num2 + ": ");
									PortalLog.LogStringTag(925986614u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
									ex2 = ex2.InnerException;
									num2++;
								}
							}
							throw ex.InnerException;
						}
					}
					num++;
				}
				else
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250802u, ULSCat.msoulscat_SPS_BusinessData, logStringDebugPadding.Substring(0, (int)level * 3) + "Setting field '" + item.Name + "', on Type  '" + typeDescriptor.TypeName + "'. The type of the field is '" + item.TypeName + "'. ");
					}
					SetValueOnInstanceUsingChildTypeDescriptor(obj2, obj3, item);
				}
			}
			return obj2;
		}
	}

	protected object ExtractSubInstance(TypeDescriptor typeDescriptor, TypeDescriptor instanceRootTypeDescriptor, object instance)
	{
		Stack<TypeDescriptor> stack = new Stack<TypeDescriptor>();
		TypeDescriptor typeDescriptor2 = typeDescriptor;
		int num = 0;
		while (typeDescriptor2.Id != instanceRootTypeDescriptor.Id)
		{
			if ((long)num > 10L || typeDescriptor2.IsRoot())
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8638), typeDescriptor2.Name, typeDescriptor2.Id, instanceRootTypeDescriptor.Name, instanceRootTypeDescriptor.Id), "typeDescriptor");
			}
			if (typeDescriptor2.IsCollection)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8639), typeDescriptor2.Name, typeDescriptor2.Id, instanceRootTypeDescriptor.Name, instanceRootTypeDescriptor.Id), "typeDescriptor");
			}
			stack.Push(typeDescriptor2);
			typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor();
			num = checked(num + 1);
		}
		if (instance == null)
		{
			return null;
		}
		instance.GetType();
		object obj = null;
		while (stack.Count > 0)
		{
			TypeDescriptor typeDescriptor3 = stack.Pop();
			obj = GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor3);
			if (stack.Count > 0 && obj == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8640), typeDescriptor3.Name, typeDescriptor3.Id, typeDescriptor.Name, typeDescriptor.Id), "instance");
			}
			obj?.GetType();
			instance = obj;
		}
		return obj;
	}

	protected virtual void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, TypeDescriptor typeDescriptor)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instance is ICollection)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250803u, ULSCat.msoulscat_SPS_BusinessData, "Setting Field '" + typeDescriptor.Name + "' of Type '" + typeDescriptor.TypeName + "' on 1st element of Collection of Type '" + instance.GetType().FullName + "'. ");
			}
			if (instance is IList)
			{
				IList list = (IList)instance;
				TypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
				if (typeDescriptor2 != null && !typeDescriptor2.IsCollection)
				{
					int num = 0;
					foreach (TypeDescriptor childTypeDescriptor in typeDescriptor2.GetChildTypeDescriptors())
					{
						if (childTypeDescriptor.Id != typeDescriptor.Id)
						{
							num = checked(num + 1);
							continue;
						}
						break;
					}
					while (list.Count <= num)
					{
						list.Add(null);
					}
					list[num] = value;
				}
				else if (list.Count > 0)
				{
					list[0] = value;
				}
				else
				{
					list.Add(value);
				}
				return;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8641), new object[1] { instance.GetType().FullName }), "instance");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250804u, ULSCat.msoulscat_SPS_BusinessData, "Setting Field '" + typeDescriptor.Name + "' of Type '" + typeDescriptor.TypeName + "' on Object of Type '" + instance.GetType().FullName + "'. ");
		}
		MemberInfo memberInfo = null;
		try
		{
			memberInfo = Util.ProbeType(instance.GetType(), typeDescriptor.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		catch (AmbiguousMatchException inner)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8642), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), inner, typeDescriptor, "Name");
		}
		if (memberInfo == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8643), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), typeDescriptor, "Name");
		}
		try
		{
			Util.SetReflectedValue(memberInfo, instance, typeDescriptor, value);
		}
		catch (ArgumentException inner2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8644), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), inner2, typeDescriptor, "Name");
		}
	}

	protected virtual object GetValueFromInstanceUsingChildTypeDescriptor(object instance, TypeDescriptor typeDescriptor)
	{
		if (instance == null)
		{
			return null;
		}
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instance is IList)
		{
			IList list = (IList)instance;
			TypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
			if (typeDescriptor2 != null && !typeDescriptor2.IsCollection)
			{
				int num = 0;
				foreach (TypeDescriptor childTypeDescriptor in typeDescriptor.GetParentTypeDescriptor().GetChildTypeDescriptors())
				{
					if (childTypeDescriptor.Id != typeDescriptor.Id)
					{
						num = checked(num + 1);
						continue;
					}
					break;
				}
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(959983725u, ULSCat.msoulscat_SPS_BusinessData, "Extracting Field '" + typeDescriptor.Name + "' of Type '" + typeDescriptor.TypeName + "' from " + num + "th element of Collection of Type '" + instance.GetType().FullName + "'. ");
				}
				if (list.Count <= num)
				{
					return null;
				}
				return list[num];
			}
			if (list.Count > 0)
			{
				return list[0];
			}
			return null;
		}
		if (instance is ICollection)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(959983726u, ULSCat.msoulscat_SPS_BusinessData, "Extracting Field '" + typeDescriptor.Name + "' of Type '" + typeDescriptor.TypeName + "' from 1st element of Collection of Type '" + instance.GetType().FullName + "'. ");
			}
			IEnumerator enumerator2 = ((ICollection)instance).GetEnumerator();
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current;
			}
			return null;
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250806u, ULSCat.msoulscat_SPS_BusinessData, "Extracting Field '" + typeDescriptor.Name + "' of Type '" + typeDescriptor.TypeName + "' from Object of Type '" + instance.GetType().FullName + "'. ");
		}
		if (instance is DataRow)
		{
			return ((DataRow)instance)[typeDescriptor.Name];
		}
		if (instance is DbAdapterObject)
		{
			return ((DbAdapterObject)instance)[typeDescriptor.Name];
		}
		MemberInfo memberInfo = null;
		try
		{
			memberInfo = Util.ProbeType(instance.GetType(), typeDescriptor.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		catch (AmbiguousMatchException inner)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8642), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), inner, typeDescriptor, "Name");
		}
		if (memberInfo == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8643), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), typeDescriptor, "Name");
		}
		try
		{
			return Util.GetReflectedValue(memberInfo, instance, typeDescriptor);
		}
		catch (ArgumentException inner2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8645), new object[3] { typeDescriptor.Name, typeDescriptor.Name, typeDescriptor.Id }), inner2, typeDescriptor, "Name");
		}
	}

	protected virtual object InstantiateType(Type type, TypeDescriptor typeDescriptor)
	{
		checked
		{
			if (type.IsSubclassOf(typeof(Array)))
			{
				int count = typeDescriptor.GetChildTypeDescriptors().Count;
				try
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250807u, ULSCat.msoulscat_SPS_BusinessData, "Constructing Array Type '" + typeDescriptor.TypeName + "'. ");
					}
					return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[1] { count }, null);
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925986615u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Type: " + type.AssemblyQualifiedName);
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(925986616u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
							PortalLog.LogStringTag(925986617u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
							ex2 = ex2.InnerException;
							num++;
						}
					}
					throw ex.InnerException;
				}
			}
			try
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926250808u, ULSCat.msoulscat_SPS_BusinessData, "Constructing Type '" + typeDescriptor.TypeName + "'. ");
				}
				return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
			}
			catch (TargetInvocationException ex3)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986657u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Type: " + type.AssemblyQualifiedName);
					Exception ex4 = ex3;
					int num2 = 1;
					while (ex4 != null)
					{
						PortalLog.LogStringTag(925986658u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num2 + ": ");
						PortalLog.LogStringTag(925986659u, ULSCat.msoulscat_SPS_BusinessData, ex4.ToString());
						ex4 = ex4.InnerException;
						num2++;
					}
				}
				throw ex3.InnerException;
			}
		}
	}

	private void TestRefSet(TypeDescriptor typeDescriptor, TypeDescriptor instanceTD)
	{
		object instance = null;
		DotNetTypeReflector dotNetTypeReflector = new DotNetTypeReflector();
		dotNetTypeReflector.Set(typeDescriptor, instanceTD, ref instance, "aaa");
		if (!instance.Equals("aaa"))
		{
			throw new Exception(StringResourceManager.GetString((LocStringId)9002));
		}
	}
}
