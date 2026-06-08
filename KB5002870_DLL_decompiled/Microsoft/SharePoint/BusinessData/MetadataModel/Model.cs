using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal class Model
{
	public static RuntimeTypeHandle TypeHandle = typeof(Model).TypeHandle;

	private string name;

	public string Name => name;

	public Model(string name)
	{
		this.name = name;
	}
}
