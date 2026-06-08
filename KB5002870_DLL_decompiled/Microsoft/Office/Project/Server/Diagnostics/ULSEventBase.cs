namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSEventBase
{
	internal static ULS.SendStronglyTypedEventFunction s_SendFunction;

	private readonly uint m_id;

	public uint Id => m_id;

	static ULSEventBase()
	{
		ULS.Initialize();
	}

	protected void Send(params object[] data)
	{
		s_SendFunction(this, data);
	}

	public ULSEventBase(uint id)
	{
		m_id = id;
	}
}
