using System;
using System.Threading;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public struct AdapterLoadInformation<T>
{
	public bool IsBasic;

	public string AppConfigSettingName;

	public string DefaultTypeName;

	public bool AllowNonPublicConstructorToMatch;

	public bool ReadAppConfigOnly;

	public Lazy<T> BuildInstance()
	{
		AdapterLoadInformation legacy = new AdapterLoadInformation
		{
			AdapterInterface = typeof(T),
			AllowNonPublicConstructorToMatch = AllowNonPublicConstructorToMatch,
			AppConfigSettingName = AppConfigSettingName,
			ClassFieldSetter = null,
			DefaultTypeName = DefaultTypeName,
			IsBasic = IsBasic
		};
		bool appConfigOnly = ReadAppConfigOnly;
		return new Lazy<T>(() => (T)HostEnvironment.LoadAdapterInstance(legacy, appConfigOnly), LazyThreadSafetyMode.ExecutionAndPublication);
	}
}
public struct AdapterLoadInformation
{
	public Type AdapterInterface;

	public bool IsBasic;

	public Action<object> ClassFieldSetter;

	public string AppConfigSettingName;

	public string DefaultTypeName;

	public bool AllowNonPublicConstructorToMatch;
}
