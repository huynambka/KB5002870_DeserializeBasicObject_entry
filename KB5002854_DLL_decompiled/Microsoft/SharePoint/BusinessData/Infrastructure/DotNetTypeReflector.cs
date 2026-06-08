using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class DotNetTypeReflector : MarshalByRefObject, ITypeReflector
{
	private const string lobSystemNameRegexFilter = ",[ ]*{0}[ ]*[\\]]";

	private const string lobSystemNameRegexReplacement = ", {0}]";

	private static IDictionary<string, ValueType> primitiveDefaults;

	private static IDictionary<string, Type> typeHash;

	private static string logStringDebugPadding;

	private static object sync;

	private static DotNetTypeReflector instance;

	private static List<string> allowedDataTypesList;

	public static ITypeReflector Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new DotNetTypeReflector();
					}
				}
			}
			return (ITypeReflector)(object)instance;
		}
	}

	static DotNetTypeReflector()
	{
		primitiveDefaults = new Dictionary<string, ValueType>();
		typeHash = new Dictionary<string, Type>();
		logStringDebugPadding = "";
		sync = new object();
		allowedDataTypesList = null;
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
			typeHash["System.Guid"] = typeof(Guid);
			typeHash["System.SByte"] = typeof(sbyte);
			typeHash["System.Single"] = typeof(float);
			typeHash["System.String"] = typeof(string);
			typeHash["System.TimeSpan"] = typeof(TimeSpan);
			typeHash["System.UInt16"] = typeof(ushort);
			typeHash["System.UInt32"] = typeof(uint);
			typeHash["System.UInt64"] = typeof(ulong);
			typeHash["System.Char"] = typeof(char);
			typeHash["System.Uri"] = typeof(Uri);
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
			primitiveDefaults["System.DateTime"] = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			primitiveDefaults["System.Decimal"] = decimal.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Double"] = double.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.Single"] = float.Parse("0", NumberFormatInfo.InvariantInfo);
			primitiveDefaults["System.TimeSpan"] = TimeSpan.Parse("0");
			primitiveDefaults["System.Guid"] = Guid.Empty;
			for (int i = 0; (long)i < 20L; i++)
			{
				logStringDebugPadding += "   ";
			}
		}
		string text = (string)SPFarm.Local.Properties["BCSAllowedDataTypes"];
		if (text != null && !string.IsNullOrEmpty(text.Trim()))
		{
			text = text.ToUpper();
			char[] separator = new char[1] { ';' };
			string[] collection = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			allowedDataTypesList = new List<string>(collection);
		}
	}

	protected DotNetTypeReflector()
	{
	}

	public virtual object Instantiate(ITypeDescriptor typeDescriptor)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		Type dotNetType = GetDotNetType(typeDescriptor);
		return InstantiateType(dotNetType, typeDescriptor);
	}

	public virtual object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size)
	{
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		if (collectionTypeDescriptor == null)
		{
			throw new ArgumentNullException("collectionTypeDescriptor");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size", Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_Negative"));
		}
		if (!collectionTypeDescriptor.IsCollection)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[2]
			{
				((IMetadataStruct)collectionTypeDescriptor).Name,
				((IMetadataStruct)collectionTypeDescriptor).Id
			}), "collectionTypeDescriptor");
		}
		Type dotNetType = GetDotNetType(collectionTypeDescriptor);
		object obj = null;
		try
		{
			ULS.SendTraceTag(1667315511u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing Collection Type '" + collectionTypeDescriptor.TypeName + "' of size '" + size + "'. ");
			obj = ((!(dotNetType.GetConstructor(new Type[1] { typeof(int) }) != null)) ? Activator.CreateInstance(dotNetType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null) : Activator.CreateInstance(dotNetType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[1] { size }, null));
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendTraceTag(1667315512u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + dotNetType.AssemblyQualifiedName);
			Exception ex2 = ex;
			int num = 1;
			while (ex2 != null)
			{
				ULS.SendTraceTag(1667315513u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
				ULS.SendTraceTag(1667315553u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
				ex2 = ex2.InnerException;
				num++;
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
				ULS.SendTraceTag(1667315554u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while trying to invoke the .Add method on something that should be a collection: ");
				Exception ex4 = ex3;
				int num2 = 1;
				while (ex4 != null)
				{
					ULS.SendTraceTag(1667315555u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
					ULS.SendTraceTag(1667315556u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
					ex4 = ex4.InnerException;
					num2++;
				}
				throw ex3.InnerException;
			}
		}
		else if (!dotNetType.IsSubclassOf(typeof(Array)))
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotIList"), new object[3]
			{
				((IMetadataStruct)collectionTypeDescriptor).Name,
				((IMetadataStruct)collectionTypeDescriptor).Id,
				collectionTypeDescriptor.TypeName
			}), (IMetadataObject)(object)collectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
		}
		return obj;
	}

	public virtual object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		ULS.SendTraceTag(1667315557u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Instantiating  Type '" + typeDescriptor.TypeName + "'.");
		object result = Instantiate(typeDescriptor, methodInstance, 0u);
		ULS.SendTraceTag(1667315558u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completely instantiated Type '" + typeDescriptor.TypeName + "'.");
		return result;
	}

	public virtual object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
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
		ITypeDescriptor val = null;
		if (!typeDescriptor.IsRoot())
		{
			val = typeDescriptor.GetParentTypeDescriptor();
		}
		if (((IMetadataStruct)typeDescriptor).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id)
		{
			return instance;
		}
		if (!typeDescriptor.IsRoot() && ((IMetadataStruct)val).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id)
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
			object obj = ExtractSubInstance(val, instanceRootTypeDescriptor, instance);
			return GetValueFromInstanceUsingChildTypeDescriptor(obj, typeDescriptor);
		}
		throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_cs0"), "typeDescriptor");
	}

	public virtual void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value)
	{
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		if (instanceRootTypeDescriptor == null)
		{
			throw new ArgumentNullException("instanceRootTypeDescriptor");
		}
		ITypeDescriptor val = null;
		if (!typeDescriptor.IsRoot())
		{
			val = typeDescriptor.GetParentTypeDescriptor();
		}
		if (((IMetadataStruct)typeDescriptor).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id)
		{
			instance = value;
			return;
		}
		if (!typeDescriptor.IsRoot() && ((IMetadataStruct)val).Id == ((IMetadataStruct)instanceRootTypeDescriptor).Id)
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
			object obj = ExtractSubInstance(val, instanceRootTypeDescriptor, instance);
			SetValueOnInstanceUsingChildTypeDescriptor(obj, value, typeDescriptor);
			return;
		}
		throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_cs1"), "typeDescriptor");
	}

	public virtual Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
	{
		//IL_0177: Expected O, but got Unknown
		//IL_0464: Expected O, but got Unknown
		if (string.IsNullOrEmpty(abstractTypeName))
		{
			throw new ArgumentNullException("abstractTypeName");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		Type value = null;
		ULS.SendTraceTag(2476192u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Abstract type name is {0}", abstractTypeName);
		if (!typeHash.TryGetValue(abstractTypeName, out value))
		{
			if (abstractTypeName.IndexOf('`') > 0)
			{
				string proxyAssemblyName = null;
				string text = string.Format(CultureInfo.InvariantCulture, ",[ ]*{0}[ ]*[\\]]", new object[1] { Regex.Escape(((IMetadataStruct)lobSystemStruct).Name) });
				ULS.SendTraceTag(2476193u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "searchString is {0}", text);
				ResolveEventHandler resolveEventHandler = null;
				bool flag = !abstractTypeName.EndsWith("]", StringComparison.Ordinal);
				string text2 = ((!flag) ? abstractTypeName : string.Format(CultureInfo.InvariantCulture, "{0}]", new object[1] { abstractTypeName }));
				ULS.SendTraceTag(2476194u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "regexSearchTypeName is {0}", text2);
				string text3;
				if (Regex.Match(text2, text).Success)
				{
					Assembly asm;
					try
					{
						asm = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct);
						proxyAssemblyName = asm.FullName;
					}
					catch (MetadataObjectNotFoundException ex)
					{
						MetadataObjectNotFoundException ex2 = ex;
						ULS.SendTraceTag(1667315559u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Caught MetadataObjectNotFoundException in DotNetTypeReflector ...");
						ULS.SendTraceTag(1667315560u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ((object)ex2).ToString());
						if (typeof(ILobSystemStruct).IsAssignableFrom(((MetadataException)ex2).MetadataObjectType))
						{
							throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceTypeReflector_cs1"), new object[1] { abstractTypeName }), (Exception)(object)ex2);
						}
						throw;
					}
					int threadId = Thread.CurrentThread.ManagedThreadId;
					resolveEventHandler = (object source, ResolveEventArgs args) => (Thread.CurrentThread.ManagedThreadId == threadId && args.Name == proxyAssemblyName) ? asm : null;
					text3 = Regex.Replace(text2, text, string.Format(CultureInfo.InvariantCulture, ", {0}]", new object[1] { proxyAssemblyName }));
					if (flag && text3.EndsWith("]", StringComparison.Ordinal))
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					ULS.SendTraceTag(1718171251u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Fixed TypeName from '{0}' to '{1}'", abstractTypeName, text3);
				}
				else
				{
					text3 = abstractTypeName;
					ULS.SendTraceTag(1718171252u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "The TypeName doesn't need fixup: '{0}'", abstractTypeName);
				}
				try
				{
					if (resolveEventHandler != null)
					{
						AppDomain.CurrentDomain.AssemblyResolve += resolveEventHandler;
					}
					value = Type.GetType(text3, throwOnError: true);
					ULS.SendTraceTag(2476195u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "fixedTypeName is {0}", text3);
				}
				catch (ArgumentException)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[1] { abstractTypeName }));
				}
				finally
				{
					if (resolveEventHandler != null)
					{
						AppDomain.CurrentDomain.AssemblyResolve -= resolveEventHandler;
					}
				}
			}
			else
			{
				IList<string> list = Util.Split(',', abstractTypeName);
				if (list.Count == 2)
				{
					bool flag2 = false;
					string text4 = list[1].Trim().Replace(",,", ",");
					string text5 = list[0].Trim();
					string typeName = "";
					if (abstractTypeName.StartsWith("System.Nullable", StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						string[] array = text5.Split(new char[1] { '[' }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length == 2)
						{
							typeName = array[0].Trim();
							text5 = array[1].Trim();
						}
						int num = text4.LastIndexOf(']');
						if (num > 0)
						{
							text4 = text4.Remove(num);
						}
						num = text4.LastIndexOf(']');
						if (num > 0)
						{
							text4 = text4.Remove(num);
						}
					}
					text4 = text4.Replace("]]", "]");
					try
					{
						value = (flag2 ? Type.GetType(typeName, throwOnError: true).MakeGenericType(ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(text5, throwOnError: true)) : ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(text5, throwOnError: true));
					}
					catch (MetadataObjectNotFoundException ex4)
					{
						MetadataObjectNotFoundException ex5 = ex4;
						ULS.SendTraceTag(1718171253u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Caught MetadataObjectNotFoundException in DotNetTypeReflector ...");
						ULS.SendTraceTag(1718171254u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ((object)ex5).ToString());
						if (typeof(ILobSystemStruct).IsAssignableFrom(((MetadataException)ex5).MetadataObjectType))
						{
							throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceTypeReflector_cs1"), new object[1] { abstractTypeName }), (Exception)(object)ex5);
						}
						throw;
					}
				}
				else
				{
					ULS.SendTraceTag(2476224u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In base case system types condition");
					if (abstractTypeName.Length <= 15)
					{
						typeHash.TryGetValue(abstractTypeName, out value);
					}
					if (value == null)
					{
						try
						{
							value = Type.GetType(abstractTypeName);
							if (value == null && list.Count == 1)
							{
								value = typeof(ITypeReflector).Assembly.GetType(abstractTypeName, throwOnError: true);
							}
							if (value == null)
							{
								value = Type.GetType(abstractTypeName, throwOnError: true);
							}
							ValidateSafeTypes(value);
						}
						catch (ArgumentException)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[1] { abstractTypeName }));
						}
					}
				}
			}
		}
		return value;
	}

	public virtual Type GetDotNetType(ITypeDescriptor typeDescriptor)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		if (typeDescriptor == null)
		{
			throw new ArgumentNullException("typeDescriptor");
		}
		ITypeDescriptorInternal typeDescriptorInternal = typeDescriptor as ITypeDescriptorInternal;
		if (typeDescriptorInternal != null && typeDescriptorInternal.ResolvedType != null)
		{
			return typeDescriptorInternal.ResolvedType;
		}
		Type type;
		try
		{
			type = ResolveDotNetType(typeDescriptor.TypeName, (ILobSystemStruct)(object)typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.GetLobSystem());
		}
		catch (TypeLoadException ex)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoadDetailed"), typeDescriptor.TypeName, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.Namespace), (Exception)ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFoundDetailed"), typeDescriptor.TypeName, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
					.Namespace), (Exception)ex2);
				}
				catch (FileLoadException ex3)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoadDetailed"), typeDescriptor.TypeName, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace), (Exception)ex3);
					}
					catch (ArgumentException ex4)
					{
						throw new InvalidMetadataObjectException((string)null, (Exception)ex4, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					if (typeDescriptorInternal != null)
					{
						typeDescriptorInternal.ResolvedType = type;
					}
					return type;
				}

				public virtual object Instantiate(ITypeDescriptor typeDescriptor, int size, IMethodInstance methodInstance)
				{
					if (size < 0)
					{
						throw new ArgumentOutOfRangeException("size", Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_Negative"));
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
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[2]
						{
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), "typeDescriptor");
					}
					object obj = default(object);
					if (typeDescriptor.TryGetDefaultValue(methodInstance, ref obj))
					{
						ULS.SendTraceTag(1667315561u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat("Found default value '", obj, "'; returning that instead of instantiating. "));
						return obj;
					}
					return Instantiate(typeDescriptor, size);
				}

				public virtual object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootCollectionTypeDescriptor, object instance, int index)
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
						throw new ArgumentOutOfRangeException("size", Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_Negative"));
					}
					if (!instanceRootCollectionTypeDescriptor.IsCollection)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[2]
						{
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), "instanceRootCollectionTypeDescriptor");
					}
					ITypeDescriptor parentTypeDescriptor = typeDescriptor.GetParentTypeDescriptor();
					if (parentTypeDescriptor != null && ((IMetadataStruct)parentTypeDescriptor).Id == ((IMetadataStruct)instanceRootCollectionTypeDescriptor).Id)
					{
						typeDescriptor = parentTypeDescriptor;
					}
					if (Get(typeDescriptor, instanceRootCollectionTypeDescriptor, instance) is IList list)
					{
						return list[index];
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[1] { instance.GetType().FullName }), "instance");
				}

				public virtual void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootCollectionTypeDescriptor, ref object instance, object value, int index)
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
						throw new ArgumentOutOfRangeException("size", Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_Negative"));
					}
					if (!instanceRootCollectionTypeDescriptor.IsCollection)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[2]
						{
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), "instanceRootCollectionTypeDescriptor");
					}
					if (instance is IList list)
					{
						list[index] = value;
						return;
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[1] { (instance != null) ? instance.GetType().FullName : "null" }), "instance");
				}

				public int GetCollectionSize(ITypeDescriptor collectionTypeDescriptor, object instance)
				{
					if (collectionTypeDescriptor == null)
					{
						throw new ArgumentNullException("collectionTypeDescriptor");
					}
					if (instance == null)
					{
						throw new ArgumentNullException("instance");
					}
					if (!collectionTypeDescriptor.IsCollection)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[2]
						{
							((IMetadataStruct)collectionTypeDescriptor).Name,
							((IMetadataStruct)collectionTypeDescriptor).Id
						}), "collectionTypeDescriptor");
					}
					Type dotNetType = collectionTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(collectionTypeDescriptor);
					IList list = instance as IList;
					if (dotNetType.IsAssignableFrom(instance.GetType()) && list != null)
					{
						return list.Count;
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[1] { instance.GetType().FullName }), "instance");
				}

				protected object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance, uint level)
				{
					//IL_0257: Unknown result type (might be due to invalid IL or missing references)
					//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
					//IL_030d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0323: Unknown result type (might be due to invalid IL or missing references)
					//IL_0339: Unknown result type (might be due to invalid IL or missing references)
					//IL_006f: Unknown result type (might be due to invalid IL or missing references)
					//IL_058c: Unknown result type (might be due to invalid IL or missing references)
					if (level > 20)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NestDepth"), ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter()).Id), (IMetadataObject)(object)typeDescriptor, "ParentTypeDescriptorId", ExceptionHelper.Instance);
					}
					ULS.SendTraceTag(1667315562u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, logStringDebugPadding.Substring(0, (int)(level * 3)) + "Recursively instantiating Type '" + typeDescriptor.TypeName + "' at a nest level of '" + level + "'.");
					object obj = default(object);
					if (typeDescriptor.TryGetDefaultValue(methodInstance, ref obj))
					{
						ULS.SendTraceTag(1667315563u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(logStringDebugPadding.Substring(0, (int)(level * 3)), "Found default value '", obj, "'; returning that instead of instantiating at a nest level of '", level, "'. "));
						return obj;
					}
					if (typeDescriptor.IsLeaf())
					{
						Type dotNetType = GetDotNetType(typeDescriptor);
						if (primitiveDefaults.ContainsKey(dotNetType.FullName))
						{
							return primitiveDefaults[dotNetType.FullName];
						}
						if (dotNetType.IsEnum || dotNetType.IsValueType)
						{
							return Activator.CreateInstance(dotNetType);
						}
						ULS.SendTraceTag(1667315564u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(logStringDebugPadding.Substring(0, (int)(level * 3)), "Found primitive default value '", obj, "'; returning that instead of instantiating at a nest level of '", level, "'. "));
						return null;
					}
					Type dotNetType2 = GetDotNetType(typeDescriptor);
					object obj2 = null;
					try
					{
						obj2 = InstantiateType(dotNetType2, typeDescriptor);
					}
					catch (MethodAccessException ex)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDConstructor"), new object[3]
						{
							typeDescriptor.TypeName,
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), (Exception)ex, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					catch (MissingMethodException ex2)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDConstructorParameterless"), new object[3]
						{
							typeDescriptor.TypeName,
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), (Exception)ex2, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					catch (MemberAccessException ex3)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDTypeNotInstantiated"), new object[3]
						{
							typeDescriptor.TypeName,
							((IMetadataStruct)typeDescriptor).Name,
							((IMetadataStruct)typeDescriptor).Id
						}), (Exception)ex3, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					catch (NotSupportedException ex4)
					{
						throw new InvalidMetadataObjectException((string)null, (Exception)ex4, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					catch (ArgumentException ex5)
					{
						throw new InvalidMetadataObjectException((string)null, (Exception)ex5, (IMetadataObject)(object)typeDescriptor, "TypeName", ExceptionHelper.Instance);
					}
					if (obj2 == null)
					{
						return null;
					}
					ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
					int num = 0;
					foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
					{
						object obj3 = Instantiate(item, methodInstance, level + 1);
						if (typeDescriptor.IsCollection)
						{
							ULS.SendTraceTag(1667315565u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, logStringDebugPadding.Substring(0, (int)(level * 3)) + "Setting index zero of collection field '" + item.LobName + "', on Type  '" + typeDescriptor.TypeName + "'. The type of the field is '" + item.TypeName + "'. ");
							if (dotNetType2.IsSubclassOf(typeof(Array)))
							{
								((Array)obj2).SetValue(obj3, num);
							}
							else if (typeof(IList).IsAssignableFrom(dotNetType2))
							{
								MethodInfo method = dotNetType2.GetMethod("Add");
								try
								{
									method.Invoke(obj2, new object[1] { obj3 });
								}
								catch (TargetInvocationException ex6)
								{
									ULS.SendTraceTag(1667315566u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while trying to invoke the .Add method on something that should be a collection: ");
									Exception ex7 = ex6;
									int num2 = 1;
									while (ex7 != null)
									{
										ULS.SendTraceTag(1667315567u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
										ULS.SendTraceTag(1667315568u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.ToString());
										ex7 = ex7.InnerException;
										num2++;
									}
									throw ex6.InnerException;
								}
							}
							else if (typeof(DataRowCollection) == dotNetType2)
							{
								DataRowCollection dataRowCollection = obj2 as DataRowCollection;
								DataRow dataRow = obj3 as DataRow;
								dataRowCollection.Add(dataRow.ItemArray);
							}
							else
							{
								if (!(typeof(DataTableCollection) == dotNetType2))
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotIList"), new object[3]
									{
										((IMetadataStruct)typeDescriptor).Name,
										((IMetadataStruct)typeDescriptor).Id,
										typeDescriptor.TypeName
									}), (IMetadataObject)(object)typeDescriptor, "IsCollection", ExceptionHelper.Instance);
								}
								DataTableCollection dataTableCollection = obj2 as DataTableCollection;
								DataTable table = obj3 as DataTable;
								dataTableCollection.Add(table);
							}
							num++;
						}
						else
						{
							ULS.SendTraceTag(1667315569u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, logStringDebugPadding.Substring(0, (int)(level * 3)) + "Setting field '" + item.LobName + "', on Type  '" + typeDescriptor.TypeName + "'. The type of the field is '" + item.TypeName + "'. ");
							SetValueOnInstanceUsingChildTypeDescriptor(obj2, obj3, item);
						}
					}
					return obj2;
				}

				protected object ExtractSubInstance(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
				{
					Stack<ITypeDescriptor> stack = new Stack<ITypeDescriptor>();
					ITypeDescriptor val = typeDescriptor;
					int num = 0;
					while (((IMetadataStruct)val).Id != ((IMetadataStruct)instanceRootTypeDescriptor).Id)
					{
						if ((long)num > 20L || val.IsRoot())
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotOnRootPath"), ((IMetadataStruct)val).Name, ((IMetadataStruct)val).Id, ((IMetadataStruct)instanceRootTypeDescriptor).Name, ((IMetadataStruct)instanceRootTypeDescriptor).Id), "typeDescriptor");
						}
						if (val.IsCollection)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_OnCollectionPath"), ((IMetadataStruct)val).Name, ((IMetadataStruct)val).Id, ((IMetadataStruct)instanceRootTypeDescriptor).Name, ((IMetadataStruct)instanceRootTypeDescriptor).Id), "typeDescriptor");
						}
						stack.Push(val);
						val = val.GetParentTypeDescriptor();
						num++;
					}
					if (instance == null)
					{
						return null;
					}
					object obj = null;
					while (stack.Count > 0)
					{
						ITypeDescriptor val2 = stack.Pop();
						obj = GetValueFromInstanceUsingChildTypeDescriptor(instance, val2);
						if (stack.Count > 0 && obj == null)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NullSubInstance"), ((IMetadataStruct)val2).Name, ((IMetadataStruct)val2).Id, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id), "instance");
						}
						instance = obj;
					}
					return obj;
				}

				protected virtual void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
				{
					//IL_0553: Unknown result type (might be due to invalid IL or missing references)
					//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
					//IL_090e: Unknown result type (might be due to invalid IL or missing references)
					//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
					if (instance == null)
					{
						throw new ArgumentNullException("instance");
					}
					if (typeDescriptor == null)
					{
						throw new ArgumentNullException("typeDescriptor");
					}
					if (instance.GetType().IsValueType)
					{
						throw new NotSupportedException();
					}
					if (instance is IDictionary dictionary)
					{
						if (Util.AreTypesIncompatible(typeDescriptor, value, (ITypeReflector)(object)this))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), ((IMetadataStruct)typeDescriptor).Name, (value == null) ? "<null>" : value.GetType().FullName, typeDescriptor.TypeName, typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor).FullName, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, typeDescriptor.GetParameter().GetMethod(), typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name));
							}
							dictionary[typeDescriptor.LobName] = value;
							return;
						}
						if (instance is ICollection)
						{
							ULS.SendTraceTag(1667315570u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Setting Field '" + typeDescriptor.LobName + "' of Type '" + typeDescriptor.TypeName + "' on 1st element of Collection of Type '" + instance.GetType().FullName + "'. ");
							if (instance is IList list)
							{
								if (Util.AreTypesIncompatible(typeDescriptor, value, (ITypeReflector)(object)this))
								{
									throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), ((IMetadataStruct)typeDescriptor).Name, (value == null) ? "<null>" : value.GetType().FullName, typeDescriptor.TypeName, typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor).FullName, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, typeDescriptor.GetParameter().GetMethod(), typeDescriptor.GetParameter().GetMethod().GetDataClass()
										.Namespace, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name));
									}
									ITypeDescriptor val = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
									if (val != null && !val.IsCollection)
									{
										int num = 0;
										foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)val.GetChildTypeDescriptors())
										{
											if (list.Count <= num)
											{
												Type dotNetType = GetDotNetType(item);
												ValueType value3;
												object value2 = ((!dotNetType.IsValueType) ? null : ((!primitiveDefaults.TryGetValue(dotNetType.FullName, out value3)) ? Activator.CreateInstance(dotNetType) : value3));
												list.Add(value2);
											}
											if (((IMetadataStruct)item).Id != ((IMetadataStruct)typeDescriptor).Id)
											{
												num++;
												continue;
											}
											break;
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
								DataTableCollection dataTableCollection = instance as DataTableCollection;
								DataRowCollection dataRowCollection = ((dataTableCollection == null) ? (instance as DataRowCollection) : null);
								if (dataTableCollection != null)
								{
									if (value is DataTable table)
									{
										dataTableCollection.Add(table);
										return;
									}
								}
								else if (dataRowCollection != null && value is DataRow dataRow)
								{
									dataRowCollection.Add(dataRow.ItemArray);
									return;
								}
								throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[1] { instance.GetType().FullName }), "instance");
							}
							ULS.SendTraceTag(1667315571u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Setting Field '" + typeDescriptor.LobName + "' of Type '" + typeDescriptor.TypeName + "' on Object of Type '" + instance.GetType().FullName + "'. ");
							IFieldAccessor val2 = (IFieldAccessor)((instance is IFieldAccessor) ? instance : null);
							DataRow dataRow2 = ((val2 == null) ? (instance as DataRow) : null);
							if (val2 != null)
							{
								try
								{
									val2.SetFieldValue(typeDescriptor.LobName, value);
									return;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(1651126899u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Bad implemenation of IFieldAccessor in Type '{0}'", instance.GetType().FullName);
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfIFieldAccessor"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
										.Namespace, instance.GetType().FullName, typeof(IFieldAccessor).FullName), ex);
									}
								}
								if (dataRow2 != null)
								{
									DataTable table2 = dataRow2.Table;
									DataColumn dataColumn = null;
									if (!table2.Columns.Contains(typeDescriptor.LobName))
									{
										dataColumn = new DataColumn(typeDescriptor.LobName, GetDotNetType(typeDescriptor));
										table2.Columns.Add(dataColumn);
									}
									dataColumn = table2.Columns[typeDescriptor.LobName];
									dataRow2[dataColumn] = value ?? DBNull.Value;
									return;
								}
								DataSet dataSet = instance as DataSet;
								DataTable dataTable = ((dataSet == null) ? (instance as DataTable) : null);
								if (dataSet != null)
								{
									if (value is DataTableCollection dataTableCollection2)
									{
										DataTable[] array = new DataTable[dataTableCollection2.Count];
										dataTableCollection2.CopyTo(array, 0);
										DataTable[] array2 = array;
										foreach (DataTable dataTable2 in array2)
										{
											if (dataTable2.DataSet != null)
											{
												dataTable2.DataSet.Tables.Remove(dataTable2);
											}
											dataSet.Tables.Add(dataTable2);
										}
										return;
									}
								}
								else if (dataTable != null && value is DataRowCollection dataRowCollection2)
								{
									if (dataTable.Columns.Count == 0 && dataRowCollection2.Count > 0)
									{
										foreach (DataColumn column in dataRowCollection2[0].Table.Columns)
										{
											dataTable.Columns.Add(column.ColumnName, column.DataType);
										}
									}
									{
										foreach (DataRow item2 in dataRowCollection2)
										{
											dataTable.ImportRow(item2);
										}
										return;
									}
								}
								MemberInfo memberInfo = null;
								try
								{
									memberInfo = Util.ProbeType(instance.GetType(), typeDescriptor.LobName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
								}
								catch (AmbiguousMatchException ex2)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
										.Namespace), (Exception)ex2, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
									}
									if (memberInfo == null)
									{
										throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch2"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
											.Namespace), (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
										}
										try
										{
											Util.SetReflectedValue(memberInfo, instance, typeDescriptor, value);
										}
										catch (ArgumentException ex3)
										{
											throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NoSetter"), new object[3]
											{
												typeDescriptor.LobName,
												((IMetadataStruct)typeDescriptor).Name,
												((IMetadataStruct)typeDescriptor).Id
											}), (Exception)ex3, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
										}
									}

									protected virtual object GetValueFromInstanceUsingChildTypeDescriptor(object instance, ITypeDescriptor typeDescriptor)
									{
										//IL_0494: Unknown result type (might be due to invalid IL or missing references)
										//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
										//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
										//IL_0852: Unknown result type (might be due to invalid IL or missing references)
										//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
										//IL_077b: Unknown result type (might be due to invalid IL or missing references)
										//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
										if (instance == null)
										{
											return null;
										}
										if (typeDescriptor == null)
										{
											throw new ArgumentNullException("typeDescriptor");
										}
										IList list = instance as IList;
										IDictionary dictionary = null;
										ICollection collection = null;
										if (list == null)
										{
											dictionary = instance as IDictionary;
											if (dictionary == null)
											{
												collection = instance as ICollection;
											}
										}
										if (list != null)
										{
											ITypeDescriptor val = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
											if (val != null && !val.IsCollection)
											{
												int num = 0;
												foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptor.GetParentTypeDescriptor().GetChildTypeDescriptors())
												{
													if (((IMetadataStruct)item).Id != ((IMetadataStruct)typeDescriptor).Id)
													{
														num++;
														continue;
													}
													break;
												}
												ULS.SendTraceTag(1667315572u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Extracting Field '" + typeDescriptor.LobName + "' of Type '" + typeDescriptor.TypeName + "' from " + num + "th element of Collection of Type '" + instance.GetType().FullName + "'. ");
												if (list.Count <= num)
												{
													throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_ColectionIndexOutOfBounds"), num, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
														.Namespace), (Exception)null, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
													}
													return list[num];
												}
												if (list.Count > 0)
												{
													return list[0];
												}
												return null;
											}
											if (dictionary != null)
											{
												if (dictionary.Contains(typeDescriptor.LobName))
												{
													return dictionary[typeDescriptor.LobName];
												}
												throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_DictionaryNoKey"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
													.Namespace), (Exception)null, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
												}
												if (collection != null)
												{
													ULS.SendTraceTag(1667315573u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Extracting Field '" + typeDescriptor.LobName + "' of Type '" + typeDescriptor.TypeName + "' from 1st element of Collection of Type '" + instance.GetType().FullName + "'. ");
													IEnumerator enumerator2 = collection.GetEnumerator();
													if (enumerator2.MoveNext())
													{
														return enumerator2.Current;
													}
													return null;
												}
												ULS.SendTraceTag(1667315574u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Extracting Field '" + typeDescriptor.LobName + "' of Type '" + typeDescriptor.TypeName + "' from Object of Type '" + instance.GetType().FullName + "'. ");
												if (instance is DataRow dataRow)
												{
													try
													{
														object obj = dataRow[typeDescriptor.LobName];
														return (obj == DBNull.Value) ? null : obj;
													}
													catch (ArgumentException ex)
													{
														throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_DataRowNoColumn"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
															.Namespace), (Exception)ex, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
														}
													}
													IFieldAccessor val2 = (IFieldAccessor)((instance is IFieldAccessor) ? instance : null);
													if (val2 != null)
													{
														try
														{
															return val2.GetFieldValue(typeDescriptor.LobName);
														}
														catch (Exception ex2)
														{
															ULS.SendTraceTag(1651126900u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Bad implemenation of IFieldAccessor in Type '{0}'", instance.GetType().FullName);
															throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfIFieldAccessor"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
																.Namespace, instance.GetType().FullName, typeof(IFieldAccessor).FullName), ex2);
															}
														}
														MemberInfo memberInfo = null;
														try
														{
															Type type = GetDotNetType(typeDescriptor.GetParentTypeDescriptor());
															if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
															{
																instance = type.InvokeMember("Value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, instance, null);
																type = type.GetGenericArguments()[0];
															}
															memberInfo = Util.ProbeType(type, typeDescriptor, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
														}
														catch (AmbiguousMatchException ex3)
														{
															throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
																.Namespace), (Exception)ex3, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
															}
															if (memberInfo == null)
															{
																throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch2"), typeDescriptor.LobName, ((IMetadataStruct)typeDescriptor).Name, ((IMetadataStruct)typeDescriptor).Id, ((IMetadataStruct)typeDescriptor.GetParameter()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, typeDescriptor.GetParameter().GetMethod().GetDataClass()
																	.Namespace), (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
																}
																try
																{
																	object obj2 = null;
																	try
																	{
																		obj2 = Util.GetReflectedValue(memberInfo, instance, typeDescriptor);
																	}
																	catch (TargetException)
																	{
																		object obj3 = ConvertObjectType(instance, memberInfo.DeclaringType);
																		if (obj3 == null)
																		{
																			throw;
																		}
																		obj2 = Util.GetReflectedValue(memberInfo, obj3, typeDescriptor);
																		ULS.SendTraceTag(550212u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Type mismatch found and worked around by type conversion. Model file needs to be updated with correct type to improve performance. Refer https://msdn.microsoft.com for more details.  TypeInModel={0} ActualType={1}", memberInfo.DeclaringType.ToString(), instance.GetType().ToString());
																	}
																	return obj2;
																}
																catch (ArgumentException ex5)
																{
																	throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NoGetter"), new object[3]
																	{
																		typeDescriptor.LobName,
																		((IMetadataStruct)typeDescriptor).Name,
																		((IMetadataStruct)typeDescriptor).Id
																	}), (Exception)ex5, (IMetadataObject)(object)typeDescriptor, "Name", ExceptionHelper.Instance);
																}
															}

															private object ConvertObjectType(object source, Type destinationType)
															{
																object result = null;
																Attribute customAttribute = Attribute.GetCustomAttribute(source.GetType(), typeof(DataContractAttribute));
																Attribute customAttribute2 = Attribute.GetCustomAttribute(destinationType, typeof(DataContractAttribute));
																if (customAttribute != null && customAttribute2 != null)
																{
																	try
																	{
																		DataContractAttribute dataContractAttribute = (DataContractAttribute)customAttribute2;
																		DataContractSerializer dataContractSerializer = new DataContractSerializer(source.GetType(), dataContractAttribute.Name, dataContractAttribute.Namespace);
																		DataContractSerializer dataContractSerializer2 = new DataContractSerializer(destinationType);
																		using MemoryStream memoryStream = new MemoryStream();
																		dataContractSerializer.WriteObject(memoryStream, source);
																		memoryStream.Seek(0L, SeekOrigin.Begin);
																		result = dataContractSerializer2.ReadObject(memoryStream);
																	}
																	catch (SerializationException)
																	{
																	}
																}
																return result;
															}

															protected virtual object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
															{
																if (type.IsSubclassOf(typeof(Array)))
																{
																	int count = ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptor.GetChildTypeDescriptors()).Count;
																	try
																	{
																		ULS.SendTraceTag(1667315575u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing Array Type '" + typeDescriptor.TypeName + "'. ");
																		return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[1] { count }, null);
																	}
																	catch (TargetInvocationException ex)
																	{
																		ULS.SendTraceTag(1667315576u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + type.AssemblyQualifiedName);
																		Exception ex2 = ex;
																		int num = 1;
																		while (ex2 != null)
																		{
																			ULS.SendTraceTag(1667315577u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
																			ULS.SendTraceTag(1667315578u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
																			ex2 = ex2.InnerException;
																			num++;
																		}
																		throw ex.InnerException;
																	}
																}
																if (typeof(IDictionary).IsAssignableFrom(type))
																{
																	ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(int) });
																	object obj = null;
																	obj = ((!(constructor != null)) ? Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null) : constructor.Invoke(new object[1] { ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptor.GetChildTypeDescriptors()).Count }));
																	DynamicType val = (DynamicType)((obj is DynamicType) ? obj : null);
																	if (val != null)
																	{
																		val.Name = typeDescriptor.LobName;
																	}
																	IDictionary dictionary = (IDictionary)obj;
																	{
																		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptor.GetChildTypeDescriptors())
																		{
																			dictionary[item.LobName] = null;
																		}
																		return obj;
																	}
																}
																if (type.Equals(typeof(DataTable)))
																{
																	DataTable dataTable = new DataTable(((IMetadataStruct)typeDescriptor).Name);
																	dataTable.Locale = CultureInfo.InvariantCulture;
																	return dataTable;
																}
																if (type.Equals(typeof(DataRow)))
																{
																	DataTable dataTable2 = new DataTable();
																	dataTable2.Locale = CultureInfo.InvariantCulture;
																	return dataTable2.NewRow();
																}
																if (type.Equals(typeof(DataRowCollection)))
																{
																	DataTable dataTable3 = new DataTable();
																	dataTable3.Locale = CultureInfo.InvariantCulture;
																	ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
																	if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count == 1)
																	{
																		Type dotNetType = GetDotNetType(((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0]);
																		if (dotNetType == typeof(DataRow))
																		{
																			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0].GetChildTypeDescriptors())
																			{
																				dataTable3.Columns.Add(item2.LobName, GetDotNetType(item2));
																			}
																		}
																	}
																	return dataTable3.Rows;
																}
																if (type.Equals(typeof(DataTableCollection)))
																{
																	DataSet dataSet = new DataSet();
																	dataSet.Locale = CultureInfo.InvariantCulture;
																	return dataSet.Tables;
																}
																try
																{
																	ULS.SendTraceTag(1667315760u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing Type '" + typeDescriptor.TypeName + "'. ");
																	object obj2 = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
																	if (obj2 == null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
																	{
																		Type type2 = type.GetGenericArguments()[0];
																		obj2 = Activator.CreateInstance(type2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
																	}
																	return obj2;
																}
																catch (TargetInvocationException ex3)
																{
																	ULS.SendTraceTag(1667315761u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + type.AssemblyQualifiedName);
																	Exception ex4 = ex3;
																	int num2 = 1;
																	while (ex4 != null)
																	{
																		ULS.SendTraceTag(1667315762u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
																		ULS.SendTraceTag(1667315763u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
																		ex4 = ex4.InnerException;
																		num2++;
																	}
																	throw ex3.InnerException;
																}
															}

															internal static object GetPrimitiveDefault(Type t)
															{
																string fullName = t.FullName;
																if (primitiveDefaults.TryGetValue(fullName, out var value))
																{
																	return value;
																}
																return null;
															}

															private void TestRefSet(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceTD)
															{
																object obj = null;
																DotNetTypeReflector dotNetTypeReflector = new DotNetTypeReflector();
																dotNetTypeReflector.Set(typeDescriptor, instanceTD, ref obj, "aaa");
																if (!obj.Equals("aaa"))
																{
																	throw new Exception(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_cs4"));
																}
															}

															private static void ValidateSafeTypes(Type type)
															{
																if (type == null)
																{
																	throw new ArgumentNullException("type");
																}
																if (allowedDataTypesList == null)
																{
																	ULS.SendTraceTag(2476225u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "AllowedBDCDataTypes property is not set. Skipping this function.");
																	return;
																}
																string assemblyName = type.Assembly.GetName().Name;
																ULS.SendTraceTag(2476226u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In ValidateSafeTypes. assemblyName is {0}", assemblyName);
																bool flag = allowedDataTypesList.Any((string s) => assemblyName.Equals(s, StringComparison.OrdinalIgnoreCase));
																ULS.SendTraceTag(2476227u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In ValidateSafeTypes. isWhitelisted is {0}", flag);
																if (!flag)
																{
																	ULS.SendTraceTag(2476228u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, type.Name + " is not allowed");
																	throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("TypeDescriptorParser_TypeBlocked"), new object[1] { type.Name }));
																}
																ULS.SendTraceTag(2476229u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, type.Name + " is allowed");
															}
														}
