using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly
{
	// Token: 0x020037A2 RID: 14242
	internal class DotNetAssemblySystemUtility : AbstractSystemUtility, ISystemProxyAssemblyManager
	{
		// Token: 0x06020FB5 RID: 135093 RVA: 0x00B6DAB0 File Offset: 0x00B6BCB0
		public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
		{
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			LobSystemInstanceRuntime.EnsureBdcIsUnPartitioned(lobSystemInstance);
			IEntity entity = methodInstance.GetMethod().GetDataClass() as IEntity;
			INamedPropertyDictionary properties = entity.GetProperties();
			if (properties == null || !properties.ContainsKey("Class"))
			{
				ULS.SendTraceTag(963998009U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Entity {0} does not contain {1} property.", new object[] { entity.Name, "Class" });
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs1"), new object[]
				{
					entity.Name,
					"Class",
					SystemType.DotNetAssembly.ToString()
				}));
			}
			bool flag = true;
			object obj = null;
			DotNetAssemblyConnectionManager dotNetAssemblyConnectionManager = this.Initialize(lobSystemInstance);
			if (lobSystemInstance.CurrentConnection == null && !DotNetAssemblySystemUtility.IsEntityClassTypeInGac(properties["Class"].ToString()))
			{
				ULS.SendTraceTag(963998049U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "CurrentConnection is null, getting the connection from connection manager.");
				obj = dotNetAssemblyConnectionManager.GetConnection();
				ULS.SendTraceTag(963998050U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Got the connection, managing connection in the system utility.");
				flag = false;
			}
			try
			{
				ULS.SendTraceTag(963998051U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Getting the entity class instance from connection manager.");
				object entityObject = dotNetAssemblyConnectionManager.GetEntityObject(entity);
				IContextProperty contextProperty = entityObject as IContextProperty;
				if (contextProperty != null)
				{
					ULS.SendTraceTag(963998052U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Entity class instance inherits from IContextProperty, will set the properties for IContextProperty.");
					contextProperty.MethodInstance = methodInstance;
					contextProperty.LobSystemInstance = lobSystemInstance;
					contextProperty.ExecutionContext = context;
				}
				this.Execute(new object[] { entityObject, methodInstance, args });
			}
			finally
			{
				if (!flag)
				{
					ULS.SendTraceTag(963998053U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing the connection, managing connection in the system utility.");
					dotNetAssemblyConnectionManager.CloseConnection(obj);
				}
			}
		}

		// Token: 0x06020FB6 RID: 135094 RVA: 0x00B6DCAC File Offset: 0x00B6BEAC
		public object Execute(object[] args)
		{
			object obj = args[0];
			IMethodInstance methodInstance = (IMethodInstance)args[1];
			object[] array = (object[])args[2];
			IMethod method = methodInstance.GetMethod();
			string text = ((method.LobName != null) ? method.LobName : method.Name);
			IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
			object[] array2 = null;
			MethodInfo methodInfo = this.FindMethodInfo(obj, methodInstance, text, array, BindingFlags.Instance | BindingFlags.Public, out array2);
			if (methodInfo == null)
			{
				methodInfo = this.FindMethodInfo(obj, methodInstance, text, array, BindingFlags.Static | BindingFlags.Public, out array2);
			}
			if (methodInfo == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs3"), new object[] { text }), methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
			object obj2 = null;
			try
			{
				ULS.SendTraceTag(963998054U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature: {0}", new object[] { this.DumpSignature(methodInstance.GetMethod()) });
				ULS.SendTraceTag(963998055U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values: ");
				string[] array3 = this.DumpParameters(methodInstance.GetMethod(), array2).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text2 in array3)
				{
					ULS.SendTraceTag(963998056U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text2);
				}
				obj2 = methodInfo.Invoke(obj, array2);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(963998057U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while executing method.");
				Exception ex2 = ex;
				if (ex.InnerException != null)
				{
					Exception ex3 = ex;
					int num = 1;
					while (ex3 != null)
					{
						ULS.SendTraceTag(963998058U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception {0}: {1}", new object[]
						{
							num,
							ex3.ToString()
						});
						ex3 = ex3.InnerException;
						num++;
					}
					ex2 = ex.InnerException;
				}
				if (ex2 is BdcException)
				{
					throw ex2;
				}
				throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs4"), new object[]
				{
					methodInstance.Name,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace,
					text,
					obj,
					ex2.Message
				}), ex2);
			}
			int num2 = 0;
			foreach (IParameter parameter in parameters)
			{
				switch (parameter.Direction)
				{
				case DirectionType.In:
				case DirectionType.Out:
				case DirectionType.InOut:
					array[(int)parameter.OrdinalNumber] = array2[num2++];
					break;
				case DirectionType.Return:
					array[(int)parameter.OrdinalNumber] = obj2;
					break;
				}
			}
			return null;
		}

		// Token: 0x06020FB7 RID: 135095 RVA: 0x00B6DFB8 File Offset: 0x00B6C1B8
		protected virtual DotNetAssemblyConnectionManager Initialize(ILobSystemInstance lobSystemInstance)
		{
			ULS.SendTraceTag(1702113384U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Initialize method called for DotNetAssemblySystemUtility");
			return (DotNetAssemblyConnectionManager)ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
		}

		// Token: 0x06020FB8 RID: 135096 RVA: 0x00B6DFF0 File Offset: 0x00B6C1F0
		private static bool IsEntityClassTypeInGac(string entityTypeName)
		{
			ULS.SendTraceTag(1702113385U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Determining if the type '{0}' is in the GAC.", new object[] { entityTypeName });
			DotNetAssemblySystemUtility.rwLock.AcquireReaderLock(300000);
			bool flag = false;
			try
			{
				if (!DotNetAssemblySystemUtility.GacedEntityTypesCache.ContainsKey(entityTypeName))
				{
					LockCookie lockCookie = DotNetAssemblySystemUtility.rwLock.UpgradeToWriterLock(300000);
					try
					{
						Type type = Type.GetType(entityTypeName);
						if (type != null)
						{
							flag = true;
						}
						DotNetAssemblySystemUtility.GacedEntityTypesCache[entityTypeName] = flag;
					}
					finally
					{
						DotNetAssemblySystemUtility.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				DotNetAssemblySystemUtility.rwLock.ReleaseReaderLock();
			}
			ULS.SendTraceTag(1702113386U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Is type '{0}' in the GAC : {1}", new object[] { entityTypeName, flag });
			return flag;
		}

		// Token: 0x06020FB9 RID: 135097 RVA: 0x00B6E0D4 File Offset: 0x00B6C2D4
		private MethodInfo FindMethodInfo(object entityClass, IMethodInstance methodInstance, string methodName, object[] methodSignatureArgs, BindingFlags bindingFlags, out object[] methodArgs)
		{
			methodArgs = null;
			MethodInfo methodInfo = null;
			MemberInfo[] member = entityClass.GetType().GetMember(methodName, bindingFlags);
			IList<Type> list = new List<Type>();
			IList<object> list2 = new List<object>(methodSignatureArgs.Length);
			IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
			int num = 0;
			foreach (IParameter parameter in parameters)
			{
				if (parameter.Direction != DirectionType.Return)
				{
					list2.Add(methodSignatureArgs[num]);
					if (member.Length > 1)
					{
						Type type = parameter.TypeReflector.ResolveDotNetType(parameter.GetRootTypeDescriptor().TypeName, parameter.GetMethod().GetDataClass().GetLobSystem());
						if (parameter.Direction == DirectionType.Out || parameter.Direction == DirectionType.InOut)
						{
							list.Add(type.MakeByRefType());
						}
						else
						{
							list.Add(type);
						}
					}
				}
				num++;
			}
			methodArgs = new object[list2.Count];
			list2.CopyTo(methodArgs, 0);
			if (member.Length > 1)
			{
				Type[] array = new Type[list.Count];
				list.CopyTo(array, 0);
				try
				{
					return entityClass.GetType().GetMethod(methodName, bindingFlags, null, array, null);
				}
				catch (AmbiguousMatchException ex)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs2"), new object[] { methodName }), ex, methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
				}
			}
			if (member.Length == 1)
			{
				methodInfo = member[0] as MethodInfo;
			}
			else
			{
				methodInfo = null;
			}
			return methodInfo;
		}

		// Token: 0x06020FBA RID: 135098 RVA: 0x00B6E27C File Offset: 0x00B6C47C
		public byte[] RetreiveAssemblyBytes(byte[] storedBytes, out IList<byte[]> dependentAssemblies)
		{
			if (storedBytes == null)
			{
				throw new ArgumentNullException("storedBytes");
			}
			return CompositeByteArray.Unpack(storedBytes, out dependentAssemblies);
		}

		// Token: 0x06020FBB RID: 135099 RVA: 0x00B6E293 File Offset: 0x00B6C493
		internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0401ABE1 RID: 109537
		private const int LockTimeout = 300000;

		// Token: 0x0401ABE2 RID: 109538
		private static Dictionary<string, bool> GacedEntityTypesCache = new Dictionary<string, bool>(64);

		// Token: 0x0401ABE3 RID: 109539
		private static readonly ReaderWriterLock rwLock = new ReaderWriterLock();
	}
}
