using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint;

internal sealed class SPObjectHandle
{
	private object m_ObjectHandle;

	private string m_StackTrace;

	private Guid m_ObjectId = Guid.Empty;

	private GCHandleType m_HandleType;

	public object TrackedObject
	{
		get
		{
			object result = null;
			if (m_ObjectHandle != null)
			{
				result = ((!(m_ObjectHandle is WeakReference weakReference)) ? m_ObjectHandle : (weakReference.IsAlive ? weakReference.Target : null));
			}
			return result;
		}
	}

	public string StackTrace => m_StackTrace;

	public Guid ObjectId => m_ObjectId;

	public GCHandleType HandleType => m_HandleType;

	public SPObjectHandle(object objectHandle, GCHandleType handleType, string stackTrace, Guid objectId)
	{
		m_HandleType = handleType;
		if (handleType == GCHandleType.Weak)
		{
			m_ObjectHandle = new WeakReference(objectHandle, trackResurrection: false);
		}
		else
		{
			m_ObjectHandle = objectHandle;
		}
		m_StackTrace = stackTrace;
		m_ObjectId = objectId;
	}

	public SPObjectHandle(object objectHandle, GCHandleType handleType)
	{
		m_HandleType = handleType;
		if (handleType == GCHandleType.Weak)
		{
			m_ObjectHandle = new WeakReference(objectHandle, trackResurrection: false);
		}
		else
		{
			m_ObjectHandle = objectHandle;
		}
		m_StackTrace = null;
		m_ObjectId = Guid.Empty;
	}

	public void Free()
	{
		if (m_ObjectHandle != null)
		{
			if (m_ObjectHandle is WeakReference weakReference)
			{
				weakReference.Target = null;
			}
			m_ObjectHandle = null;
		}
	}

	public object GetTrackedObjectAndFree()
	{
		object trackedObject = TrackedObject;
		Free();
		return trackedObject;
	}
}
