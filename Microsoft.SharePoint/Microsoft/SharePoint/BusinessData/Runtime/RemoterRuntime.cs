using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371D RID: 14109
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class RemoterRuntime
	{
		// Token: 0x1700A649 RID: 42569
		// (get) Token: 0x06020A43 RID: 133699 RVA: 0x00B55454 File Offset: 0x00B53654
		public static RemoterRuntime Instance
		{
			get
			{
				if (RemoterRuntime.instance == null)
				{
					lock (RemoterRuntime.syncRoot)
					{
						if (RemoterRuntime.instance == null)
						{
							RemoterRuntime.instance = new RemoterRuntime();
							RemoterRuntime.proxyCache = new HybridDictionary();
						}
					}
				}
				return RemoterRuntime.instance;
			}
		}

		// Token: 0x06020A44 RID: 133700 RVA: 0x00B554B4 File Offset: 0x00B536B4
		public object RemoteCall(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
		{
			string text = lobSystemInstance.GetProperties()["Remoter Address"] as string;
			IRemoteExecutionService proxyFor = this.GetProxyFor(text);
			string[] array = new string[overrideArgs.Length];
			IParameterCollection parameters = methodInstanceToExecute.GetMethod().GetParameters();
			foreach (IParameter parameter in parameters)
			{
				int ordinalNumber = (int)parameter.OrdinalNumber;
				object parameterRootValue = RuleInterpretingTypeReflector.GetParameterRootValue(parameter.GetRootTypeDescriptor(), overrideArgs[ordinalNumber]);
				array[ordinalNumber] = FieldValueHelpers.Serialize(parameter.GetRootTypeDescriptor(), parameterRootValue);
			}
			Stream stream = proxyFor.ExecuteBdcMethod(thisDataClass.Namespace, thisDataClass.Name, thisDataClass.Version.ToString(), lobSystemInstance.Name, methodInstanceToExecute.Name, CultureInfo.CurrentCulture.LCID, array);
			IDataStreamClient dataStreamClient;
			if (lobSystemInstance.GetLobSystem().SystemType == SystemType.Database)
			{
				dataStreamClient = new DbDataStreamClient();
			}
			else
			{
				dataStreamClient = new WebServiceDataStreamClient();
			}
			dataStreamClient.SetStream(stream);
			IParameterCollection parameterCollection = RemoterRuntime.AdjustParameters(methodInstanceToExecute, methodInstanceToExecute.GetMethod());
			object[] streamData = dataStreamClient.GetStreamData(parameterCollection);
			int num = 0;
			object obj = null;
			foreach (IParameter parameter2 in parameterCollection)
			{
				if (parameter2.Direction == DirectionType.Return)
				{
					obj = streamData[num];
				}
				overrideArgs[(int)parameter2.OrdinalNumber] = streamData[num++];
			}
			return obj;
		}

		// Token: 0x06020A45 RID: 133701 RVA: 0x00B55640 File Offset: 0x00B53840
		public bool ShouldGoThroughRemoter(ILobSystemInstance lsi)
		{
			object obj;
			if (lsi.GetProperties().TryGetValue("Remoter Address", out obj))
			{
				string text = lsi.GetProperties()["Remoter Address"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06020A46 RID: 133702 RVA: 0x00B55684 File Offset: 0x00B53884
		private IRemoteExecutionService GetProxyFor(string address)
		{
			object obj;
			if (RemoterRuntime.proxyCache.Contains(address))
			{
				obj = RemoterRuntime.proxyCache[address];
			}
			else
			{
				obj = new RemoterProxy(address);
				RemoterRuntime.proxyCache.Add(address, obj);
			}
			return (IRemoteExecutionService)obj;
		}

		// Token: 0x06020A47 RID: 133703 RVA: 0x00B556C8 File Offset: 0x00B538C8
		internal static IParameterCollection AdjustParameters(IMethodInstance methodInstance, IMethod method)
		{
			ParameterCollection parameterCollection = new ParameterCollection();
			IParameterCollection parameters = method.GetParameters();
			IParameter parameter = null;
			object obj;
			if (methodInstance.GetProperties().TryGetValue("StreamParameter", out obj))
			{
				string text = obj as string;
				using (IEnumerator<IParameter> enumerator = parameters.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IParameter parameter2 = enumerator.Current;
						if (parameter2.Name == text)
						{
							parameter = parameter2;
						}
						else if (parameter2.Direction != DirectionType.In)
						{
							parameterCollection.Add(parameter2);
						}
					}
					goto IL_00E7;
				}
			}
			if (methodInstance.HasReturnTypeDescriptor)
			{
				parameter = methodInstance.GetReturnTypeDescriptor().GetParameter();
			}
			foreach (IParameter parameter3 in parameters)
			{
				bool flag = true;
				if (parameter != null && parameter3.Id == parameter.Id)
				{
					flag = false;
				}
				if (flag && parameter3.Direction != DirectionType.In)
				{
					parameterCollection.Add(parameter3);
				}
			}
			IL_00E7:
			if (parameter != null)
			{
				parameterCollection.Add(parameter);
			}
			return parameterCollection;
		}

		// Token: 0x0401A9F2 RID: 109042
		private static RemoterRuntime instance;

		// Token: 0x0401A9F3 RID: 109043
		private static object syncRoot = new object();

		// Token: 0x0401A9F4 RID: 109044
		private static HybridDictionary proxyCache;
	}
}
