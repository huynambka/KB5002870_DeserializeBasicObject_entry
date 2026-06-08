using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class RemoterService : IRemoteExecutionService
{
	private IMetadataCatalog GetCatalog()
	{
		IMetadataCatalog result = null;
		BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
		if (null != value)
		{
			result = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
		}
		return result;
	}

	public Stream ExecuteBdcMethod(string dataClassNamespace, string dataClassName, string dataClassVersion, string lobSystemInstanceName, string methodInstanceName, int callerLcid, string[] serializedOverrideArgs)
	{
		//IL_0243: Expected O, but got Unknown
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Invalid comparison between Unknown and I4
		if (dataClassNamespace == null)
		{
			throw new ArgumentNullException("dataClassNamespace");
		}
		if (dataClassName == null)
		{
			throw new ArgumentNullException("dataClassName");
		}
		if (dataClassVersion == null)
		{
			throw new ArgumentNullException("dataClassVersion");
		}
		if (lobSystemInstanceName == null)
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		if (methodInstanceName == null)
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		if (serializedOverrideArgs == null)
		{
			throw new ArgumentNullException("serializedOverrideArgs");
		}
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(callerLcid);
		try
		{
			IMetadataCatalog catalog = GetCatalog();
			IDataClass entity = (IDataClass)(object)catalog.GetEntity(dataClassNamespace, dataClassName);
			if (entity.Version.ToString() != dataClassVersion)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "ApplicationRegistry_Remoter_VersionMismatch", new object[2]
				{
					dataClassVersion,
					entity.Version.ToString()
				}));
			}
			ILobSystem lobSystem = entity.GetLobSystem();
			ILobSystemInstance val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystem.GetLobSystemInstances())[lobSystemInstanceName];
			IMethodInstance val2 = ((IReadOnlyDictionary<string, IMethodInstance>)(object)entity.GetMethodInstances())[methodInstanceName];
			IMethod method = val2.GetMethod();
			if ((int)((ILobSystemStruct)val.GetLobSystem()).SystemType == 9)
			{
				throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
			}
			object[] overrideArgs = new object[serializedOverrideArgs.Length];
			IParameterCollection parameters = method.GetParameters();
			foreach (IParameter item in (IEnumerable<IParameter>)parameters)
			{
				int ordinalNumber = item.OrdinalNumber;
				object processedValue = FieldValueHelpers.Deserialize(item.GetRootTypeDescriptor(), serializedOverrideArgs[ordinalNumber], (object)null);
				overrideArgs[ordinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(item.GetRootTypeDescriptor(), processedValue);
			}
			object obj = DataClassRuntime.Instance.ExecuteInternal(entity, val, lobSystem, val2, method, MethodRuntime.Instance.GetNonReturnParameters(method), ref overrideArgs);
			DataStreamServer dataStreamServer = null;
			dataStreamServer = (((int)((ILobSystemStruct)lobSystem).SystemType != 1) ? ((DataStreamServer)new WebServiceDataStreamServer()) : ((DataStreamServer)new DbDataStreamServer()));
			IParameterCollection val3 = RemoterRuntime.AdjustParameters(val2, method);
			object[] array = new object[((IReadOnlyCollection<IParameter>)(object)val3).Count];
			int num = 0;
			foreach (IParameter item2 in (IEnumerable<IParameter>)val3)
			{
				if ((int)item2.Direction != 4)
				{
					array[num++] = overrideArgs[item2.OrdinalNumber];
				}
				else
				{
					array[num++] = obj;
				}
			}
			dataStreamServer.SetStreamData(array, val3);
			return dataStreamServer;
		}
		catch (BdcException ex)
		{
			BdcException ex2 = ex;
			ex2.ServerStackTrace = ((Exception)(object)ex2).StackTrace;
			throw new FaultException<BdcSerializedExceptionState>(BdcSerializedExceptionState.GetState(ex2));
		}
		catch (ArgumentNullException detail)
		{
			throw new FaultException<ArgumentNullException>(detail);
		}
		catch (ArgumentOutOfRangeException detail2)
		{
			throw new FaultException<ArgumentOutOfRangeException>(detail2);
		}
		catch (ArgumentException ex3)
		{
			if (ex3.InnerException != null)
			{
				ex3 = new ArgumentException(ex3.Message, ex3.ParamName);
			}
			throw new FaultException<ArgumentException>(ex3);
		}
		catch (InvalidOperationException detail3)
		{
			throw new FaultException<InvalidOperationException>(detail3);
		}
		catch (Exception ex4)
		{
			BdcException ex5 = new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_UnknownException"), new object[1] { ex4.ToString() }), ex4);
			ex5.ServerStackTrace = ex4.StackTrace;
			throw new FaultException<BdcSerializedExceptionState>(BdcSerializedExceptionState.GetState(ex5));
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}
}
