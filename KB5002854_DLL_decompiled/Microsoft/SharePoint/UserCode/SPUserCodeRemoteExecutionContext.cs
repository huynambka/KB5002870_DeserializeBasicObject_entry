using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeRemoteExecutionContext : SPUserCodeExecutionContext
{
	private string assemblyName;

	private string typeName;

	public string AssemblyName
	{
		get
		{
			return assemblyName;
		}
		set
		{
			assemblyName = value;
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			typeName = value;
		}
	}
}
