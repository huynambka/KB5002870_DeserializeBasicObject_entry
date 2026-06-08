using System;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class ParameterRuntime
{
	private static ParameterRuntime instance;

	private static object sync = new object();

	public static ParameterRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new ParameterRuntime();
					}
				}
			}
			return instance;
		}
	}

	protected ParameterRuntime()
	{
	}

	public object CreateDefaultInstance(IParameter thisParameter, IMethodInstance forMethodInstance)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		if ((int)thisParameter.Direction == 2 || (int)thisParameter.Direction == 4)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Parameter_cs0"));
		}
		if (((IMetadataStruct)forMethodInstance.GetMethod()).Id == ((IMetadataStruct)thisParameter.GetMethod()).Id)
		{
			return ((IParameterInternal)thisParameter).CreateDefaultInstanceInternal(forMethodInstance);
		}
		throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Parameter_cs1"), "forMethodInstance");
	}

	public object CreateDefaultInstanceInternal(IParameter thisParameter, IMethodInstance forMethodInstance)
	{
		ITypeReflector typeReflector = thisParameter.TypeReflector;
		if (typeReflector is RuleInterpretingTypeReflector ruleInterpretingTypeReflector)
		{
			return ruleInterpretingTypeReflector.InternalTypeReflector.Instantiate(thisParameter.GetRootTypeDescriptor(), forMethodInstance);
		}
		return typeReflector.Instantiate(thisParameter.GetRootTypeDescriptor(), forMethodInstance);
	}
}
