using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RemoterRuntime
{
	private static RemoterRuntime instance;

	private static object syncRoot = new object();

	private static HybridDictionary proxyCache;

	public static RemoterRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (syncRoot)
				{
					if (instance == null)
					{
						instance = new RemoterRuntime();
						proxyCache = new HybridDictionary();
					}
				}
			}
			return instance;
		}
	}

	public object RemoteCall(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, IMethodInstance methodInstanceToExecute, ref object[] overrideArgs)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		string address = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties())["Remoter Address"] as string;
		IRemoteExecutionService proxyFor = GetProxyFor(address);
		string[] array = new string[overrideArgs.Length];
		IParameterCollection parameters = methodInstanceToExecute.GetMethod().GetParameters();
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			int ordinalNumber = item.OrdinalNumber;
			object parameterRootValue = RuleInterpretingTypeReflector.GetParameterRootValue(item.GetRootTypeDescriptor(), overrideArgs[ordinalNumber]);
			array[ordinalNumber] = FieldValueHelpers.Serialize(item.GetRootTypeDescriptor(), parameterRootValue);
		}
		Stream stream = proxyFor.ExecuteBdcMethod(thisDataClass.Namespace, ((IMetadataStruct)thisDataClass).Name, thisDataClass.Version.ToString(), ((IMetadataStruct)lobSystemInstance).Name, ((IMetadataStruct)methodInstanceToExecute).Name, CultureInfo.CurrentCulture.LCID, array);
		IDataStreamClient dataStreamClient = null;
		dataStreamClient = (((int)((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType != 1) ? ((IDataStreamClient)new WebServiceDataStreamClient()) : ((IDataStreamClient)new DbDataStreamClient()));
		dataStreamClient.SetStream(stream);
		IParameterCollection val = AdjustParameters(methodInstanceToExecute, methodInstanceToExecute.GetMethod());
		object[] streamData = dataStreamClient.GetStreamData(val);
		int num = 0;
		object result = null;
		foreach (IParameter item2 in (IEnumerable<IParameter>)val)
		{
			if ((int)item2.Direction == 4)
			{
				result = streamData[num];
			}
			overrideArgs[item2.OrdinalNumber] = streamData[num++];
		}
		return result;
	}

	public bool ShouldGoThroughRemoter(ILobSystemInstance lsi)
	{
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lsi).GetProperties()).TryGetValue("Remoter Address", ref obj))
		{
			string value = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lsi).GetProperties())["Remoter Address"] as string;
			if (!string.IsNullOrEmpty(value))
			{
				return true;
			}
		}
		return false;
	}

	private IRemoteExecutionService GetProxyFor(string address)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		object obj = null;
		if (proxyCache.Contains(address))
		{
			obj = proxyCache[address];
		}
		else
		{
			obj = new RemoterProxy(address);
			proxyCache.Add(address, obj);
		}
		return (IRemoteExecutionService)obj;
	}

	internal static IParameterCollection AdjustParameters(IMethodInstance methodInstance, IMethod method)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		ParameterCollection parameterCollection = new ParameterCollection();
		IParameterCollection parameters = method.GetParameters();
		IParameter val = null;
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)methodInstance).GetProperties()).TryGetValue("StreamParameter", ref obj))
		{
			string text = obj as string;
			foreach (IParameter item in (IEnumerable<IParameter>)parameters)
			{
				if (((IMetadataStruct)item).Name == text)
				{
					val = item;
				}
				else if ((int)item.Direction != 1)
				{
					parameterCollection.Add(item);
				}
			}
		}
		else
		{
			if (methodInstance.HasReturnTypeDescriptor)
			{
				val = methodInstance.GetReturnTypeDescriptor().GetParameter();
			}
			foreach (IParameter item2 in (IEnumerable<IParameter>)parameters)
			{
				bool flag = true;
				if (val != null && ((IMetadataStruct)item2).Id == ((IMetadataStruct)val).Id)
				{
					flag = false;
				}
				if (flag && (int)item2.Direction != 1)
				{
					parameterCollection.Add(item2);
				}
			}
		}
		if (val != null)
		{
			parameterCollection.Add(val);
		}
		return (IParameterCollection)(object)parameterCollection;
	}
}
