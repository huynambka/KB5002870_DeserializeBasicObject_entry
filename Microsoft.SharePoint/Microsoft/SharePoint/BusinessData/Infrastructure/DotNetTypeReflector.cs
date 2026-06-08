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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003601 RID: 13825
	internal class DotNetTypeReflector : MarshalByRefObject, ITypeReflector
	{
		// Token: 0x0602027E RID: 131710 RVA: 0x00B21DDC File Offset: 0x00B1FFDC
		static DotNetTypeReflector()
		{
			lock (DotNetTypeReflector.typeHash)
			{
				DotNetTypeReflector.typeHash["System.Boolean"] = typeof(bool);
				DotNetTypeReflector.typeHash["System.Byte"] = typeof(byte);
				DotNetTypeReflector.typeHash["System.DateTime"] = typeof(DateTime);
				DotNetTypeReflector.typeHash["System.Decimal"] = typeof(decimal);
				DotNetTypeReflector.typeHash["System.Double"] = typeof(double);
				DotNetTypeReflector.typeHash["System.Int16"] = typeof(short);
				DotNetTypeReflector.typeHash["System.Int32"] = typeof(int);
				DotNetTypeReflector.typeHash["System.Int64"] = typeof(long);
				DotNetTypeReflector.typeHash["System.Guid"] = typeof(Guid);
				DotNetTypeReflector.typeHash["System.SByte"] = typeof(sbyte);
				DotNetTypeReflector.typeHash["System.Single"] = typeof(float);
				DotNetTypeReflector.typeHash["System.String"] = typeof(string);
				DotNetTypeReflector.typeHash["System.TimeSpan"] = typeof(TimeSpan);
				DotNetTypeReflector.typeHash["System.UInt16"] = typeof(ushort);
				DotNetTypeReflector.typeHash["System.UInt32"] = typeof(uint);
				DotNetTypeReflector.typeHash["System.UInt64"] = typeof(ulong);
				DotNetTypeReflector.typeHash["System.Char"] = typeof(char);
				DotNetTypeReflector.typeHash["System.Uri"] = typeof(Uri);
				DotNetTypeReflector.primitiveDefaults["System.Int16"] = short.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Int32"] = int.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Int64"] = long.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.UInt16"] = ushort.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.UInt32"] = uint.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.UInt64"] = ulong.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.SByte"] = sbyte.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Byte"] = byte.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Boolean"] = bool.Parse("false");
				DotNetTypeReflector.primitiveDefaults["System.Char"] = char.Parse("0");
				DotNetTypeReflector.primitiveDefaults["System.DateTime"] = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				DotNetTypeReflector.primitiveDefaults["System.Decimal"] = decimal.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Double"] = double.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.Single"] = float.Parse("0", NumberFormatInfo.InvariantInfo);
				DotNetTypeReflector.primitiveDefaults["System.TimeSpan"] = TimeSpan.Parse("0");
				DotNetTypeReflector.primitiveDefaults["System.Guid"] = Guid.Empty;
				int num = 0;
				while ((long)num < 20L)
				{
					DotNetTypeReflector.logStringDebugPadding += "   ";
					num++;
				}
			}
			string text = (string)SPFarm.Local.Properties["BCSAllowedDataTypes"];
			if (text != null && !string.IsNullOrEmpty(text.Trim()))
			{
				text = text.ToUpper();
				char[] array = new char[] { ';' };
				string[] array2 = text.Split(array, StringSplitOptions.RemoveEmptyEntries);
				DotNetTypeReflector.allowedDataTypesList = new List<string>(array2);
			}
		}

		// Token: 0x0602027F RID: 131711 RVA: 0x00B222A8 File Offset: 0x00B204A8
		protected DotNetTypeReflector()
		{
		}

		// Token: 0x1700A4D3 RID: 42195
		// (get) Token: 0x06020280 RID: 131712 RVA: 0x00B222B0 File Offset: 0x00B204B0
		public static ITypeReflector Instance
		{
			get
			{
				if (DotNetTypeReflector.instance == null)
				{
					lock (DotNetTypeReflector.sync)
					{
						if (DotNetTypeReflector.instance == null)
						{
							DotNetTypeReflector.instance = new DotNetTypeReflector();
						}
					}
				}
				return DotNetTypeReflector.instance;
			}
		}

		// Token: 0x06020281 RID: 131713 RVA: 0x00B22308 File Offset: 0x00B20508
		public virtual object Instantiate(ITypeDescriptor typeDescriptor)
		{
			if (typeDescriptor == null)
			{
				throw new ArgumentNullException("typeDescriptor");
			}
			Type dotNetType = this.GetDotNetType(typeDescriptor);
			return this.InstantiateType(dotNetType, typeDescriptor);
		}

		// Token: 0x06020282 RID: 131714 RVA: 0x00B22334 File Offset: 0x00B20534
		public virtual object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size)
		{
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
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[] { collectionTypeDescriptor.Name, collectionTypeDescriptor.Id }), "collectionTypeDescriptor");
			}
			Type dotNetType = this.GetDotNetType(collectionTypeDescriptor);
			object obj = null;
			try
			{
				ULS.SendTraceTag(1667315511U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[] { "Constructing Collection Type '", collectionTypeDescriptor.TypeName, "' of size '", size, "'. " }));
				if (dotNetType.GetConstructor(new Type[] { typeof(int) }) != null)
				{
					obj = Activator.CreateInstance(dotNetType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[] { size }, null);
				}
				else
				{
					obj = Activator.CreateInstance(dotNetType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
				}
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(1667315512U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + dotNetType.AssemblyQualifiedName);
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(1667315513U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
					ULS.SendTraceTag(1667315553U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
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
						MethodBase methodBase = method;
						object obj2 = obj;
						object[] array = new object[1];
						methodBase.Invoke(obj2, array);
					}
					return obj;
				}
				catch (TargetInvocationException ex3)
				{
					ULS.SendTraceTag(1667315554U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while trying to invoke the .Add method on something that should be a collection: ");
					Exception ex4 = ex3;
					int num2 = 1;
					while (ex4 != null)
					{
						ULS.SendTraceTag(1667315555U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
						ULS.SendTraceTag(1667315556U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
						ex4 = ex4.InnerException;
						num2++;
					}
					throw ex3.InnerException;
				}
			}
			if (!dotNetType.IsSubclassOf(typeof(Array)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotIList"), new object[] { collectionTypeDescriptor.Name, collectionTypeDescriptor.Id, collectionTypeDescriptor.TypeName }), collectionTypeDescriptor, "IsCollection", ExceptionHelper.Instance);
			}
			return obj;
		}

		// Token: 0x06020283 RID: 131715 RVA: 0x00B22650 File Offset: 0x00B20850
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
			ULS.SendTraceTag(1667315557U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Instantiating  Type '" + typeDescriptor.TypeName + "'.");
			object obj = this.Instantiate(typeDescriptor, methodInstance, 0U);
			ULS.SendTraceTag(1667315558U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completely instantiated Type '" + typeDescriptor.TypeName + "'.");
			return obj;
		}

		// Token: 0x06020284 RID: 131716 RVA: 0x00B226D0 File Offset: 0x00B208D0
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
			ITypeDescriptor typeDescriptor2 = null;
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
				return this.GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor);
			}
			else
			{
				if (typeDescriptor.IsRoot())
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_cs0"), "typeDescriptor");
				}
				if (instance == null)
				{
					throw new ArgumentNullException("instance");
				}
				object obj = this.ExtractSubInstance(typeDescriptor2, instanceRootTypeDescriptor, instance);
				return this.GetValueFromInstanceUsingChildTypeDescriptor(obj, typeDescriptor);
			}
		}

		// Token: 0x06020285 RID: 131717 RVA: 0x00B22790 File Offset: 0x00B20990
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
			ITypeDescriptor typeDescriptor2 = null;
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
				this.SetValueOnInstanceUsingChildTypeDescriptor(instance, value, typeDescriptor);
				return;
			}
			else
			{
				if (typeDescriptor.IsRoot())
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_cs1"), "typeDescriptor");
				}
				if (instance == null)
				{
					throw new ArgumentNullException("instance");
				}
				object obj = this.ExtractSubInstance(typeDescriptor2, instanceRootTypeDescriptor, instance);
				this.SetValueOnInstanceUsingChildTypeDescriptor(obj, value, typeDescriptor);
				return;
			}
		}

		// Token: 0x06020286 RID: 131718 RVA: 0x00B22898 File Offset: 0x00B20A98
		public virtual Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
		{
			if (string.IsNullOrEmpty(abstractTypeName))
			{
				throw new ArgumentNullException("abstractTypeName");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			Type type = null;
			ULS.SendTraceTag(2476192U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Abstract type name is {0}", new object[] { abstractTypeName });
			if (!DotNetTypeReflector.typeHash.TryGetValue(abstractTypeName, out type))
			{
				bool flag = abstractTypeName.IndexOf('`') > 0;
				if (flag)
				{
					string proxyAssemblyName = null;
					string text = string.Format(CultureInfo.InvariantCulture, ",[ ]*{0}[ ]*[\\]]", new object[] { Regex.Escape(lobSystemStruct.Name) });
					ULS.SendTraceTag(2476193U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "searchString is {0}", new object[] { text });
					ResolveEventHandler resolveEventHandler = null;
					bool flag2 = !abstractTypeName.EndsWith("]", StringComparison.Ordinal);
					string text2;
					if (flag2)
					{
						text2 = string.Format(CultureInfo.InvariantCulture, "{0}]", new object[] { abstractTypeName });
					}
					else
					{
						text2 = abstractTypeName;
					}
					ULS.SendTraceTag(2476194U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "regexSearchTypeName is {0}", new object[] { text2 });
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
							ULS.SendTraceTag(1667315559U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Caught MetadataObjectNotFoundException in DotNetTypeReflector ...");
							ULS.SendTraceTag(1667315560U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
							if (typeof(ILobSystemStruct).IsAssignableFrom(ex.MetadataObjectType))
							{
								throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceTypeReflector_cs1"), new object[] { abstractTypeName }), ex);
							}
							throw;
						}
						int threadId = Thread.CurrentThread.ManagedThreadId;
						resolveEventHandler = delegate(object source, ResolveEventArgs args)
						{
							if (Thread.CurrentThread.ManagedThreadId == threadId && args.Name == proxyAssemblyName)
							{
								return asm;
							}
							return null;
						};
						text3 = Regex.Replace(text2, text, string.Format(CultureInfo.InvariantCulture, ", {0}]", new object[] { proxyAssemblyName }));
						if (flag2 && text3.EndsWith("]", StringComparison.Ordinal))
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
						ULS.SendTraceTag(1718171251U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Fixed TypeName from '{0}' to '{1}'", new object[] { abstractTypeName, text3 });
					}
					else
					{
						text3 = abstractTypeName;
						ULS.SendTraceTag(1718171252U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "The TypeName doesn't need fixup: '{0}'", new object[] { abstractTypeName });
					}
					try
					{
						try
						{
							if (resolveEventHandler != null)
							{
								AppDomain.CurrentDomain.AssemblyResolve += resolveEventHandler;
							}
							type = Type.GetType(text3, true);
							ULS.SendTraceTag(2476195U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "fixedTypeName is {0}", new object[] { text3 });
						}
						catch (ArgumentException)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[] { abstractTypeName }));
						}
						return type;
					}
					finally
					{
						if (resolveEventHandler != null)
						{
							AppDomain.CurrentDomain.AssemblyResolve -= resolveEventHandler;
						}
					}
				}
				IList<string> list = Util.Split(',', abstractTypeName);
				if (list.Count == 2)
				{
					bool flag3 = false;
					string text4 = list[1].Trim().Replace(",,", ",");
					string text5 = list[0].Trim();
					string text6 = "";
					if (abstractTypeName.StartsWith("System.Nullable", StringComparison.OrdinalIgnoreCase))
					{
						flag3 = true;
						string[] array = text5.Split(new char[] { '[' }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length == 2)
						{
							text6 = array[0].Trim();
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
						if (!flag3)
						{
							type = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(text5, true);
						}
						else
						{
							type = Type.GetType(text6, true).MakeGenericType(new Type[] { ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(text5, true) });
						}
						return type;
					}
					catch (MetadataObjectNotFoundException ex2)
					{
						ULS.SendTraceTag(1718171253U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Caught MetadataObjectNotFoundException in DotNetTypeReflector ...");
						ULS.SendTraceTag(1718171254U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
						if (typeof(ILobSystemStruct).IsAssignableFrom(ex2.MetadataObjectType))
						{
							throw new TypeLoadException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WebServiceTypeReflector_cs1"), new object[] { abstractTypeName }), ex2);
						}
						throw;
					}
				}
				ULS.SendTraceTag(2476224U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In base case system types condition");
				if (abstractTypeName.Length <= 15)
				{
					DotNetTypeReflector.typeHash.TryGetValue(abstractTypeName, out type);
				}
				if (type == null)
				{
					try
					{
						type = Type.GetType(abstractTypeName);
						if (type == null && list.Count == 1)
						{
							type = typeof(ITypeReflector).Assembly.GetType(abstractTypeName, true);
						}
						if (type == null)
						{
							type = Type.GetType(abstractTypeName, true);
						}
						DotNetTypeReflector.ValidateSafeTypes(type);
					}
					catch (ArgumentException)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InvalidTypeName"), new object[] { abstractTypeName }));
					}
				}
			}
			return type;
		}

		// Token: 0x06020287 RID: 131719 RVA: 0x00B22E74 File Offset: 0x00B21074
		public virtual Type GetDotNetType(ITypeDescriptor typeDescriptor)
		{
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
				type = this.ResolveDotNetType(typeDescriptor.TypeName, typeDescriptor.GetParameter().GetMethod().GetDataClass()
					.GetLobSystem());
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoadDetailed"), new object[]
				{
					typeDescriptor.TypeName,
					typeDescriptor.GetParameter().Name,
					typeDescriptor.GetParameter().GetMethod().Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace
				}), ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFoundDetailed"), new object[]
				{
					typeDescriptor.TypeName,
					typeDescriptor.GetParameter().Name,
					typeDescriptor.GetParameter().GetMethod().Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace
				}), ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoadDetailed"), new object[]
				{
					typeDescriptor.TypeName,
					typeDescriptor.GetParameter().Name,
					typeDescriptor.GetParameter().GetMethod().Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace
				}), ex3);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataObjectException(null, ex4, typeDescriptor, "TypeName", ExceptionHelper.Instance);
			}
			if (typeDescriptorInternal != null)
			{
				typeDescriptorInternal.ResolvedType = type;
			}
			return type;
		}

		// Token: 0x06020288 RID: 131720 RVA: 0x00B230CC File Offset: 0x00B212CC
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
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[] { typeDescriptor.Name, typeDescriptor.Id }), "typeDescriptor");
			}
			object obj;
			if (typeDescriptor.TryGetDefaultValue(methodInstance, out obj))
			{
				ULS.SendTraceTag(1667315561U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Found default value '" + obj + "'; returning that instead of instantiating. ");
				return obj;
			}
			return this.Instantiate(typeDescriptor, size);
		}

		// Token: 0x06020289 RID: 131721 RVA: 0x00B23194 File Offset: 0x00B21394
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
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[] { typeDescriptor.Name, typeDescriptor.Id }), "instanceRootCollectionTypeDescriptor");
			}
			ITypeDescriptor parentTypeDescriptor = typeDescriptor.GetParentTypeDescriptor();
			if (parentTypeDescriptor != null && parentTypeDescriptor.Id == instanceRootCollectionTypeDescriptor.Id)
			{
				typeDescriptor = parentTypeDescriptor;
			}
			IList list = this.Get(typeDescriptor, instanceRootCollectionTypeDescriptor, instance) as IList;
			if (list != null)
			{
				return list[index];
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[] { instance.GetType().FullName }), "instance");
		}

		// Token: 0x0602028A RID: 131722 RVA: 0x00B2329C File Offset: 0x00B2149C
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
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[] { typeDescriptor.Name, typeDescriptor.Id }), "instanceRootCollectionTypeDescriptor");
			}
			IList list = instance as IList;
			if (list != null)
			{
				list[index] = value;
				return;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[] { (instance != null) ? instance.GetType().FullName : "null" }), "instance");
		}

		// Token: 0x0602028B RID: 131723 RVA: 0x00B2338C File Offset: 0x00B2158C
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
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotACollection"), new object[] { collectionTypeDescriptor.Name, collectionTypeDescriptor.Id }), "collectionTypeDescriptor");
			}
			Type dotNetType = collectionTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(collectionTypeDescriptor);
			IList list = instance as IList;
			if (dotNetType.IsAssignableFrom(instance.GetType()) && list != null)
			{
				return list.Count;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[] { instance.GetType().FullName }), "instance");
		}

		// Token: 0x0602028C RID: 131724 RVA: 0x00B2346C File Offset: 0x00B2166C
		protected object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance, uint level)
		{
			if (level > 20U)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NestDepth"), new object[]
				{
					typeDescriptor.Name,
					typeDescriptor.Id,
					typeDescriptor.GetParameter().Name,
					typeDescriptor.GetParameter().Id
				}), typeDescriptor, "ParentTypeDescriptorId", ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(1667315562U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[]
			{
				DotNetTypeReflector.logStringDebugPadding.Substring(0, (int)(level * 3U)),
				"Recursively instantiating Type '",
				typeDescriptor.TypeName,
				"' at a nest level of '",
				level,
				"'."
			}));
			object obj;
			if (typeDescriptor.TryGetDefaultValue(methodInstance, out obj))
			{
				ULS.SendTraceTag(1667315563U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[]
				{
					DotNetTypeReflector.logStringDebugPadding.Substring(0, (int)(level * 3U)),
					"Found default value '",
					obj,
					"'; returning that instead of instantiating at a nest level of '",
					level,
					"'. "
				}));
				return obj;
			}
			if (typeDescriptor.IsLeaf())
			{
				Type dotNetType = this.GetDotNetType(typeDescriptor);
				if (DotNetTypeReflector.primitiveDefaults.ContainsKey(dotNetType.FullName))
				{
					return DotNetTypeReflector.primitiveDefaults[dotNetType.FullName];
				}
				if (dotNetType.IsEnum || dotNetType.IsValueType)
				{
					return Activator.CreateInstance(dotNetType);
				}
				ULS.SendTraceTag(1667315564U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[]
				{
					DotNetTypeReflector.logStringDebugPadding.Substring(0, (int)(level * 3U)),
					"Found primitive default value '",
					obj,
					"'; returning that instead of instantiating at a nest level of '",
					level,
					"'. "
				}));
				return null;
			}
			else
			{
				Type dotNetType2 = this.GetDotNetType(typeDescriptor);
				object obj2 = null;
				try
				{
					obj2 = this.InstantiateType(dotNetType2, typeDescriptor);
				}
				catch (MethodAccessException ex)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDConstructor"), new object[] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), ex, typeDescriptor, "TypeName", ExceptionHelper.Instance);
				}
				catch (MissingMethodException ex2)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDConstructorParameterless"), new object[] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), ex2, typeDescriptor, "TypeName", ExceptionHelper.Instance);
				}
				catch (MemberAccessException ex3)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_TDTypeNotInstantiated"), new object[] { typeDescriptor.TypeName, typeDescriptor.Name, typeDescriptor.Id }), ex3, typeDescriptor, "TypeName", ExceptionHelper.Instance);
				}
				catch (NotSupportedException ex4)
				{
					throw new InvalidMetadataObjectException(null, ex4, typeDescriptor, "TypeName", ExceptionHelper.Instance);
				}
				catch (ArgumentException ex5)
				{
					throw new InvalidMetadataObjectException(null, ex5, typeDescriptor, "TypeName", ExceptionHelper.Instance);
				}
				if (obj2 == null)
				{
					return null;
				}
				ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
				int num = 0;
				foreach (ITypeDescriptor typeDescriptor2 in childTypeDescriptors)
				{
					object obj3 = this.Instantiate(typeDescriptor2, methodInstance, level + 1U);
					if (typeDescriptor.IsCollection)
					{
						ULS.SendTraceTag(1667315565U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new string[]
						{
							DotNetTypeReflector.logStringDebugPadding.Substring(0, (int)(level * 3U)),
							"Setting index zero of collection field '",
							typeDescriptor2.LobName,
							"', on Type  '",
							typeDescriptor.TypeName,
							"'. The type of the field is '",
							typeDescriptor2.TypeName,
							"'. "
						}));
						if (dotNetType2.IsSubclassOf(typeof(Array)))
						{
							((Array)obj2).SetValue(obj3, num);
						}
						else
						{
							if (typeof(IList).IsAssignableFrom(dotNetType2))
							{
								MethodInfo method = dotNetType2.GetMethod("Add");
								try
								{
									method.Invoke(obj2, new object[] { obj3 });
									goto IL_0592;
								}
								catch (TargetInvocationException ex6)
								{
									ULS.SendTraceTag(1667315566U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while trying to invoke the .Add method on something that should be a collection: ");
									Exception ex7 = ex6;
									int num2 = 1;
									while (ex7 != null)
									{
										ULS.SendTraceTag(1667315567U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
										ULS.SendTraceTag(1667315568U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.ToString());
										ex7 = ex7.InnerException;
										num2++;
									}
									throw ex6.InnerException;
								}
							}
							if (typeof(DataRowCollection) == dotNetType2)
							{
								DataRowCollection dataRowCollection = obj2 as DataRowCollection;
								DataRow dataRow = obj3 as DataRow;
								dataRowCollection.Add(dataRow.ItemArray);
							}
							else
							{
								if (!(typeof(DataTableCollection) == dotNetType2))
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotIList"), new object[] { typeDescriptor.Name, typeDescriptor.Id, typeDescriptor.TypeName }), typeDescriptor, "IsCollection", ExceptionHelper.Instance);
								}
								DataTableCollection dataTableCollection = obj2 as DataTableCollection;
								DataTable dataTable = obj3 as DataTable;
								dataTableCollection.Add(dataTable);
							}
						}
						IL_0592:
						num++;
					}
					else
					{
						ULS.SendTraceTag(1667315569U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new string[]
						{
							DotNetTypeReflector.logStringDebugPadding.Substring(0, (int)(level * 3U)),
							"Setting field '",
							typeDescriptor2.LobName,
							"', on Type  '",
							typeDescriptor.TypeName,
							"'. The type of the field is '",
							typeDescriptor2.TypeName,
							"'. "
						}));
						this.SetValueOnInstanceUsingChildTypeDescriptor(obj2, obj3, typeDescriptor2);
					}
				}
				return obj2;
			}
		}

		// Token: 0x0602028D RID: 131725 RVA: 0x00B23B60 File Offset: 0x00B21D60
		protected object ExtractSubInstance(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
		{
			Stack<ITypeDescriptor> stack = new Stack<ITypeDescriptor>();
			ITypeDescriptor typeDescriptor2 = typeDescriptor;
			int num = 0;
			while (typeDescriptor2.Id != instanceRootTypeDescriptor.Id)
			{
				if ((long)num > 20L || typeDescriptor2.IsRoot())
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NotOnRootPath"), new object[] { typeDescriptor2.Name, typeDescriptor2.Id, instanceRootTypeDescriptor.Name, instanceRootTypeDescriptor.Id }), "typeDescriptor");
				}
				if (typeDescriptor2.IsCollection)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_OnCollectionPath"), new object[] { typeDescriptor2.Name, typeDescriptor2.Id, instanceRootTypeDescriptor.Name, instanceRootTypeDescriptor.Id }), "typeDescriptor");
				}
				stack.Push(typeDescriptor2);
				typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor();
				num++;
			}
			if (instance == null)
			{
				return null;
			}
			object obj = null;
			while (stack.Count > 0)
			{
				ITypeDescriptor typeDescriptor3 = stack.Pop();
				obj = this.GetValueFromInstanceUsingChildTypeDescriptor(instance, typeDescriptor3);
				if (stack.Count > 0 && obj == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NullSubInstance"), new object[] { typeDescriptor3.Name, typeDescriptor3.Id, typeDescriptor.Name, typeDescriptor.Id }), "instance");
				}
				instance = obj;
			}
			return obj;
		}

		// Token: 0x0602028E RID: 131726 RVA: 0x00B23D14 File Offset: 0x00B21F14
		protected virtual void SetValueOnInstanceUsingChildTypeDescriptor(object instance, object value, ITypeDescriptor typeDescriptor)
		{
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
			IDictionary dictionary = instance as IDictionary;
			if (dictionary != null)
			{
				if (Util.AreTypesIncompatible(typeDescriptor, value, this))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), new object[]
					{
						typeDescriptor.Name,
						(value == null) ? "<null>" : value.GetType().FullName,
						typeDescriptor.TypeName,
						typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor).FullName,
						typeDescriptor.GetParameter().Name,
						typeDescriptor.GetParameter().GetMethod(),
						typeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Namespace,
						typeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Name
					}));
				}
				dictionary[typeDescriptor.LobName] = value;
				return;
			}
			else
			{
				if (!(instance is ICollection))
				{
					ULS.SendTraceTag(1667315571U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
					{
						"Setting Field '",
						typeDescriptor.LobName,
						"' of Type '",
						typeDescriptor.TypeName,
						"' on Object of Type '",
						instance.GetType().FullName,
						"'. "
					}));
					IFieldAccessor fieldAccessor = instance as IFieldAccessor;
					DataRow dataRow = ((fieldAccessor == null) ? (instance as DataRow) : null);
					if (fieldAccessor != null)
					{
						try
						{
							fieldAccessor.SetFieldValue(typeDescriptor.LobName, value);
							return;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1651126899U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Bad implemenation of IFieldAccessor in Type '{0}'", new object[] { instance.GetType().FullName });
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfIFieldAccessor"), new object[]
							{
								typeDescriptor.LobName,
								typeDescriptor.Name,
								typeDescriptor.Id,
								typeDescriptor.GetParameter().Name,
								typeDescriptor.GetParameter().GetMethod().Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Namespace,
								instance.GetType().FullName,
								typeof(IFieldAccessor).FullName
							}), ex);
						}
					}
					if (dataRow != null)
					{
						DataTable table = dataRow.Table;
						DataColumn dataColumn;
						if (!table.Columns.Contains(typeDescriptor.LobName))
						{
							dataColumn = new DataColumn(typeDescriptor.LobName, this.GetDotNetType(typeDescriptor));
							table.Columns.Add(dataColumn);
						}
						dataColumn = table.Columns[typeDescriptor.LobName];
						dataRow[dataColumn] = value ?? DBNull.Value;
						return;
					}
					DataSet dataSet = instance as DataSet;
					DataTable dataTable = ((dataSet == null) ? (instance as DataTable) : null);
					if (dataSet != null)
					{
						DataTableCollection dataTableCollection = value as DataTableCollection;
						if (dataTableCollection != null)
						{
							DataTable[] array = new DataTable[dataTableCollection.Count];
							dataTableCollection.CopyTo(array, 0);
							foreach (DataTable dataTable2 in array)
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
					else if (dataTable != null)
					{
						DataRowCollection dataRowCollection = value as DataRowCollection;
						if (dataRowCollection != null)
						{
							if (dataTable.Columns.Count == 0 && dataRowCollection.Count > 0)
							{
								foreach (object obj in dataRowCollection[0].Table.Columns)
								{
									DataColumn dataColumn2 = (DataColumn)obj;
									dataTable.Columns.Add(dataColumn2.ColumnName, dataColumn2.DataType);
								}
							}
							foreach (object obj2 in dataRowCollection)
							{
								DataRow dataRow2 = (DataRow)obj2;
								dataTable.ImportRow(dataRow2);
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
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch"), new object[]
						{
							typeDescriptor.LobName,
							typeDescriptor.Name,
							typeDescriptor.Id,
							typeDescriptor.GetParameter().Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}), ex2, typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					if (memberInfo == null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch2"), new object[]
						{
							typeDescriptor.LobName,
							typeDescriptor.Name,
							typeDescriptor.Id,
							typeDescriptor.GetParameter().Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}), typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					try
					{
						Util.SetReflectedValue(memberInfo, instance, typeDescriptor, value);
					}
					catch (ArgumentException ex3)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NoSetter"), new object[] { typeDescriptor.LobName, typeDescriptor.Name, typeDescriptor.Id }), ex3, typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					return;
				}
				ULS.SendTraceTag(1667315570U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
				{
					"Setting Field '",
					typeDescriptor.LobName,
					"' of Type '",
					typeDescriptor.TypeName,
					"' on 1st element of Collection of Type '",
					instance.GetType().FullName,
					"'. "
				}));
				IList list = instance as IList;
				if (list == null)
				{
					DataTableCollection dataTableCollection2 = instance as DataTableCollection;
					DataRowCollection dataRowCollection2 = ((dataTableCollection2 == null) ? (instance as DataRowCollection) : null);
					if (dataTableCollection2 != null)
					{
						DataTable dataTable3 = value as DataTable;
						if (dataTable3 != null)
						{
							dataTableCollection2.Add(dataTable3);
							return;
						}
					}
					else if (dataRowCollection2 != null)
					{
						DataRow dataRow3 = value as DataRow;
						if (dataRow3 != null)
						{
							dataRowCollection2.Add(dataRow3.ItemArray);
							return;
						}
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_InstanceNotIList"), new object[] { instance.GetType().FullName }), "instance");
				}
				if (Util.AreTypesIncompatible(typeDescriptor, value, this))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), new object[]
					{
						typeDescriptor.Name,
						(value == null) ? "<null>" : value.GetType().FullName,
						typeDescriptor.TypeName,
						typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor).FullName,
						typeDescriptor.GetParameter().Name,
						typeDescriptor.GetParameter().GetMethod(),
						typeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Namespace,
						typeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Name
					}));
				}
				ITypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
				if (typeDescriptor2 != null && !typeDescriptor2.IsCollection)
				{
					int num = 0;
					foreach (ITypeDescriptor typeDescriptor3 in typeDescriptor2.GetChildTypeDescriptors())
					{
						if (list.Count <= num)
						{
							Type dotNetType = this.GetDotNetType(typeDescriptor3);
							object obj3;
							if (dotNetType.IsValueType)
							{
								ValueType valueType;
								if (DotNetTypeReflector.primitiveDefaults.TryGetValue(dotNetType.FullName, out valueType))
								{
									obj3 = valueType;
								}
								else
								{
									obj3 = Activator.CreateInstance(dotNetType);
								}
							}
							else
							{
								obj3 = null;
							}
							list.Add(obj3);
						}
						if (typeDescriptor3.Id == typeDescriptor.Id)
						{
							break;
						}
						num++;
					}
					list[num] = value;
					return;
				}
				if (list.Count > 0)
				{
					list[0] = value;
					return;
				}
				list.Add(value);
				return;
			}
		}

		// Token: 0x0602028F RID: 131727 RVA: 0x00B24684 File Offset: 0x00B22884
		protected virtual object GetValueFromInstanceUsingChildTypeDescriptor(object instance, ITypeDescriptor typeDescriptor)
		{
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
				ITypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
				if (typeDescriptor2 != null && !typeDescriptor2.IsCollection)
				{
					int num = 0;
					foreach (ITypeDescriptor typeDescriptor3 in typeDescriptor.GetParentTypeDescriptor().GetChildTypeDescriptors())
					{
						if (typeDescriptor3.Id == typeDescriptor.Id)
						{
							break;
						}
						num++;
					}
					ULS.SendTraceTag(1667315572U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new object[]
					{
						"Extracting Field '",
						typeDescriptor.LobName,
						"' of Type '",
						typeDescriptor.TypeName,
						"' from ",
						num,
						"th element of Collection of Type '",
						instance.GetType().FullName,
						"'. "
					}));
					if (list.Count <= num)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_ColectionIndexOutOfBounds"), new object[]
						{
							num,
							typeDescriptor.Name,
							typeDescriptor.Id,
							typeDescriptor.GetParameter().Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}), null, typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					return list[num];
				}
				else
				{
					if (list.Count > 0)
					{
						return list[0];
					}
					return null;
				}
			}
			else if (dictionary != null)
			{
				if (dictionary.Contains(typeDescriptor.LobName))
				{
					return dictionary[typeDescriptor.LobName];
				}
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_DictionaryNoKey"), new object[]
				{
					typeDescriptor.LobName,
					typeDescriptor.Name,
					typeDescriptor.Id,
					typeDescriptor.GetParameter().Name,
					typeDescriptor.GetParameter().GetMethod().Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name,
					typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace
				}), null, typeDescriptor, "Name", ExceptionHelper.Instance);
			}
			else
			{
				if (collection == null)
				{
					ULS.SendTraceTag(1667315574U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
					{
						"Extracting Field '",
						typeDescriptor.LobName,
						"' of Type '",
						typeDescriptor.TypeName,
						"' from Object of Type '",
						instance.GetType().FullName,
						"'. "
					}));
					DataRow dataRow = instance as DataRow;
					if (dataRow != null)
					{
						try
						{
							object obj = dataRow[typeDescriptor.LobName];
							return (obj == DBNull.Value) ? null : obj;
						}
						catch (ArgumentException ex)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_DataRowNoColumn"), new object[]
							{
								typeDescriptor.LobName,
								typeDescriptor.Name,
								typeDescriptor.Id,
								typeDescriptor.GetParameter().Name,
								typeDescriptor.GetParameter().GetMethod().Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Namespace
							}), ex, typeDescriptor, "Name", ExceptionHelper.Instance);
						}
					}
					IFieldAccessor fieldAccessor = instance as IFieldAccessor;
					if (fieldAccessor != null)
					{
						try
						{
							return fieldAccessor.GetFieldValue(typeDescriptor.LobName);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1651126900U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Bad implemenation of IFieldAccessor in Type '{0}'", new object[] { instance.GetType().FullName });
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfIFieldAccessor"), new object[]
							{
								typeDescriptor.LobName,
								typeDescriptor.Name,
								typeDescriptor.Id,
								typeDescriptor.GetParameter().Name,
								typeDescriptor.GetParameter().GetMethod().Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Name,
								typeDescriptor.GetParameter().GetMethod().GetDataClass()
									.Namespace,
								instance.GetType().FullName,
								typeof(IFieldAccessor).FullName
							}), ex2);
						}
					}
					MemberInfo memberInfo = null;
					try
					{
						Type type = this.GetDotNetType(typeDescriptor.GetParentTypeDescriptor());
						if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
						{
							instance = type.InvokeMember("Value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, instance, null);
							type = type.GetGenericArguments()[0];
						}
						memberInfo = Util.ProbeType(type, typeDescriptor, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					}
					catch (AmbiguousMatchException ex3)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch"), new object[]
						{
							typeDescriptor.LobName,
							typeDescriptor.Name,
							typeDescriptor.Id,
							typeDescriptor.GetParameter().Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}), ex3, typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					if (memberInfo == null)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_AmbiguousMatch2"), new object[]
						{
							typeDescriptor.LobName,
							typeDescriptor.Name,
							typeDescriptor.Id,
							typeDescriptor.GetParameter().Name,
							typeDescriptor.GetParameter().GetMethod().Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							typeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace
						}), typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					object obj4;
					try
					{
						object obj2 = null;
						try
						{
							obj2 = Util.GetReflectedValue(memberInfo, instance, typeDescriptor);
						}
						catch (TargetException)
						{
							object obj3 = this.ConvertObjectType(instance, memberInfo.DeclaringType);
							if (obj3 == null)
							{
								throw;
							}
							obj2 = Util.GetReflectedValue(memberInfo, obj3, typeDescriptor);
							ULS.SendTraceTag(550212U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Type mismatch found and worked around by type conversion. Model file needs to be updated with correct type to improve performance. Refer https://msdn.microsoft.com for more details.  TypeInModel={0} ActualType={1}", new object[]
							{
								memberInfo.DeclaringType.ToString(),
								instance.GetType().ToString()
							});
						}
						obj4 = obj2;
					}
					catch (ArgumentException ex4)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DotNetTypeReflector_NoGetter"), new object[] { typeDescriptor.LobName, typeDescriptor.Name, typeDescriptor.Id }), ex4, typeDescriptor, "Name", ExceptionHelper.Instance);
					}
					return obj4;
				}
				ULS.SendTraceTag(1667315573U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
				{
					"Extracting Field '",
					typeDescriptor.LobName,
					"' of Type '",
					typeDescriptor.TypeName,
					"' from 1st element of Collection of Type '",
					instance.GetType().FullName,
					"'. "
				}));
				IEnumerator enumerator2 = collection.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					return enumerator2.Current;
				}
				return null;
			}
		}

		// Token: 0x06020290 RID: 131728 RVA: 0x00B24F38 File Offset: 0x00B23138
		private object ConvertObjectType(object source, Type destinationType)
		{
			object obj = null;
			Attribute customAttribute = Attribute.GetCustomAttribute(source.GetType(), typeof(DataContractAttribute));
			Attribute customAttribute2 = Attribute.GetCustomAttribute(destinationType, typeof(DataContractAttribute));
			if (customAttribute != null && customAttribute2 != null)
			{
				try
				{
					DataContractAttribute dataContractAttribute = (DataContractAttribute)customAttribute2;
					DataContractSerializer dataContractSerializer = new DataContractSerializer(source.GetType(), dataContractAttribute.Name, dataContractAttribute.Namespace);
					DataContractSerializer dataContractSerializer2 = new DataContractSerializer(destinationType);
					using (MemoryStream memoryStream = new MemoryStream())
					{
						dataContractSerializer.WriteObject(memoryStream, source);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						obj = dataContractSerializer2.ReadObject(memoryStream);
					}
				}
				catch (SerializationException)
				{
				}
			}
			return obj;
		}

		// Token: 0x06020291 RID: 131729 RVA: 0x00B24FF4 File Offset: 0x00B231F4
		protected virtual object InstantiateType(Type type, ITypeDescriptor typeDescriptor)
		{
			if (type.IsSubclassOf(typeof(Array)))
			{
				int count = typeDescriptor.GetChildTypeDescriptors().Count;
				try
				{
					ULS.SendTraceTag(1667315575U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing Array Type '" + typeDescriptor.TypeName + "'. ");
					return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[] { count }, null);
				}
				catch (TargetInvocationException ex)
				{
					ULS.SendTraceTag(1667315576U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + type.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						ULS.SendTraceTag(1667315577U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num + ": ");
						ULS.SendTraceTag(1667315578U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
					throw ex.InnerException;
				}
			}
			if (typeof(IDictionary).IsAssignableFrom(type))
			{
				ConstructorInfo constructor = type.GetConstructor(new Type[] { typeof(int) });
				object obj = null;
				if (constructor != null)
				{
					obj = constructor.Invoke(new object[] { typeDescriptor.GetChildTypeDescriptors().Count });
				}
				else
				{
					obj = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
				}
				DynamicType dynamicType = obj as DynamicType;
				if (dynamicType != null)
				{
					dynamicType.Name = typeDescriptor.LobName;
				}
				IDictionary dictionary = (IDictionary)obj;
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptor.GetChildTypeDescriptors())
				{
					dictionary[typeDescriptor2.LobName] = null;
				}
				return obj;
			}
			if (type.Equals(typeof(DataTable)))
			{
				return new DataTable(typeDescriptor.Name)
				{
					Locale = CultureInfo.InvariantCulture
				};
			}
			if (type.Equals(typeof(DataRow)))
			{
				return new DataTable
				{
					Locale = CultureInfo.InvariantCulture
				}.NewRow();
			}
			if (type.Equals(typeof(DataRowCollection)))
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
				if (childTypeDescriptors.Count == 1)
				{
					Type dotNetType = this.GetDotNetType(childTypeDescriptors[0]);
					if (dotNetType == typeof(DataRow))
					{
						foreach (ITypeDescriptor typeDescriptor3 in childTypeDescriptors[0].GetChildTypeDescriptors())
						{
							dataTable.Columns.Add(typeDescriptor3.LobName, this.GetDotNetType(typeDescriptor3));
						}
					}
				}
				return dataTable.Rows;
			}
			if (type.Equals(typeof(DataTableCollection)))
			{
				return new DataSet
				{
					Locale = CultureInfo.InvariantCulture
				}.Tables;
			}
			object obj3;
			try
			{
				ULS.SendTraceTag(1667315760U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Constructing Type '" + typeDescriptor.TypeName + "'. ");
				object obj2 = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
				if (obj2 == null && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					Type type2 = type.GetGenericArguments()[0];
					obj2 = Activator.CreateInstance(type2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[0], null);
				}
				obj3 = obj2;
			}
			catch (TargetInvocationException ex3)
			{
				ULS.SendTraceTag(1667315761U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while instantiating Type: " + type.AssemblyQualifiedName);
				Exception ex4 = ex3;
				int num2 = 1;
				while (ex4 != null)
				{
					ULS.SendTraceTag(1667315762U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception " + num2 + ": ");
					ULS.SendTraceTag(1667315763U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex4.ToString());
					ex4 = ex4.InnerException;
					num2++;
				}
				throw ex3.InnerException;
			}
			return obj3;
		}

		// Token: 0x06020292 RID: 131730 RVA: 0x00B25444 File Offset: 0x00B23644
		internal static object GetPrimitiveDefault(Type t)
		{
			string fullName = t.FullName;
			ValueType valueType;
			if (DotNetTypeReflector.primitiveDefaults.TryGetValue(fullName, out valueType))
			{
				return valueType;
			}
			return null;
		}

		// Token: 0x06020293 RID: 131731 RVA: 0x00B2546C File Offset: 0x00B2366C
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

		// Token: 0x06020294 RID: 131732 RVA: 0x00B254CC File Offset: 0x00B236CC
		private static void ValidateSafeTypes(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (DotNetTypeReflector.allowedDataTypesList == null)
			{
				ULS.SendTraceTag(2476225U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "AllowedBDCDataTypes property is not set. Skipping this function.");
				return;
			}
			string assemblyName = type.Assembly.GetName().Name;
			ULS.SendTraceTag(2476226U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In ValidateSafeTypes. assemblyName is {0}", new object[] { assemblyName });
			bool flag = DotNetTypeReflector.allowedDataTypesList.Any<string>((string s) => assemblyName.Equals(s, StringComparison.OrdinalIgnoreCase));
			ULS.SendTraceTag(2476227U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "In ValidateSafeTypes. isWhitelisted is {0}", new object[] { flag });
			if (!flag)
			{
				ULS.SendTraceTag(2476228U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, type.Name + " is not allowed");
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("TypeDescriptorParser_TypeBlocked"), new object[] { type.Name }));
			}
			ULS.SendTraceTag(2476229U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, type.Name + " is allowed");
		}

		// Token: 0x0401A4B4 RID: 107700
		private const string lobSystemNameRegexFilter = ",[ ]*{0}[ ]*[\\]]";

		// Token: 0x0401A4B5 RID: 107701
		private const string lobSystemNameRegexReplacement = ", {0}]";

		// Token: 0x0401A4B6 RID: 107702
		private static IDictionary<string, ValueType> primitiveDefaults = new Dictionary<string, ValueType>();

		// Token: 0x0401A4B7 RID: 107703
		private static IDictionary<string, Type> typeHash = new Dictionary<string, Type>();

		// Token: 0x0401A4B8 RID: 107704
		private static string logStringDebugPadding = "";

		// Token: 0x0401A4B9 RID: 107705
		private static object sync = new object();

		// Token: 0x0401A4BA RID: 107706
		private static DotNetTypeReflector instance;

		// Token: 0x0401A4BB RID: 107707
		private static List<string> allowedDataTypesList = null;
	}
}
