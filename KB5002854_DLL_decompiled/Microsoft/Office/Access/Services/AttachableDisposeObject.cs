using System;

namespace Microsoft.Office.Access.Services;

internal class AttachableDisposeObject : MandatoryUsingObject
{
	private IDisposable m_attachedDisposableObject;

	public void Attach(IDisposable disposableObject)
	{
		m_attachedDisposableObject = disposableObject;
	}

	public override void Dispose()
	{
		if (m_attachedDisposableObject != null)
		{
			m_attachedDisposableObject.Dispose();
		}
		base.Dispose();
	}
}
