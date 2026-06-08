using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly;

internal class DotNetAssemblySystemUtility : AbstractSystemUtility, ISystemProxyAssemblyManager
{
	private const int LockTimeout = 300000;

	private static Dictionary<string, bool> GacedEntityTypesCache = new Dictionary<string, bool>(64);

	private static readonly ReaderWriterLock rwLock = new ReaderWriterLock();

	public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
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
		IDataClass dataClass = methodInstance.GetMethod().GetDataClass();
		IEntity val = (IEntity)(object)((dataClass is IEntity) ? dataClass : null);
		INamedPropertyDictionary properties = ((IMetadataObject)val).GetProperties();
		if (properties == null || !((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Class"))
		{
			ULS.SendTraceTag(963998009u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Entity {0} does not contain {1} property.", ((IMetadataStruct)val).Name, "Class");
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs1"), new object[3]
			{
				((IMetadataStruct)val).Name,
				"Class",
				((object)(SystemType)9).ToString()
			}));
		}
		bool flag = true;
		object connection = null;
		object obj = null;
		DotNetAssemblyConnectionManager dotNetAssemblyConnectionManager = Initialize(lobSystemInstance);
		if (lobSystemInstance.CurrentConnection == null && !IsEntityClassTypeInGac(((IReadOnlyDictionary<string, object>)(object)properties)["Class"].ToString()))
		{
			ULS.SendTraceTag(963998049u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "CurrentConnection is null, getting the connection from connection manager.");
			connection = dotNetAssemblyConnectionManager.GetConnection();
			ULS.SendTraceTag(963998050u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Got the connection, managing connection in the system utility.");
			flag = false;
		}
		try
		{
			ULS.SendTraceTag(963998051u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Getting the entity class instance from connection manager.");
			obj = dotNetAssemblyConnectionManager.GetEntityObject(val);
			IContextProperty val2 = (IContextProperty)((obj is IContextProperty) ? obj : null);
			if (val2 != null)
			{
				ULS.SendTraceTag(963998052u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Entity class instance inherits from IContextProperty, will set the properties for IContextProperty.");
				val2.MethodInstance = methodInstance;
				val2.LobSystemInstance = lobSystemInstance;
				val2.ExecutionContext = context;
			}
			Execute(new object[3] { obj, methodInstance, args });
		}
		finally
		{
			if (!flag)
			{
				ULS.SendTraceTag(963998053u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing the connection, managing connection in the system utility.");
				dotNetAssemblyConnectionManager.CloseConnection(connection);
			}
		}
	}

	public object Execute(object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected I4, but got Unknown
		object obj = args[0];
		IMethodInstance val = (IMethodInstance)args[1];
		object[] array = (object[])args[2];
		IMethod method = val.GetMethod();
		string text = ((method.LobName != null) ? method.LobName : ((IMetadataStruct)method).Name);
		IParameterCollection parameters = val.GetMethod().GetParameters();
		MethodInfo methodInfo = null;
		object[] methodArgs = null;
		methodInfo = FindMethodInfo(obj, val, text, array, BindingFlags.Instance | BindingFlags.Public, out methodArgs);
		if (methodInfo == null)
		{
			methodInfo = FindMethodInfo(obj, val, text, array, BindingFlags.Static | BindingFlags.Public, out methodArgs);
		}
		if (methodInfo == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs3"), new object[1] { text }), (IMetadataObject)(object)val.GetMethod(), "Name", ExceptionHelper.Instance);
		}
		object obj2 = null;
		try
		{
			ULS.SendTraceTag(963998054u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature: {0}", DumpSignature(val.GetMethod()));
			ULS.SendTraceTag(963998055u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values: ");
			string[] array2 = DumpParameters(val.GetMethod(), methodArgs).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array3 = array2;
			foreach (string output in array3)
			{
				ULS.SendTraceTag(963998056u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
			}
			obj2 = methodInfo.Invoke(obj, methodArgs);
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendTraceTag(963998057u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error while executing method.");
			Exception ex2 = ex;
			if (ex.InnerException != null)
			{
				Exception ex3 = ex;
				int num = 1;
				while (ex3 != null)
				{
					ULS.SendTraceTag(963998058u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Inner exception {0}: {1}", num, ex3.ToString());
					ex3 = ex3.InnerException;
					num++;
				}
				ex2 = ex.InnerException;
			}
			if (ex2 is BdcException)
			{
				throw ex2;
			}
			throw new RuntimeException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs4"), ((IMetadataStruct)val).Name, ((IMetadataStruct)val.GetMethod().GetDataClass()).Name, val.GetMethod().GetDataClass().Namespace, text, obj, ex2.Message), ex2);
		}
		int num2 = 0;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			DirectionType direction = item.Direction;
			switch (direction - 1)
			{
			case 0:
			case 1:
			case 2:
				array[item.OrdinalNumber] = methodArgs[num2++];
				break;
			case 3:
				array[item.OrdinalNumber] = obj2;
				break;
			}
		}
		return null;
	}

	protected virtual DotNetAssemblyConnectionManager Initialize(ILobSystemInstance lobSystemInstance)
	{
		ULS.SendTraceTag(1702113384u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Initialize method called for DotNetAssemblySystemUtility");
		DotNetAssemblyConnectionManager dotNetAssemblyConnectionManager = null;
		return (DotNetAssemblyConnectionManager)(object)ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
	}

	private static bool IsEntityClassTypeInGac(string entityTypeName)
	{
		ULS.SendTraceTag(1702113385u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Determining if the type '{0}' is in the GAC.", entityTypeName);
		rwLock.AcquireReaderLock(300000);
		bool flag = false;
		try
		{
			if (!GacedEntityTypesCache.ContainsKey(entityTypeName))
			{
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
				try
				{
					Type type = Type.GetType(entityTypeName);
					if (type != null)
					{
						flag = true;
					}
					GacedEntityTypesCache[entityTypeName] = flag;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		ULS.SendTraceTag(1702113386u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Is type '{0}' in the GAC : {1}", entityTypeName, flag);
		return flag;
	}

	private MethodInfo FindMethodInfo(object entityClass, IMethodInstance methodInstance, string methodName, object[] methodSignatureArgs, BindingFlags bindingFlags, out object[] methodArgs)
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		methodArgs = null;
		MethodInfo methodInfo = null;
		MemberInfo[] member = entityClass.GetType().GetMember(methodName, bindingFlags);
		IList<Type> list = new List<Type>();
		IList<object> list2 = new List<object>(methodSignatureArgs.Length);
		IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
		int num = 0;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction != 4)
			{
				list2.Add(methodSignatureArgs[num]);
				if (member.Length > 1)
				{
					Type type = item.TypeReflector.ResolveDotNetType(item.GetRootTypeDescriptor().TypeName, (ILobSystemStruct)(object)item.GetMethod().GetDataClass().GetLobSystem());
					if ((int)item.Direction == 2 || (int)item.Direction == 3)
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
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblySystemUtility_cs2"), new object[1] { methodName }), (Exception)ex, (IMetadataObject)(object)methodInstance.GetMethod(), "Name", ExceptionHelper.Instance);
			}
		}
		if (member.Length == 1)
		{
			return member[0] as MethodInfo;
		}
		return null;
	}

	public byte[] RetreiveAssemblyBytes(byte[] storedBytes, out IList<byte[]> dependentAssemblies)
	{
		if (storedBytes == null)
		{
			throw new ArgumentNullException("storedBytes");
		}
		return CompositeByteArray.Unpack(storedBytes, out dependentAssemblies);
	}

	internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
	{
		throw new NotImplementedException();
	}
}
