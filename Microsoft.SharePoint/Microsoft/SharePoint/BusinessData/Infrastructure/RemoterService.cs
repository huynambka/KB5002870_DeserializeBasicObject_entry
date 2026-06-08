using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003618 RID: 13848
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class RemoterService : IRemoteExecutionService
	{
		// Token: 0x06020349 RID: 131913 RVA: 0x00B29058 File Offset: 0x00B27258
		private IMetadataCatalog GetCatalog()
		{
			IMetadataCatalog metadataCatalog = null;
			BdcService value = SPFarm.Local.Services.GetValue<BdcService>(string.Empty);
			if (null != value)
			{
				metadataCatalog = value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
			}
			return metadataCatalog;
		}

		// Token: 0x0602034A RID: 131914 RVA: 0x00B29094 File Offset: 0x00B27294
		public Stream ExecuteBdcMethod(string dataClassNamespace, string dataClassName, string dataClassVersion, string lobSystemInstanceName, string methodInstanceName, int callerLcid, string[] serializedOverrideArgs)
		{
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
			Stream stream;
			try
			{
				IMetadataCatalog catalog = this.GetCatalog();
				IDataClass entity = catalog.GetEntity(dataClassNamespace, dataClassName);
				if (entity.Version.ToString() != dataClassVersion)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "ApplicationRegistry_Remoter_VersionMismatch", new object[]
					{
						dataClassVersion,
						entity.Version.ToString()
					}));
				}
				ILobSystem lobSystem = entity.GetLobSystem();
				ILobSystemInstance lobSystemInstance = lobSystem.GetLobSystemInstances()[lobSystemInstanceName];
				IMethodInstance methodInstance = entity.GetMethodInstances()[methodInstanceName];
				IMethod method = methodInstance.GetMethod();
				if (lobSystemInstance.GetLobSystem().SystemType == SystemType.DotNetAssembly)
				{
					throw new InvalidOperationException("ClientCall execute for DotNetAssembly lobSystem is not allowed.");
				}
				object[] array = new object[serializedOverrideArgs.Length];
				IParameterCollection parameters = method.GetParameters();
				foreach (IParameter parameter in parameters)
				{
					int ordinalNumber = (int)parameter.OrdinalNumber;
					object obj = FieldValueHelpers.Deserialize(parameter.GetRootTypeDescriptor(), serializedOverrideArgs[ordinalNumber], null);
					array[ordinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(parameter.GetRootTypeDescriptor(), obj);
				}
				object obj2 = DataClassRuntime.Instance.ExecuteInternal(entity, lobSystemInstance, lobSystem, methodInstance, method, MethodRuntime.Instance.GetNonReturnParameters(method), ref array);
				DataStreamServer dataStreamServer = null;
				if (lobSystem.SystemType == SystemType.Database)
				{
					dataStreamServer = new DbDataStreamServer();
				}
				else
				{
					dataStreamServer = new WebServiceDataStreamServer();
				}
				IParameterCollection parameterCollection = RemoterRuntime.AdjustParameters(methodInstance, method);
				object[] array2 = new object[parameterCollection.Count];
				int num = 0;
				foreach (IParameter parameter2 in parameterCollection)
				{
					if (parameter2.Direction != DirectionType.Return)
					{
						array2[num++] = array[(int)parameter2.OrdinalNumber];
					}
					else
					{
						array2[num++] = obj2;
					}
				}
				dataStreamServer.SetStreamData(array2, parameterCollection);
				stream = dataStreamServer;
			}
			catch (BdcException ex)
			{
				ex.ServerStackTrace = ex.StackTrace;
				throw new FaultException<BdcSerializedExceptionState>(BdcSerializedExceptionState.GetState(ex));
			}
			catch (ArgumentNullException ex2)
			{
				throw new FaultException<ArgumentNullException>(ex2);
			}
			catch (ArgumentOutOfRangeException ex3)
			{
				throw new FaultException<ArgumentOutOfRangeException>(ex3);
			}
			catch (ArgumentException ex4)
			{
				if (ex4.InnerException != null)
				{
					ex4 = new ArgumentException(ex4.Message, ex4.ParamName);
				}
				throw new FaultException<ArgumentException>(ex4);
			}
			catch (InvalidOperationException ex5)
			{
				throw new FaultException<InvalidOperationException>(ex5);
			}
			catch (Exception ex6)
			{
				throw new FaultException<BdcSerializedExceptionState>(BdcSerializedExceptionState.GetState(new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_UnknownException"), new object[] { ex6.ToString() }), ex6)
				{
					ServerStackTrace = ex6.StackTrace
				}));
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			return stream;
		}
	}
}
